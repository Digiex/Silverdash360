// Steam and itch, whose installed games are read from files of their own.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using Silverdash360.Core;

namespace Silverdash360.Services.Sources
{
    /// <summary>
    /// Steam (SteamLibrary reads its files). A game starts by Steam's address, as from Steam's own library; with
    /// parameters of the user's, by Steam's program and -applaunch, which passes them on. Steam keeps a cover, a
    /// backdrop and an icon of each game.
    /// </summary>
    public sealed class SteamSource : GameSource
    {
        public const string SourceId = "steam";
        public const string Run = "steam://rungameid/";

        public override string Id { get { return SourceId; } }
        public override string Name { get { return "Steam"; } }
        public override char Prefix { get { return 'S'; } }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return ProgramIn(SteamLibrary.Folder(), "steam.exe");
        }

        public override bool IsInstalled(PcEnvironment pc)
        {
            return SteamLibrary.Folder() != null;
        }

        public override List<PcGame> Launchers(PcEnvironment pc)
        {
            List<PcGame> launchers = base.Launchers(pc);
            if (launchers.Count > 0)
            {
                // Steam's own screen for a TV, by its address; its icon is Steam's.
                launchers.Add(new PcGame
                {
                    Source = Id, Id = "bigpicture", Name = "Steam Big Picture", IsApp = true, Target = "steam://open/bigpicture",
                    IconProgram = launchers[0].Target,
                });
            }
            return launchers;
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            string program = LauncherProgram(pc);
            return SteamLibrary.Games().Select(game =>
            {
                string id = game.AppId.ToString(CultureInfo.InvariantCulture);
                return new PcGame
                {
                    Source = Id,
                    Id = id,
                    Name = game.Name,
                    Folder = game.Folder,
                    Target = Run + id,
                    ParametersTarget = program,
                    ParametersArguments = "-applaunch " + id,
                    Size = game.Size,
                    Updated = game.Updated,
                    LastPlayed = game.LastPlayed,
                    Cover = SteamLibrary.CoverFile(game.AppId),
                    Background = SteamLibrary.HeroFile(game.AppId),
                    Icon = SteamLibrary.IconFile(game.AppId),
                    // As before there were other sources: S over Steam's own number.
                    TitleId = PcTitles.OfSteam(game.AppId),
                };
            }).ToList();
        }

        public override string Stamp(PcEnvironment pc)
        {
            return SteamLibrary.Stamp();
        }
    }

    /// <summary>
    /// itch: each game installed in the app's own folder (AppData\itch\apps) has a receipt, .itch\receipt.json.gz,
    /// with its name and number. itch's games need no launcher: a game starts by its own program, the one named
    /// after its folder, or its largest. Games installed in another folder picked in the app aren't found.
    /// </summary>
    public sealed class ItchSource : GameSource
    {
        public override string Id { get { return "itch"; } }
        public override string Name { get { return "itch"; } }
        public override char Prefix { get { return 'I'; } }

        private static string Apps(PcEnvironment pc)
        {
            return Path.Combine(pc.Folder(PcEnvironment.AppData), "itch", "apps");
        }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return ProgramIn(Path.Combine(pc.Folder(PcEnvironment.LocalAppData), "itch"), "itch-setup.exe") ?? pc.ProtocolProgram("itch") ?? pc.ProtocolProgram("itchio");
        }

        public override bool IsInstalled(PcEnvironment pc)
        {
            return LauncherProgram(pc) != null || Directory.Exists(Apps(pc));
        }

        public override List<PcGame> Launchers(PcEnvironment pc)
        {
            List<PcGame> launchers = base.Launchers(pc);
            foreach (PcGame launcher in launchers)
            {
                // itch-setup starts the app that's installed, the newest of its versions.
                if (launcher.Target.EndsWith("itch-setup.exe", StringComparison.OrdinalIgnoreCase))
                {
                    launcher.Arguments = launcher.ParametersArguments = "--prefer-launch --appname itch";
                }
            }
            return launchers;
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            string apps = Apps(pc);
            if (!Directory.Exists(apps))
            {
                return games;
            }
            foreach (string folder in Directory.EnumerateDirectories(apps))
            {
                string receipt = Path.Combine(folder, ".itch", "receipt.json.gz");
                string name = Path.GetFileName(folder);
                string id = name;
                try
                {
                    if (File.Exists(receipt))
                    {
                        using (FileStream file = File.OpenRead(receipt))
                        using (GZipStream unzipped = new GZipStream(file, CompressionMode.Decompress))
                        using (JsonDocument document = JsonDocument.Parse(unzipped))
                        {
                            JsonElement game, value;
                            if (document.RootElement.TryGetProperty("game", out game) && game.ValueKind == JsonValueKind.Object)
                            {
                                if (game.TryGetProperty("title", out value) && value.ValueKind == JsonValueKind.String && value.GetString().Trim().Length > 0)
                                {
                                    name = value.GetString().Trim();
                                }
                                if (game.TryGetProperty("id", out value))
                                {
                                    id = value.ToString();
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Log.Write("itch: {0} unreadable: {1}", receipt, e.Message);
                }
                string program = MainProgram(folder);
                if (program != null)
                {
                    games.Add(new PcGame { Source = Id, Id = id, Name = name, Folder = folder }.Program(program, null, Path.GetDirectoryName(program)));
                }
            }
            return games;
        }

        public override string Stamp(PcEnvironment pc)
        {
            string apps = Apps(pc);
            return !Directory.Exists(apps) ? "" : string.Join("|", Directory.EnumerateDirectories(apps).Select(Path.GetFileName).OrderBy(f => f, StringComparer.Ordinal).ToArray());
        }
    }
}
