// The store (Services/Store): its index, what it installed, and installs, updates and removals started from the debug
// channel, so they can be tested on a console without the pad. store.status says how an install is getting on.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Lists;
using Silverdash360.Modules;
using Silverdash360.Services.Store;

namespace Silverdash360.Debugging
{
    public sealed class StoreCommands : IDebugCommands
    {
        private readonly DashboardContext context;
        private string lastResult;

        public StoreCommands(DashboardContext context)
        {
            this.context = context;
        }

        private StoreService Store
        {
            get { return context.Store; }
        }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("store.refresh", "", "Reads the store's index and what's installed again.", r => UiThread.Invoke(() => { Store.Refresh(); return (object)"reading"; }));
            commands.Add("store.saved", "", "Uses the index saved in Data (store-index.json) without reading GitHub's, to test an index of one's own; the next store.refresh reads GitHub's again.",
                r => UiThread.Invoke(() => (object)Store.UseSaved()));
            commands.Add("store.list", "[text]", "The store's apps (whose id or name has text), the ones this Silverdash doesn't list too (fits): id, name, version, category, section, state.", List);
            commands.Add("store.installed", "", "What the store installed: id, version, folder, pending.", r => Installed());
            commands.Add("store.cancel", "", "Stops the install going on.", r => UiThread.Invoke(() => { Store.Cancel(); return (object)Store.Cancelled; }));
            commands.Add("store.drives", "", "The drives an app can be installed on.", r => Store.Installer.Drives().Select(d => d.Name).ToList());
            commands.Add("store.space", "<drive>", "The bytes free on a drive, -1 when it doesn't say.", r => context.Ftp.Files.FreeSpace(r.Arg(0, "drive", true)));
            commands.Add("store.install", "<id> [drive] [ask]", "Installs or updates an app (on Hdd1 unless a drive is given; ask asks before replacing a previous install, as the page does); store.status says how it's going.", Install);
            commands.Add("store.uninstall", "<id>", "Takes an app the store installed off.", Uninstall);
            commands.Add("store.status", "", "The index's state and the install under way, or the last one's result.", r => Status());
            commands.Add("store.bench", "<id> [drive]", "Downloads an app's package and times reading it, unpacking it to nothing and unpacking it to the drive.",
                         r => Store.Installer.Bench(Store.Index.Find(r.Arg(0, "id", true)), r.Arg(1, "Hdd1")));
            commands.Add("store.age", "<id>", "Makes an installed app's saved entry look older (version 0.0.0, no hash), to test updates.", Age);
        }

        private object List(DebugRequest request)
        {
            string text = request.Arg(0, null);
            StoreIndex index = Store.Index;
            if (index == null)
            {
                return Store.Problem ?? "no index yet";
            }
            return UiThread.Invoke(() => index.Apps
                .Where(a => text == null || a.Id.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            a.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(a => (object)new Dictionary<string, object>
                {
                    { "id", a.Id }, { "name", a.Name }, { "version", a.Version }, { "category", a.Category },
                    { "format", a.Format }, { "platform", a.Platform }, { "section", a.Section }, { "install", a.Install },
                    { "state", Store.StateOf(a).ToString() }, { "cant", a.CantInstall }, { "fits", a.Fits },
                }).ToList());
        }

        private object Installed()
        {
            return Store.Installed.Select(a => (object)new Dictionary<string, object>
            {
                { "id", a.Id }, { "version", a.Version }, { "folder", a.Folder }, { "pending", a.Pending }, { "removing", a.Removing },
            }).ToList();
        }

        private object Install(DebugRequest request)
        {
            string id = request.Arg(0, "id", true);
            string drive = request.Arg(1, "Hdd1");
            bool ask = request.Arg(2, "") == "ask";
            StoreApp app = Store.Index != null ? Store.Index.Find(id) : null;
            if (app == null)
            {
                throw new ArgumentException("no app " + id);
            }
            // Code that loads as the console starts isn't installed by a bare command either: "dashlaunch" says yes.
            if (app.IsDashLaunch && !StoreInstaller.IsPluginInstall(Store.InstalledOf(app)))
            {
                if (request.Arg(1, "") != "dashlaunch" && request.Arg(2, "") != "dashlaunch")
                {
                    throw new ArgumentException(id + " is a DashLaunch plugin: store.install " + id + " dashlaunch");
                }
                Store.Installer.AllowDashLaunch(app.Id);
                drive = "Hdd1";
            }
            lastResult = null;
            UiThread.Invoke(() => Store.Install(app, drive, ask ? StorePages.AskReplace(context, app) : null,
                                                 delegate(StoreInstaller.Result result, string problem)
            {
                lastResult = result == null && problem == null ? (Store.Cancelled ? "cancelled" : "kept the previous install")
                    : problem != null ? "failed: " + problem
                    : "installed in " + result.Folder + (result.NeedsRestart ? ", in place after a restart" : "") +
                      "; executables: " + string.Join(", ", result.Executables.ToArray());
                if (result != null && !result.NeedsRestart)
                {
                    StorePages.AfterInstall(context, app, result, false);
                }
            }));
            return "started";
        }

        private object Uninstall(DebugRequest request)
        {
            string id = request.Arg(0, "id", true);
            InstalledApp app = Store.InstalledOf(id);
            if (app == null)
            {
                throw new ArgumentException(id + " isn't installed by the store");
            }
            lastResult = null;
            UiThread.Invoke(() => Store.Uninstall(app, delegate(string problem)
            {
                lastResult = problem != null ? "failed: " + problem : "removed";
                context.Library.Refresh();
            }));
            return "started";
        }

        private object Status()
        {
            return new Dictionary<string, object>
            {
                { "loading", Store.Loading }, { "problem", Store.Problem },
                { "apps", Store.Index != null ? Store.Index.Apps.Count : -1 },
                { "generated", Store.Index != null ? Store.Index.Generated.ToString("o") : null },
                { "installed", Store.Installed.Count }, { "updates", UiThread.Invoke(() => Store.Updates().Select(a => a.Id).ToList()) },
                { "working", Store.WorkingOn }, { "text", Store.WorkText }, { "progress", Store.WorkProgress },
                { "result", lastResult }, { "restart", Store.NeedsRestart },
            };
        }

        private object Age(DebugRequest request)
        {
            InstalledApp app = Store.InstalledOf(request.Arg(0, "id", true));
            if (app == null)
            {
                throw new ArgumentException("not installed by the store");
            }
            Dictionary<string, object> json = new Dictionary<string, object>(app.Manifest);
            json["version"] = "0.0.0";
            IDictionary<string, object> package = json.ContainsKey("package") ? json["package"] as IDictionary<string, object> : null;
            if (package != null)
            {
                Dictionary<string, object> old = new Dictionary<string, object>(package);
                old.Remove("sha256");
                old["url"] = "https://example.invalid/old";
                json["package"] = old;
            }
            Store.Installer.WriteText(app.Folder + "/" + StoreInstaller.ManifestName, Json.Write(json));
            UiThread.Invoke(() => Store.RefreshInstalled());
            return "aged " + app.Folder;
        }
    }
}
