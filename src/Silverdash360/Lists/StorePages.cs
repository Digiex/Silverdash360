// The store's section and pages, the same in every shell: the section's menu (StoreMenu.Entries), drawn by the hub's
// store section and by a shell's own; and its lists and an app's page as list pages (Plugins/PluginApi.cs ListPage) at
// PluginPage's address with page=store, which each shell draws in its own look. An app's page installs, updates and
// removes it; an app or game asks which drive to go on, a plugin goes in Silverdash's Plugins and asks for a restart.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Plugins;
using Silverdash360.Services;
using Silverdash360.Services.DashLaunch;
using Silverdash360.Services.Media;
using Silverdash360.Services.Store;
using Silverlight360.Https;

namespace Silverdash360.Lists
{
    public static class StorePages
    {
        public const string Page = "store";
        private const string UpdatesList = "updates";
        private const string InstalledList = "installed";
        private const string SectionPrefix = "section:";
        private static readonly Dictionary<string, byte[]> Icons = new Dictionary<string, byte[]>();
        // Their addresses, the first read first, and the bytes kept: the oldest go once there's more than IconBytes.
        private static readonly Queue<string> IconOrder = new Queue<string>();
        private const int IconBytes = 8 << 20;
        private static int iconBytes;
        // The icons that couldn't be read, and when: asked for again after a while, not at every drawing of a row.
        private static readonly Dictionary<string, DateTime> IconFailed = new Dictionary<string, DateTime>();
        private const int IconRetrySeconds = 60;

        // ---- The section's menu ----

        /// <summary>The store section's entries: updates, the store's categories, each feed's section, what's installed.</summary>
        public static List<MenuEntry> Entries(DashboardContext context)
        {
            StoreService store = context.Store;
            List<MenuEntry> entries = new List<MenuEntry>();
            StoreIndex index = store.Index;
            if (index == null)
            {
                entries.Add(new MenuEntry
                {
                    Title = store.Problem != null ? Strings.Get("Store.Unavailable") : Strings.Get("Store.Reading"),
                    Detail = store.Problem,
                    Run = store.Problem != null ? (Action)store.Refresh : null,
                });
                return entries;
            }
            int updates = store.Updates().Count;
            entries.Add(new MenuEntry
            {
                Id = "store.updates",
                Title = Strings.Get("Store.Updates"),
                Detail = updates > 0 ? Strings.Count("Store.UpdatesCount", updates) : Strings.Get("Store.NoUpdates"),
                Run = () => Open(context, UpdatesList),
            });
            foreach (string category in StoreApp.Categories)
            {
                int count = index.Apps.Count(a => a.Fits && a.Section == null && a.Category == category);
                if (count == 0 && category != StoreApp.Apps && category != StoreApp.Games)
                {
                    continue;
                }
                string key = category;
                entries.Add(new MenuEntry
                {
                    Id = "store." + category,
                    Title = CategoryName(category),
                    Detail = Strings.Count("Store.Count", count),
                    Run = () => Open(context, key),
                });
            }
            foreach (StoreSection section in index.Sections)
            {
                StoreSection s = section;
                // A section with nothing that runs here, such as ConsoleMods.org's console homebrew on a PC, isn't shown.
                if (!index.Apps.Any(a => a.Fits && a.Section == s.Id))
                {
                    continue;
                }
                entries.Add(new MenuEntry
                {
                    Id = "store." + s.Id,
                    Title = s.Name,
                    Detail = s.Credit,
                    Run = () => Open(context, SectionPrefix + s.Id),
                });
            }
            entries.Add(new MenuEntry
            {
                Id = "store.installed",
                Title = Strings.Get("Store.Installed"),
                Detail = Strings.Count("Store.Count", store.Installed.Count),
                Run = () => Open(context, InstalledList),
            });
            if (store.Problem != null)
            {
                entries.Add(new MenuEntry { Title = Strings.Get("Store.OfflineCopy"), Detail = store.Problem, Run = store.Refresh });
            }
            return entries;
        }

        private static string CategoryName(string category)
        {
            switch (category)
            {
                case StoreApp.Games: return Strings.Get("Store.Games");
                case StoreApp.Plugins: return Strings.Get("Store.Plugins");
                case StoreApp.Shells: return Strings.Get("Store.Shells");
                case StoreApp.DashLaunch: return Strings.Get("Store.DashLaunch");
                default: return Strings.Get("Store.Apps");
            }
        }

        // ---- Pages ----

        public static void Open(DashboardContext context, string list)
        {
            Go(context, new Dictionary<string, string> { { "list", list } });
        }

        public static void OpenApp(DashboardContext context, string id)
        {
            Go(context, new Dictionary<string, string> { { "app", id } });
        }

        private static void Go(DashboardContext context, Dictionary<string, string> query)
        {
            context.Navigate(new Uri(PluginPage.AddressOf("", Page, query), UriKind.Relative));
        }

