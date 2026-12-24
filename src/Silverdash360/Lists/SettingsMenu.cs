// The Settings section's menu, whatever shell draws it: the console's information and the dashboard's own settings and
// actions, each a MenuEntry.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Input;
using Silverdash360.Core;
using Silverdash360.Debugging;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Native;
using Silverdash360.Services;
using Silverdash360.Services.Ftp;
using Silverdash360.Shells;

namespace Silverdash360.Lists
{
    public static class SettingsMenu
    {
        // Ids of the entries others go after.
        private const string BasicAfterId = "ftp";
        private const string BuiltWithId = "builtwith";

        /// <summary>The entries as they are now; changed is called when one changed what's shown, to show them again.</summary>
        public static List<MenuEntry> Entries(DashboardContext context, Action changed)
        {
            SystemService system = context.System;
            Library library = context.Library;
            List<ContentItem> content = library.AllContent.ToList();
#if SILVERDASH_PC
            List<MenuEntry> entries = new List<MenuEntry>
            {
                new MenuEntry { Title = Strings.Get("Settings.Theme"), Detail = context.Themes.Describe(), Run = context.OpenThemes },
                new MenuEntry { Title = Strings.Get("Settings.Search"), Detail = Strings.Get("Settings.Search.Detail"), Run = context.OpenSearch },
                new MenuEntry { Id = BasicAfterId, Title = Strings.Get("Settings.FileBrowser"), Detail = Strings.Get("Settings.FileBrowser.Detail"), Run = () => context.OpenFiles("/") },
                new MenuEntry { Title = Strings.Get("Settings.ScanFolders"), Detail = ScanFoldersDetail(), Run = context.OpenScanFolders },
                new MenuEntry
                {
                    Title = Strings.Get("Settings.RefreshLibrary"),
                    Detail = Strings.Get(library.IsLoading ? "Settings.RefreshLibrary.Reading" : "Settings.RefreshLibrary.Detail"),
                    Run = () => library.Refresh(true),
                },
                new MenuEntry { Title = "Steam", Detail = SteamLibrary.Folder() ?? Strings.Get("Pc.Steam.NotInstalled") },
                new MenuEntry { Title = Strings.Get("Settings.CheckForUpdates"), Detail = Strings.Get("Settings.CheckForUpdates.Detail"), Run = context.CheckForUpdate },
                new MenuEntry { Title = Strings.Get("Settings.Version"), Detail = ShownVersion() },
                new MenuEntry { Title = Strings.Get("Settings.About"), Detail = "github.com/Digiex/Silverdash360" },
                new MenuEntry { Title = "Digiex", Detail = "digiex.net" },
                new MenuEntry { Id = BuiltWithId, Title = Strings.Get("Settings.BuiltWith"), Detail = "github.com/Digiex/Xbox360ADK" },
                new MenuEntry { Title = Strings.Get("Settings.ReturnToDashboard"), Run = system.ExitToDashboard },
            };
#else
            List<MenuEntry> entries = new List<MenuEntry>
            {
                new MenuEntry { Title = Strings.Get("Settings.Theme"), Detail = context.Themes.Describe(), Run = context.OpenThemes },
                new MenuEntry { Title = Strings.Get("Settings.SystemSettings"), Detail = Strings.Get("Settings.SystemSettings.Detail"), Run = context.OpenSystemSettings },
                new MenuEntry
                {
                    Title = Strings.Get("Settings.Storage"),
                    Detail = Strings.Count("Settings.Storage.Detail", content.Count, SystemService.FormatSize(content.Sum(c => c.BestSize))),
                    Run = context.OpenStorage,
                },
                new MenuEntry { Title = Strings.Get("Settings.Search"), Detail = Strings.Get("Settings.Search.Detail"), Run = context.OpenSearch },
                new MenuEntry { Title = Strings.Get("Settings.FileBrowser"), Detail = Strings.Get("Settings.FileBrowser.Detail"), Run = () => context.OpenFiles("/") },
                new MenuEntry { Id = BasicAfterId, Title = Strings.Get("Settings.FtpServer"), Detail = FtpDetail(context), Run = () => ToggleFtp(context, changed) },
                new MenuEntry { Title = Strings.Get("Settings.WelcomeScreen"), Detail = Strings.Get("Settings.WelcomeScreen.Detail"), Run = context.OpenWelcome },
                new MenuEntry { Title = Strings.Get("Settings.ScanFolders"), Detail = ScanFoldersDetail(), Run = context.OpenScanFolders },
                new MenuEntry
                {
                    Title = Strings.Get("Settings.RefreshLibrary"),
                    Detail = Strings.Get(library.IsLoading ? "Settings.RefreshLibrary.Reading" : "Settings.RefreshLibrary.Detail"),
                    Run = () => library.Refresh(true),
                },
                new MenuEntry
                {
                    Title = Strings.Get("Settings.SignIn"),
                    Detail = library.Gamer != null ? Strings.Format("Settings.SignIn.SignedInAs", library.Gamer.Gamertag) : Strings.Get("Settings.SignIn.NotSignedIn"),
                    Run = context.Profiles.ShowSignin,
                },
                new MenuEntry { Title = Strings.Get("Settings.SystemVersion"), Detail = Safe(() => system.SystemVersion) },
                new MenuEntry { Title = Strings.Get("Settings.ConsoleTime"), Detail = Safe(() => Strings.DateAndTime(system.ConsoleTime)) },
                new MenuEntry { Title = Strings.Get("Settings.RunningAsTitle"), Detail = Safe(() => system.CurrentTitleId) },
                new MenuEntry
                {
                    Title = Strings.Get("Settings.RunningFrom"),
                    Detail = Safe(() => AppFolder.Path(context.Ftp.Files) ?? AppFolder.DevicePath() ?? Strings.Get("Settings.RunningFrom.Unknown")),
                },
                new MenuEntry { Title = Strings.Get("Settings.Version"), Detail = ShownVersion() },
                new MenuEntry { Title = Strings.Get("Settings.CheckForUpdates"), Detail = Strings.Get("Settings.CheckForUpdates.Detail"), Run = context.CheckForUpdate },
                new MenuEntry { Title = Strings.Get("Settings.About"), Detail = "github.com/Digiex/Silverdash360" },
                new MenuEntry { Title = "Digiex", Detail = "digiex.net" },
                new MenuEntry { Id = BuiltWithId, Title = Strings.Get("Settings.BuiltWith"), Detail = "github.com/Digiex/Xbox360ADK" },
                new MenuEntry { Title = Strings.Get("Settings.ReturnToDashboard"), Detail = Strings.Get("Settings.ReturnToDashboard.Detail"), Run = system.ExitToDashboard },
                new MenuEntry { Title = Strings.Get("Settings.DebugServer"), Detail = DebugDetail(context), Run = () => ToggleDebugServer(context, changed) },
            };
#endif
#if !SILVERDASH_PC
            // DashLaunch's settings, after the console's own, on a console that has it.
            MenuEntry dashLaunch = DashLaunchPages.Entry(context);
            if (dashLaunch != null)
            {
                entries.Insert(2, dashLaunch);
            }
#endif
            // The dashboard's style, after the theme, when there's more than the hub.
            IList<string> shells = ShellRegistry.Ids;
            int afterStyle = 1;
            if (shells.Count > 1)
            {
                entries.Insert(afterStyle++, ShellEntry(context, shells));
            }
            // The plugins' own entries, then the plugins page, when there are plugins (PLUGINS.md, "Settings").
            foreach (MenuEntry entry in Plugins.PluginRegistry.MainSettings())
            {
                entries.Insert(afterStyle++, entry);
            }
            MenuEntry plugins = Plugins.PluginsPage.Entry(context);
            if (plugins != null)
            {
                entries.Insert(afterStyle, plugins);
            }
            // The welcome screen's settings, after the FTP server's switch.
            int basic = entries.IndexOf(entries.First(e => e.Id == BasicAfterId)) + 1;
            foreach (BasicSetting setting in BasicSettings.All(context))
            {
                BasicSetting changing = setting;
                entries.Insert(basic++, new MenuEntry
                {
                    Title = setting.Title,
                    Detail = setting.Value(),
                    Run = () => changing.Change(changed),
                });
            }
            return entries;
        }

