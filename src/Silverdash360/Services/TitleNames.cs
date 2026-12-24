using System.Collections.Generic;
using System.Linq;

namespace Silverdash360.Services
{
    /// <summary>
    /// Names the user gave titles in the library, by the title's key, kept
    /// in the app's storage. A name here comes before any other.
    /// </summary>
    public static class TitleNames
    {
        // A line each: the title's key, a tab and the name.
        private const string FileName = "names.txt";

        private static readonly object Lock = new object();
        private static Dictionary<string, string> names;
        // The file couldn't be read. What's in it is unknown, so it isn't written over: the names given meanwhile
        // (null for one taken away) are kept here and put on top of the file's once a later change can read it.
        private static bool unread;
        private static readonly Dictionary<string, string> waiting = new Dictionary<string, string>();

        /// <summary>The name the user gave the title, or null; reads the file the first time.</summary>
        public static string Of(string key)
        {
            lock (Lock)
            {
                Load();
                string name;
                return names.TryGetValue(key, out name) ? name : null;
            }
        }

        /// <summary>Gives the title a name, or with null takes it away, and saves them; on a background thread.</summary>
        public static void Set(string key, string name)
        {
            lock (Lock)
            {
                Load();
                string stored;
                if (unread && AppStorage.TryReadText(FileName, out stored))
                {
                    names = new Dictionary<string, string>();
                    Parse(stored);
                    foreach (KeyValuePair<string, string> change in waiting)
                    {
                        Apply(change.Key, change.Value);
                    }
                    waiting.Clear();
                    unread = false;
                }
                Apply(key, name);
                if (unread)
                {
                    waiting[key] = name;
                    Core.Log.Write("Title names: {0}'s name isn't saved, as what's stored can't be read", key);
                    return;
                }
                AppStorage.WriteText(FileName, string.Join("\n", names.Select(n => n.Key + "\t" + n.Value).ToArray()));
            }
        }

        private static void Apply(string key, string name)
        {
            if (name == null)
            {
                names.Remove(key);
            }
            else
            {
                names[key] = name;
            }
        }

        private static void Load()
        {
            if (names != null)
            {
                return;
            }
            names = new Dictionary<string, string>();
            string text;
            unread = !AppStorage.TryReadText(FileName, out text);
            Parse(text);
        }

        private static void Parse(string text)
        {
            foreach (string line in (text ?? "").Split('\n'))
            {
                int tab = line.IndexOf('\t');
                if (tab > 0 && line.Substring(tab + 1).Trim().Length > 0)
                {
                    names[line.Substring(0, tab)] = line.Substring(tab + 1).Trim();
                }
            }
        }
    }
}
