// Driving the dashboard and timing what it shows, on Avalonia: the commands and the replies of the Silverlight build's
// UiCommands, so the same tests (tests/, tools/) measure both. ui.press raises the button's routed event on the focused
// control, as the controller does, so the grid, the page and the frame each see it.
//
// Frames: Avalonia draws only when something changed, where Silverlight's Rendering came every frame. The frame times
// here are the gaps between frames presented (XboxApp.Presented), sampled once a frame of the app's loop; "ticks" is
// how many times the loop ran. While nothing moves, nothing is presented, so idle "fps" counts frames drawn, not
// frames that could have been.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Adk360.Controls;
using Adk360.Input;
using Adk360.Platform;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Rendering;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Silverdash360.Model;
using Silverdash360.Modules;
using Silverdash360.Pages;
using Silverdash360.Services;
using Silverdash360.Services.Media;
using Silverdash360.Shells;

namespace Silverdash360.Debugging
{
    public sealed class UiCommands : IDebugCommands
    {
        private static readonly Dictionary<string, GamePadButton> Buttons = new Dictionary<string, GamePadButton>
        {
            { "up", GamePadButton.DPadUp }, { "down", GamePadButton.DPadDown },
            { "left", GamePadButton.DPadLeft }, { "right", GamePadButton.DPadRight },
            { "a", GamePadButton.A }, { "b", GamePadButton.B }, { "x", GamePadButton.X }, { "y", GamePadButton.Y },
            { "lb", GamePadButton.LeftShoulder }, { "rb", GamePadButton.RightShoulder },
            { "start", GamePadButton.Start }, { "back", GamePadButton.Back },
        };

        private readonly DashboardContext context;

        public UiCommands(DashboardContext context)
        {
            this.context = context;
        }

        private static AppFrame Frame { get { return Dashboard.Frame; } }
        private static IDashboardShell Shell { get { return Dashboard.Shell; } }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("ui.state", "", "The page, the hub's section, and the focused control and selection.", r => UiThread.Invoke(() => State()));
            commands.Add("ui.section", "<index|header>", "Shows a hub section.", Section);
            commands.Add("ui.navigate", "<hub|search|storage|theme|theme-editor|welcome|language|system|files [path] [pick]|shelf <header>|title <key>|media [source]|wallpaper|update|player|picture>", "Goes to a page.", Navigate);
            commands.Add("ui.tab", "<next|previous>", "On a title's page, shows another tab, as RB and LB do.", r =>
            {
                UiThread.Invoke(() =>
                {
                    TitlePage page = Frame.Page as TitlePage;
                    if (page == null)
                    {
                        throw new DebugException("A title's page isn't open.");
                    }
                    page.SwitchTab(r.Arg(0, "next") == "previous" ? -1 : 1);
                    return 0;
                });
                return Settled();
            });
            commands.Add("ui.back", "", "Goes back a page.", r =>
            {
                UiThread.Invoke(() => Back());
                return WaitForPage();
            });
            commands.Add("ui.press", "<" + string.Join("|", Buttons.Keys.ToArray()) + "|lt|rt> [count]",
                         "Does what pressing a button does, count times a frame apart.", Press);
            commands.Add("ui.key", "<" + string.Join("|", Keys.Keys.ToArray()) + "|code> [keyboard|remote] [count]",
                         "Presses a key of a USB keyboard, or a button of the media remote, as XAM would give it; a code is a virtual key's, in hex. Says which device the legends are for.", PressKey);
            commands.Add("ui.stick", "<x> <y> [ms]",
                         "Holds the left stick at x, y (-1 to 1, up positive) for a time (300 ms by default), its event raised each frame on the focused control as the controller's is, then lets it go.", Stick);
#if !SILVERDASH_PC
            commands.Add("ui.mouse", "<x> <y> [left|right|middle|back|down|up] [wheel notches]",
                         "Moves the USB mouse's cursor to a place on the 1280 by 720 screen, then clicks a button there (down and up: the left one held and let go) or turns the wheel, as a mouse's own reports do.", MouseCommand);
#endif
            commands.Add("ui.fps", "[ms]", "Frames drawn over a time (2000 ms by default).", Fps);
            commands.Add("ui.scroll", "<steps> [up|down|left|right] [interval ms]",
                         "Moves the focused grid's selection a step a frame, or one each interval (a held D-pad repeats each 180 ms), and times the frames.", Scroll);
            commands.Add("ui.timeline", "<button> [ms]",
                         "Presses a button and times what follows: the press's own work, the first frame, a page's arrival and the frames.", Timeline);
            commands.Add("ui.motion", "[name value]...", "The animation settings, changing any given.", MotionSettings);
            commands.Add("ui.screenshot", "[name]",
                         "Reads the next frame back into " + ScreenshotFolder + "/<name>.argb in the data folder (" + ScreenshotName +
                         " by default), for FTP: its pixels a row at a time at the size drawn, four bytes each, alpha, red, green " +
                         "and blue (tools/screenshot.py makes a PNG of it). On a PC, also without a window, <name>.png: the window's contents drawn again.", Screenshot);
            commands.Add("ui.exit", "[code]", "Ends the run, as Back and Start held do: the log is written out and a devkit run's fetched.",
                         r => { int code = r.Int(0, 0); UiThread.Invoke(() => XboxApp.Exit(code)); return new JsonObject { { "exiting", code } }; });
            commands.Add("ui.textbench", "[text] [count] [width]",
                         "Times laying a TextBlock's text out: a TextLabel measured and arranged, and a TextLayout alone, with and without trimming.", r => UiThread.Invoke(() => TextBench(r)));
            commands.Add("ui.tilebench", "[count]",
                         "Times making tiles for the focused grid's items, in steps: the template's Create, joining a hidden panel beside the grid (styles, templates), and measure with arrange. The tiles are taken away after.", r => UiThread.Invoke(() => TileBench(r)));
            commands.Add("ui.clips", "", "What clips the focused grid: its tiles' and its ancestors' bounds and clips.", r => UiThread.Invoke(() => Clips()));
            commands.Add("ui.hide", "<wallpaper|headers|topright|footer|status|legend|logo|grid> on|off",
                "Hides a part of the hub, or shows it again, to see what drawing it costs.", HidePart);
            commands.Add("ui.overlay", "<dirty|fps|layout|none>...",
                "Avalonia's renderer overlays: the rects redrawn each frame, the frame rate, layout and render times.", Overlay);
        }

