// Silverdash360 on Avalonia: the dashboard's services, its shell (Shells\: the hub, as the "Shell" setting has it) and
// the pages every shell opens, in the kit's AppFrame, the shell's home first. With --native-check, or a file named
// native-check beside default.xex (as a devkit run can't pass arguments), NativeCheck.cs instead.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Platform;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Pages;
using Silverdash360.Services;
using Silverdash360.Services.Files;
using Silverdash360.Services.Ftp;
using Silverdash360.Services.Media;
using Silverdash360.Shells;
using Silverdash360.Lists;

namespace Silverdash360;

public class App : Application
{
    public override void Initialize()
    {
        XboxApp.Mark("App.Initialize");
        // Silverdash draws its own controls: the ADK's theme templates the window and the content controls it uses,
        // where SimpleTheme made all of Avalonia's (half a second of the start).
        Styles.Add(new XboxTheme());
        XboxApp.Mark("theme added");
    }
}

public static partial class Program
{
#if !SILVERDASH_PC
    public static int Main(string[] args)
    {
        XboxApp.Mark("Main entered");
        Log.Sink = line => Console.WriteLine("log: " + line);
        if (XboxApp.StartTrace)
        {
            // A traced start (app.txt's env:XSDK_START_TRACE=1): the first half minute's log lines are marks too, on the
            // start's clock and with its counters, since the log's own times are the wall clock's, which a time sync moves.
            long until = Environment.TickCount64 + 30000;
            Log.Sink = line =>
            {
                Console.WriteLine("log: " + line);
                if (Environment.TickCount64 < until)
                {
                    XboxApp.Mark("log, " + line.Substring(Math.Min(13, line.Length), Math.Min(48, Math.Max(0, line.Length - 13))).Replace(" at ", " @ "));
                }
            };
        }
        // Data\Logs\silverdash.log too, and the run before's as silverdash.log.last, so a crashed run's log outlasts
        // the restart, as in 0.5.0.
        LogFile.Start();
        Dashboard.Trace("log file started");
        // A dashboard isn't left by holding BACK and START (the kit's exit chord): on the shelves they're shelf options and
        // details, and 0.5.0 had no such chord.
        XboxApp.ExitOnBackAndStart = false;
        // Exceptions on other threads and unobserved tasks', logged (Core/Crashes.cs); the UI thread's in Dashboard.Start.
        Crashes.Watch();
        Dashboard.Trace("crashes watched");
        // A build tools/deploy.py staged copies itself into the dashboard's folder and starts from there.
        InstallStaged();
        Dashboard.Trace("staged build looked for");
        // An update cut short while its files were swapped is finished, or undone, before more of them are loaded
        // (one look for its journal when there's none). What this run has loaded is of both versions then, so the
        // dashboard starts again.
        try
        {
            var updates = new Silverdash360.Services.UpdateService(new Silverdash360.Services.Files.XboxFileSystem());
            if (updates.Recover())
            {
                Silverdash360.Services.SystemService.RestartDashboard();
            }
            // A job of the kit's updater that was cut short or failed: gone on with, or undone, by another run.
            else if (updates.AtStart())
            {
                return 0;
            }
        }
        catch (Exception e)
        {
            Log.Write("Update: the one cut short wasn't looked at: {0}", e.Message);
        }
        Dashboard.Trace("update journal looked for");
        // The display mode Silverdash360 set, before the display opens: the kernel forgets it at a start.
        Silverdash360.Services.DisplayModes.Restore();
        Dashboard.Trace("display mode restored");
        // The language first: it orders the fonts.
        Languages.Start();
        Dashboard.Trace("language set");
        bool nativeCheck = args.Contains("--native-check") || System.IO.File.Exists("native-check");
        if (!nativeCheck)
        {
            // Until the first page shows its content (Dashboard.DismissSplashWhenReady), then faded out, as 0.5.0 did.
            SplashScreen.FadeOutMs = 700;
            SplashScreen.Hold(Dashboard.SplashSeconds);
        }
        // The kit sets a wrong clock by itself, from Run on: not before the user's setting for it is read (TimeSync).
        ConsoleClock.SetsItself = false;
        return XboxApp.Run<App>(nativeCheck ? NativeCheck.View : Dashboard.Start, UseFonts);
    }
#endif

