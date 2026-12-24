// The plugins there are, and what they add (PLUGINS.md). Each is Plugins\<id>\ beside default.xex: plugin.json, read
// at the start without loading anything, and plugin.dll, an assembly with [assembly: SilverdashPlugin(...)].
//
// Discover reads every plugin.json before the shelves are made (a plugin may declare shelves of its own). LoadAssemblies
// loads the assemblies of those that are on, before the shell is made: each from its native image, which PluginImages
// had compiled on the console (all that need it in one restart), else through the JIT. StartAll, once the home is shown, makes
// each plugin and calls its Start on a worker thread, then lists the titles the plugins registered and hands them to
// the library. A plugin is off when the settings say so, when a file named plugins-off is beside default.xex, when it
// was built for another PluginHost.ApiVersion, when its assembly's name is taken, and for the rest of the run when
// its Start throws. Every call into a plugin is in a try/catch.
//
// On a PC (PluginImages.HotReload) the plugins follow the Plugins folder while Silverdash runs: Rescan, which the
// store calls after it put a plugin in place or took one off, and PcProgram when a file there changes, takes off each
// plugin whose plugin.json or plugin.dll changed or went, or that was turned on or off, and reads, loads and starts
// each one that's new, without a restart.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Lists;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;
using Silverdash360.Services.Media;
using Silverdash360.Shells;

namespace Silverdash360.Plugins
{
    public enum PluginState
    {
        /// <summary>Found, not loaded yet.</summary>
        Found,
        /// <summary>Turned off in settings, or every plugin is (plugins-off).</summary>
        Off,
        Loaded,
        Running,
        /// <summary>Its plugin.json, assembly or Start failed: Error says how.</summary>
        Failed,
    }

    /// <summary>A shelf a plugin declares in its plugin.json.</summary>
    public sealed class PluginShelf
    {
        public string Id;
        public string Name;
        public int Order;
    }

    public sealed class PluginInfo
    {
        public string Id;
        public string Name;
        public string Version;
        public string Author;
        public string Description;
        public int Api;
        public List<PluginShelf> Shelves = new List<PluginShelf>();
        /// <summary>Plugins\&lt;id&gt;, for System.IO.</summary>
        public string Folder;
        public PluginState State;
        public string Error;
        public string AssemblyName;
        public Assembly Assembly;
        public IPlugin Plugin;
        public PluginHost Host;
        /// <summary>Its titles as last listed, as TitleEntries.</summary>
        public List<TitleEntry> Titles = new List<TitleEntry>();
        public int ListedMs;
        public string ListError;
        /// <summary>Its files and whether it's on, as when it was read: Rescan reads it again when they differ.</summary>
        public string Stamp;

        /// <summary>Whether settings has it on (the default).</summary>
        public bool Enabled
        {
            get { return Settings.ReadNow(PluginRegistry.EnabledKey(Id)) != "off"; }
        }
    }

    public static class PluginRegistry
    {
        public const string FolderName = "Plugins";
        public const string ManifestName = "plugin.json";
        public const string AssemblyFile = "plugin.dll";
        /// <summary>A file of this name beside default.xex starts Silverdash with no plugins.</summary>
        public const string OffFile = "plugins-off";

        private static readonly List<PluginInfo> plugins = new List<PluginInfo>();
        private static readonly List<TitleEntry> recentItems = new List<TitleEntry>();
        private static DashboardContext context;
        private static bool started;

        /// <summary>The plugins found, in the order of their names.</summary>
        public static IList<PluginInfo> All
        {
            get
            {
                lock (plugins)
                {
                    return plugins.ToList();
                }
            }
        }

        public static PluginInfo Find(string id)
        {
            lock (plugins)
            {
                return plugins.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
            }
        }

        /// <summary>Whether every plugin is left off this run, for the file beside default.xex.</summary>
        public static bool AllOff { get; private set; }

        public static string EnabledKey(string id)
        {
            return "plugin." + id;
        }

        /// <summary>What media sources plugins added changed: media is drawn again (on any thread).</summary>
        public static event EventHandler MediaChanged;

