// A title's page on Avalonia, from TitlePage.xaml.cs: its art, description, what's stored for it and its achievements,
// with actions on the left. Opened with ?key=, the title's key. Its layout, from TitlePage.xaml, is
// TitlePage.axaml.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Lists;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;
#if !SILVERDASH_PC
using Silverdash360.Services.Files;
using Silverdash360.Services.Install;
using Silverdash360.Services.Media;
#endif

namespace Silverdash360.Pages
{
    public sealed partial class TitlePage : AppPage
    {
        public const string Address = "/Pages/TitlePage.xaml";

        private static int lastTab;

        // The Marketplace's backdrops are made to sit behind text; the title's
        // own art, standing in for one, is kept fainter.
        private const double MarketplaceBackdropOpacity = 0.3;
        // The backdrop's opacity in the layout, for the title's own art.
        private const double ArtBackdropOpacity = 0.12;
        // A box front's width in the 300-pixel frame, at its 219 by 300.
        private const double BoxFrontWidth = 219;

        private readonly DashboardContext context;

        private TitleEntry title;
        private readonly List<TextBlock> tabHeaders = new List<TextBlock>();
        private readonly List<Tab> tabs = new List<Tab>();
        private int tab;

        private sealed class Tab
        {
            // What the code knows it by: the header is translated.
            public string Id;
            public string Header;
            public Func<List<object>> Items;
            public Func<object, RowData> Row;
            public string Empty;
        }

        private sealed class ActionEntry
        {
            // What the code knows it by: the text is translated. Null for those nothing looks for.
            public string Id;
            public string Text;
            public Action Run;
        }

        public TitlePage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
            // The right stick scrolls the description, whichever list has focus.
            AddHandler(GamePad.ThumbStickMovedEvent, (object sender, GamePadThumbStickMovedEventArgs e) =>
            {
                if (e.Side == GamePadSide.Right)
                {
                    descriptionText.Scroll(e.YPosition);
                    e.Handled = descriptionText.CanScroll;
                }
            });
            actions.Direction = ScrollDirection.Vertical;
            actions.Lines = 1;
            actions.TileWidth = 300;
            actions.TileHeight = 56;
            actions.Spacing = 8;
            actions.TileTemplate = new RowTemplate(o => new RowData { Title = ((ActionEntry)o).Text }) { IconSize = 0 };
            actions.ItemInvoked += delegate(object sender, ItemEventArgs e) { ((ActionEntry)e.Item).Run(); };
            actions.EdgeReached += delegate(object sender, EdgeEventArgs e)
            {
                if (e.Edge == Edge.Right && details.Items != null && details.Items.Count > 0)
                {
                    FocusHelper.Focus(details);
                    e.Handled = true;
                }
            };

