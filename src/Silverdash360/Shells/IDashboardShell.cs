// The dashboard's look: the shell is the UI the user moves around in (the hub of sections now; another, such as one of
// blades, later), over what every shell shares: the services, DashboardContext's actions, the pages opened from it
// (a title, settings, files, media, the player) and the lists in Lists\. Dashboard (Program.cs) makes the shell the
// "Shell" setting names, read before anything is shown, as the language is; an id no shell has is the hub.
//
// A shell names its sections by id ("games", "settings"), as the debug server and the startup flows (ShellFlows) find
// them; what a section looks like, and whether it's a grid at all, is the shell's own.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Avalonia.Controls;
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

    /// <summary>The shells there are, and the one in use.</summary>
    public static class ShellRegistry
    {
        /// <summary>The setting naming the shell, read at the start.</summary>
        public const string SettingKey = "Shell";

        private static readonly List<KeyValuePair<string, Func<DashboardContext, IDashboardShell>>> Factories =
            new List<KeyValuePair<string, Func<DashboardContext, IDashboardShell>>>
            {
                new KeyValuePair<string, Func<DashboardContext, IDashboardShell>>(HubShell.ShellId, c => new HubShell(c)),
            };

        /// <summary>The shells' ids, the hub first.</summary>
        public static IList<string> Ids { get { return Factories.Select(f => f.Key).ToList(); } }

        /// <summary>Adds a shell by its id; call before the dashboard starts.</summary>
        public static void Register(string id, Func<DashboardContext, IDashboardShell> factory)
        {
            Factories.Add(new KeyValuePair<string, Func<DashboardContext, IDashboardShell>>(id, factory));
        }

        /// <summary>The shell the setting names, else the first (the hub).</summary>
        public static IDashboardShell Create(DashboardContext context)
        {
            string id = Settings.ReadNow(SettingKey);
            KeyValuePair<string, Func<DashboardContext, IDashboardShell>> chosen =
                Factories.FirstOrDefault(f => string.Equals(f.Key, id, StringComparison.OrdinalIgnoreCase));
            return (chosen.Value ?? Factories[0].Value)(context);
        }
    }
}
