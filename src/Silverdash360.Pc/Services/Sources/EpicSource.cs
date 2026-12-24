using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using Silverdash360.Core;

namespace Silverdash360.Services.Sources
{
    /// <summary>
    /// The Epic Games Store: a manifest for each install, an .item file of JSON in
    /// ProgramData\Epic\EpicGamesLauncher\Data\Manifests. A game starts by the launcher's own address, so the launcher
    /// signs it in and updates it as from its own library. The launcher keeps no covers on the PC.
    /// </summary>
    public sealed class EpicSource : GameSource
    {
        public override string Id { get { return "epic"; } }
        public override string Name { get { return "Epic Games"; } }
        protected override string LauncherName { get { return "Epic Games Launcher"; } }
        public override char Prefix { get { return 'E'; } }

        private static string Manifests(PcEnvironment pc)
        {
            return Path.Combine(pc.Folder(PcEnvironment.ProgramData), "Epic", "EpicGamesLauncher", "Data", "Manifests");
        }

        protected override string LauncherProgram(PcEnvironment pc)
        {
            return pc.ProtocolProgram("com.epicgames.launcher");
        }

        public override bool IsInstalled(PcEnvironment pc)
        {
            return LauncherProgram(pc) != null || Directory.Exists(Manifests(pc));
        }

        public override List<PcGame> Games(PcEnvironment pc)
        {
            List<PcGame> games = new List<PcGame>();
            string folder = Manifests(pc);
            if (!Directory.Exists(folder))
            {
                return games;
            }
            Dictionary<string, string[]> pictures = Pictures(pc);
            foreach (string file in Directory.EnumerateFiles(folder, "*.item"))
            {
                try
                {
                    using (JsonDocument document = JsonDocument.Parse(File.ReadAllText(file)))
                    {
                        PcGame game = Read(document.RootElement, File.GetLastWriteTimeUtc(file));
                        if (game != null && !games.Any(g => g.Id == game.Id))
                        {
                            string[] found;
                            if (pictures.TryGetValue(Text(document.RootElement, "CatalogItemId"), out found))
                            {
                                game.CoverUrl = found[0];
                                game.BackgroundUrl = found[1];
                            }
                            games.Add(game);
                        }
                    }
                }
                catch (Exception e)
                {
                    // One the launcher is writing now, or damaged: the others are still listed.
                    Log.Write("Epic: {0} unreadable: {1}", Path.GetFileName(file), e.Message);
                }
            }
            return games;
        }

        // The launcher's catalogue of what the account has (Data\Catalog\catcache.bin, JSON in base64): for each item,
        // where Epic's servers have its tall box front and its wide picture. The pictures themselves aren't on the PC.
        private static Dictionary<string, string[]> Pictures(PcEnvironment pc)
        {
            Dictionary<string, string[]> pictures = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            string file = Path.Combine(pc.Folder(PcEnvironment.ProgramData), "Epic", "EpicGamesLauncher", "Data", "Catalog", "catcache.bin");
            try
            {
                if (!File.Exists(file))
                {
                    return pictures;
                }
                using (JsonDocument document = JsonDocument.Parse(Convert.FromBase64String(File.ReadAllText(file).Trim())))
                {
                    if (document.RootElement.ValueKind != JsonValueKind.Array)
                    {
                        return pictures;
                    }
                    foreach (JsonElement item in document.RootElement.EnumerateArray())
                    {
                        JsonElement images;
                        string id = item.ValueKind == JsonValueKind.Object ? Text(item, "id") : "";
                        if (id.Length == 0 || !item.TryGetProperty("keyImages", out images) || images.ValueKind != JsonValueKind.Array)
                        {
                            continue;
                        }
                        string[] found = new string[2];
                        foreach (JsonElement image in images.EnumerateArray())
                        {
                            string type = Text(image, "type"), url = Text(image, "url");
                            if (url.Length == 0)
                            {
                                continue;
                            }
                            if (type == "DieselGameBoxTall")
                            {
                                found[0] = url;
                            }
                            else if (type == "DieselGameBox" || (type == "DieselGameBoxWide" && found[1] == null))
                            {
                                found[1] = url;
                            }
                        }
                        if (found[0] != null || found[1] != null)
                        {
                            pictures[id] = found;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Epic: its catalogue's pictures unreadable: {0}", e.Message);
            }
            return pictures;
        }

        private PcGame Read(JsonElement item, DateTime written)
        {
            string app = Text(item, "AppName");
            string name = Text(item, "DisplayName");
            string location = Text(item, "InstallLocation").Replace('/', '\\');
            // An add-on has a manifest of its own, naming the game it belongs to; so has the Unreal Engine, which is no
            // game.
            string main = Text(item, "MainGameAppName");
            string categories = "";
            JsonElement list;
            if (item.TryGetProperty("AppCategories", out list) && list.ValueKind == JsonValueKind.Array)
            {
                categories = string.Join(",", list.EnumerateArray().Select(c => c.ToString()).ToArray());
            }
            if (app.Length == 0 || name.Trim().Length == 0 || Flag(item, "bIsIncompleteInstall") || (main.Length > 0 && main != app) ||
                (categories.Length > 0 && categories.IndexOf("games", StringComparison.OrdinalIgnoreCase) < 0))
            {
                return null;
            }
            string executable = Text(item, "LaunchExecutable").Replace('/', '\\');
            long size = 0;
            JsonElement installSize;
            if (item.TryGetProperty("InstallSize", out installSize) && installSize.ValueKind == JsonValueKind.Number)
            {
                installSize.TryGetInt64(out size);
            }
            return new PcGame
            {
                Source = Id,
                Id = app,
                Name = name.Trim(),
                Folder = location.Length > 0 ? location : null,
                Target = "com.epicgames.launcher://apps/" +
                         Uri.EscapeDataString(Text(item, "CatalogNamespace") + ":" + Text(item, "CatalogItemId") + ":" + app) + "?action=launch&silent=true",
                IconProgram = location.Length > 0 && executable.Length > 0 ? Path.Combine(location, executable) : null,
                Size = size,
                Updated = written,
            };
        }

        private static string Text(JsonElement item, string name)
        {
            JsonElement value;
            return item.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.String ? value.GetString() : "";
        }

        private static bool Flag(JsonElement item, string name)
        {
            JsonElement value;
            return item.TryGetProperty(name, out value) && value.ValueKind == JsonValueKind.True;
        }

        public override string Stamp(PcEnvironment pc)
        {
            string folder = Manifests(pc);
            return !Directory.Exists(folder) ? "" : string.Join("|", Directory.EnumerateFiles(folder, "*.item").Select(
                f => Path.GetFileName(f) + File.GetLastWriteTimeUtc(f).Ticks.ToString(CultureInfo.InvariantCulture)).OrderBy(f => f, StringComparer.Ordinal).ToArray());
        }
    }
}