            details.Direction = ScrollDirection.Vertical;
            details.Lines = 1;
            details.TileWidth = 0;
            details.TileHeight = 72;
            details.Spacing = 8;
            details.EdgeReached += delegate(object sender, EdgeEventArgs e)
            {
                if (e.Edge == Edge.Left)
                {
                    FocusHelper.Focus(actions);
                    e.Handled = true;
                }
            };
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) =>
            {
                if (e.Button == GamePadButton.LeftShoulder || e.Button == GamePadButton.RightShoulder)
                {
                    SwitchTab(e.Button == GamePadButton.RightShoulder ? 1 : -1);
                    e.Handled = true;
                }
            });
            AttachedToVisualTree += (_, _) => context.Status += OnStatus;
            DetachedFromVisualTree += (_, _) => context.Status -= OnStatus;
        }

        // Who made it, where it's from and its description, with what the
        // Marketplace adds when it has the title.
        private void ShowInfo(TitleDetails titleDetails)
        {
            ContentItem launch = title.LaunchItem;
            List<string> info = new List<string>();
            // The user's details come before the package's, the package's
            // before the store's.
            string publisher = titleDetails != null && titleDetails.IsCustom && titleDetails.Publisher.Length > 0 ? titleDetails.Publisher
                : title.Publisher.Length > 0 ? title.Publisher : titleDetails != null ? titleDetails.Publisher : "";
            if (publisher.Length > 0) info.Add(publisher);
            if (titleDetails != null && titleDetails.Developer.Length > 0 && titleDetails.Developer != publisher) info.Add(titleDetails.Developer);
            if (titleDetails != null && titleDetails.Genre.Length > 0) info.Add(titleDetails.Genre);
            if (titleDetails != null && titleDetails.ReleaseDate.Length >= 4) info.Add(titleDetails.ReleaseDate.Substring(0, 4));
            info.Add(title.Source);
            if (launch != null && launch.Metadata != null) info.Add(Strings.Format("Title.Info.Version", launch.Metadata.VersionText));
#if !SILVERDASH_PC
            info.Add(Strings.Format("Title.Info.TitleId", title.TitleIdText));
#endif
            infoText.Text = string.Join("  ·  ", info.ToArray());
            // The Marketplace's description is the store's, usually the
            // fuller one.
            descriptionText.Text = titleDetails != null && titleDetails.Description.Length > 0 &&
                                   (titleDetails.IsCustom || titleDetails.Description.Length > title.Description.Length)
                ? titleDetails.Description : title.Description;
        }

        private void OnStatus(object sender, StatusEventArgs e)
        {
            statusText.Text = e.Text;
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            // The frame unescapes the query already.
            string key;
            if (!e.Query.TryGetValue("key", out key))
            {
                nameText.Text = Strings.Get("Title.NotFound");
                return;
            }
            waitingFor = key;
            // Back from picking a picture for it.
            PicturePick.Done();
            TitleOptions.Changed -= OnOptionsChanged;
            TitleOptions.Changed += OnOptionsChanged;
#if !SILVERDASH_PC
            context.Installs.Changed -= OnInstallChanged;
            context.Installs.Changed += OnInstallChanged;
#endif
            context.Discs.Changed -= OnDiscChanged;
            context.Discs.Changed += OnDiscChanged;
            Open();
        }

        /// <summary>The actions shown, by what the code knows them by (the debug server, the tests).</summary>
        public IList<string> ActionIds
        {
            get { return (actions.Items ?? new List<object>()).Cast<ActionEntry>().Select(a => a.Id ?? a.Text).ToList(); }
        }

        /// <summary>Does an action, as A on it does; false when the title has none by that id.</summary>
        public bool RunAction(string id)
        {
            ActionEntry entry = (actions.Items ?? new List<object>()).Cast<ActionEntry>().FirstOrDefault(a => a.Id == id);
            if (entry == null)
            {
                return false;
            }
            entry.Run();
            return true;
        }

        protected override void OnNavigatedFrom()
        {
            context.Library.Changed -= OnLibraryChanged;
            TitleOptions.Changed -= OnOptionsChanged;
#if !SILVERDASH_PC
            context.Installs.Changed -= OnInstallChanged;
#endif
            context.Discs.Changed -= OnDiscChanged;
        }

        // Something was set for a title (TitleOptions), perhaps by the page shown before this one, whose picture is
        // saved in the background: this title's page shows it as it is now.
        private void OnOptionsChanged(string key)
        {
            Core.Background.OnUi(() =>
            {
                if (title != null && title.Key == key && Frame?.Page == this)
                {
                    ShowTitle();
                }
            });
        }

        // The key of a title the library hasn't listed yet.
        private string waitingFor;

        // A tile pressed while a start shows the saved library a section at a
        // time can be one the library hasn't got to: it opens when it does.
        private void Open()
        {
            context.Library.Changed -= OnLibraryChanged;
            // The disc in the drive, for a game the library has nothing of: its page is the disc's.
            TitleEntry disc = waitingFor == DiscKey ? context.Discs.AsTitle(context.Library) : null;
            title = disc ?? context.Library.Find(waitingFor);
            if (title == null)
            {
                if (context.Library.IsComplete || waitingFor == DiscKey)
                {
                    nameText.Text = Strings.Get("Title.NotFound");
                }
                else
                {
                    context.Library.Changed += OnLibraryChanged;
                    nameText.Text = Strings.Get("Title.Loading");
                }
                return;
            }
            waitingFor = null;
            ShowTitle();
            FocusHelper.Focus(actions);
            if (title.IsDisc)
            {
                return;
            }
            // Its saves and add-ons as they are now: a start doesn't list them.
            string titleKey = title.Key;
            context.Library.RefreshTitle(title, delegate
            {
                TitleEntry updated = context.Library.Find(titleKey);
                if (updated != null && updated != title)
                {
                    title = updated;
                    contentItems = null;
                    if (tabs.Count > tab && tabs[tab].Id == "content")
                    {
                        ShowTab(tab);
                    }
                    else
                    {
                        SortContent();
                    }
                }
            });
        }

        // The key of the disc's entry (DiscService.AsTitle).
        private const string DiscKey = "disc";

        // The tray moved or the disc changed: the actions follow it, and a disc's own page goes with its disc.
        private void OnDiscChanged(object sender, EventArgs e)
        {
            if (title == null || Frame?.Page != this)
            {
                return;
            }
            if (title.IsDisc && context.Discs.AsTitle(context.Library)?.TitleId != title.TitleId)
            {
                Frame.GoBack();
                return;
            }
            ShowTitle();
        }

        private void OnLibraryChanged(object sender, EventArgs e)
        {
            // Library.Changed can come from its reading thread.
            Core.Background.OnUi(() =>
            {
                if (waitingFor != null)
                {
                    Open();
                }
            });
        }

        // The cover the title is shown with, and which showing of it the
        // pictures are for: a title is shown again after it's renamed or
        // its pictures are changed.
        private Control shownCover;
        private int showing;

        private void ShowTitle()
        {
            nameText.Text = title.Name;
            artFrame.Background = null;
            artInitials.Text = "";
            // Shown again, it starts without the pictures from before: one
            // the user took away has nothing to replace it otherwise. A
            // picture still on its way for the showing before is left out.
            int thisShowing = ++showing;
            if (shownCover != null)
            {
                artFrame.Children.Remove(shownCover);
            }
            art.Source = null;
            backdrop.Source = null;
            backdrop.Opacity = ArtBackdropOpacity;
            // The kind's cover, a box front's shape in the square frame,
            // with the title's icon; the box front goes over it.
            Covers.Cover cover = Covers.For(title, 1.3);
            cover.Root.Width = BoxFrontWidth;
            artFrame.Children.Insert(0, cover.Root);
            shownCover = cover.Root;
            bool hasBackdrop = false;
            context.Images.TitleArt(title, context.UserIndex, source =>
            {
                if (thisShowing != showing)
                {
                    return;
                }
                cover.SetIcon(source);
                if (!hasBackdrop && backdrop.Source == null)
                {
                    backdrop.Source = source;
                }
            });
            bool hasLargeArt = false;
            context.Images.BoxArt(title, source =>
            {
                if (hasLargeArt || thisShowing != showing)
                {
                    return;
                }
                art.Source = source;
                cover.Root.IsVisible = false;
                if (!hasBackdrop)
                {
                    backdrop.Source = source;
                }
            });
            context.Images.LargeBoxArt(title, source =>
            {
                if (thisShowing != showing)
                {
                    return;
                }
                hasLargeArt = true;
                art.Source = source;
                cover.Root.IsVisible = false;
                if (!hasBackdrop)
                {
                    backdrop.Source = source;
                }
            });
            context.Images.Backdrop(title, source =>
            {
                if (thisShowing != showing)
                {
                    return;
                }
                hasBackdrop = true;
                backdrop.Source = source;
                backdrop.Opacity = MarketplaceBackdropOpacity;
            });
            ShowInfo(null);
            TitleEntry shown = title;
            // The details the user gave it come first.
            Core.Background.Run(() => shown.Plugin != null ? null : context.CustomArt.Details(shown) ?? MarketplaceArt.ReadDetails(shown.ArtTitleId),
                                delegate(TitleDetails titleDetails, Exception error)
            {
                if (titleDetails != null && title == shown)
                {
                    ShowInfo(titleDetails);
                }
            });

            List<string> stats = new List<string>();
            if (title.Played != null)
            {
                if (HasAchievements)
                {
                    stats.Add(Strings.Format("Title.Gamerscore", title.Played.GamerscoreEarned, title.Played.GamerscoreTotal));
                    stats.Add(Strings.Count("Title.Achievements", title.Played.AchievementsTotal, title.Played.AchievementsUnlocked));
                }
                if (title.LastPlayed.HasValue) stats.Add(Strings.Format("Title.LastPlayed", Strings.Date(title.LastPlayed.Value)));
            }
            if (title.TotalSize > 0) stats.Add(Strings.Format("Title.SizeOnConsole", SystemService.FormatSize(title.TotalSize)));
            statsText.Text = string.Join("  ·  ", stats.ToArray());

            List<ActionEntry> entries = new List<ActionEntry>();
            // The title's disc in the drive, whether it's installed or not.
            TitleEntry inDrive = context.Discs.AsTitle(context.Library);
            if (inDrive != null && inDrive.TitleId != 0 && inDrive.TitleId == title.TitleId)
            {
                entries.Add(new ActionEntry { Text = Strings.Get("Title.Action.PlayFromDisc"), Run = () => context.OpenDisc(inDrive) });
#if !SILVERDASH_PC
                // A game disc goes to a drive, one at a time; while this one does, the action stops it. A game
                // that's on a drive already, however it got there, isn't offered.
                if (context.Discs.Kind == DiscKind.Game && (title.IsDisc || !title.IsInstalled || InstallingThis))
                {
                    if (InstallingThis)
                    {
                        entries.Add(new ActionEntry { Id = "cancel-install", Text = Strings.Get("Title.Action.CancelInstall"), Run = () => context.Installs.Cancel() });
                    }
                    else if (!context.Installs.Running)
                    {
                        entries.Add(new ActionEntry { Id = "install", Text = Strings.Get("Title.Action.Install"), Run = AskInstall });
                    }
                }
#endif
            }
            if (title.IsDisc)
            {
                // A disc's own page: there's nothing of the game on the console to list or to set.
                actions.Items = entries.Cast<object>().ToList();
                BuildTabs();
                return;
            }
            if (title.IsInstalled)
            {
                entries.Add(new ActionEntry { Id = "play", Text = Strings.Get("Title.Action.Play"), Run = () => context.Launch(title) });
                foreach (ContentItem disc in title.OtherDiscs)
                {
                    ContentItem start = disc;
                    entries.Add(new ActionEntry
                    {
                        Text = Strings.Format("Title.Action.PlayDisc", disc.Metadata.DiscNumber),
                        Run = () => context.ShowStatus(context.System.Launch(start) ?? ""),
                    });
                }
                foreach (ContentItem version in title.OlderVersions)
                {
                    ContentItem start = version;
                    entries.Add(new ActionEntry
                    {
                        Text = Strings.Format("Title.Action.PlayVersion", version.Metadata.VersionText),
                        Run = () => context.ShowStatus(context.System.Launch(start) ?? ""),
                    });
                }
            }
            if (HasAchievements && context.Library.Gamer != null)
            {
                entries.Add(new ActionEntry
                {
                    Text = Strings.Get("Title.Action.Achievements"),
                    Run = () => { ShowTab(IndexOfTab("achievements")); FocusHelper.Focus(details); },
                });
            }
            if (title.Plugin != null)
            {
                // A plugin's title: its own actions after Play, and nothing stored on the console (PLUGINS.md).
                foreach (MenuEntry action in title.Plugin.Title.Actions ?? new List<MenuEntry>())
                {
                    MenuEntry run = action;
                    entries.Add(new ActionEntry { Text = run.Title, Run = () => RunPluginAction(run) });
                }
                actions.Items = entries.Cast<object>().ToList();
                BuildTabs();
                return;
            }
#if !SILVERDASH_PC
            entries.Add(new ActionEntry
            {
                Text = Strings.Get("Title.Action.StoredContent"),
                Run = () => { ShowTab(IndexOfTab("content")); FocusHelper.Focus(details); },
            });
#endif
            entries.Add(new ActionEntry { Id = "rename", Text = Strings.Get("Title.Action.Rename"), Run = Rename });
            renamed = TitleNames.Of(title.Key) != null;
            if (renamed)
            {
                entries.Add(new ActionEntry { Id = "own-name", Text = Strings.Get("Title.Action.UseOwnName"), Run = () => SetName(null) });
            }
            // What else the user sets for it (TitleOptions): pictures of their own, what it's started with, and
            // whether the library lists it.
            entries.Add(new ActionEntry { Id = "boxart", Text = Strings.Get("Title.Action.BoxArt"), Run = () => PickArt(CustomArt.BoxArt) });
            if (TitleOptions.ArtVersion(title.Key, CustomArt.BoxArt) != null)
            {
                entries.Add(new ActionEntry { Id = "own-boxart", Text = Strings.Get("Title.Action.OwnBoxArt"), Run = () => SetArt(title, CustomArt.BoxArt, null) });
            }
            entries.Add(new ActionEntry { Id = "background", Text = Strings.Get("Title.Action.Background"), Run = () => PickArt(CustomArt.Background) });
            if (TitleOptions.ArtVersion(title.Key, CustomArt.Background) != null)
            {
                entries.Add(new ActionEntry { Id = "own-background", Text = Strings.Get("Title.Action.OwnBackground"), Run = () => SetArt(title, CustomArt.Background, null) });
            }
#if SILVERDASH_PC
            // Only what can be given them: a launcher that starts a game by its address takes none.
            if (title.Executable != null && SystemService.TakesParameters(title.Executable))
            {
                entries.Add(new ActionEntry { Id = "parameters", Text = Strings.Get("Title.Action.Parameters"), Run = AskParameters });
                if (TitleOptions.Parameters(title.Key) != null)
                {
                    entries.Add(new ActionEntry { Id = "no-parameters", Text = Strings.Get("Title.Action.NoParameters"), Run = () => SetParameters(null) });
                }
            }
#endif
            entries.Add(new ActionEntry { Id = "remove", Text = Strings.Get("Title.Action.Remove"), Run = Remove });
            actions.Items = entries.Cast<object>().ToList();

            BuildTabs();
        }