        private object Overlay(DebugRequest request)
        {
            RendererDebugOverlays overlays = RendererDebugOverlays.None;
            foreach (string name in request.Args)
            {
                switch (name)
                {
                    case "dirty": overlays |= RendererDebugOverlays.DirtyRects; break;
                    case "fps": overlays |= RendererDebugOverlays.Fps; break;
                    case "layout": overlays |= RendererDebugOverlays.LayoutTimeGraph | RendererDebugOverlays.RenderTimeGraph; break;
                    case "none": break;
                    default: throw new DebugException("No overlay " + name + ".");
                }
            }
            return UiThread.Invoke(() =>
            {
                TopLevel.GetTopLevel(Frame).RendererDiagnostics.DebugOverlays = overlays;
                return new JsonObject { { "overlays", overlays.ToString() } };
            });
        }

        private const string ScreenshotFolder = "Screenshots";
        private const string ScreenshotName = "screenshot";

        // The GPU reads the frame back before presenting it (XsdkGpu.CaptureNext): what's on screen at the size drawn,
        // 1920x1080 on a 1080p TV, but the Guide and XAM's notifications. A pixel put in the overlay for a frame makes
        // one draw.
        private object Screenshot(DebugRequest request)
        {
            string name = request.Arg(0, ScreenshotName);
            if (name.IndexOfAny(new[] { '/', (char)92, ':', '.' }) >= 0)
            {
                throw new DebugException("A name is a file name, without a folder or an extension.");
            }
#if SILVERDASH_PC
            // A PC has no frame of the console's GPU to read back: the window's contents are drawn again into a
            // picture, also in a run without a window (--headless), and kept as a PNG.
            {
                int began = Environment.TickCount;
                byte[] png = null;
                int width = 0, height = 0;
                UiThread.Invoke(() =>
                {
                    TopLevel top = TopLevel.GetTopLevel(XboxApp.Overlay);
                    if (top == null || top.ClientSize.Width < 1 || top.ClientSize.Height < 1)
                    {
                        return;
                    }
                    width = (int)top.ClientSize.Width;
                    height = (int)top.ClientSize.Height;
                    using (Avalonia.Media.Imaging.RenderTargetBitmap picture =
                           new Avalonia.Media.Imaging.RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96)))
                    using (System.IO.MemoryStream stream = new System.IO.MemoryStream())
                    {
                        picture.Render(top);
                        picture.Save(stream);
                        png = stream.ToArray();
                    }
                });
                if (png == null)
                {
                    throw new DebugException("Nothing is drawn to read back.");
                }
                string kept = ScreenshotFolder + "/" + name + ".png";
                if (!AppStorage.WriteBytes(kept, png, null))
                {
                    throw new DebugException("Couldn't write " + kept + ".");
                }
                return new JsonObject
                {
                    { "path", AppStorage.Folder + "/" + kept }, { "width", width }, { "height", height }, { "png", true },
                    { "ms", Environment.TickCount - began },
                };
            }
#else
            XsdkGpu gpu = XboxApp.Gpu;
            if (gpu == null || !gpu.HasDisplay)
            {
                throw new DebugException("Nothing is drawn to read back.");
            }
            string file = ScreenshotFolder + "/" + name + ".argb";
            int start = Environment.TickCount;
            byte[] bytes = new byte[gpu.Width * gpu.Height * 4];
            Border dot = null;
            UiThread.Invoke(() =>
            {
                dot = new Border
                {
                    Width = 1,
                    Height = 1,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom,
                    Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromArgb(1, 0, 0, 0)),
                    IsHitTestVisible = false,
                };
                gpu.CaptureDone = false;
                gpu.CaptureNext = bytes;
                XboxApp.Overlay.Children.Add(dot);
            });
            while (!gpu.CaptureDone && Environment.TickCount - start < 5000)
            {
                Thread.Sleep(10);
            }
            UiThread.Invoke(() =>
            {
                XboxApp.Overlay.Children.Remove(dot);
                gpu.CaptureNext = null;
            });
            if (!gpu.CaptureDone)
            {
                throw new DebugException("No frame was read back in 5 s.");
            }
            int drawn = Environment.TickCount - start;
            // Blue, green, red and alpha in memory, read as big-endian words and turned around: alpha, red, green, blue.
            Span<uint> words = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(bytes.AsSpan());
            System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(words, words);
            if (!AppStorage.WriteBytes(file, bytes, null))
            {
                throw new DebugException("Couldn't write " + file + ".");
            }
            return new JsonObject
            {
                { "path", AppStorage.Folder + "/" + file },
                { "width", gpu.Width },
                { "height", gpu.Height },
                { "drawMs", drawn },
                { "ms", Environment.TickCount - start },
            };