    // Silverdash's fonts (tools/avalonia_fonts.py), in Fonts\ beside default.xex, in place of the kit's Inter: Noto Sans
    // for Latin, Greek and Cyrillic, and the Noto Sans CJK fonts for Chinese (Simplified and Traditional), Japanese and Korean, the console language's
    // first, as each draws the characters they share the way its own language writes them. The CJK fonts are read when a
    // text first needs one, or in the background at the start in a language that does.
    static void UseFonts(AppBuilder builder)
    {
        // The shown language's shapes first where it's Chinese, Japanese or Korean; else the console's, as the names of
        // its games and files are likely in its language.
        string shapes = IsCjk(Strings.Language) || !IsCjk(Languages.ConsoleLanguage) ? Strings.Language : Languages.ConsoleLanguage;
        string[] cjk = shapes switch
        {
            "ja" => new[] { "Noto Sans JP", "Noto Sans SC", "Noto Sans TC", "Noto Sans KR" },
            "ko" => new[] { "Noto Sans KR", "Noto Sans SC", "Noto Sans TC", "Noto Sans JP" },
            "zh-hant" => new[] { "Noto Sans TC", "Noto Sans SC", "Noto Sans JP", "Noto Sans KR" },
            _ => new[] { "Noto Sans SC", "Noto Sans TC", "Noto Sans JP", "Noto Sans KR" },
        };
        var later = new Dictionary<string, string>
        {
            ["Noto Sans SC"] = "NotoSansSC-Avalonia.ttf",
            ["Noto Sans TC"] = "NotoSansTC-Avalonia.ttf",
            ["Noto Sans JP"] = "NotoSansJP-Avalonia.ttf",
            ["Noto Sans KR"] = "NotoSansKR-Avalonia.ttf",
        };
        later[SymbolsFont] = "NotoSansSymbols-Avalonia.ttf";
        // The symbols' small font before the CJK ones, so that a star in a name doesn't have one of those read.
        AppFonts.Use(builder, "Silverdash360", "Fonts", "Noto Sans", cjk.Prepend(SymbolsFont).ToArray(), later);
        if (IsCjk(shapes))
        {
            // Read in the background now: the first text in it would otherwise wait for it on the UI thread.
            AppFonts.Preload(cjk[0]);
        }
    }

    const string SymbolsFont = "Noto Sans JP Symbols";

    static bool IsCjk(string language)
    {
        return language != null && (language.StartsWith("zh") || language == "ja" || language == "ko");
    }

#if !SILVERDASH_PC
    // Before anything is drawn: the splash stays up while the files are copied. Where the install fails the dashboard
    // starts here, in the staging folder, so that its debug server can say why (app.location's installError).
    static void InstallStaged()
    {
        try
        {
            Silverdash360.Debugging.SelfInstall.Plan plan = Silverdash360.Debugging.SelfInstall.Pending();
            if (plan == null)
            {
                Silverdash360.Debugging.SelfInstall.ClearStarted();
                return;
            }
            Silverdash360.Debugging.SelfInstall.Run(plan, text => { });
        }
        catch (Exception e)
        {
            Log.Write("Install marker unreadable: {0}", e.Message);
        }
    }
#endif
}

/// <summary>The dashboard's services and pages.</summary>
public static class Dashboard
{
    public static DashboardContext Context { get; private set; }
    public static IDashboardShell Shell { get; private set; }
    public static AppFrame Frame { get; private set; }

