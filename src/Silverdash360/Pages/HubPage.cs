// The hub on Avalonia: the kit's Hub (Adk360.Controls.Hub, ported from HubPage.xaml.cs's moving parts), its sections
// the dashboard's modules, and here what HubPage.xaml.cs has around them: the profile and clock at the top right, the
// logo that turns into Digiex's now and then, the status line, the library's progress bar and the section's legend
// along the bottom, the theme's wallpapers (decoded while the user is quiet), sections redrawn when the library or the
// theme changes, sections built ahead while the user is quiet, and the welcome, update and display-trial checks.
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
using DashTheme = Silverdash360.Controls.Theme;

namespace Silverdash360.Pages
{
    public sealed class HubPage : AppPage
    {
        public const string Address = "/Pages/HubPage.xaml";

        // A section is built out of sight, or redrawn, this long after the last move: it holds the UI thread a while.
        private const int PrepareQuietMs = 1500;
        // A wallpaper's decode waits this long after the last move, past the slide and a quick run of LB and RB.
        private const int WallpaperQuietMs = 400;
        // A Release build looks for an update once a start, when the user has left the controller alone this long.
        private const int UpdateCheckQuietMs = 3000;
        // Every so often the logo turns into Digiex's for a few seconds, once the user is quiet.
        private const int BrandEverySeconds = 30;
        private const int BrandFadeMs = 600;
        private const int BrandShownMs = 10000;
        private const int BrandQuietMs = 1000;

        // The modules outlive the page: which are built, and which wait to be redrawn, are kept across visits.
        private static readonly HashSet<IDashboardModule> built = new HashSet<IDashboardModule>();
        private static readonly Dictionary<IDashboardModule, bool> stale = new Dictionary<IDashboardModule, bool>();
        private static int themeVersion = -1;
        private static bool updateChecked;
        private static bool trialChecked;

        private readonly DashboardContext context;
        private readonly IList<IDashboardModule> modules;
        private readonly TextBlock status;
        private readonly Grid progressPanel = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        private readonly Grid progressTrack = new Grid { Width = 240, Height = 6, VerticalAlignment = VerticalAlignment.Center, ClipToBounds = true };
        private readonly Rectangle progressFill = new Rectangle { HorizontalAlignment = HorizontalAlignment.Left, Width = 0 };
        private readonly TranslateTransform progressSlide = new TranslateTransform();
        private readonly TextBlock progressText;
        private readonly ButtonLegend legend = new ButtonLegend { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
        private readonly TextBlock gamertagText;
        private readonly TextBlock gamerscoreText;
        private readonly TextBlock gamerInitials;
        private readonly Image gamerPicture = new Image { Stretch = Stretch.UniformToFill };
        private readonly TextBlock clockText;
        private readonly StackPanel silverdashLogo;
        private readonly StackPanel digiexLogo;
        private readonly DispatcherTimer clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        private readonly DispatcherTimer brandTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(BrandEverySeconds) };
        private CancellationTokenSource branding = new CancellationTokenSource();
        private CancellationTokenSource progressing = new CancellationTokenSource();
        private bool shown;
        private bool preparing;
        private bool refreshing;
        private bool brandWaiting;
        private bool wallpaperWaiting;
        private bool wallpapersDecoding;
        private int shownWallpaper = -1;

        /// <summary>The kit's hub, for the debug server's ui commands.</summary>
        public Hub Hub { get; private set; }

        /// <summary>How much of the Silverdash360 logo shows, 0 to 1: less while Digiex's is in.</summary>
        public double LogoShown { get { return silverdashLogo.Opacity; } }

