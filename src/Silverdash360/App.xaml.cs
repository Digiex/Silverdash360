using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Xbox.Controls;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Debugging;
using Silverdash360.Modules;
using Silverdash360.Services;
using Silverdash360.Services.Files;
using Silverdash360.Services.Ftp;
using Silverdash360.Services.Media;
using Silverlight360.Https;

namespace Silverdash360
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        /// <summary>The services and navigation the sections and pages share.</summary>
        public static DashboardContext Context { get; private set; }

        /// <summary>The hub's sections, kept for the whole run.</summary>
        public static IList<IDashboardModule> Modules { get; private set; }

        /// <summary>The frame the pages are shown in.</summary>
        public static XboxApplicationFrame Frame { get; private set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            LogFile.Start();
            Log.Write("Starting Silverdash360 {0}", SettingsModule.VersionDetail());
            // The language, before anything is shown, an update's install too.
            Languages.Start();
            if (StartPendingInstall())
            {
                return;
            }
            // Silverlight360.Https's heap, before its first request: the
            // dashboard's requests are small, and have peaked under 2 MB.
            try
            {
                HttpsClient.Start(16u << 20);
            }
            catch (Exception error)
            {
                Log.Write("Silverlight360.Https didn't start: {0}", error.Message);
            }
            StartDashboard(null);
        }

        private MarketplaceArtCache artCache;

        // In host when given, else as the root visual.
        private void StartDashboard(Panel host)
        {
            // The language, before anything is shown.
            Languages.Start();
            ProfileService profiles = new ProfileService();
            // The console's packages, and with the test library setting made-up
            // ones too (Services/TestLibrary.cs).
            IContentSource content = new TestLibrary(new XamContentSource());
            XboxFileSystem files = new XboxFileSystem();
            Library library = new Library(content, profiles, new LibraryCache(), new ExecutableScanner(files));
            artCache = new MarketplaceArtCache(library);
            MediaService media = new MediaService(files);
            media.Downloads = new DownloadedVideoSource(library, files, media.LocalServer);
            Context = new DashboardContext(library, profiles, new ImageService(content), new SystemService(),
                                           new FtpServer(files), media, new ThemeService(library));
            Context.CustomArt = new CustomArt(files);
            Context.Images.Custom = Context.CustomArt;
            Context.Ftp.Message += text => Background.OnUi(() => Context.ShowStatus(text));
            Context.Discs = new DiscService(files, media);
            Context.Discs.Start();
            Context.Updates = new UpdateService(files);
            Context.Updates.CleanUp();
            // A profile signing in or out, as from the Guide, is shown. The
            // frame keeps GamerServices going, which raises these.
            Microsoft.Xna.Framework.GamerServices.SignedInGamer.SignedIn +=
                delegate { Background.OnUi(Context.Library.ProfileChanged); };
            Microsoft.Xna.Framework.GamerServices.SignedInGamer.SignedOut +=
                delegate { Background.OnUi(Context.Library.ProfileChanged); };
            Modules = ModuleRegistry.CreateAll(Context);

            // XboxApplicationFrame also starts GamerServices and plays the
            // page transitions.
            XboxApplicationFrame frame = new XboxApplicationFrame();
            Frame = frame;
            Languages.UseFont(frame);
            Context.Navigate = uri =>
            {
                BackSelection.Opening(uri.OriginalString);
                frame.Navigate(uri);
            };
            frame.Source = new Uri("/Pages/HubPage.xaml", UriKind.Relative);
            frame.GamePadButtonDown += delegate(object s, GamePadButtonEventArgs args)
            {
                // B goes back. The hub is the first page and stays.
                if (args.Button == GamePadButton.B && frame.CanGoBack)
                {
                    frame.GoBack();
                    args.Handled = true;
                }
            };
            if (host != null)
            {
                host.Children.Clear();
                host.Children.Add(frame);
            }
            else
            {
                RootVisual = Shell(frame);
            }
            // The FTP server's user and password are settings, and it can
            // start with the dashboard; so can the debug server.
            Settings.Loaded += delegate
            {
                Context.Ftp.LoadSettings();
                if (Context.Ftp.AutoStart)
                {
                    BasicSettings.StartFtp(Context);
                }
                DebugServer.Apply(Context);
            };
            TimeSync.WatchSettings();
            Settings.Load();
            Context.Library.Refresh();
#if DEBUG_SERVER
            Heartbeat.Start();
#endif
        }

        // How long the splash screen fades, and the most it waits for the hub.
        private const int SplashFadeMs = 700;
        private const int SplashMostMs = 10000;

        // The frame on the pages' background, with the splash screen over it
        // until the hub shows its section, laid out from the library as read:
        // before that the frame is empty (on the runtime's white, at first),
        // then the hub with no content.
        private static Grid Shell(XboxApplicationFrame frame)
        {
            Grid shell = new Grid { Background = (Brush)Current.Resources["PageBackground"] };
            shell.Children.Add(frame);
            Image splash = new Image { Stretch = Stretch.UniformToFill, IsHitTestVisible = false };
            // The console's splash screen as the dashboard draws it: what
            // Silverlight draws reaches the TV in video levels, so it's the
            // picture stretched to look the same (tools/splash_levels.py),
            // beside default.xex. Decoded now, as a picture given by its
            // address is read later, after the frame is up.
            try
            {
                System.Windows.Resources.StreamResourceInfo info = GetResourceStream(
                    new Uri("SplashScreenShell.png", UriKind.Relative));
                System.Windows.Media.Imaging.BitmapImage picture = new System.Windows.Media.Imaging.BitmapImage();
                picture.SetSource(info.Stream);
                splash.Source = picture;
            }
            catch (Exception e)
            {
                Log.Write("The splash screen's picture wasn't read: {0}", e.Message);
            }
            shell.Children.Add(splash);
            int start = Environment.TickCount;
            int readyFrames = 0;
            EventHandler rendering = null;
            rendering = delegate
            {
                // Checked each frame: three after the hub is ready, so it's
                // drawn under the splash, then the splash fades.
                Silverdash360.Pages.HubPage hub = frame.Content as Silverdash360.Pages.HubPage;
                // The hub once it shows its section with its pictures; another page (the
                // welcome screen, at a first start) as soon as it's there.
                bool ready = hub != null ? hub.ShowsContent && Context.Images.Pending == 0 : frame.Content != null;
                readyFrames = ready ? readyFrames + 1 : 0;
                if (readyFrames < 3 && Environment.TickCount - start < SplashMostMs)
                {
                    return;
                }
                System.Windows.Media.CompositionTarget.Rendering -= rendering;
                Log.Write("Splash screen off {0} ms after the shell{1}", Environment.TickCount - start, ready ? "" : ", the hub not ready");
                System.Windows.Media.Animation.DoubleAnimation fade = new System.Windows.Media.Animation.DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(SplashFadeMs),
                    EasingFunction = new System.Windows.Media.Animation.QuadraticEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseInOut },
                };
                System.Windows.Media.Animation.Storyboard.SetTarget(fade, splash);
                System.Windows.Media.Animation.Storyboard.SetTargetProperty(fade, new PropertyPath("Opacity"));
                System.Windows.Media.Animation.Storyboard story = new System.Windows.Media.Animation.Storyboard();
                story.Children.Add(fade);
                story.Completed += delegate { shell.Children.Remove(splash); };
                story.Begin();
            };
            System.Windows.Media.CompositionTarget.Rendering += rendering;
            return shell;
        }

        // A build tools/deploy.py staged: copies it into the app's folder and
        // starts it from there. On a failure the dashboard starts here, so
        // the debug server can tell what went wrong.
        private bool StartPendingInstall()
        {
            SelfInstall.Plan plan;
            try
            {
                plan = SelfInstall.Pending();
            }
            catch (Exception e)
            {
                Log.Write("Install marker unreadable: {0}", e.Message);
                return false;
            }
            if (plan == null)
            {
                SelfInstall.ClearStarted();
                return false;
            }
            // The root visual can be set only once: a panel the dashboard can
            // go into if the install fails.
            Grid root = new Grid { Background = new SolidColorBrush(Colors.Black) };
            TextBlock status = Theme.TextBlock(Strings.Get("App.InstallingUpdate"), 28, Theme.Text);
            status.HorizontalAlignment = HorizontalAlignment.Center;
            status.VerticalAlignment = VerticalAlignment.Center;
            root.Children.Add(status);
            RootVisual = root;
            new Thread(delegate()
            {
                string error = SelfInstall.Run(plan, text => Background.OnUi(() => status.Text = text));
                Background.OnUi(delegate
                {
                    StartDashboard(root);
                    Context.ShowStatus(Strings.Format("App.UpdateFailed", error));
                });
            }) { IsBackground = true, Name = "Install" }.Start();
            return true;
        }

        private void Application_UnhandledException(object sender, ApplicationUnhandledExceptionEventArgs e)
        {
            // A dashboard keeps running: log it and show it in the footer.
            Log.Write("Unhandled: {0}", e.ExceptionObject);
            e.Handled = true;
            if (Context != null)
            {
                Context.ShowStatus(Strings.Format("App.SomethingWentWrong", e.ExceptionObject.Message));
            }
        }
    }
}
