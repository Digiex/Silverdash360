using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Silverdash360.Services
{
    /// <summary>
    /// Title IDs for a PC's games and apps, which the library, the shelves and
    /// the pages know titles by, and when each was last started from here.
    /// </summary>
    public static class PcTitles
    {
        private const uint SteamPrefix = 0x53000000; // S, over Steam's app ID
        private const uint FilePrefix = 0x57000000;  // W, over 24 bits of the path's hash
        private const uint IdBits = 0x00FFFFFF;

        private const string PlayedFile = "pc-played.txt";
        private static readonly object playedLock = new object();

        public static uint OfSteam(uint appId)
        {
            return SteamPrefix | (appId & IdBits);
        }

        /// <summary>For an added .exe or .lnk, by its path; the same each time.</summary>
        public static uint OfFile(string path)
        {
            // FNV-1a, folded to 24 bits.
            uint hash = 2166136261;
            foreach (char c in path.ToLowerInvariant())
            {
                hash = unchecked((hash ^ c) * 16777619);
            }
            return FilePrefix | ((hash >> 24) ^ (hash & IdBits));
        }

        /// <summary>Notes that a title was started now.</summary>
        public static void Played(uint titleId)
        {
            lock (playedLock)
            {
                Dictionary<uint, DateTime> times = Times();
                times[titleId] = DateTime.UtcNow;
                AppStorage.WriteText(PlayedFile, string.Join("\n", times.OrderByDescending(t => t.Value).Select(
                    t => t.Key.ToString("X8") + "\t" + t.Value.Ticks.ToString(CultureInfo.InvariantCulture)).ToArray()));
            }
        }

        /// <summary>When titles were last started from here, UTC.</summary>
        public static Dictionary<uint, DateTime> Times()
        {
            Dictionary<uint, DateTime> times = new Dictionary<uint, DateTime>();
            lock (playedLock)
            {
                foreach (string line in (AppStorage.ReadText(PlayedFile) ?? "").Split('\n'))
                {
                    string[] parts = line.Split('\t');
                    uint id;
                    long ticks;
                    if (parts.Length == 2 && uint.TryParse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out id) &&
                        long.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out ticks) &&
                        ticks > 0 && ticks < DateTime.MaxValue.Ticks)
                    {
                        times[id] = new DateTime(ticks, DateTimeKind.Utc);
                    }
                }
            }
            return times;
        }
    }
}
