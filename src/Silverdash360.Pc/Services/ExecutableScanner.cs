using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services.Files;
using Silverdash360.Services.Sources;

namespace Silverdash360.Services
{
    /// <summary>
    /// A PC's games and apps: what the launchers and stores have installed
    /// (Services\Sources: Steam, Epic, the Xbox app and the rest, and the
    /// Microsoft Store's apps for a TV), and the programs and shortcuts (.exe
    /// and .lnk) added to Games or Apps from the file browser, each on its
    /// own or as a folder to scan. The console's class of this name looks for
    /// its executables instead.
    /// </summary>
    public sealed class ExecutableScanner
    {
        // The executables added from the file browser: a line each, the
        // collection, a tab and the path; and the folders picked to scan.
        private const string AddedFile = "added-executables.txt";
        private const string ScanFoldersFile = "scan-folders.txt";

        // The sources' games as the scan last found them, by the path each is listed under.
        // Null before the sources have been asked: the library saved by the last run is shown before this run's scan,
        // and its covers and what starts its games are the sources' to tell, so the first to ask from a background
        // thread reads them (GameOf); the UI thread never does, nor waits for a scan (GameNow).
        // A scan builds its own list, with scanLock held so that there's one at a time, and puts it here when it's
        // done: gamesLock is held only to put one in place.
        private static volatile Dictionary<string, PcGame> games;
        private static readonly object gamesLock = new object();
        private static readonly object scanLock = new object();
        private static volatile bool scanning;

        // The packaged apps as the file browser last listed them, by the path each is listed under there, so that
        // starting one from the list reads no package again.
        private static volatile Dictionary<string, PcGame> listedApps = new Dictionary<string, PcGame>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Whether the sources have been asked this run: before that, GameNow knows no game.</summary>
        public static bool IsScanned { get { return games != null; } }

        /// <summary>Whether the sources are being asked now.</summary>
        public static bool IsScanning { get { return scanning; } }

        /// <summary>How many games and apps each source gave the last scan, by its id; null before the first.</summary>
        public static GameSources.Found LastFound { get; private set; }

        /// <summary>
        /// The ids of the sources this PC had at the last scan; null before the first. Settings shows them from here:
        /// asking each source again reads the registry and the packages, which is no work for the UI thread.
        /// </summary>
        public static HashSet<string> LastInstalled { get; private set; }

        private readonly XboxFileSystem files;
        private readonly CustomArt custom;

        public ExecutableScanner(XboxFileSystem files)
        {
            this.files = files;
            custom = new CustomArt(files);
        }