#endif
        }

        private object MotionSettings(DebugRequest request)
        {
            if (request.Args.Count % 2 != 0)
            {
                throw new DebugException("Give a value for each name.");
            }
            UiThread.Invoke(() =>
            {
                for (int i = 0; i < request.Args.Count; i += 2)
                {
                    string value = request.Args[i + 1];
                    switch (request.Args[i])
                    {
                        case "pageInMs": AppFrame.PageInMs = int.Parse(value); break;
                        case "pageDistance": AppFrame.PageDistance = double.Parse(value, System.Globalization.CultureInfo.InvariantCulture); break;
                        case "scrollMs": Motion.ScrollMs = int.Parse(value); break;
                        case "sectionMs": Motion.SectionMs = int.Parse(value); break;
                        case "sectionFade": Motion.SectionFade = bool.Parse(value); break;
                        case "wallpaperFadeMs": Motion.WallpaperFadeMs = int.Parse(value); break;
                        case "cacheWhileScrolling": Motion.CacheWhileScrolling = bool.Parse(value); break;
                        case "keepDistance": TileGrid.KeepDistance = int.Parse(value); break;
                        case "aheadLines": TileGrid.AheadLines = int.Parse(value); break;
                        default: throw new DebugException("No setting " + request.Args[i] + " on Avalonia.");
                    }
                }
            });
            return new JsonObject
            {
                { "pageInMs", AppFrame.PageInMs },
                { "pageDistance", AppFrame.PageDistance },
                { "scrollMs", Motion.ScrollMs },
                { "sectionMs", Motion.SectionMs },
                { "sectionFade", Motion.SectionFade },
                { "wallpaperFadeMs", Motion.WallpaperFadeMs },
                { "cacheWhileScrolling", Motion.CacheWhileScrolling },
                { "keepDistance", TileGrid.KeepDistance },
                { "aheadLines", TileGrid.AheadLines },
            };
        }

        private JsonObject Clips()
        {
            List<object> chain = new List<object>();
            Visual visual = FocusedGrid();
            // The selected tile, the grid's deepest part that grows.
            if (visual is TileGrid grid && grid.SelectedTile != null)
                visual = grid.SelectedTile;
            for (; visual != null; visual = visual.GetVisualParent())
            {
                Matrix? toRoot = visual.TransformToVisual(Frame);
                Rect bounds = toRoot.HasValue ? new Rect(visual.Bounds.Size).TransformToAABB(toRoot.Value) : visual.Bounds;
                chain.Add(new JsonObject
                {
                    { "type", visual.GetType().Name },
                    { "onScreen", bounds.ToString() },
                    { "clipToBounds", visual.ClipToBounds },
                    { "clip", visual.Clip != null ? visual.Clip.Bounds.ToString() : null },
                    { "cache", visual.CacheMode != null },
                    { "opacityMask", visual.OpacityMask != null },
                });
            }
            return new JsonObject { { "chain", chain } };
        }

        private object HidePart(DebugRequest request)
        {
            string part = request.Arg(0, "part", true);
            bool hide = request.Arg(1, "on|off", true) == "on";
            return UiThread.Invoke(() =>
            {
                if (!Shell.IsHomeShown)
                {
                    throw new DebugException("The hub isn't shown.");
                }
                Control control;
                if (part == "grid")
                {
                    control = FocusedGrid();
                }
                else if (!Shell.TryGetPart(part, out control))
                {
                    throw new DebugException("No part " + part + ".");
                }
                if (control == null)
                {
                    throw new DebugException("The hub has no " + part + ".");
                }
                control.IsVisible = !hide;
                return new JsonObject { { "part", part }, { "hidden", hide } };
            });
        }

        /// <summary>What happened after one press, in milliseconds from it, on the UI thread.</summary>
        private sealed class PressTimeline
        {
            public int Start;
            public int HandlerMs;
            public int NavigatedMs = -1;
            public int ReadyMs = -1;
            public int Ticks;
            private int presented = XboxApp.Presented;
            public readonly List<int> Frames = new List<int>();

            public void OnFrame()
            {
                Ticks++;
                int now = XboxApp.Presented;
                if (now != presented)
                {
                    presented = now;
                    Frames.Add(Environment.TickCount - Start);
                }
            }

            public void OnNavigated(AppPage page)
            {
                NavigatedMs = Environment.TickCount - Start;
            }

            public void OnReady(AppPage page)
            {
                ReadyMs = Environment.TickCount - Start;
            }
        }

        private object Timeline(DebugRequest request)
        {
            string name = request.Arg(0, "button", true).ToLowerInvariant();
            // LT and RT page the focused grid, as a pull does.
            int trigger = name == "lt" ? -1 : name == "rt" ? 1 : 0;
            GamePadButton button = default(GamePadButton);
            if (trigger == 0 && !Buttons.TryGetValue(name, out button))
            {
                throw new DebugException("No button " + name + ".");
            }
            int window = Math.Max(100, request.Int(1, 1000));
            PressTimeline timeline = new PressTimeline();
            bool handled = UiThread.Invoke(() =>
            {
                XboxApp.Frame += timeline.OnFrame;
                Frame.Navigated += timeline.OnNavigated;
                Frame.Entered += timeline.OnReady;
                timeline.Start = Environment.TickCount;
                TileGrid grid = trigger != 0 ? FocusedGrid() : null;
                bool took = trigger != 0 ? grid != null && grid.Page(trigger) : PressOnce(button);
                timeline.HandlerMs = Environment.TickCount - timeline.Start;
                return took;
            });
            Thread.Sleep(window);
            UiThread.Invoke(() =>
            {
                XboxApp.Frame -= timeline.OnFrame;
                Frame.Navigated -= timeline.OnNavigated;
                Frame.Entered -= timeline.OnReady;
            });
            List<int> frames = timeline.Frames;
            List<int> gaps = new List<int>();
            for (int i = 1; i < frames.Count; i++)
            {
                gaps.Add(frames[i] - frames[i - 1]);
            }
            JsonObject result = Settled();
            result.Add("button", name);
            result.Add("handled", handled);
            result.Add("handlerMs", timeline.HandlerMs);
            result.Add("firstFrameMs", frames.Count > 0 ? frames[0] : -1);
            result.Add("navigatedMs", timeline.NavigatedMs);
            result.Add("readyMs", timeline.ReadyMs);
            result.Add("frames", frames.Count);
            result.Add("ticks", timeline.Ticks);
            result.Add("frameMsMax", gaps.Count > 0 ? gaps.Max() : 0);
            result.Add("frameMsAverage", gaps.Count > 0 ? gaps.Average() : 0);
            result.Add("framesOver50ms", gaps.Count(g => g > 50));
            result.Add("frameTimes", frames.Take(60).ToList());
            return result;
        }

        private JsonObject State()
        {
            IList<string> sections = Shell.SectionIds;
            string shown = Shell.CurrentSection;
            int section = shown != null ? sections.IndexOf(shown) : -1;
            JsonObject state = new JsonObject
            {
                { "page", Frame.Page != null ? Frame.Page.GetType().Name : null },
                { "uri", Frame.Page != null ? Frame.Page.Address : null },
                { "canGoBack", Frame.CanGoBack },
                { "section", section },
                { "sectionHeader", shown },
                { "sectionTitle", shown != null ? Shell.SectionHeader(shown) : null },
                { "sections", sections },
            };
            Lists.Shelf shelf = shown != null ? context.Shelf(shown) : null;
            if (shelf != null)
            {
                state.Add("listView", shelf.Options.ListView);
            }
            state.Add("imagesPending", context.Images.Pending);
            state.Add("status", Shell.StatusText);
            // While the library is read, the footer's progress bar runs and every frame redraws it.
            state.Add("libraryProgress", context.Library.CurrentProgress != null ? context.Library.CurrentProgress.Text : null);
            object focused = Focused();
            state.Add("focused", focused != null ? focused.GetType().Name : null);
            state.Add("frames", XboxApp.Frames);
            state.Add("presented", XboxApp.Presented);
            // The first page is on screen: a frame presented, and not one of the held splash alone. "presented" by
            // itself counts the splash's frames too (2026-12-24: tools timed the hub by it, half a second early).
            state.Add("contentShown", Dashboard.ContentShown);
            TileGrid grid = FocusedGrid();
            if (grid != null)
            {
                object item = grid.SelectedItem;
                TitleEntry title = item as TitleEntry;
                state.Add("grid", new JsonObject
                {
                    { "items", grid.Items != null ? grid.Items.Count : 0 },
                    { "selected", grid.SelectedIndex },
                    { "selectedItem", title != null ? (object)LibraryCommands.TitleSummary(title) : item != null ? item.ToString() : null },
                    { "tiles", grid.RealizedTiles },
                    { "cachedTiles", grid.CachedTiles },
                    { "ahead", grid.AheadState },
                    { "surfaceCached", grid.SurfaceCached },
                    { "scrolledTo", grid.ScrolledTo.X + "," + grid.ScrolledTo.Y },
                });
            }
            return state;
        }

        private object Section(DebugRequest request)
        {
            string which = request.Arg(0, "index or header", true);
            UiThread.Invoke(() =>
            {
                if (!Shell.IsHomeShown)
                {
                    throw new DebugException("The hub isn't shown.");
                }
                IList<string> sections = Shell.SectionIds;
                int index;
                string id = int.TryParse(which, out index) ? (index >= 0 && index < sections.Count ? sections[index] : null) : which;
                if (id == null || !Shell.ShowSection(id))
                {
                    throw new DebugException("No section " + which + ".");
                }
            });
            return Settled();
        }

        private object Navigate(DebugRequest request)
        {
            string page = request.Arg(0, "page", true).ToLowerInvariant();
            UiThread.Invoke(() =>
            {
                switch (page)
                {
                    case "hub": context.Navigate(new Uri(Shell.HomeAddress, UriKind.Relative)); break;
                    case "search": context.OpenSearch(); break;
                    case "storage": context.OpenStorage(); break;
                    case "theme": context.OpenThemes(); break;
                    case "theme-editor": context.OpenThemeEditor(); break;
                    case "welcome": context.OpenWelcome(); break;
                    case "language": context.OpenLanguage(); break;
                    case "system": context.OpenSystemSettings(); break;
                    case "files": context.OpenFiles(request.Arg(1, "/"), request.Arg(2, "") == "pick"); break;
                    case "shelf": context.OpenShelfOptions(request.Arg(1, "shelf", true)); break;
                    case "title": context.OpenTitle(LibraryCommands.Find(context, request.Arg(1, "title", true))); break;
                    case "media":
                        // A media source's top level: the one named (its key), else the first drive.
                        string key = request.Arg(1, "");
                        IMediaSource source = key.Length > 0 ? context.Media.Find(key) : context.Media.Drives().FirstOrDefault();
                        if (source == null)
                        {
                            throw new DebugException("No media source " + key + ".");
                        }
                        context.OpenMedia(source, null);
                        break;
                    case "wallpaper": context.OpenWallpaperPicker(null); break;
                    case "update": context.OpenUpdate(); break;
                    // The player and picture pages show what's queued (nothing, unless something was played).
                    case "player": context.Navigate(new Uri(PlayerPage.Address, UriKind.Relative)); break;
                    case "picture": context.Navigate(new Uri(PicturePage.Address, UriKind.Relative)); break;
                    default: throw new DebugException("No page " + page + ".");
                }
            });
            return WaitForPage();
        }

        private static void Back()
        {
            if (!Frame.CanGoBack)
            {
                throw new DebugException("There's no page to go back to.");
            }
            Frame.GoBack();
        }

        private object Press(DebugRequest request)
        {
            string name = request.Arg(0, "button", true).ToLowerInvariant();
            if (name == "lt" || name == "rt")
            {
                return PressTrigger(name == "lt" ? -1 : 1, Math.Max(1, request.Int(1, 1)));
            }
            GamePadButton button;
            if (!Buttons.TryGetValue(name, out button))
            {
                throw new DebugException("No button " + name + ".");
            }
            int count = Math.Max(1, request.Int(1, 1));
            int handled = 0;
            for (int i = 0; i < count; i++)
            {
                if (UiThread.Invoke(() => PressOnce(button)))
                {
                    handled++;
                }
                // A frame between presses, as a held button repeats.
                Thread.Sleep(20);
            }
            JsonObject result = Settled();
            result.Add("handled", handled);
            return result;
        }

        // Keys as XAM names them: Windows' virtual keys, and its own from 0x5800 up for the remote's.
        private static readonly Dictionary<string, int> Keys = new Dictionary<string, int>
        {
            { "enter", 0x0D }, { "esc", 0x1B }, { "space", 0x20 }, { "backspace", 0x08 }, { "tab", 0x09 }, { "pageup", 0x21 }, { "pagedown", 0x22 },
            { "left", 0x25 }, { "up", 0x26 }, { "right", 0x27 }, { "down", 0x28 },
            { "f1", 0x70 }, { "f2", 0x71 }, { "f3", 0x72 }, { "f4", 0x73 }, { "f5", 0x74 }, { "f6", 0x75 }, { "f7", 0x76 }, { "f8", 0x77 },
            { "ok", 0x5814 }, { "back", 0x5815 }, { "x", 0x5802 }, { "y", 0x5803 }, { "info", 0x587C }, { "menu", 0x5870 }, { "title", 0x5887 },
            { "next", 0x587A }, { "previous", 0x587B }, { "play", 0xFA }, { "channelup", 0x5806 }, { "channeldown", 0x5807 },
            { "mcechannelup", 0x5800 }, { "mcechanneldown", 0x5802 }, { "guide", 0x5803 }, { "livetv", 0x5801 },
        };

        // The infrared codes that only one kind of remote sends, which tell the two apart.
        private static readonly Dictionary<string, int> RemoteCodes = new Dictionary<string, int>
        {
            { "x", 0x68 }, { "channelup", 0x6C }, { "channeldown", 0x6D }, { "mcechannelup", 0x12 }, { "mcechanneldown", 0x13 },
        };

        private object PressKey(DebugRequest request)
        {
            string name = request.Arg(0, "key", true).ToLowerInvariant();
            int code;
            if (!Keys.TryGetValue(name, out code) &&
                !int.TryParse(name, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out code))
            {
                throw new DebugException("No key " + name + ".");
            }
            bool remote = request.Arg(1, code >= 0x5800 ? "remote" : "keyboard") == "remote";
            if (remote && code >= 0x25 && code <= 0x28)
            {
                code = new[] { 0x5812, 0x5810, 0x5813, 0x5811 }[code - 0x25];
            }
            // The character of the keys that type one, without the layouts and the other keys held.
            char character = remote ? (char)0 : code >= 'A' && code <= 'Z' ? (char)(code + 32) : code == ' ' || (code >= '0' && code <= '9') ? (char)code : (char)0;
            int flags = remote ? Keystroke.Remote : 0;
            int infrared;
            RemoteCodes.TryGetValue(name, out infrared);
            for (int i = Math.Max(1, request.Int(2, 1)); i > 0; i--)
            {
                foreach (int way in new[] { Keystroke.Down, Keystroke.Up })
                {
                    UiThread.Invoke(() =>
                    {
                        UiIdle.Input();
                        XboxApp.GamePads.Update(new Keystroke(code, character, way | flags, remote ? infrared : 0), TopLevel.GetTopLevel(Frame), Environment.TickCount64, false);
                        return 0;
                    });
                }
                Thread.Sleep(20);
            }
            JsonObject result = Settled();
            result.Add("device", LastInput.Device.ToString());
            return result;
        }

        private object Stick(DebugRequest request)
        {
            double x = double.Parse(request.Arg(0, "x", true), System.Globalization.CultureInfo.InvariantCulture);
            double y = double.Parse(request.Arg(1, "y", true), System.Globalization.CultureInfo.InvariantCulture);
            int duration = Math.Max(0, request.Int(2, 300));
            int start = Environment.TickCount, frames = 0, handled = 0;
            do
            {
                if (UiThread.Invoke(() => StickOnce(x, y)))
                {
                    handled++;
                }
                frames++;
                Thread.Sleep(16);
            }
            while (Environment.TickCount - start < duration);
            UiThread.Invoke(() => StickOnce(0, 0));
            JsonObject result = Settled();
            result.Add("frames", frames);
            result.Add("handled", handled);
            return result;
        }

