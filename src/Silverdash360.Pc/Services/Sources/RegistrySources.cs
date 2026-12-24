// The launchers whose installed games are found in the registry: GOG, the EA app, Ubisoft Connect, Battle.net, the
// Rockstar Games Launcher and Amazon Games (docs/pc.md, "Where games come from").
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Silverdash360.Core;

namespace Silverdash360.Services.Sources
{
    /// <summary>
    /// GOG: a registry key for each installed game, under GOG.com\Games, whether GOG Galaxy or the game's own
    /// installer put it there. A game starts as its shortcut does, by its own program: GOG's games need no launcher.
    /// </summary>
    public sealed class GogSource : GameSource
    {
        private const string GamesKey = @"HKLM\SOFTWARE\WOW6432Node\GOG.com\Games";

        public override string Id { get { return "gog"; } }
        public override string Name { get { return "GOG"; } }
        protected override string LauncherName { get { return "GOG Galaxy"; } }
        public override char Prefix { get { return 'G'; } }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return ProgramIn(pc.RegistryValue(@"HKLM\SOFTWARE\WOW6432Node\GOG.com\GalaxyClient\paths", "client"), "GalaxyClient.exe") ??
                   pc.ProtocolProgram("goggalaxy");
        }

        public override bool IsInstalled(PcEnvironment pc)
        {
            return LauncherProgram(pc) != null || pc.RegistryKeys(GamesKey).Count > 0;
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            foreach (string id in pc.RegistryKeys(GamesKey))
            {
                string key = GamesKey + "\\" + id;
                string name = pc.RegistryValue(key, "gameName");
                string program = pc.RegistryValue(key, "exe");
                // The path as it's started and its folder taken, without the quotes or spaces some installers put round it.
                program = program != null ? program.Trim().Trim('"') : null;
                // An add-on names the game it depends on. What's there in place of a program's path (a value of
                // another kind, say) is no game to start.
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(program) || !PcGame.IsFile(program) ||
                    !string.IsNullOrWhiteSpace(pc.RegistryValue(key, "dependsOn")))
                {
                    continue;
                }
                string working = pc.RegistryValue(key, "workingDir");
                games.Add(new PcGame { Source = Id, Id = id, Name = name.Trim(), Folder = pc.RegistryValue(key, "path") }
                    .Program(program, pc.RegistryValue(key, "launchParam"), string.IsNullOrWhiteSpace(working) ? Path.GetDirectoryName(program) : working));
            }
            return games;
        }

        public override string Stamp(PcEnvironment pc)
        {
            return KeysStamp(pc, GamesKey);
        }
    }

    /// <summary>
    /// The EA app (and Origin before it): each game is among Windows' installed programs with EA's own uninstaller
    /// (in Common Files\EAInstaller), and has __Installer\installerdata.xml in its folder with the IDs the app knows
    /// it by. A game starts by the app's address with its ID, or by its own program when the file gives no ID.
    /// </summary>
    public sealed class EaSource : GameSource
    {
        public override string Id { get { return "ea"; } }
        public override string Name { get { return "EA app"; } }
        public override char Prefix { get { return 'O'; } }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            string program = pc.RegistryValue(@"HKLM\SOFTWARE\Electronic Arts\EA Desktop", "LauncherAppPath") ??
                             pc.RegistryValue(@"HKLM\SOFTWARE\WOW6432Node\Electronic Arts\EA Desktop", "LauncherAppPath");
            return program != null && File.Exists(program) ? program : null;
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            foreach (Installed installed in InstalledPrograms(pc))
            {
                if (installed.Uninstall.IndexOf(@"\EAInstaller\", StringComparison.OrdinalIgnoreCase) < 0 || installed.Folder.Length == 0 ||
                    games.Any(g => PcGame.FolderKey(g.Folder) == PcGame.FolderKey(installed.Folder)))
                {
                    continue;
                }
                string content = null;
                string program = null;
                try
                {
                    string data = Path.Combine(installed.Folder, "__Installer", "installerdata.xml");
                    if (File.Exists(data))
                    {
                        XDocument document = XDocument.Load(data);
                        content = document.Descendants().Where(e => e.Name.LocalName == "contentID").Select(e => e.Value.Trim()).FirstOrDefault(v => v.Length > 0);
                        // Such as [HKEY_LOCAL_MACHINE\SOFTWARE\Some\Game\Install Dir]Game.exe: the key's value is the folder.
                        string path = document.Descendants().Where(e => e.Name.LocalName == "filePath").Select(e => e.Value.Trim()).FirstOrDefault(v => v.Length > 0);
                        if (path != null)
                        {
                            program = ProgramIn(installed.Folder, path.Substring(path.LastIndexOf(']') + 1).TrimStart('\\'));
                        }
                    }
                }
                catch (Exception e)
                {
                    Log.Write("EA app: {0}'s installer data is unreadable: {1}", installed.Key, e.Message);
                }
                program = program ?? MainProgram(installed.Folder);
                PcGame game = new PcGame { Source = Id, Id = content ?? installed.Key, Name = installed.Name, Folder = installed.Folder };
                if (content != null)
                {
                    game.Target = "origin2://game/launch?offerIds=" + Uri.EscapeDataString(content);
                    game.IconProgram = program;
                }
                else if (program != null)
                {
                    game.Program(program, null, Path.GetDirectoryName(program));
                }
                else
                {
                    continue;
                }
                games.Add(game);
            }
            return games;
        }
    }

    /// <summary>
    /// Ubisoft Connect: a registry key for each install, named by the game's number, under Ubisoft\Launcher\Installs.
    /// The game's name is the one Windows lists it by ("Uplay Install" and the number), else its folder's. A game
    /// starts by the launcher's address with its number.
    /// </summary>
    public sealed class UbisoftSource : GameSource
    {
        private const string LauncherKey = @"HKLM\SOFTWARE\WOW6432Node\Ubisoft\Launcher";
        private const string Listed = "Uplay Install ";

        public override string Id { get { return "ubisoft"; } }
        public override string Name { get { return "Ubisoft Connect"; } }
        public override char Prefix { get { return 'U'; } }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return ProgramIn(pc.RegistryValue(LauncherKey, "InstallDir"), "UbisoftConnect.exe", "upc.exe", "Uplay.exe");
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            Dictionary<string, string> names = InstalledPrograms(pc).Where(i => i.Key.StartsWith(Listed, StringComparison.OrdinalIgnoreCase))
                .GroupBy(i => i.Key.Substring(Listed.Length).Trim()).ToDictionary(g => g.Key, g => g.First().Name);
            foreach (string id in pc.RegistryKeys(LauncherKey + @"\Installs"))
            {
                string folder = (pc.RegistryValue(LauncherKey + @"\Installs\" + id, "InstallDir") ?? "").Replace('/', '\\').TrimEnd('\\');
                // A folder's whole path: a value of another kind there is no install.
                if (!PcGame.IsFile(folder + "\\"))
                {
                    continue;
                }
                string name;
                bool listed = names.TryGetValue(id, out name);
                if (!listed)
                {
                    name = Path.GetFileName(folder);
                }
                games.Add(new PcGame
                {
                    Source = Id, Id = id, Name = name, NameIsFolder = !listed, Folder = folder, Target = "uplay://launch/" + id + "/0", IconProgram = MainProgram(folder),
                });
            }
            return games;
        }

        public override string Stamp(PcEnvironment pc)
        {
            return KeysStamp(pc, LauncherKey + @"\Installs");
        }
    }

    /// <summary>
    /// Battle.net: each game is among Windows' installed programs with Blizzard's uninstaller, which names the game
    /// (--uid=). A game the table below knows starts through Battle.net's own program; another opens in Battle.net,
    /// where Play starts it.
    /// </summary>
    public sealed class BattleNetSource : GameSource
    {
        // The name a game installs under, and the one Battle.net starts it by.
        private static readonly Dictionary<string, string> Codes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "wow", "WoW" }, { "wow_classic", "WoWC" }, { "d3", "D3" }, { "fenris", "Fen" }, { "hs_beta", "WTCG" }, { "heroes", "Hero" },
            { "s1", "S1" }, { "s2", "S2" }, { "w3", "W3" }, { "prometheus", "Pro" }, { "osi", "OSI" }, { "anbs", "ANBS" }, { "viper", "VIPR" },
            { "odin", "ODIN" }, { "lazarus", "LAZR" }, { "zeus", "ZEUS" }, { "wlby", "WLBY" }, { "rtro", "RTRO" }, { "fore", "FORE" }, { "auks", "AUKS" },
        };

        private static readonly Regex Uid = new Regex(@"--uid=""?([A-Za-z0-9_]+)", RegexOptions.IgnoreCase);

        public override string Id { get { return "battlenet"; } }
        public override string Name { get { return "Battle.net"; } }
        public override char Prefix { get { return 'B'; } }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return InstalledPrograms(pc).Where(i => i.Name == "Battle.net").Select(i => ProgramIn(i.Folder, "Battle.net.exe")).FirstOrDefault(p => p != null) ??
                   pc.ProtocolProgram("battlenet");
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            string launcher = LauncherProgram(pc);
            foreach (Installed installed in InstalledPrograms(pc))
            {
                Match uid = Uid.Match(installed.Uninstall);
                if (!uid.Success || installed.Uninstall.IndexOf("Battle.net", StringComparison.OrdinalIgnoreCase) < 0 ||
                    uid.Groups[1].Value.StartsWith("battle", StringComparison.OrdinalIgnoreCase) || games.Any(g => g.Id == uid.Groups[1].Value))
                {
                    continue;
                }
                string id = uid.Groups[1].Value;
                string code;
                PcGame game = new PcGame { Source = Id, Id = id, Name = installed.Name, Folder = installed.Folder, IconProgram = MainProgram(installed.Folder) };
                if (launcher != null && Codes.TryGetValue(id, out code))
                {
                    game.Target = launcher;
                    game.Arguments = "--exec=\"launch " + code + "\"";
                    game.WorkingFolder = Path.GetDirectoryName(launcher);
                }
                else
                {
                    game.Target = "battlenet://" + id;
                }
                games.Add(game);
            }
            return games;
        }
    }

    /// <summary>
    /// The Rockstar Games Launcher: a registry key for each game, named after it, under Rockstar Games, with its
    /// folder. A game starts through the launcher (-launchTitleInFolder), which signs in and starts it. A game of
    /// Rockstar's that Steam or Epic installed has its folder under another name there, and is left to that store.
    /// </summary>
    public sealed class RockstarSource : GameSource
    {
        private const string Key = @"HKLM\SOFTWARE\WOW6432Node\Rockstar Games";
        private static readonly string[] NotGames = { "Launcher", "Rockstar Games Social Club" };

        public override string Id { get { return "rockstar"; } }
        public override string Name { get { return "Rockstar Games"; } }
        protected override string LauncherName { get { return "Rockstar Games Launcher"; } }
        public override char Prefix { get { return 'R'; } }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return ProgramIn(pc.RegistryValue(Key + @"\Launcher", "InstallFolder"), "Launcher.exe");
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            string launcher = LauncherProgram(pc);
            foreach (string name in pc.RegistryKeys(Key))
            {
                string folder = (pc.RegistryValue(Key + "\\" + name, "InstallFolder") ?? "").TrimEnd('\\');
                if (launcher == null || folder.Length == 0 || NotGames.Contains(name, StringComparer.OrdinalIgnoreCase) || !Directory.Exists(folder))
                {
                    continue;
                }
                PcGame game = new PcGame { Source = Id, Id = name, Name = name, Folder = folder, IconProgram = MainProgram(folder) };
                game.Target = game.ParametersTarget = launcher;
                game.Arguments = game.ParametersArguments = "-launchTitleInFolder \"" + folder + "\"";
                game.WorkingFolder = Path.GetDirectoryName(launcher);
                games.Add(game);
            }
            return games;
        }

        public override string Stamp(PcEnvironment pc)
        {
            return KeysStamp(pc, Key);
        }
    }

    /// <summary>
    /// Amazon Games: each game is among this user's installed programs with Amazon's "Game Remover", which names the
    /// game's ID (-p). A game starts by the launcher's address with that ID.
    /// </summary>
    public sealed class AmazonSource : GameSource
    {
        private static readonly Regex Product = new Regex(@"-p\s+""?([A-Za-z0-9.\-]+)", RegexOptions.IgnoreCase);

        public override string Id { get { return "amazon"; } }
        public override string Name { get { return "Amazon Games"; } }
        public override char Prefix { get { return 'A'; } }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return ProgramIn(Path.Combine(pc.Folder(PcEnvironment.LocalAppData), "Amazon Games", "App"), "Amazon Games.exe") ?? pc.ProtocolProgram("amazon-games");
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            foreach (Installed installed in InstalledPrograms(pc))
            {
                Match product = Product.Match(installed.Uninstall);
                if (installed.Uninstall.IndexOf("Amazon Game Remover", StringComparison.OrdinalIgnoreCase) < 0 || !product.Success ||
                    games.Any(g => g.Id == product.Groups[1].Value))
                {
                    continue;
                }
                games.Add(new PcGame
                {
                    Source = Id, Id = product.Groups[1].Value, Name = installed.Name, Folder = installed.Folder,
                    Target = "amazon-games://play/" + product.Groups[1].Value, IconProgram = MainProgram(installed.Folder),
                });
            }
            return games;
        }
    }
}