        /// <summary>The page an address names: a list (list=...) or an app's page (app=<id>).</summary>
        public static PluginPageContent Resolve(DashboardContext context, IReadOnlyDictionary<string, string> query)
        {
            string app, list;
            query.TryGetValue("app", out app);
            query.TryGetValue("list", out list);
            ListPage page = app != null ? AppPage(context, app) : ListOf(context, list ?? StoreApp.Apps);
            EventHandler changed = delegate { page.OnChanged(); };
            context.Store.Changed += changed;
            return new PluginPageContent { List = page, Left = () => context.Store.Changed -= changed };
        }

        private static ListPage ListOf(DashboardContext context, string list)
        {
            StoreService store = context.Store;
            ListPage page = new ListPage { EmptyText = Strings.Get("Store.Empty.List") };
            if (list == UpdatesList)
            {
                page.Title = Strings.Get("Store.Updates");
                page.EmptyText = Strings.Get("Store.NoUpdates");
                page.Rows = () =>
                {
                    List<StoreApp> updates = store.Updates();
                    List<ListRow> rows = new List<ListRow>();
                    if (updates.Count > 1)
                    {
                        rows.Add(new ListRow
                        {
                            Title = Strings.Get("Store.UpdateAll"),
                            Subtitle = store.Busy ? store.WorkText : Strings.Count("Store.UpdatesCount", updates.Count),
                            Run = store.Busy ? null : (Action)(() => UpdateAll(context, updates, new List<string>())),
                        });
                    }
                    rows.AddRange(updates.Select(a => AppRow(context, a)));
                    return rows;
                };
                return page;
            }
            if (list == InstalledList)
            {
                page.Title = Strings.Get("Store.Installed");
                page.EmptyText = Strings.Get("Store.NoneInstalled");
                page.Rows = () => store.Installed.Select(i =>
                {
                    StoreApp app = store.Index == null ? null
                        : store.Index.Apps.FirstOrDefault(a => i.RepoId != 0 && a.RepoId == i.RepoId) ?? store.Index.Find(i.Id);
                    return app != null ? AppRow(context, app) : InstalledRow(context, i);
                }).OrderBy(r => r.Title, StringComparer.OrdinalIgnoreCase).ToList();
                return page;
            }
            if (list.StartsWith(SectionPrefix))
            {
                string[] parts = list.Substring(SectionPrefix.Length).Split(':');
                StoreSection section = store.Index != null ? store.Index.Sections.FirstOrDefault(s => s.Id == parts[0]) : null;
                page.Title = section != null ? section.Name : parts[0];
                if (parts.Length == 1)
                {
                    // The section's own categories.
                    page.Subtitle = section != null ? section.Credit : null;
                    page.Rows = () =>
                    {
                        List<StoreApp> apps = store.Index != null ? store.Index.Apps.Where(a => a.Fits && a.Section == parts[0]).ToList() : new List<StoreApp>();
                        List<ListRow> rows = StoreApp.Categories
                            .Where(c => apps.Any(a => a.Category == c))
                            .Select(c => new ListRow
                            {
                                Title = CategoryName(c),
                                Detail = Strings.Count("Store.Count", apps.Count(a => a.Category == c)),
                                Run = () => Open(context, SectionPrefix + parts[0] + ":" + c),
                            }).ToList();
                        if (section != null && section.Url != null)
                        {
                            rows.Add(new ListRow { Title = Strings.Get("Store.Info.Source"), Subtitle = section.Url });
                        }
                        return rows;
                    };
                    return page;
                }
                page.Subtitle = CategoryName(parts[1]);
                page.Rows = () => Apps(store, a => a.Section == parts[0] && a.Category == parts[1]).Select(a => AppRow(context, a)).ToList();
                return page;
            }
            page.Title = CategoryName(list);
            page.Rows = () => Apps(store, a => a.Section == null && a.Category == list).Select(a => AppRow(context, a)).ToList();
            return page;
        }

        private static IEnumerable<StoreApp> Apps(StoreService store, Func<StoreApp, bool> which)
        {
            return store.Index == null ? new StoreApp[0]
                : store.Index.Apps.Where(a => a.Fits).Where(which).OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase);
        }

        private static ListRow AppRow(DashboardContext context, StoreApp app)
        {
            StoreService store = context.Store;
            StoreAppState state = store.StateOf(app);
            string detail;
            switch (state)
            {
                case StoreAppState.Installed: detail = Strings.Get("Store.State.Installed"); break;
                case StoreAppState.Update: detail = Strings.Format("Store.State.Update", app.Version); break;
                case StoreAppState.Restart: detail = Strings.Get("Store.State.Restart"); break;
                case StoreAppState.Working: detail = Percent(store); break;
                case StoreAppState.Unknown: detail = Strings.Get("Store.State.Unknown"); break;
                default: detail = app.HasVersion ? app.Version : app.SizeShown; break;
            }
            string id = app.Id;
            return new ListRow
            {
                Title = app.Name,
                Subtitle = state == StoreAppState.Working ? store.WorkText : app.Summary,
                Detail = detail,
                Art = IconOf(app),
                Run = () => OpenApp(context, id),
            };
        }

