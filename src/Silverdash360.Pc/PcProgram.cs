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
        PcOptions.Read(args);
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
        Languages.Start();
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
            builder.UsePlatformDetect();
            UseFonts(builder);
        }, new DesktopOptions
        {
            Title = "Silverdash360",
            Icon = typeof(Program).Assembly.GetManifestResourceStream("Silverdash360.ico"),
            FullScreen = !PcOptions.Windowed && Settings.ReadNow(FullScreenSetting) == "1",
            FullScreenChanged = full => Settings.SetBool(FullScreenSetting, full),
            SplashImage = Path.Combine(AppContext.BaseDirectory, "Assets", "SplashScreenImage.png"),
        });
        if (Settings.IsLoaded)
        {
            Settings.SaveNow();
        }
        Silverdash360.Plugins.PluginRegistry.StopAll();
        return code;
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

    // Games installed or played while Silverdash360 was in the background: looked for as its window becomes active.
    internal static void WatchSteam(Library library)
    {
        string seen = null;
        void Look()
        {
            Background.Run(() => SteamLibrary.Stamp(), delegate(string stamp, Exception error)
            {
                if (stamp == null || stamp == seen)
                {
                    return;
                }
                bool first = seen == null;
                seen = stamp;
                if (!first)
                {
                    Log.Write("Steam's games changed");
                    library.Refresh();
                }
            });
        }
        Look();
        XboxApp.FirstPresented += () => XboxApp.Window.Activated += (_, _) => Look();
    }
}