#if !SILVERDASH_PC
        private bool InstallingThis
        {
            get { return context.Installs.Running && title != null && context.Installs.TitleKey == title.TitleId.ToString("X8"); }
        }

        // How the disc is installed, then where to when there's more than one drive for it.
        private void AskInstall()
        {
            ChoiceMenu menu = new ChoiceMenu { Title = Strings.Get("Install.Method.Title") };
            menu.Items.Add(new ChoiceMenu.Item { Key = "package", Name = Strings.Get("Install.Method.Package"), Subtitle = Strings.Get("Install.Method.Package.Detail"), Detail = "" });
            menu.Items.Add(new ChoiceMenu.Item { Key = "files", Name = Strings.Get("Install.Method.Files"), Subtitle = Strings.Get("Install.Method.Files.Detail"), Detail = "" });
            TitleEntry installing = title;
            menu.Pick = key =>
            {
                InstallMethod method = key == "package" ? InstallMethod.Package : InstallMethod.Files;
                List<Drive> drives = context.Installs.Drives(method);
                if (drives.Count == 0)
                {
                    context.ShowStatus(Strings.Format("Install.Failed", Strings.Get("Install.NoDrive")));
                }
                else if (drives.Count == 1)
                {
                    StartInstall(installing, method, drives[0].Name);
                }
                else
                {
                    // Once this menu's page has gone back, the next one opens.
                    Core.Background.OnUi(() => AskDrive(installing, method, drives));
                }
                return null;
            };
            context.OpenChoice(menu);
        }

        private void AskDrive(TitleEntry installing, InstallMethod method, List<Drive> drives)
        {
            ChoiceMenu menu = new ChoiceMenu { Title = Strings.Get("Install.Drive.Title") };
            foreach (Drive drive in drives)
            {
                long free = context.Ftp.Files.FreeSpace(drive.Name);
                menu.Items.Add(new ChoiceMenu.Item
                {
                    Key = drive.Name,
                    Name = drive.Name,
                    Subtitle = free >= 0 ? Strings.Format("Install.Drive.Free", SystemService.FormatSize(free)) : null,
                    Detail = "",
                });
            }
            menu.Pick = drive =>
            {
                StartInstall(installing, method, drive);
                return null;
            };
            context.OpenChoice(menu);
        }

        private void StartInstall(TitleEntry installing, InstallMethod method, string drive)
        {
            // A disc nothing names is installed under its title ID.
            string name = string.IsNullOrEmpty(installing.Name) || installing.Name == Strings.Get("Disc.GameDisc") ? installing.TitleId.ToString("X8") : installing.Name;
            DashboardContext dashboard = context;
            context.ShowStatus(Strings.Format("Install.Started", name));
            context.Installs.Start(method, drive, installing.TitleId.ToString("X8"), name, delegate(string made, string problem)
            {
                // The page may have gone by now: the dashboard says how it went, and lists the game.
                if (made != null)
                {
                    dashboard.ShowStatus(Strings.Format("Install.Done", name));
                    dashboard.Library.Refresh();
                }
                else
                {
                    dashboard.ShowStatus(problem.Length == 0 ? Strings.Get("Install.Cancelled") : Strings.Format("Install.Failed", problem));
                }
            });
        }

        // An install started, got further or ended: this title's shows how far it is, and the actions follow it.
        private bool installShown;

        private void OnInstallChanged(object sender, EventArgs e)
        {
            if (title == null)
            {
                return;
            }
            bool installing = InstallingThis;
            if (installing)
            {
                statusText.Text = Strings.Format("Install.Progress", title.Name, (int)(context.Installs.Fraction * 100));
            }
            if (installing != installShown || !context.Installs.Running)
            {
                installShown = installing;
                ShowTitle();
            }
        }