        /// <summary>
        /// Such as "0.1.0, build 43 (commit 56aa54d)"; "with changes" for one
        /// made from files changed since that commit. The log's first line
        /// shows it, in English; settings shows <see cref="ShownVersion"/>.
        /// </summary>
        internal static string VersionDetail()
        {
            return BuildInfo.Version + ", build " + BuildInfo.Number + " (commit " + BuildInfo.Commit +
                   (BuildInfo.Changed ? ", with changes" : "") + ")";
        }

        /// <summary><see cref="VersionDetail"/> in the language shown.</summary>
        internal static string ShownVersion()
        {
            string version = Strings.Format(BuildInfo.Changed ? "Settings.Version.DetailChanged" : "Settings.Version.Detail",
                                            BuildInfo.Version, BuildInfo.Number, BuildInfo.Commit);
            // Native images missing or of another version: what they're of runs slowly, through the JIT.
#if SILVERDASH_PC
            return version;
#else
            return Adk360.NativeImages.MissingAppImages.Count == 0 ? version : Strings.Format("Settings.Version.Incomplete", version);
#endif
        }

        // The style in use; A shows the styles as a menu. Another picked is saved, then the dashboard starts again with
        // it.
        private static MenuEntry ShellEntry(DashboardContext context, IList<string> shells)
        {
            string current = shells.FirstOrDefault(s => string.Equals(s, ShellRegistry.CurrentId, StringComparison.OrdinalIgnoreCase)) ?? shells[0];
            return new MenuEntry
            {
                Title = Strings.Get("Settings.Shell"),
                Detail = ShellRegistry.Problem != null ? ShellRegistry.ProblemText
                    : ButtonNames.Format("Settings.Shell.Detail", GamePadButton.A, ShellRegistry.NameOf(current)),
                Run = () => context.OpenChoice(new ChoiceMenu
                {
                    Title = Strings.Get("Settings.Shell"),
                    // The hub first, the rest by name.
                    Items = shells.OrderBy(s => string.Equals(s, HubShell.ShellId, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                                  .ThenBy(s => ShellRegistry.NameOf(s), StringComparer.CurrentCultureIgnoreCase)
                                  .Select(s => new ChoiceMenu.Item { Key = s, Name = ShellRegistry.NameOf(s), Subtitle = ShellRegistry.FailedBefore(s) }).ToList(),
                    Current = current,
                    Pick = picked =>
                    {
                        if (picked == current)
                        {
                            return null;
                        }
                        ShellRegistry.Pick(picked);
                        string restarting = Strings.Get("Settings.Shell.Restarting");
                        context.ShowStatus(restarting);
                        // After the page has said so, as the language page starts again.
                        new System.Threading.Thread(delegate()
                        {
                            System.Threading.Thread.Sleep(500);
                            SystemService.RestartDashboard();
                        }) { IsBackground = true, Name = "Restart" }.Start();
                        return restarting;
                    },
                }),
            };
        }

        // The folders scanned, as "Hdd1 Games\360, Hdd1 Games\OG".
        private static string ScanFoldersDetail()
        {
            List<string> folders = ExecutableScanner.ScanFolders().Select(f => ExecutableScanner.LocationOf(f.Key)).ToList();
            return folders.Count == 0 ? Strings.Get("Settings.ScanFolders.Detail") : string.Join(", ", folders.ToArray());
        }

        private static string FtpDetail(DashboardContext context)
        {
            FtpServer ftp = context.Ftp;
            if (!ftp.IsRunning)
            {
                return ButtonNames.Get("Settings.FtpServer.Off", GamePadButton.A);
            }
            return Strings.Format("Settings.FtpServer.On", ftp.Address ?? Strings.Get("Settings.ThisConsole"),
                                  ftp.ListeningPort, ftp.UserName, ftp.Password);
        }

        // It takes no password, so the detail says what turning it on means;
        // turning it on says it again in the footer.
        private static string DebugDetail(DashboardContext context)
        {
            DebugServer server = DebugServer.Current;
            if (server == null || !server.IsRunning)
            {
                return Strings.Get(DebugServer.Enabled ? "Settings.DebugServer.NotRunning" : "Settings.DebugServer.Off");
            }
            return Strings.Format("Settings.DebugServer.On", context.Ftp.Address ?? Strings.Get("Settings.ThisConsole"), server.ListeningPort);
        }

        private static void ToggleDebugServer(DashboardContext context, Action changed)
        {
            // On for this run alone (the debug-server file) counts as on, so a press turns it off.
            bool turnOn = !DebugServer.Enabled && !DebugServer.OnThisRun;
            DebugServer.OnThisRun = false;
            DebugServer.Enabled = turnOn;
            DebugServer.Apply(context);
            if (DebugServer.Enabled)
            {
                context.ShowStatus(Strings.Get("Settings.DebugServer.TurnedOn"));
            }
            changed();
        }

        private static void ToggleFtp(DashboardContext context, Action changed)
        {
            if (context.Ftp.IsRunning)
            {
                context.Ftp.Stop();
            }
            else
            {
                BasicSettings.StartFtp(context);
            }
            changed();
        }

        private static string Safe(Func<string> read)
        {
            try
            {
                return read();
            }
            catch (Exception e)
            {
                return Strings.Format("Settings.Unavailable", e.GetType().Name);
            }
        }
    }
}
