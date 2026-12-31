using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services.Files;
using Silverdash360.Services.Media;
using Silverdash360.Services.Store;
using Silverlight360;
using Silverlight360.Https;

namespace Silverdash360.Services
{
    /// <summary>
    /// Updates from the GitHub releases tools/Release.ps1 publishes. A check
    /// asks GitHub's API for the latest release; one with a higher version
    /// than this build's, and not skipped, is offered. An update downloads
    /// the release's zip through the API (github.com itself doesn't answer
    /// the console, api.github.com and the file storage do), checks its size
    /// and SHA-256 against the release's, unpacks it in the dashboard's
    /// folder and has the kit's updater (Adk360.Platform.AppUpdater) put its
    /// files in place: the new version's own planner (updater\planner.dll,
    /// which UpdatePlanner.cs is part of) plans the job and does its steps
    /// here, each file there moved into the bak folder and the new one into
    /// its place, and what this run can't do, the running default.xex, is
    /// left to updater\updater.xex, which the dashboard starts in its place
    /// and which starts the new version. A job that fails has the version in
    /// bak put back (RollBack). At a start, AtStart goes on with a job cut
    /// short, and CleanUp settles a new version in once (AppUpdater.Settle),
    /// however it got there. bak keeps the version replaced until the next
    /// update. Recover is for a swap cut short by 1.1.0 and older, which
    /// moved the files themselves and kept a journal.
    /// </summary>
    public sealed class UpdateService
    {
        public const string LatestUrl = "https://api.github.com/repos/Digiex/Silverdash360/releases/latest";

        /// <summary>Where the latest release is read: GitHub's, unless a test (update.check) names another.</summary>
        public static string Source = LatestUrl;
        private const string SkipSetting = "update.skip";
        private const string NewSuffix = ".new";
        private const string OldSuffix = ".old";

        // The release's zip for the console, among its files: Silverdash360-Xbox360-<version>.zip. The Silverlight
        // builds' updater (0.5.0 and older) takes the release's first zip by name instead: AutoUpdate.zip, the same
        // in every release, the last Silverlight build (the Silverdash360 repository's silverlight-autoupdate branch), which
        // takes this zip in turn.
        // A PC's is Silverdash360-Windows-<version>.zip, which none of the console's updaters take: it doesn't start
        // with their prefix, nor is it Silverdash360-<digits and dots>.zip, and it sorts after AutoUpdate.zip.
#if SILVERDASH_PC
        private const string ZipPrefix = "Silverdash360-Windows-";

        // The program, which a PC build's zip has and a console's doesn't.
        private const string HostName = "Silverdash360.exe";
#else
        private const string ZipPrefix = "Silverdash360-Xbox360-";

        // The host, which an Avalonia build's zip has.
        private const string HostName = "default.xex";
#endif

        // Every file of the build, a path a line (the ADK's package and aot commands write it). A DLL beside the host
        // that it doesn't name, nor ni.txt, is moved into the bak folder by the update (or at the start, after a copy
        // from a PC): the host loads every DLL in its folder, a Silverlight build's or an older release's too. A folder,
        // not a .bak suffix: the drive's names stop at 42 characters (Microsoft.Web.Media.SmoothStreaming.dll.bak is 44).
        public const string FileList = "files.txt";
        private const string ImageList = "ni.txt";
        public const string RetiredFolder = "bak";

        // Files in a release's zip that aren't the dashboard's to install.
        private static readonly string[] NotInstalled = { "LICENSE.md", "INSTALL.txt" };

        // Where an update is downloaded and unpacked, in the dashboard's folder.
        private const string StageFolder = "_release";
        private const string ZipName = "release.zip";
        private const string UnpackedFolder = "files";

        // The journal of a swap by 1.1.0 and older, in the dashboard's folder from before its first rename until after
        // its last: the paths it places, a line each, then the line that says the list is whole. One found at a start
        // was cut short, and is finished or undone (Recover).
        public const string JournalName = "updating.txt";
        private const string JournalEnd = "#end";

        // Placed last by Recover, once everything they load is in place.
        private static readonly string[] PlacedLast = { "Silverdash360.dll", HostName };

        private readonly XboxFileSystem files;
        private readonly StoreInstaller installer;

        public UpdateService(XboxFileSystem files)
        {
            this.files = files;
            installer = new StoreInstaller(files);
        }

        /// <summary>A published release.</summary>
        public sealed class Release
        {
            public Version Version;
            public string Tag;
            public string Name;
            /// <summary>Its notes, as the release has them (Markdown).</summary>
            public string Notes;
            /// <summary>The release's page on the web, for reading the notes in a browser.</summary>
            public string Page;
            /// <summary>The API's URL for the zip, which answers with the file.</summary>
            public string ZipUrl;
            public long ZipSize;
            /// <summary>The zip's SHA-256 in hex, or null when GitHub gives none.</summary>
            public string ZipSha256;
            /// <summary>The certificate of the server it was read from, or its zip's, couldn't be checked: out of its
            /// dates, or from an unknown authority. The update page says so.</summary>
            public bool CertificateUnchecked;
        }

        /// <summary>This build's version; what follows a - or + in it (a pre-release's name) left out.</summary>
        public static Version Current
        {
            get
            {
                string text = BuildInfo.Version;
                int cut = text.IndexOfAny(new[] { '-', '+' });
                try
                {
                    return ToVersion(cut < 0 ? text : text.Substring(0, cut));
                }
                catch (Exception)
                {
                    return new Version(0, 0);
                }
            }
        }

