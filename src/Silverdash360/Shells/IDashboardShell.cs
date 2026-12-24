// The dashboard's look: the shell is the UI the user moves around in (the hub of sections now; another, such as one of
// blades, later), over what every shell shares: the services, DashboardContext's actions, the pages opened from it
// (a title, settings, files, media, the player) and the lists in Lists\. Dashboard (Program.cs) makes the shell the
// "Shell" setting names, read before anything is shown, as the language is; an id no shell has is the hub.
//
// A shell names its sections by id ("games", "settings"), as the debug server and the startup flows (ShellFlows) find
// them; what a section looks like, and whether it's a grid at all, is the shell's own.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Adk360.Controls;
using Avalonia.Controls;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Services;

namespace Silverdash360.Shells
{
    public interface IDashboardShell
    {
        /// <summary>What the "Shell" setting stores, such as "hub".</summary>
        string Id { get; }

        /// <summary>The page the dashboard starts on and goes back to: the shell's own.</summary>
        string HomeAddress { get; }

        /// <summary>Puts the shell's own pages, its home first, in the frame.</summary>
        void Register(AppFrame frame);

        /// <summary>The library or the profile changed (on the UI thread): update what's shown.</summary>
        void Refresh();

        /// <summary>Whether the home page is the one shown.</summary>
        bool IsHomeShown { get; }

        /// <summary>The sections' ids, in the order shown.</summary>
        IList<string> SectionIds { get; }

        /// <summary>A section's name, in the language shown; null for no such section.</summary>
        string SectionHeader(string id);

        /// <summary>The section shown, by id; null when the home page isn't shown.</summary>
        string CurrentSection { get; }

        /// <summary>Shows a section on the home page, which is shown; false for no such section.</summary>
        bool ShowSection(string id);

        /// <summary>Whether the section shown is still being made (its waiting view shown meanwhile).</summary>
        bool IsBuilding { get; }

        /// <summary>The status line's text, as shown; null when the home page isn't shown.</summary>
        string StatusText { get; }

        /// <summary>A part of the home page by name, for the debug server's ui.hide; false for no such part.</summary>
        bool TryGetPart(string name, out Control part);
    }

    /// <summary>
    /// Marks a shell built as its own assembly (a plugin): its id, the shell type, made with a DashboardContext, and the
    /// ShellRegistry.ApiVersion it was built against. One per assembly.
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class DashboardShellAttribute : Attribute
    {
        public DashboardShellAttribute(string id, Type shell, int apiVersion)
        {
            Id = id;
            Shell = shell;
            ApiVersion = apiVersion;
        }

        public string Id { get; }
        public Type Shell { get; }
        public int ApiVersion { get; }
    }

    /// <summary>
    /// The shells there are, and the one in use. The hub is built in; others are plugins, each Shells\&lt;id&gt;.dll
    /// beside default.xex with a DashboardShellAttribute, loaded only when the "Shell" setting names it. A plugin that
    /// can't be loaded or made, or was built against another ApiVersion, gives the hub, as does a file named shell-hub
    /// beside default.xex (a way back that needs no UI, should a plugin's page fail once shown).
    /// </summary>
    public static class ShellRegistry
    {
        /// <summary>The setting naming the shell, read at the start.</summary>
        public const string SettingKey = "Shell";

        /// <summary>
        /// The version of what a plugin shell is built against (this assembly's types); a plugin declaring another
        /// isn't loaded. Raise it when IDashboardShell or what shells use of the app changes incompatibly.
        /// </summary>
        public const int ApiVersion = 1;

        /// <summary>The folder plugins are in, beside default.xex.</summary>
        public const string PluginFolder = "Shells";

        private static readonly List<KeyValuePair<string, Func<DashboardContext, IDashboardShell>>> Factories =
            new List<KeyValuePair<string, Func<DashboardContext, IDashboardShell>>>
            {
                new KeyValuePair<string, Func<DashboardContext, IDashboardShell>>(HubShell.ShellId, c => new HubShell(c)),
            };

        /// <summary>
        /// The shells' ids, the hub first: those built in or registered, then the plugins in Shells\ by file name
        /// (none loaded for it).
        /// </summary>
        public static IList<string> Ids
        {
            get
            {
                List<string> ids = Factories.Select(f => f.Key).ToList();
                foreach (string id in PluginIds())
                {
                    if (!ids.Contains(id, StringComparer.OrdinalIgnoreCase))
                    {
                        ids.Add(id);
                    }
                }
                return ids;
            }
        }

        /// <summary>Adds a shell by its id; call before the dashboard starts.</summary>
        public static void Register(string id, Func<DashboardContext, IDashboardShell> factory)
        {
            Factories.Add(new KeyValuePair<string, Func<DashboardContext, IDashboardShell>>(id, factory));
        }