        /// <summary>The plugins' titles changed, after the library has them (on the UI thread).</summary>
        public static event EventHandler TitlesChanged;

        /// <summary>A plugin started, failed, or was turned on or off (on the UI thread).</summary>
        public static event EventHandler StatesChanged;

        // Finding them.

        /// <summary>Reads each plugin's plugin.json; before the shelves are made.</summary>
        public static void Discover(DashboardContext dashboard)
        {
            context = dashboard;
            AllOff = File.Exists(OffFile);
            List<PluginInfo> found = new List<PluginInfo>();
            try
            {
                if (Directory.Exists(FolderName))
                {
                    foreach (string folder in Directory.GetDirectories(FolderName))
                    {
                        found.Add(ReadManifest(folder));
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Plugins: can't list {0}: {1}", FolderName, e.Message);
            }
            lock (plugins)
            {
                plugins.Clear();
                plugins.AddRange(found.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase));
            }
            if (found.Count > 0)
            {
                Log.Write("Plugins: {0}{1}", string.Join(", ", found.Select(p => p.Id + " " + p.Version + " (" + p.State + ")")),
                          AllOff ? "; all off (" + OffFile + ")" : "");
            }
        }

        private static PluginInfo ReadManifest(string folder)
        {
            string name = Path.GetFileName(folder);
            PluginInfo info = new PluginInfo { Id = name, Name = name, Folder = folder, State = PluginState.Found, Stamp = StampOf(folder) };
            try
            {
                IDictionary<string, object> json = JsonReader.Parse(File.ReadAllText(Path.Combine(folder, ManifestName))) as IDictionary<string, object>;
                if (json == null)
                {
                    throw new FormatException(ManifestName + " isn't an object");
                }
                string id = JsonReader.String(json, "id");
                if (id != name)
                {
                    throw new FormatException("its id, " + (id ?? "none") + ", isn't its folder's name, " + name);
                }
                info.Name = JsonReader.String(json, "name") ?? name;
                info.Version = JsonReader.String(json, "version") ?? "";
                info.Author = JsonReader.String(json, "author") ?? "";
                info.Description = JsonReader.String(json, "description") ?? "";
                // The assembly's name, which its native image goes by; read from plugin.dll when it isn't given.
                info.AssemblyName = JsonReader.String(json, "assembly");
                info.Api = (int)JsonReader.Number(json, "api", 0);
                object shelves;
                if (json.TryGetValue("shelves", out shelves) && shelves is IList<object>)
                {
                    foreach (IDictionary<string, object> shelf in ((IList<object>)shelves).OfType<IDictionary<string, object>>())
                    {
                        string shelfId = JsonReader.String(shelf, "id");
                        if (!string.IsNullOrEmpty(shelfId))
                        {
                            info.Shelves.Add(new PluginShelf
                            {
                                Id = shelfId,
                                Name = JsonReader.String(shelf, "name") ?? shelfId,
                                Order = (int)JsonReader.Number(shelf, "order", 35),
                            });
                        }
                    }
                }
                if (!PluginHost.Takes(info.Api))
                {
                    Fail(info, Strings.Format("Plugins.State.Api", info.Api, PluginHost.ApiVersion));
                }
                else if (AllOff || !info.Enabled)
                {
                    info.State = PluginState.Off;
                }
            }
            catch (Exception e)
            {
                Fail(info, e.Message);
            }
            return info;
        }

        private static void Fail(PluginInfo info, string error)
        {
            info.State = PluginState.Failed;
            info.Error = error;
            Log.Write("Plugins: {0}: {1}", info.Id, error);
        }

        /// <summary>The shelves the plugins that are on declare, as Shelves.Create adds them.</summary>
        public static IEnumerable<KeyValuePair<PluginInfo, PluginShelf>> DeclaredShelves
        {
            get
            {
                // Found at the start; loaded or running when the shelves are made again (Rescan).
                return All.Where(p => p.State != PluginState.Off && p.State != PluginState.Failed)
                          .SelectMany(p => p.Shelves.Select(s => new KeyValuePair<PluginInfo, PluginShelf>(p, s)));
            }
        }

        // Loading them.

        /// <summary>The plugins that are on, for their native images.</summary>
        internal static List<PluginImages.Wanted> ImagesWanted()
        {
            List<PluginImages.Wanted> wanted = new List<PluginImages.Wanted>();
            foreach (PluginInfo info in All.Where(p => p.State == PluginState.Found && NameAssembly(p) && !IsTaken(p)))
            {
                wanted.Add(new PluginImages.Wanted
                {
                    Name = info.AssemblyName, Path = Path.GetFullPath(Path.Combine(info.Folder, AssemblyFile)), Title = info.Name,
                });
            }
            return wanted;
        }

        /// <summary>The names of every plugin's assembly, on or off.</summary>
        internal static List<string> AssemblyNames()
        {
            return All.Where(NameAssembly).Select(p => p.AssemblyName).ToList();
        }

        // Reads a plugin's assembly's name where plugin.json doesn't give it; whether it has one.
        private static bool NameAssembly(PluginInfo info)
        {
            string path = Path.GetFullPath(Path.Combine(info.Folder, AssemblyFile));
            if (info.AssemblyName == null && File.Exists(path))
            {
                info.AssemblyName = AssemblyNameOf(info, path);
            }
            return info.AssemblyName != null && File.Exists(path);
        }

        // Whether the app (loaded or not), another plugin or a shell has an assembly of the plugin's name.
        private static bool IsTaken(PluginInfo info)
        {
            string name = info.AssemblyName;
            return PluginImages.IsPackages(name) ||
                   AppDomain.CurrentDomain.GetAssemblies().Any(a => PluginImages.IsApps(a) && string.Equals(a.GetName().Name, name, StringComparison.OrdinalIgnoreCase)) ||
                   All.Any(p => p != info && p.AssemblyName != null && string.Equals(p.AssemblyName, name, StringComparison.OrdinalIgnoreCase)) ||
                   ShellRegistry.Ids.Contains(name, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Loads the assemblies of the plugins that are on, before the shell is made and after PluginImages.Prepare.</summary>
        public static void LoadAssemblies()
        {
            if (!PluginImages.HotReload)
            {
                // Where plugins are loaded again, each one's context finds its own libraries (PluginContext).
                AppDomain.CurrentDomain.AssemblyResolve += ResolveFromPlugins;
            }
            foreach (PluginInfo info in All.Where(p => p.State == PluginState.Found))
            {
                LoadOne(info);
            }
        }

        private static void LoadOne(PluginInfo info)
        {
            long at = Environment.TickCount64;
            Assembly assembly = null;
            try
            {
                string path = Path.GetFullPath(Path.Combine(info.Folder, AssemblyFile));
                if (!File.Exists(path))
                {
                    throw new FileNotFoundException("no " + AssemblyFile);
                }
                if (NameAssembly(info) && IsTaken(info))
                {
                    throw new InvalidOperationException(Strings.Format("Plugins.State.NameTaken", info.AssemblyName));
                }
                // From its native image when it has one, else through the JIT.
                assembly = PluginImages.Load(info.AssemblyName, path);
                SilverdashPluginAttribute mark = assembly.GetCustomAttribute<SilverdashPluginAttribute>();
                if (mark == null)
                {
                    throw new InvalidOperationException("its assembly has no SilverdashPlugin attribute");
                }
                if (mark.Id != info.Id)
                {
                    throw new InvalidOperationException("its assembly's id, " + mark.Id + ", isn't " + info.Id);
                }
                if (!PluginHost.Takes(mark.ApiVersion))
                {
                    throw new InvalidOperationException(Strings.Format("Plugins.State.Api", mark.ApiVersion, PluginHost.ApiVersion));
                }
                if (!typeof(IPlugin).IsAssignableFrom(mark.Plugin))
                {
                    // Two copies of the app's assembly (the plugin brought its own) make two IPlugins.
                    throw new InvalidOperationException(mark.Plugin.FullName + " isn't an IPlugin of " + typeof(IPlugin).Assembly.FullName);
                }
                info.Assembly = assembly;
                info.State = PluginState.Loaded;
                Log.Write("Plugins: {0} loaded from {1} in {2} ms", info.Id, assembly.FullName, Environment.TickCount64 - at);
            }
            catch (Exception e)
            {
                Fail(info, e.Message);
                PluginImages.Unload(assembly);
            }
        }

        // An assembly a plugin references that the app hasn't got: <name>.dll in a loaded plugin's folder, the plugin's
        // own library, loaded through the JIT.
        private static Assembly ResolveFromPlugins(object sender, ResolveEventArgs args)
        {
            string name = new AssemblyName(args.Name).Name;
            foreach (PluginInfo info in All.Where(p => p.State != PluginState.Off && p.State != PluginState.Failed))
            {
                string path = Path.GetFullPath(Path.Combine(info.Folder, name + ".dll"));
                if (File.Exists(path))
                {
                    try
                    {
                        return Assembly.LoadFrom(path);
                    }
                    catch (Exception e)
                    {
                        Log.Write("Plugins: {0}'s {1}.dll doesn't load: {2}", info.Id, name, e.Message);
                    }
                }
            }
            return null;
        }

        // An assembly's name from its file, without loading it. Null when it can't be read: the plugin then runs through
        // the JIT.
        private static string AssemblyNameOf(PluginInfo info, string path)
        {
            try
            {
                return AssemblyName.GetAssemblyName(path).Name;
            }
            catch (Exception e)
            {
                Log.Write("Plugins: {0}'s assembly name can't be read ({1}), so it runs through the JIT", info.Id, e.Message);
                return null;
            }
        }

        /// <summary>Makes and starts the plugins loaded, on a worker thread; once the home is shown.</summary>
        public static void StartAll()
        {
            if (started)
            {
                return;
            }
            started = true;
            StartLoaded();
        }

        private static void StartLoaded()
        {
            List<PluginInfo> loaded = All.Where(p => p.State == PluginState.Loaded).ToList();
            if (loaded.Count == 0)
            {
                return;
            }
            new Thread(delegate()
            {
                lock (reloadLock)
                {
                    // One taken off meanwhile (Rescan) isn't started.
                    loaded = loaded.Where(p => p.State == PluginState.Loaded).ToList();
                    foreach (PluginInfo info in loaded)
                    {
                        StartOne(info);
                    }
                    Background.OnUi(OnStatesChanged);
                    OnMediaChanged();
                }
                // Not under the lock, as ListTitles isn't: a long listing doesn't keep the store from taking a plugin off.
                foreach (PluginInfo info in loaded.Where(p => p.State == PluginState.Running))
                {
                    ListTitlesNow(info);
                }
                Background.OnUi(PublishTitles);
            }) { IsBackground = true, Name = "Plugins" }.Start();
        }

        private static void StartOne(PluginInfo info)
        {
            long at = Environment.TickCount64;
            try
            {
                info.Host = new PluginHost(info, context);
                info.Plugin = (IPlugin)Activator.CreateInstance(info.Assembly.GetCustomAttribute<SilverdashPluginAttribute>().Plugin);
                info.Plugin.Start(info.Host);
                info.State = PluginState.Running;
                Log.Write("Plugins: {0} started in {1} ms", info.Id, Environment.TickCount64 - at);
            }
            catch (Exception e)
            {
                Fail(info, e.GetType().Name + ": " + e.Message);
                Log.Write("Plugins: {0}'s Start: {1}", info.Id, e);
            }
        }

        // Following the folder while Silverdash runs (a PC).

        /// <summary>Whether plugins are taken off and loaded again while Silverdash runs (a PC), not at its next start.</summary>
        public static bool HotReload { get { return PluginImages.HotReload; } }

        /// <summary>The shelves the plugins declare changed: the shelves and the shell are to be made again (on the UI thread).</summary>
        public static event EventHandler ShelvesChanged;

        /// <summary>A plugin, by its id, is being taken off: a page of its that's shown is to be left (on the UI thread).</summary>
        public static Action<string> Leaving;

        // One at a time: starting the plugins, reading the folder again, taking one off for the store.
        private static readonly object reloadLock = new object();

        private static string FileStamp(string path)
        {
            try
            {
                FileInfo file = new FileInfo(path);
                return file.Exists ? file.Length + " " + file.LastWriteTimeUtc.Ticks : "none";
            }
            catch (Exception)
            {
                return "unreadable";
            }
        }

        // What a plugin was read from: its two files, and whether it's on.
        private static string StampOf(string folder)
        {
            return FileStamp(Path.Combine(folder, ManifestName)) + "|" + FileStamp(Path.Combine(folder, AssemblyFile)) + "|" +
                   (AllOff ? "all off" : Settings.ReadNow(EnabledKey(Path.GetFileName(folder))));
        }

        private static string ShelvesKey()
        {
            return string.Join("|", DeclaredShelves.Select(s => s.Key.Id + ":" + s.Value.Id + ":" + s.Value.Name + ":" + s.Value.Order));
        }

        /// <summary>
        /// Reads the Plugins folder again, in the background, where plugins can be loaded while Silverdash runs: takes
        /// off the plugins that went, changed or were turned off, and loads and starts the ones that are new. Nothing
        /// before the plugins were first started.
        /// </summary>
        public static void Rescan()
        {
            if (!HotReload || !started)
            {
                return;
            }
            // One waiting for the lock reads the folder as it then is, so more needn't wait behind it.
            if (Interlocked.Exchange(ref rescanWaiting, 1) == 1)
            {
                return;
            }
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    List<PluginInfo> added;
                    lock (reloadLock)
                    {
                        Interlocked.Exchange(ref rescanWaiting, 0);
                        added = RescanNow();
                    }
                    // Their titles not under the lock, as in StartLoaded.
                    added = added.Where(p => p.State == PluginState.Running).ToList();
                    if (added.Count > 0)
                    {
                        foreach (PluginInfo info in added)
                        {
                            ListTitlesNow(info);
                        }
                        Background.OnUi(PublishTitles);
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Plugins: not read again: {0}", e);
                }
            });
        }

        // 1 while a rescan is queued and hasn't begun.
        private static int rescanWaiting;

        // Reads the folder again, under the lock; the plugins that are new, whose titles are still to be listed.
        private static List<PluginInfo> RescanNow()
        {
            string shelves = ShelvesKey();
            AllOff = File.Exists(OffFile);
            List<string> folders = Directory.Exists(FolderName) ? Directory.GetDirectories(FolderName).ToList() : new List<string>();
            List<string> changes = new List<string>();
            foreach (PluginInfo info in All)
            {
                if (!folders.Contains(info.Folder, StringComparer.OrdinalIgnoreCase) || StampOf(info.Folder) != info.Stamp)
                {
                    TakeOff(info);
                    changes.Add(info.Id + " taken off");
                }
            }
            List<PluginInfo> added = folders.Where(f => Find(Path.GetFileName(f)) == null).Select(ReadManifest).ToList();
            if (added.Count > 0)
            {
                lock (plugins)
                {
                    plugins.AddRange(added);
                    plugins.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
                }
                foreach (PluginInfo info in added)
                {
                    if (info.State == PluginState.Found)
                    {
                        LoadOne(info);
                    }
                    if (info.State == PluginState.Loaded)
                    {
                        StartOne(info);
                    }
                    changes.Add(info.Id + " " + info.Version + " (" + info.State + ")");
                }
            }
            if (changes.Count > 0)
            {
                Log.Write("Plugins: read again: {0}", string.Join(", ", changes));
                Changed(shelves);
            }
            return added;
        }

        /// <summary>
        /// Stops a plugin and lets go of it, before its folder is replaced or deleted (the store): it's back, if it's
        /// still there, at the next Rescan. Blocks, for as long as its Stop takes at most, or ReleaseMs while plugins
        /// are being started; nothing where plugins aren't loaded again while Silverdash runs.
        /// </summary>
        public static void Release(string id)
        {
            if (!HotReload)
            {
                return;
            }
            // A plugin whose Start hangs holds the lock for good: the store then goes on, and the next Rescan takes
            // off the plugin whose files it replaced, which runs from memory until then.
            if (!Monitor.TryEnter(reloadLock, ReleaseMs))
            {
                Log.Write("Plugins: {0} not let go of in {1} ms, as plugins are being started", id, ReleaseMs);
                return;
            }
            try
            {
                PluginInfo info = Find(id);
                if (info != null)
                {
                    string shelves = ShelvesKey();
                    TakeOff(info);
                    Log.Write("Plugins: {0} let go of", id);
                    Changed(shelves);
                }
            }
            finally
            {
                Monitor.Exit(reloadLock);
            }
        }

        // How long Release waits for plugins being started or read again.
        private const int ReleaseMs = 10000;

        // Tells the rest what a rescan changed; shelves is ShelvesKey before it.
        private static void Changed(string shelves)
        {
            bool remake = ShelvesKey() != shelves;
            Background.OnUi(delegate
            {
                if (remake && ShelvesChanged != null)
                {
                    ShelvesChanged(null, EventArgs.Empty);
                }
                PublishTitles();
                OnStatesChanged();
            });
            OnMediaChanged();
        }

        // Stops a plugin and forgets it: its titles, recent items, media sources, settings and pages go with its host.
        private static void TakeOff(PluginInfo info)
        {
            string id = info.Id;
            Background.OnUi(delegate
            {
                if (Leaving != null)
                {
                    Leaving(id);
                }
            });
            if (info.State == PluginState.Running)
            {
                Thread stopping = new Thread(delegate()
                {
                    try
                    {
                        info.Plugin.Stop();
                    }
                    catch (Exception e)
                    {
                        Log.Write("Plugins: {0}'s Stop: {1}", id, e.Message);
                    }
                }) { IsBackground = true, Name = "Plugin stopping" };
                stopping.Start();
                if (!stopping.Join(StopMs))
                {
                    Log.Write("Plugins: {0} didn't stop in {1} ms", id, StopMs);
                }
            }
            lock (plugins)
            {
                plugins.Remove(info);
            }
            lock (recentItems)
            {
                recentItems.RemoveAll(t => t.Plugin != null && t.Plugin.Host == info.Host);
            }
            info.State = PluginState.Off;
            info.Titles = new List<TitleEntry>();
            Background.OnUi(() => context.Images.ForgetPlugin(id));
            PluginImages.Unload(info.Assembly);
            info.Assembly = null;
        }

        // How long the plugins have to stop, all together: one that hangs doesn't keep a game from starting.
        private const int StopMs = 2000;

        /// <summary>
        /// Stops the plugins that run, before Silverdash ends or starts again. Where it then doesn't end, as when a title
        /// can't be started, <see cref="StartStopped"/> starts them again.
        /// </summary>
        public static void StopAll()
        {
            List<PluginInfo> running = All.Where(p => p.State == PluginState.Running).ToList();
            if (running.Count == 0)
            {
                return;
            }
            Thread stopping = new Thread(delegate()
            {
                foreach (PluginInfo info in running)
                {
                    try
                    {
                        info.Plugin.Stop();
                    }
                    catch (Exception e)
                    {
                        Log.Write("Plugins: {0}'s Stop: {1}", info.Id, e.Message);
                    }
                    info.State = PluginState.Loaded;
                }
            }) { IsBackground = true, Name = "Plugins stopping" };
            stoppingAll = stopping;
            stopping.Start();
            if (!stopping.Join(StopMs))
            {
                Log.Write("Plugins: {0} didn't stop in {1} ms",
                          string.Join(", ", running.Where(p => p.State == PluginState.Running).Select(p => p.Id)), StopMs);
            }
        }

        // The thread of the last StopAll, which may still be stopping plugins after StopAll gave up waiting.
        private static Thread stoppingAll;

        /// <summary>Makes and starts again the plugins StopAll stopped.</summary>
        public static void StartStopped()
        {
            if (!started)
            {
                return;
            }
            Thread stopping = stoppingAll;
            bool late = stopping != null && stopping.IsAlive;
            StartLoaded();
            if (late)
            {
                // The ones that stop only after StopAll's time are started once they have.
                new Thread(delegate()
                {
                    stopping.Join();
                    if (stoppingAll == stopping)
                    {
                        StartLoaded();
                    }
                }) { IsBackground = true, Name = "Plugins starting" }.Start();
            }
        }

        /// <summary>Whether a plugin is there and on, running or about to be, so that its titles are or will be listed.</summary>
        public static bool IsOn(string id)
        {
            PluginInfo info = Find(id);
            return info != null && info.State != PluginState.Off && info.State != PluginState.Failed;
        }

        /// <summary>Turns a plugin on or off: from the next start, or at once where plugins are loaded while Silverdash runs.</summary>
        public static void SetEnabled(PluginInfo info, bool on)
        {
            Settings.Set(EnabledKey(info.Id), on ? "on" : "off");
            OnStatesChanged();
            Rescan();
        }

        private static void OnStatesChanged()
        {
            if (StatesChanged != null)
            {
                StatesChanged(null, EventArgs.Empty);
            }
        }

        internal static void OnMediaChanged()
        {
            if (MediaChanged != null)
            {
                MediaChanged(null, EventArgs.Empty);
            }
        }

        // Titles.

        /// <summary>Lists a plugin's titles again in the background, then gives the library every plugin's.</summary>
        internal static void ListTitles(PluginInfo info)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                ListTitlesNow(info);
                Background.OnUi(PublishTitles);
            });
        }

        private static void ListTitlesNow(PluginInfo info)
        {
            List<ITitleSource> sources;
            lock (info.Host.TitleSources)
            {
                sources = info.Host.TitleSources.ToList();
            }
            if (sources.Count == 0)
            {
                return;
            }
            long at = Environment.TickCount64;
            List<TitleEntry> titles = new List<TitleEntry>();
            HashSet<string> keys = new HashSet<string>();
            string error = null;
            foreach (ITitleSource source in sources)
            {
                try
                {
                    foreach (PluginTitle title in source.List() ?? Enumerable.Empty<PluginTitle>())
                    {
                        if (title == null || string.IsNullOrEmpty(title.Key) || !keys.Add(title.Key))
                        {
                            continue;
                        }
                        titles.Add(MakeTitle(info, title));
                    }
                }
                catch (Exception e)
                {
                    error = e.GetType().Name + ": " + e.Message;
                    Log.Write("Plugins: {0}'s titles: {1}", info.Id, e);
                }
            }
            info.Titles = titles;
            info.ListError = error;
            info.ListedMs = (int)(Environment.TickCount64 - at);
            Log.Write("Plugins: {0} listed {1} titles in {2} ms", info.Id, titles.Count, info.ListedMs);
        }

        private static TitleEntry MakeTitle(PluginInfo info, PluginTitle title)
        {
            TitleKind kind = title.Kind == TitleKind.App || title.Kind == TitleKind.Media ? title.Kind : TitleKind.Game;
            return new TitleEntry(0, info.Id + ":" + title.Key)
            {
                Name = string.IsNullOrEmpty(title.Name) ? title.Key : title.Name,
                Kind = kind,
                Plugin = new PluginItem(info.Host, title),
            };
        }

        // The library takes every plugin's titles, with when each was played from Silverdash's recent list.
        private static void PublishTitles()
        {
            List<TitleEntry> all = All.Where(p => p.State == PluginState.Running).SelectMany(p => p.Titles).ToList();
            RecentStore.MarkPlayed(all);
            context.Library.SetPluginTitles(all);
            if (TitlesChanged != null)
            {
                TitlesChanged(null, EventArgs.Empty);
            }
        }

        /// <summary>The titles of a plugin's shelf.</summary>
        public static IEnumerable<TitleEntry> ShelfTitles(Library library, string plugin, string shelf)
        {
            return library.Titles.Where(t => t.Plugin != null && t.Plugin.Host.Id == plugin && t.Plugin.Title.Shelf == shelf);
        }

        // Starting one.

        /// <summary>Starts a plugin's title (A on it): its line in the recent list first, as Silverdash may end.</summary>
        public static void Start(TitleEntry title)
        {
            PluginItem item = title.Plugin;
            RecentStore.Record(title.Key, item.Title.PlayedAs);
            title.Played = title.Played ?? new PlayedTitle { Name = title.Name };
            title.Played.LastPlayed = DateTime.Now;
            if (item.Title.Start == null)
            {
                context.ShowStatus(Strings.Format("Context.NotInstalled", title.Name));
                return;
            }
            try
            {
                item.Title.Start();
            }
            catch (Exception e)
            {
                item.Host.Log("starting {0}: {1}", title.Key, e);
                context.ShowStatus(Strings.Format("Plugins.StartFailed", title.Name, e.Message));
            }
        }

        // Media.

        /// <summary>The media sources the running plugins added.</summary>
        public static List<IMediaSource> MediaSources
        {
            get
            {
                List<IMediaSource> sources = new List<IMediaSource>();
                foreach (PluginInfo info in All.Where(p => p.State == PluginState.Running))
                {
                    lock (info.Host.MediaSources)
                    {
                        sources.AddRange(info.Host.MediaSources);
                    }
                }
                return sources;
            }
        }

        /// <summary>The plugin that added a media source; null for one of Silverdash's.</summary>
        public static PluginHost HostOf(IMediaSource source)
        {
            foreach (PluginInfo info in All.Where(p => p.State == PluginState.Running))
            {
                lock (info.Host.MediaSources)
                {
                    if (info.Host.MediaSources.Contains(source))
                    {
                        return info.Host;
                    }
                }
            }
            return null;
        }

        // Settings.

        /// <summary>The entries plugins add to settings' own list, made now.</summary>
        public static List<MenuEntry> MainSettings()
        {
            List<MenuEntry> entries = new List<MenuEntry>();
            foreach (PluginInfo info in All.Where(p => p.State == PluginState.Running && p.Host.MainSetting != null))
            {
                try
                {
                    MenuEntry entry = info.Host.MainSetting();
                    if (entry != null)
                    {
                        entry.Run = info.Host.Guard(entry.Run);
                        entries.Add(entry);
                    }
                }
                catch (Exception e)
                {
                    info.Host.Log("its settings entry: {0}", e.Message);
                }
            }
            return entries;
        }

        // The recent list.

        internal static void AddRecentItem(PluginHost host, PluginTitle title)
        {
            // Not from a plugin taken off or replaced since (its Stop may still run): nothing would take the item away.
            if (!IsHostInUse(host))
            {
                return;
            }
            TitleEntry entry = MakeTitle(host.Info, title);
            RecentStore.Record(entry.Key, 0);
            entry.Played = new PlayedTitle { Name = entry.Name, LastPlayed = DateTime.Now };
            lock (recentItems)
            {
                // Again under the lock TakeOff clears its items under, after it left the list.
                if (!IsHostInUse(host))
                {
                    return;
                }
                recentItems.RemoveAll(t => t.Key == entry.Key);
                recentItems.Insert(0, entry);
            }
            Background.OnUi(() => context.Library.OnChanged());
        }

        private static bool IsHostInUse(PluginHost host)
        {
            return Find(host.Info.Id) == host.Info && host.Info.Host == host;
        }

        /// <summary>A recent item a running plugin added this run, or one of its titles, by key; null for none.</summary>
        public static TitleEntry FindRecent(string key)
        {
            lock (recentItems)
            {
                TitleEntry item = recentItems.FirstOrDefault(t => t.Key == key);
                if (item != null)
                {
                    return item;
                }
            }
            TitleEntry title = context.Library.Find(key);
            return title != null && title.Plugin != null ? title : null;
        }

        /// <summary>Whether a running plugin keeps a title ID off the recent list.</summary>
        public static bool HidesPlayed(uint titleId)
        {
            foreach (PluginInfo info in All.Where(p => p.State == PluginState.Running))
            {
                lock (info.Host.HiddenPlayed)
                {
                    if (info.Host.HiddenPlayed.Contains(titleId))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

    /// <summary>What a plugin's TitleEntry is made from: the plugin and its PluginTitle.</summary>
    public sealed class PluginItem
    {
        public PluginItem(PluginHost host, PluginTitle title)
        {
            Host = host;
            Title = title;
        }

        public PluginHost Host { get; private set; }
        public PluginTitle Title { get; private set; }
    }
}