        // An app the store installed that the index no longer lists.
        private static ListRow InstalledRow(DashboardContext context, InstalledApp installed)
        {
            string name = JsonReader.String(installed.Manifest, "name") ?? installed.Id;
            return new ListRow
            {
                Title = name,
                Subtitle = Strings.Get("Store.NotListed"),
                Detail = installed.Version,
                // Asked first, as for a listed app: the folder goes, with any saves in it.
                Run = () => ConfirmUninstall(context, name, installed),
            };
        }

        private static string Percent(StoreService store)
        {
            return store.WorkProgress >= 0 ? ((int)(store.WorkProgress * 100)) + "%" : "…";
        }

        private static Func<byte[]> IconOf(StoreApp app)
        {
            string url = app.Icon;
            if (url == null)
            {
                return null;
            }
            return () =>
            {
                lock (Icons)
                {
                    byte[] known;
                    if (Icons.TryGetValue(url, out known))
                    {
                        return known;
                    }
                    DateTime failed;
                    if (IconFailed.TryGetValue(url, out failed) && (DateTime.UtcNow - failed).TotalSeconds < IconRetrySeconds)
                    {
                        return null;
                    }
                }
                byte[] bytes = null;
                try
                {
                    using (HttpsClient client = new HttpsClient { ConnectTimeoutSeconds = 10, TimeoutSeconds = 30, MaxResponseBytes = 1 << 20 })
                    {
                        HttpsResponse response = client.Send("GET", Http.Offline(new Uri(url)).ToString(),
                                                             new[] { "User-Agent: Silverdash360/" + BuildInfo.Version }, null);
                        bytes = response.Status == 200 ? response.Body : null;
                    }
                }
                catch (Exception e)
                {
                    Log.Write("Store: icon {0}: {1}", url, e.Message);
                }
                lock (Icons)
                {
                    if (bytes == null)
                    {
                        // Not kept as having none: the network may be back later.
                        IconFailed[url] = DateTime.UtcNow;
                        return null;
                    }
                    IconFailed.Remove(url);
                    if (!Icons.ContainsKey(url))
                    {
                        Icons[url] = bytes;
                        IconOrder.Enqueue(url);
                        iconBytes += bytes.Length;
                    }
                    while (iconBytes > IconBytes && IconOrder.Count > 1)
                    {
                        byte[] oldest;
                        string first = IconOrder.Dequeue();
                        if (Icons.Remove(first, out oldest) && oldest != null)
                        {
                            iconBytes -= oldest.Length;
                        }
                    }
                }
                return bytes;
            };
        }

        // ---- An app's page ----

        private static ListPage AppPage(DashboardContext context, string id)
        {
            StoreService store = context.Store;
            // The heading is read before the rows, so it's set now, from the index as it is.
            StoreApp listed = store.Index != null ? store.Index.Find(id) : null;
            ListPage page = new ListPage
            {
                Title = listed != null ? listed.Name : id,
                // The summary when there's a description below; otherwise the summary is the text below.
                Subtitle = listed == null ? Strings.Get("Store.NotListed") : listed.Description != null ? listed.Summary : null,
            };
            page.Rows = () =>
            {
                StoreApp app = store.Index != null ? store.Index.Find(id) : null;
                return app != null ? AppRows(context, app, page.OnChanged) : new List<ListRow>();
            };
            return page;
        }