        /// <summary>The id of the shell in use, once made.</summary>
        public static string CurrentId { get; private set; }

        // The file the shell in use was loaded from, as it then was (StampOf); null for one built in.
        private static string loadedStamp;

        /// <summary>
        /// Whether the shell is to be made again (Dashboard.RemakeShell), where shells are loaded while Silverdash
        /// runs (PluginImages.HotReload): the file of the one in use was replaced or taken away, or the one the
        /// setting names, which isn't the one in use, has a file that hasn't failed as it now is.
        /// </summary>
        public static bool NeedsRemake
        {
            get
            {
                if (!PluginImages.HotReload || File.Exists("shell-hub"))
                {
                    return false;
                }
                if (loadedStamp != null)
                {
                    return StampOf(CurrentId) != loadedStamp;
                }
                string id = Settings.ReadNow(SettingKey);
                return !string.IsNullOrEmpty(id) && !string.Equals(id, CurrentId, StringComparison.OrdinalIgnoreCase) &&
                       File.Exists(PathOf(id)) && FailedBefore(id) == null;
            }
        }

        /// <summary>The hub, the shell to fall back on.</summary>
        public static IDashboardShell CreateHub(DashboardContext context)
        {
            IDashboardShell hub = Factories[0].Value(context);
            CurrentId = hub.Id;
            loadedStamp = null;
            return hub;
        }

        // The shell that last failed, as "<id>|<its file and the build it failed in>|<why>": it isn't tried at every start,
        // but when it or Silverdash360 changes, or when it's picked again (Pick).
        private const string FailedKey = "Shell.Failed";

        /// <summary>Why the shell the setting names isn't the one in use; null when it is.</summary>
        public static string Problem { get; private set; }

        private static string PathOf(string id)
        {
            return Path.GetFullPath(Path.Combine(PluginFolder, id + ".dll"));
        }

        /// <summary>The shell plugin to use, for its native image; none for a built-in one, or one that failed.</summary>
        internal static List<PluginImages.Wanted> ImagesWanted()
        {
            List<PluginImages.Wanted> wanted = new List<PluginImages.Wanted>();
            string id = Settings.ReadNow(SettingKey);
            if (!string.IsNullOrEmpty(id) && !File.Exists("shell-hub") && File.Exists(PathOf(id)) && FailedBefore(id) == null &&
                !PluginImages.IsPackages(id) &&
                !Factories.Any(f => string.Equals(f.Key, id, StringComparison.OrdinalIgnoreCase)))
            {
                wanted.Add(new PluginImages.Wanted { Name = id, Path = PathOf(id), Title = NameOf(id) });
            }
            return wanted;
        }

        /// <summary>A shell's name as settings shows it.</summary>
        public static string NameOf(string id)
        {
            return string.Equals(id, HubShell.ShellId, StringComparison.OrdinalIgnoreCase) ? Strings.Get("Settings.Shell.Hub")
                   : id.Length > 0 ? char.ToUpperInvariant(id[0]) + id.Substring(1) : id;
        }

        /// <summary>What to say about the shell that isn't in use, though the setting names it.</summary>
        public static string ProblemText
        {
            get { return Strings.Format("Settings.Shell.Failed", NameOf(Settings.ReadNow(SettingKey) ?? ""), Problem); }
        }

        /// <summary>Saves the shell to start with; one that failed before is tried again.</summary>
        public static void Pick(string id)
        {
            Settings.Set(SettingKey, id);
            Settings.Set(FailedKey, "");
            Settings.SaveNow();
        }

        // The file a shell is in, and the build it would run in.
        private static string StampOf(string id)
        {
            FileInfo file = new FileInfo(PathOf(id));
            return (file.Exists ? file.Length + " " + file.LastWriteTimeUtc.Ticks : "none") + " " + typeof(ShellRegistry).Module.ModuleVersionId;
        }

        /// <summary>Why a shell failed when it was last tried, if neither it nor the build has changed since; else null.</summary>
        public static string FailedBefore(string id)
        {
            string[] parts = (Settings.ReadNow(FailedKey) ?? "").Split(new[] { '|' }, 3);
            return parts.Length == 3 && string.Equals(parts[0], id, StringComparison.OrdinalIgnoreCase) && parts[1] == StampOf(id) ? parts[2] : null;
        }

        /// <summary>Notes that a shell failed, for the status line and settings, and so that the next start leaves it.</summary>
        public static void Failed(string id, Exception e)
        {
            while (e is TargetInvocationException && e.InnerException != null)
            {
                e = e.InnerException;
            }
            Problem = e.Message.Replace('\n', ' ').Replace('\r', ' ');
            Settings.Set(FailedKey, id + "|" + StampOf(id) + "|" + Problem);
        }

