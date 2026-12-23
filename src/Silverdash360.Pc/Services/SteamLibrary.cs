using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Silverdash360.Core;

namespace Silverdash360.Services
{
    /// <summary>
    /// The games Steam has installed, read from Steam's own files: its folder
    /// from the registry, its library folders from
    /// steamapps\libraryfolders.vdf, a game from each steamapps\appmanifest
    /// file there, and pictures from appcache\librarycache. Nothing is asked
    /// of Steam's servers, and nothing of Steam's is written. Steam needn't be
    /// running.
    /// </summary>
    public static class SteamLibrary
    {
        public sealed class Game
        {
            public uint AppId;
            public string Name;
            /// <summary>The game's folder.</summary>
            public string Folder;
            public long Size;
            public DateTime Updated;
            /// <summary>UTC; null when it hasn't been played.</summary>
            public DateTime? LastPlayed;
        }

        // appmanifest's StateFlags: the game is all there, whether or not it has an update to get.
        private const uint FullyInstalled = 4;

        // What Steam installs beside games, which starts nothing.
        private static readonly HashSet<uint> NotGames = new HashSet<uint> { 228980 /* Steamworks Common Redistributables */ };

        /// <summary>Steam's folder, or null when it isn't installed.</summary>
        public static string Folder()
        {
            string folder = PcOptions.SteamFolder;
            if (string.IsNullOrEmpty(folder))
            {
                Sources.PcEnvironment pc = Sources.PcEnvironment.Current;
                folder = pc.RegistryValue(@"HKCU\Software\Valve\Steam", "SteamPath") ??
                         pc.RegistryValue(@"HKLM\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath");
            }
            if (string.IsNullOrEmpty(folder))
            {
                return null;
            }
            folder = Path.GetFullPath(folder);
            return Directory.Exists(folder) ? folder : null;
        }