    public static Control Start()
    {
        XboxApp.Mark("Dashboard.Start");
        // The console's box after an error that ended Silverdash360, in its language: {2} is the exit code, {3} the log.
        string exit = Strings.Get("Crash.ExitCode").Replace("{1}", "{3}").Replace("{0}", "{2}");
        XboxApp.CrashText = new CrashText
        {
            AppName = "Silverdash360",
            Title = Strings.Get("Crash.Title"),
            Exception = "{0}\n{1}\n" + exit,
            LastExit = Strings.Get("Crash.LastTime") + "\n{1}\n" + exit,
        };
        // On the debug channel too, whose timestamps time a launch (Xbox360ADK docs/console-runs.md, "Startup").
        // With the splash held that frame is the splash's alone, drawn while the home is built: the home's own frames
        // come with the line DismissSplashWhenReady writes.
        XboxApp.FirstPresented += () => Log.Write("Startup: the first frame presented{0} ({1} collections, {2} of the whole heap)", SplashScreen.IsHeld ? ", the splash's" : "", GC.CollectionCount(0), GC.CollectionCount(GC.MaxGeneration));
        Languages.Start();
        ProfileService profiles = new ProfileService();
        // The console's packages, and with the test library setting made-up ones too (Services/TestLibrary.cs).
        IContentSource content = new TestLibrary(new XamContentSource());
        XboxFileSystem files = new XboxFileSystem();
        Library library = new Library(content, profiles, new LibraryCache(), new ExecutableScanner(files));
        // The Marketplace's images for every title, kept in Data\Art in the background after each refresh, for offline use.
        ArtCache = new MarketplaceArtCache(library);
        MediaService media = new MediaService(files);
        // Videos downloaded from Xbox Live, listed first under Media as in the Silverlight build.
        media.Downloads = new DownloadedVideoSource(library, files, media.LocalServer);
        Context =new DashboardContext(library, profiles, new ImageService(content), new SystemService(),
                                       new FtpServer(files), media, new ThemeService(library));
        // An exception on the UI thread is logged and shown in the footer, and the dashboard keeps running.
        Crashes.WatchUiThread(Context);
        Context.CustomArt = new CustomArt(files);
        Context.Images.Custom = Context.CustomArt;
        Context.Images.Files = files;
#if !SILVERDASH_PC
        // Aurora's art, where it's on a drive: looked for as the first picture is asked for, and again after each
        // refresh, as drives come and go.
        AuroraArt aurora = new AuroraArt(files);
        Context.Images.Aurora = aurora;
        aurora.LookAhead();
        aurora.Changed += () => Dispatcher.UIThread.Post(() => Context.Images.Clear());
        library.Progress += delegate
        {
            if (library.IsLoaded && !library.IsLoading && library.CurrentProgress == null)
            {
                Background.Run(aurora.Refresh, delegate(bool changed, Exception error)
                {
                    if (changed)
                    {
                        Context.Images.Clear();
                    }
                });
            }
        };
#endif
        Context.Discs = new DiscService(files, media);
        Context.Discs.Start();
#if !SILVERDASH_PC
        Context.Installs = new Silverdash360.Services.Install.DiscInstaller(files);
#endif
        Context.Updates = new UpdateService(files);
#if !SILVERDASH_PC
        // What the last update left (.old and .new files) and files a newer release replaced under another name.
        Context.Updates.CleanUp();
#endif
#if !SILVERDASH_PC
        // A profile signing in or out, as from the Guide, is shown, as 0.5.0 did (XNA's SignedIn and SignedOut).
        Guide.SigninChanged += ShowProfileChange;
#endif
        // The store (Services/Store): plugins it installed or removed last time are put in place before they're read.
        Context.Store = new Silverdash360.Services.Store.StoreService(files);
        Context.Store.Installer.ApplyPending();
#if !SILVERDASH_PC
        // A launch.ini whose writing was cut short (the console turned off between its two renames) is put right
        // now, not when the settings page is next opened: DashLaunch reads it at the next start.
        Background.Run(() => { new Silverdash360.Services.DashLaunch.DashLaunchConfig(files).RecoverAll(); return true; },
                       delegate(bool done, Exception e) { if (e != null) { Log.Write("DashLaunch: files not checked: {0}", e.Message); } });
#endif
        // The plugins (PLUGINS.md): their plugin.json read before the shelves (a plugin may declare one), their
        // assemblies loaded before the shell, and started once the first frame is up.
        Silverdash360.Plugins.PluginRegistry.Discover(Context);
        Context.Shelves = Shelves.Create(Context);
#if !SILVERDASH_PC
        // Their native images, and the shell's: the dashboard starts again here when there are new ones to compile.
        PluginImages.Prepare(ShellRegistry.ImagesWanted().Concat(Silverdash360.Plugins.PluginRegistry.ImagesWanted()));
        PluginImages.Prune(ShellRegistry.Ids.Concat(Silverdash360.Plugins.PluginRegistry.AssemblyNames()).ToList());
#endif
        Silverdash360.Plugins.PluginRegistry.LoadAssemblies();
        // Once the first page is on screen: after the held splash, whose own first frame comes while the page is built.
        Action startPlugins = () => Dispatcher.UIThread.Post(Silverdash360.Plugins.PluginRegistry.StartAll, DispatcherPriority.Background);
        if (SplashScreen.IsHeld)
        {
            SplashScreen.Dismissed += startPlugins;
        }
        else
        {
            XboxApp.FirstPresented += startPlugins;
        }
        Shell = ShellRegistry.Create(Context);
        XboxApp.Mark("services and modules made");
        library.Changed += delegate { Dispatcher.UIThread.Post(() => Shell.Refresh()); };

        Frame = new AppFrame();
        Remote.Attach(Frame, () => Shell.HomeAddress);
        RegisterShell();
        Context.Navigate = uri =>
        {
            string address = uri.OriginalString;
            if (Frame.Has(address))
            {
                Frame.Navigate(address);
            }
            else
            {
                Log.Write("Not on Avalonia yet: {0}", address);
                Context.ShowStatus("Not on Avalonia yet: " + address);
            }
        };
        ShowHome();
        // Where plugins are loaded while Silverdash runs (a PC): a plugin with a shelf of its own came or went, or one
        // whose page is shown is being taken off.
        Silverdash360.Plugins.PluginRegistry.ShelvesChanged += delegate { RemakeShell(); };
        Silverdash360.Plugins.PluginRegistry.Leaving = LeavePlugin;
#if SILVERDASH_PC
        Silverdash360.Services.PluginWatcher.Start(RemakeShell);
#endif
        XboxApp.Mark("hub made");
        if (ShellRegistry.Problem != null)
        {
            // Where it can be read: not under the held splash.
            Action showProblem = () => Dispatcher.UIThread.Post(() => Context.ShowStatus(ShellRegistry.ProblemText));
            if (SplashScreen.IsHeld)
            {
                SplashScreen.Dismissed += showProblem;
            }
            else
            {
                XboxApp.FirstPresented += showProblem;
            }
        }
        DismissSplashWhenReady();
        // Every 5 s in the log while the debug server runs: frames run and presented, as a check that the loop goes on.
        double nextBeat = XboxApp.Now + 5000;
        XboxApp.Frame += () =>
        {
            if (XboxApp.Now < nextBeat)
            {
                return;
            }
            nextBeat = XboxApp.Now + 5000;
            if (Silverdash360.Debugging.DebugServer.Current == null)
            {
                return;
            }
            Console.WriteLine("heartbeat: {0} frames, {1} presented", XboxApp.Frames, XboxApp.Presented);
        };
#if !SILVERDASH_PC
        TimeSync.WatchSettings();
#endif
        // FTP's user, password and start, and the debug server's setting, once settings are read (Settings.Load reads
        // them in the background), as 0.5.0 did.
        Settings.Loaded += ApplyLoadedSettings;
        Context.Ftp.Message += ShowFtpMessage;
        Settings.Load();
        // A file named debug-server beside default.xex turns the debug server on for this run, as a devkit run can't
        // pass arguments; at once, so a test can reach it before the settings are read.
#if SILVERDASH_PC
        if (PcOptions.DebugServer)
#else
        if (System.IO.File.Exists("debug-server"))
#endif
        {
            Silverdash360.Debugging.DebugServer.OnThisRun = true;
            Silverdash360.Debugging.DebugServer.Apply(Context);
        }
        library.Refresh();
#if SILVERDASH_PC
        Program.WatchSteam(library);
        Context.System.Failed += Context.ShowStatus;
#endif
        XboxApp.Mark("Dashboard.Start done");
        return Frame;
    }