        /// <summary>Whether a file is one that can be started and added: a program or a shortcut.</summary>
        public static bool IsProgram(string name)
        {
            return name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The source's game an item of the library is, with how it's started and its pictures; null for a program or
        /// shortcut the user added. Before the first scan of a run this waits for it, or asks the sources itself: for
        /// background threads only. The UI thread asks GameNow.
        /// </summary>
        public static PcGame GameOf(ExecutableItem item)
        {
            if (item == null || item.Path == null)
            {
                return null;
            }
            return Find(Scanned(), item.Path);
        }

        /// <summary>
        /// The same without waiting or reading anything, for the UI thread: null too while the first scan of a run
        /// isn't done (IsScanned), when an item of a source (IsSourceItem) isn't known yet.
        /// </summary>
        public static PcGame GameNow(ExecutableItem item)
        {
            Dictionary<string, PcGame> now = games;
            return item == null || item.Path == null || now == null ? null : Find(now, item.Path);
        }

        private static PcGame Find(Dictionary<string, PcGame> now, string path)
        {
            PcGame game;
            return now.TryGetValue(path, out game) || listedApps.TryGetValue(path, out game) ? game : null;
        }

        /// <summary>Whether the library lists an item as a source's game, under the source's name, rather than as a file on a drive.</summary>
        public static bool IsSourceItem(ExecutableItem item)
        {
            if (item == null || item.Path == null)
            {
                return false;
            }
            string drive = item.Path.TrimStart('/').Split('/')[0];
            return GameSources.All.Any(s => string.Equals(drive, DriveOf(s), StringComparison.OrdinalIgnoreCase));
        }

        // The games of the last scan; the first of a run is waited for, or made here.
        private static Dictionary<string, PcGame> Scanned()
        {
            Dictionary<string, PcGame> now = games;
            if (now == null)
            {
                lock (scanLock)
                {
                    if (games == null)
                    {
                        Collect();
                    }
                    now = games;
                }
            }
            return now;
        }

        /// <summary>A source's game by the source's id and the game's there, as the last scan found it; null for none. Not for the UI thread.</summary>
        public static PcGame Find(string source, string id)
        {
            return Scanned().Values.FirstOrDefault(g => g.Source == source && string.Equals(g.Id, id, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>The sources' games as the last scan found them. Not for the UI thread.</summary>
        public static List<PcGame> Games
        {
            get { return Scanned().Values.ToList(); }
        }

        /// <summary>
        /// Where the file browser lists the PC's packaged apps (the Microsoft Store's and Windows' own), which are
        /// in no folder a user can open: one is added to the library by its path here, which ends in its package's
        /// family name.
        /// </summary>
        public const string StoreAppsPath = "/StoreApps";

        /// <summary>A packaged app as the file browser lists it.</summary>
        public sealed class StoreApp
        {
            public string Name;
            public string Path;
            public string Icon;
        }

        public static bool IsStoreApp(string path)
        {
            return path != null && path.StartsWith(StoreAppsPath + "/", StringComparison.OrdinalIgnoreCase);
        }

        // The source's game a packaged app is, for one listed or added by its path in the file browser; null when
        // it's installed no more.
        private static PcGame StoreGame(string path, bool app)
        {
            string family = path.Substring(StoreAppsPath.Length + 1);
            PcEnvironment pc = PcEnvironment.Current;
            StorePackage package = StorePackages.All(pc).FirstOrDefault(p => string.Equals(p.FamilyName, family, StringComparison.OrdinalIgnoreCase));
            return package != null ? StoreGame(pc, package, app) : null;
        }

        // A packaged app that no scan of the sources listed, with the title ID it's known by: the same as a scan
        // would give it, so what's set for it stays if the Microsoft Store source comes to list it.
        private static PcGame StoreGame(PcEnvironment pc, StorePackage package, bool app)
        {
            IGameSource store = GameSources.Find("store");
            PcGame game = StoreAppsSource.Game(pc, store, package, app);
            game.TitleId = PcTitles.Of(store.Prefix, game.Id);
            return game;
        }

        /// <summary>Every packaged app with a place in the Start menu, by name. Reads the packages: not for the UI thread.</summary>
        public static List<StoreApp> StoreApps()
        {
            PcEnvironment pc = PcEnvironment.Current;
            List<StoreApp> apps = new List<StoreApp>();
            Dictionary<string, PcGame> listed = new Dictionary<string, PcGame>(StringComparer.OrdinalIgnoreCase);
            foreach (StorePackage package in StorePackages.All(pc))
            {
                PcGame game = StoreGame(pc, package, true);
                if (!string.IsNullOrWhiteSpace(game.Name) && !game.Name.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase))
                {
                    string path = StoreAppsPath + "/" + package.FamilyName;
                    apps.Add(new StoreApp { Name = game.Name, Path = path, Icon = game.Icon });
                    // By both paths: the one it's listed under here, and the one the library would list it under.
                    listed[path] = game;
                    listed[OfSource(game).Path] = game;
                }
            }
            listedApps = listed;
            return apps.OrderBy(a => a.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        /// <summary>
        /// A packaged app by its path in the file browser, as it's started from there; null for none. One the file
        /// browser listed (StoreApps) is known without reading anything, as the UI thread asks; another is looked
        /// for among the packages.
        /// </summary>
        public static ExecutableItem StoreItem(string path)
        {
            PcGame game;
            if (!listedApps.TryGetValue(path, out game))
            {
                game = StoreGame(path, true);
                if (game == null)
                {
                    return null;
                }
                lock (gamesLock)
                {
                    // Known from here on, so that it starts as its package wants.
                    listedApps = new Dictionary<string, PcGame>(listedApps, StringComparer.OrdinalIgnoreCase) { [path] = game, [OfSource(game).Path] = game };
                }
            }
            return OfSource(game);
        }

        // Asks the sources for their games, which GameOf then knows; the items the library lists them as. The list
        // in use stays in place until this one is whole, so nothing that asks about a game waits for a scan.
        private static List<ExecutableItem> Collect()
        {
            lock (scanLock)
            {
                scanning = true;
                try
                {
                    PcEnvironment pc = PcEnvironment.Current;
                    pc.Pace();
                    List<ExecutableItem> found = new List<ExecutableItem>();
                    GameSources.Found sources = GameSources.Collect(pc, GameSources.IsOn);
                    Dictionary<string, PcGame> byPath = new Dictionary<string, PcGame>(StringComparer.OrdinalIgnoreCase);
                    foreach (PcGame game in sources.Games)
                    {
                        ExecutableItem item = OfSource(game);
                        if (byPath.ContainsKey(item.Path))
                        {
                            // Two IDs of one source that differ only in what a path can't have.
                            item.Path = item.Path + "~" + game.TitleId.ToString("X8");
                        }
                        byPath[item.Path] = game;
                        found.Add(item);
                    }
                    // The packaged apps the user added from the file browser. One that a source lists too (a game of
                    // the Xbox app's, an app for a TV, the Xbox app itself) is that source's, and listed once.
                    HashSet<string> packaged = new HashSet<string>(sources.Games.Where(g => g.CatalogId != null).Select(g => g.CatalogId), StringComparer.OrdinalIgnoreCase);
                    foreach (KeyValuePair<string, string> added in Added().Where(a => IsStoreApp(a.Key)))
                    {
                        try
                        {
                            PcGame game = StoreGame(added.Key, string.Equals(added.Value, "Apps", StringComparison.OrdinalIgnoreCase));
                            ExecutableItem item = game != null && packaged.Add(game.CatalogId) ? OfSource(game) : null;
                            if (item != null && !byPath.ContainsKey(item.Path))
                            {
                                byPath[item.Path] = game;
                                found.Add(item);
                            }
                        }
                        catch (Exception e)
                        {
                            Log.Write("Library: an added packaged app unreadable: {0}", e.Message);
                        }
                    }
                    HashSet<string> installed = new HashSet<string>(GameSources.All.Where(s => s.IsInstalled(pc)).Select(s => s.Id));
                    lock (gamesLock)
                    {
                        games = byPath;
                        LastFound = sources;
                        LastInstalled = installed;
                    }
                    Log.Write("Library: {0}; {1} left out as another source's",
                              string.Join(", ", sources.Counts.Where(c => c.Value > 0).Select(c => c.Value + " from " + c.Key).ToArray()), sources.Duplicates);
                    return found;
                }
                finally
                {
                    scanning = false;
                }
            }
        }

        public List<ExecutableItem> Scan(IDictionary<string, ExecutableItem> known, Action pace)
        {
            List<ExecutableItem> found = Collect();
            HashSet<string> listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            // What was added itself before what a folder has, so that it's in the collection picked for it.
            foreach (KeyValuePair<string, string> added in Added())
            {
                AddFile(added.Key, added.Value, listed, found);
            }
            foreach (KeyValuePair<string, string> folder in ScanFolders())
            {
                foreach (string path in Programs(folder.Key))
                {
                    AddFile(path, folder.Value, listed, found);
                }
            }
            return found;
        }

        // A source's game as the library lists it: under the source's name, as a drive would be, and its ID there.
        private static ExecutableItem OfSource(PcGame game)
        {
            IGameSource source = GameSources.Find(game.Source);
            string drive = source != null ? DriveOf(source) : game.Source;
            System.Text.StringBuilder id = new System.Text.StringBuilder();
            foreach (char c in game.Id)
            {
                id.Append(char.IsLetterOrDigit(c) || c == '.' || c == '-' || c == '_' ? c : '_');
            }
            return new ExecutableItem
            {
                Path = "/" + drive + "/" + id + "/" + id,
                DevicePath = game.Target,
                // The saved library writes it: never null, as a packaged app's or a launcher's would be.
                DeviceFolder = game.Folder ?? "",
                Name = game.Name,
                // Its pictures come from the launcher's own (PcArt).
                InFolder = true,
                Collection = game.IsApp ? "Apps" : "Games",
                Drive = drive,
                Location = drive,
                TitleId = game.TitleId,
                Size = game.Size,
                Modified = game.Updated,
            };
        }

        // What a source's games are listed under, as a drive would be.
        private static string DriveOf(IGameSource source)
        {
            return source.Name.Replace('/', '-');
        }

        private void AddFile(string path, string collection, HashSet<string> listed, List<ExecutableItem> found)
        {
            FileEntry file;
            try
            {
                file = files.Stat(path);
            }
            catch (Exception)
            {
                // On a drive that isn't there now.
                return;
            }
            if (file == null || file.IsDirectory || !listed.Add(path))
            {
                return;
            }
            string folder = path.Substring(0, path.LastIndexOf('/'));
            ExecutableItem item = new ExecutableItem
            {
                Path = path,
                DevicePath = files.DevicePath(path),
                DeviceFolder = files.DevicePath(folder),
                // As Explorer has it: a program's version information often names what it was made with.
                Name = Path.GetFileNameWithoutExtension(files.DevicePath(path)),
                InFolder = true,
                Collection = collection,
                Drive = path.TrimStart('/').Split('/')[0],
                Location = LocationOf(folder),
                TitleId = PcTitles.OfFile(path),
                Size = file.Size,
                Modified = file.Modified,
            };
            string art = CustomArt.FolderOf(item);
            TitleDetails details = art != null && files.Stat(art) != null ? custom.Details(art) : null;
            item.CustomName = details != null && details.Name.Length > 0 ? details.Name : null;
            found.Add(item);
        }

        // What a folder picked to scan has: the programs and shortcuts in it, and for each folder in it the program named
        // after the folder, or its only one.
        private List<string> Programs(string folder)
        {
            List<string> found = new List<string>();
            try
            {
                foreach (FileEntry entry in files.List(folder))
                {
                    string path = folder.TrimEnd('/') + "/" + entry.Name;
                    if (!entry.IsDirectory)
                    {
                        if (IsProgram(entry.Name))
                        {
                            found.Add(path);
                        }
                        continue;
                    }
                    try
                    {
                        List<FileEntry> programs = files.List(path).Where(
                            e => !e.IsDirectory && e.Name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)).ToList();
                        FileEntry program = programs.FirstOrDefault(e => string.Equals(e.Name, entry.Name + ".exe", StringComparison.OrdinalIgnoreCase)) ??
                                            (programs.Count == 1 ? programs[0] : null);
                        if (program != null)
                        {
                            found.Add(path + "/" + program.Name);
                        }
                    }
                    catch (Exception)
                    {
                        // A folder this user can't open.
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Couldn't scan {0}: {1}", folder, e.Message);
            }
            return found;
        }

        /// <summary>A folder for showing, as Windows writes it.</summary>
        public static string LocationOf(string folder)
        {
            string path = folder.TrimStart('/').Replace('/', '\\');
            return path.Length == 2 ? path + "\\" : path;
        }

        /// <summary>The executables added from the file browser, and the collection (Apps or Games) each is listed in.</summary>
        public static List<KeyValuePair<string, string>> Added()
        {
            return ReadList(AddedFile);
        }

        /// <summary>The collection an executable was added to, or null when it wasn't.</summary>
        public static string AddedTo(string path)
        {
            return CollectionOf(Added(), path);
        }

        /// <summary>Adds an executable to Apps or Games, or with a null collection takes it out. A list that couldn't be changed is only logged.</summary>
        public static void SetAdded(string path, string collection)
        {
            try
            {
                SaveAdded(path, collection);
            }
            catch (IOException e)
            {
                Log.Write("{0} isn't changed for {1}: {2}", AddedFile, path, e.Message);
            }
        }

        /// <summary>As SetAdded, but throws an IOException when the list couldn't be read or saved.</summary>
        public static void SaveAdded(string path, string collection)
        {
            WriteList(AddedFile, path, collection);
        }

        /// <summary>The folders picked to scan, and the collection (Apps or Games) each one's titles are listed in.</summary>
        public static List<KeyValuePair<string, string>> ScanFolders()
        {
            return ReadList(ScanFoldersFile);
        }

        /// <summary>The collection a folder is scanned for, or null when it isn't.</summary>
        public static string ScannedFor(string folder)
        {
            return CollectionOf(ScanFolders(), folder);
        }

        /// <summary>Scans a folder for Apps or Games, or with a null collection stops scanning it. A list that couldn't be changed is only logged.</summary>
        public static void SetScanFolder(string folder, string collection)
        {
            try
            {
                SaveScanFolder(folder, collection);
            }
            catch (IOException e)
            {
                Log.Write("{0} isn't changed for {1}: {2}", ScanFoldersFile, folder, e.Message);
            }
        }

        /// <summary>As SetScanFolder, but throws an IOException when the list couldn't be read or saved.</summary>
        public static void SaveScanFolder(string folder, string collection)
        {
            WriteList(ScanFoldersFile, folder, collection);
        }

        private static List<KeyValuePair<string, string>> ReadList(string fileName)
        {
            return ParseList(AppStorage.ReadText(fileName));
        }

        private static List<KeyValuePair<string, string>> ParseList(string text)
        {
            List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
            foreach (string line in (text ?? "").Split('\n'))
            {
                int tab = line.IndexOf('\t');
                if (tab > 0)
                {
                    list.Add(new KeyValuePair<string, string>(line.Substring(tab + 1).Trim(), line.Substring(0, tab)));
                }
            }
            return list;
        }

        private static string CollectionOf(List<KeyValuePair<string, string>> list, string path)
        {
            return list.Where(a => string.Equals(a.Key, path, StringComparison.OrdinalIgnoreCase)).Select(a => a.Value).FirstOrDefault();
        }

        private static readonly object listLock = new object();

        private static void WriteList(string fileName, string path, string collection)
        {
            // One change at a time: two would each write the list as they read it. A list that can't be read now isn't
            // written over with this one entry: that's thrown, so that nothing says it was added.
            lock (listLock)
            {
                string stored;
                if (!AppStorage.TryReadText(fileName, out stored))
                {
                    throw new IOException("The list can't be read");
                }
                List<KeyValuePair<string, string>> list = ParseList(stored).Where(
                    a => !string.Equals(a.Key, path, StringComparison.OrdinalIgnoreCase)).ToList();
                if (collection != null)
                {
                    list.Add(new KeyValuePair<string, string>(path, collection));
                }
                string text = string.Join("\n", list.Select(a => a.Value + "\t" + a.Key).ToArray());
                if (!AppStorage.WriteBytes(fileName, System.Text.Encoding.UTF8.GetBytes(text), null))
                {
                    throw new IOException("The list couldn't be saved");
                }
            }
        }
    }
}
