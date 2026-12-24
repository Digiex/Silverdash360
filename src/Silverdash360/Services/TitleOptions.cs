using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Silverdash360.Services
{
    /// <summary>
    /// What the user set for a title from its page, by the title's key, kept in the app's storage so that it stays
    /// when the library is read again: a box front and a backdrop of their own (the pictures are kept too, in
    /// TitleArt), the parameters it's started with, and whether it's taken out of the library. A title's own name is
    /// TitleNames'.
    /// </summary>
    public static class TitleOptions
    {
        // A line each: the title's key, a tab, what's set, a tab and its value.
        private const string FileName = "title-options.txt";
        private const string ArtFolder = "TitleArt";

        private const string HiddenField = "hidden";
        private const string ParametersField = "parameters";
        private const string ArtField = "art.";

        private static readonly object Lock = new object();
        private static Dictionary<string, Dictionary<string, string>> options;
        // The file couldn't be read. What's in it is unknown, so it isn't written over: what's set meanwhile is
        // kept here (key, what's set, value) and put on top of the file's once a later change can read it.
        private static bool unread;
        private static readonly List<string[]> waiting = new List<string[]>();

        /// <summary>Something was set for the title with this key; on the thread that set it.</summary>
        public static event Action<string> Changed;

        /// <summary>The largest picture kept: a backdrop is 1280 by 720.</summary>
        public const int MaxPictureSize = 8 * 1024 * 1024;

        /// <summary>Whether the title was taken out of the library.</summary>
        public static bool IsHidden(string key)
        {
            return Get(key, HiddenField) != null;
        }

        /// <summary>Whether any title was taken out of the library.</summary>
        public static bool AnyHidden
        {
            get
            {
                lock (Lock)
                {
                    Load();
                    return options.Any(o => o.Value.ContainsKey(HiddenField));
                }
            }
        }

        /// <summary>Takes a title out of the library, or with false puts it back. Its name is kept for the list of those taken out.</summary>
        public static void SetHidden(string key, string name, bool hidden)
        {
            Set(key, HiddenField, hidden ? (string.IsNullOrEmpty(name) ? key : name) : null);
        }

        /// <summary>The titles taken out of the library: each one's key and the name it had, by name.</summary>
        public static List<KeyValuePair<string, string>> Hidden()
        {
            lock (Lock)
            {
                Load();
                return options.Where(o => o.Value.ContainsKey(HiddenField))
                              .Select(o => new KeyValuePair<string, string>(o.Key, o.Value[HiddenField]))
                              .OrderBy(o => o.Value, StringComparer.OrdinalIgnoreCase).ToList();
            }
        }

        /// <summary>What the title is started with besides what its launcher gives it, or null.</summary>
        public static string Parameters(string key)
        {
            return Get(key, ParametersField);
        }

        public static void SetParameters(string key, string parameters)
        {
            Set(key, ParametersField, string.IsNullOrWhiteSpace(parameters) ? null : parameters.Trim());
        }

        /// <summary>
        /// Says which picture of the user's a title has for a file of CustomArt's (BoxArt or Background): another
        /// text after each change, for keys of what's kept decoded. Null when the user set none.
        /// </summary>
        public static string ArtVersion(string key, string file)
        {
            return Get(key, ArtField + file);
        }

        /// <summary>
        /// The picture the user set, or null. What was kept and plainly isn't a picture (something else's bytes, kept
        /// before pictures were checked) is forgotten here, so that the title shows its own again rather than
        /// nothing. A file that couldn't be read just now is left as it is: the drive may be back. Reads a file: not
        /// for the UI thread.
        /// </summary>
        public static byte[] Art(string key, string file)
        {
            if (ArtVersion(key, file) == null)
            {
                return null;
            }
            byte[] picture = AppStorage.ReadBytes(ArtPath(key, file));
            if (picture == null && OldArtPath(key, file) != ArtPath(key, file))
            {
                // Kept before the names were cut to what the console's drives take.
                picture = AppStorage.ReadBytes(OldArtPath(key, file));
            }
            if (picture != null && !LooksLikePicture(picture))
            {
                Core.Log.Write("Title options: {0}'s {1} isn't a picture, and is let go of", key, file);
                SetArt(key, file, null);
                return null;
            }
            return picture;
        }

        // By how a picture file begins (PNG, JPEG, GIF, BMP): less than IsPicture asks, as this decides whether what
        // the user picked is let go of.
        private static bool LooksLikePicture(byte[] bytes)
        {
            return bytes.Length > 8 &&
                   ((bytes[0] == 0x89 && bytes[1] == 'P' && bytes[2] == 'N' && bytes[3] == 'G') || (bytes[0] == 0xFF && bytes[1] == 0xD8) ||
                    (bytes[0] == 'G' && bytes[1] == 'I' && bytes[2] == 'F') || (bytes[0] == 'B' && bytes[1] == 'M'));
        }

        /// <summary>Whether bytes are a picture of a kind that's drawn: one whose size can be read (ImageSize).</summary>
        public static bool IsPicture(byte[] bytes)
        {
            int width, height;
            return bytes != null && bytes.Length <= MaxPictureSize && Core.ImageSize.Read(bytes, out width, out height);
        }

        /// <summary>Why a picture can't be kept, as a string's key (too large, or not a picture); null when it can.</summary>
        public static string ArtProblem(byte[] picture)
        {
            return picture == null ? null
                : picture.Length > MaxPictureSize ? "Title.ArtTooLarge"
                : !IsPicture(picture) ? "Title.ArtNotPicture" : null;
        }

        /// <summary>
        /// Keeps a picture as the title's box front or backdrop, or with null goes back to the title's own. False
        /// when it isn't a picture (ArtProblem) or couldn't be saved.
        /// </summary>
        public static bool SetArt(string key, string file, byte[] picture)
        {
            if (picture == null)
            {
                // Noted first: a picture deleted while what's stored still names it would be gone for good.
                if (!Set(key, ArtField + file, null))
                {
                    return false;
                }
                DeleteArt(key, file, true);
                return true;
            }
            if (ArtProblem(picture) != null || !AppStorage.WriteBytes(ArtPath(key, file), picture, null))
            {
                return false;
            }
            if (!Set(key, ArtField + file, DateTime.UtcNow.Ticks.ToString("x", CultureInfo.InvariantCulture)))
            {
                // Not noted, so it would be shown until the next start and never again. The file goes only once
                // what's stored names none: until then it's kept, as what's stored may still name one.
                if (Set(key, ArtField + file, null))
                {
                    DeleteArt(key, file, true);
                }
                return false;
            }
            // The new one took the place of one kept under the name used before.
            DeleteArt(key, file, false);
            return true;
        }

        // Deletes a title's picture under the name used before, and with current under today's too.
        private static void DeleteArt(string key, string file, bool current)
        {
            if (current)
            {
                AppStorage.Delete(ArtPath(key, file));
            }
            if (OldArtPath(key, file) != ArtPath(key, file))
            {
                AppStorage.Delete(OldArtPath(key, file));
            }
        }

        /// <summary>For a tile's key: changes when the title's pictures do.</summary>
        public static string ArtStamp(string key)
        {
            lock (Lock)
            {
                Load();
                Dictionary<string, string> set;
                return !options.TryGetValue(key, out set) ? ""
                    : string.Join(",", set.Where(s => s.Key.StartsWith(ArtField, StringComparison.Ordinal)).Select(s => s.Value).ToArray());
            }
        }

        // A file name for a title's picture: the key's letters and digits for reading it by, and its hash, as keys
        // can differ only in what a file name can't have. As many of the key's as leave the whole name one the
        // console's drives take (12 for a backdrop): a title ID's eight always fit.
        private static string ArtPath(string key, string file)
        {
            return ArtPath(key, file, Math.Max(0, AppStorage.LongestName - 10 - file.Length));
        }

        // The name before that: up to 40 of the key's, which the console's drives took for few keys. Pictures kept
        // under it are still read.
        private static string OldArtPath(string key, string file)
        {
            return ArtPath(key, file, 40);
        }

        private static string ArtPath(string key, string file, int most)
        {
            uint hash = 2166136261;
            StringBuilder name = new StringBuilder();
            foreach (char c in key)
            {
                hash = unchecked((hash ^ c) * 16777619);
                if (name.Length < most && (c < 128 && char.IsLetterOrDigit(c)))
                {
                    name.Append(c);
                }
            }
            return ArtFolder + "/" + name + "-" + hash.ToString("x8") + "-" + file;
        }

        private static string Get(string key, string field)
        {
            lock (Lock)
            {
                Load();
                Dictionary<string, string> set;
                string value;
                return key != null && options.TryGetValue(key, out set) && set.TryGetValue(field, out value) ? value : null;
            }
        }

        // False when what's set couldn't be saved: it then holds until Silverdash360 is closed.
        private static bool Set(string key, string field, string value)
        {
            bool saved;
            lock (Lock)
            {
                Load();
                string stored;
                if (unread && AppStorage.TryReadText(FileName, out stored))
                {
                    // Readable now: the file's, and on top of it what was set while it wasn't.
                    options = new Dictionary<string, Dictionary<string, string>>();
                    Parse(stored);
                    foreach (string[] change in waiting)
                    {
                        Apply(change[0], change[1], change[2]);
                    }
                    waiting.Clear();
                    unread = false;
                }
                if (unread)
                {
                    waiting.Add(new[] { key, field, value });
                }
                else if (value == null && !options.ContainsKey(key))
                {
                    return true;
                }
                Apply(key, field, value);
                if (unread)
                {
                    Core.Log.Write("Title options: what was set for {0} isn't saved, as what's stored can't be read", key);
                    saved = false;
                }
                else
                {
                    saved = Save(key);
                }
            }
            Action<string> listeners = Changed;
            if (listeners != null)
            {
                listeners(key);
            }
            return saved;
        }

        // Sets one thing for a title, or with null takes it away, in memory. Under the lock.
        private static void Apply(string key, string field, string value)
        {
            Dictionary<string, string> set;
            if (!options.TryGetValue(key, out set))
            {
                if (value == null)
                {
                    return;
                }
                options[key] = set = new Dictionary<string, string>();
            }
            if (value == null)
            {
                set.Remove(field);
                if (set.Count == 0)
                {
                    options.Remove(key);
                }
            }
            else
            {
                // A line each: no line ends or tabs within one.
                set[field] = value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
            }
        }

        // Writes the file; key is the title a change was for. Under the lock.
        private static bool Save(string key)
        {
            {
                StringBuilder text = new StringBuilder();
                foreach (KeyValuePair<string, Dictionary<string, string>> title in options)
                {
                    foreach (KeyValuePair<string, string> pair in title.Value)
                    {
                        text.Append(title.Key).Append('\t').Append(pair.Key).Append('\t').Append(pair.Value).Append('\n');
                    }
                }
                bool saved = AppStorage.WriteBytes(FileName, Encoding.UTF8.GetBytes(text.ToString()), null);
                if (!saved)
                {
                    Core.Log.Write("Title options: what was set for {0} couldn't be saved", key);
                }
                return saved;
            }
        }

        private static void Load()
        {
            if (options != null)
            {
                return;
            }
            options = new Dictionary<string, Dictionary<string, string>>();
            string text;
            unread = !AppStorage.TryReadText(FileName, out text);
            Parse(text);
        }

        // Takes a file's lines into what's set. Under the lock.
        private static void Parse(string text)
        {
            foreach (string line in (text ?? "").Split('\n'))
            {
                string[] parts = line.TrimEnd('\r').Split('\t');
                if (parts.Length == 3 && parts[0].Length > 0 && parts[2].Length > 0)
                {
                    Dictionary<string, string> set;
                    if (!options.TryGetValue(parts[0], out set))
                    {
                        options[parts[0]] = set = new Dictionary<string, string>();
                    }
                    set[parts[1]] = parts[2];
                }
            }
        }
    }
}
