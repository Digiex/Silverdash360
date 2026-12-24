// The store in Silverdash (Digiex/Silverdash360-Store): its index, read from GitHub Pages and kept in Data for when the
// console is offline; what the store installed, found by the entries saved beside each app (StoreInstaller); which have
// updates; and one install, update or removal at a time, its progress raised on the UI thread for the pages.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Silverdash360.Core;
using Silverdash360.Services.Files;
using Silverlight360.Https;

namespace Silverdash360.Services.Store
{
    public enum StoreAppState
    {
        NotInstalled,
        Installed,
        /// <summary>Installed, and the store has another release.</summary>
        Update,
        /// <summary>There without the store's entry: copied in by hand, or bundled with Silverdash.</summary>
        Unknown,
        /// <summary>A plugin installed or updated, in place when Silverdash starts again.</summary>
        Restart,
        Working,
    }

    public sealed class StoreService
    {
        public const string IndexUrl = "https://digiex.github.io/Silverdash360-Store/index.json";
        private const string IndexFile = "store-index.json";

        private readonly object gate = new object();
        private List<InstalledApp> installed = new List<InstalledApp>();
        private bool loading;
        private const int StaleMinutes = 30;
        private DateTime lastRefresh = DateTime.MinValue;

        public StoreService(XboxFileSystem files)
        {
            Installer = new StoreInstaller(files);
        }

        public StoreInstaller Installer { get; private set; }

        /// <summary>The index last read; null until one is.</summary>
        public StoreIndex Index { get; private set; }

        /// <summary>Why the index couldn't be read the last time; null when it was.</summary>
        public string Problem { get; private set; }

        public bool Loading
        {
            get { return loading; }
        }

        /// <summary>The app being installed, updated or removed, and how far it's got.</summary>
        public string WorkingOn { get; private set; }
        public string WorkText { get; private set; }
        public double WorkProgress { get; private set; }
        /// <summary>Whether the work can be cancelled: an install, until its files are put in place.</summary>
        public bool CanCancel { get; private set; }

        /// <summary>Whether the last install was cancelled.</summary>
        public bool Cancelled { get; private set; }

        /// <summary>Stops the install; its done then gets null for both, as when the previous install is kept.</summary>
        public void Cancel()
        {
            if (CanCancel)
            {
                CanCancel = false;
                Cancelled = true;
                WorkText = Strings.Get("Store.Cancelling");
                WorkProgress = -1;
                Installer.Cancel();
                OnChanged();
            }
        }

        /// <summary>The index, what's installed or the work changed; on the UI thread.</summary>
        public event EventHandler Changed;

        /// <summary>A plugin was installed, updated or removed: in effect when Silverdash starts again.</summary>
        public bool NeedsRestart { get; private set; }

        /// <summary>Reads the index (the copy in Data first, then GitHub's) and what's installed, on a worker thread.</summary>
        public void Refresh()
        {
            lock (gate)
            {
                if (loading)
                {
                    return;
                }
                loading = true;
            }
            if (Index == null)
            {
                Background.Run(() => ReadSaved(), delegate(StoreIndex saved, Exception e)
                {
                    if (saved != null && Index == null)
                    {
                        Index = saved;
                        OnChanged();
                    }
                });
            }
            Background.Run(() => Fetch(), delegate(Fetched fetched, Exception error)
            {
                lock (gate)
                {
                    loading = false;
                }
                if (fetched != null)
                {
                    if (fetched.Index != null)
                    {
                        Index = fetched.Index;
                    }
                    installed = fetched.Installed;
                    Problem = fetched.Problem;
                }
                else
                {
                    Problem = error != null ? error.Message : null;
                }
                OnChanged();
            });
        }

        /// <summary>Uses the index saved in Data as it is, without reading GitHub's: for a test with an index of its own.
        /// False when there's none, or it can't be read.</summary>
        public bool UseSaved()
        {
            StoreIndex saved = ReadSaved();
            if (saved == null)
            {
                return false;
            }
            Index = saved;
            OnChanged();
            return true;
        }

