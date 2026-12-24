// The Microsoft Store's packaged apps (docs/pc.md, "Where games come from" and "Apps"): the games the Xbox app and
// the Store installed, and the apps among the rest that suit a TV. Windows keeps a registry key for each package
// registered for the user, with its folder; the package's AppxManifest.xml there says what it is.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Silverdash360.Core;

namespace Silverdash360.Services.Sources
{
    /// <summary>A packaged app as its manifest describes it.</summary>
    public sealed class StorePackage
    {
        /// <summary>Such as Some.App_1.2.3.0_x64__abcdefghjkmnp.</summary>
        public string FullName;
        /// <summary>The identity's name, such as Some.App.</summary>
        public string Name;
        /// <summary>The name and the publisher's ID, which stay the same from version to version: Some.App_abcdefghjkmnp.</summary>
        public string FamilyName;
        public string Root;
        /// <summary>As the manifest has it: text, or an ms-resource: reference.</summary>
        public string DisplayName;
        public string Logo;
        /// <summary>The first application the Start menu lists: its ID, name and logos; AppId is null when it lists none.</summary>
        public string AppId;
        public string AppDisplayName;
        public string AppLogo;
        public string[] OtherLogos;
        public HashSet<string> Capabilities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> DeviceFamilies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        /// <summary>MicrosoftGame.config is in its folder: built with Microsoft's game kit, as the Xbox app's games are.</summary>
        public bool HasGameConfig;
        public string GameDisplayName;
        public string GameLogo;
        /// <summary>Installed through the Xbox app's Gaming Services.</summary>
        public bool FromGamingServices;

        public string Target
        {
            get { return @"shell:AppsFolder\" + FamilyName + "!" + AppId; }
        }
    }

    public static class StorePackages
    {
        private const string Repository = @"HKCU\Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages";
        private const string GamingServices = @"HKLM\SOFTWARE\Microsoft\GamingServices\PackageRepository\Package";

        private static readonly object cacheLock = new object();
        private static PcEnvironment cachedFor;
        private static long cachedAt;
        private static List<StorePackage> cached;

