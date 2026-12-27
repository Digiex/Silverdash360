// Installs, updates and removes the store's apps (Digiex/Silverdash360-Store, FORMAT.md) on the console's drives, on a
// worker thread. An app or game goes in \Apps\<folder> or \Games\<folder> on the drive the player picks, a plugin in
// Silverdash's Plugins\<id>. Each keeps the store's entry it was installed from beside it (ManifestName), so its
// version is known for updates wherever the drive is plugged in.
//
// A package is downloaded and extracted in \Apps\_store\<n> on the drive it goes to, which the executable scan doesn't
// list, and only then moved into place, so a half-installed app is never listed. A new app's folder is renamed in; an
// update's files are moved over the old ones, so what the app keeps in its folder (an emulator's saves and settings)
// stays. A plugin's DLL is in use while Silverdash runs, so a plugin goes to StorePending\<id> and is put in place by
// ApplyPending when Silverdash next starts, before any plugin is read. On a PC, where a plugin is let go of and loaded
// again while Silverdash runs (PluginRegistry.HotReload), it is put in place, or taken off, at once.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using SharpCompress.Archives;
using SharpCompress.Common;
using SharpCompress.Providers;
using SharpCompress.Providers.System;
using SharpCompress.Readers;
using Silverdash360.Core;
using Silverdash360.Debugging;
using Silverdash360.Services.Files;
using Silverlight360.Https;

namespace Silverdash360.Services.Store
{
    /// <summary>An app the store installed: its saved entry and where it is.</summary>
    public sealed class InstalledApp
    {
        public string Id;
        public long RepoId;
        public string Version;
        public string Sha256;
        public string Url;
        /// <summary>Its folder in the file tree ("/Usb0/Apps/DashLaunch").</summary>
        public string Folder;
        public string Drive;
        /// <summary>A plugin installed or updated since Silverdash started, put in place at the next start.</summary>
        public bool Pending;
        /// <summary>A plugin taken off, gone at the next start.</summary>
        public bool Removing;
        public IDictionary<string, object> Manifest;
    }

    public sealed class StoreInstaller
    {
        /// <summary>The store's entry an app was installed from, in its folder.</summary>
        public const string ManifestName = "silverdash-store.json";
        /// <summary>The folder under a drive's Apps that packages are downloaded and extracted in.</summary>
        public const string StageFolder = "_store";
        /// <summary>The art folder beside an app's executable (see AddArt).</summary>
        private const string ArtFolder = "Silverdash360Art";
        /// <summary>Plugins installed or updated while Silverdash runs, in its folder; put in place at its next start.</summary>
        public const string PendingFolder = "StorePending";
        private const string RemoveSuffix = ".remove";
        // Beside a plugin's new files while it's put in place (PC): the one it replaces.
        private const string ReplacedSuffix = ".replaced";
        private const int MaxName = 42;
        /// <summary>Where DashLaunch plugins go, a folder each: on the hard drive, the one drive DashLaunch's name for
        /// is sure, in a folder no dashboard lists programs from.</summary>
        public const string DashLaunchFolder = "/Hdd1/DashLaunch";

        // A download that gets nothing for this long has stalled.
        private const int IdleSeconds = 60;

        private readonly XboxFileSystem files;
        // The stage of the install going on, which ClearStages leaves; stages are made and cleared under stageLock.
        private readonly object stageLock = new object();
        private string stageNow;
        private volatile bool cancelled;

        public StoreInstaller(XboxFileSystem files)
        {
            this.files = files;
        }

        /// <summary>Silverdash's own folder in the file tree, where Plugins is.</summary>
        public string HomeFolder
        {
            get { return AppFolder.Path(files) ?? AppFolder.KeptIn(files); }
        }

        /// <summary>The drives an app or game can go on: the ones there now that can be written, not the system's.</summary>
        public List<Drive> Drives()
        {
            return files.AvailableDrives.Where(d => !d.ReadOnly && !d.System).ToList();
        }