    // A step only a traced start marks (app.txt's env:XSDK_START_TRACE=1).
    internal static void Trace(string what)
    {
        if (XboxApp.StartTrace)
        {
            XboxApp.Mark(what);
        }
    }

    /// <summary>The longest the splash stays up, as in 0.5.0.</summary>
    public const double SplashSeconds = 10;
    // Frames in a row the first page has to be ready: a picture shown may ask for the next.
    private const int SplashReadyFrames = 2;

    // Frames presented when the splash was dismissed; -1 while it is held.
    private static int presentedAtDismiss = -1;

    /// <summary>Whether a frame of the app's own content has been presented: one past the held splash's.</summary>
    internal static bool ContentShown
    {
        get { return SplashScreen.IsHeld ? false : presentedAtDismiss < 0 ? XboxApp.Presented > 0 : XboxApp.Presented > presentedAtDismiss; }
    }

    // The splash stays up until the home page shows its content and the pictures it asked for are in, so that it isn't
    // seen building up; another page over it, such as the welcome screen, shows at once.
    // Puts the shell's pages in the frame, and Silverdash's own, each the shell's where it has one of its own. A plugin
    // shell that fails gives the hub, so the dashboard still comes up.
    private static void RegisterShell()
    {
        try
        {
            Shell.Register(Frame);
        }
        catch (Exception e) when (!(Shell is HubShell))
        {
            Log.Write("Shell: {0} failed to register, the hub instead: {1}", Shell.Id, e);
            // Under the id its file goes by, which the setting names: the shell's own may differ.
            ShellRegistry.Failed(ShellRegistry.CurrentId, e);
            Shell = ShellRegistry.CreateHub(Context);
            Shell.Register(Frame);
        }
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, TitlePage.Address, () => new TitlePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, SearchPage.Address, () => new SearchPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, LanguagePage.Address, () => new LanguagePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, ChoicePage.Address, () => new ChoicePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, WelcomePage.Address, () => new WelcomePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, ShelfOptionsPage.Address, () => new ShelfOptionsPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, UpdatePage.Address, () => new UpdatePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, StoragePage.Address, () => new StoragePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, ThemePage.Address, () => new ThemePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, WallpaperPickerPage.Address, () => new WallpaperPickerPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, ThemeEditorPage.Address, () => new ThemeEditorPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, FilesPage.Address, () => new FilesPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, SystemSettingsPage.Address, () => new SystemSettingsPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, MediaPage.Address, () => new MediaPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, PicturePage.Address, () => new PicturePage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, PlayerPage.Address, () => new PlayerPage(Context));
        Silverdash360.Shells.ShellPages.Register(Frame, Shell, Silverdash360.Plugins.PluginPage.Address, () => new Silverdash360.Plugins.PluginPage(Context));
    }

    // Shows the shell's home as the first page, with nothing to go back to.
    private static void ShowHome()
    {
        try
        {
            Frame.Restart(Shell.HomeAddress);
        }
        catch (Exception e) when (!(Shell is HubShell))
        {
            Log.Write("Shell: {0} failed to show, the hub instead: {1}", Shell.Id, e);
            // Under the id its file goes by, which the setting names: the shell's own may differ.
            ShellRegistry.Failed(ShellRegistry.CurrentId, e);
            Shell = ShellRegistry.CreateHub(Context);
            RegisterShell();
            Frame.Restart(Shell.HomeAddress);
        }
    }

    /// <summary>
    /// Makes the shelves and the shell again while Silverdash runs (on the UI thread; a PC): another shell was picked,
    /// the shell's file was replaced or taken away, or the shelves plugins declare changed. The page shown stays when
    /// the shell is the one it was and its home isn't that page, and B then goes back to the new home; else the new
    /// home is shown, at the section the old one was at.
    /// </summary>
    public static void RemakeShell()
    {
        string was = Shell.Id, section = null;
        bool home = true;
        try
        {
            home = Shell.IsHomeShown;
            section = Shell.CurrentSection;
        }
        catch (Exception e)
        {
            Log.Write("Shell: {0} didn't say what it shows: {1}", was, e.Message);
        }
        IDashboardShell old = Shell;
        IList<Shelf> oldShelves = Context.Shelves;
        Context.Shelves = Shelves.Create(Context);
        Shell = ShellRegistry.Create(Context);
        RegisterShell();
        LetGo(old, oldShelves);
        if (home || Shell.Id != was)
        {
            ShowHome();
            try
            {
                if (section != null)
                {
                    Shell.ShowSection(section);
                }
            }
            catch (Exception e)
            {
                Log.Write("Shell: {0} didn't show {1}: {2}", Shell.Id, section, e.Message);
            }
        }
        Log.Write("Shell: made again: {0}{1}", Shell.Id, Shell.Id != was ? " (was " + was + ")" : "");
        if (ShellRegistry.Problem != null)
        {
            Context.ShowStatus(ShellRegistry.ProblemText);
        }
    }

    // The shell and the shelves that were: what of them listens to the services, which outlive them, stops, so they
    // neither answer events any more nor are kept. A shell, a section or a shelf that is an IDisposable is told.
    private static void LetGo(IDashboardShell shell, IList<Shelf> shelves)
    {
        List<object> parts = new List<object>();
        HubShell hub = shell as HubShell;
        if (hub != null)
        {
            parts.AddRange(hub.Modules);
        }
        parts.Add(shell);
        if (shelves != null)
        {
            parts.AddRange(shelves);
        }
        foreach (IDisposable part in parts.OfType<IDisposable>())
        {
            try
            {
                part.Dispose();
            }
            catch (Exception e)
            {
                Log.Write("Shell: {0} not let go of: {1}", part.GetType().Name, e.Message);
            }
        }
    }

    // A plugin is being taken off: its page, if that's the one shown, is left.
    private static void LeavePlugin(string id)
    {
        AppPage page = Frame.Page;
        if (page is Silverdash360.Plugins.PluginPage && page.Address != null &&
            page.Address.StartsWith(Silverdash360.Plugins.PluginPage.AddressOf(id, null, null), StringComparison.OrdinalIgnoreCase) && Frame.CanGoBack)
        {
            Frame.GoBack();
        }
    }

    private static void DismissSplashWhenReady()
    {
        // Raised as the frames are let through, before the first of them is rendered.
        SplashScreen.Dismissed += () =>
        {
            presentedAtDismiss = XboxApp.Presented;
            Context.Images.Eager = false;
            Log.Write("Startup: the splash dismissed, the home's frames follow");
        };
        Context.Images.Eager = SplashScreen.IsHeld;
        int ready = 0;
        bool sawLibrary = false, sawContent = false, sawPictures = false;
        Action check = null;
        check = () =>
        {
            if (SplashScreen.IsHeld)
            {
                HubPage hub = Frame.Content as HubPage;
                bool shows = !Shell.IsHomeShown ||
                             ((hub != null ? hub.ShowsContent : Context.Library.IsLoaded) && Context.Images.Pending == 0);
                if (XboxApp.StartTrace)
                {
                    // What the splash waits for, each the first time it holds.
                    if (!sawLibrary && Context.Library.IsLoaded)
                    {
                        sawLibrary = true;
                        XboxApp.Mark("splash waits: the library is loaded");
                    }
                    if (!sawContent && (!Shell.IsHomeShown || (hub != null ? hub.ShowsContent : Context.Library.IsLoaded)))
                    {
                        sawContent = true;
                        XboxApp.Mark("splash waits: the home shows its content, " + Context.Images.Pending + " pictures pending");
                    }
                    if (!sawPictures && sawContent && Context.Images.Pending == 0)
                    {
                        sawPictures = true;
                        XboxApp.Mark("splash waits: no picture pending");
                    }
                }
                ready = shows ? ready + 1 : 0;
                if (ready < SplashReadyFrames)
                {
                    return;
                }
                SplashScreen.Dismiss();
                XboxApp.Mark("splash dismissed");
            }
            XboxApp.Frame -= check;
        };
        XboxApp.Frame += check;
    }

    // Settings.Loaded, on the UI thread.
    private static void ApplyLoadedSettings(object sender, EventArgs e)
    {
#if !SILVERDASH_PC
        Context.Ftp.LoadSettings();
        if (Context.Ftp.AutoStart)
        {
            Silverdash360.Modules.BasicSettings.StartFtp(Context);
        }
        Silverdash360.Debugging.DebugServer.Apply(Context);
#endif
    }

    // The FTP server's connections and errors, from its threads, in the footer.
    private static void ShowFtpMessage(string text)
    {
        Background.OnUi(() => Context.ShowStatus(text));
    }

    // Guide.SigninChanged, on the UI thread: the profile now signed in, with its titles, saves and theme.
    private static void ShowProfileChange(uint users)
    {
        Log.Write("Sign-in changed (controllers {0:X})", users);
        Context.Library.ProfileChanged();
    }

    // Kept for the dashboard's life: it starts again after each library refresh.
    private static MarketplaceArtCache ArtCache;
}