        /// <summary>The shell the setting names, else the first (the hub); never throws for a plugin's sake.</summary>
        public static IDashboardShell Create(DashboardContext context)
        {
            string id = Settings.ReadNow(SettingKey);
            Problem = null;
            if (string.IsNullOrEmpty(id) || File.Exists("shell-hub"))
            {
                return CreateHub(context);
            }
            Problem = FailedBefore(id);
            if (Problem != null)
            {
                Log.Write("Shell: {0} failed before ({1}), the hub instead", id, Problem);
                return CreateHub(context);
            }
            KeyValuePair<string, Func<DashboardContext, IDashboardShell>> chosen =
                Factories.FirstOrDefault(f => string.Equals(f.Key, id, StringComparison.OrdinalIgnoreCase));
            if (chosen.Value != null)
            {
                IDashboardShell made = chosen.Value(context);
                CurrentId = made.Id;
                loadedStamp = null;
                return made;
            }
            try
            {
                string stamp = StampOf(id);
                IDashboardShell plugin = LoadPlugin(id, context);
                Log.Write("Shell: {0} from {1}", plugin.Id, plugin.GetType().Assembly.FullName);
                CurrentId = id;
                loadedStamp = stamp;
                return plugin;
            }
            catch (Exception e)
            {
                Log.Write("Shell: {0} failed, the hub instead: {1}", id, e);
                Failed(id, e);
            }
            return CreateHub(context);
        }

        // The attribute's name, which a shell's assembly has among its metadata's strings.
        private static readonly byte[] Mark = System.Text.Encoding.UTF8.GetBytes(nameof(DashboardShellAttribute));
        private static readonly Dictionary<string, bool> known = new Dictionary<string, bool>();

        // Whether a DLL in Shells\ is a shell, not a library one brought with it; read once for the file as it is,
        // without loading it.
        private static bool IsShell(string file)
        {
            string path = file;
            lock (known)
            {
                if (PluginImages.HotReload)
                {
                    // One replaced while Silverdash runs is read again.
                    FileInfo info = new FileInfo(file);
                    path = file + "|" + (info.Exists ? info.Length + " " + info.LastWriteTimeUtc.Ticks : "");
                }
                bool shell;
                if (!known.TryGetValue(path, out shell))
                {
                    try
                    {
                        shell = File.ReadAllBytes(file).AsSpan().IndexOf(Mark) >= 0;
                    }
                    catch (Exception e)
                    {
                        Log.Write("Shell: can't read {0}: {1}", file, e.Message);
                    }
                    known[path] = shell;
                }
                return shell;
            }
        }

        private static IEnumerable<string> PluginIds()
        {
            try
            {
                if (!Directory.Exists(PluginFolder))
                {
                    return new string[0];
                }
                return Directory.GetFiles(PluginFolder, "*.dll").Where(IsShell).Select(Path.GetFileNameWithoutExtension).ToList();
            }
            catch (Exception e)
            {
                Log.Write("Shell: can't list {0}: {1}", PluginFolder, e.Message);
                return new string[0];
            }
        }

        // Shells\<id>.dll (from its native image, PluginImages), else an assembly of that name beside default.xex. Throws,
        // saying why, when it isn't a shell this build runs.
        private static IDashboardShell LoadPlugin(string id, DashboardContext context)
        {
            string path = PathOf(id);
            if (File.Exists(path) && PluginImages.IsPackages(id))
            {
                throw new InvalidOperationException(Strings.Format("Plugins.State.NameTaken", id));
            }
            Assembly assembly = File.Exists(path) ? PluginImages.Load(id, path) : Assembly.Load(new AssemblyName(id));
            try
            {
                DashboardShellAttribute mark = assembly.GetCustomAttribute<DashboardShellAttribute>();
                if (mark == null)
                {
                    throw new InvalidOperationException(Strings.Get("Settings.Shell.NotAStyle"));
                }
                if (mark.ApiVersion != ApiVersion)
                {
                    throw new InvalidOperationException(Strings.Format("Settings.Shell.Api", mark.ApiVersion, ApiVersion));
                }
                if (!typeof(IDashboardShell).IsAssignableFrom(mark.Shell))
                {
                    // Two copies of this assembly (the plugin brought its own) make two IDashboardShells.
                    Log.Write("Shell: {0} isn't an IDashboardShell of {1} (its references: {2})", mark.Shell.AssemblyQualifiedName,
                              typeof(IDashboardShell).Assembly.FullName,
                              string.Join(", ", assembly.GetReferencedAssemblies().Select(a => a.FullName)));
                    throw new InvalidOperationException(Strings.Get("Settings.Shell.NotAStyle"));
                }
                return (IDashboardShell)Activator.CreateInstance(mark.Shell, context);
            }
            catch (Exception)
            {
                PluginImages.Unload(assembly);
                throw;
            }
        }
    }
}
