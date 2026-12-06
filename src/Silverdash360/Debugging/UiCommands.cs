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
        private static IList<IDashboardModule> Modules { get { return Dashboard.Modules; } }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("ui.state", "", "The page, the hub's section, and the focused control and selection.", r => UiThread.Invoke(() => State()));
            commands.Add("ui.section", "<index|header>", "Shows a hub section.", Section);
            commands.Add("ui.navigate", "<hub|search|storage|theme|theme-editor|welcome|language|system|files [path] [pick]|shelf <header>|title <key>>", "Goes to a page.", Navigate);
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
            commands.Add("ui.fps", "[ms]", "Frames drawn over a time (2000 ms by default).", Fps);
            commands.Add("ui.scroll", "<steps> [up|down|left|right] [interval ms]",
                         "Moves the focused grid's selection a step a frame, or one each interval (a held D-pad repeats each 180 ms), and times the frames.", Scroll);
            commands.Add("ui.timeline", "<button> [ms]",
                         "Presses a button and times what follows: the press's own work, the first frame, a page's arrival and the frames.", Timeline);
            commands.Add("ui.motion", "[name value]...", "The animation settings, changing any given.", MotionSettings);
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
                        case "pageDistance": AppFrame.PageDistance = double.Parse(value); break;
                        case "scrollMs": Motion.ScrollMs = int.Parse(value); break;
                        case "sectionMs": Motion.SectionMs = int.Parse(value); break;
                        case "sectionFade": Motion.SectionFade = bool.Parse(value); break;
                        case "wallpaperFadeMs": Motion.WallpaperFadeMs = int.Parse(value); break;
                        case "cacheWhileScrolling": Motion.CacheWhileScrolling = bool.Parse(value); break;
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
            };
        }

        private JsonObject Clips()
        {
            List<object> chain = new List<object>();
            Visual visual = FocusedGrid();
            if (visual is TileGrid grid && grid.SelectedIndex >= 0)
            {
                // The selected tile, the grid's deepest part that grows.
                foreach (Visual child in grid.GetVisualDescendants())
                {
                    if (child is Control c && c.ZIndex == 1 && c.RenderTransform != null)
                    {
                        visual = c;
                        break;
                    }
                }
            }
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
                HubPage page = Frame.Page as HubPage;
                if (page == null)
                {
                    throw new DebugException("The hub isn't shown.");
                }
                Hub hub = page.Hub;
                Control control;
                switch (part)
                {
                    case "wallpaper":
                        control = (Control)typeof(Hub).GetField("wallpaper", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(hub);
                        break;
                    case "headers": control = hub.Headers; break;
                    case "topright": control = hub.TopRight; break;
                    case "footer": control = hub.Footer; break;
                    // The footer's own grid: the status line (with the library's progress) left, the legend right.
                    case "status": control = (hub.Footer.Children[0] as Grid)?.Children[0] as Control; break;
                    case "legend": control = (hub.Footer.Children[0] as Grid)?.Children[1] as Control; break;
                    case "logo": control = hub.Logo; break;
                    case "grid": control = FocusedGrid(); break;
                    default: throw new DebugException("No part " + part + ".");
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
            HubPage hub = Frame.Page as HubPage;
            int section = hub != null ? hub.Hub.Current : -1;
            JsonObject state = new JsonObject
            {
                { "page", Frame.Page != null ? Frame.Page.GetType().Name : null },
                { "uri", Frame.Page != null ? Frame.Page.Address : null },
                { "canGoBack", Frame.CanGoBack },
                { "section", section },
                { "sectionHeader", section >= 0 ? Modules[section].Id : null },
                { "sectionTitle", section >= 0 ? Modules[section].Header : null },
                { "sections", Modules.Select(m => m.Id).ToList() },
            };
            LibraryModule shelf = section >= 0 ? Modules[section] as LibraryModule : null;
            if (shelf != null)
            {
                state.Add("listView", shelf.ListView);
            }
            state.Add("imagesPending", context.Images.Pending);
            // While the library is read, the footer's progress bar runs and every frame redraws it.
            state.Add("libraryProgress", context.Library.CurrentProgress != null ? context.Library.CurrentProgress.Text : null);
            object focused = Focused();
            state.Add("focused", focused != null ? focused.GetType().Name : null);
            state.Add("frames", XboxApp.Frames);
            state.Add("presented", XboxApp.Presented);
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
                HubPage hub = Hub();
                int index;
                if (!int.TryParse(which, out index))
                {
                    IDashboardModule module = Modules.FirstOrDefault(m => string.Equals(m.Id, which, StringComparison.OrdinalIgnoreCase));
                    index = module != null ? Modules.IndexOf(module) : -1;
                }
                if (index < 0 || index >= Modules.Count)
                {
                    throw new DebugException("No section " + which + ".");
                }
                hub.Hub.ShowSection(index);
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
                    case "hub": context.Navigate(new Uri(HubPage.Address, UriKind.Relative)); break;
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
            UiThread.Invoke(() => timer.Start());
            while (!timer.Finished && Environment.TickCount - began < 60000)
            {
                Thread.Sleep(20);
            }
            // Let the last animation settle into the frame times.
            Thread.Sleep(300);
            UiThread.Invoke(() => timer.Stop());
            JsonObject result = timer.Result(Environment.TickCount - began);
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
                if (UiThread.Invoke(() => Focused() != null && !(Frame.Page is HubPage && ((HubPage)Frame.Page).Hub.IsBuilding)) ||
                    Environment.TickCount - start > 5000)
                {
                    return state;
                }
            }
        }

        private static HubPage Hub()
        {
            HubPage hub = Frame.Page as HubPage;
            if (hub == null)
            {
                throw new DebugException("The hub isn't shown.");
            }
            return hub;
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
            private int tilesReused;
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
                uiUs = XboxApp.UiMicroseconds;
                beginUs = XboxApp.BeginMicroseconds;
                var display = XboxApp.Gpu.DisplayStats();
                vblanks = display.Vblanks;
                flips = display.Flips;
                missed = display.Missed;
                waitUs = XboxApp.WaitMicroseconds;
                renderUs = XboxApp.RenderMicroseconds;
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
                    bool more = stepped < Steps && Step();
                    stepMs += Environment.TickCount - stepping;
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
                    // Each gap between frames presented, for a histogram: steps of a vertical blank mean the frames wait for it.
                    { "gaps", string.Join(",", gaps.Take(400).Select(g => g.ToString()).ToArray()) },
                };
            }
        }
    }
}
