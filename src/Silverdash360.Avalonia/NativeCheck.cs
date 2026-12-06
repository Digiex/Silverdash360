// The first step of the port: whether Silverdash's native layer and services answer under .NET on the console, before
// any page comes over. Each check only reads (the language, the strings, the system info, who's signed in, the
// content, the drives) or works in memory (a theme's colours from a picture); none writes to the console's settings
// or files. Each prints PASS or FAIL to the log and the screen, and the app exits when they're done: 0 when all
// passed.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows.Media.Imaging;
using Adk360.Platform;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Services;
using Silverdash360.Services.Files;

namespace Silverdash360;

static class NativeCheck
{
    static StackPanel lines;
    static int passed, failed;

    public static Control View()
    {
        lines = new StackPanel { Margin = new Avalonia.Thickness(64, 48), Spacing = 4 };
        new Thread(Run) { IsBackground = true, Name = "NativeCheck" }.Start();
        return new Border { Background = Theme.PageBackground, Child = lines };
    }

    static void Run()
    {
        Log.Sink = line => Console.WriteLine("log: " + line);
        Show("Silverdash360 on Avalonia: native check", Brushes.White, 28);

        Check("language", () =>
        {
            Languages.Start();
            return $"{Strings.Language} (console {Languages.ConsoleLanguage ?? "unknown"}, country {Languages.ConsoleCountry ?? "unknown"})";
        });
        Check("built-in strings", () =>
        {
            string text = Strings.Get("Settings.Theme");
            Require(text != "Settings.Theme", "Settings.Theme isn't in the built-in strings");
            return $"{Strings.Keys.Count} strings; Settings.Theme = \"{text}\"";
        });
        Check("system info", () =>
        {
            List<KeyValuePair<string, string>> info = SystemInfo.Lines();
            Require(info.Count > 0, "no lines");
            // The labels, and which have a value: not the console's serial number and IDs themselves.
            return string.Join(", ", info.Select(l => l.Key + (string.IsNullOrEmpty(l.Value) ? " (empty)" : "")));
        });
        Check("dashboard and kernel versions", () =>
        {
            string versions = SystemInfo.Lines().FirstOrDefault(l => l.Key == "D").Value;
            Require(!string.IsNullOrEmpty(versions), "no D line");
            return versions;
        });
        Check("signed-in profiles", () =>
        {
            List<Gamer> gamers = new ProfileService().SignedIn();
            return gamers.Count == 0 ? "nobody signed in" : string.Join(", ", gamers.Select(g => $"{g.Gamertag} ({g.State})"));
        });
        Check("drives", () =>
        {
            XboxFileSystem files = new XboxFileSystem();
            List<Drive> drives = files.AvailableDrives.ToList();
            Require(drives.Any(d => d.Name == "Hdd1"), "no hard drive");
            List<FileEntry> root = files.ListDevice(@"\Device\Harddisk0\Partition1");
            Require(root.Count > 0, "the hard drive's root is empty");
            return $"{string.Join(", ", drives.Select(d => d.Name))}; {root.Count} entries in Hdd1's root";
        });
        Check("content", () =>
        {
            Stopwatch clock = Stopwatch.StartNew();
            bool complete;
            List<ContentItem> items = new XamContentSource().Enumerate(0, null, null, out complete);
            int titles = items.Select(i => i.TitleId).Distinct().Count();
            return $"{items.Count} packages of {titles} titles{(complete ? "" : " (cut short)")} in {clock.ElapsedMilliseconds} ms";
        });
        Check("app storage", () => AppStorage.Folder);
        Check("theme colours from a picture", () =>
        {
            // A red picture, its pixels set as Silverlight's WriteableBitmap takes them: the accent should be red.
            WriteableBitmap picture = new WriteableBitmap(64, 36);
            for (int i = 0; i < picture.Pixels.Length; i++)
            {
                picture.Pixels[i] = unchecked((int)0xFFD02020);
            }
            picture.Invalidate();
            Theme.Palette palette = null;
            Dispatcher.UIThread.Invoke(() => palette = Theme.PaletteFrom(picture));
            Require(palette != null, "no palette");
            Require(palette.Accent.R > palette.Accent.G && palette.Accent.R > palette.Accent.B, $"the accent is {palette.Accent}, not red");
            return $"accent {palette.Accent}";
        });
        Check("a decoded picture", () =>
        {
            // The red picture as a PNG, decoded as ImageService decodes art: its size, its pixels and its colours.
            WriteableBitmap picture = new WriteableBitmap(64, 36);
            Array.Fill(picture.Pixels, unchecked((int)0xFFD02020));
            picture.Invalidate();
            System.IO.MemoryStream png = new System.IO.MemoryStream();
            picture.Bitmap.Save(png);
            png.Position = 0;
            BitmapImage decoded = new BitmapImage();
            decoded.SetSource(png);
            Require(decoded.PixelWidth == 64 && decoded.PixelHeight == 36, $"{decoded.PixelWidth}x{decoded.PixelHeight}");
            int pixel = new WriteableBitmap(decoded).Pixels[0];
            Require(pixel == unchecked((int)0xFFD02020), $"pixel 0x{pixel:X8}");
            Theme.Palette palette = null;
            Dispatcher.UIThread.Invoke(() => palette = Theme.PaletteFrom(decoded));
            Require(palette != null && palette.Accent.R > palette.Accent.G, "not a red palette");
            return $"{png.Length} bytes of PNG, pixel 0x{pixel:X8}, accent {palette.Accent}";
        });

        Show($"{passed} passed, {failed} failed", failed == 0 ? Brushes.LightGreen : Brushes.OrangeRed, 24);
        Console.WriteLine($"NativeCheck: {passed} passed, {failed} failed");
        Thread.Sleep(5000);
        XboxApp.Exit(failed == 0 ? 0 : 1);
    }

    static void Check(string name, Func<string> check)
    {
        try
        {
            string result = check();
            passed++;
            Console.WriteLine($"PASS {name}: {result}");
            Show($"PASS  {name}: {result}", Brushes.LightGreen, 18);
        }
        catch (Exception e)
        {
            failed++;
            Console.WriteLine($"FAIL {name}: {e}");
            Show($"FAIL  {name}: {e.GetType().Name}: {e.Message}", Brushes.OrangeRed, 18);
        }
    }

    static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    static void Show(string text, IBrush brush, double size)
    {
        Dispatcher.UIThread.Post(() => lines.Children.Add(new TextBlock
        {
            Text = text,
            Foreground = brush,
            FontSize = size,
            TextWrapping = TextWrapping.Wrap,
        }));
    }
}