        public HubPage(DashboardContext context, IList<IDashboardModule> modules)
        {
            this.context = context;
            this.modules = modules;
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
            // The wallpapers are the page's to show: decoded in idle time, and changed with the theme.
            Hub = new Hub(sections, null)
            {
                PageBackground = DashTheme.PageBackground,
                HeaderBrush = DashTheme.SubText,
                SelectedHeaderBrush = DashTheme.Text,
            };

            // The logo, which turns into Digiex's now and then; Digiex's on a canvas, so its width doesn't move the
            // sections' names.
            silverdashLogo = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    new Adk360.Controls.TextLabel { Text = "silverdash", FontSize = 30, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.FromRgb(0xC8, 0xCC, 0xD2)) },
                    new Adk360.Controls.TextLabel { Text = "360", FontSize = 30, FontWeight = FontWeight.Bold, Foreground = DashTheme.Accent },
                },
            };
            digiexLogo = new StackPanel { Orientation = Orientation.Horizontal, Height = 44, Opacity = 0 };
            Avalonia.Media.Imaging.Bitmap digiex = PageChrome.Asset("Digiex.png");
            if (digiex != null)
            {
                digiexLogo.Children.Add(new Image { Source = digiex, Height = 44, Stretch = Stretch.Uniform });
            }
            TextBlock domain = DashTheme.TextBlock("digiex.net", 20, DashTheme.Accent);
            domain.VerticalAlignment = VerticalAlignment.Center;
            domain.Margin = new Thickness(10, 0, 0, 0);
            digiexLogo.Children.Add(domain);
            Hub.Logo = new Grid
            {
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    silverdashLogo,
                    new Canvas { Width = 0, Height = 44, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Children = { digiexLogo } },
                },
            };

            // The profile and the clock.
            gamertagText = DashTheme.TextBlock("", 20, DashTheme.Text);
            gamertagText.HorizontalAlignment = HorizontalAlignment.Right;
            gamerscoreText = DashTheme.TextBlock("", 16, DashTheme.SubText);
            gamerscoreText.HorizontalAlignment = HorizontalAlignment.Right;
            gamerInitials = DashTheme.TextBlock("", 20, DashTheme.Text);
            gamerInitials.HorizontalAlignment = HorizontalAlignment.Center;
            gamerInitials.VerticalAlignment = VerticalAlignment.Center;
            clockText = DashTheme.TextBlock("", 24, DashTheme.Text);
            clockText.VerticalAlignment = VerticalAlignment.Center;
            clockText.Margin = new Thickness(22, 0, 0, 0);
            Hub.TopRight.Children.Add(new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Children =
                {
                    new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0), Children = { gamertagText, gamerscoreText } },
                    new Grid { Width = 48, Height = 48, Background = DashTheme.Panel, Children = { gamerInitials, gamerPicture } },
                    clockText,
                },
            });

            // The status line, the library's progress while it's read, and the section's legend.
            status = DashTheme.TextBlock("", 18, DashTheme.SubText);
            status.VerticalAlignment = VerticalAlignment.Center;
            status.TextTrimming = TextTrimming.CharacterEllipsis;
            progressFill.Fill = DashTheme.Accent;
            progressFill.RenderTransform = progressSlide;
            progressTrack.Background = DashTheme.Panel;
            progressTrack.Children.Add(progressFill);
            progressText = DashTheme.TextBlock("", 18, DashTheme.SubText);
            progressText.Margin = new Thickness(14, 0, 0, 0);
            progressText.VerticalAlignment = VerticalAlignment.Center;
            progressText.TextTrimming = TextTrimming.CharacterEllipsis;
            Grid.SetColumn(progressText, 1);
            progressPanel.Children.Add(progressTrack);
            progressPanel.Children.Add(progressText);
            // Silverlight kept 420 px on the right for the legend; the legend here is wider, so the status and the
            // progress get a column of their own, left of it, and trim to fit.
            Grid footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            Panel left = new Panel { Margin = new Thickness(0, 0, 32, 0), Children = { status, progressPanel } };
            Grid.SetColumn(legend, 1);
            footer.Children.Add(left);
            footer.Children.Add(legend);
            Hub.Footer.Children.Clear();
            Hub.Footer.Children.Add(footer);

            Content = Hub;
            Hub.SectionShown += OnSectionShown;
            Hub.Headers.SizeChanged += delegate { FitHeaders(); };
            Hub.TopRight.SizeChanged += delegate { FitHeaders(); };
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
            Settings.Loaded += OnSettingsLoaded;
            if (themeVersion != context.Themes.Version)
            {
                MarkAllStale();
            }
            ShowProgress(context.Library.CurrentProgress);
            ShowGamer();
            ShowClock();
            clock.Start();
            brandTimer.Start();
            OfferWelcome();
            CheckDisplayTrial();
            CheckForUpdate();
            if (context.Updates.Offered != null)
            {
                OfferUpdate();
            }
            Prepare();
        }

        // The sections outlive the page, so let go of them for the next one.
        private void OnHidden()
        {
            shown = false;
            clock.Stop();
            brandTimer.Stop();
            branding.Cancel();
            progressing.Cancel();
            context.Status -= OnStatus;
            context.Library.Changed -= OnLibraryChanged;
            context.Library.Progress -= OnLibraryProgress;
            context.Themes.Changed -= OnThemeChanged;
            context.LegendChanged -= OnLegendChanged;
            Settings.Loaded -= OnSettingsLoaded;
            Hub.ShowWallpaper(null, false);
            shownWallpaper = -1;
        }

        private void OnSectionShown(int index)
        {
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
            progressing.Cancel();
            if (progress == null)
            {
                progressPanel.IsVisible = false;
                status.IsVisible = true;
                return;
            }
            progressPanel.IsVisible = true;
            status.IsVisible = false;
            progressText.Text = progress.Text;
            if (progress.Fraction.HasValue)
            {
                progressSlide.X = 0;
                progressFill.Width = progressTrack.Width * Math.Max(0, Math.Min(1, progress.Fraction.Value));
                return;
            }
            progressFill.Width = 60;
            progressing = new CancellationTokenSource();
            new Animation
            {
                Duration = TimeSpan.FromMilliseconds(1200),
                IterationCount = IterationCount.Infinite,
                Children =
                {
                    new KeyFrame { Cue = new Cue(0), Setters = { new Setter(TranslateTransform.XProperty, -60d) } },
                    new KeyFrame { Cue = new Cue(1), Setters = { new Setter(TranslateTransform.XProperty, progressTrack.Width) } },
                },
            }.RunAsync(progressFill, progressing.Token);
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
            // prepared section's tiles asking would push out those of the section shown.
            if (shown && context.Images.Pending > 0)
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

        private void CheckForUpdate()
        {
#if !DEBUG_SERVER
            if (updateChecked || BuildInfo.Changed)
            {
                return;
            }
            updateChecked = true;
            Core.UiIdle.Run(() =>
            {
                context.Updates.Check(UpdateService.Current, false, delegate(UpdateService.Release release, string why)
                {
                    if (release != null)
                    {
                        context.Updates.Offered = release;
                        OfferUpdate();
                    }
                });
                return false;
            }, UpdateCheckQuietMs);
#endif
        }

        // Started again from System settings, Silverdash360 goes back to the page it was on, from the Settings section,
        // so B comes back the way it went. A display setting it was started again in is asked about at once, before
        // anything else: it's put back unless kept within seconds.
        private void CheckDisplayTrial()
        {
            if (trialChecked)
            {
                return;
            }
            trialChecked = true;
            bool pending = false;
            Core.Background.Run(() =>
            {
                string page = ConsoleSettings.TakeReturn();
                ConsoleSettings.Trial trial = ConsoleSettings.PendingTrial();
                pending = trial != null;
                return page ?? (pending ? trial.Setting.Group : null);
            }, delegate(string page, Exception error)
            {
                if (error != null)
                {
                    Log.Write("A display setting on trial can't be read: {0}", error.Message);
                }
                else if (page != null)
                {
                    for (int i = 0; i < modules.Count; i++)
                    {
                        if (modules[i] is SettingsModule && i != Hub.Current)
                        {
                            Hub.ShowSection(i);
                        }
                    }
                    SystemSettingsPage.ResumeAt(page, pending);
                    context.OpenSystemSettings();
                }
            });
        }

        private void OnSettingsLoaded(object sender, EventArgs e)
        {
            Core.Background.OnUi(OfferWelcome);
        }

        // On a new install, or after an update that added basic settings, the welcome screen opens once the settings
        // are read; an update found meanwhile waits for it.
        private void OfferWelcome()
        {
            Core.UiIdle.Run(() =>
            {
                if (shown && BasicSettings.WelcomeDue(context))
                {
                    context.OpenWelcome();
                }
                return false;
            }, Core.UiIdle.QuietMs);
        }

        // Shows the update found once the user is quiet on the hub; on another page, the hub shows it when it's back.
        private void OfferUpdate()
        {
            Core.UiIdle.Run(() =>
            {
                if (shown && context.Updates.Offered != null && !BasicSettings.WelcomeDue(context))
                {
                    context.OpenUpdate();
                }
                return false;
            }, Core.UiIdle.QuietMs);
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
            gamerscoreText.Text = Strings.Format("Hub.Gamerscore", gamer.Gamerscore);
            gamerInitials.Text = DashTheme.Initials(gamer.Gamertag);
            context.Images.GamerPicture(gamer, source =>
            {
                gamerPicture.Source = source;
                gamerInitials.Text = source != null ? "" : DashTheme.Initials(gamer.Gamertag);
            });
        }

        private void ShowClock()
        {
            // The console's time zone: .NET's local time is UTC on the console.
            clockText.Text = ConsoleSettings.LocalNow().ToString("t");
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
            double[][] steps = { new[] { 26.0, 30 }, new[] { 26.0, 20 }, new[] { 24.0, 18 }, new[] { 22.0, 14 }, new[] { 20.0, 12 } };
            foreach (double[] step in steps)
            {
                double width = 0;
                foreach (TextBlock header in headers.Children.OfType<TextBlock>())
                {
                    header.FontSize = step[0];
                    header.Margin = new Thickness(0, 0, step[1], 0);
                    header.Measure(Size.Infinity);
                    width += header.DesiredSize.Width + step[1];
                }
                if (width <= room)
                {
                    return;
                }
            }
        }
    }
}
