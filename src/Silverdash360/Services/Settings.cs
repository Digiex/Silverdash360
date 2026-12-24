using System;
using System.Collections.Generic;
using System.Text;
using Silverdash360.Core;

namespace Silverdash360.Services
{
    /// <summary>
    /// What the dashboard remembers across launches, such as each shelf's view
    /// and filters: text values by name, kept in the app's storage (<see cref="AppStorage"/>). Set on the
    /// UI thread and read on any; storage is read once at start and written in
    /// the background after a change.
    /// </summary>
    public static class Settings
    {
        private const string FileName = "settings.txt";

        // Read on background threads too (a scan's source switches, a plugin's): locked for every use.
        private static readonly Dictionary<string, string> values = new Dictionary<string, string>();
        // One write of the file at a time, each with the values as they are then: the last to run leaves the newest.
        private static readonly object writeLock = new object();
        // The file couldn't be read at start. What's in it is unknown, so it isn't written over: a save reads it
        // again first, and writes only once that has worked. Under the values' lock.
        private static bool unread;
        private static bool saving;
        private static bool saveAgain;
        // A value set before the file was read: saved once it has been, with the rest.
        private static bool saveWhenLoaded;

        /// <summary>The stored values were read, on the UI thread.</summary>
        public static event EventHandler Loaded;

        public static bool IsLoaded { get; private set; }

        /// <summary>Nothing was stored, as on a new install.</summary>
        public static bool WasEmpty { get; private set; }

        /// <summary>Reads the stored values in the background.</summary>
        public static void Load()
        {
            // Null for a file that couldn't be read, empty for one that isn't there.
            Background.Run<string>(delegate
            {
                string stored;
                return AppStorage.TryReadText(FileName, out stored) ? stored ?? "" : null;
            }, delegate(string text, Exception error)
            {
                lock (values)
                {
                    unread = text == null;
                    // Not a new install when what's stored is only unknown.
                    WasEmpty = !Merge(text ?? "") && !unread;
                }
                IsLoaded = true;
                if (saveWhenLoaded)
                {
                    saveWhenLoaded = false;
                    Save();
                }
                if (Loaded != null)
                {
                    Loaded(null, EventArgs.Empty);
                }
            });
        }

        // Takes the file's values in, but for those set already: a value set before the file was read wins.
        // Whether the file had any. Under the values' lock.
        private static bool Merge(string text)
        {
            bool any = false;
            foreach (string line in text.Split('\n'))
            {
                int equals = line.IndexOf('=');
                if (equals > 0)
                {
                    any = true;
                    string key = line.Substring(0, equals).Trim();
                    if (!values.ContainsKey(key))
                    {
                        values[key] = line.Substring(equals + 1).Trim();
                    }
                }
            }
            return any;
        }

        /// <summary>
        /// One stored value, read from the file now, before the settings have
        /// loaded: for what's needed before anything is shown, such as the
        /// language. Null when it isn't stored. Once they have loaded it
        /// answers from them, without the file.
        /// </summary>
        public static string ReadNow(string key)
        {
            lock (values)
            {
                string value;
                if (values.TryGetValue(key, out value))
                {
                    return value;
                }
                if (IsLoaded)
                {
                    // Also when the file couldn't be read then: a save reads it again (Write), not every question.
                    return null;
                }
            }
            foreach (string line in (AppStorage.ReadText(FileName) ?? "").Split('\n'))
            {
                int equals = line.IndexOf('=');
                if (equals > 0 && line.Substring(0, equals).Trim() == key)
                {
                    return line.Substring(equals + 1).Trim();
                }
            }
            return null;
        }

        /// <summary>Writes the settings now, as before Silverdash360 starts again.</summary>
        public static void SaveNow()
        {
            if (!IsLoaded)
            {
                // Writing now would drop what's stored and not read yet.
                Save();
                return;
            }
            Write();
        }

        // Writes the values as they are now. Any thread.
        private static void Write()
        {
            lock (writeLock)
            {
                bool again;
                lock (values)
                {
                    again = unread;
                }
                if (again)
                {
                    string stored;
                    if (!AppStorage.TryReadText(FileName, out stored))
                    {
                        Log.Write("Settings: not saved, as what's stored still can't be read");
                        return;
                    }
                    lock (values)
                    {
                        Merge(stored ?? "");
                        unread = false;
                    }
                }
                StringBuilder text = new StringBuilder();
                lock (values)
                {
                    foreach (KeyValuePair<string, string> pair in values)
                    {
                        text.Append(pair.Key).Append('=').Append(pair.Value).Append('\n');
                    }
                }
                AppStorage.WriteText(FileName, text.ToString());
            }
        }

        public static string Get(string key, string fallback)
        {
            lock (values)
            {
                string value;
                return values.TryGetValue(key, out value) ? value : fallback;
            }
        }

        public static bool GetBool(string key, bool fallback)
        {
            string value = Get(key, null);
            return value == null ? fallback : value == "1";
        }

        public static void Set(string key, string value)
        {
            lock (values)
            {
                string old;
                if ((values.TryGetValue(key, out old) ? old : null) == value)
                {
                    return;
                }
                values[key] = value;
            }
            Save();
        }

        public static int GetInt(string key, int fallback)
        {
            int value;
            return int.TryParse(Get(key, null), out value) ? value : fallback;
        }

        public static void SetBool(string key, bool value)
        {
            Set(key, value ? "1" : "0");
        }

        private static void Save()
        {
            // Writing before the file is read would leave only what was set
            // since: the debug server's switch, set at start, dropped every
            // stored setting, the welcome screen's seen version among them.
            if (!IsLoaded)
            {
                saveWhenLoaded = true;
                return;
            }
            if (saving)
            {
                saveAgain = true;
                return;
            }
            saving = true;
            // The values as they are when it runs, not as they are now: a write queued here that ran after
            // SaveNow's would otherwise put older ones back.
            Background.Run(() => { Write(); return 0; }, delegate
            {
                saving = false;
                if (saveAgain)
                {
                    saveAgain = false;
                    Save();
                }
            });
        }
    }
}