        /// <summary>A name the console's drives take as one folder or file.</summary>
        public static bool ValidName(string name)
        {
            // A name ending in a dot or a space is another name's on a PC, which drops them.
            return !string.IsNullOrEmpty(name) && name.Length <= MaxName && name != "." && name != ".." &&
                   name[name.Length - 1] != '.' && name[name.Length - 1] != ' ' &&
                   name.IndexOfAny(new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' }) < 0;
        }

        /// <summary>Where an app goes on a drive (a plugin always goes in Silverdash's Plugins).</summary>
        public string TargetOf(StoreApp app, string drive)
        {
            if (app.IsPlugin)
            {
                return HomeFolder + "/" + Silverdash360.Plugins.PluginRegistry.FolderName + "/" + app.Folder;
            }
            if (app.IsDashLaunch)
            {
                return DashLaunchFolder + "/" + app.Folder;
            }
            return "/" + drive + "/" + CollectionOf(app) + "/" + app.Folder;
        }

        /// <summary>The scan's collection an app is listed in: games in Games, the rest in Apps.</summary>
        public static string CollectionOf(StoreApp app)
        {
            return app.Category == StoreApp.Games ? "Games" : "Apps";
        }

        private static string DriveOf(string path)
        {
            string[] parts = path.TrimStart('/').Split('/');
            return parts[0];
        }

        // ---- What's installed ----

        /// <summary>The apps the store installed, found by their saved entries on every drive, and the plugins.</summary>
        public List<InstalledApp> FindInstalled()
        {
            List<InstalledApp> found = new List<InstalledApp>();
            foreach (FileEntry folder in ListOrEmpty(DashLaunchFolder).Where(e => e.IsDirectory))
            {
                InstalledApp plugin = ReadManifest(DashLaunchFolder + "/" + folder.Name);
                if (plugin != null)
                {
                    found.Add(plugin);
                }
            }
            foreach (Drive drive in Drives())
            {
                foreach (string collection in new[] { "Apps", "Games" })
                {
                    string root = "/" + drive.Name + "/" + collection;
                    foreach (FileEntry folder in ListOrEmpty(root).Where(e => e.IsDirectory && e.Name != StageFolder))
                    {
                        InstalledApp app = ReadManifest(root + "/" + folder.Name);
                        if (app != null)
                        {
                            found.Add(app);
                        }
                    }
                }
            }
            string home = HomeFolder;
            string plugins = home + "/" + Silverdash360.Plugins.PluginRegistry.FolderName;
            string pending = home + "/" + PendingFolder;
            List<FileEntry> waiting = ListOrEmpty(pending);
            foreach (FileEntry folder in ListOrEmpty(plugins).Where(e => e.IsDirectory))
            {
                InstalledApp app = ReadManifest(plugins + "/" + folder.Name);
                if (app != null)
                {
                    app.Removing = waiting.Any(e => e.Name == folder.Name + RemoveSuffix);
                    if (!waiting.Any(e => e.IsDirectory && e.Name == folder.Name))
                    {
                        found.Add(app);
                    }
                }
            }
            foreach (FileEntry folder in waiting.Where(e => e.IsDirectory))
            {
                InstalledApp app = ReadManifest(pending + "/" + folder.Name);
                if (app != null)
                {
                    app.Pending = true;
                    found.Add(app);
                }
            }
            return found;
        }

        /// <summary>The app's folder on any drive when it's there without the store's entry (copied in by hand, or
        /// bundled with Silverdash); null when it isn't.</summary>
        public string FindUnmanaged(StoreApp app)
        {
            if (app.Install == null)
            {
                return null;
            }
            IEnumerable<string> drives = app.IsPlugin || app.IsDashLaunch ? new[] { "" } : Drives().Select(d => d.Name);
            foreach (string drive in drives)
            {
                string target = TargetOf(app, drive);
                FileEntry entry = StatOrNull(target);
                if (entry != null && entry.IsDirectory && StatOrNull(target + "/" + ManifestName) == null)
                {
                    return target;
                }
            }
            return null;
        }

        private InstalledApp ReadManifest(string folder)
        {
            byte[] bytes = ReadAll(folder + "/" + ManifestName, 1 << 20);
            if (bytes == null)
            {
                return null;
            }
            try
            {
                IDictionary<string, object> json = JsonReader.Parse(Encoding.UTF8.GetString(bytes)) as IDictionary<string, object>;
                if (json == null || JsonReader.String(json, "id") == null)
                {
                    return null;
                }
                IDictionary<string, object> package = StoreApp.Member(json, "package");
                return new InstalledApp
                {
                    Id = JsonReader.String(json, "id"),
                    RepoId = (long)JsonReader.Number(json, "repoId", 0),
                    Version = JsonReader.String(json, "version") ?? "-",
                    Sha256 = package != null ? JsonReader.String(package, "sha256") : null,
                    Url = package != null ? JsonReader.String(package, "url") : null,
                    Folder = folder,
                    Drive = DriveOf(folder),
                    Manifest = json,
                };
            }
            catch (Exception e)
            {
                Log.Write("Store: {0}/{1} unreadable: {2}", folder, ManifestName, e.Message);
                return null;
            }
        }

        /// <summary>Whether the store's entry is newer than what's installed: another package for the same app. An app
        /// that states no version has none.</summary>
        public static bool IsUpdate(InstalledApp installed, StoreApp app)
        {
            if (installed == null || app.Package == null || !app.HasVersion)
            {
                return false;
            }
            if (app.Package.Sha256 != null && installed.Sha256 != null)
            {
                return !string.Equals(app.Package.Sha256, installed.Sha256, StringComparison.OrdinalIgnoreCase);
            }
            return installed.Version != app.Version || (installed.Url != null && installed.Url != app.Package.Url);
        }

        // ---- Installing ----

        /// <summary>What an install did.</summary>
        public sealed class Result
        {
            /// <summary>Where it went (for a plugin, where it will be after a restart).</summary>
            public string Folder;
            /// <summary>Files of the install before that couldn't be replaced, as something had them open (a plugin
            /// DashLaunch has loaded): the old ones are still there, by name.</summary>
            public List<string> InUse = new List<string>();
            /// <summary>The executables in its folder, default.xex first; empty for a plugin.</summary>
            public List<string> Executables = new List<string>();
            public bool NeedsRestart;
            /// <summary>For a DashLaunch plugin: the slot of launch.ini it's named in, which DashLaunch loads as the
            /// console next starts.</summary>
            public int DashLaunchSlot;
            /// <summary>The launch.ini that names it, when one does.</summary>
            public string DashLaunchIni;
        }

        // ---- DashLaunch plugins: only on the player's yes ----

        private string dashLaunchYes;

        /// <summary>The player has said yes to this item's code loading as the console starts: its next install may
        /// put it under DashLaunch and take a plugin slot. Good for that one install.</summary>
        public void AllowDashLaunch(string id)
        {
            dashLaunchYes = id;
        }

        /// <summary>Whether an install is a DashLaunch plugin's: an update of one needs no new yes.</summary>
        public static bool IsPluginInstall(InstalledApp installed)
        {
            return installed != null && installed.Folder.StartsWith(DashLaunchFolder + "/", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Why an install of the item can't go ahead as an update does, without asking; null when it can.
        /// A DashLaunch plugin that isn't one yet needs the player's yes, and an item that was installed as the other
        /// kind (an app that became a plugin, or the reverse) is uninstalled first, so nothing of it is left behind.</summary>
        public static string NeedsAsking(StoreApp app, bool allowed, InstalledApp installed)
        {
            if (installed != null && IsPluginInstall(installed) != app.IsDashLaunch)
            {
                return Strings.Format("Store.DashLaunch.KindChanged", app.Name);
            }
            if (app.IsDashLaunch && !allowed && !IsPluginInstall(installed))
            {
                return Strings.Get("Store.DashLaunch.NeedsYes");
            }
            return null;
        }

        /// <summary>What a folder holds: to compare a previous install with the new one.</summary>
        public sealed class Contents
        {
            public int Files;
            public long Bytes;
            /// <summary>The newest file's last write time (local), or null for no files.</summary>
            public DateTime? Newest;
        }

        /// <summary>A previous install the new one would replace.</summary>
        public sealed class Replacing
        {
            public string Folder;
            /// <summary>The version its store details give, or null (copied over by hand, or no version).</summary>
            public string Version;
            public Contents Before;
            public Contents After;
        }

        /// <summary>Stops the install going on: it throws OperationCanceledException, with nothing in place.</summary>
        public void Cancel()
        {
            cancelled = true;
        }

        /// <summary>Before an install is queued, on the thread that offers Cancel: a Cancel from then on is the new
        /// install's, also one made before its worker has started.</summary>
        public void Begin()
        {
            cancelled = false;
        }

        /// <summary>Whether the install going on is putting its files in place, which Cancel doesn't stop.</summary>
        public bool IsPlacing { get; private set; }

        private void ThrowIfCancelled()
        {
            if (cancelled)
            {
                throw new OperationCanceledException();
            }
        }

        /// <summary>Deletes what installs cut short (a crash, a power cut) left in each drive's Apps\_store.</summary>
        public void ClearStages()
        {
            foreach (Drive drive in Drives())
            {
                string stages = "/" + drive.Name + "/Apps/" + StageFolder;
                lock (stageLock)
                {
                    foreach (FileEntry left in ListOrEmpty(stages))
                    {
                        string path = stages + "/" + left.Name;
                        if (path == stageNow)
                        {
                            continue;
                        }
                        try
                        {
                            if (left.IsDirectory)
                            {
                                DeleteTree(path);
                            }
                            else
                            {
                                files.Delete(path, false);
                            }
                            Log.Write("Store: cleared {0}, left by an install cut short", path);
                        }
                        catch (Exception e)
                        {
                            Log.Write("Store: {0} not cleared: {1}", path, e.Message);
                        }
                    }
                    DeleteEmptyStages(stages);
                }
            }
        }

        private void DeleteEmptyStages(string stages)
        {
            try
            {
                if (StatOrNull(stages) != null && ListOrEmpty(stages).Count == 0)
                {
                    files.Delete(stages, true);
                }
            }
            catch (Exception e)
            {
                Log.Write("Store: {0} not cleared: {1}", stages, e.Message);
            }
        }

        // The package and what's in it are on the drive together until the package is deleted.
        private void CheckSpace(StoreApp app, string drive)
        {
            long need = Math.Max(0, app.Package.Size) + Math.Max(0, app.Package.Unpacked);
            long free = files.FreeSpace(drive);
            if (free >= 0 && need > free)
            {
                throw new IOException(Strings.Format("Store.NoSpace", SystemService.FormatSize(need),
                                                     Silverdash360.Services.Media.DriveMediaSource.NameOf(drive), SystemService.FormatSize(free)));
            }
        }

        /// <summary>Downloads the app's package and puts it on the drive (ignored for a plugin), on a worker thread.
        /// progress gets what's happening and how far, from 0 to 1 (or -1 when it can't be told). When a previous
        /// install is there, replace is asked (on this thread, waiting for the answer) once the new one is unpacked;
        /// false keeps the previous one and returns null. A null replace replaces it.</summary>
        public Result Install(StoreApp app, string drive, Action<string, double> progress, Func<Replacing, bool> replace)
        {
            string problem = app.CantInstall;
            if (problem != null)
            {
                throw new InvalidOperationException(problem);
            }
            string target = TargetOf(app, drive);
            drive = DriveOf(target);
            // The yes is for this install only, whatever comes of it.
            bool takeSlot = app.IsDashLaunch && dashLaunchYes == app.Id;
            dashLaunchYes = null;
            IsPlacing = false;
            // As the drives have it now, not as a list read earlier does.
            List<InstalledApp> installed = FindInstalled();
            string asking = NeedsAsking(app, takeSlot, installed.FirstOrDefault(i => i.Id == app.Id || (app.RepoId != 0 && i.RepoId == app.RepoId)));
            if (asking != null)
            {
                throw new InvalidOperationException(asking);
            }
            // Listing the drives takes a while, and Cancel is offered meanwhile.
            ThrowIfCancelled();
            if (app.IsDashLaunch)
            {
                CheckDashLaunch(app, target, takeSlot);
            }
            else if (!app.IsPlugin)
            {
                // An app or game that's on this drive already is updated where it is: the store may since have given it
                // another folder or category, and a second copy there would leave the first one listed, and its update
                // offered for ever.
                InstalledApp there = InstalledOn(installed, app, drive);
                if (there != null && !string.Equals(there.Folder, target, StringComparison.OrdinalIgnoreCase))
                {
                    Log.Write("Store: {0} is in {1}, and is updated there, not in {2}", app.Id, there.Folder, target);
                    target = there.Folder;
                }
            }
            string stage = "/" + drive + "/Apps/" + StageFolder + "/" + DateTime.UtcNow.Ticks.ToString("x");
            Action<string, double> report = progress;
            progress = (text, fraction) =>
            {
                ThrowIfCancelled();
                report(text, fraction);
            };
            try
            {
                CheckSpace(app, drive);
                lock (stageLock)
                {
                    stageNow = stage;
                    MakeFolders(stage);
                }
                string package = stage + "/package";
                System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
                long size = Download(app.Package, package, app.Name, progress);
                Log.Write("Store: {0} downloaded, {1} bytes in {2} ms", app.Id, size, clock.ElapsedMilliseconds);
                clock.Restart();

                progress(Strings.Format("Store.Extracting", app.Name), -1);
                string extracted = stage + "/x";
                MakeFolders(extracted);
                string root = extracted;
                if (app.Format == "files")
                {
                    root = extracted + "/" + SafePath(app.Package.Path ?? "");
                    MakeFolders(root);
                    if (app.Package.Archive == "7z")
                    {
                        Extract(package, root, progress, app.Name);
                        Log.Write("Store: {0} extracted in {1} ms", app.Id, clock.ElapsedMilliseconds);
                    }
                    else
                    {
                        files.Rename(package, root + "/" + SafeName(FileNameOf(app.Package.Url)));
                    }
                    root = extracted + "/" + app.Folder;
                    if (StatOrNull(root) == null)
                    {
                        throw new IOException(Strings.Format("Store.NotInPackage", app.Folder));
                    }
                }
                else if (app.Package.File != null && !app.IsPlugin)
                {
                    // Not an archive: the app's one file, its executable, alone in its folder (FORMAT.md, "The
                    // executable itself").
                    files.Rename(package, root + "/" + app.Package.File);
                }
                else
                {
                    Extract(package, root, progress, app.Name);
                    Log.Write("Store: {0} extracted in {1} ms", app.Id, clock.ElapsedMilliseconds);
                    // A plugin's file is looked for at the package's root, which FORMAT.md lets be one folder down
                    // (a zip made by zipping a folder). Other packages go on the drive as they are, as they always have.
                    if (app.IsDashLaunch || app.DashLaunchPlugin != null)
                    {
                        root = Unwrapped(root);
                    }
                }
                if (app.IsPlugin)
                {
                    CheckPlugin(app, root);
                }
                else if (app.IsDashLaunch)
                {
                    if (StatOrNull(root + "/" + app.Launch) == null)
                    {
                        throw new IOException(Strings.Format("Store.NotInPackage", app.Launch));
                    }
                }
                else
                {
                    AddArt(app, root);
                }
                ThrowIfCancelled();
                WriteManifest(app, root);

                string previous = app.IsPlugin ? HomeFolder + "/Plugins/" + app.Folder : target;
                if (replace != null && StatOrNull(previous) != null)
                {
                    InstalledApp before = ReadManifest(previous);
                    // The previous install in the new one's files only: what replacing it changes.
                    List<string> paths = new List<string>();
                    Contents after = Measure(root, paths);
                    Replacing question = new Replacing
                    {
                        Folder = previous,
                        Version = before != null && before.Version != "-" ? before.Version : null,
                        Before = MeasureAt(previous, paths),
                        After = after,
                    };
                    if (!replace(question))
                    {
                        Log.Write("Store: {0} kept as it was in {1}", app.Id, previous);
                        return null;
                    }
                }

                ThrowIfCancelled();
                IsPlacing = true;
                progress(Strings.Format("Store.Placing", app.Name), -1);
                Result result = new Result { Folder = target };
                if (app.IsPlugin && Silverdash360.Plugins.PluginRegistry.HotReload)
                {
                    // In place now: the one running is stopped and let go of, and the new one read and started.
                    Silverdash360.Plugins.PluginRegistry.Release(app.Folder);
                    MakeFolders(target.Substring(0, target.LastIndexOf('/')));
                    // The one installed is moved aside, beside the new one's files and not among the plugins, and
                    // deleted only once the new one is in its place: if that fails it's put back, and still there.
                    string aside = root + ReplacedSuffix;
                    bool had = StatOrNull(target) != null;
                    try
                    {
                        if (StatOrNull(aside) != null)
                        {
                            DeleteTree(aside);
                        }
                        if (had)
                        {
                            files.Rename(target, aside);
                        }
                        try
                        {
                            files.Rename(root, target);
                        }
                        catch (Exception)
                        {
                            if (had)
                            {
                                files.Rename(aside, target);
                                Log.Write("Store: plugin {0} couldn't be replaced; the one installed is back in place", app.Folder);
                            }
                            throw;
                        }
                    }
                    finally
                    {
                        // Whichever is in place now is read and started.
                        Silverdash360.Plugins.PluginRegistry.Rescan();
                    }
                    if (had)
                    {
                        try
                        {
                            DeleteTree(aside);
                        }
                        catch (Exception e)
                        {
                            Log.Write("Store: plugin {0}'s replaced files not deleted: {1}", app.Folder, e.Message);
                        }
                    }
                    result.Executables = new List<string>();
                    Log.Write("Store: plugin {0} put in place", app.Folder);
                }
                else if (app.IsPlugin)
                {
                    // In place at the next start (ApplyPending), when its DLL isn't loaded.
                    string pending = HomeFolder + "/" + PendingFolder;
                    MakeFolders(pending);
                    DeleteIfThere(pending + "/" + app.Folder + RemoveSuffix);
                    if (StatOrNull(pending + "/" + app.Folder) != null)
                    {
                        DeleteTree(pending + "/" + app.Folder);
                    }
                    files.Rename(root, pending + "/" + app.Folder);
                    result.NeedsRestart = true;
                }
                else
                {
                    if (app.IsDashLaunch)
                    {
                        // Again, now that the download is done: launch.ini may have changed meanwhile, and nothing is
                        // put on the drive when there's no slot for it.
                        CheckDashLaunch(app, target, takeSlot);
                    }
                    MakeFolders(target.Substring(0, target.LastIndexOf('/')));
                    string old = null;
                    if (StatOrNull(target) == null)
                    {
                        files.Rename(root, target);
                    }
                    else
                    {
                        old = OldExecutable(app, target, root);
                        byte[] detailsBefore = ReadIfThere(target + "/" + ManifestName);
                        if (old != null && !app.IsDashLaunch)
                        {
                            RemoveOld(app, target, old);
                        }
                        MoveOver(root, target, result.InUse);
                        if (result.InUse.Count > 0)
                        {
                            Log.Write("Store: {0} kept as they were, in use: {1}", app.Id, string.Join(", ", result.InUse.ToArray()));
                            // Not all of the new version is in: its details stay the old one's, so the update is still
                            // offered, and isn't shown as done.
                            if (detailsBefore != null)
                            {
                                using (Stream output = files.CreateStream(target + "/" + ManifestName))
                                {
                                    output.Write(detailsBefore, 0, detailsBefore.Length);
                                }
                            }
                        }
                    }
                    if (app.IsDashLaunch)
                    {
                        // Named in launch.ini once its file is in place: DashLaunch loads it as the console next starts.
                        // A new slot is taken only on the player's yes; an update keeps the slot it has, and a plugin
                        // the player took out of launch.ini stays out.
                        bool replaced = !result.InUse.Contains(app.Launch, StringComparer.OrdinalIgnoreCase);
                        if (replaced)
                        {
                            string ini;
                            result.DashLaunchSlot = DashLaunch().AddPlugin(DashLaunchPath(app, target), takeSlot, out ini);
                            result.DashLaunchIni = ini;
                            Log.Write(result.DashLaunchSlot != 0 ? "Store: {0} is DashLaunch's plugin{1} in {2}" : "Store: {0} has no slot in launch.ini, and none was taken",
                                      app.Id, result.DashLaunchSlot, ini);
                        }
                        // Its file under the name before goes only now, when launch.ini no longer names it.
                        if (old != null && replaced)
                        {
                            RemoveOld(app, target, old);
                        }
                    }
                    else
                    {
                        result.Executables = Executables(target);
                    }
                }
                Log.Write("Store: installed {0} {1} in {2}", app.Id, app.Version, target);
                return result;
            }
            finally
            {
                try
                {
                    if (StatOrNull(stage) != null)
                    {
                        DeleteTree(stage);
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Store: {0} not cleared: {1}", stage, e.Message);
                }
                lock (stageLock)
                {
                    stageNow = null;
                    DeleteEmptyStages("/" + drive + "/Apps/" + StageFolder);
                }
                // A Cancel was this install's: it doesn't stop a download made after it.
                cancelled = false;
            }
        }

        // The store's install of an app in a drive's Apps or Games, found as StoreService.InstalledOf finds it: by its
        // repository's number, or else its id.
        private static InstalledApp InstalledOn(List<InstalledApp> installed, StoreApp app, string drive)
        {
            // A folder right in Apps or Games: one deeper is a plugin's or a shell's, in the dashboard's own folder.
            List<InstalledApp> on = installed.Where(i => !i.Pending && i.Folder != null && i.Folder.LastIndexOf('/') > 0 &&
                (string.Equals(i.Folder.Substring(0, i.Folder.LastIndexOf('/')), "/" + drive + "/Apps", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(i.Folder.Substring(0, i.Folder.LastIndexOf('/')), "/" + drive + "/Games", StringComparison.OrdinalIgnoreCase))).ToList();
            InstalledApp same = app.RepoId != 0 ? on.FirstOrDefault(i => i.RepoId == app.RepoId) : null;
            return same ?? on.FirstOrDefault(i => string.Equals(i.Id, app.Id, StringComparison.OrdinalIgnoreCase));
        }

        private Silverdash360.Services.DashLaunch.DashLaunchConfig DashLaunch()
        {
            return new Silverdash360.Services.DashLaunch.DashLaunchConfig(files);
        }

        // The plugin's file as DashLaunch's launch.ini names it: Hdd:\DashLaunch\<folder>\<file>.xex.
        private static string DashLaunchPath(StoreApp app, string target)
        {
            return Silverdash360.Services.DashLaunch.DashLaunchConfig.ToDashLaunch(target + "/" + app.Launch);
        }

        // Before anything is downloaded: a DashLaunch plugin needs the hard drive, a launch.ini to be named in, and
        // a slot of it: the one it has already, or a free one. Another plugin's slot is never taken.
        private void CheckDashLaunch(StoreApp app, string target, bool takeSlot)
        {
            Silverdash360.Services.DashLaunch.DashLaunchConfig config = DashLaunch();
            if (!Drives().Any(d => d.Name == "Hdd1") || DashLaunchPath(app, target) == null)
            {
                throw new IOException(Strings.Get("Store.DashLaunch.NoDrive"));
            }
            string ini = config.ActivePath();
            if (ini == null)
            {
                throw new IOException(Strings.Get("Store.DashLaunch.NoFile"));
            }
            Silverdash360.Services.DashLaunch.LaunchIni read = config.Load(ini);
            if (takeSlot &&
                Silverdash360.Services.DashLaunch.DashLaunchConfig.SlotIn(read, Silverdash360.Services.DashLaunch.DashLaunchConfig.ToDashLaunch(target)) == 0 &&
                Silverdash360.Services.DashLaunch.DashLaunchConfig.FreeSlot(read) == 0)
            {
                throw new IOException(Strings.Get("Store.DashLaunch.NoSlot"));
            }
        }

        // A package that was the executable itself is replaced by the one after it: when a release names its file anew
        // (tube-0.4.6.xex, then tube-0.4.7.xex), or comes as a zip from then on, the old file would stay beside the new
        // and stay listed. The old install's file name, when the new one hasn't a file of that name; else null.
        private string OldExecutable(StoreApp app, string target, string root)
        {
            InstalledApp before = ReadManifest(target);
            string old = before != null ? JsonReader.String(StoreApp.Member(before.Manifest, "package") ?? new Dictionary<string, object>(), "file") : null;
            if (old == null || !ValidName(old) || string.Equals(old, app.Package.File, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(old, app.Launch, StringComparison.OrdinalIgnoreCase) || StatOrNull(root + "/" + old) != null)
            {
                // The new package has a file of that name: it replaces the old one, and is not to be deleted after.
                return null;
            }
            return old;
        }

        private void RemoveOld(StoreApp app, string target, string old)
        {
            if (StatOrNull(target + "/" + old) != null && !MakeWay(target + "/" + old))
            {
                Log.Write("Store: {0}'s earlier executable {1} is in use and stays", app.Id, old);
                return;
            }
            ExecutableScanner.SetAdded(target + "/" + old, null);
            Log.Write("Store: {0}'s earlier executable {1} removed", app.Id, old);
        }

        private byte[] ReadIfThere(string path)
        {
            try
            {
                return StatOrNull(path) != null ? files.ReadAllBytes(path) : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // A zip made by zipping a folder holds everything inside that one folder (FORMAT.md allows it): what's in it is
        // the package's root.
        private string Unwrapped(string root)
        {
            List<FileEntry> entries = files.List(root);
            return entries.Count == 1 && entries[0].IsDirectory ? root + "/" + entries[0].Name : root;
        }

        /// <summary>The files in a folder and its subfolders, but for the store's details and art; paths gets each
        /// one's path from the folder.</summary>
        public Contents Measure(string folder, List<string> paths)
        {
            Contents contents = new Contents();
            Measure(folder, "", contents, paths, 0);
            return contents;
        }

        /// <summary>The files of a folder at the given paths from it, the ones there: a previous install compared only
        /// in the files the new one has, not its saves or settings.</summary>
        public Contents MeasureAt(string folder, IEnumerable<string> paths)
        {
            Contents contents = new Contents();
            foreach (string path in paths)
            {
                FileEntry entry = StatOrNull(folder + "/" + path);
                if (entry != null && !entry.IsDirectory)
                {
                    Count(contents, entry);
                }
            }
            return contents;
        }

        private void Measure(string folder, string prefix, Contents contents, List<string> paths, int depth)
        {
            foreach (FileEntry entry in ListOrEmpty(folder))
            {
                if (entry.IsDirectory)
                {
                    // The art the store adds, written at each install, would always be the newest.
                    if (depth == 0 && string.Equals(entry.Name, ArtFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    if (depth < 16)
                    {
                        Measure(folder + "/" + entry.Name, prefix + entry.Name + "/", contents, paths, depth + 1);
                    }
                    continue;
                }
                if (depth == 0 && string.Equals(entry.Name, ManifestName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                paths.Add(prefix + entry.Name);
                Count(contents, entry);
            }
        }

        private static void Count(Contents contents, FileEntry entry)
        {
            contents.Files++;
            contents.Bytes += entry.Size;
            if (contents.Newest == null || entry.Modified > contents.Newest.Value)
            {
                contents.Newest = entry.Modified;
            }
        }

        /// <summary>Takes an app off its drive, or a plugin off at the next start.</summary>
        public bool Uninstall(InstalledApp app)
        {
            string plugins = HomeFolder + "/" + Silverdash360.Plugins.PluginRegistry.FolderName + "/";
            string pending = HomeFolder + "/" + PendingFolder;
            if (app.Pending)
            {
                DeleteTree(app.Folder);
                string name = app.Folder.Substring(app.Folder.LastIndexOf('/') + 1);
                if (StatOrNull(plugins + name) == null)
                {
                    return false;
                }
                app = ReadManifest(plugins + name) ?? new InstalledApp { Folder = plugins + name };
            }
            if (app.Folder.StartsWith(plugins, StringComparison.OrdinalIgnoreCase) && Silverdash360.Plugins.PluginRegistry.HotReload)
            {
                // Off now: stopped and let go of, then its folder deleted.
                string id = app.Folder.Substring(plugins.Length);
                Silverdash360.Plugins.PluginRegistry.Release(id);
                DeleteTree(app.Folder);
                DeleteIfThere(pending + "/" + id + RemoveSuffix);
                Log.Write("Store: plugin {0} taken off", id);
                Silverdash360.Plugins.PluginRegistry.Rescan();
                return false;
            }
            if (app.Folder.StartsWith(plugins, StringComparison.OrdinalIgnoreCase))
            {
                MakeFolders(pending);
                string name = app.Folder.Substring(plugins.Length);
                using (Stream marker = files.CreateStream(pending + "/" + name + RemoveSuffix))
                {
                }
                return true;
            }
            // Out of launch.ini first, so DashLaunch isn't left naming a file that's gone: every slot that names a file
            // of this folder, a DashLaunch plugin's or an app's that came with one.
            string named = Silverdash360.Services.DashLaunch.DashLaunchConfig.ToDashLaunch(app.Folder);
            try
            {
                if (named != null && DashLaunch().RemovePluginsIn(named))
                {
                    Log.Write("Store: {0} taken out of launch.ini", named);
                }
            }
            catch (Exception e)
            {
                // A plugin's folder isn't removed while launch.ini still names it; an app's is, as its plugin may never
                // have been named.
                if (app.Folder.StartsWith(DashLaunchFolder + "/", StringComparison.OrdinalIgnoreCase))
                {
                    throw;
                }
                Log.Write("Store: launch.ini wasn't checked for {0}: {1}", named, e.Message);
            }
            DeleteTree(app.Folder);
            foreach (KeyValuePair<string, string> added in ExecutableScanner.Added())
            {
                if (added.Key.StartsWith(app.Folder + "/", StringComparison.OrdinalIgnoreCase))
                {
                    ExecutableScanner.SetAdded(added.Key, null);
                }
            }
            return false;
        }

        /// <summary>At the start, before the plugins are read: puts plugins installed or updated last time in place,
        /// and takes off the ones removed, with their native images.</summary>
        public void ApplyPending()
        {
            string home = HomeFolder;
            string pending = home + "/" + PendingFolder;
            List<FileEntry> waiting = ListOrEmpty(pending);
            if (waiting.Count == 0)
            {
                return;
            }
            string plugins = home + "/" + Silverdash360.Plugins.PluginRegistry.FolderName;
            foreach (FileEntry entry in waiting)
            {
                string name = entry.IsDirectory ? entry.Name
                    : entry.Name.EndsWith(RemoveSuffix) ? entry.Name.Substring(0, entry.Name.Length - RemoveSuffix.Length) : null;
                if (name == null)
                {
                    continue;
                }
                try
                {
                    string old = plugins + "/" + name;
                    if (StatOrNull(old) != null)
                    {
                        InstalledApp was = ReadManifest(old);
                        string assembly = was != null ? JsonReader.String(was.Manifest, "assembly") : null;
                        DeleteTree(old);
                        DropImage(assembly);
                    }
                    if (entry.IsDirectory)
                    {
                        MakeFolders(plugins);
                        InstalledApp next = ReadManifest(pending + "/" + name);
                        DropImage(next != null ? JsonReader.String(next.Manifest, "assembly") : null);
                        files.Rename(pending + "/" + name, old);
                        Log.Write("Store: plugin {0} put in place", name);
                    }
                    else
                    {
                        files.Delete(pending + "/" + entry.Name, false);
                        Log.Write("Store: plugin {0} taken off", name);
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Store: plugin {0} not put in place: {1}", name, e.Message);
                }
            }
            if (ListOrEmpty(pending).Count == 0)
            {
                DeleteIfThere(pending, true);
            }
        }

        // A name with no folder or drive in it, of any length (a PC's plugin may have a long one).
        private static bool PlainName(string name)
        {
            return name.Length > 0 && name != "." && name != ".." && name.IndexOfAny(new[] { '/', '\\', ':' }) < 0;
        }

        // A plugin's native image, compiled on the console from the DLL replaced.
        private static void DropImage(string assembly)
        {
            // Only by a plain name: one with a folder in it would name a file somewhere else.
            if (!string.IsNullOrEmpty(assembly) && PlainName(assembly))
            {
                Silverdash360.Shells.PluginImages.Remove(assembly);
            }
        }

        internal long Download(StoreFile file, string path, string name, Action<string, double> progress)
        {
            string agent = file.UserAgent ?? "Silverdash360/" + BuildInfo.Version;
            string url = Silverdash360.Services.Media.Http.Offline(new Uri(file.Url)).ToString();
            // Nothing past the size the store gives is read.
            using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 20, MaxResponseBytes = Math.Max(0, file.Size), AllowUncheckable = file.AllowUncheckable })
            using (Stream output = files.CreateStream(path))
            using (HashingStream hashed = new HashingStream(new BufferedStream(output, 256 * 1024)))
            {
                HttpsResponse response = null;
                Exception failed = null;
                System.Threading.Thread worker = new System.Threading.Thread(() =>
                {
                    try
                    {
                        response = client.Download(url, new[] { "User-Agent: " + agent, "Accept: " + (file.Accept ?? "*/*") }, hashed);
                    }
                    catch (Exception e)
                    {
                        failed = e;
                    }
                }) { IsBackground = true, Name = "Store download" };
                worker.Start();
                long before = -1;
                int quiet = 0;
                while (!worker.Join(250))
                {
                    long total = client.BytesTotal > 0 ? client.BytesTotal : file.Size;
                    long got = client.BytesReceived;
                    quiet = got == before ? quiet + 1 : 0;
                    before = got;
                    if (cancelled || quiet > IdleSeconds * 4)
                    {
                        client.Cancel();
                        // It ends as its connection closes; a thread that doesn't is left, with nothing to write to.
                        worker.Join(5000);
                        ThrowIfCancelled();
                        throw new IOException(Strings.Format("Store.DownloadFailed", Strings.Get("Store.Stalled")));
                    }
                    progress(Strings.Format("Store.Downloading", name, Megabytes(got), total > 0 ? Megabytes(total) : "?"),
                             total > 0 ? Math.Min(1.0, (double)got / total) : -1);
                }
                if (failed != null)
                {
                    throw new IOException(Strings.Format("Store.DownloadFailed", failed.Message), failed);
                }
                if (response.CertificateProblem != null)
                {
                    Log.Write("Store: {0} comes from a server whose certificate couldn't be checked ({1})", name, response.CertificateProblem);
                }
                if (response.Status < 200 || response.Status >= 300)
                {
                    throw new IOException(Strings.Format("Store.DownloadStatus", response.Status));
                }
                hashed.Flush();
                if (file.Size >= 0 && hashed.Length != file.Size)
                {
                    throw new IOException(Strings.Format("Store.WrongSize", hashed.Length, file.Size));
                }
                if (file.Sha256 != null && !string.Equals(hashed.Hex(), file.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    throw new IOException(Strings.Get("Store.WrongHash"));
                }
                if (hashed.Length == 0)
                {
                    throw new IOException(Strings.Get("Store.Empty"));
                }
                return hashed.Length;
            }
        }

        private static string Megabytes(long bytes)
        {
            return (bytes / 1048576.0).ToString("0.0");
        }

        /// <summary>For the debug channel: downloads an app's package and times reading it, unpacking it to nothing, and
        /// unpacking it to the drive.</summary>
        public string Bench(StoreApp app, string drive)
        {
            string stage = "/" + drive + "/Apps/" + StageFolder + "/bench";
            if (StatOrNull(stage) != null)
            {
                DeleteTree(stage);
            }
            MakeFolders(stage);
            try
            {
                Action<string, double> quiet = (t, f) => { };
                System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
                long size = Download(app.Package, stage + "/package", app.Name, quiet);
                long downloaded = clock.ElapsedMilliseconds;
                clock.Restart();
                byte[] block = new byte[256 * 1024];
                using (Stream input = files.OpenStream(stage + "/package"))
                {
                    while (input.Read(block, 0, block.Length) > 0)
                    {
                    }
                }
                long read = clock.ElapsedMilliseconds;
                clock.Restart();
                string kind = Decode(stage + "/package", false);
                long decoded = clock.ElapsedMilliseconds;
                clock.Restart();
                // A zip with SharpCompress's own Deflate as well, to compare.
                string other = "";
                if (kind.StartsWith("Zip"))
                {
                    Decode(stage + "/package", true);
                    other = string.Format(" (managed Deflate {0} ms)", clock.ElapsedMilliseconds);
                    clock.Restart();
                }
                MakeFolders(stage + "/x");
                Extract(stage + "/package", stage + "/x", quiet, app.Name);
                long extracted = clock.ElapsedMilliseconds;
                return string.Format("{0} bytes ({5}): downloaded in {1} ms, read in {2} ms, unpacked to nothing in {3} ms{6}, to the drive in {4} ms",
                                     size, downloaded, read, decoded, extracted, kind, other);
            }
            finally
            {
                DeleteTree(stage);
            }
        }

        // Unpacks an archive to nothing, for store.bench; returns its kind.
        private string Decode(string archivePath, bool managedDeflate)
        {
            using (Stream input = files.OpenStream(archivePath))
            using (BufferedStream buffered = new BufferedStream(input, 256 * 1024))
            {
                return ForEachEntry(buffered, managedDeflate, size => { }, entry =>
                {
                    if (!entry.IsDirectory)
                    {
                        entry.Write(new Crc32Stream(Stream.Null));
                    }
                });
            }
        }

        // A zip or 7z archive's files into a folder, keeping its folders. Entry names are made safe: no "..", no drive,
        // and each name cut to the console's 42 characters.
        internal void Extract(string archivePath, string folder, Action<string, double> progress, string name)
        {
            HashSet<string> made = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { folder };
            // The files written: two entries that come to one name on the drive (by case, or once cut to its 42
            // characters) would leave only the later one, with the install shown as done.
            HashSet<string> written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (Stream input = files.OpenStream(archivePath))
            using (BufferedStream buffered = new BufferedStream(input, 256 * 1024))
            {
                long total = 1;
                long done = 0;
                int count = 0;
                bool datesSet = true;
                string kind = ForEachEntry(buffered, false, size => total = Math.Max(1, size), delegate(Unpacked entry)
                {
                    if (entry.IsEncrypted)
                    {
                        throw new IOException(Strings.Get("Store.Encrypted"));
                    }
                    string relative = SafePath(entry.Key ?? "");
                    if (relative.Length == 0)
                    {
                        return;
                    }
                    string path = folder + "/" + relative;
                    if (entry.IsDirectory)
                    {
                        MakeFolders(path, made);
                        return;
                    }
                    if (!written.Add(path))
                    {
                        Log.Write("Store: {0} is in the package twice, as the drive names it ({1})", relative, entry.Key);
                        throw new IOException(Strings.Format("Store.Damaged", relative));
                    }
                    MakeFolders(path.Substring(0, path.LastIndexOf('/')), made);
                    using (Stream output = files.CreateStream(path))
                    using (BufferedStream buffer = new BufferedStream(output, 256 * 1024))
                    {
                        // SharpCompress's readers don't check what they unpack: a damaged archive would leave damaged
                        // files.
                        Crc32Stream checksum = new Crc32Stream(buffer);
                        entry.Write(checksum);
                        if (entry.Crc != 0 && entry.Crc != checksum.Value)
                        {
                            throw new IOException(Strings.Format("Store.Damaged", relative));
                        }
                    }
                    // The file's date as the archive has it, not the time it was unpacked: what a later install is
                    // compared with.
                    if (entry.Modified.HasValue && datesSet)
                    {
                        try
                        {
                            files.SetModified(path, entry.Modified.Value);
                        }
                        catch (Exception e)
                        {
                            datesSet = false;
                            Log.Write("Store: file dates not set: {0}", e.Message);
                        }
                    }
                    done += entry.Size;
                    if (++count % 8 == 0)
                    {
                        progress(Strings.Format("Store.Extracting", name), Math.Min(1.0, (double)done / total));
                    }
                });
                Log.Write("Store: {0} files, {1} bytes unpacked ({2})", count, done, kind);
            }
        }

        // An archive's entry.
        private sealed class Unpacked
        {
            public string Key;
            public bool IsDirectory;
            public bool IsEncrypted;
            public long Size;
            /// <summary>0 when the archive has none.</summary>
            public uint Crc;
            public DateTime? Modified;
            /// <summary>Writes the entry's contents to a stream.</summary>
            public Action<Stream> Write;
        }

        // SharpCompress with the runtime's Deflate (System.IO.Compression, native zlib-ng) in place of its own managed
        // one, which unpacks zips several times slower; 7z's LZMA stays SharpCompress's.
        // Made when an archive is first opened, not with the class: the class is used at every start (ApplyPending),
        // and making this there loaded SharpCompress (2.5 MB) and compiled its start-up and a regular expression's.
        // And in a class of its own: a static field of SharpCompress's type in this one had the runtime load
        // SharpCompress.dll to lay the class out, at every start all the same (2026-12-24: 21 ms of reading).
        private static class Providers
        {
            public static readonly CompressionProviderRegistry SystemDeflate =
                CompressionProviderRegistry.Default.With(new SystemDeflateCompressionProvider());
        }

        private static CompressionProviderRegistry SystemDeflate
        {
            get { return Providers.SystemDeflate; }
        }

        // Each entry in the archive's order, after total gets the size of everything in it; returns what kind of
        // archive it was. managedDeflate uses SharpCompress's own Deflate, for store.bench to compare.
        private static string ForEachEntry(Stream input, bool managedDeflate, Action<long> total, Action<Unpacked> each)
        {
            ReaderOptions options = new ReaderOptions { LeaveStreamOpen = true }
                .WithProviders(managedDeflate ? CompressionProviderRegistry.Default : SystemDeflate);
            using (IArchive archive = ArchiveFactory.OpenArchive(input, options))
            {
                total(archive.Entries.Sum(e => e.Size));
                ForEachEntry(archive, (entry, write) => each(new Unpacked
                {
                    Key = entry.Key,
                    IsDirectory = entry.IsDirectory,
                    IsEncrypted = entry.IsEncrypted,
                    Size = entry.Size,
                    Crc = (uint)entry.Crc,
                    Modified = entry.LastModifiedTime,
                    Write = write,
                }));
                return archive.Type + ", " + (archive.IsSolid ? "solid" : "not solid");
            }
        }

        // A SharpCompress archive's entries in order, with what writes each one's contents to a stream. A solid or 7z
        // archive is read through once (its entries share a compressed stream); a zip's entries are opened one by one.
        private static void ForEachEntry(IArchive archive, Action<IEntry, Action<Stream>> each)
        {
            if (archive.IsSolid || archive.Type == ArchiveType.SevenZip)
            {
                using (IReader reader = archive.ExtractAllEntries())
                {
                    while (reader.MoveToNextEntry())
                    {
                        each(reader.Entry, target => reader.WriteEntryTo(target));
                    }
                }
                return;
            }
            foreach (IArchiveEntry entry in archive.Entries)
            {
                IArchiveEntry current = entry;
                each(entry, target =>
                {
                    using (Stream input = current.OpenEntryStream())
                    {
                        input.CopyTo(target, 64 * 1024);
                    }
                });
            }
        }

        /// <summary>An archive's path made safe for the console: / separators, no "." or "..", no drive, names cut to 42
        /// characters (keeping the extension).</summary>
        public static string SafePath(string path)
        {
            List<string> parts = new List<string>();
            foreach (string part in path.Replace('\\', '/').Split('/'))
            {
                if (part.Length == 0 || part == ".")
                {
                    continue;
                }
                if (part == ".." || part.IndexOf(':') >= 0)
                {
                    throw new IOException(Strings.Format("Store.BadPath", path));
                }
                parts.Add(SafeName(part));
            }
            return string.Join("/", parts.ToArray());
        }

        private static string SafeName(string name)
        {
            foreach (char c in new[] { '*', '?', '"', '<', '>', '|' })
            {
                name = name.Replace(c, '_');
            }
            // A PC's drives take long names, and an exe app's files are named by one another (a .NET app's DLLs).
            if (name.Length <= MaxName || Silverdash360.Plugins.PluginRegistry.HotReload)
            {
                return name;
            }
            string extension = System.IO.Path.GetExtension(name);
            if (extension.Length > 10)
            {
                extension = "";
            }
            return name.Substring(0, MaxName - extension.Length) + extension;
        }

        private static string FileNameOf(string url)
        {
            string path = new Uri(url).AbsolutePath;
            string name = Uri.UnescapeDataString(path.Substring(path.LastIndexOf('/') + 1));
            // What was escaped in the address may be a separator, and one name is all it gives.
            foreach (char c in new[] { '/', '\\', ':' })
            {
                name = name.Replace(c, '_');
            }
            name = name.TrimEnd('.', ' ');
            return name.Length > 0 ? name : "file";
        }

        private void CheckPlugin(StoreApp app, string root)
        {
            byte[] manifest = ReadAll(root + "/" + Silverdash360.Plugins.PluginRegistry.ManifestName, 1 << 20);
            IDictionary<string, object> json = manifest == null ? null
                : JsonReader.Parse(Encoding.UTF8.GetString(manifest)) as IDictionary<string, object>;
            if (json == null || JsonReader.String(json, "id") != app.Folder ||
                StatOrNull(root + "/" + Silverdash360.Plugins.PluginRegistry.AssemblyFile) == null)
            {
                throw new IOException(Strings.Get("Store.NotAPlugin"));
            }
            // Before anything is replaced: a plugin that can't run here would only show as failed after a restart.
            string misfit = StoreApp.Misfit(JsonReader.String(json, "minSilverdash"), (int)JsonReader.Number(json, "api", 0));
            if (misfit != null)
            {
                throw new IOException(misfit);
            }
            string assembly = JsonReader.String(json, "assembly");
            // A plain name, which the check below is by: one with a folder in it would pass as no DLL of Silverdash's.
            if (assembly != null && !PlainName(assembly))
            {
                throw new IOException(Strings.Get("Store.NotAPlugin"));
            }
            if (assembly != null && Silverdash360.Shells.PluginImages.IsPackages(assembly))
            {
                throw new IOException(Strings.Format("Plugins.State.NameTaken", assembly));
            }
        }

        // The store's icon and details for the title's page, when the package brings none (CustomArt).
        private void AddArt(StoreApp app, string root)
        {
            string art = root + "/" + CustomArt.FolderName;
            try
            {
                MakeFolders(art);
                if (app.Icon != null && StatOrNull(art + "/" + CustomArt.Icon) == null)
                {
                    using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 15, TimeoutSeconds = 60, MaxResponseBytes = 1 << 20 })
                    {
                        HttpsResponse response = client.Send("GET", Silverdash360.Services.Media.Http.Offline(new Uri(app.Icon)).ToString(), new[] { "User-Agent: Silverdash360/" + BuildInfo.Version }, null);
                        if (response.Status == 200 && response.Body != null && response.Body.Length > 0)
                        {
                            WriteAll(art + "/" + CustomArt.Icon, response.Body);
                        }
                    }
                }
                if (StatOrNull(art + "/info.json") == null)
                {
                    Dictionary<string, object> info = new Dictionary<string, object>
                    {
                        { "title", new Dictionary<string, object> { { "full", app.Name } } },
                        { "description", new Dictionary<string, object> { { "full", app.Description ?? app.Summary } } },
                        { "developer", app.Author },
                    };
                    WriteAll(art + "/info.json", Encoding.UTF8.GetBytes(Json.Write(info)));
                }
            }
            catch (Exception e)
            {
                // The app works without them.
                Log.Write("Store: {0}'s art not added: {1}", app.Id, e.Message);
            }
        }

        private void WriteManifest(StoreApp app, string root)
        {
            Dictionary<string, object> saved = new Dictionary<string, object>(app.Json);
            saved["installed"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            WriteAll(root + "/" + ManifestName, Encoding.UTF8.GetBytes(Json.Write(saved)));
        }

        /// <summary>What an executable's name ends with where this Silverdash360 runs.</summary>
#if SILVERDASH_PC
        public const string ExecutableEnding = ".exe";
#else
        public const string ExecutableEnding = ".xex";
#endif

        /// <summary>The executables in an app's folder and the folders in it, default.xex first.</summary>
        public List<string> Executables(string folder)
        {
            List<string> found = new List<string>();
            Collect(folder, 0, found);
            return found.OrderBy(p => p.Substring(folder.Length).Count(c => c == '/'))
                        .ThenBy(p => p.EndsWith("/default.xex", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                        .ThenBy(p => p, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private void Collect(string folder, int depth, List<string> found)
        {
            foreach (FileEntry entry in ListOrEmpty(folder))
            {
                if (entry.IsDirectory)
                {
                    if (depth < 2 && entry.Name != CustomArt.FolderName)
                    {
                        Collect(folder + "/" + entry.Name, depth + 1, found);
                    }
                }
                else if (entry.Name.EndsWith(ExecutableEnding, StringComparison.OrdinalIgnoreCase))
                {
                    found.Add(folder + "/" + entry.Name);
                }
            }
        }

        // ---- Files ----

        // Moves a folder's files over another's, replacing what's there and keeping the rest.
        // The name a file that's in use is moved to, out of the new one's way: one in a folder, gone at the next install.
        private const string AsideName = "~replaced.bin";

        // A file that can't be deleted because something has it open (a plugin that DashLaunch loaded as the console
        // started) is moved aside under another name, which an open file often allows. False when neither worked:
        // the old file stays, and the new one isn't put in.
        private bool MakeWay(string target)
        {
            try
            {
                files.Delete(target, false);
                return true;
            }
            catch (Exception e)
            {
                Log.Write("Store: {0} couldn't be deleted ({1}); moving it aside", target, e.Message);
            }
            string aside = target.Substring(0, target.LastIndexOf('/') + 1) + AsideName;
            try
            {
                if (StatOrNull(aside) != null)
                {
                    files.Delete(aside, false);
                }
                files.Rename(target, aside);
                return true;
            }
            catch (Exception e)
            {
                Log.Write("Store: {0} couldn't be moved aside: {1}", target, e.Message);
                return false;
            }
        }

        private void MoveOver(string from, string to, List<string> inUse = null)
        {
            // What an install before moved aside can go now, if nothing has it open any more.
            try
            {
                if (StatOrNull(to + "/" + AsideName) != null)
                {
                    files.Delete(to + "/" + AsideName, false);
                }
            }
            catch (Exception)
            {
            }
            // The store's details last: if a file can't be moved the old details stay, and the update is still offered,
            // not shown as done over a mix of old and new files.
            foreach (FileEntry entry in files.List(from).OrderBy(e => string.Equals(e.Name, ManifestName, StringComparison.OrdinalIgnoreCase) ? 1 : 0))
            {
                string source = from + "/" + entry.Name, target = to + "/" + entry.Name;
                FileEntry there = StatOrNull(target);
                if (entry.IsDirectory)
                {
                    if (there == null)
                    {
                        files.Rename(source, target);
                    }
                    else
                    {
                        if (!there.IsDirectory)
                        {
                            files.Delete(target, false);
                            files.Rename(source, target);
                            continue;
                        }
                        MoveOver(source, target, inUse);
                    }
                    continue;
                }
                if (there != null)
                {
                    if (there.IsDirectory)
                    {
                        DeleteTree(target);
                    }
                    else if (inUse == null)
                    {
                        files.Delete(target, false);
                    }
                    else if (!MakeWay(target))
                    {
                        inUse.Add(entry.Name);
                        continue;
                    }
                }
                files.Rename(source, target);
            }
        }

        /// <summary>Deletes a folder and everything in it.</summary>
        public void DeleteTree(string path)
        {
            foreach (FileEntry entry in ListOrEmpty(path))
            {
                if (entry.IsDirectory)
                {
                    DeleteTree(path + "/" + entry.Name);
                }
                else
                {
                    files.Delete(path + "/" + entry.Name, false);
                }
            }
            files.Delete(path, true);
        }

        private void MakeFolders(string path)
        {
            MakeFolders(path, null);
        }

        private void MakeFolders(string path, HashSet<string> made)
        {
            if (made != null && made.Contains(path))
            {
                return;
            }
            FileEntry entry = StatOrNull(path);
            if (entry == null)
            {
                int slash = path.LastIndexOf('/');
                if (slash > 0 && path.IndexOf('/', 1) < slash)
                {
                    MakeFolders(path.Substring(0, slash), made);
                }
                files.CreateDirectory(path);
            }
            else if (!entry.IsDirectory)
            {
                throw new IOException(Strings.Format("Store.NotAFolder", path));
            }
            if (made != null)
            {
                made.Add(path);
            }
        }

        private void DeleteIfThere(string path)
        {
            DeleteIfThere(path, false);
        }

        private void DeleteIfThere(string path, bool directory)
        {
            try
            {
                if (StatOrNull(path) != null)
                {
                    files.Delete(path, directory);
                }
            }
            catch (Exception e)
            {
                Log.Write("Store: {0} not deleted: {1}", path, e.Message);
            }
        }

        private FileEntry StatOrNull(string path)
        {
            try
            {
                return files.Stat(path);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private List<FileEntry> ListOrEmpty(string path)
        {
            try
            {
                return files.List(path);
            }
            catch (Exception)
            {
                return new List<FileEntry>();
            }
        }

        private byte[] ReadAll(string path, int max)
        {
            FileEntry entry = StatOrNull(path);
            if (entry == null || entry.IsDirectory || entry.Size > max)
            {
                return null;
            }
            using (Stream input = files.OpenStream(path))
            {
                byte[] bytes = new byte[entry.Size];
                int got = 0;
                while (got < bytes.Length)
                {
                    int n = input.Read(bytes, got, bytes.Length - got);
                    if (n <= 0)
                    {
                        break;
                    }
                    got += n;
                }
                return bytes;
            }
        }

        /// <summary>Writes a text file, replacing one that's there.</summary>
        public void WriteText(string path, string text)
        {
            WriteAll(path, Encoding.UTF8.GetBytes(text));
        }

        private void WriteAll(string path, byte[] bytes)
        {
            using (Stream output = files.CreateStream(path))
            {
                output.Write(bytes, 0, bytes.Length);
            }
        }

        // Counts and hashes what's written through it.
        private sealed class HashingStream : Stream
        {
            private readonly Stream inner;
            private readonly IncrementalHash sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            private long length;

            public HashingStream(Stream inner)
            {
                this.inner = inner;
            }

            public string Hex()
            {
                StringBuilder hex = new StringBuilder(64);
                foreach (byte b in sha.GetHashAndReset())
                {
                    hex.Append(b.ToString("x2"));
                }
                return hex.ToString();
            }

            public override bool CanRead { get { return false; } }
            public override bool CanSeek { get { return false; } }
            public override bool CanWrite { get { return true; } }
            public override long Length { get { return length; } }
            public override long Position { get { return length; } set { throw new NotSupportedException(); } }

            public override void Write(byte[] buffer, int offset, int count)
            {
                sha.AppendData(buffer, offset, count);
                inner.Write(buffer, offset, count);
                length += count;
            }

            public override void Flush()
            {
                inner.Flush();
            }

            public override int Read(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
            public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
            public override void SetLength(long value) { throw new NotSupportedException(); }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    inner.Dispose();
                    sha.Dispose();
                }
                base.Dispose(disposing);
            }
        }
    }
}
