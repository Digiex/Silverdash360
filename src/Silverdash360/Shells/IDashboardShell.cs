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

        /// <summary>The hub, the shell to fall back on.</summary>
        public static IDashboardShell CreateHub(DashboardContext context)
        {
            IDashboardShell hub = Factories[0].Value(context);
            CurrentId = hub.Id;
            return hub;
        }

        /// <summary>The shell the setting names, else the first (the hub); never throws for a plugin's sake.</summary>
        public static IDashboardShell Create(DashboardContext context)
        {
            string id = Settings.ReadNow(SettingKey);
            if (string.IsNullOrEmpty(id) || File.Exists("shell-hub"))
            {
                return CreateHub(context);
            }
            KeyValuePair<string, Func<DashboardContext, IDashboardShell>> chosen =
                Factories.FirstOrDefault(f => string.Equals(f.Key, id, StringComparison.OrdinalIgnoreCase));
            if (chosen.Value != null)
            {
                IDashboardShell made = chosen.Value(context);
                CurrentId = made.Id;
                return made;
            }
            try
            {
                IDashboardShell plugin = LoadPlugin(id, context);
                if (plugin != null)
                {
                    Log.Write("Shell: {0} from {1}", plugin.Id, plugin.GetType().Assembly.FullName);
                    CurrentId = id;
                    return plugin;
                }
            }
            catch (Exception e)
            {
                Log.Write("Shell: {0} failed, the hub instead: {1}", id, e);
            }
            return CreateHub(context);
        }

        private static IEnumerable<string> PluginIds()
        {
            try
            {
                if (!Directory.Exists(PluginFolder))
                {
                    return new string[0];
                }
                return Directory.GetFiles(PluginFolder, "*.dll").Select(Path.GetFileNameWithoutExtension).ToList();
            }
            catch (Exception e)
            {
                Log.Write("Shell: can't list {0}: {1}", PluginFolder, e.Message);
                return new string[0];
            }
        }

        // Shells\<id>.dll (from its native image, PluginImages), else an assembly of that name beside default.xex.
        private static IDashboardShell LoadPlugin(string id, DashboardContext context)
        {
            string path = Path.GetFullPath(Path.Combine(PluginFolder, id + ".dll"));
            Assembly assembly = null;
            if (File.Exists(path))
            {
                try
                {
                    // Its native image, compiled on the console the first time; else through the JIT.
                    assembly = PluginImages.Load(id, path) ?? Assembly.LoadFrom(path);
                }
                catch (Exception e)
                {
                    Log.Write("Shell: can't load {0}: {1}", path, e.Message);
                }
            }
            if (assembly == null)
            {
                assembly = Assembly.Load(new AssemblyName(id));
            }
            DashboardShellAttribute mark = assembly.GetCustomAttribute<DashboardShellAttribute>();
            if (mark == null)
            {
                Log.Write("Shell: {0} has no DashboardShell attribute", assembly.FullName);
                return null;
            }
            if (mark.ApiVersion != ApiVersion)
            {
                Log.Write("Shell: {0} is built for version {1}, not {2}", mark.Id, mark.ApiVersion, ApiVersion);
                return null;
            }
            if (!typeof(IDashboardShell).IsAssignableFrom(mark.Shell))
            {
                // Two copies of this assembly (the plugin brought its own) make two IDashboardShells.
                Log.Write("Shell: {0} isn't an IDashboardShell of {1} (its references: {2})", mark.Shell.AssemblyQualifiedName,
                          typeof(IDashboardShell).Assembly.FullName,
                          string.Join(", ", assembly.GetReferencedAssemblies().Select(a => a.FullName)));
                return null;
            }
            return (IDashboardShell)Activator.CreateInstance(mark.Shell, context);
        }
    }
}