#endif

        private void RunPluginAction(MenuEntry action)
        {
            if (action.Run == null)
            {
                return;
            }
            try
            {
                action.Run();
            }
            catch (Exception e)
            {
                title.Plugin.Host.Log("action {0}: {1}", action.Title, e);
                context.ShowStatus(e.Message);
            }
        }

        // A picture of the user's for the title's box front or backdrop, picked in the file browser.
        private void PickArt(string file)
        {
            TitleEntry picking = title;
            PicturePick.Start(Strings.Get(file == CustomArt.BoxArt ? "Files.PickBoxArt" : "Files.PickBackground"),
                              picture => SetArt(picking, file, picture));
            context.OpenPicturePicker("/");
        }

        // Keeps the picture, or with null goes back to the title's own, and shows the title and its tiles with it.
        private void SetArt(TitleEntry changing, string file, byte[] picture)
        {
            string key = changing.Key;
            string problem = TitleOptions.ArtProblem(picture);
            Core.Background.Run(() => TitleOptions.SetArt(key, file, picture), delegate(bool saved, Exception error)
            {
                if (error != null || !saved)
                {
                    context.ShowStatus(Strings.Format("Title.ArtFailed", error != null ? error.Message : Strings.Get(problem ?? "Title.ArtNotSaved")));
                    return;
                }
                context.ShowStatus(Strings.Get(picture != null ? "Title.ArtSet" : "Title.ArtOwn"));
                // The shelves' tiles are made again for the titles whose pictures changed.
                context.Library.OnChanged();
            });
        }