#if !SILVERDASH_PC
        // Whether ui.mouse holds the left button, for dragging.
        private bool mouseHeld;

        private object MouseCommand(DebugRequest request)
        {
            double x = double.Parse(request.Arg(0, "x", true), System.Globalization.CultureInfo.InvariantCulture);
            double y = double.Parse(request.Arg(1, "y", true), System.Globalization.CultureInfo.InvariantCulture);
            string what = request.Arg(2, "");
            int button = what == "left" || what == "down" ? 1 : what == "right" ? 2 : what == "middle" ? 4 : what == "back" ? 8 : 0;
            int wheel = 0;
            if (button == 0 && what.Length > 0 && what != "up" && !int.TryParse(what, out wheel))
            {
                throw new DebugException("ui.mouse takes left, right, middle, back, down, up or the wheel's notches.");
            }
            UiThread.Invoke(() =>
            {
                Avalonia.Point at = MouseInput.Position;
                if (double.IsNaN(at.X))
                {
                    // Where the cursor starts.
                    at = new Avalonia.Point(XboxApp.Width / 2, XboxApp.Height / 2);
                }
                MouseInput.Send(mouseHeld && what != "up" ? 1 : 0, x - at.X, y - at.Y);
                return 0;
            });
            if (button != 0 || wheel != 0)
            {
                MouseInput.Send(button, 0, 0, wheel);
                if (what != "down")
                {
                    MouseInput.Send(0, 0, 0);
                }
            }
            mouseHeld = what == "down" || (mouseHeld && what.Length == 0);
            Thread.Sleep(50);
            JsonObject result = Settled();
            result.Add("cursor", UiThread.Invoke(() => MouseInput.IsCursorVisible));
            result.Add("position", UiThread.Invoke(() => MouseInput.Position.X.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + "," +
                                                         MouseInput.Position.Y.ToString("0", System.Globalization.CultureInfo.InvariantCulture)));
            result.Add("mouse", MouseInput.IsConnected);
            return result;
        }