        private static List<ListRow> AppRows(DashboardContext context, StoreApp app, Action changed)
        {
            StoreService store = context.Store;
            StoreAppState state = store.StateOf(app);
            InstalledApp installed = store.InstalledOf(app);
            List<ListRow> rows = new List<ListRow>();
            string cant = app.CantInstall;
            switch (state)
            {
                case StoreAppState.Working:
                    rows.Add(new ListRow { Title = store.WorkText, Detail = Percent(store) });
                    if (store.CanCancel)
                    {
                        rows.Add(new ListRow { Title = Strings.Get("Store.Cancel"), Run = store.Cancel });
                    }
                    break;
                case StoreAppState.Restart:
                    rows.Add(new ListRow
                    {
                        Title = Strings.Get("Store.RestartNow"),
                        Subtitle = Strings.Get("Store.RestartWhy"),
                        Run = SystemService.RestartDashboard,
                    });
                    break;
                case StoreAppState.Update:
                    rows.Add(new ListRow
                    {
                        Title = Strings.Format("Store.UpdateTo", app.Version),
                        Subtitle = Strings.Format("Store.InstalledVersion", installed.Version, PlaceOf(installed.Folder)),
                        Run = store.Busy ? null : (Action)(() =>
                        {
                            // An item that has become a DashLaunch plugin isn't made one by an update: it's asked
                            // about as a new one is (and the installer wants the old kind uninstalled first).
                            if (app.IsDashLaunch && !StoreInstaller.IsPluginInstall(installed))
                            {
                                AskDashLaunch(context, app);
                            }
                            else
                            {
                                Start(context, app, installed.Drive, false);
                            }
                        }),
                        Dimmed = store.Busy,
                    });
                    break;
                case StoreAppState.Installed:
                    break;
                default:
                    if (cant != null)
                    {
                        rows.Add(new ListRow { Title = Strings.Get("Store.Install"), Subtitle = cant, Dimmed = true });
                    }
                    else
                    {
                        // Already on a drive without the store's details (copied over by hand): the store's release goes over it.
                        string there = store.Installer.FindUnmanaged(app);
                        bool already = there != null || state == StoreAppState.Unknown;
                        rows.Add(new ListRow
                        {
                            Title = Strings.Get(already ? "Store.InstallOver" : "Store.Install"),
                            Subtitle = already ? Strings.Get("Store.InstallOverWhy") + (there != null && !app.IsPlugin ? "  " + PlaceOf(there) : "")
                                : app.IsPlugin ? Strings.Get("Store.PluginGoes") : app.IsDashLaunch ? Strings.Get("Store.DashLaunch.Goes") : Strings.Get("Store.PickDrive"),
                            Detail = app.SizeShown,
                            Run = store.Busy ? null : (Action)(() =>
                            {
                                if (app.IsPlugin)
                                {
                                    Start(context, app, null, true);
                                }
                                else if (app.IsDashLaunch)
                                {
                                    AskDashLaunch(context, app);
                                }
                                else if (there != null)
                                {
                                    Start(context, app, there.TrimStart('/').Split('/')[0], true);
                                }
                                else
                                {
                                    PickDrive(context, app);
                                }
                            }),
                            Dimmed = store.Busy,
                        });
                    }
                    break;
            }
            if (installed != null && state != StoreAppState.Working)
            {
                if (!installed.Pending && !app.IsPlugin)
                {
                    TitleEntry title = TitleIn(context, installed.Folder);
                    if (title != null)
                    {
                        rows.Add(new ListRow { Title = Strings.Get("Store.Launch"), Run = () => context.Launch(title) });
                    }
                    if (state == StoreAppState.Installed)
                    {
                        rows.Add(new ListRow
                        {
                            Title = Strings.Get("Store.Reinstall"),
                            Subtitle = Strings.Format("Store.InstalledVersion", installed.Version, PlaceOf(installed.Folder)),
                            Run = store.Busy ? null : (Action)(() => Start(context, app, installed.Drive, true)),
                        });
                    }
                }
                if (PluginFile(app) != null && !installed.Pending && !installed.Removing)
                {
                    rows.Add(PluginRow(context, app, installed, changed));
                }
                if (!installed.Removing)
                {
                    rows.Add(new ListRow
                    {
                        Title = Strings.Get("Store.Uninstall"),
                        Subtitle = app.IsPlugin ? Strings.Get("Store.UninstallPlugin") : PlaceOf(installed.Folder),
                        Run = store.Busy ? null : (Action)(() => ConfirmUninstall(context, app.Name, installed)),
                    });
                }
                else
                {
                    rows.Add(new ListRow { Title = Strings.Get("Store.RestartNow"), Subtitle = Strings.Get("Store.RemovedAfterRestart"), Run = SystemService.RestartDashboard });
                }
            }

            List<string> facts = new List<string>();
            if (app.HasVersion)
            {
                facts.Add(Strings.Format("Store.Info.Version", app.Version));
            }
            facts.Add(Strings.Format("Store.Info.Author", app.Author));
            if (app.SizeShown != null)
            {
                facts.Add(Strings.Format("Store.Info.Size", app.SizeShown));
            }
            rows.Add(new ListRow { Title = Strings.Get("Store.Info.Details"), Subtitle = string.Join("  ·  ", facts.ToArray()), Detail = app.License });
            if (app.Needs != null)
            {
                rows.Add(new ListRow { Title = Strings.Get("Store.Info.Needs"), Subtitle = app.Needs });
            }
            rows.Add(new ListRow
            {
                Title = Strings.Get("Store.Info.Source"),
                Subtitle = app.Source,
                Detail = app.Via != null ? Strings.Format("Store.Info.From", app.Via)
                    : Strings.Get(app.Attested ? "Store.Info.Attested" : "Store.Info.NotAttested"),
            });
            foreach (string line in Lines(app.Description ?? app.Summary, 90))
            {
                rows.Add(new ListRow { Title = line });
            }
            return rows;
        }

        // Text as lines of about a width, at words.
        private static IEnumerable<string> Lines(string text, int width)
        {
            foreach (string paragraph in text.Replace("\r", "").Split('\n'))
            {
                string line = "";
                foreach (string word in paragraph.Split(' '))
                {
                    if (line.Length > 0 && line.Length + 1 + word.Length > width)
                    {
                        yield return line;
                        line = "";
                    }
                    line = line.Length == 0 ? word : line + " " + word;
                }
                if (line.Trim().Length > 0)
                {
                    yield return line;
                }
            }
        }