#if SILVERDASH_PC
        private void AskParameters()
        {
            BasicSettings.Ask(context, Strings.Get("Title.Parameters.Title"), Strings.Get("Title.Parameters.Description"),
                              TitleOptions.Parameters(title.Key), SetParameters);
        }

        private void SetParameters(string parameters)
        {
            TitleOptions.SetParameters(title.Key, parameters);
            context.ShowStatus(parameters != null ? Strings.Format("Title.Parameters.Set", TitleOptions.Parameters(title.Key))
                                                  : Strings.Get("Title.Parameters.None"));
        }
#endif

        // Takes the title out of the library: it's on no shelf and not searched, until Settings puts it back. Nothing
        // of it is deleted.
        private void Remove()
        {
            TitleEntry removing = title;
            Core.Background.Run(() => { TitleOptions.SetHidden(removing.Key, removing.Name, true); return true; }, delegate(bool done, Exception error)
            {
                if (error != null)
                {
                    context.ShowStatus(error.Message);
                    return;
                }
                context.Library.ApplyHidden();
                context.ShowStatus(Strings.Format("Title.Removed", removing.Name));
                if (title != null && title.Key == removing.Key && Frame?.Page == this)
                {
                    Frame.GoBack();
                }
            });
        }

        // Whether the user renamed the title, read when it's shown.
        private bool renamed;

        private void Rename()
        {
            BasicSettings.Ask(context, Strings.Get("Title.Rename.Title"), Strings.Get("Title.Rename.Description"), title.Name, SetName);
        }

        // Keeps the name, or with null takes it away, and reads the library
        // again: the shelves and search sort by name.
        private void SetName(string name)
        {
            TitleEntry renaming = title;
            string key = renaming.Key;
            Core.Background.Run(() => { TitleNames.Set(key, name); return true; }, delegate(bool done, Exception error)
            {
                if (error != null)
                {
                    context.ShowStatus(Strings.Format("Title.RenameFailed", error.Message));
                    return;
                }
                if (name != null)
                {
                    renaming.Name = name;
                }
                // Built again with the names as they are, whatever else changed.
                context.Library.RefreshNames();
                if (title == renaming)
                {
                    ShowTitle();
                    // The library read again has it as it's named now.
                    waitingFor = key;
                    context.Library.Changed -= OnLibraryChanged;
                    context.Library.Changed += OnLibraryChanged;
                }
            });
        }

        // Played, with achievements to show: original Xbox games and apps
        // have none.
        private bool HasAchievements
        {
            get { return title.Played != null && title.Played.AchievementsTotal > 0; }
        }

        private void BuildTabs()
        {
            tabs.Clear();
            tabHeaders.Clear();
            tabsPanel.Children.Clear();
            if (HasAchievements && context.Library.Gamer != null)
            {
                List<Achievement> achievements = null;
                tabs.Add(new Tab
                {
                    Id = "achievements",
                    Header = Strings.Get("Title.Tab.Achievements"),
                    Empty = Strings.Get("Title.Tab.Achievements.Reading"),
                    Items = () => achievements != null ? achievements.Cast<object>().ToList() : LoadAchievements(a => achievements = a),
                    Row = o => AchievementRow((Achievement)o),
                });
            }
            tabs.Add(new Tab
            {
                Id = "content",
                Header = Strings.Get("Title.Tab.Content"),
                Empty = Strings.Get("Title.Tab.Content.Empty"),
                Items = () => contentItems ?? SortContent(),
                Row = o => o is ExecutableItem ? ExecutableRow((ExecutableItem)o) : ContentRow((ContentItem)o),
            });
            SortContent();
            foreach (Tab t in tabs)
            {
                TextBlock header = Silverdash360.Controls.Theme.TextBlock(t.Header, 24, Silverdash360.Controls.Theme.SubText);
                header.Margin = new Thickness(0, 0, 28, 0);
                tabHeaders.Add(header);
                tabsPanel.Children.Add(header);
            }
            ShowTab(Math.Min(lastTab, tabs.Count - 1));
        }

        private int IndexOfTab(string id)
        {
            return tabs.FindIndex(t => t.Id == id);
        }

        // The content tab's rows, sorted once: a game can have hundreds of
        // add-ons, and sorting them on every visit to the tab held up the
        // page for seconds on a console.
        private List<object> contentItems;
        private bool sortingContent;

        // Sorts the title's packages in the background, by type and then
        // name (ordinal: the culture's comparison is much slower), and shows
        // them when the content tab is open; empty meanwhile.
        private List<object> SortContent()
        {
            if (!sortingContent && contentItems == null)
            {
                sortingContent = true;
                TitleEntry sorting = title;
                Core.Background.Run(() =>
                {
                    List<object> rows = new List<object>();
                    rows.AddRange(sorting.Executables.Cast<object>());
                    rows.AddRange(sorting.Content.OrderBy(c => c.Type)
                                         .ThenBy(c => c.DisplayName, StringComparer.OrdinalIgnoreCase)
                                         .Cast<object>());
                    return rows;
                }, delegate(List<object> rows, Exception error)
                {
                    sortingContent = false;
                    if (sorting != title)
                    {
                        // The title changed meanwhile: its own sort follows.
                        SortContent();
                        return;
                    }
                    contentItems = rows ?? new List<object>();
                    if (tabs.Count > tab && tabs[tab].Id == "content")
                    {
                        details.EmptyText = tabs[tab].Empty;
                        ShowTab(tab);
                    }
                });
            }
            if (tabs.Count > tab && tabs[tab].Id == "content")
            {
                details.EmptyText = Strings.Get("Title.Tab.Content.Reading");
            }
            return new List<object>();
        }

        /// <summary>The next tab (1) or the one before (-1), as RB and LB show them.</summary>
        public void SwitchTab(int direction)
        {
            if (tabs.Count > 0)
            {
                ShowTab((tab + (direction > 0 ? 1 : tabs.Count - 1)) % tabs.Count);
            }
        }

        private void ShowTab(int index)
        {
            if (index < 0)
            {
                return;
            }
            int started = Environment.TickCount;
            tab = lastTab = index;
            for (int i = 0; i < tabHeaders.Count; i++)
            {
                tabHeaders[i].Foreground = i == index ? Silverdash360.Controls.Theme.Text : Silverdash360.Controls.Theme.SubText;
                tabHeaders[i].FontWeight = i == index ? FontWeight.Bold : FontWeight.Normal;
            }
            Tab t = tabs[index];
            details.EmptyText = t.Empty;
            details.TileTemplate = new RowTemplate(t.Row);
            details.Items = t.Items();
            Log.Write("Title page: the {0} tab in {1} ms", t.Id, Environment.TickCount - started);
        }

        // Reads them in the background and shows them when the tab is still open.
        private List<object> LoadAchievements(Action<List<Achievement>> keep)
        {
            Gamer gamer = context.Library.Gamer;
            uint titleId = title.TitleId;
            Core.Background.Run(() => context.Profiles.Achievements(gamer, titleId), delegate(List<Achievement> result, Exception error)
            {
                keep(result ?? new List<Achievement>());
                if (tabs[tab].Id == "achievements")
                {
                    details.EmptyText = Strings.Get("Title.Tab.Achievements.None");
                    ShowTab(tab);
                }
            });
            return new List<object>();
        }

        private RowData AchievementRow(Achievement a)
        {
            bool unlocked = a.IsUnlocked;
            string text = unlocked ? a.Description : (a.IsSecret ? Strings.Get("Title.Achievement.SecretHint") : a.Unachieved.Length > 0 ? a.Unachieved : a.Description);
            uint titleId = title.TitleId;
            return new RowData
            {
                Title = unlocked || !a.IsSecret ? a.Label : Strings.Get("Title.Achievement.Secret"),
                Subtitle = unlocked && a.Unlocked.HasValue ? Strings.Format("Title.Achievement.Unlocked", text, Strings.Date(a.Unlocked.Value)) : text,
                Detail = Strings.Format("Title.Achievement.Gamerscore", a.Gamerscore),
                ArtSeed = a.Id + titleId,
                Art = unlocked ? (Action<Action<IImage>>)(done => context.Images.AchievementArt(titleId, a, context.UserIndex, image => done(image))) : null,
                Locked = !unlocked,
                Dimmed = !unlocked,
            };
        }

        private RowData ExecutableRow(ExecutableItem item)
        {
            return new RowData
            {
                Title = item.Name,
#if SILVERDASH_PC
                Subtitle = ExecutableScanner.GameNow(item) != null || ExecutableScanner.IsSourceItem(item) ? (string.IsNullOrEmpty(item.DeviceFolder) ? item.Location : item.DeviceFolder) : item.DevicePath,
#else
                Subtitle = Strings.Format("Title.Row.Executable", item.Path.TrimStart('/').Replace('/', '\\')),
#endif
                Detail = SystemService.FormatSize(item.Size),
                ArtSeed = item.TitleId ^ (uint)item.Path.Length,
            };
        }

        private RowData ContentRow(ContentItem item)
        {
            string name = item.DisplayName.Length > 0 ? item.DisplayName : item.FileName;
            return new RowData
            {
                Title = name,
                Subtitle = item.TypeName + (item.IsPartial ? "  ·  " + Strings.Get("Title.Row.PartlyDownloaded") : "") + (item.IsCorrupt ? "  ·  " + Strings.Get("Title.Row.Damaged") : ""),
                Detail = SystemService.FormatSize(item.BestSize),
                ArtSeed = item.Type ^ title.TitleId,
                Art = done => context.Images.ContentArt(item, image => done(image)),
            };
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public TitlePage()
        {
            InitializeComponent();
            artInitials.Text = "SF";
            nameText.Text = "Starfall";
            infoText.Text = "Game  ·  Hdd1  ·  6.8 GB";
            statsText.Text = "Played 12 times  ·  last played yesterday";
            descriptionText.Text = "Catch the falling stars before they reach the ground. A small game from the Xbox 360 ADK's samples, " +
                                   "here as a sample of a title's description, long enough to scroll.";
            actions.Direction = ScrollDirection.Vertical;
            actions.Lines = 1;
            actions.TileWidth = 300;
            actions.TileHeight = 56;
            details.Direction = ScrollDirection.Vertical;
            details.Lines = 1;
            details.TileWidth = 0;
            details.TileHeight = 72;
            DesignSamples.Rows(actions, 0, Strings.Get("Title.Action.Play"), Strings.Get("Title.Action.Achievements"),
                               Strings.Get("Title.Action.StoredContent"), Strings.Get("Title.Action.Rename"));
            DesignSamples.Headers(tabsPanel, Strings.Get("Title.Tab.Achievements"), Strings.Get("Title.Tab.Content"));
            DesignSamples.Rows(details, 64, "First star|Catch a star|10 G", "Shower|Catch 100 stars|20 G", "Constellation|Catch 1000 stars|50 G");
        }
    }
}
