// Silverdash's own recent list (PLUGINS.md, "Recents"), Data\recent.txt: a line for each plugin title or item started,
// the time, its key and the title ID it started as (0 for none), newest last. The profile's played titles can't have
// them: an emulator's game is played as the emulator, and a page app or a video isn't a title at all. A line is written
// before the title starts, as starting another title ends Silverdash.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services;

namespace Silverdash360.Plugins
{
    public static class RecentStore
    {
        private const string FileName = "recent.txt";
        // Lines kept: more than the recent list shows, as a plugin may be off for a while.
        private const int Kept = 100;

        public sealed class Line
        {
            public DateTime Time;
            public string Key;
            public uint TitleId;
        }

        private static readonly object sync = new object();
        private static List<Line> lines;

        /// <summary>The lines, newest first.</summary>
        public static List<Line> Lines
        {
            get
            {
                lock (sync)
                {
                    Read();
                    return lines.ToList();
                }
            }
        }

        private static void Read()
        {
            if (lines != null)
            {
                return;
            }
            lines = new List<Line>();
            string text;
            lock (AppStorage.Lock)
            {
                text = AppStorage.ReadText(FileName);
            }
            foreach (string row in (text ?? "").Split('\n'))
            {
                string[] parts = row.Trim().Split('\t');
                long ticks;
                uint id;
                if (parts.Length >= 3 && long.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out ticks) &&
                    uint.TryParse(parts[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out id))
                {
                    lines.Add(new Line { Time = new DateTime(ticks, DateTimeKind.Utc), Key = parts[1], TitleId = id });
                }
            }
            lines = lines.OrderByDescending(l => l.Time).ToList();
        }

        /// <summary>Puts a key at the top and writes the file now, on the calling thread: Silverdash may end next.</summary>
        public static void Record(string key, uint titleId)
        {
            lock (sync)
            {
                Read();
                lines.RemoveAll(l => l.Key == key);
                lines.Insert(0, new Line { Time = DateTime.UtcNow, Key = key, TitleId = titleId });
                if (lines.Count > Kept)
                {
                    lines.RemoveRange(Kept, lines.Count - Kept);
                }
                StringBuilder text = new StringBuilder();
                foreach (Line line in Enumerable.Reverse(lines))
                {
                    text.Append(line.Time.Ticks.ToString(CultureInfo.InvariantCulture)).Append('\t').Append(line.Key)
                        .Append('\t').Append(line.TitleId.ToString("X8")).Append('\n');
                }
                lock (AppStorage.Lock)
                {
                    AppStorage.WriteText(FileName, text.ToString());
                }
            }
            Log.Write("Recent: {0}", key);
        }

        /// <summary>Gives plugin titles when they were last played, from the lines.</summary>
        public static void MarkPlayed(IEnumerable<TitleEntry> titles)
        {
            Dictionary<string, Line> byKey = new Dictionary<string, Line>();
            foreach (Line line in Lines)
            {
                if (!byKey.ContainsKey(line.Key))
                {
                    byKey[line.Key] = line;
                }
            }
            foreach (TitleEntry title in titles)
            {
                Line line;
                if (byKey.TryGetValue(title.Key, out line))
                {
                    title.Played = new PlayedTitle { Name = title.Name, LastPlayed = line.Time.ToLocalTime() };
                }
            }
        }

        /// <summary>
        /// The profile's recent titles and Silverdash's lines together, newest first: a line's title or item where a
        /// running plugin still has it, and the profile's titles but those a plugin hides and those a line played as
        /// (an emulator's, played within a few minutes after its game's line).
        /// </summary>
        public static List<TitleEntry> Merge(IEnumerable<TitleEntry> profile, int count)
        {
            List<Line> all = Lines;
            List<KeyValuePair<DateTime, TitleEntry>> merged = new List<KeyValuePair<DateTime, TitleEntry>>();
            List<Line> shown = new List<Line>();
            foreach (Line line in all)
            {
                TitleEntry item = PluginRegistry.FindRecent(line.Key);
                if (item != null)
                {
                    merged.Add(new KeyValuePair<DateTime, TitleEntry>(line.Time, item));
                    shown.Add(line);
                }
            }
            foreach (TitleEntry title in profile)
            {
                if (title.TitleId != 0 && PluginRegistry.HidesPlayed(title.TitleId))
                {
                    continue;
                }
                DateTime played = title.LastPlayed.HasValue ? title.LastPlayed.Value.ToUniversalTime() : DateTime.MinValue;
                if (title.TitleId != 0 && shown.Any(l => l.TitleId == title.TitleId && played >= l.Time.AddMinutes(-1) &&
                                                         played <= l.Time.AddHours(12)))
                {
                    // Played as a plugin's title, which the line shows.
                    continue;
                }
                merged.Add(new KeyValuePair<DateTime, TitleEntry>(played, title));
            }
            return merged.OrderByDescending(p => p.Key).Select(p => p.Value).Distinct().Take(count).ToList();
        }
    }
}