        private static string PlaceOf(string folder)
        {
            string drive = folder.TrimStart('/').Split('/')[0];
            return DriveMediaSource.NameOf(drive) + ": " + folder.Substring(drive.Length + 1).Replace('/', '\\');
        }

        // The library's title for an app's folder.
        private static TitleEntry TitleIn(DashboardContext context, string folder)
        {
            string prefix = folder + "/";
            return context.Library.Titles.FirstOrDefault(t => t.Executables.Any(e => e.Path != null &&
                e.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)));
        }

        // ---- Installing ----

        private static void PickDrive(DashboardContext context, StoreApp app)
        {
            List<Services.Files.Drive> drives = context.Store.Installer.Drives();
            if (drives.Count == 0)
            {
                context.ShowStatus(Strings.Get("Store.NoDrive"));
                return;
            }
            ChoiceMenu menu = new ChoiceMenu
            {
                Title = Strings.Format("Store.InstallOn", app.Name),
                Pick = drive =>
                {
                    // Back to the app's page first, which shows the progress.
                    Background.OnUi(() => Start(context, app, drive, true));
                    return null;
                },
            };
            foreach (Services.Files.Drive drive in drives)
            {
                menu.Items.Add(new ChoiceMenu.Item
                {
                    Key = drive.Name,
                    Name = DriveMediaSource.NameOf(drive.Name),
                    Subtitle = "\\" + StoreInstaller.CollectionOf(app) + "\\" + app.Folder,
                });
            }
            context.OpenChoice(menu);
        }

        // A DashLaunch plugin is asked about first, in plain words: it isn't an app that runs when started, but code that
        // loads with the console and stays under everything.
        private static void AskDashLaunch(DashboardContext context, StoreApp app)
        {
            ChoiceMenu menu = new ChoiceMenu { Title = Strings.Format("Store.DashLaunch.Ask", app.Name), Current = "no" };
            menu.Items.Add(new ChoiceMenu.Item { Key = "no", Name = Strings.Get("Store.Cancel") });
            menu.Items.Add(new ChoiceMenu.Item { Key = "yes", Name = Strings.Get("Store.Install"), Subtitle = Strings.Get("Store.DashLaunch.AskWhy") });
            menu.Pick = picked =>
            {
                if (picked == "yes")
                {
                    Background.OnUi(() =>
                    {
                        context.Store.Installer.AllowDashLaunch(app.Id);
                        Start(context, app, "Hdd1", true);
                    });
                }
                return null;
            };
            context.OpenChoice(menu);
        }

        // Installs it; ask is whether a previous install is replaced only when the player says so (not for an update,
        // which the player asked for by its version).
        private static void Start(DashboardContext context, StoreApp app, string drive, bool ask)
        {
            context.Store.Install(app, drive, ask ? AskReplace(context, app) : null, delegate(StoreInstaller.Result result, string problem)
            {
                if (result == null && problem == null)
                {
                    context.ShowStatus(Strings.Format(context.Store.Cancelled ? "Store.Cancelled" : "Store.KeptPrevious", app.Name));
                    return;
                }
                if (problem != null)
                {
                    context.ShowStatus(Strings.Format("Store.Failed", app.Name, problem));
                    return;
                }
                AfterInstall(context, app, result, true, ask);
            });
        }

        // Asks, on the worker thread installing it, whether the new install replaces the one that's there, with what
        // each holds: its version, files, size and newest file's date. B keeps the one that's there.
        public static Func<StoreInstaller.Replacing, bool> AskReplace(DashboardContext context, StoreApp app)
        {
            return question =>
            {
                bool replace = false;
                System.Threading.ManualResetEventSlim answered = new System.Threading.ManualResetEventSlim(false);
                Background.OnUi(delegate
                {
                    DateTime before = question.Before.Newest ?? DateTime.MinValue;
                    DateTime after = question.After.Newest ?? DateTime.MinValue;
                    ChoiceMenu menu = new ChoiceMenu
                    {
                        Title = Strings.Format("Store.ReplaceTitle", app.Name, PlaceOf(question.Folder)),
                        Pick = key =>
                        {
                            replace = key == "replace";
                            answered.Set();
                            return null;
                        },
                        Cancelled = () => answered.Set(),
                    };
                    menu.Items.Add(new ChoiceMenu.Item
                    {
                        Key = "replace",
                        Name = Strings.Get("Store.Replace"),
                        Subtitle = Strings.Format("Store.ReplaceNew", DescribeContents(app.HasVersion ? app.Version : null,
                            question.After, after.Date > before.Date && question.Before.Newest != null, question.After.Bytes > question.Before.Bytes)),
                    });
                    menu.Items.Add(new ChoiceMenu.Item
                    {
                        Key = "keep",
                        Name = Strings.Get("Store.KeepPrevious"),
                        Subtitle = Strings.Format("Store.ReplaceOld", DescribeContents(question.Version,
                            question.Before, before.Date > after.Date && question.After.Newest != null, question.Before.Bytes > question.After.Bytes)),
                    });
                    context.OpenChoice(menu);
                });
                answered.Wait();
                return replace;
            };
        }

        // "Version 1.2 · 88 files · 47.1 MB (larger) · newest 10/12/2026 (newer)".
        private static string DescribeContents(string version, StoreInstaller.Contents contents, bool newer, bool larger)
        {
            List<string> parts = new List<string>();
            if (version != null)
            {
                parts.Add(Strings.Format("Store.Info.Version", version));
            }
            parts.Add(Strings.Count("Store.Files", contents.Files));
            string size = SizeOf(contents.Bytes);
            parts.Add(larger ? Strings.Format("Store.Larger", size) : size);
            if (contents.Newest != null)
            {
                string newest = Strings.Format("Store.Newest", Strings.Date(contents.Newest.Value));
                parts.Add(newer ? Strings.Format("Store.Newer", newest) : newest);
            }
            return string.Join(" · ", parts);
        }

        private static string SizeOf(long bytes)
        {
            return Services.SystemService.FormatSize(bytes);
        }

        // failed gets what's said of each update that wasn't installed: the rest are updated all the same, and those
        // are said again at the end, where "everything is up to date" would be wrong.
        private static void UpdateAll(DashboardContext context, List<StoreApp> updates, List<string> failed)
        {
            if (updates.Count == 0)
            {
                context.ShowStatus(failed.Count == 0 ? Strings.Get("Store.AllUpdated") : string.Join("  ·  ", failed.ToArray()));
                return;
            }
            StoreApp app = updates[0];
            InstalledApp installed = context.Store.InstalledOf(app);
            string asking = StoreInstaller.NeedsAsking(app, false, installed);
            if (asking != null)
            {
                // Not without the player's yes on its own page; the rest are updated.
                Log.Write("Store: {0} left out of the updates: {1}", app.Id, asking);
                failed.Add(Strings.Format("Store.Failed", app.Name, asking));
                context.ShowStatus(failed[failed.Count - 1]);
                UpdateAll(context, updates.Skip(1).ToList(), failed);
                return;
            }
            context.Store.Install(app, installed != null ? installed.Drive : "Hdd1", delegate(StoreInstaller.Result result, string problem)
            {
                if (problem != null)
                {
                    // One that fails doesn't keep the others from their updates.
                    failed.Add(Strings.Format("Store.Failed", app.Name, problem));
                    context.ShowStatus(failed[failed.Count - 1]);
                    UpdateAll(context, updates.Skip(1).ToList(), failed);
                    return;
                }
                if (result == null)
                {
                    // Cancelled: the rest aren't updated either.
                    context.ShowStatus(Strings.Format("Store.Cancelled", app.Name));
                    return;
                }
                AfterInstall(context, app, result, false);
                UpdateAll(context, updates.Skip(1).ToList(), failed);
            });
        }

        /// <summary>After an install: which executable is listed when it isn't default.xex (asked when there are several
        /// and ask is set), then the library read again, or a restart offered for a plugin.</summary>
        public static void AfterInstall(DashboardContext context, StoreApp app, StoreInstaller.Result result, bool ask, bool offerPlugin = false)
        {
            if (result.NeedsRestart)
            {
                context.ShowStatus(Strings.Format("Store.InstalledRestart", app.Name));
                return;
            }
            if (app.IsDashLaunch)
            {
                if (result.InUse.Count > 0)
                {
                    // The loaded file couldn't be replaced: the version before is still the one in place.
                    context.ShowStatus(Strings.Format("Store.DashLaunch.InUse", app.Name));
                }
                else if (result.DashLaunchSlot == 0)
                {
                    context.ShowStatus(Strings.Format("Store.DashLaunch.NotNamed", app.Name));
                }
                else if (result.DashLaunchIni != null && !result.DashLaunchIni.StartsWith("/Hdd1/", StringComparison.OrdinalIgnoreCase))
                {
                    // Named in a USB drive's launch.ini, the one DashLaunch reads while that drive is connected.
                    context.ShowStatus(Strings.Format("Store.DashLaunch.InstalledOn", app.Name, result.DashLaunchSlot,
                                                      result.DashLaunchIni.TrimStart('/').Replace("/", ":\\")));
                }
                else
                {
                    context.ShowStatus(Strings.Format("Store.DashLaunch.Installed", app.Name, result.DashLaunchSlot));
                }
                return;
            }
            if (app.IsPlugin)
            {
                // In use at once (a PC): nothing to list or start.
                context.ShowStatus(Strings.Format("Store.InstalledApp", app.Name));
                return;
            }
            string collection = StoreInstaller.CollectionOf(app);
            string root = result.Folder + "/";
            // Its DashLaunch plugin isn't something to start.
            List<string> found = result.Executables.Where(p => app.DashLaunchPlugin == null ||
                !string.Equals(p, root + app.DashLaunchPlugin, StringComparison.OrdinalIgnoreCase)).ToList();
            string chosen = null;
            if (app.Launch != null)
            {
                chosen = found.FirstOrDefault(p => string.Equals(p, root + StoreInstaller.SafePath(app.Launch), StringComparison.OrdinalIgnoreCase));
            }
            bool atRoot = found.Any(p => string.Equals(p, root + "default.xex", StringComparison.OrdinalIgnoreCase));
            if (chosen == null && !atRoot && found.Count > 1 && ask)
            {
                ChoiceMenu menu = new ChoiceMenu
                {
                    Title = Strings.Format("Store.WhichExecutable", app.Name),
                    Pick = path =>
                    {
                        ExecutableScanner.SetAdded(path, collection);
                        context.Library.Refresh();
                        return null;
                    },
                };
                foreach (string path in found)
                {
                    menu.Items.Add(new ChoiceMenu.Item { Key = path, Name = path.Substring(root.Length).Replace('/', '\\') });
                }
                context.OpenChoice(menu);
                context.ShowStatus(Strings.Format("Store.InstalledApp", app.Name));
                return;
            }
            // The first of them is listed only when none is yet: at an update, the one picked or added before stays the
            // one listed, and no second one joins it.
            if (chosen == null && !atRoot && found.Count > 0 &&
                !ExecutableScanner.Added().Any(a => found.Contains(a.Key, StringComparer.OrdinalIgnoreCase)))
            {
                chosen = found[0];
            }
            if (chosen != null && !string.Equals(chosen, root + "default.xex", StringComparison.OrdinalIgnoreCase))
            {
                ExecutableScanner.SetAdded(chosen, collection);
            }
            context.ShowStatus(Strings.Format(found.Count > 0 ? "Store.InstalledApp" : "Store.InstalledNoExecutable", app.Name));
            context.Library.Refresh();
            if (result.InUse.Count > 0)
            {
                // After the "installed" above, which this replaces: not all of it was.
                context.ShowStatus(Strings.Format("Store.InUse", app.Name, string.Join(", ", result.InUse.ToArray())));
            }
            if (app.DashLaunchPlugin != null)
            {
                // An update only keeps a slot it has; a new one is asked about at an install, and on the app's page.
                OfferPlugin(context, app, result.Folder, offerPlugin, null);
            }
        }

        // ---- An app's own DashLaunch plugin ----

        // The plugin's file as launch.ini names it; null on a drive DashLaunch has no sure name for, or when the
        // package didn't have it.
        private static string PluginPath(DashboardContext context, StoreApp app, string folder)
        {
            string file = PluginFile(app);
            if (file == null || context.Ftp.Files.Stat(folder + "/" + file) == null)
            {
                return null;
            }
            return DashLaunchConfig.ToDashLaunch(folder + "/" + file);
        }

        // The file DashLaunch loads: a DashLaunch plugin's own, or the one an app comes with.
        private static string PluginFile(StoreApp app)
        {
            return app.IsDashLaunch ? app.Launch : app.DashLaunchPlugin;
        }

        // The slot of launch.ini that names it, 0 when none does or there's no launch.ini.
        private static int PluginSlot(DashboardContext context, string path)
        {
            try
            {
                DashLaunchConfig config = new DashLaunchConfig(context.Ftp.Files);
                string ini = config.ActivePath();
                return ini != null && path != null ? DashLaunchConfig.SlotOf(config.Load(ini), path) : 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        // After an app with a DashLaunch plugin is installed: a slot it has already is pointed at the file as it's now
        // named, and a new one is taken only on the player's yes. Never another plugin's slot.
        private static void OfferPlugin(DashboardContext context, StoreApp app, string folder, bool ask, Action changed)
        {
            try
            {
                DashLaunchConfig config = new DashLaunchConfig(context.Ftp.Files);
                string path = PluginPath(context, app, folder);
                if (path == null)
                {
                    context.ShowStatus(Strings.Format("Store.AppPlugin.WrongDrive", app.Name));
                    return;
                }
                string ini = config.ActivePath();
                if (ini == null)
                {
                    context.ShowStatus(Strings.Format("Store.AppPlugin.NoFile", app.Name));
                    return;
                }
                LaunchIni read = config.Load(ini);
                if (DashLaunchConfig.SlotOf(read, path) != 0)
                {
                    return;
                }
                if (DashLaunchConfig.SlotIn(read, DashLaunchConfig.ToDashLaunch(folder)) != 0)
                {
                    config.AddPlugin(path);
                    return;
                }
                if (!ask)
                {
                    return;
                }
                // A copy put in by hand, as an app's own instructions may say to: the same plugin isn't loaded twice.
                for (int i = 1; i <= DashLaunchConfig.PluginSlots; i++)
                {
                    string other = read.Get("plugin" + i) ?? "";
                    if (other.EndsWith("\\" + PluginFile(app), StringComparison.OrdinalIgnoreCase))
                    {
                        context.ShowStatus(Strings.Format("Store.AppPlugin.Already", other, i));
                        return;
                    }
                }
                if (DashLaunchConfig.FreeSlot(read) == 0)
                {
                    context.ShowStatus(Strings.Get("Store.DashLaunch.NoSlot"));
                    return;
                }
                ChoiceMenu menu = new ChoiceMenu { Title = Strings.Format("Store.AppPlugin.Ask", app.Name), Current = "no" };
                menu.Items.Add(new ChoiceMenu.Item { Key = "no", Name = Strings.Get("Store.AppPlugin.NotNow"), Subtitle = Strings.Get("Store.AppPlugin.NotNowWhy") });
                menu.Items.Add(new ChoiceMenu.Item { Key = "yes", Name = Strings.Get("Store.AppPlugin.Load"), Subtitle = Strings.Get("Store.DashLaunch.AskWhy") });
                menu.Pick = picked =>
                {
                    if (picked == "yes")
                    {
                        try
                        {
                            int slot = config.AddPlugin(path);
                            context.ShowStatus(slot != 0 ? Strings.Format("Store.DashLaunch.Installed", app.Name, slot) : Strings.Get("Store.DashLaunch.NoSlot"));
                        }
                        catch (Exception e)
                        {
                            context.ShowStatus(Strings.Format("DashLaunch.NotSaved", e.Message));
                        }
                        if (changed != null)
                        {
                            changed();
                        }
                    }
                    return null;
                };
                context.OpenChoice(menu);
            }
            catch (Exception e)
            {
                Log.Write("Store: {0}'s DashLaunch plugin wasn't offered: {1}", app.Id, e.Message);
            }
        }

        // The app page's row for its plugin: whether DashLaunch loads it, and A to have it loaded or to stop that.
        private static ListRow PluginRow(DashboardContext context, StoreApp app, InstalledApp installed, Action changed)
        {
            string path = PluginPath(context, app, installed.Folder);
            int slot = PluginSlot(context, path);
            if (slot != 0)
            {
                return new ListRow
                {
                    Title = Strings.Get("Store.AppPlugin.Loaded"),
                    Subtitle = Strings.Format("Store.AppPlugin.LoadedWhy", slot),
                    Run = () =>
                    {
                        ChoiceMenu menu = new ChoiceMenu { Title = Strings.Format("Store.AppPlugin.StopAsk", app.Name), Current = "no" };
                        menu.Items.Add(new ChoiceMenu.Item { Key = "no", Name = Strings.Get("Store.Keep") });
                        menu.Items.Add(new ChoiceMenu.Item { Key = "yes", Name = Strings.Get("Store.AppPlugin.Stop"), Subtitle = Strings.Get("Store.AppPlugin.StopWhy") });
                        menu.Pick = picked =>
                        {
                            if (picked == "yes")
                            {
                                try
                                {
                                    new DashLaunchConfig(context.Ftp.Files).RemovePlugin(path);
                                }
                                catch (Exception e)
                                {
                                    context.ShowStatus(Strings.Format("DashLaunch.NotSaved", e.Message));
                                }
                                changed();
                            }
                            return null;
                        };
                        context.OpenChoice(menu);
                    },
                };
            }
            return new ListRow
            {
                Title = Strings.Get("Store.AppPlugin.Load"),
                Subtitle = Strings.Get(path == null ? "Store.AppPlugin.WrongDriveRow" : "Store.AppPlugin.LoadWhy"),
                Dimmed = path == null,
                Run = path == null ? null : (Action)(() => OfferPlugin(context, app, installed.Folder, true, changed)),
            };
        }

        private static void ConfirmUninstall(DashboardContext context, string name, InstalledApp installed)
        {
            ChoiceMenu menu = new ChoiceMenu
            {
                Title = Strings.Format("Store.UninstallConfirm", name),
                Pick = key =>
                {
                    if (key == "remove")
                    {
                        context.Store.Uninstall(installed, problem =>
                        {
                            context.ShowStatus(problem != null ? Strings.Format("Store.Failed", name, problem)
                                : Strings.Format(installed.Folder.Contains("/" + PluginRegistry.FolderName + "/") && !PluginRegistry.HotReload ? "Store.RemovedRestart" : "Store.Removed", name));
                            context.Library.Refresh();
                        });
                    }
                    return null;
                },
            };
            menu.Items.Add(new ChoiceMenu.Item { Key = "keep", Name = Strings.Get("Store.Keep") });
            menu.Items.Add(new ChoiceMenu.Item { Key = "remove", Name = Strings.Get("Store.Remove"),
                                                     Subtitle = Strings.Format("Store.RemoveDeletes", PlaceOf(installed.Folder)) });
            context.OpenChoice(menu);
        }
    }
}