#endif

        private bool StickOnce(double x, double y)
        {
            UiIdle.Input();
            Interactive target = Focused() as Interactive ?? Frame;
            GamePadThumbStickMovedEventArgs args = new GamePadThumbStickMovedEventArgs(GamePadSide.Left, x, y);
            target.RaiseEvent(args);
            return args.Handled;
        }

        // A trigger pulled and let go: the focused grid pages, as the trigger's
        // event would have it do.
        private object PressTrigger(int direction, int count)
        {
            int handled = 0;
            for (int i = 0; i < count; i++)
            {
                if (UiThread.Invoke(() =>
                    {
                        TileGrid grid = FocusedGrid();
                        return grid != null && grid.Page(direction);
                    }))
                {
                    handled++;
                }
                Thread.Sleep(20);
            }
            JsonObject result = Settled();
            result.Add("handled", handled);
            return result;
        }

        // The button's event, raised on the focused control as the controller's is: it goes up through the grid, the
        // page and the frame, each doing what it does for the button.
        private bool PressOnce(GamePadButton button)
        {
            UiIdle.Input();
            Interactive target = Focused() as Interactive ?? Frame;
            GamePadButtonEventArgs args = new GamePadButtonEventArgs(GamePad.ButtonDownEvent, button, false);
            target.RaiseEvent(args);
            return args.Handled;
        }

        private object Fps(DebugRequest request)
        {
            int duration = Math.Max(100, request.Int(0, 2000));
            FrameTimer timer = new FrameTimer();
            UiThread.Invoke(() => timer.Start());
            Thread.Sleep(duration);
            UiThread.Invoke(() => timer.Stop());
            return timer.Result(duration);
        }

        private object TileBench(DebugRequest request)
        {
            TileGrid grid = FocusedGrid();
            if (grid == null || grid.Items == null || grid.Items.Count == 0 || grid.TileTemplate == null)
            {
                throw new DebugException("No grid with items is focused.");
            }
            int count = Math.Min(Math.Max(1, request.Int(0, 20)), grid.Items.Count);
            Panel host = grid.Parent as Panel;
            if (host == null)
            {
                throw new DebugException("The grid's parent isn't a panel.");
            }
            Canvas canvas = new Canvas { IsHitTestVisible = false, Opacity = 0 };
            host.Children.Add(canvas);
            long create = 0, attach = 0, layout = 0;
            System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
            for (int i = 0; i < count; i++)
            {
                object item = grid.Items[grid.Items.Count - 1 - i];
                watch.Restart();
                Control tile = grid.TileTemplate.Create(item);
                create += watch.ElapsedTicks;
                watch.Restart();
                canvas.Children.Add(tile);
                attach += watch.ElapsedTicks;
                watch.Restart();
                tile.Measure(new Size(200, 280));
                tile.Arrange(new Rect(0, 0, 200, 280));
                layout += watch.ElapsedTicks;
            }
            canvas.Children.Clear();
            host.Children.Remove(canvas);
            double perTile = 1000.0 / System.Diagnostics.Stopwatch.Frequency / count;
            return new JsonObject
            {
                { "tiles", count },
                { "createMs", create * perTile },
                { "attachMs", attach * perTile },
                { "layoutMs", layout * perTile },
                { "totalMs", (create + attach + layout) * perTile },
            };
        }

        private object TextBench(DebugRequest request)
        {
            string text = request.Arg(0, "Live Event Player");
            int count = Math.Max(1, request.Int(1, 50));
            double width = request.Int(2, 180);
            JsonObject result = new JsonObject();
            var typeface = new Avalonia.Media.Typeface(Avalonia.Media.FontFamily.Default);
            Func<Avalonia.Media.TextTrimming, double> layouts = trimming =>
            {
                long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                for (int i = 0; i < count; i++)
                {
                    using (var layout = new Avalonia.Media.TextFormatting.TextLayout(text + (i & 1), typeface, 17, Avalonia.Media.Brushes.White,
                        Avalonia.Media.TextAlignment.Left, Avalonia.Media.TextWrapping.NoWrap, trimming, null,
                        Avalonia.Media.FlowDirection.LeftToRight, width))
                    {
                    }
                }
                return System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds / count;
            };
            layouts(Avalonia.Media.TextTrimming.None);
            result.Add("layoutMs", layouts(Avalonia.Media.TextTrimming.None));
            result.Add("layoutTrimmedMs", layouts(Avalonia.Media.TextTrimming.CharacterEllipsis));
            var label = new Adk360.Controls.TextLabel { FontSize = 17, TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis };
            long t1 = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int i = 0; i < count; i++)
            {
                label.Text = text + (i & 1);
                label.Measure(new Size(width, double.PositiveInfinity));
                label.Arrange(new Rect(label.DesiredSize));
            }
            result.Add("labelMs", System.Diagnostics.Stopwatch.GetElapsedTime(t1).TotalMilliseconds / count);
            // Each a text not laid out before.
            long t2 = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int i = 0; i < count; i++)
            {
                label.Text = text + " " + (char)('A' + i % 26) + i;
                label.Measure(new Size(width, double.PositiveInfinity));
                label.Arrange(new Rect(label.DesiredSize));
            }
            result.Add("labelNewTextMs", System.Diagnostics.Stopwatch.GetElapsedTime(t2).TotalMilliseconds / count);
            // In the tree: the focused grid's selected tile's caption, given new texts.
            TileGrid grid = FocusedGrid();
            TextLabel caption = null;
            if (grid != null)
            {
                foreach (Visual v in grid.GetVisualDescendants())
                {
                    if (v is TextLabel l && l.FontSize == 17 && l.IsEffectivelyVisible)
                    {
                        caption = l;
                        break;
                    }
                }
            }
            if (caption != null)
            {
                string old = caption.Text;
                long t3 = System.Diagnostics.Stopwatch.GetTimestamp();
                for (int i = 0; i < count; i++)
                {
                    caption.Text = text + " " + (char)('A' + i % 26) + i;
                    XboxApp.Window.UpdateLayout();
                }
                result.Add("captionMs", System.Diagnostics.Stopwatch.GetElapsedTime(t3).TotalMilliseconds / count);
                caption.Text = old;
                result.Add("captionFont", caption.FontFamily.ToString());
            }
            result.Add("text", text);
            return result;
        }

        private object Scroll(DebugRequest request)
        {
            int steps = Math.Max(1, request.Int(0, 50));
            string direction = request.Arg(1, "right");
            GamePadButton button;
            if (!Buttons.TryGetValue(direction, out button))
            {
                throw new DebugException("No direction " + direction + ".");
            }
            int start = UiThread.Invoke(() =>
            {
                TileGrid grid = FocusedGrid();
                if (grid == null)
                {
                    throw new DebugException("No grid has focus.");
                }
                return grid.SelectedIndex;
            });
            int intervalMs = Math.Max(0, request.Int(2, 0));
            FrameTimer timer = new FrameTimer
            {
                Step = () => FocusedGrid() != null && FocusedGrid().Press(button),
                Steps = steps,
                IntervalMs = intervalMs,
            };
            int began = Environment.TickCount;
            // "layout" as a fourth argument counts the layout's measures and arranges by the control's type.
            LayoutCounter counter = request.Arg(3, "") == "layout" ? new LayoutCounter() : null;
            UiThread.Invoke(() =>
            {
                if (counter != null)
                {
                    counter.Install();
                }
                timer.Start();
            });
            while (!timer.Finished && Environment.TickCount - began < 60000)
            {
                Thread.Sleep(20);
            }
            // Let the last animation settle into the frame times.
            Thread.Sleep(300);
            UiThread.Invoke(() =>
            {
                timer.Stop();
                if (counter != null)
                {
                    counter.Remove();
                }
            });
            JsonObject result = timer.Result(Environment.TickCount - began);
            if (counter != null)
            {
                result.Add("layout", counter.Report());
            }
            result.Add("from", start);
            result.Add("to", UiThread.Invoke(() => FocusedGrid() != null ? FocusedGrid().SelectedIndex : -1));
            return result;
        }

        private JsonObject WaitForPage()
        {
            // Navigation finishes on a later frame.
            Thread.Sleep(100);
            int start = Environment.TickCount;
            while (UiThread.Invoke(() => Frame.Page == null) && Environment.TickCount - start < 5000)
            {
                Thread.Sleep(50);
            }
            Thread.Sleep(200);
            return Settled();
        }

        // The state once something has focus: the dashboard gives focus a
        // few frames after a page or section is shown.
        private JsonObject Settled()
        {
            int start = Environment.TickCount;
            JsonObject state;
            while (true)
            {
                Thread.Sleep(50);
                state = UiThread.Invoke(() => State());
                // A section shown for the first time is made a few frames on, its waiting view focused meanwhile.
                if (UiThread.Invoke(() => Focused() != null && !Shell.IsBuilding) ||
                    Environment.TickCount - start > 5000)
                {
                    return state;
                }
            }
        }

        private static IInputElement Focused()
        {
            TopLevel top = TopLevel.GetTopLevel(Frame);
            return top != null && top.FocusManager != null ? top.FocusManager.GetFocusedElement() : null;
        }

        private static TileGrid FocusedGrid()
        {
            Visual element = Focused() as Visual;
            while (element != null && !(element is TileGrid))
            {
                element = element.GetVisualParent();
            }
            return (TileGrid)element;
        }

        /// <summary>
        /// Counts Avalonia's layout work by the control's type, from the
        /// Layout area's verbose log: each measure, arrange, and
        /// invalidation of either; and the texts of the TextBlocks measured.
        /// </summary>
        private sealed class LayoutCounter : Avalonia.Logging.ILogSink
        {
            private readonly Dictionary<string, int> counts = new Dictionary<string, int>();
            private readonly Dictionary<string, int> texts = new Dictionary<string, int>();
            private Avalonia.Logging.ILogSink previous;

            public void Install()
            {
                previous = Avalonia.Logging.Logger.Sink;
                Avalonia.Logging.Logger.Sink = this;
            }

            public void Remove()
            {
                Avalonia.Logging.Logger.Sink = previous;
            }

            public bool IsEnabled(Avalonia.Logging.LogEventLevel level, string area)
            {
                return area == "Layout" || (previous != null && previous.IsEnabled(level, area));
            }

            public void Log(Avalonia.Logging.LogEventLevel level, string area, object source, string messageTemplate)
            {
                Log(level, area, source, messageTemplate, null);
            }

            public void Log(Avalonia.Logging.LogEventLevel level, string area, object source, string messageTemplate, params object[] propertyValues)
            {
                if (area != "Layout")
                {
                    if (previous != null && previous.IsEnabled(level, area))
                    {
                        previous.Log(level, area, source, messageTemplate, propertyValues);
                    }
                    return;
                }
                string what = messageTemplate.StartsWith("Measure") ? "measure" : messageTemplate.StartsWith("Arrange") ? "arrange"
                    : messageTemplate.Contains("measure") ? "invalidateMeasure" : "invalidateArrange";
                string key = what + " " + (source != null ? source.GetType().Name : "?");
                int n;
                counts.TryGetValue(key, out n);
                counts[key] = n + 1;
                TextBlock text = source as TextBlock;
                if (text != null && what == "measure")
                {
                    string t = (text.Text ?? "").Length > 24 ? text.Text.Substring(0, 24) : text.Text ?? "";
                    texts.TryGetValue(t, out n);
                    texts[t] = n + 1;
                }
            }

            public JsonObject Report()
            {
                JsonObject report = new JsonObject();
                foreach (KeyValuePair<string, int> pair in counts.OrderByDescending(p => p.Value).Take(40))
                {
                    report.Add(pair.Key, pair.Value);
                }
                JsonObject measured = new JsonObject();
                foreach (KeyValuePair<string, int> pair in texts.OrderByDescending(p => p.Value).Take(30))
                {
                    measured.Add(pair.Key, pair.Value);
                }
                report.Add("texts", measured);
                return report;
            }
        }

        /// <summary>Counts frames presented and times the gaps between them, on the UI thread.</summary>
        private sealed class FrameTimer
        {
            private readonly List<int> gaps = new List<int>();
            private int last;
            private int presented;
            private int ticks;
            private int stepped;
            private int stepMs;
            private int tilesMade;
            private int tileMakingMs;
            private long uiUs, waitUs, renderUs, beginUs;
            private uint vblanks, flips, missed;
            private int tilesReused, tilesKept;
            // Each tick's parts, in tenths of a millisecond: the last tick's UI jobs, wait for the render, the render
            // start, the render itself, and whether it presented.
            private readonly List<string> trace = new List<string>();
            private long tickUi, tickWait, tickBegin, tickRender;
            private long textMeasure, textArrange;
            private int textMeasures, textArranges, textCreates;
            private long textCreate;
            private int gen0, gen1;
            private long allocated;
            private TimeSpan pauses;
            private volatile bool finished;

            /// <summary>Done once a frame until it returns false or Steps are done.</summary>
            public Func<bool> Step;
            public int Steps;
            /// <summary>Milliseconds from one step to the next, as a held D-pad repeats (180); 0 for every frame.</summary>
            public int IntervalMs;
            private int nextStep;

            public bool Finished { get { return finished; } }

            public void Start()
            {
                last = Environment.TickCount;
                presented = XboxApp.Presented;
                tilesMade = TileGrid.TilesMade;
                tileMakingMs = TileGrid.TileMakingMs;
                tilesReused = TileGrid.TilesReused;
                tilesKept = TileGrid.TilesKept;
                uiUs = XboxApp.UiMicroseconds;
                beginUs = XboxApp.BeginMicroseconds;
                var display = XboxApp.Gpu.DisplayStats();
                vblanks = display.Vblanks;
                flips = display.Flips;
                missed = display.Missed;
                waitUs = XboxApp.WaitMicroseconds;
                renderUs = XboxApp.RenderMicroseconds;
                tickUi = uiUs;
                tickWait = waitUs;
                tickBegin = beginUs;
                tickRender = renderUs;
                textMeasure = TextLabel.MeasureTicks;
                textArrange = TextLabel.ArrangeTicks;
                textMeasures = TextLabel.Measures;
                textArranges = TextLabel.Arranges;
                textCreate = TextLabel.CreateTicks;
                textCreates = TextLabel.Creates;
                TextLabel.SlowestTicks = 0;
                gen0 = GC.CollectionCount(0);
                gen1 = GC.CollectionCount(1);
                allocated = GC.GetAllocatedBytesForCurrentThread();
                pauses = GC.GetTotalPauseDuration();
                XboxApp.Frame += OnFrame;
            }

            public void Stop()
            {
                XboxApp.Frame -= OnFrame;
                finished = true;
            }

            private void OnFrame()
            {
                ticks++;
                int now = Environment.TickCount;
                int shown = XboxApp.Presented;
                if (trace.Count < 200)
                {
                    long ui = XboxApp.UiMicroseconds, wait = XboxApp.WaitMicroseconds;
                    long begin = XboxApp.BeginMicroseconds, render = XboxApp.RenderMicroseconds;
                    trace.Add(string.Format("{0}/{1}/{2}/{3}{4}", (ui - tickUi) / 100, (wait - tickWait) / 100,
                        (begin - tickBegin) / 100, (render - tickRender) / 100, shown != presented ? "" : "-"));
                    tickUi = ui;
                    tickWait = wait;
                    tickBegin = begin;
                    tickRender = render;
                }
                if (shown != presented)
                {
                    presented = shown;
                    gaps.Add(now - last);
                    last = now;
                }
                if (Step != null && !finished && (IntervalMs == 0 || now - nextStep >= 0))
                {
                    nextStep = now + IntervalMs;
                    int stepping = Environment.TickCount;
                    UiIdle.Input();
                    long stepStart = System.Diagnostics.Stopwatch.GetTimestamp();
                    bool more = stepped < Steps && Step();
                    stepMs += Environment.TickCount - stepping;
                    // The step's own work, then the layout it asks for, done here to time it (the frame's own pass
                    // then finds nothing to do).
                    long stepDone = System.Diagnostics.Stopwatch.GetTimestamp();
                    XboxApp.Window.UpdateLayout();
                    if (trace.Count > 0)
                    {
                        trace[trace.Count - 1] += string.Format(" s{0}l{1}",
                            (long)System.Diagnostics.Stopwatch.GetElapsedTime(stepStart, stepDone).TotalMicroseconds / 100,
                            (long)System.Diagnostics.Stopwatch.GetElapsedTime(stepDone).TotalMicroseconds / 100);
                    }
                    if (!more)
                    {
                        finished = true;
                    }
                    else
                    {
                        stepped++;
                    }
                }
            }

            public JsonObject Result(int milliseconds)
            {
                List<int> sorted = gaps.OrderBy(g => g).ToList();
                return new JsonObject
                {
                    { "ms", milliseconds },
                    { "frames", gaps.Count },
                    { "ticks", ticks },
                    { "fps", milliseconds > 0 ? gaps.Count * 1000.0 / milliseconds : 0 },
                    { "steps", stepped },
                    { "frameMsAverage", gaps.Count > 0 ? gaps.Average() : 0 },
                    { "frameMsMedian", sorted.Count > 0 ? sorted[sorted.Count / 2] : 0 },
                    { "frameMs95", sorted.Count > 0 ? sorted[Math.Min(sorted.Count - 1, sorted.Count * 95 / 100)] : 0 },
                    { "frameMsMax", sorted.Count > 0 ? sorted[sorted.Count - 1] : 0 },
                    { "framesOver50ms", gaps.Count(g => g > 50) },
                    { "uiMsPerTick", ticks > 0 ? (XboxApp.UiMicroseconds - uiUs) / 1000.0 / ticks : 0 },
                    { "waitMsPerTick", ticks > 0 ? (XboxApp.WaitMicroseconds - waitUs) / 1000.0 / ticks : 0 },
                    { "beginMsPerTick", ticks > 0 ? (XboxApp.BeginMicroseconds - beginUs) / 1000.0 / ticks : 0 },
                    { "vblanks", (long)(XboxApp.Gpu.DisplayStats().Vblanks - vblanks) },
                    { "flips", (long)(XboxApp.Gpu.DisplayStats().Flips - flips) },
                    { "missed", (long)(XboxApp.Gpu.DisplayStats().Missed - missed) },
                    { "renderMsPerTick", ticks > 0 ? (XboxApp.RenderMicroseconds - renderUs) / 1000.0 / ticks : 0 },
                    // The steps' own work (a press's handler), and of it the tiles made.
                    { "stepMs", stepMs },
                    { "tilesMade", TileGrid.TilesMade - tilesMade },
                    { "tileMakingMs", TileGrid.TileMakingMs - tileMakingMs },
                    { "tilesReused", TileGrid.TilesReused - tilesReused },
                    { "tilesKept", TileGrid.TilesKept - tilesKept },
                    { "tilesMadeAhead", TileGrid.TilesMadeAhead },
                    // Each gap between frames presented, for a histogram: steps of a vertical blank mean the frames wait for it.
                    { "gaps", string.Join(",", gaps.Take(400).Select(g => g.ToString()).ToArray()) },
                    // Each tick: ui/wait/begin/render in tenths of a millisecond, "-" when it presented nothing.
                    { "trace", string.Join(" ", trace.ToArray()) },
                    // TextLabels' measures and arranges: how many, and their milliseconds.
                    { "textMeasures", TextLabel.Measures - textMeasures },
                    { "textMeasureMs", (TextLabel.MeasureTicks - textMeasure) * 1000.0 / System.Diagnostics.Stopwatch.Frequency },
                    // The garbage collector's work meanwhile: collections of the nursery and of everything, the UI
                    // thread's allocations, and the time the collections paused the title.
                    { "gen0", GC.CollectionCount(0) - gen0 },
                    { "gen1", GC.CollectionCount(1) - gen1 },
                    { "allocatedKb", (GC.GetAllocatedBytesForCurrentThread() - allocated) / 1024 },
                    { "gcPauseMs", (GC.GetTotalPauseDuration() - pauses).TotalMilliseconds },
                    { "textCreates", TextLabel.Creates - textCreates },
                    { "textCreateMs", (TextLabel.CreateTicks - textCreate) * 1000.0 / System.Diagnostics.Stopwatch.Frequency },
                    { "textSlowest", TextLabel.Slowest ?? "" },
                    { "textArranges", TextLabel.Arranges - textArranges },
                    { "textArrangeMs", (TextLabel.ArrangeTicks - textArrange) * 1000.0 / System.Diagnostics.Stopwatch.Frequency },
                };
            }
        }
    }
}
