// Silverdash360 on a Windows PC: Main, in place of Program.cs's for the console (docs/pc.md).
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Adk360.Controls;
using Adk360.Platform;
using Avalonia;
using Silverdash360.Core;
using Silverdash360.Services;

namespace Silverdash360;

public static partial class Program
{
    /// <summary>The setting for opening full screen.</summary>
    public const string FullScreenSetting = "pc.fullscreen";

    static Mutex running;

    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            PcOptions.Read(args);
        }
        catch (Exception e)
        {
            // A data folder that can't be made or isn't a path: there's no log to say so in yet.
            Console.Error.WriteLine("Silverdash360: the data folder can't be used: " + e.Message);
            return 2;
        }
        if (PcOptions.SourcesFolder != null)
        {
            Services.Sources.PcEnvironment.Current = new Services.Sources.FixtureEnvironment(PcOptions.SourcesFolder);
        }
        try
        {
            // What's written out (the log's lines, --list-sources) names games and folders in any alphabet.
            Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        }
        catch (Exception)
        {
            // Nowhere to write to.
        }
        if (PcOptions.ListSources != null)
        {
            return ListSources(PcOptions.ListSources == "names");
        }
        // The strings, fonts and plugins are beside the program, by relative paths, as on the console.
        Environment.CurrentDirectory = AppContext.BaseDirectory;
        if (!IsOnly())
        {
            ShowOther();
            return 0;
        }
        Log.Sink = line => Console.WriteLine("log: " + line);
        LogFile.Start();
        XboxApp.ExitOnBackAndStart = false;
        Crashes.Watch();
        // An update cut short while its files were swapped is finished, or undone, before more of them are loaded. What
        // this run has loaded is of both versions then, so another takes its place.
        var updates = new UpdateService(new Services.Files.XboxFileSystem());
        // And a job of the kit's updater that was cut short is gone on with, one that failed undone.
        bool again = false;
        if (updates.Recover() || updates.AtStart(() => again = true) || again)
        {
            try
            {
                SystemService.StartAgain();
                running.ReleaseMutex();
                return 0;
            }
            catch (Exception e)
            {
                Log.Write("Not started again after the update was put right: {0}", e.Message);
            }
        }
        Languages.Start();
        Services.PcBrowser.Use();
        Guide.DesktopKeyboard = OverlayKeyboard.ShowAsync;
        OverlayKeyboard.LegendText = Strings.Get("Pc.Keyboard.Legend");
        OverlayKeyboard.Letters = Strings.Get("Controls.Keyboard.Letters");
        OverlayKeyboard.SpaceText = Strings.Get("Controls.Keyboard.Space");
        OverlayKeyboard.DeleteText = Strings.Get("Controls.Keyboard.Delete");
        OverlayKeyboard.ClearText = Strings.Get("Controls.Keyboard.Clear");
        SplashScreen.FadeOutMs = 700;
        SplashScreen.Hold(Dashboard.SplashSeconds);
        int code = XboxApp.RunDesktop<App>(Dashboard.Start, builder =>
        {
            if (PcOptions.Headless)
            {
                // No window on the screen: Skia draws in memory, and the debug server is the input (tests).
                Avalonia.Headless.AvaloniaHeadlessPlatformExtensions.UseHeadless(
                    builder.UseSkia(), new Avalonia.Headless.AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
            }
            else
            {
                builder.UsePlatformDetect();
            }
            UseFonts(builder);
        }, new DesktopOptions
        {
            Title = "Silverdash360",
            Icon = typeof(Program).Assembly.GetManifestResourceStream("Silverdash360.ico"),
            FullScreen = !PcOptions.Windowed && Settings.ReadNow(FullScreenSetting) == "1",
            FullScreenChanged = full => Settings.SetBool(FullScreenSetting, full),
            SplashImage = Path.Combine(AppContext.BaseDirectory, "Assets", "SplashScreenImage.png"),
            // A run with no window is driven by the debug server alone, not by a controller in use for something else.
            Controllers = !PcOptions.Headless,
        });
        if (Settings.IsLoaded)
        {
            Settings.SaveNow();
        }
        Silverdash360.Plugins.PluginRegistry.StopAll();
        return code;
    }

    // What each source finds on this PC, read only: how many, and where asked the names, which are the user's own
    // business and go nowhere but the console.
    static int ListSources(bool names)
    {
        Log.Sink = line => Console.WriteLine("log: " + line);
        Services.Sources.PcEnvironment pc = Services.Sources.PcEnvironment.Current;
        Services.Sources.GameSources.Found found = Services.Sources.GameSources.Collect(pc, id => true);
        foreach (Services.Sources.IGameSource source in Services.Sources.GameSources.All)
        {
            Console.WriteLine("{0,-10} {1,-24} {2,-13} {3,3} listed", source.Id, source.Name, source.IsInstalled(pc) ? "installed" : "not installed",
                              found.Counts[source.Id]);
        }
        Console.WriteLine("{0,-10} {1,-24} {2,-13} {3,3} listed", Services.Sources.GameSources.LaunchersId, "The launchers themselves", "",
                          found.Counts[Services.Sources.GameSources.LaunchersId]);
        Console.WriteLine("{0} left out as another source's game", found.Duplicates);
        Console.WriteLine("ms: " + string.Join(", ", System.Linq.Enumerable.Select(found.Ms, m => m.Key + " " + m.Value)));
        foreach (Services.Sources.PcGame game in found.Games)
        {
            if (names)
            {
                Console.WriteLine("{0}\t{1}\t{2}\t{3:X8}\t{4} {5}\ticon={6} cover={7}\tparameters={8}", game.Source, game.IsApp ? "app" : "game", game.Name,
                                  game.TitleId, game.Target, game.Arguments, game.Icon ?? game.IconProgram, game.Cover, game.TakesParameters);
            }
        }
        return 0;
    }

    // One Silverdash360 for each data folder, as two would write the same settings and log.
    static bool IsOnly()
    {
        string folder = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(PcOptions.DataFolder.ToLowerInvariant())), 0, 8);
        running = new Mutex(false, @"Local\Silverdash360-" + folder);
        try
        {
            return running.WaitOne(PcOptions.Restarted ? 15000 : 0);
        }
        catch (AbandonedMutexException)
        {
            // The one before ended without letting go: it's this one's now.
            return true;
        }
    }

    static void ShowOther()
    {
        using Process mine = Process.GetCurrentProcess();
        foreach (Process other in Process.GetProcessesByName(mine.ProcessName))
        {
            using (other)
            {
                if (other.Id != mine.Id && other.MainWindowHandle != IntPtr.Zero)
                {
                    if (IsIconic(other.MainWindowHandle))
                    {
                        ShowWindow(other.MainWindowHandle, 9 /* SW_RESTORE */);
                    }
                    SetForegroundWindow(other.MainWindowHandle);
                    return;
                }
            }
        }
    }

    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr window);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr window, int command);

    // Games installed, removed or (Steam's) played while Silverdash360 was in the background: looked for as its window
    // becomes active.
    internal static void WatchSteam(Library library)
    {
        string seen = null;
        void Look()
        {
            Background.Run(() => Services.Sources.GameSources.Stamp(Services.Sources.PcEnvironment.Current), delegate(string stamp, Exception error)
            {
                if (stamp == null || stamp == seen)
                {
                    return;
                }
                bool first = seen == null;
                seen = stamp;
                if (!first)
                {
                    Log.Write("The installed games changed");
                    library.Refresh();
                }
            });
        }
        Look();
        XboxApp.FirstPresented += () => XboxApp.Window.Activated += (_, _) => Look();
    }
}
