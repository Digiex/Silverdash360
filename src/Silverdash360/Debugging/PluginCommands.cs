// The plugins (PLUGINS.md, "Loading, threads and failures"): which there are and how each fares, what a plugin's
// titles last were, its pages, and the recent list's own lines.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Lists;
using Silverdash360.Modules;
using Silverdash360.Plugins;

namespace Silverdash360.Debugging
{
    public sealed class PluginCommands : IDebugCommands
    {
        private readonly DashboardContext context;

        public PluginCommands(DashboardContext context)
        {
            this.context = context;
        }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("plugin.list", "", "The plugins: id, name, version, state, error, titles listed, media sources.", r => List());
            commands.Add("plugin.titles", "<id>", "A plugin's titles as last listed.", Titles);
            commands.Add("plugin.page", "<id> <page> [key=value...]", "Opens a plugin's page (id \"\" with page plugins or settings for Silverdash's own).", Page);
            commands.Add("plugin.rescan", "", "On a PC: reads the Plugins folder again now, as a change in it does after a moment, and makes the shell again if its file changed.", r =>
            {
                PluginRegistry.Rescan();
                return UiThread.Invoke(() =>
                {
                    bool remake = Shells.ShellRegistry.NeedsRemake;
                    if (remake)
                    {
                        Dashboard.RemakeShell();
                    }
                    return new JsonObject { { "hotReload", PluginRegistry.HotReload }, { "shellMadeAgain", remake } };
                });
            });
            commands.Add("plugin.enable", "<id> <on|off>", "Turns a plugin on or off, as its switch in settings does: at once on a PC, from the next start on a console.", r =>
            {
                PluginInfo info = Plugin(r);
                bool on = r.Arg(1, "on or off", true) == "on";
                // On the UI thread, as the switch in settings is: what follows the change draws.
                return UiThread.Invoke(() =>
                {
                    PluginRegistry.SetEnabled(info, on);
                    return info.Enabled;
                });
            });
            commands.Add("shell.pick", "<id>", "Picks a dashboard style, as settings does: made at once on a PC; on a console it's the one after a restart, which this doesn't do.", r =>
            {
                string id = r.Arg(0, "id", true);
                return UiThread.Invoke(() =>
                {
                    Shells.ShellRegistry.Pick(id);
                    if (PluginRegistry.HotReload)
                    {
                        Dashboard.RemakeShell();
                    }
                    return Shells.ShellRegistry.CurrentId;
                });
            });
            commands.Add("shell.info", "", "The shell in use, the one the setting names, the shells there are, and why the one named isn't in use.", r => UiThread.Invoke(() => new JsonObject
            {
                { "current", Shells.ShellRegistry.CurrentId }, { "setting", Services.Settings.ReadNow(Shells.ShellRegistry.SettingKey) },
                { "ids", Shells.ShellRegistry.Ids.ToList() }, { "problem", Shells.ShellRegistry.Problem },
                { "home", Dashboard.Shell.HomeAddress }, { "sections", Dashboard.Shell.SectionIds.ToList() },
            }));
            commands.Add("plugin.relist", "<id>", "Lists a plugin's titles again.", Relist);
            commands.Add("plugin.recent", "", "Silverdash's own recent list (Data\\recent.txt), newest first, and the recent list as shown.", r => Recent());
        }

        private static object List()
        {
            return PluginRegistry.All.Select(p => new JsonObject
            {
                { "id", p.Id },
                { "name", p.Name },
                { "version", p.Version },
                { "api", p.Api },
                { "state", p.State.ToString() },
                { "enabled", p.Enabled },
                { "error", p.Error },
                { "assembly", p.AssemblyName },
                { "titles", p.Titles.Count },
                { "listedMs", p.ListedMs },
                { "listError", p.ListError },
                { "media", p.Host != null ? p.Host.MediaSources.Count : 0 },
                { "pages", p.Host != null ? string.Join(",", p.Host.Pages.Keys) : "" },
                { "shelves", string.Join(",", p.Shelves.Select(s => s.Id)) },
            }).ToList();
        }

        private static PluginInfo Plugin(DebugRequest request)
        {
            string id = request.Arg(0, "id", true);
            PluginInfo info = PluginRegistry.Find(id);
            if (info == null)
            {
                throw new DebugException("No plugin " + id + ".");
            }
            return info;
        }

        private static object Titles(DebugRequest request)
        {
            return Plugin(request).Titles.Select(t => new JsonObject
            {
                { "key", t.Key },
                { "name", t.Name },
                { "kind", t.Kind.ToString() },
                { "shelf", t.Plugin.Title.Shelf },
                { "collection", t.Plugin.Title.Collection },
                { "lastPlayed", t.LastPlayed.HasValue ? t.LastPlayed.Value.ToString("s") : null },
            }).ToList();
        }

        private object Page(DebugRequest request)
        {
            string id = request.Arg(0, "id", true);
            string page = request.Arg(1, "page", true);
            Dictionary<string, string> query = new Dictionary<string, string>();
            for (int i = 2; i < request.Args.Count; i++)
            {
                int equals = request.Args[i].IndexOf('=');
                if (equals > 0)
                {
                    query[request.Args[i].Substring(0, equals)] = request.Args[i].Substring(equals + 1);
                }
            }
            string address = PluginPage.AddressOf(id == "\"\"" ? "" : id, page, query);
            UiThread.Invoke(() => context.Navigate(new Uri(address, UriKind.Relative)));
            return address;
        }

        private static object Relist(DebugRequest request)
        {
            PluginInfo info = Plugin(request);
            if (info.Host == null)
            {
                throw new DebugException(info.Id + " isn't running.");
            }
            info.Host.TitlesChanged();
            return "listing";
        }

        private object Recent()
        {
            return new JsonObject
            {
                { "lines", RecentStore.Lines.Select(l => new JsonObject
                    {
                        { "time", l.Time.ToString("s") },
                        { "key", l.Key },
                        { "titleId", l.TitleId.ToString("X8") },
                    }).ToList() },
                { "shown", UiThread.Invoke(() => HomeLists.Recent(context).Select(t => t.Key + " " + t.Name).ToList()) },
            };
        }
    }
}
