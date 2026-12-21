// The hub on Avalonia: the kit's Hub (Adk360.Controls.Hub, ported from HubPage.xaml.cs's moving parts), its sections
// the dashboard's modules, and here what HubPage.xaml.cs has around them: the profile and clock at the top right, the
// logo that turns into Digiex's now and then, the status line, the library's progress bar and the section's legend
// along the bottom, the theme's wallpapers (decoded while the user is quiet), sections redrawn when the library or the
// theme changes, and sections built ahead while the user is quiet. The welcome, update and display-trial checks are
// every shell's (ShellFlows).
//
// The hub's layout, from HubPage.xaml, is HubPage.axaml.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Adk360.Controls;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Services;
using Silverdash360.Shells;
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed partial class HubPage : AppPage
    {
        public const string Address = "/Pages/HubPage.xaml";

        // Under the clock while the library is read.
#if SILVERDASH_PC
        private const string ReadingContent = "Library.Service.LookingForGamesAndApps";
#else
        private const string ReadingContent = "Hub.ReadingContent";
#endif

        // A section is built out of sight, or redrawn, this long after the last move: it holds the UI thread a while.
        private const int PrepareQuietMs = 1500;
        // A wallpaper's decode waits this long after the last move, past the slide and a quick run of LB and RB.
        private const int WallpaperQuietMs = 400;
        // Every so often the logo turns into Digiex's for a few seconds, once the user is quiet.
        private const int BrandEverySeconds = 30;
        private const int BrandFadeMs = 600;
        private const int BrandShownMs = 10000;
        private const int BrandQuietMs = 1000;

        // The modules outlive the page: which are built, and which wait to be redrawn, are kept across visits.
        private static readonly HashSet<IDashboardModule> built = new HashSet<IDashboardModule>();
        private static readonly Dictionary<IDashboardModule, bool> stale = new Dictionary<IDashboardModule, bool>();
        private static int themeVersion = -1;

        private readonly DashboardContext context;
        private readonly IList<IDashboardModule> modules;
        private readonly ShellFlows flows;
        // The compat timer (Compat/Threading.cs), not Avalonia's: Avalonia's stops for good after a Tick that throws.
        private readonly System.Windows.Threading.DispatcherTimer clock = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        private readonly System.Windows.Threading.DispatcherTimer brandTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(BrandEverySeconds) };
        private CancellationTokenSource branding = new CancellationTokenSource();
        // The bar that runs along while the amount of work isn't known; null while it doesn't.
        private CancellationTokenSource progressing;
        private bool shown;
        private bool preparing;
        private bool refreshing;
        private bool brandWaiting;
        private bool wallpaperWaiting;
        private bool wallpapersDecoding;
        private int shownWallpaper = -1;

        /// <summary>The kit's hub, for the debug server's ui commands.</summary>
        public Hub Hub { get; private set; }

        private readonly TranslateTransform progressSlide = new TranslateTransform();

        // Makes the kit's Hub with the sections, and puts the parts HubPage.axaml lays out in its slots.
        private void PlaceParts(List<HubSection> sections)
        {
            // The wallpapers are the page's to show: decoded in idle time, and changed with the theme.
            Hub = new Hub(sections, null)
            {
                PageBackground = DashTheme.PageBackground,
                HeaderBrush = DashTheme.SubText,
                SelectedHeaderBrush = DashTheme.Text,
            };
            digiexImage.Source = PageChrome.Asset("Digiex.png");
            progressFill.RenderTransform = progressSlide;
            parts.Children.Clear();
            Hub.Logo = logo;
            Hub.TopRight.Children.Add(topRight);
            Hub.Footer.Children.Clear();
            Hub.Footer.Children.Add(footer);
            Content = Hub;
        }

        /// <summary>How much of the Silverdash360 logo shows, 0 to 1: less while Digiex's is in.</summary>
        public double LogoShown { get { return silverdashLogo.Opacity; } }

        public HubPage(DashboardContext context, IList<IDashboardModule> modules, ShellFlows flows)
        {
            this.context = context;
            this.modules = modules;
            this.flows = flows;
            List<HubSection> sections = modules.Select(module => new HubSection
            {
                Id = module.Id,
                Header = module.Header,
                Build = section =>
                {
                    Log.Write("Hub: building {0}", module.Id);
                    Control view = Build(module);
                    section.Grid = module.Grid;
                    section.MoreGrids = module.MoreGrids;
                    return view;
                },
                Activate = module.Activate,
                // A section made on an earlier visit is shown at once.
                View = built.Contains(module) ? module.View : null,
                Grid = module.Grid,
                MoreGrids = module.MoreGrids,
            }).ToList();
            InitializeComponent();
            PlaceParts(sections);
            Hub.SectionShown += OnSectionShown;
            Hub.Headers.SizeChanged += delegate { FitHeaders(); };
            Hub.TopRight.SizeChanged += delegate { FitHeaders(); };
            // The hub gets its size after what's in it: when the two above have theirs at the first layout, the bar is
            // still 0 wide, and with the profile already there neither changes again.
            Hub.SizeChanged += delegate { FitHeaders(); };
            clock.Tick += delegate { ShowClock(); };
            brandTimer.Tick += delegate { SwapLogo(); };
            // The frame keeps the page when it's left (the app gives it the same page again), hidden: putting the
            // shelves back in the tree was most of B back to the hub. It's attached once, then shown and left.
            KeepWhenLeft = true;
            AttachedToVisualTree += delegate
            {
                if (!shown)
                {
                    OnShown();
                }
            };
            DetachedFromVisualTree += delegate
            {
                if (shown)
                {
                    OnHidden();
                }
            };
        }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            if (!shown)
            {
                OnShown();
                Hub.Returning();
            }
        }

        protected override void OnNavigatedFrom()
        {
            if (shown)
            {
                OnHidden();
                Hub.Leaving();
            }
        }

        private IDashboardModule Shown { get { return modules[Hub.Current]; } }

        private void OnShown()
        {
            shown = true;
            context.Status += OnStatus;
            context.Library.Changed += OnLibraryChanged;
            context.Library.Progress += OnLibraryProgress;
            context.Themes.Changed += OnThemeChanged;
            context.LegendChanged += OnLegendChanged;
            if (themeVersion != context.Themes.Version)
            {
                MarkAllStale();
            }
            ShowProgress(context.Library.CurrentProgress);
            ShowGamer();
            ShowClock();
            clock.Start();
            brandTimer.Start();
            flows.HomeShown();
            Prepare();
        }

        // The sections outlive the page, so let go of them for the next one.
        private void OnHidden()
        {
            shown = false;
            clock.Stop();
            brandTimer.Stop();
            branding.Cancel();
            StopProgressing();
            context.Status -= OnStatus;
            context.Library.Changed -= OnLibraryChanged;
            context.Library.Progress -= OnLibraryProgress;
            context.Themes.Changed -= OnThemeChanged;
            context.LegendChanged -= OnLegendChanged;
            flows.HomeHidden();
            Hub.ShowWallpaper(null, false);
            shownWallpaper = -1;
        }

        private void OnSectionShown(int index)
        {
            // The title named there was the section before's.
            status.Text = context.Library.IsLoading ? Strings.Get(ReadingContent) : "";
            ShowLegend();
            ShowWallpaper(false);
            RefreshShown();
        }

        // The section's view, made with what's there now if it's new.
        private static Control Build(IDashboardModule module)
        {
            Control view = module.View;
            if (built.Add(module))
            {
                stale[module] = false;
            }
            return view;
        }

        /// <summary>The status line's text, as shown (the debug server's ui.state).</summary>
        public string StatusText { get { return status.Text; } }

        private void OnStatus(object sender, StatusEventArgs e)
        {
            status.Text = e.Text ?? "";
        }

        private void OnLegendChanged(object sender, EventArgs e)
        {
            ShowLegend();
        }

        private void ShowLegend()
        {
            legend.Text = Strings.Format("Hub.Legend.Sections", Shown.Legend);
        }

        // The library may change off the UI thread.
        private void OnLibraryChanged(object sender, EventArgs e)
        {
            Core.Background.OnUi(() =>
            {
                foreach (IDashboardModule module in modules)
                {
                    stale[module] = true;
                }
                if (shown)
                {
                    ShowGamer();
                    Prepare();
                }
            });
        }

        private void OnLibraryProgress(object sender, LibraryProgressEventArgs e)
        {
            Core.Background.OnUi(() => ShowProgress(e.Progress));
        }

        // A bar of how far the library's read has got, or one that runs along while that isn't known.
        private void ShowProgress(LibraryProgress progress)
        {
            if (progress == null)
            {
                StopProgressing();
                progressPanel.IsVisible = false;
                status.IsVisible = true;
                if (status.Text == Strings.Get(ReadingContent))
                {
                    status.Text = "";
                }
                return;
            }
            progressPanel.IsVisible = true;
            status.IsVisible = false;
            progressText.Text = progress.Text;
            if (progress.Fraction.HasValue)
            {
                StopProgressing();
                progressSlide.X = 0;
                progressFill.Width = progressTrack.Width * Math.Max(0, Math.Min(1, progress.Fraction.Value));
                return;
            }
            // Already running along: only the text is new, such as another count, and the bar goes on from where it is.
            if (progressing != null)
            {
                return;
            }
            progressFill.Width = 60;
            // Where the animation starts, left of the track: between passes the bar is back at this value for a frame,
            // and at 0 it would show there and then start over.
            progressSlide.X = -60;
            progressing = new CancellationTokenSource();
            // Over and over (the kit's AnimationLoop: Avalonia's RunAsync refuses a looping animation).
            _ = new Animation
            {
                Duration = TimeSpan.FromMilliseconds(1200),
                Children =
                {
                    new KeyFrame { Cue = new Cue(0), Setters = { new Setter(TranslateTransform.XProperty, -60d) } },
                    new KeyFrame { Cue = new Cue(1), Setters = { new Setter(TranslateTransform.XProperty, progressTrack.Width) } },
                },
            }.RunLoopingAsync(progressFill, progressing.Token);
        }

        private void StopProgressing()
        {
            if (progressing != null)
            {
                progressing.Cancel();
                progressing = null;
            }
        }

        // The sections show the theme, settings by name, so they're redrawn.
        private void OnThemeChanged(object sender, EventArgs e)
        {
            Core.Background.OnUi(() =>
            {
                MarkAllStale();
                shownWallpaper = -1;
                if (shown)
                {
                    ShowWallpaper(false);
                    Prepare();
                }
            });
        }

        private void MarkAllStale()
        {
            themeVersion = context.Themes.Version;
            foreach (IDashboardModule module in modules)
            {
                stale[module] = true;
            }
        }

        private static bool IsStale(IDashboardModule module)
        {
            bool isStale;
            return stale.TryGetValue(module, out isStale) && isStale;
        }

        private static void RefreshIfStale(IDashboardModule module)
        {
            if (IsStale(module))
            {
                stale[module] = false;
                module.Refresh();
            }
        }

        /// <summary>
        /// Whether the hub shows its section, built from the library as read (the splash screen waits for it): not the
        /// empty view a section waits in, nor one waiting to be redrawn.
        /// </summary>
        public bool ShowsContent
        {
            get { return context.Library.IsLoaded && shown && !Hub.IsBuilding && !IsStale(Shown); }
        }

        private void Prepare()
        {
            if (!refreshing)
            {
                refreshing = true;
                Core.UiIdle.Run(() =>
                {
                    refreshing = false;
                    RefreshShown();
                    return false;
                }, Core.UiIdle.BackgroundQuietMs);
            }
            if (!preparing)
            {
                preparing = true;
                Core.UiIdle.Run(PrepareNext, PrepareQuietMs);
            }
        }

        private void RefreshShown()
        {
            if (shown && !Hub.IsBuilding && IsStale(Shown))
            {
                RefreshIfStale(Shown);
                Shown.Activate();
            }
        }

        // Builds or refreshes one section a step; false when all are ready. A section built is laid out out of sight,
        // so its tiles are made and their pictures read before it's first shown. Built once the library as saved is
        // shown; refreshed not while it's loading: the start is when memory is tightest, and they'd be refreshed again
        // when it's done.
        private bool PrepareNext()
        {
            // Not while pictures are waiting: the image service drops the oldest requests past a few dozen, and a
            // prepared section's tiles asking would push out those of the section shown. Nor while the splash screen
            // is up, which waits for the pictures asked for: those of the sections would keep it there.
            if (shown && (context.Images.Pending > 0 || Adk360.Platform.SplashScreen.IsHeld))
            {
                return true;
            }
            if (shown && context.Library.IsLoaded)
            {
                for (int i = 0; i < modules.Count; i++)
                {
                    IDashboardModule module = modules[i];
                    if (!built.Contains(module))
                    {
                        Hub.Prebuild(i);
                        return true;
                    }
                    if (context.Library.IsLoading)
                    {
                        continue;
                    }
                    if (IsStale(module) && i != Hub.Current)
                    {
                        RefreshIfStale(module);
                        return true;
                    }
                }
            }
            preparing = false;
            return false;
        }

        // Each section has a wallpaper of its own, as each blade had one in the console's first dashboard. One that
        // isn't decoded is decoded once the user stops moving, so the decode doesn't hold up the slide or the next press.
        private void ShowWallpaper(bool now)
        {
            ThemeService themes = context.Themes;
            if (themes.Current == null || themes.Current.Wallpapers.Count == 0)
            {
                Hub.ShowWallpaper(null, false);
                shownWallpaper = -1;
                // Without a wallpaper, a colour scheme can colour the section as a blade was; that too waits for the
                // user to stop.
                if (now)
                {
                    DashTheme.ShowSection(Shown.Id);
                }
                else
                {
                    ShowWallpaperLater();
                }
                return;
            }
            int index = ThemeService.WallpaperSlot(Shown.Id, Hub.Current, themes.Current.Wallpapers.Count);
            if (index == shownWallpaper)
            {
                return;
            }
            if (!now && !themes.IsDecoded(index))
            {
                ShowWallpaperLater();
                return;
            }
            Hub.ShowWallpaper(themes.Wallpaper(index), shownWallpaper >= 0);
            shownWallpaper = index;
            DecodeWallpapers();
        }

        private void ShowWallpaperLater()
        {
            if (wallpaperWaiting)
            {
                return;
            }
            wallpaperWaiting = true;
            Core.UiIdle.Run(() =>
            {
                wallpaperWaiting = false;
                if (shown)
                {
                    ShowWallpaper(true);
                }
                return false;
            }, WallpaperQuietMs);
        }

        // The theme's other wallpapers decoded while the user is quiet, one a frame, so moving to their sections shows
        // them at once.
        private void DecodeWallpapers()
        {
            if (wallpapersDecoding)
            {
                return;
            }
            wallpapersDecoding = true;
            Core.UiIdle.Run(() =>
            {
                bool more = shown && context.Themes.DecodeNext();
                wallpapersDecoding = more;
                return more;
            }, WallpaperQuietMs);
        }

        private void ShowGamer()
        {
            Gamer gamer = context.Library.Gamer;
            gamerPicture.Source = null;
            gamerInitials.Text = "";
            if (gamer == null)
            {
                gamertagText.Text = context.Library.IsLoaded ? Strings.Get("Hub.NotSignedIn") : "";
                gamerscoreText.Text = "";
                return;
            }
            gamertagText.Text = gamer.Gamertag;
#if SILVERDASH_PC
            // None on a PC: the name alone is in the middle.
            gamerscoreText.IsVisible = false;
#else
            gamerscoreText.Text = Strings.Format("Hub.Gamerscore", gamer.Gamerscore);
#endif
            gamerInitials.Text = DashTheme.Initials(gamer.Gamertag);
            context.Images.GamerPicture(gamer, source =>
            {
                gamerPicture.Source = source;
                gamerInitials.Text = source != null ? "" : DashTheme.Initials(gamer.Gamertag);
            });
        }

        private void ShowClock()
        {
            clockText.Text = Cultures.Time(DateTime.Now);
        }

        // Fades the Silverdash360 logo out and the Digiex one in, holds it, and fades back; once the user is quiet, so
        // the fade doesn't cost a scroll frames.
        private void SwapLogo()
        {
            if (brandWaiting)
            {
                return;
            }
            brandWaiting = true;
            Core.UiIdle.Run(() =>
            {
                brandWaiting = false;
                if (shown)
                {
                    branding.Cancel();
                    branding = new CancellationTokenSource();
                    BrandFade(silverdashLogo, 1, 0, branding.Token);
                    BrandFade(digiexLogo, 0, 1, branding.Token);
                }
                return false;
            }, BrandQuietMs);
        }

        private static void BrandFade(Animatable target, double from, double to, CancellationToken token)
        {
            double total = BrandFadeMs * 2 + BrandShownMs;
            new Animation
            {
                Duration = TimeSpan.FromMilliseconds(total),
                Children =
                {
                    new KeyFrame { Cue = new Cue(0), Setters = { new Setter(OpacityProperty, from) } },
                    new KeyFrame { Cue = new Cue(BrandFadeMs / total), Setters = { new Setter(OpacityProperty, to) } },
                    new KeyFrame { Cue = new Cue((BrandFadeMs + BrandShownMs) / total), Setters = { new Setter(OpacityProperty, to) } },
                    new KeyFrame { Cue = new Cue(1), Setters = { new Setter(OpacityProperty, from) } },
                },
            }.RunAsync(target, token);
        }

        // The sections' names in the room between the logo and the profile: closer together, then smaller, where a
        // language's are longer ("configuración", "aplicaciones"), so they don't run under it.
        private void FitHeaders()
        {
            StackPanel headers = Hub.Headers;
            Control bar = headers.Parent as Control;
            Control topBar = bar != null ? bar.Parent as Control : null;
            if (headers.Children.Count == 0 || topBar == null || topBar.Bounds.Width <= 0)
            {
                return;
            }
            Point? at = headers.TranslatePoint(new Point(0, 0), topBar);
            double room = topBar.Bounds.Width - Hub.TopRight.Bounds.Width - (at.HasValue ? at.Value.X : 0) - 24;
            double[][] steps = { new[] { 26.0, 30 }, new[] { 26.0, 20 }, new[] { 24.0, 18 }, new[] { 22.0, 14 }, new[] { 20.0, 12 },
                new[] { 18.0, 12 }, new[] { 17.0, 10 }, new[] { 16.0, 10 } };
            foreach (double[] step in steps)
            {
                // Each name as wide as its bold form, the selected one's (the hub sizes them so).
                Hub.HeaderFontSize = step[0];
                Hub.HeaderSpacing = step[1];
                if (Hub.MeasureHeaders() <= room)
                {
                    return;
                }
            }
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public HubPage()
        {
            InitializeComponent();
            // Each section made at once: the hub would build them when the dashboard is idle.
            Func<string, Func<Control>, HubSection> section = (header, view) =>
            {
                Control made = view();
                return new HubSection
                {
                    Id = header,
                    Header = Strings.Get(header),
                    View = made,
                    Build = built => made,
                    Grid = made as TileGrid ?? Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(made).OfType<TileGrid>().FirstOrDefault(),
                };
            };
            PlaceParts(new List<HubSection>
            {
                section("Hub.Section.Home", () => new HomeView()),
                section("Hub.Section.Games", () =>
                {
                    TileGrid games = new TileGrid { Lines = 2, TileWidth = 150, TileHeight = 205, Spacing = 16 };
                    DesignSamples.Covers(games, DesignSamples.Titles("Moon Base", "Night Racer", "Puzzle Pier", "Star Garden", "Starfall", "Tile Town"));
                    return games;
                }),
                section("Hub.Section.Apps", () =>
                {
                    TileGrid apps = new TileGrid { Direction = ScrollDirection.Vertical, Lines = 2, TileWidth = 566, TileHeight = 72, Spacing = 10 };
                    DesignSamples.Rows(apps, 52, "Files", "Stargazer", "Weather");
                    return apps;
                }),
                section("Hub.Section.Media", () =>
                {
                    MenuList media = new MenuList { TileHeight = 72 };
                    DesignSamples.Rows(media, 52, "Hdd1|" + Strings.Get("Media.Drive.Detail"), "Usb0|" + Strings.Get("Media.Drive.Detail"),
                                       Strings.Get("Media.Search") + "|" + Strings.Get("Media.Searching.Detail"));
                    return media;
                }),
                section("Hub.Section.Settings", () => new MenuList()),
                section("Hub.Section.Me", () => new ProfileView()),
            });
            gamertagText.Text = DesignSamples.Gamertag;
            gamerscoreText.Text = Strings.Format("Hub.Gamerscore", 12345);
            gamerInitials.Text = "SF";
            clockText.Text = "12:30";
            status.Text = "Starfall  ·  Hdd1";
            legend.Text = Strings.Format("Hub.Legend.Sections", Strings.Format("Home.Legend", Strings.Get("Home.Legend.OpenTray")));
        }
    }
}