        /// <summary>The folders games are installed in, Steam's own first; ones on a drive that isn't there now are left out.</summary>
        private static List<string> LibraryFolders(string steam)
        {
            List<string> folders = new List<string> { steam };
            Vdf root = null;
            try
            {
                root = Vdf.Read(Path.Combine(steam, "steamapps", "libraryfolders.vdf"));
            }
            catch (Exception e)
            {
                Log.Write("Steam: its library folders are unreadable: {0}", e.Message);
            }
            foreach (Vdf library in root != null ? root.Children : new List<Vdf>())
            {
                // A folder's path is its "path", or in files of older Steams its value.
                string path = library.Children.Count > 0 ? library.Get("path") : library.Value;
                uint number;
                if (uint.TryParse(library.Key, out number) && !string.IsNullOrEmpty(path))
                {
                    folders.Add(path);
                }
            }
            List<string> there = new List<string>();
            foreach (string folder in folders)
            {
                try
                {
                    string full = Path.GetFullPath(folder).TrimEnd('\\');
                    if (Directory.Exists(Path.Combine(full, "steamapps")) && !there.Contains(full, StringComparer.OrdinalIgnoreCase))
                    {
                        there.Add(full);
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Steam: the library folder {0} can't be used: {1}", folder, e.Message);
                }
            }
            return there;
        }

        private static IEnumerable<string> Manifests(string steam)
        {
            return LibraryFolders(steam).SelectMany(f => Directory.EnumerateFiles(Path.Combine(f, "steamapps"), "appmanifest_*.acf"));
        }

        /// <summary>The installed games; empty without Steam.</summary>
        public static List<Game> Games()
        {
            Dictionary<uint, Game> games = new Dictionary<uint, Game>();
            string steam = Folder();
            if (steam == null)
            {
                return new List<Game>();
            }
            foreach (string manifest in Manifests(steam))
            {
                try
                {
                    Game game = Read(manifest);
                    if (game != null && !games.ContainsKey(game.AppId))
                    {
                        games[game.AppId] = game;
                    }
                }
                catch (Exception e)
                {
                    // One being written by Steam now, or damaged: the others are still shown.
                    Log.Write("Steam: {0} unreadable: {1}", manifest, e.Message);
                }
            }
            return games.Values.ToList();
        }

        private static Game Read(string manifest)
        {
            Vdf app = Vdf.Read(manifest);
            uint appId;
            uint state;
            if (app == null || !uint.TryParse(app.Get("appid"), out appId) || appId == 0 || NotGames.Contains(appId) ||
                !uint.TryParse(app.Get("StateFlags"), out state) || (state & FullyInstalled) == 0)
            {
                return null;
            }
            string name = app.Get("name");
            if (string.IsNullOrWhiteSpace(name) || name.StartsWith("Proton ", StringComparison.Ordinal) ||
                name.StartsWith("Steam Linux Runtime", StringComparison.Ordinal))
            {
                return null;
            }
            long size;
            long.TryParse(app.Get("SizeOnDisk"), NumberStyles.Integer, CultureInfo.InvariantCulture, out size);
            return new Game
            {
                AppId = appId,
                Name = name.Trim(),
                Folder = Path.Combine(Path.GetDirectoryName(manifest), "common", app.Get("installdir") ?? ""),
                Size = size,
                Updated = Time(app.Get("LastUpdated")) ?? File.GetLastWriteTimeUtc(manifest),
                LastPlayed = Time(app.Get("LastPlayed")),
            };
        }

        private static DateTime? Time(string unixSeconds)
        {
            long seconds;
            return long.TryParse(unixSeconds, NumberStyles.Integer, CultureInfo.InvariantCulture, out seconds) && seconds > 0 &&
                   seconds < 253402300800
                ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime : (DateTime?)null;
        }

        /// <summary>Changes when a game is installed, removed, updated or played: the manifests and their times.</summary>
        public static string Stamp()
        {
            string steam = Folder();
            return steam == null ? "" : string.Join("\n", Manifests(steam).Select(
                m => m + "|" + File.GetLastWriteTimeUtc(m).Ticks.ToString(CultureInfo.InvariantCulture)).OrderBy(m => m, StringComparer.Ordinal).ToArray());
        }

        // Pictures by use, best first. Steam keeps them in the game's folder, or each in a folder of its own there.
        private static readonly string[] Covers = { "library_600x900.jpg", "library_capsule.jpg", "library_600x900_2x.jpg", "header.jpg", "library_header.jpg" };
        private static readonly string[] Heroes = { "library_hero.jpg", "library_hero_2x.jpg", "header.jpg", "library_header.jpg" };

        /// <summary>The files of a game's cover and backdrop, or null.</summary>
        public static string CoverFile(uint appId) { return Picture(appId, Covers); }
        public static string HeroFile(uint appId) { return Picture(appId, Heroes); }

        /// <summary>The file of the game's small icon: the picture named after its own hash.</summary>
        public static string IconFile(uint appId)
        {
            string folder = ArtFolder(appId);
            return folder == null ? null : Directory.EnumerateFiles(folder, "*.jpg")
                .FirstOrDefault(f => Path.GetFileNameWithoutExtension(f).Length == 40 && Path.GetFileNameWithoutExtension(f).All(Uri.IsHexDigit));
        }

        private static string ArtFolder(uint appId)
        {
            string steam = Folder();
            string folder = steam == null ? null : Path.Combine(steam, "appcache", "librarycache", appId.ToString(CultureInfo.InvariantCulture));
            return folder != null && Directory.Exists(folder) ? folder : null;
        }

        private static string Picture(uint appId, string[] names)
        {
            string folder = ArtFolder(appId);
            if (folder == null)
            {
                return null;
            }
            List<string> files = Directory.EnumerateFiles(folder, "*.jpg", SearchOption.AllDirectories).ToList();
            foreach (string name in names)
            {
                string file = files.FirstOrDefault(f => string.Equals(Path.GetFileName(f), name, StringComparison.OrdinalIgnoreCase));
                if (file != null)
                {
                    return file;
                }
            }
            return null;
        }

        /// <summary>The Steam account used last: its ID and the name it shows; false when there's none.</summary>
        public static bool User(out ulong id, out string name)
        {
            id = 0;
            name = null;
            string steam = Folder();
            Vdf users = steam == null ? null : Vdf.Read(Path.Combine(steam, "config", "loginusers.vdf"));
            long latest = -1;
            foreach (Vdf user in users != null ? users.Children : new List<Vdf>())
            {
                ulong user64;
                long time;
                long.TryParse(user.Get("Timestamp"), NumberStyles.Integer, CultureInfo.InvariantCulture, out time);
                if (user.Get("MostRecent") == "1")
                {
                    time = long.MaxValue;
                }
                if (time > latest && ulong.TryParse(user.Key, out user64) && !string.IsNullOrEmpty(user.Get("PersonaName")))
                {
                    latest = time;
                    id = user64;
                    name = user.Get("PersonaName");
                }
            }
            return name != null;
        }

        /// <summary>The account's picture, or null.</summary>
        public static byte[] Avatar(ulong id)
        {
            string steam = Folder();
            string file = steam == null ? null : Path.Combine(steam, "config", "avatarcache", id.ToString(CultureInfo.InvariantCulture) + ".png");
            return file != null && File.Exists(file) ? File.ReadAllBytes(file) : null;
        }
    }
}