        // A version as a tag has it: "v1.2.0", or "v2" for 2.0, which Version takes no one-part text for.
        private static Version ToVersion(string text)
        {
            text = text.Trim().TrimStart('v');
            return new Version(text.IndexOf('.') < 0 ? text + ".0" : text);
        }

        /// <summary>An update's files are in place, and the run that put them there is still the one before's.</summary>
        public bool Installed { get; private set; }

        /// <summary>The release found to offer, until the user answers it.</summary>
        public Release Offered { get; set; }

        /// <summary>
        /// Asks GitHub for the latest release, and calls back on the UI thread
        /// with it, or with null and why: it isn't newer than the version
        /// given, is skipped (unless skipped ones count, as when the user asks),
        /// or couldn't be read.
        /// </summary>
        public void Check(Version than, bool offerSkipped, Action<Release, string> done)
        {
            Get(new Uri(Source), null, delegate(HttpsResponse response, Exception error)
            {
                Release release = null;
                string why = null;
                if (error != null)
                {
                    // curl's message, or GitHub's status: the log keeps it,
                    // settings says what it most likely means.
                    Log.Write("Update check failed: {0}", error.Message);
                    why = Strings.Get("Update.Check.Unreachable");
                }
                else
                {
                    try
                    {
                        release = Parse(response.Text);
                        if (release == null)
                        {
                            why = Strings.Get("Update.Check.NotInstallable");
                        }
                        else if (response.CertificateProblem != null)
                        {
                            Log.Write("Update check: the server's certificate couldn't be checked ({0})", response.CertificateProblem);
                            release.CertificateUnchecked = true;
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Write("Update check: the answer is unreadable: {0}", e.Message);
                        why = Strings.Get("Update.Check.Unreadable");
                    }
                }
                if (release != null && release.Version <= than)
                {
                    Log.Write("Update check: {0} is the latest", release.Tag);
                    why = Strings.Format("Update.Check.UpToDate", BuildInfo.Version);
                    release = null;
                }
                else if (release != null && !offerSkipped && release.Tag == Settings.Get(SkipSetting, ""))
                {
                    Log.Write("Update check: {0} is out, and skipped", release.Tag);
                    why = Strings.Format("Update.Check.Skipped", release.Version);
                    release = null;
                }
                else if (release != null)
                {
                    Log.Write("Update check: {0} is out", release.Tag);
                }
                done(release, why);
            });
        }

        /// <summary>Doesn't offer the release again.</summary>
        public void Skip(Release release)
        {
            Settings.Set(SkipSetting, release.Tag);
        }

        /// <summary>The releases' pages on the web, before a release's tag.</summary>
        public const string ReleasePages = "https://github.com/Digiex/Silverdash360/releases/tag/";

        // The page the release names for itself when it's one of the project's own, else the tag's: what the answer
        // says isn't opened in a browser unchecked.
        internal static string PageOf(string named, string tag)
        {
            // Compared as it's understood, not as it's written: "releases/tag/../.." is another page.
            Uri page = Browser.WebAddress(named), pages = new Uri(ReleasePages);
            if (page != null && page.Scheme == Uri.UriSchemeHttps && page.IsDefaultPort && page.UserInfo.Length == 0 &&
                string.Equals(page.Host, pages.Host, StringComparison.OrdinalIgnoreCase) &&
                page.AbsolutePath.StartsWith(pages.AbsolutePath, StringComparison.OrdinalIgnoreCase))
            {
                string release = Uri.UnescapeDataString(page.AbsolutePath.Substring(pages.AbsolutePath.Length));
                if (release.Length > 0 && release.IndexOfAny(new[] { '/', '\\' }) < 0 && !release.Contains(".."))
                {
                    return page.AbsoluteUri;
                }
            }
            return ReleasePages + Uri.EscapeDataString(tag);
        }

        private static Release Parse(string json)
        {
            IDictionary<string, object> latest = (IDictionary<string, object>)JsonReader.Parse(json);
            string tag = JsonReader.String(latest, "tag_name");
            Version version;
            try
            {
                version = ToVersion(tag);
            }
            catch (Exception)
            {
                Log.Write("Update check: the latest release's tag {0} isn't a version", tag);
                return null;
            }
            Release release = new Release
            {
                Version = version,
                Tag = tag,
                Name = JsonReader.String(latest, "name") ?? "Silverdash360 " + version,
                Notes = JsonReader.String(latest, "body") ?? "",
                Page = PageOf(JsonReader.String(latest, "html_url"), tag),
            };
            object assets;
            if (latest.TryGetValue("assets", out assets) && assets is List<object>)
            {
                foreach (object item in (List<object>)assets)
                {
                    IDictionary<string, object> asset = item as IDictionary<string, object>;
                    string name = asset != null ? JsonReader.String(asset, "name") : null;
                    if (name != null && name.StartsWith(ZipPrefix, StringComparison.OrdinalIgnoreCase) &&
                        name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    {
                        release.ZipUrl = JsonReader.String(asset, "url");
                        release.ZipSize = (long)JsonReader.Number(asset, "size", -1);
                        string digest = JsonReader.String(asset, "digest");
                        if (digest != null && digest.StartsWith("sha256:"))
                        {
                            release.ZipSha256 = digest.Substring(7).ToLowerInvariant();
                        }
                        break;
                    }
                }
            }
            if (release.ZipUrl == null)
            {
                Log.Write("Update check: {0} has no {1}*.zip", tag, ZipPrefix);
                return null;
            }
            return release;
        }

        /// <summary>
        /// Downloads the release and puts its files in place, telling how it
        /// goes on the UI thread (a text, and how much is done from 0 to 1, or
        /// -1 when that isn't known), then starts the dashboard again. failed is
        /// called, on the UI thread, when it couldn't, with the files as they
        /// were.
        /// </summary>
        public void Install(Release release, Action<string, double> progress, Action<string> failed)
        {
            Run(release, progress, failed, stage =>
            {
                string zip = stage + "/" + ZipName;
                // The download is the first half of the bar, the unpacking the second.
                Download(release, zip, (text, fraction) => Background.OnUi(() => progress(text, fraction < 0 ? -1 : fraction / 2)));
                return zip;
            });
        }

        /// <summary>Installs a release's zip from the console's drives, as Install does once it's downloaded (the
        /// debug server's update.install).</summary>
        public void InstallZip(Release release, string zipPath, Action<string, double> progress, Action<string> failed)
        {
            Run(release, progress, failed, stage => zipPath);
        }

        /// <summary>Downloads the release, checked against its size and SHA-256, without installing it; done gets
        /// its size, or what went wrong, on the UI thread.</summary>
        public void Verify(Release release, Action<long, string> done)
        {
            Background.Run(() =>
            {
                string stage = Stage(Folder());
                try
                {
                    string zip = stage + "/" + ZipName;
                    Download(release, zip, (text, fraction) => { });
                    return files.Stat(zip).Size;
                }
                finally
                {
                    installer.DeleteTree(stage);
                }
            }, (size, error) => done(error == null ? size : -1, error != null ? error.Message : null));
        }

        // The download, the unpacking and the swap, on a worker thread, through a staging folder in the dashboard's
        // folder: the same drive, so each file is renamed into place, and no file is held in memory (the store's
        // download and SharpCompress unpacking, each file checked against its CRC). zipOf gets the zip there.
        private void Run(Release release, Action<string, double> progress, Action<string> failed, Func<string, string> zipOf)
        {
            progress(Strings.Format("Update.Downloading", release.Name), 0);
            Background.Run(() =>
            {
                string folder = Folder();
                string stage = Stage(folder);
                try
                {
                    string zip = zipOf(stage);
                    Background.OnUi(() => progress(Strings.Format("Update.Installing", release.Name), 0.5));
                    string unpacked = stage + "/" + UnpackedFolder;
                    files.CreateDirectory(unpacked);
                    installer.Extract(zip, unpacked,
                                      (text, fraction) => Background.OnUi(() => progress(text, fraction < 0 ? -1 : 0.5 + fraction / 2)),
                                      release.Name);
                    if (files.Stat(unpacked + "/Silverdash360.dll") == null)
                    {
                        throw new InvalidOperationException(Strings.Get("Update.Zip.NoDll"));
                    }
                    // A zip without this build's host is another build's: the console's on a PC, or a PC's on the console.
                    if (files.Stat(unpacked + "/" + HostName) == null)
                    {
                        throw new InvalidOperationException(Strings.Format("Update.Zip.OtherBuild", HostName));
                    }
                    // Not the dashboard's to install.
                    foreach (string name in NotInstalled)
                    {
                        DeleteIfThere(unpacked + "/" + name);
                    }
                    return Apply(folder, (done, steps) => Background.OnUi(() => progress(Strings.Format("Update.Installing", release.Name), -1)));
                }
                finally
                {
                    try
                    {
                        // A job left to updater.xex, or one from before that the start has yet to put right, still
                        // needs what's there.
                        if (files.Stat(folder + "/" + JournalName) == null && !JobWaits)
                        {
                            installer.DeleteTree(stage);
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Write("Update: {0} not deleted: {1}", stage, e.Message);
                    }
                }
            }, delegate(int count, Exception error)
            {
                if (error != null)
                {
                    Log.Write("Update {0} not installed: {1}", release.Tag, error);
                    failed(Strings.Format("Update.InstallFailed", error.Message));
                    return;
                }
                Log.Write("Installed {0}: {1} files; starting it", release.Tag, count);
                Installed = true;
                progress(Strings.Format("Update.Starting", release.Name), 1);
                try
                {
                    StartNext();
#if SILVERDASH_PC
                    // The next run is started, and this one's window is closing.
                    return;
#endif
                }
                catch (Exception e)
                {
                    Log.Write("Update: {0} not started: {1}", release.Tag, e.Message);
                }
                // The new files are in place and this run goes on: said, so that the page isn't left waiting.
                Log.Write("Update: {0} is installed, and wasn't started", release.Tag);
                failed(Strings.Format("Store.InstalledRestart", release.Name));
            });
        }

        // The zip, also from a server whose certificate can't be checked, so that a console with a wrong clock or without
        // a new authority's root isn't left on an old version. That's when the zip's SHA-256 came from a server that was
        // checked, which then vouches for it, or the user has been told. Else it fails once, and the update page tells.
        private void Download(Release release, string zip, Action<string, double> progress)
        {
            try
            {
                installer.Download(FileOf(release), zip, release.Name, progress);
            }
            catch (IOException e) when (!release.CertificateUnchecked && release.ZipSha256 == null &&
                                        e.InnerException is HttpsException https && https.Code == HttpsException.BadCertificate)
            {
                release.CertificateUnchecked = true;
                throw;
            }
        }

        // GitHub's API answers an asset's URL with the file when asked for application/octet-stream.
        private static StoreFile FileOf(Release release)
        {
            return new StoreFile
            {
                Url = release.ZipUrl, Size = release.ZipSize, Sha256 = release.ZipSha256, Accept = "application/octet-stream",
                AllowUncheckable = release.CertificateUnchecked || release.ZipSha256 != null,
            };
        }

        // Settling in and installing both write the updater's job and the staging folder: one at a time. An install
        // waits for a settling under way to end, and once one has begun this run settles nothing more: the version
        // it installs settles itself in.
        private static readonly object settling = new object();
        private static bool installing;

        // A new, empty staging folder.
        private string Stage(string folder)
        {
            lock (settling)
            {
                installing = true;
            }
            string stage = folder + "/" + StageFolder;
            // A swap cut short that the start couldn't put right still needs what's there.
            if (files.Stat(folder + "/" + JournalName) != null)
            {
                throw new IOException(Strings.Get("Update.FolderReadOnly"));
            }
            if (files.Stat(stage) != null)
            {
                installer.DeleteTree(stage);
            }
            files.CreateDirectory(stage);
            return stage;
        }

        // A job of the kit's updater is in the folder: one left to updater.xex, or one cut short.
        private static bool JobWaits
        {
            get { return File.Exists(System.IO.Path.Combine(Adk360.Platform.AppUpdater.AppFolder, "updater", "update.job")); }
        }

        private const string RollBackMark = "updater/rollback";

        /// <summary>What the start found of an update's job (AtStart); null before that.</summary>
        public static Adk360.Platform.UpdateStart Started { get; private set; }

        // Has the kit's updater put the unpacked version in place (AppUpdater.Apply): the version's own planner plans
        // the job, and does it here as far as this run can. What it leaves, the running default.xex, is updater.xex's,
        // which StartNext starts. A job that fails with nothing to hand it to has the version in bak put back. The
        // job's steps.
        private int Apply(string folder, Action<int, int> progress)
        {
            SetKeep(folder);
            Adk360.Platform.UpdateRun run = Adk360.Platform.AppUpdater.Apply(StageFolder + "/" + UnpackedFolder,
                p => progress(p.Done, p.Steps), BuildInfo.Version);
            if (run.Finished)
            {
                Log.Write("Update: {0} steps done; the version replaced is in {1}", run.Steps, RetiredFolder);
            }
            else if (Adk360.Platform.AppUpdater.HandsOver)
            {
                Log.Write("Update: {0} of {1} steps done here ({2}); the rest is updater.xex's", run.DoneBefore + run.DoneNow, run.Steps, run.Error);
            }
            else
            {
                Log.Write("Update: step {0} of {1} failed: {2}", run.DoneBefore + run.DoneNow + 1, run.Steps, run.Error);
                bool back = RollBack(folder);
                if (back && !Adk360.Platform.AppUpdater.HandsOver)
                {
                    Try(() => DeleteIfThere(folder + "/" + RollBackMark), "deleting " + RollBackMark);
                }
                throw new IOException(run.Error ?? "a step failed");
            }
            return run.Steps;
        }

        // The DLLs beside the host that aren't an older version's though no file list names them: the images ni.txt
        // names, and plugins' and shells' copies.
        private void SetKeep(string folder)
        {
            HashSet<string> images = ReadLines(folder + "/" + ImageList);
            HashSet<string> plugins = PluginCopies(folder);
            Adk360.Platform.AppUpdater.Keep = name => (images != null && images.Contains(name)) || plugins.Contains(BaseName(name));
        }

        // Puts the version in bak back, after a job that failed: each file there over the one in its place, the host
        // last, and the DLLs beside the host that the version in bak doesn't list deleted (its host would load them).
        // A job like an update's: what this run can't do is left to updater.xex. False with no version in bak, or
        // when it failed too.
        private bool RollBack(string folder)
        {
            try
            {
                Adk360.Platform.AppUpdater.Forget();
                string retired = folder + "/" + RetiredFolder;
                if (files.Stat(retired) == null)
                {
                    Log.Write("Update: no version in {0} to put back", RetiredFolder);
                    return false;
                }
                List<string> paths = new List<string>();
                Collect(retired, "", paths);
                if (paths.Count == 0)
                {
                    return false;
                }
                var job = new Adk360.Platform.UpdateJob();
                foreach (string relative in paths.Where(p => !IsPlacedLast(p)).Concat(paths.Where(IsPlacedLast)))
                {
                    job.Replace(RetiredFolder + "/" + relative, relative);
                }
                HashSet<string> listed = ReadLines(retired + "/" + FileList) ?? ReadLines(folder + "/" + FileList);
                if (listed != null)
                {
                    SetKeep(folder);
                    foreach (FileEntry entry in files.List(folder))
                    {
                        if (!entry.IsDirectory && entry.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) &&
                            !entry.Name.EndsWith(".ni.dll", StringComparison.OrdinalIgnoreCase) && !listed.Contains(entry.Name) &&
                            !paths.Contains(entry.Name) && Adk360.Platform.AppUpdater.Keep(entry.Name) != true)
                        {
                            job.Delete(entry.Name, true);
                        }
                    }
                }
                using (Stream mark = files.CreateStream(folder + "/" + RollBackMark))
                {
                    mark.WriteByte((byte)'1');
                }
                Adk360.Platform.UpdateRun run = Adk360.Platform.AppUpdater.Apply(job);
                Log.Write("Update: the version in {0} {1}", RetiredFolder,
                          run.Finished ? "is back" : Adk360.Platform.AppUpdater.HandsOver ? "is put back by updater.xex" : "isn't all back: " + run.Error);
                if (!run.Finished && !Adk360.Platform.AppUpdater.HandsOver)
                {
                    Adk360.Platform.AppUpdater.Forget();
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                Log.Write("Update: the version in {0} wasn't put back: {1}", RetiredFolder, e.Message);
                return false;
            }
        }

        /// <summary>
        /// Looks at what became of the kit's updater's job, at the start, before more of the build's files load: a
        /// job cut short is gone on with (by updater.xex on the console), one that failed has the version in bak put
        /// back, once. True when another run takes this one's place for that.
        /// </summary>
        public bool AtStart(Action startNext = null)
        {
            next = startNext ?? StartNext;
            try
            {
                string folder = AppFolder.Path(files);
                if (folder == null || files.IsReadOnly(folder))
                {
                    return false;
                }
                Adk360.Platform.UpdateStart start = Adk360.Platform.AppUpdater.OnStart(BuildInfo.Version);
                Started = start;
                bool undone = files.Stat(folder + "/" + RollBackMark) != null;
                switch (start.State)
                {
                    case Adk360.Platform.UpdateState.Finished:
                        if (undone)
                        {
                            Log.Write("Update: the last one failed, and the version before it is back");
                            Try(() => DeleteIfThere(folder + "/" + RollBackMark), "deleting " + RollBackMark);
                        }
                        else
                        {
                            Log.Write(start.Settled ? "Update: this version has settled in" : "Update: finished; this is the new version's first start");
                        }
                        return false;
                    case Adk360.Platform.UpdateState.Interrupted:
                        Log.Write("Update: a job was cut short at step {0} of {1}", start.StepsDone + 1, start.Steps);
                        if (Adk360.Platform.AppUpdater.HandsOver)
                        {
                            next();
                            return true;
                        }
                        SetKeep(folder);
                        Adk360.Platform.UpdateRun run = Adk360.Platform.AppUpdater.Continue();
                        if (run != null && run.Finished)
                        {
                            next();
                            return true;
                        }
                        return Failed(folder, start.Settling, undone);
                    case Adk360.Platform.UpdateState.Failed:
                        Log.Write("Update: a job failed at step {0} of {1}{2}", start.StepsDone + 1, start.Steps,
                                  string.IsNullOrEmpty(start.Log) ? "" : "; updater.xex's log:\n" + start.Log.Trim());
                        return Failed(folder, start.Settling, undone);
                }
            }
            catch (Exception e)
            {
                Log.Write("Update: the last one's job wasn't looked at: {0}", e.Message);
            }
            return false;
        }

        // What AtStart starts in this run's place: StartNext, or a PC's own way before its window is up.
        private Action next = StartNext;

        private const string SettleFailedSetting = "update.settle.failed";

        // A job that failed for good: a version settling in isn't tried again, an update has the version in bak put
        // back, and a putting back is given up.
        private bool Failed(string folder, bool settling, bool undone)
        {
            if (settling)
            {
                Adk360.Platform.AppUpdater.Forget();
                Settings.Set(SettleFailedSetting, BuildInfo.Version);
                Log.Write("Update: this version didn't settle in; not tried again");
                return false;
            }
            if (undone)
            {
                Adk360.Platform.AppUpdater.Forget();
                Try(() => DeleteIfThere(folder + "/" + RollBackMark), "deleting " + RollBackMark);
                Log.Write("Update: putting the version in {0} back failed too; the files are as that left them", RetiredFolder);
                return false;
            }
            if (!RollBack(folder))
            {
                Try(() => DeleteIfThere(folder + "/" + RollBackMark), "deleting " + RollBackMark);
                return false;
            }
            next();
            return true;
        }

        // Starts what comes next: updater.xex when a job waits for it, which starts the dashboard when it's done, or
        // else the dashboard again.
        private static void StartNext()
        {
#if !SILVERDASH_PC
            if (Adk360.Platform.AppUpdater.HandsOver)
            {
                string device = AppFolder.DevicePath();
                if (device != null)
                {
                    Log.Write("Update: starting updater.xex for the rest");
                    SystemService.Leave(() =>
                    {
                        // Let the log line and the screen out first.
                        Thread.Sleep(300);
                        Xam.XamLoaderLaunchTitleEx(device + @"\updater\updater.xex", device + @"\updater", null, 0);
                    });
                    return;
                }
            }
#endif
            Restart();
        }

        private static bool IsPlacedLast(string relative)
        {
            foreach (string name in PlacedLast)
            {
                if (string.Equals(relative, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // Moves each of the paths still in the staging folder into place, the file there into bak, then the DLLs the
        // new build doesn't list into bak, then the host and Silverdash360.dll. A path that's no longer in the staging
        // folder was placed before the swap was cut short.
        private void Place(string folder, string unpacked, List<string> paths)
        {
            foreach (string relative in paths.Where(p => !IsPlacedLast(p)))
            {
                PlaceOne(folder, unpacked, relative);
            }
            foreach (string name in Unlisted(folder))
            {
                Retire(folder, name);
            }
            foreach (string relative in paths.Where(IsPlacedLast))
            {
                PlaceOne(folder, unpacked, relative);
            }
        }

        private void PlaceOne(string folder, string unpacked, string relative)
        {
            string staged = unpacked + "/" + relative;
            if (files.Stat(staged) == null)
            {
                return;
            }
            string path = folder + "/" + relative;
            CreateFolders(path.Substring(0, path.LastIndexOf('/')));
            if (files.Stat(path) != null)
            {
                Retire(folder, relative);
            }
            files.Rename(staged, path);
        }

        // Undoes Place, however far it got: each new file in place goes back into the staging folder (moved, not
        // deleted: a file this run has loaded can't be, and the swap can still be finished from there), and the file
        // bak has for it back into its place; then the DLLs of the old build that Place moved into bak. A file in place
        // with nothing in bak is a new one the old build didn't have, to the swap that just placed it (placedNow); at a
        // later start there's no telling whose it is, and it's left. False when a file didn't go back.
        private bool PutBack(string folder, string unpacked, List<string> paths, bool placedNow)
        {
            string retired = folder + "/" + RetiredFolder;
            bool all = true;
            // The last placed first.
            foreach (string relative in paths.Where(IsPlacedLast).Concat(paths.Where(p => !IsPlacedLast(p))))
            {
                try
                {
                    string path = folder + "/" + relative, kept = retired + "/" + relative, staged = unpacked + "/" + relative;
                    bool isKept = files.Stat(kept) != null, there = files.Stat(path) != null;
                    if (files.Stat(staged) != null)
                    {
                        // Not placed: what's in its place is the old file, unless that had just gone into bak.
                        if (isKept && !there)
                        {
                            files.Rename(kept, path);
                        }
                        continue;
                    }
                    if (there && (isKept || placedNow))
                    {
                        CreateFolders(staged.Substring(0, staged.LastIndexOf('/')));
                        files.Rename(path, staged);
                    }
                    if (isKept)
                    {
                        files.Rename(kept, path);
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Update: putting back {0} failed: {1}", relative, e.Message);
                    all = false;
                }
            }
            try
            {
                // The old build's list is back by now; one from before there was a list has every DLL in bak back.
                HashSet<string> listed = ReadLines(folder + "/" + FileList);
                if (files.Stat(retired) != null)
                {
                    foreach (FileEntry entry in files.List(retired))
                    {
                        if (!entry.IsDirectory && entry.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) &&
                            (listed == null || listed.Contains(entry.Name)) && files.Stat(folder + "/" + entry.Name) == null)
                        {
                            files.Rename(retired + "/" + entry.Name, folder + "/" + entry.Name);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Update: putting back the DLLs in {0} failed: {1}", RetiredFolder, e.Message);
                all = false;
            }
            return all;
        }

        // The journal's paths; null for one that wasn't written to its end, or isn't a list of paths in the folder.
        private List<string> ReadJournal(string journal)
        {
            byte[] bytes = files.ReadAllBytes(journal);
            List<string> paths = new List<string>();
            foreach (string line in Encoding.UTF8.GetString(bytes, 0, bytes.Length).Split('\n'))
            {
                string path = line.Trim().Trim('\uFEFF');
                if (path == JournalEnd)
                {
                    return paths;
                }
                if (path.StartsWith("/") || path.Contains("..") || path.IndexOfAny(new[] { ':', '\\' }) >= 0)
                {
                    return null;
                }
                if (path.Length > 0)
                {
                    paths.Add(path);
                }
            }
            return null;
        }

        /// <summary>
        /// Puts right an update whose swap was cut short, by the journal it left: finished from the staging folder
        /// where that's still there, else, or where finishing fails, the version in bak put back. Called at the
        /// start, before more of the build's files load. True when it did either: the run has loaded files of both
        /// versions by then, and is to start again. False with nothing to put right, or when it couldn't be (the
        /// journal stays, for the next start).
        /// </summary>
        public bool Recover()
        {
            try
            {
                string folder = AppFolder.Path(files);
                if (folder == null)
                {
                    return false;
                }
                string journal = folder + "/" + JournalName;
                if (files.Stat(journal) == null || files.IsReadOnly(folder))
                {
                    return false;
                }
                List<string> paths = ReadJournal(journal);
                if (paths == null)
                {
                    // Cut short while the journal was written: no file had moved.
                    Log.Write("Update: {0} is unfinished; deleted", JournalName);
                    files.Delete(journal, false);
                    return false;
                }
                string stage = folder + "/" + StageFolder;
                string unpacked = stage + "/" + UnpackedFolder;
                Log.Write("Update: the last one was cut short while its {0} files were put in place", paths.Count);
                bool finished = false;
                if (files.Stat(unpacked) != null &&
                    paths.All(p => files.Stat(unpacked + "/" + p) != null || files.Stat(folder + "/" + p) != null))
                {
                    try
                    {
                        Place(folder, unpacked, paths);
                        finished = true;
                        Log.Write("Update: finished from {0}", StageFolder);
                    }
                    catch (Exception e)
                    {
                        Log.Write("Update: not finished: {0}", e.Message);
                    }
                }
                if (!finished)
                {
                    if (!PutBack(folder, unpacked, paths, false))
                    {
                        Log.Write("Update: the version in {0} isn't all back; {1} stays", RetiredFolder, JournalName);
                        return false;
                    }
                    // A DLL only the new build has would be loaded by the old one's host.
                    Try(() => RetireUnlisted(folder), "moving the new build's DLLs away");
                    Log.Write("Update: the version in {0} is back", RetiredFolder);
                }
                files.Delete(journal, false);
                Try(() =>
                {
                    if (files.Stat(stage) != null)
                    {
                        installer.DeleteTree(stage);
                    }
                }, "deleting " + StageFolder);
                return true;
            }
            catch (Exception e)
            {
                Log.Write("Update: the one cut short wasn't put right: {0}", e.Message);
                return false;
            }
        }

        private static void Try(Action action, string what)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                Log.Write("Update: {0} failed: {1}", what, e.Message);
            }
        }

        // Moves one of the dashboard's files into the bak folder, under the same path there.
        private void Retire(string folder, string relative)
        {
            string path = folder + "/" + RetiredFolder + "/" + relative;
            CreateFolders(path.Substring(0, path.LastIndexOf('/')));
            DeleteIfThere(path);
            files.Rename(folder + "/" + relative, path);
        }

        // The files under a folder, as paths from it, without the ones not installed.
        private void Collect(string folder, string prefix, List<string> paths)
        {
            foreach (FileEntry entry in files.List(folder))
            {
                if (entry.IsDirectory)
                {
                    Collect(folder + "/" + entry.Name, prefix + entry.Name + "/", paths);
                }
                else if (prefix.Length > 0 || Array.IndexOf(NotInstalled, entry.Name) < 0)
                {
                    paths.Add(prefix + entry.Name);
                }
            }
        }

        /// <summary>
        /// Deletes the files an update left (the ones it replaced, and any it
        /// didn't finish), and the ones an older release had that a newer one
        /// replaced under another name, on a background thread. An update cut
        /// short is put right first, where the start hasn't done that already,
        /// and the dashboard started again.
        /// </summary>
        public void CleanUp()
        {
            Background.Run(() =>
            {
                // Nothing to tidy where the folder can't be written (a run in an emulator, from a disc).
                string folder = AppFolder.Path(files);
                if (folder == null || files.IsReadOnly(folder))
                {
                    return 0;
                }
                if (Recover())
                {
                    return 1;
                }
                // One that couldn't be put right keeps the staging folder and bak, for the next start to try with.
                if (files.Stat(folder + "/" + JournalName) != null)
                {
                    return 0;
                }
                // Nor one the kit's updater has under way.
                if (JobWaits)
                {
                    return 0;
                }
                if (files.Stat(folder + "/" + StageFolder) != null)
                {
                    installer.DeleteTree(folder + "/" + StageFolder);
                }
                Settle(folder);
                return 0;
            }, (r, e) =>
            {
                if (e != null)
                {
                    Log.Write("Update: couldn't tidy the dashboard's folder: {0}", e.Message);
                }
                else if (r == 1)
                {
                    Log.Write("Update: starting again with the files put right");
                    Restart();
                }
            });
        }

        // Settles this version in, once (AppUpdater.Settle, told by updater\version): an older version's DLLs beside
        // the host go into bak, and the version's planner (UpdatePlanner.cs) deletes what older releases left. After
        // the start's own work, since it loads the planner. A step this run can't do is left for the next start,
        // which has updater.xex do it (AtStart).
        private void Settle(string folder)
        {
            if (Started == null || !Started.NeedsSettling || Settings.Get(SettleFailedSetting, "") == BuildInfo.Version)
            {
                return;
            }
            Thread.Sleep(20000);
            lock (settling)
            {
                if (installing)
                {
                    Log.Write("Update: an update is being installed; version {0} isn't settled in", BuildInfo.Version);
                    return;
                }
                SettleNow(folder);
            }
        }

        private void SettleNow(string folder)
        {
            SetKeep(folder);
            Adk360.Platform.UpdateRun run = Adk360.Platform.AppUpdater.Settle(null, BuildInfo.Version);
            if (run == null)
            {
                return;
            }
            // What the Silverlight builds' updater left.
            CleanUp(folder, 0);
            if (run.Finished)
            {
                Log.Write("Update: version {0} has settled in{1}: {2} steps", BuildInfo.Version,
                          Started.From.Length > 0 ? " after " + Started.From : "", run.Steps);
            }
            else if (Adk360.Platform.AppUpdater.HandsOver)
            {
                Log.Write("Update: settling in stopped at step {0} of {1} ({2}); updater.xex does the rest at the next start",
                          run.DoneBefore + run.DoneNow + 1, run.Steps, run.Error);
            }
            else
            {
                Failed(folder, true, false);
            }
        }

        private void CleanUp(string folder, int depth)
        {
            foreach (FileEntry entry in files.List(folder))
            {
                string path = folder + "/" + entry.Name;
                if (entry.IsDirectory)
                {
                    // Not the dashboard's data, a staged build or what an older one left, nor the plugins' and shells'
                    // folders, whose files are theirs to name.
                    if (depth < 2 && entry.Name != AppStorage.FolderName && entry.Name != AppFolder.StagingFolder &&
                        entry.Name != RetiredFolder && entry.Name != "updater" &&
                        !string.Equals(entry.Name, Plugins.PluginRegistry.FolderName, StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(entry.Name, Shells.ShellRegistry.PluginFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        CleanUp(path, depth + 1);
                    }
                }
                else if (entry.Name.EndsWith(OldSuffix) || entry.Name.EndsWith(NewSuffix))
                {
                    files.Delete(path, false);
                    Log.Write("Update: deleted {0}", path);
                }
            }
        }

        // Moves what Unlisted finds into the bak folder: after a copy from a PC over an older version, as an update moves
        // them itself before the new version starts (Swap).
        private void RetireUnlisted(string folder)
        {
            foreach (string name in Unlisted(folder))
            {
                try
                {
                    Retire(folder, name);
                    Log.Write("Update: {0} isn't this build's; moved into {1}", name, RetiredFolder);
                }
                catch (Exception e)
                {
                    Log.Write("Update: {0} not moved into {1}: {2}", name, RetiredFolder, e.Message);
                }
            }
        }

        // The DLLs beside the host that the build's file list doesn't name, nor ni.txt, plugins' copies left out. None
        // without a list (a build from before 2026-12-13).
        private List<string> Unlisted(string folder)
        {
            List<string> names = new List<string>();
            HashSet<string> listed = ReadLines(folder + "/" + FileList);
            if (listed == null)
            {
                return names;
            }
            HashSet<string> images = ReadLines(folder + "/" + ImageList);
            HashSet<string> plugins = PluginCopies(folder);
            foreach (FileEntry entry in files.List(folder))
            {
                if (!entry.IsDirectory && entry.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) &&
                    !listed.Contains(entry.Name) && (images == null || !images.Contains(entry.Name)) &&
                    !plugins.Contains(BaseName(entry.Name)))
                {
                    names.Add(entry.Name);
                }
            }
            return names;
        }

        // A list file's entries: each line's first word (ni.txt has "<file> <base> <end>"), / for \, case ignored;
        // null when there's no file.
        private HashSet<string> ReadLines(string path)
        {
            FileEntry entry = files.Stat(path);
            if (entry == null || entry.IsDirectory || entry.Size > 1 << 20)
            {
                return null;
            }
            byte[] bytes = files.ReadAllBytes(path);
            HashSet<string> lines = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in Encoding.UTF8.GetString(bytes, 0, bytes.Length).Split('\n'))
            {
                // A byte order mark, as an editor may put before the first line, isn't part of its name.
                string entryName = line.Trim().Trim('\uFEFF').Split(' ')[0].Replace('\\', '/');
                if (entryName.Length > 0 && !entryName.StartsWith("#"))
                {
                    lines.Add(entryName);
                }
            }
            return lines;
        }

        private string Folder()
        {
            string folder = AppFolder.Path(files);
            if (folder == null || files.IsReadOnly(folder))
            {
                throw new IOException(Strings.Get("Update.FolderReadOnly"));
            }
            return folder;
        }

        private void DeleteIfThere(string path)
        {
            if (files.Stat(path) != null)
            {
                files.Delete(path, false);
            }
        }

        private void CreateFolders(string path)
        {
            if (files.Stat(path) != null)
            {
                return;
            }
            int slash = path.LastIndexOf('/');
            if (slash > 0)
            {
                CreateFolders(path.Substring(0, slash));
            }
            files.CreateDirectory(path);
        }

        // Starts the dashboard again from its folder, so the new files load.
        private static void Restart()
        {
            SystemService.RestartDashboard();
        }

        // A GET through Silverlight360.Https on a background thread, following the
        // release's redirect to GitHub's file storage; done is called on the
        // UI thread. The platform's HttpWebRequest reaches api.github.com,
        // but it knows only the console's old certificate authorities (it
        // can't reach github.com itself), so a change of GitHub's
        // certificates could cut updates off; Silverlight360.Https has Mozilla's roots. A certificate that can't be
        // checked, out of its dates or from an authority newer than those roots, doesn't stop it either: the answer says so.
        private static void Get(Uri url, string accept, Action<HttpsResponse, Exception> done)
        {
            url = Http.Offline(url);
            Background.Run(() =>
            {
                // A release's answer is some tens of kilobytes: one far larger isn't read into memory.
                using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 15, TimeoutSeconds = 300, MaxResponseBytes = 4 << 20, AllowUncheckable = true })
                {
                    // GitHub's API turns away a request with no User-Agent.
                    HttpsResponse response = client.Send("GET", url.ToString(),
                        new[] { "Accept: " + (accept ?? "application/vnd.github+json"), "User-Agent: Silverdash360/" + BuildInfo.Version },
                        null);
                    if (response.Status != 200)
                    {
                        throw new IOException(Strings.Format("Update.GitHubStatus", response.Status));
                    }
                    return response;
                }
            }, done);
        }

        // The names (without .dll) of the plugin and shell copies PluginImages keeps beside the host
        // (Shells/PluginImages.cs): each has its native image (aot\<id>.ni.dll), a compile tried
        // (aot\<id>.tried) or a line in aot\images.txt. Not this build's, but not an old build's either.
        private HashSet<string> PluginCopies(string folder)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string aot = folder + "/aot";
            if (files.Stat(aot) == null)
            {
                return names;
            }
            foreach (FileEntry entry in files.List(aot))
            {
                if (!entry.IsDirectory && (entry.Name.EndsWith(".tried", StringComparison.OrdinalIgnoreCase) ||
                                           entry.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)))
                {
                    names.Add(BaseName(entry.Name));
                }
            }
            HashSet<string> recorded = ReadLines(aot + "/images.txt");
            if (recorded != null)
            {
                foreach (string name in recorded)
                {
                    names.Add(BaseName(name));
                }
            }
            return names;
        }

        // A file's name without .ni.dll, .dll or .tried.
        private static string BaseName(string name)
        {
            name = name.Substring(name.LastIndexOfAny(new[] { '/', '\\', ':' }) + 1);
            foreach (string suffix in new[] { ".ni.dll", ".dll", ".tried" })
            {
                if (name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    return name.Substring(0, name.Length - suffix.Length);
                }
            }
            return name;
        }
    }
}
