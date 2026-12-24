using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;

namespace Silverdash360.Services.Sources
{
    /// <summary>
    /// Every place a PC's games and apps come from, in the order they're asked, and what they found together: a game
    /// two of them have is listed once, as the earlier one's. Each can be switched off in Settings.
    /// </summary>
    public static class GameSources
    {
        /// <summary>The sources, the earlier ones first when two have the same game.</summary>
        public static readonly IGameSource[] All =
        {
            new SteamSource(), new EpicSource(), new GogSource(), new EaSource(), new UbisoftSource(), new BattleNetSource(),
            new RockstarSource(), new AmazonSource(), new ItchSource(), new XboxSource(), new StoreAppsSource(),
        };

        /// <summary>The setting for listing the launchers themselves among the apps.</summary>
        public const string LaunchersId = "launchers";

        /// <summary>The letter the launchers' own title IDs start with.</summary>
        public const char LauncherPrefix = 'L';

        private const string SettingPrefix = "pc.source.";

        /// <summary>Whether a source (or the launchers) is switched on: all are until switched off.</summary>
        public static bool IsOn(string id)
        {
            return Settings.ReadNow(SettingPrefix + id) != "0";
        }

        public static void SetOn(string id, bool on)
        {
            Settings.SetBool(SettingPrefix + id, on);
        }

        public static IGameSource Find(string id)
        {
            return All.FirstOrDefault(s => s.Id == id);
        }

        /// <summary>What a scan found.</summary>
        public sealed class Found
        {
            /// <summary>The games and apps to list, launchers among them, each with its title ID.</summary>
            public List<PcGame> Games = new List<PcGame>();
            /// <summary>How many each source gave, by its id; LaunchersId for the launchers.</summary>
            public Dictionary<string, int> Counts = new Dictionary<string, int>();
            /// <summary>How many were left out as another source's game.</summary>
            public int Duplicates;
            /// <summary>How long each source took, in milliseconds.</summary>
            public Dictionary<string, long> Ms = new Dictionary<string, long>();
        }

        /// <summary>
        /// Asks the sources that are on. A game in a folder an earlier source's game is in, or with its name, is the
        /// same game and left out; so is one a source lists twice. A name with no letter or digit in it is nobody's
        /// to compare. Two games of a source whose IDs give one title ID both stay, each with an ID of its own
        /// (Unique). Reads files: on a background thread.
        /// </summary>
        public static Found Collect(PcEnvironment pc, Func<string, bool> isOn)
        {
            Found found = new Found();
            Dictionary<string, string> folders = new Dictionary<string, string>();
            Dictionary<string, string> names = new Dictionary<string, string>();
            Dictionary<uint, PcGame> ids = new Dictionary<uint, PcGame>();
            foreach (IGameSource source in All)
            {
                found.Counts[source.Id] = 0;
                if (!isOn(source.Id))
                {
                    continue;
                }
                List<PcGame> games;
                long started = Environment.TickCount64;
                try
                {
                    games = source.Games(pc);
                }
                catch (Exception e)
                {
                    Log.Write("{0}'s games can't be read: {1}", source.Name, e.Message);
                    continue;
                }
                List<PcGame> listed = new List<PcGame>();
                foreach (PcGame game in games)
                {
                    string folder = PcGame.FolderKey(game.Folder);
                    string key = PcGame.NameKey(game.Name);
                    string name = key.Length > 0 ? (game.IsApp ? "app:" : "game:") + key : null;
                    string other;
                    if ((folder != null && folders.TryGetValue(folder, out other) && other != source.Id) ||
                        (name != null && names.TryGetValue(name, out other) && other != source.Id))
                    {
                        found.Duplicates++;
                        continue;
                    }
                    if (listed.Any(l => string.Equals(l.Id, game.Id, StringComparison.OrdinalIgnoreCase)))
                    {
                        // The same game twice in one source's records.
                        continue;
                    }
                    if (folder != null)
                    {
                        folders[folder] = source.Id;
                    }
                    if (name != null)
                    {
                        names[name] = source.Id;
                    }
                    listed.Add(game);
                }
                Unique(source, listed, ids);
                found.Games.AddRange(listed);
                found.Counts[source.Id] = listed.Count;
                found.Ms[source.Id] = Environment.TickCount64 - started;
            }
            found.Counts[LaunchersId] = 0;
            long launchersStarted = Environment.TickCount64;
            if (isOn(LaunchersId))
            {
                foreach (IGameSource source in All)
                {
                    try
                    {
                        foreach (PcGame launcher in source.Launchers(pc))
                        {
                            launcher.IsApp = true;
                            launcher.TitleId = PcTitles.Of(LauncherPrefix, source.Id + ":" + launcher.Id);
                            if (!ids.ContainsKey(launcher.TitleId))
                            {
                                ids[launcher.TitleId] = launcher;
                                found.Games.Add(launcher);
                                found.Counts[LaunchersId]++;
                            }
                            else
                            {
                                Log.Write("{0}'s launcher has a title ID another has, and isn't listed", source.Name);
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Write("{0}'s launcher can't be found: {1}", source.Name, e.Message);
                    }
                }
            }
            found.Ms[LaunchersId] = Environment.TickCount64 - launchersStarted;
            return found;
        }

        // Gives each of a source's games its title ID. A title ID has 24 bits of a hash of the game's ID, so two
        // games can come to one: the one whose ID sorts first then keeps it, whatever order the source lists them
        // in, and the other gets the hash of its ID with a number after it, the first that's free. Which is the same
        // each time while the same games are installed, so what the user set for either stays with it.
        private static void Unique(IGameSource source, List<PcGame> games, Dictionary<uint, PcGame> ids)
        {
            foreach (PcGame game in games.OrderBy(g => g.Id, StringComparer.Ordinal))
            {
                if (game.TitleId == 0)
                {
                    game.TitleId = PcTitles.Of(source.Prefix, game.Id);
                }
                for (int again = 1; ids.ContainsKey(game.TitleId); again++)
                {
                    uint taken = game.TitleId;
                    game.TitleId = PcTitles.Of(source.Prefix, game.Id + "\u0001" + again);
                    if (again == 1)
                    {
                        Log.Write("{0}: two games have the title ID {1:X8}; one of them is listed as {2:X8}", source.Name, taken, game.TitleId);
                    }
                }
                ids[game.TitleId] = game;
            }
        }

        /// <summary>Changes when any source that's on has something installed or removed.</summary>
        public static string Stamp(PcEnvironment pc)
        {
            List<string> stamps = new List<string>();
            foreach (IGameSource source in All)
            {
                try
                {
                    stamps.Add(source.Id + "=" + (IsOn(source.Id) ? source.Stamp(pc) : "off"));
                }
                catch (Exception e)
                {
                    stamps.Add(source.Id + "!" + e.GetType().Name);
                }
            }
            return string.Join("\n", stamps.ToArray());
        }
    }
}