        /// <summary>Reads the index again when it was last read half an hour ago or more: for a store section shown.</summary>
        public void RefreshIfStale()
        {
            if ((DateTime.UtcNow - lastRefresh).TotalMinutes < StaleMinutes)
            {
                return;
            }
            lastRefresh = DateTime.UtcNow;
            Refresh();
        }

        /// <summary>Reads what's installed again (after a drive is plugged in, say), on a worker thread.</summary>
        public void RefreshInstalled()
        {
            Background.Run(() => Installer.FindInstalled(), delegate(List<InstalledApp> found, Exception e)
            {
                if (found != null)
                {
                    installed = found;
                    OnChanged();
                }
            });
        }

        private sealed class Fetched
        {
            public StoreIndex Index;
            public List<InstalledApp> Installed;
            public string Problem;
        }

        private Fetched Fetch()
        {
            Fetched result = new Fetched();
            try
            {
                string url = Silverdash360.Services.Media.Http.Offline(new Uri(IndexUrl)).ToString();
                using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 15, TimeoutSeconds = 60, MaxResponseBytes = 16 << 20 })
                {
                    HttpsResponse response = client.Send("GET", url, new[] { "User-Agent: Silverdash360/" + BuildInfo.Version }, null);
                    if (response.Status != 200)
                    {
                        throw new System.IO.IOException(Strings.Format("Store.IndexStatus", response.Status));
                    }
                    string text = Encoding.UTF8.GetString(response.Body);
                    result.Index = StoreIndex.Parse(text);
                    AppStorage.WriteText(IndexFile, text);
                }
            }
            catch (Exception e)
            {
                Log.Write("Store: the index wasn't read: {0}", e.Message);
                result.Problem = Strings.Format("Store.Offline", e.Message);
            }
            Installer.ClearStages();
            result.Installed = Installer.FindInstalled();
            return result;
        }

        private static StoreIndex ReadSaved()
        {
            string text = AppStorage.ReadText(IndexFile);
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }
            try
            {
                return StoreIndex.Parse(text);
            }
            catch (Exception e)
            {
                Log.Write("Store: the saved index is unreadable: {0}", e.Message);
                return null;
            }
        }

        // ---- State ----

        /// <summary>What the store installed of an app, found by its repository's number (which stays when the repository
        /// is renamed) or else its id; null when nothing.</summary>
        public InstalledApp InstalledOf(StoreApp app)
        {
            if (app.RepoId != 0)
            {
                InstalledApp same = installed.Where(a => a.RepoId == app.RepoId).OrderBy(a => a.Pending ? 0 : 1).FirstOrDefault();
                if (same != null)
                {
                    return same;
                }
            }
            return InstalledOf(app.Id);
        }

        /// <summary>What the store installed under an id; null when nothing.</summary>
        public InstalledApp InstalledOf(string id)
        {
            return installed.Where(a => string.Equals(a.Id, id, StringComparison.OrdinalIgnoreCase))
                            .OrderBy(a => a.Pending ? 0 : 1).FirstOrDefault();
        }

        /// <summary>Everything the store installed.</summary>
        public IList<InstalledApp> Installed
        {
            get { return installed; }
        }

        public StoreAppState StateOf(StoreApp app)
        {
            if (WorkingOn == app.Id)
            {
                return StoreAppState.Working;
            }
            InstalledApp mine = InstalledOf(app);
            if (mine != null)
            {
                if (mine.Pending)
                {
                    return StoreAppState.Restart;
                }
                // An update this Silverdash doesn't run isn't offered.
                return app.Fits && StoreInstaller.IsUpdate(mine, app) ? StoreAppState.Update : StoreAppState.Installed;
            }
            if (app.IsPlugin && app.Folder != null && Silverdash360.Plugins.PluginRegistry.Find(app.Folder) != null)
            {
                return StoreAppState.Unknown;
            }
            return StoreAppState.NotInstalled;
        }

        /// <summary>The apps with updates.</summary>
        public List<StoreApp> Updates()
        {
            StoreIndex index = Index;
            if (index == null)
            {
                return new List<StoreApp>();
            }
            return index.Apps.Where(a => a.Fits && StateOf(a) == StoreAppState.Update).ToList();
        }

        // ---- Work ----

        public bool Busy
        {
            get { return WorkingOn != null; }
        }

        /// <summary>Installs or updates an app on a drive (a plugin's drive is Silverdash's). done gets the result, or
        /// what went wrong, on the UI thread.</summary>
        public void Install(StoreApp app, string drive, Action<StoreInstaller.Result, string> done)
        {
            Install(app, drive, null, done);
        }

        /// <summary>Installs or updates an app, asking replace (on a worker thread) before a previous install is
        /// replaced; done gets null for both when the previous install was kept.</summary>
        public void Install(StoreApp app, string drive, Func<StoreInstaller.Replacing, bool> replace,
                            Action<StoreInstaller.Result, string> done)
        {
            if (Busy)
            {
                // A yes to a DashLaunch plugin was for this install, which isn't happening.
                Installer.AllowDashLaunch(null);
                done(null, Strings.Get("Store.Busy"));
                return;
            }
            WorkingOn = app.Id;
            WorkText = Strings.Format("Store.Starting", app.Name);
            WorkProgress = -1;
            CanCancel = true;
            Cancelled = false;
            // Here, before the work is queued: Cancel is offered from now on, and one made before the worker has
            // started is not to be lost.
            Installer.Begin();
            OnChanged();
            Background.Run(() =>
            {
                try
                {
                    return Installer.Install(app, drive, (text, fraction) => Background.OnUi(delegate
                    {
                        if (WorkingOn == app.Id && !Cancelled)
                        {
                            CanCancel = !Installer.IsPlacing;
                            WorkText = text;
                            WorkProgress = fraction;
                            OnChanged();
                        }
                    }), replace);
                }
                finally
                {
                    // Also after an install that failed: some of it may be in place.
                    RereadInstalled();
                }
            }, delegate(StoreInstaller.Result result, Exception error)
            {
                WorkingOn = null;
                CanCancel = false;
                if (error is OperationCanceledException)
                {
                    Log.Write("Store: {0} cancelled", app.Id);
                    OnChanged();
                    done(null, null);
                    return;
                }
                if (result != null && result.NeedsRestart)
                {
                    NeedsRestart = true;
                }
                OnChanged();
                if (error != null)
                {
                    Log.Write("Store: {0} not installed: {1}", app.Id, error);
                }
                done(result, error != null ? error.Message : null);
            });
        }

        /// <summary>Takes an app off; done gets what went wrong, or null, on the UI thread.</summary>
        public void Uninstall(InstalledApp app, Action<string> done)
        {
            if (Busy)
            {
                done(Strings.Get("Store.Busy"));
                return;
            }
            WorkingOn = app.Id;
            WorkText = Strings.Get("Store.Removing");
            WorkProgress = -1;
            OnChanged();
            Background.Run(() =>
            {
                try
                {
                    return Installer.Uninstall(app);
                }
                finally
                {
                    // Also after one that failed: some of it may be gone.
                    RereadInstalled();
                }
            }, delegate(bool restart, Exception error)
            {
                WorkingOn = null;
                if (restart)
                {
                    NeedsRestart = true;
                }
                if (error != null)
                {
                    Log.Write("Store: {0} not removed: {1}", app.Id, error);
                }
                OnChanged();
                done(error != null ? error.Message : null);
            });
        }

        // On the worker thread, after an install or a removal, whatever came of it. What goes wrong here is not what
        // the work is said to have failed of.
        private void RereadInstalled()
        {
            try
            {
                installed = Installer.FindInstalled();
            }
            catch (Exception e)
            {
                Log.Write("Store: what's installed wasn't read again: {0}", e.Message);
            }
        }

        private void OnChanged()
        {
            if (Changed != null)
            {
                Changed(this, EventArgs.Empty);
            }
        }
    }
}