        /// <summary>
        /// The packages registered for the user that have an app the Start menu lists, outside Windows' own folder.
        /// Kept for a few seconds, as two sources ask in one scan.
        /// </summary>
        public static List<StorePackage> All(PcEnvironment pc)
        {
            lock (cacheLock)
            {
                if (cached != null && cachedFor == pc && Environment.TickCount64 - cachedAt < 5000)
                {
                    return cached;
                }
            }
            List<StorePackage> packages = new List<StorePackage>();
            HashSet<string> gaming = new HashSet<string>(pc.RegistryValueNames(GamingServices), StringComparer.OrdinalIgnoreCase);
            string windows = PcGame.FolderKey(Environment.GetFolderPath(Environment.SpecialFolder.Windows)) + "\\";
            foreach (string fullName in pc.RegistryKeys(Repository))
            {
                string root = pc.RegistryValue(Repository + "\\" + fullName, "PackageRootFolder");
                string[] parts = fullName.Split('_');
                string rootKey = PcGame.FolderKey(root);
                // Windows' own parts (SystemApps and the like) aren't apps to list.
                if (parts.Length < 5 || rootKey == null || (rootKey + "\\").StartsWith(windows, StringComparison.Ordinal))
                {
                    continue;
                }
                string family = parts[0] + "_" + parts[parts.Length - 1];
                if (packages.Any(p => string.Equals(p.FamilyName, family, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }
                try
                {
                    StorePackage package = Read(root, fullName, family);
                    if (package != null)
                    {
                        package.FromGamingServices = gaming.Contains(fullName);
                        packages.Add(package);
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Store: {0}'s manifest is unreadable: {1}", parts[0], e.Message);
                }
            }
            lock (cacheLock)
            {
                cached = packages;
                cachedFor = pc;
                cachedAt = Environment.TickCount64;
            }
            return packages;
        }

        private static StorePackage Read(string root, string fullName, string family)
        {
            string manifest = Path.Combine(root, "AppxManifest.xml");
            if (!File.Exists(manifest))
            {
                return null;
            }
            XElement package = XDocument.Load(manifest).Root;
            XElement identity = Child(package, "Identity");
            XElement properties = Child(package, "Properties");
            if (identity == null || (properties != null && string.Equals(Text(Child(properties, "Framework")), "true", StringComparison.OrdinalIgnoreCase)))
            {
                return null;
            }
            StorePackage read = new StorePackage
            {
                FullName = fullName,
                FamilyName = family,
                Name = (string)identity.Attribute("Name") ?? fullName.Split('_')[0],
                Root = root,
                DisplayName = properties != null ? Text(Child(properties, "DisplayName")) : null,
                Logo = properties != null ? Text(Child(properties, "Logo")) : null,
            };
            foreach (XElement application in Children(Child(package, "Applications"), "Application"))
            {
                XElement visual = application.Elements().FirstOrDefault(e => e.Name.LocalName == "VisualElements");
                string id = (string)application.Attribute("Id");
                if (id == null || visual == null || string.Equals((string)visual.Attribute("AppListEntry"), "none", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                read.AppId = id;
                read.AppDisplayName = (string)visual.Attribute("DisplayName");
                read.AppLogo = (string)visual.Attribute("Square150x150Logo") ?? (string)visual.Attribute("Square44x44Logo");
                // The same logo for other places, one of which is often far larger: the large tile's, and the app
                // list's, which has a 256 pixel one for the taskbar.
                XElement tile = visual.Elements().FirstOrDefault(e => e.Name.LocalName == "DefaultTile");
                read.OtherLogos = new[] { tile != null ? (string)tile.Attribute("Square310x310Logo") : null, (string)visual.Attribute("Square44x44Logo") };
                break;
            }
            if (read.AppId == null)
            {
                return null;
            }
            foreach (XElement capability in Children(Child(package, "Capabilities"), null))
            {
                read.Capabilities.Add((string)capability.Attribute("Name") ?? "");
            }
            foreach (XElement family1 in Children(Child(package, "Dependencies"), "TargetDeviceFamily"))
            {
                read.DeviceFamilies.Add((string)family1.Attribute("Name") ?? "");
            }
            string config = Path.Combine(root, "MicrosoftGame.config");
            if (File.Exists(config))
            {
                read.HasGameConfig = true;
                try
                {
                    XElement visuals = Child(XDocument.Load(config).Root, "ShellVisuals");
                    if (visuals != null)
                    {
                        read.GameDisplayName = (string)visuals.Attribute("DefaultDisplayName");
                        read.GameLogo = (string)visuals.Attribute("Square480x480Logo") ?? (string)visuals.Attribute("Square150x150Logo");
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Store: {0}'s game config is unreadable: {1}", read.Name, e.Message);
                }
            }
            return read;
        }

        private static XElement Child(XElement parent, string name)
        {
            return parent == null ? null : parent.Elements().FirstOrDefault(e => e.Name.LocalName == name);
        }

        private static IEnumerable<XElement> Children(XElement parent, string name)
        {
            return parent == null ? new XElement[0] : parent.Elements().Where(e => name == null || e.Name.LocalName == name);
        }

        private static string Text(XElement element)
        {
            return element != null ? element.Value.Trim() : null;
        }

        /// <summary>
        /// The package's name as the Start menu shows it: the game config's, the app's or the package's, an
        /// ms-resource: one looked up in Windows' language; the identity's last part when Windows has none.
        /// </summary>
        public static string NameOf(PcEnvironment pc, StorePackage package)
        {
            foreach (string name in new[] { package.GameDisplayName, package.AppDisplayName, package.DisplayName })
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }
                if (!name.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase))
                {
                    return name.Trim();
                }
                string key = name.Substring("ms-resource:".Length);
                // A whole reference, one with its own path, or a name among the package's Resources.
                string reference = key.StartsWith("//", StringComparison.Ordinal) ? "ms-resource:" + key
                    : key.StartsWith("/", StringComparison.Ordinal) ? "ms-resource://" + package.Name + key
                    : key.Contains("/") ? "ms-resource://" + package.Name + "/" + key
                    : "ms-resource://" + package.Name + "/Resources/" + key;
                string text = pc.Resource("@{" + package.FullName + "?" + reference + "}");
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
            string last = package.Name.Substring(package.Name.LastIndexOf('.') + 1);
            return last.Length > 0 ? last : package.Name;
        }

        /// <summary>
        /// The file of a picture the manifest names. A package has it at several sizes, such as Logo.scale-200.png
        /// and Logo.targetsize-256.png beside the Logo.png named: the largest file that isn't for a high-contrast
        /// theme is taken. Null when there's none.
        /// </summary>
        public static string Picture(string root, string relative)
        {
            if (string.IsNullOrWhiteSpace(relative))
            {
                return null;
            }
            try
            {
                string named = Path.Combine(root, relative.Replace('/', '\\'));
                string folder = Path.GetDirectoryName(named);
                if (!Directory.Exists(folder))
                {
                    return null;
                }
                string stem = Path.GetFileNameWithoutExtension(named);
                string extension = Path.GetExtension(named);
                FileInfo best = new DirectoryInfo(folder).EnumerateFiles(stem + "*" + extension)
                    .Where(f => (f.Name.Length == stem.Length + extension.Length || f.Name[stem.Length] == '.') &&
                                f.Name.IndexOf("contrast", StringComparison.OrdinalIgnoreCase) < 0)
                    .OrderByDescending(f => f.Length).ThenBy(f => f.Name, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
                return best != null ? best.FullName : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// The picture of an app's logo to show large, of the ones its manifest names. The app list's 256 pixel one
        /// when there is one: the icon alone, edge to edge, where a tile's logo is a small mark in the middle of an
        /// empty square. Else the largest file. Null when there's none.
        /// </summary>
        public static string Largest(string root, string logo, string[] others)
        {
            foreach (string relative in others ?? new string[0])
            {
                string icon = Picture(root, relative);
                if (icon != null && System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(icon), @"\.targetsize-(256|[3-9]\d\d)[._]", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    return icon;
                }
            }
            string best = null;
            long size = -1;
            foreach (string relative in new[] { logo }.Concat(others ?? new string[0]))
            {
                string file = Picture(root, relative);
                try
                {
                    if (file != null && new FileInfo(file).Length > size)
                    {
                        best = file;
                        size = new FileInfo(file).Length;
                    }
                }
                catch (Exception)
                {
                }
            }
            return best;
        }

        // In a package's signature (AppxSignature.p7x in its folder) when the Microsoft Store signed it.
        private static readonly byte[] StoreSigner = System.Text.Encoding.ASCII.GetBytes("Microsoft Marketplace");
        private const int MaxSignatureBytes = 256 * 1024;

        /// <summary>
        /// Whether a package came from the Microsoft Store: Gaming Services installed it, or its signature is the
        /// Store's. One a developer signed, or that's registered from a folder with no signature, did not; nor one
        /// whose signature can't be read.
        /// </summary>
        public static bool IsFromStore(StorePackage package)
        {
            if (package.FromGamingServices)
            {
                return true;
            }
            try
            {
                FileInfo signature = new FileInfo(Path.Combine(package.Root, "AppxSignature.p7x"));
                if (!signature.Exists || signature.Length > MaxSignatureBytes)
                {
                    return false;
                }
                return File.ReadAllBytes(signature.FullName).AsSpan().IndexOf(StoreSigner) >= 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Changes when a package is installed, removed or updated.</summary>
        public static string Stamp(PcEnvironment pc)
        {
            return string.Join("|", pc.RegistryKeys(Repository).OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToArray());
        }
    }

    /// <summary>
    /// The Xbox app's and the Microsoft Store's games: the packages Gaming Services installed (Game Pass and the Xbox
    /// app's own), and any other with MicrosoftGame.config in its folder. A game starts as from the Start menu, by its
    /// package's own entry there. Its tile is the game's own logo.
    /// </summary>
    public sealed class XboxSource : IGameSource
    {
        // The Xbox app, which is listed among the launchers, and what comes with it.
        private const string XboxApp = "Microsoft.GamingApp";
        private static readonly string[] NotGames = { "Microsoft.Gaming", "Microsoft.Xbox" };

        public string Id { get { return "xbox"; } }
        public string Name { get { return "Xbox / Microsoft Store"; } }
        public char Prefix { get { return 'X'; } }

        public static bool IsGame(StorePackage package)
        {
            return (package.FromGamingServices || package.HasGameConfig) &&
                   !NotGames.Any(n => package.Name.StartsWith(n, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsInstalled(PcEnvironment pc)
        {
            return StorePackages.All(pc).Any(p => IsGame(p) || string.Equals(p.Name, XboxApp, StringComparison.OrdinalIgnoreCase));
        }

        public List<PcGame> Games(PcEnvironment pc)
        {
            return StorePackages.All(pc).Where(IsGame).Select(p => StoreAppsSource.Game(pc, this, p, false)).ToList();
        }

        public List<PcGame> Launchers(PcEnvironment pc)
        {
            List<PcGame> launchers = new List<PcGame>();
            StorePackage app = StorePackages.All(pc).FirstOrDefault(p => string.Equals(p.Name, XboxApp, StringComparison.OrdinalIgnoreCase));
            if (app != null)
            {
                PcGame launcher = StoreAppsSource.Game(pc, this, app, true);
                launcher.Id = "launcher";
                launchers.Add(launcher);
            }
            return launchers;
        }

        public string Stamp(PcEnvironment pc)
        {
            return StorePackages.Stamp(pc);
        }
    }

    /// <summary>
    /// The Microsoft Store's apps that suit a TV, such as Netflix, Spotify, Plex and Kodi. A package's manifest has
    /// no category, so an app is taken for one when (see <see cref="IsForTv"/>): it's one of the media apps known by
    /// name below; or it's made for the Xbox console too; or it plays media in the background and reads the music or
    /// video library, as players and streaming apps do, and isn't one of Microsoft's own tools. Games are the Xbox
    /// source's. Ordinary desktop apps are left out; any can still be added from the file browser.
    /// </summary>
    public sealed class StoreAppsSource : IGameSource
    {
        // Parts of the names of media apps' packages (the part before the underscore in a package's name), between
        // its dots. A short one has to be a whole part; a longer one can be what a part starts with, as in
        // SpotifyMusic. In a package of Microsoft's own tools (Tools) only a whole part counts.
        internal static readonly string[] KnownMediaApps =
        {
            "Netflix", "Disney", "PrimeVideo", "AmazonVideo", "AmazonMusic", "Spotify", "Kodi", "Plex", "PlexHTPC", "AppleTV", "AppleMusic",
            "ZuneVideo", "ZuneMusic", "Hulu", "Crunchyroll", "Twitch", "DAZN", "TIDAL", "WiMPMusic", "Deezer", "Emby", "EmbyTheater", "Jellyfin",
            "VLC", "myTube", "YouTube", "HBOMax", "HBO", "Max", "Paramount", "ParamountPlus", "Peacock", "PeacockTV", "Stremio", "Viaplay",
            "YleAreena", "Areena", "Ruutu", "Pandora", "iHeartRadio", "TuneIn", "SiriusXM", "MoviesAnywhere", "Vudu", "Tubi", "PlutoTV",
            "SlingTV", "fuboTV", "DiscoveryPlus", "Rakuten", "MUBI", "SkyGo", "MediaMonkey", "Infuse", "MoonlightGameStreaming",
        };

        // Capabilities of an app that plays media, and whose apps are tools rather than something to watch or hear.
        private const string BackgroundPlayback = "backgroundMediaPlayback";
        private static readonly string[] Libraries = { "musicLibrary", "videosLibrary" };
        private static readonly string[] Tools = { "Microsoft.", "MicrosoftWindows.", "MicrosoftCorporationII.", "Windows.", "Clipchamp." };
        private const string ConsoleFamily = "Windows.Xbox";

        public string Id { get { return "store"; } }
        public string Name { get { return "Microsoft Store"; } }
        public char Prefix { get { return 'M'; } }

        /// <summary>Whether a package is one of the media apps known by name.</summary>
        public static bool IsKnown(string packageName)
        {
            string[] parts = packageName.Split('.');
            bool tool = Tools.Any(t => packageName.StartsWith(t, StringComparison.OrdinalIgnoreCase));
            return KnownMediaApps.Any(known => parts.Any(p => string.Equals(p, known, StringComparison.OrdinalIgnoreCase) ||
                                                              (!tool && known.Length >= 6 && p.StartsWith(known, StringComparison.OrdinalIgnoreCase))));
        }

        /// <summary>Whether an app suits a TV, and so is listed without being added.</summary>
        public static bool IsForTv(StorePackage package)
        {
            if (XboxSource.IsGame(package))
            {
                return false;
            }
            if (IsKnown(package.Name))
            {
                return true;
            }
            if (Tools.Any(t => package.Name.StartsWith(t, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }
            return package.DeviceFamilies.Contains(ConsoleFamily) ||
                   (package.Capabilities.Contains(BackgroundPlayback) && Libraries.Any(package.Capabilities.Contains));
        }

        public bool IsInstalled(PcEnvironment pc)
        {
            return StorePackages.Stamp(pc).Length > 0;
        }

        public List<PcGame> Games(PcEnvironment pc)
        {
            return StorePackages.All(pc).Where(IsForTv).Select(p => Game(pc, this, p, true)).ToList();
        }

        public List<PcGame> Launchers(PcEnvironment pc)
        {
            return new List<PcGame>();
        }

        public string Stamp(PcEnvironment pc)
        {
            return StorePackages.Stamp(pc);
        }

        internal static PcGame Game(PcEnvironment pc, IGameSource source, StorePackage package, bool app)
        {
            DateTime updated = DateTime.MinValue;
            try
            {
                updated = Directory.GetLastWriteTimeUtc(package.Root);
            }
            catch (Exception)
            {
            }
            return new PcGame
            {
                Source = source.Id,
                Id = package.FamilyName,
                Name = StorePackages.NameOf(pc, package),
                Folder = package.Root,
                Target = package.Target,
                IsApp = app,
                Icon = StorePackages.Picture(package.Root, package.GameLogo) ?? StorePackages.Largest(package.Root, package.AppLogo, package.OtherLogos) ??
                       StorePackages.Picture(package.Root, package.Logo),
                CatalogId = package.FamilyName,
                InCatalog = StorePackages.IsFromStore(package),
                Updated = updated,
            };
        }
    }
}
