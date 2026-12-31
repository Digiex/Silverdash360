# Silverdash360 on Avalonia: what its UI needs (2026-12-06)

Silverdash360 (`src/Silverdash360`) is a Silverlight dashboard for the Xbox 360. On this branch it runs on Avalonia
alone: the Silverlight build (its project, `App.xaml`, the pages' `.xaml` and `.xaml.cs`, `LayoutCommands`,
and the tools that built, ran and released it) was taken out on 2026-12-07 and is on `master`, to port
from. This is what its UI uses, and what each piece maps to under Avalonia 12 on .NET 10 for the console (Digiex/dotnet-runtime-xenon) with the Xbox 360 ADK
(Digiex/Xbox360ADK): staged and run on the console already, in Avalonia but not tried here yet, or missing.

## The app's size and shape

- **About 33k lines of C#.** The UI is about 10.1k: pages 5.1k, controls 2.8k, hub modules 2.0k. Services are 14.9k,
  the debug server 3.8k, the native layer 1.1k.
- **17 XAML files, 560 lines in all.** Every page is a thin shell; the views are built in code.
- **The heaviest screens:** the hub (`HubPage`, 885 lines: sections, every hub animation, the wallpaper crossfade);
  the system settings (719); the file browser (591); a title's page (547); the theme editor (418).

**It's an easy UI to port.** There are no bindings, converters, `INotifyPropertyChanged`, data templates, control
templates, styles, merged dictionaries or visual states. Pages set `.Text` and `.Source` themselves, and services
raise plain C# events. The tiles come from C# factories (`ITileTemplate`) that return a Grid.

## Element by element

| Silverdash uses | Avalonia | Here |
|---|---|---|
| Grid, StackPanel, Canvas, Border, TextBlock, Image, Rectangle, Ellipse, ContentControl | the same names | run (the ADK's AvaloniaBench; Canvas, Image and Ellipse in `dots` and `tiles`) |
| SolidColorBrush, LinearGradientBrush, RadialGradientBrush | the same | linear run; radial not tried |
| TranslateTransform, ScaleTransform | the same | translate run |
| `Clip` with a RectangleGeometry | `Clip` with a RectangleGeometry, or `ClipToBounds` | run (`tiles`) |
| Storyboards in code on `TranslateTransform.X/Y` and `Opacity`, `ExponentialEase` (EaseOut, exponent 5) | `Animation` with key frames, or `Transitions`; Avalonia's `ExponentialEaseOut` is 1 - 2^(-10t), so exponent 5 needs a small `Easing` of its own | animations of `TranslateTransform` and `Opacity` run (spin, slide, fade) |
| `CacheMode = BitmapCache` while grids scroll and sections fade | `Visual.CacheMode = new BitmapCache()`, the same API (Avalonia 12) | `tiles-cached` (the ADK's `docs/console-runs.md`) |
| `CompositionTarget.Rendering` as an idle-work scheduler (`UiIdle`, 30 ms budget) | `TopLevel.RequestAnimationFrame`, or a dispatcher job at `Background` priority | not tried |
| `DispatcherTimer` (9 of them), `Dispatcher.BeginInvoke` | `DispatcherTimer`, `Dispatcher.UIThread.Post` | `Post` run |
| `BitmapImage.SetSource(MemoryStream)` of PNG and JPEG; an LRU cache of 400 images and 6 Mpixels | `new Bitmap(stream)`, or `Bitmap.DecodeToWidth` to decode small; Avalonia's can decode on any thread | run (`tiles`: JPEGs decoded on a thread of their own, 6 ms each) |
| `WriteableBitmap` built from raw RGB; `.Pixels` read for palettes | `WriteableBitmap` and `Lock()` | WriteableBitmap run (the bench's frame) |
| `WriteableBitmap.Render(element)` (colour sampling, debug screenshots) | `RenderTargetBitmap`; debug screenshots read the frame back from the GPU (`XsdkGpu.CaptureNext`) | screenshots run (`ui.screenshot`) |
| Custom fonts: embedded TTFs per language (Latin, Noto Sans SC), system Segoe Xbox | the ADK's `AppFonts`: font files in `Fonts\`, CJK fonts read when needed | run: Noto Sans and Noto Sans SC/JP/KR ("Fonts" below) |
| `GamePadButtonDown`, `GamePadThumbStickMoved`, `GamePadTriggerMoved` on the focused control | routed events of the ADK's `library/Adk360.Platform/GamePad.cs`, raised by its `GamePadInput` | run (`grid`) |
| Hand-made ellipsis | `TextTrimming` | — |
| The `core:Strings.Key` attached property, resx in 24 languages | an attached property of its own; resx works the same | resources not tried |
| Theme: brushes in `App.xaml` changed in place | `Application.Resources` brushes changed in place, or dynamic resources | not tried |

## What needs work of its own

1. **TileGrid** (870 lines), the core of every screen: a virtualized surface of tiles on a Canvas, moved by a
   TranslateTransform in 150 ms eased steps, with its own selection (a ScaleTransform set directly), tile reuse by
   key, D-pad and stick navigation with repeat. It ports almost line for line (Canvas, TranslateTransform, Clip,
   ScaleTransform), so it's the first thing to bring over and measure. Its Canvas is wider than its view: Avalonia
   centres such a child when its alignment is Stretch, so it needs Left and Top. **Ported:** the ADK's
   `library/Adk360.Controls/TileGrid.cs`, with the parts of `Motion` and `UiIdle` it uses. Its head comment lists what
   differs from Silverdash's. Run so far (the `grid` scene): horizontal, two lines, with focus, the D-pad, the stick,
   the triggers and A. Since run (the `hub` scene): a vertical list with `TileWidth = 0`, and `EdgeReached` moving to
   the next section. Not run yet:
   - new `Items` reusing tiles by `TileKey`;
   - `ShowItems`;
   - `EdgeReached`;
   - focus moving away from the grid.
2. **Input.** Silverdash takes the Xbox runtime's routed events `GamePadButtonDown`, `GamePadThumbStickMoved` and
   `GamePadTriggerMoved`, delivered to the focused control. The first Avalonia platform here turned the controller
   into keys (the D-pad to Tab and Shift+Tab). A port wants the same three events as Avalonia routed events, raised
   from the controller poll on the focused element. Focus moves are done by hand already (`FocusHelper`,
   `EdgeReached`), which suits Avalonia's `Focus()`. **Done:** the ADK's `library/Adk360.Platform/GamePad.cs` has the
   four events (`GamePad.ButtonDownEvent`, `ButtonUpEvent`, `ThumbStickMovedEvent`, `TriggerMovedEvent`), taken with
   `AddHandler`, with Silverlight's argument names. Its `GamePadInput` turns a state polled once a frame into them on
   the focused element. Polled from the console's controllers, the state came at first from `xenon_pad_state`
   (dotnet-runtime-xenon's `src/mono/xsdk/tests/xenon_display.c`), controller 0 only; the ADK now reads all four
   through XAM's `XamInputGetState` (`GamePadInputs`), each event's `UserIndex` saying which, so any controller drives
   the dashboard as on Silverlight, which never filtered on `PlayerIndex`. A held D-pad direction repeats its down after 350
   ms, then every 180 ms. Silverlight's runtime repeated it too; Silverdash has no repeat of its own. Its hub's edge
   cooldown (`HubPage.OnModuleEdge`) is there so that "holding the D-pad" runs to a shelf's end and stops, and its
   debug server presses a button again and again "as a held button repeats" (`UiCommands`). The runtime's own timings
   aren't known; 350 and 180 ms are this port's. The first repeat comes within the hub's 400 ms cooldown, so that a
   hold stops at a shelf's end (`hub` checks it: 4 edge pushes held back). TileGrid's stick waits 400 ms before its
   first repeat, as Silverdash's does, so a stick held from a shelf's second-last tile can still cross on that repeat,
   as it could in Silverdash.
3. **Pages and navigation.** 16 `XboxApplicationPage`s in an `XboxApplicationFrame`, navigated by URI with query
   strings, recreated on each visit, with B as back and custom transitions (`Microsoft.Xbox.Transitions`). The
   navigation already goes through one place (`DashboardContext.Navigate`). Under Avalonia: a ContentControl and a
   back stack of its own, page factories by path, and `TransitioningContentControl` or the existing slide and fade.
4. **Media.** `MediaElement` inside `xbox:MediaTransport`, by URI, fed by Silverdash's own loopback HTTP server (mp3,
   wma, m4a, wmv, asf, mp4, mov). Avalonia has no media element. Under the ADK: `MediaPlayer` (`adkmedia.dll`, FFmpeg,
   loaded only when the player opens) and `VideoView`, opening the file's device path or the media server's URL
   directly; done (below).
5. **Text entry.** Its own `OnScreenKeyboard` (a TileGrid) ports with TileGrid. The system keyboard comes from XNA's
   `SoftwareKeyboardInput`; here that's `XamShowKeyboardUI` through P/Invoke.
6. **The native layer.** 68 imports from `xam.xex` and 41 from `xboxkrnl.exe` (content enumeration, `XamReadTile`,
   sign-in, launching titles, XConfig, display mode). They stay as they are: since dotnet-runtime-xenon 1e6eb8184 a
   `[DllImport("xam.xex", EntryPoint = "#N")]` (or `xboxkrnl.exe`, or a DLL beside the title) resolves by ordinal
   through `XexGetModuleHandle` and `XexGetProcedureAddress`, loading a DLL that isn't loaded yet from `GAME:\`
   (the fork's `src/mono/xsdk/README.md`, "P/Invoke"). Also `NativeBuffer` and `DebugLog`, copied from the
   Silverlight360 SDK's `library/Silverlight360.Common` into `src/Silverdash360/Common`.
7. **Networking.** Raw Winsock through P/Invoke, its own HTTP client, SSDP, an FTP server and `https360.dll` for TLS.
   .NET's sockets run here (dotnet-runtime-xenon's `src/mono/xsdk/tests/Sockets.cs` and `Tls.cs`), so these can move
   to `System.Net.Sockets` and `SslStream`. HTTPS has moved (2026-12-07). `Compat\Https.cs` is Silverlight360.Https's
   client over .NET's `HttpClient`, with TLS from the OpenSSL the host already links. The package has no
   `https360.dll` (1.7 MB, loaded during startup), and Mozilla's roots are staged as `ssl\cert.pem`, where OpenSSL
   looks. This needed xsdk's sockets to stop passing the console flags (xsdk docs/HARDWARE.md, "The console's recv
   takes no flags"). On the devkit, example.com answers 200.

## Background load as Silverdash has it

- 21 threads of its own (library, images, FTP, the media server, network settings, the disc, the debug server) and
  `ThreadPool` work handed back through `Dispatcher.BeginInvoke`.
- Images: two reader threads, the decoding batched onto the UI thread in idle time (`UiIdle`).
- `UiIdle.WaitWhileMoving` holds background threads back while the user is giving input.
- XML (XDocument) for DLNA and Marketplace art, and a hand-written JSON reader.

On this runtime two findings from AvaloniaBench apply (dotnet-runtime-xenon's `src/mono/xsdk/CONSOLE.md`, "UI under
background load"):
- Background threads are pinned to a hardware thread where Skia's band workers also run; the band pool no longer waits
  for a worker that a busy thread holds up.
- Collections whose arrays pass 8000 bytes, built and dropped by background work, make every nursery collection
  promote their young contents (tens of ms a pause on Xenon). Background code should keep big collections and clear
  them.

## Order of work

1. TileGrid's scrolling as a bench scene: a grid of cover tiles, moved in 150 ms eased steps as the D-pad would, with
   tiles realized and recycled as they scroll in, under a Silverdash-like load (image decoding plus the catalogue
   work). Done: `tiles`.
2. Gamepad routed events in XsdkPlatform, and TileGrid itself ported with them. Done: `grid` (the ADK's
   `docs/console-runs.md`, "TileGrid ported").
3. The hub's section slide and the wallpaper crossfade. Done: `hub` (`library/Adk360.Controls/Hub.cs`; the ADK's
   `docs/console-runs.md`, "The hub ported"). Left out of the port: the profile, clock, logo swap, progress bar,
   legend and the dashboard's services. Every wallpaper is made before the hub shows, where Silverdash decodes them in
   idle time and waits for one that isn't. A section is any control with a TileGrid to focus (`HubSection`);
   FocusHelper is ported with it.
4. Pages, navigation and transitions; then the native layer, page by page. Pages and navigation done: `pages`
   (`library/Adk360.Controls/Pages.cs`; the ADK's `docs/console-runs.md`, "Pages and navigation"). The frame
   (`PageFrame`) has a back stack of addresses and makes pages from factories by path, again on each visit, with the
   query string. B that no page takes goes back, and the first page stays. It plays Silverdash's own page transition:
   a 150 ms slide of 30 px with a fade up from 0.3, and the page going taken away at once. `BackSelection` is ported,
   and the hub's sections outlive its pages as they do in Silverdash: `Hub`'s section is static, and it takes its
   sections' edges while it's shown. The pages themselves are stand-ins (a title's page, settings groups); porting
   Silverdash's own pages needs the native layer.
5. The app itself: `src/Silverdash360`, which builds `Silverdash360.dll` (the assembly releases have always
   had: the Silverlight build's updater installs only a zip with it, and plugins reference it). It compiles the app's `Native`, `Model`, `Core` and `Services`
   folders, listed by folder (by link until 2026-12-13, when the project was `src/Silverdash360.Avalonia`). Until the Silverlight build was taken out, a shared file changed for this build under
   `#if AVALONIA`; those blocks are resolved now (`Strings.Key` and the SDK's fonts and controls are gone; `Languages` reads the console's language
   and locale from XAM, `XamGetLanguage` and `XamGetLocale`, where the SDK's `RuntimeHelpers` gave them). What the services
   took from Silverlight comes from `Compat\`: `Color`, `ImageSource`, `BitmapImage` and `WriteableBitmap` (its
   `Pixels` premultiplied ARGB as Silverlight's, turned to Avalonia's BGRA on `Invalidate`), `DispatcherTimer`,
   `Deployment.Current.Dispatcher`, `CompositionTarget.Rendering` (the ADK's `XboxApp.Frame`) and
   `Application.GetResourceStream` for a file in a zip. `Controls\Theme.cs` is Silverdash's `Theme` on Avalonia's
   brushes, the page background a `Theme.PageBackground` brush instead of `App.xaml`'s; a wallpaper's colours come
   from the image scaled down with `CreateScaledBitmap`. For now the app is `NativeCheck`, which runs only calls that
   read (the language and strings, system info, who's signed in, the drives, every content package, where app storage
   is) and a theme's colours from a picture, each PASS or FAIL on screen and in the log. Build it with the ADK's
   `tools\Build-XboxApp.ps1 -Project src\Silverdash360\Silverdash360.csproj`. Not run under this
   build yet: anything that writes (console and network settings, updates, the self-install, the FTP and debug servers,
   launching titles).
6. The UI, in place. On this branch the Silverlight build is no longer kept working: a file the port reaches is
   changed to Avalonia where it is, in `src/Silverdash360`, and `Silverdash360.csproj` lists it. What other
   apps could use goes into the ADK instead. Done so far:
   - `Controls`: `Theme` (its brushes are the ADK's `Palette`'s, so a theme recolours the kit's controls), `Covers`,
     and `Tiles` with the title's cover tile and `TileKeys`. The row, letter and mixed templates and the selection
     moved to the ADK (`library/Adk360.Controls/Tiles.cs`). `TileGrid`, `FocusHelper`, `Motion`, `Marquee`,
     `ButtonLegend`, `BackSelection` and `OnScreenKeyboard` are gone: the ADK's ports replace them.
   - `Modules`: all of them (Home, the games and apps shelves, Media, Profile, Settings), with `DashboardContext`,
     `ShelfOptions` and `BasicSettings`. A module gives the hub its `Grid`.
   - `Pages`: every page, its layout in `X.axaml` and the rest (state, handlers, navigation) in `X.axaml.cs` (`X.cs` until 2026-12-13), as the
     `.xaml` and `.xaml.cs` files on `master` were; Avalonia compiles the XAML to IL at build time (XamlIl), and the
     constructor calls `InitializeComponent()`. Until 2026-12-10 the layouts were code (`X.Layout.cs`, an
     `InitializeLayout()` building the tree); below, "XAML layouts", has what changed and the measurements. The hub's
     home, profile, media and settings views are XAML too (`Modules/HomeView`, `ProfileView`, `MenuList`). What stays
     code is what a setting or the data shapes: the library's grid (its tile size and lines follow the view setting),
     the tiles the grids make (`Tiles`) and the rows a page fills from a list. `PageChrome.Asset` reads a picture of
     the package's `Assets`.
   - `Pages/HubPage.axaml.cs`: the ADK's `Hub` with the modules as sections, and around it the profile and clock, the logo
     swap, the status line, the library's progress bar, the section's legend, the theme's wallpapers (decoded while the
     user is quiet), sections redrawn when the library or theme changes, sections built ahead out of sight
     (`Hub.Prebuild`), and the welcome, update and display-trial checks. The ADK's `Hub` has slots for these
     (`TopRight`, `Footer`, `Logo`, brushes, `SectionShown`, `ShowWallpaper`).
   - **Playback** (2026-12-08): `PlayerPage` plays music and video with the ADK's `MediaPlayer` and `VideoView`
     (`<Adk360Media>true</Adk360Media>` packages `adkmedia.dll` and its LGPL notices). It opens what
     `IMediaSource.PlayerSource` gives: the file's device path (`/Device/Harddisk0/Partition1/...`) for the drives and
     downloaded videos, the server's own URL for DLNA; Silverdash's loopback HTTP server is now only for pictures. A
     plays and pauses, LB/RB and the D-pad seek 10 s, X/Y go back and on, the queue moves on at the end; the details and
     a time bar sit on a dark gradient and fade out 4 s into a video. Formats: mp3, m4a, aac, flac, ogg, opus, wav, ac3,
     wma, mka, aif/aiff, caf, dts; mp4, m4v, mov, mkv, webm, avi, ts, m2ts, mpg, vob, wmv, asf, flv, ogv, 3gp (h264,
     hevc, mpeg-4, mpeg-1/2, vp8/9, wmv 7/8/9, vc-1, flv, mjpeg, theora; FFmpeg-xenon 17dc4b7 added the Windows Media
     set, so WMV, WMA and ASF play again as they did in Silverlight). RealMedia (.rm, .rmvb, .ra) is listed but says
     the Xbox 360 can't play it. Pictures show in `PicturePage` (fetched by HTTP, decoded off the UI thread). `MediaCommands` is back
     (`media.state` reports the player's state, position, codecs and frame counts; new `media.control
     pause|play|seek <ms>`), without the disc commands. Seen in xenia: an 854x480 h264/aac mp4 from Hdd1 plays with
     no dropped frames, moves on to the next, pauses and seeks; the same over HTTP from `tests/dlna_server.py`; a .wmv
     (wmv2/wmav2 in ASF) plays with no dropped frames and a .wma as music; leaving the page stops it; `run_tests.py --suite media` passes (4). Not tried on a console.
   - The debug server has no `LayoutCommands` (Silverlight's, on `master`); `ui.press` raises the button's routed
     event on the focused control.
   - Seen in xenia (2026-12-06): every page opens and goes back; the media section lists its sources; the theme
     editor's swatches preview and B puts the colour back; the files page walks the drives. System settings can't
     read the console's settings in xenia (`XConfig.DisplayDiscovery`, XAM ordinal 638, isn't there).
   - The app (`Program.cs`) makes the services as the Silverlight build's `App.StartDashboard` did, and the pages in the
     ADK's `AppFrame`; an address with no Avalonia page yet says so on the status line. `--native-check` runs
     `NativeCheck` instead. The log has a heartbeat every 5 s (frames run and presented).

   Run in xenia (2026-12-06): the library reads (25 titles, 24 of them apps, as xenia has them), the games shelf
   says it has none, the apps shelf shows the one installed app (the shelf's default filter), and a change on screen
   presents. Not yet on a console.

## Measured against the Silverlight build (2026-12-06)

Both builds on the devkit (192.168.11.237; the title answers on 192.168.11.236), the same library (2439 packages,
300 titles), `tests/run_tests.py --suite performance`. Silverlight: master (30d643f) built with `tools/Build.ps1 -Debug`
and its native images; Avalonia: this branch (7f1cf58). Results: `Work/perf/silverlight-devkit-2.json` and
`avalonia-devkit-1.json` beside the repos.

| | Silverlight | Avalonia |
|---|---|---|
| Scrolling the games shelf: average frame, 95th percentile, frames over 50 ms | 33 ms, 89 ms, 10 | 53 ms, 94 ms, 51 |
| Scrolling the apps shelf | 24 ms, 57 ms, 7 | 54 ms, 82 ms, 13 |
| A move on a shelf: first frame after the press | 17 ms | 34 ms |
| LB to the next section: handler, first frame, longest frame | 17, 30, 58 ms | 55, 89, 180 ms |
| A on a title: first frame, its page ready | 16, 502 ms | 106, 191 ms |
| B back to the hub: first frame, ready | 16, 432 ms | 162, 186 ms |
| A title's page, opened and shown (`ui.titlePage.open.ms`) | 679 ms | 518 ms |
| Reading the library again (`library.refresh.ms`) | 25.0 s | 12.2 s |
| Managed memory after a collection | 4.7 MB | 17.6 MB |

How the frames are timed differs: Silverlight's `CompositionTarget.Rendering` comes every frame, Avalonia's
`XboxApp.Presented` only when something changed (so its idle "fps" is 0). Scrolling, both are drawing every frame.

So the Avalonia build opens and leaves pages two to three times sooner, and reads the library in half the time, but
scrolls at about 19 fps where Silverlight gets 30 to 40, and its first frame after a press comes a frame or more later.
The scrolling is what's left to match.

**Since then (2026-12-08, devkit, 1080p):** the shelves scroll faster than Silverlight's once warm. A 40-step
`ui.scroll` averages 12–16 ms a frame on games and 17–18 ms on apps. The runtime now turns its resolved AOT calls into
direct branches (the fork's CONSOLE.md, "AOT calls as direct branches"); without that, it's 13–16 and 18–19 ms. The
first pass over a shelf is still slower, about 40 ms a frame: that's where its tiles are made, about 10 ms each.
Memory after going through every section: 22 MB managed after a collection, 253 MB of the console's memory still
free (`memory`).

**Later on 2026-12-08:** the kit's TileGrid no longer raises the selected tile with ZIndex when its growth fits the
spacing, as on all of Silverdash's shelves. A ZIndex change made Avalonia re-add every tile's composition visual (the
ADK's `docs/console-runs.md`, "Tiles raised only when they reach a neighbour"). Warm, games went from 21–25 to 15–17
ms a frame and apps from 17–18 to 14–15, A/B'd in one session.

Covers decoded on the image readers' threads instead of on the UI thread when it's quiet (`ImageService`, through
`UiIdle`) were tried and left out. In a profile of a scroll through the games the decode was a fifth of the UI thread.
Moved off it, the first pass after the section shows got slower: 40.6–40.8 ms a frame right and 32.1 left, against
34.6–34.9 and 21.4–25.1. That's two runs each, same session. The readers' decodes compete with the UI thread for
the CPU, and covers arriving mid-scroll are drawn then. The warm scroll didn't change.

The image cache kept 120 images. On the games shelf that was the limit, not the pixels: 120 icons and covers came
to 3.7 Mpixels of the 4 allowed, so coming back along the shelf decoded them again (the `images` debug command counts
decodes). It now keeps 400 images and 6 Mpixels (24 MB). Four 40-step passes over games: 243 decodes instead of
275, and the second and third passes 17.9 and 16.3 ms a frame instead of 20.8 and 17.5. The first pass (33.6 ms) is
unchanged, and 264 MB of the console's memory was still free afterwards.

**Pages (2026-12-08).** The hub is kept between visits: the kit's frame keeps a page marked `KeepWhenLeft`
hidden when it's left (the ADK's `docs/console-runs.md`, "A page kept in the frame when left"), and the app's factory
returns the same `HubPage` until the theme changes. B back to the hub: first frame 31 ms, ready about 165 (it was
155-181 and about 200 that morning; Silverlight: 16 and 432). A on a title: first frame 93 ms (was 120; Silverlight
16, ready 502). `PageChrome.Asset` keeps the bitmaps it loads: the hub's Digiex logo was read and decoded on each
visit. The performance suite that day, before this: games scrolled at 25.9 ms a frame (95th percentile 63 ms) and
apps at 27.2 (64 ms), against Silverlight's 33 (89) and 24 (57).


## Startup (2026-12-07)

`Silverdash360` is built ahead of time (Xbox360ADK `tools\Build-XboxApp.ps1`; with a kit before 1.4.0, `-Aot` after it). `aot-assemblies.txt`
beside the project lists the assemblies compiled, and `app.aotprofile` the methods: it was recorded on the devkit
over a run through every section, a title's page and the hub's pages (Xbox360ADK docs\aot.md, "Compiled from a
profile").

**From the kit's 1.4.0 (2026-12-29)** a Release build is compiled ahead of time by itself, and the runtime's and the
kit's assemblies, their images and the host are packed inside `default.xex`, behind a small stub the console starts
(the kit's `Adk360SingleFile`, docs\aot.md "One file"): the package is 79 files and 52 MB where 1.0.0's was 189 and
80 MB. Silverdash360's own assemblies and image stay in files, so an update and the plugins work as before. An update
from 1.0.0 leaves that version's images beside the new build (`ni.txt` still names them, so the updater keeps them);
the host uses the ones in `default.xex` and says how many it passed over.

**The build is `-Aot`, its images in `.ni.dll` files beside the host** (since 2026-12-10): it needs no WSL, only the
kit and xenia (or a devkit) to compile in, and its host can load native images made later, such as a shell plugin's
compiled on the console (Xbox360ADK docs\aot.md, "Compiling on the console"), as `Shells/PluginImages.cs` has
them compiled. `-Aot -NoDll` links the images into
`default.xex` instead, in WSL against the runtime built from source; it reaches the hub about 0.3 s sooner ("XAML layouts",
below, has both) and is what the table below was measured with, before 2026-12-10. From the launch to the hub's
first frame, on the devkit:

| build | launch to hub |
|---|---|
| JIT | 18.4 s |
| AOT from the profile | 5.1–5.3 s |
| AOT, Skia's unused entry points left out, Silverlight's splash | 5.4–5.6 s |
| and HTTPS through HttpClient, no https360.dll | 5.15–5.45 s (covers in by 5.6–5.7 s, from 5.9–10.8) |
| Noto Sans (385 KB read at the start), at 1080p | 5.82–5.89 s |
| and the fonts read on a thread of their own (the ADK's `AppFonts`) | 5.40–5.50 s |
| and `app.aotprofile` merged with a profile recorded on the AOT build (Xbox360ADK docs/aot.md); 198 methods left to the JIT during the start, from 2243. Measured in another devkit session, where the build before it took 5.22–5.29 s | 5.18–5.19 s |
| and the host's 12 MB of `.jit` pool left out (the runtime's link_check.sh `JIT_POOL`; 12 MB more memory too). The build before it took 5.07–5.12 s in the same session | 4.81–4.86 s |
| and a 2 MB pool in place of the runtime's 4 MB | 4.77–4.81 s |
| and the native libraries' unwind tables left out (1.9 MB; the runtime's link_check.sh) | 4.73–4.74 s |
| and `typeof (T) == typeof (X)` folded in the AOT code (the runtime's CONSOLE.md; XEX 37.4 MB) | 4.63–4.65 s |
| and only the generic instances the profile lists compiled, and a canonical generic inst's hash kept (the runtime's CONSOLE.md; XEX 29.3 MB). The build before it took 4.62–4.64 s in the same session. All of 2026-12-08 ran with the console's output off (640x480, no display), so frames didn't wait on the TV | 4.35–4.40 s |
| Silverlight's NGen build | 4.5 s (its hub page up) |

Eight more assemblies compiled ahead of time (System.Collections.Concurrent, System.Net.Sockets, .Security,
.Primitives, .NameResolution, System.Security.Cryptography, System.Formats.Asn1,
System.Diagnostics.DiagnosticSource: about 1000 methods the JIT compiled in a run, mostly the art downloads') took
the JIT's use from 1152 to 448 KB but the XEX from 41.7 to 44.0 MB, and the hub came 0.03 s later and the art
0.2 s later (4.82–4.84 s, same session), so they're left to the JIT.

The 0.7 s left against Silverlight is mostly the XEX's load (about 2 s for 43 MB, against Silverlight's 0.8 s and
its native images). The app adds the ADK's `XboxTheme`, not `SimpleTheme`: Silverdash draws its own controls, and
SimpleTheme's ninety control themes took 0.49 s to make (XboxTheme's three take 0.11 s). The Xbox360ADK's docs/console-runs.md, "Startup", breaks it down.

Scrolling is the same as with the JIT once warm (games 33 ms a frame, apps 20 ms). The first pass is much smoother:
the JIT build's first scroll of games averaged 149 ms a frame.

The splash screen is `Assets\SplashScreenImage.png` (the project's `Adk360SplashScreen`: the Silverlight build's JPEG, saved as a PNG, which the kit needs). The
host shows it from `main` until the first frame. Leaving out the native code nothing calls cut the loaded XEX from
40.6 to 38.4 MB (Xbox360ADK docs\aot.md). The splash's 3.7 MB of raw pixels, read at the start, most likely cost more than that
saved: the launch went from 5.1–5.3 s to 5.4–5.6 s.

Splitting the pages into `X.cs` and `X.Layout.cs` (2026-12-08) moved their members, and the compiler numbers a lambda,
a closure class and a state machine by its method's place in the class (`<.ctor>b__46_5`): the profile's names for
them no longer matched, and those methods would have gone back to the JIT. `app.aotprofile` was rewritten for the new
build rather than recorded again: each such name was mapped by the method named in it (`.ctor`, `OnLibraryProgress`)
to that method's number in the new build, and the pages' `InitializeLayout` added. Every one of the pages' methods in
the profile is in the build; the names mapped this way also brought back 38 that earlier changes had left stale
(seven in the debug server's commands still are). The AOT build compiled all 1310 of the app's listed methods and
drew the hub in xenia. On the devkit, one run of each build (the one before the split, with its own profile, and
the one after) took 2.7 s from the XEX loaded to the first frame, by the debug output's 0.1 s stamps; the devkit stopped
answering before the other runs, so that is one sample each.

The layouts are XAML since 2026-12-10 ("XAML layouts", below), and the profile was recorded again then. Record it
again after larger changes, as the ADK's docs say. A build without `-Aot` still runs; it just
starts in 18 s.

## Speed and memory (2026-12-23)

A round of measuring on the devkit at 1080p, each change kept only if the console showed it. The launch is XBDM's
start of `default.xex` to the hub drawn, asked over the debug server, which the tests turn on with a `debug-server`
file and which itself takes 0.26 s of the start (`DebugServer.Apply`, its sockets through the JIT) that a start
without it doesn't have.

| | before | after |
|---|---|---|
| launch to the hub drawn (5 interleaved launches each) | 5.42 s (5.42-5.45) | 5.30 s (5.25-5.40) |
| `main` to the first frame presented | 4.33 s | 4.21 s |
| memory available at the hub | 283 MB | 285 MB |
| memory available after a tour of the pages | 188 MB | 232 MB |
| physical memory in use at the hub / after the tour | 59 / 101 MB | 51 / 55 MB |
| games shelf, 40 steps and back, first pass / warm | 19.5 / 17.0 ms a frame | 19.5 / 17.0 |
| the performance suite | 8 passed | 8 passed |
| the api, functional, plugins, media and formats suites | not run | 70 passed, 8 skipped |
| package | 80.5 MB, 188 files | the same |

What changed:

- **Skia's unused textures are given back** (the kit's `XsdkGpu.PurgeUnusedAfterMs`, ten seconds; Xbox360ADK
  docs\console-runs.md, "Skia's unused textures given back"). Every cover of every page visited used to stay on the GPU
  until 64 MB of them were held: 47 MB after a tour, 11 MB now. Scrolling and opening a title's page measured the
  same with it off, at 10 s and at 60 s (games 18.5-18.8 ms a frame, the page 470-575 ms either way).
- **The images load on a thread** while the host puts the splash up (dotnet-runtime-xenon's CONSOLE.md, "Loaded on a
  thread"): 0.1 s.
- **SharpCompress isn't touched at the start.** `StoreInstaller`'s static registry read SharpCompress.dll (2.5 MB) and
  ran its set-up through the JIT at every start, 183 methods and 222 KB of the JIT's pool; it's made when an archive
  is first read. The step it was in went from 161 to 124 ms.
- **A stale image no longer goes unnoticed.** The kit cached an image by its own assembly only, so a change to
  Adk360.Platform that left Adk360.Controls.dll the same kept that one's old image, which Mono then doesn't use: the
  hub came 0.6 s later (5.93 s) with nothing in the log but 128 KB more in the JIT's pool. The first frame's log line
  now counts the collections so far (3, 1 of the whole heap; 4 and 2 in such a build), and the debug server's
  `memory` gives them and Skia's cache.

Tried and left out, with what the console showed:

- Opening the log file on a thread of its own: the 140 ms `LogFile.Start` takes is the first use of the file code,
  not the drive, and the next step paid it instead (5.40 s against 5.34).
- A nursery of 8 or 16 MB and stacks of 256 KB (Xbox360ADK docs\console-runs.md, "The nursery and the stacks, left as
  they are").
- Starting .NET before the images are all loaded (CONSOLE.md, as above): 24 ms.
- Compressed XEX files: a second faster from a slow USB stick, 0.76 s slower from the hard drive (Xbox360ADK
  docs\console-runs.md, "From a slow drive").

**Scrolling wasn't made faster, and a trace says where its time is.** A shelf already scrolled runs at the display's
60 frames a second: 16.7-17.4 ms a frame on both shelves, the UI thread 5 ms of a tick and the render 12. The first
pass through a shelf is 45-55 frames a second (apps 21.1-22.2 ms a frame, games 18.6), with nothing over 50 ms when
the shelf has been on screen a second or two, and one frame of 65 ms when it's scrolled the moment its section is
switched to. Each tick of that pass makes tiles: 6 ms in the step, 5-9 in the layout it asks for, 17-23 ms of UI in
all, and 19-31 ms of render for the covers drawn for the first time. Forty steps made 49 tiles in 162 ms and 181 text
layouts in 152 ms, with one young collection and no full one. The performance suite scrolls apps right after games
and right after the switch, which is where its 7-10 frames over 50 ms come from; they vary from run to run (1 to 10).
What would shorten the first pass is tiles and their text made further ahead while nothing moves, which wasn't tried.

Where a start's time is now, from `main` (ms): .NET started 600, `Silverdash360.dll` opened 840, `XboxApp.Run` 1120
(of the 280 between, the log file 140 and the language 100), Avalonia set up 1560, `Dashboard.Start` 1700, the
services 1830, the hub made 2340, `Dashboard.Start` done 2600 (the debug server 260 of that), the window made 2910
and shown 3370, the first frame begun 3890 and presented 4210. Before `main` the console loads the XEX for 1.1 s.
Most of each step is AOT code run for the first time (methods looked up, classes set up), not the drive: moving work
between steps or threads doesn't shorten it.

### A second round (2026-12-23)

The same day the console's output went to 640x480 (the screen was turned off), so these are comparisons within the
session, not against the table above; the frame rates want a look at 1080p again.

| | before | after |
|---|---|---|
| `main` to the first frame, no debug server (3 launches each, in turn); "before" already has the regex change | 3.49-3.66 s | 2.97-3.00 s |
| launch to the hub drawn, with the debug server; "before" is the round's start | 5.23-5.34 s | 4.66-4.76 s |
| memory available at the hub / after a tour | 325.5 / 265.7 MB | 315.5 / 264.1 MB |
| the first scroll of the apps shelf, right after its section is switched to (3 runs each) | 28.1, 29.2, 29.4 ms a frame | 28.9, 29.2, 19.0 |
| all six suites | | 78 passed, 0 failed, 8 skipped |

What changed, each measured on its own:

- **System.Text.RegularExpressions and System.Collections.Concurrent are compiled ahead of time.** Avalonia's
  `UnicodeRange` makes a compiled `Regex` in its static constructor, which the kit's font coverage reaches as the app
  starts: 228 methods of the regex engine went through the JIT. The fonts' characters were read in 915-953 ms, now
  114-133; the hub with the debug server 5.23-5.34 s to 4.95-5.05.
- **The profile was recorded again** on a build with the Aurora art code in it, and merged: 23 methods of
  `AuroraArt`, 21 of `ImageService` and others had run through the JIT. They run after the first frame, so the start
  is the same.
- **The images' methods are resolved ahead**, on a thread of the host's while the app starts (Xbox360ADK
  docs\aot.md, "Resolved ahead"; dotnet-runtime-xenon's CONSOLE.md, "Resolved ahead"): 3.49-3.66 s to 3.12 s.
- **xsdk's locks try before they wait**, which two threads that both work in the runtime needed: 3.12 s to 2.98 s,
  and 0.1 s on its own.

Tried and left out:

- The sockets and security assemblies compiled ahead of time (System.Net.Sockets, Primitives, NameResolution,
  Security, Cryptography, Formats.Asn1): 0.1 s sooner with the debug server, whose sockets they are, and 0.1 s later
  without it (six more images to load, 594 to 673 ms).
- Two or three loader threads for the images: 601-609 ms with one, 622-627 with two, 642-681 with three. The console
  loads one image at a time, about 36 ms a megabyte of file, the rate at which it checks pages.
- Two or three threads resolving ahead: slower than one.

Where the time is now. `main` to .NET started is the images loading, 560 ms by themselves and 600 with the splash
picture read beside them (3.7 MB as it is; packed it would be 0.1 MB, and worth 40 ms). After that the start is the
runtime setting classes up and the app's own code.

The first scroll of a shelf wasn't made faster this round, and why it is slower than a warm one isn't settled. Its
render thread takes 23 ms a tick against 12 warm. That thread was sampled over XBDM for 11 s around first scrolls of
both shelves (3 400 samples): about 45% in compiled managed code (Avalonia's compositor), 3% in code from the JIT,
5% not placed, the rest in Skia and the runtime with no function above 2%, and no copy or upload routine of xsdk or
vulkan4xenon among the first 45. But the mix is the same in every half second of the 11, scrolling or not, and the
samples carry no times to cut the two seconds of a scroll out by: they say what the thread does all the time, not
what the first scroll adds. On the UI thread a step makes 1.2 tiles at 3-4 ms each; the trace counts 170 text
layouts for 49 tiles made and 20 reused, about a millisecond each, and in 3 of 5 traces one layout of 21-46 ms.
Two leads for next time: that long layout (likely a first use of something: the frames over 50 ms number 5-8 a
scroll), and the 3% of JIT code on the render thread, which says the profile misses methods a scroll and a change of
section run. Naming the managed methods needs a symbol map of the images, which there isn't yet.

Memory at the hub, of the console's 512 MB: 315 MB free; the title's virtual pages 94 MB (the managed heap is 16 MB
of it after a collection; the rest, the C heap of Skia, the fonts and the runtime with the JIT's 8 MB pool, wasn't
broken down), its images 47 MB (the XEX 20.7 and the .ni.dll files 16.2 by address; 10 MB not identified, the size of
adkmedia.dll but nothing was found that loads it by then), physical allocations 35 MB (the GPU's) and stacks 11 MB.
After a tour the virtual pages are 141 MB and 264 MB is free. Trimming the framework's assemblies would break
plugins, which are compiled against all of it.

### A third round: the first scroll (2026-12-23)

The first scroll of a shelf was slow in most runs and fine in some, which the second round couldn't explain. The
runs differed in one count: three or four collections of the whole heap during a slow scroll, none during a fast
one. The host can now list a run's collections with what asked for each (`env:XSDK_GC_LOG=1` in app.txt;
dotnet-runtime-xenon's CONSOLE.md, "Collections listed"), and it said "LOS overflow" every 0.4 s: 18 MB of large
objects allocated, 280 of them `byte[65536]`. A count of the stacks that allocate arrays of that size
(`env:XSDK_ALLOC_TRACE=65552`) named `FileStream`'s buffer: `XboxFileSystem.OpenStream` opened every file with a
64 KB buffer, and the readers of Aurora's and NXE's art open a file for each picture. An array of 8 000 bytes or more
is a large object, freed only by a collection of everything, and each of those stopped the app twice for 15-40 ms.

`OpenStream` now reads through a buffer borrowed from `ArrayPool<byte>.Shared` and given back when the stream is
closed (`PooledReadStream`). The first scroll of apps right after its section is switched to, with and without it,
runs in turn. The 640x480 pair differ in nothing else; the 1080p pair are the second round's build with the
collection log against this round's, whose host and debug commands are newer too:

| | before | after |
|---|---|---|
| ms a frame, 1080p (4 runs each) | 28.4, 32.1, 31.2, 29.7 | 23.4, 24.1, 20.5, 20.4 |
| frames over 50 ms | 7, 7, 10, 6 | 2, 1, 0, 1 |
| collections of the whole heap during it | 4, 4, 4, 3 | 0, 0, 0, 0 |
| ms a frame, 640x480 (3 runs each) | 19.1, 28.5, 28.5 | 19.2, 19.2, 19.4 |
| collections of the whole heap before the hub | 3-4 | 2 |

Three more runs of this build at 1080p, taken in turn with the build from before the first round, were 22.9, 24.3
and 20.4 ms a frame, and the first of them had one collection of the whole heap, a frame of 111 ms and two over
50 ms: rarer, not gone. The old build's three were 20.4, 31.3 and 22.0 (four such collections in the slow one).

What's left of a first scroll over a warm one (16.7-16.9 ms) is the tiles being made and drawn for the first time,
and one collection of the nursery, 20-35 ms.

The other lead, code from the JIT on the render thread, came to nothing: a launch that scrolls both shelves and
switches sections compiles 8 methods that an idle one doesn't, 0.7 KB, seven of them the test's own. The profile
already has what a scroll runs; the 3% was code compiled at the start (433 methods, 230 KB, 143 of them System.Net's
for the debug server) being run.

Tried and left out: a nursery of 1 or 2 MB instead of 4 (its collections stop the app for 7-10 or 12-20 ms, but
there are more of them and more gets promoted: 24 ms a frame); `GC.AddMemoryPressure`'s budget raised (the
collections weren't its).

**Against the build from before the first round**, both on the devkit in one session at 1080p, the same Data folder:

| | before the three rounds | now |
|---|---|---|
| `main` to the first frame, no debug server (3 launches) | 4.04-4.06 s | 3.02-3.12 s |
| launch to the hub drawn, with the debug server (3 launches) | 5.38-5.51 s | 4.69-4.73 s |
| memory free at the hub | 297.9 MB | 303.7 MB |
| memory free after a tour of the pages and shelves (one run each) | 195.1 MB | 240.1 MB |
| the suite's apps shelf, scrolled right after its section is switched to: ms a frame / 95th / frames over 50 ms (one run each) | 24.3 / 77 / 8 | 20.7 / 41 / 2 |
| the suite's games shelf: ms a frame / 95th (one run each) | 18.6 / 28 | 18.4 / 30 |
| a title's page opened (one run each) | 493 ms | 478 ms |
| all six suites | | 78 passed, 0 failed, 8 skipped |

The tour's 45 MB is one run of each and isn't explained: the old build held 104.5 MB of physical memory after it
against 57.9 MB, and the same old build had 217 MB free after a tour at 640x480 that afternoon. The start is
0.03-0.1 s slower than the second round's 2.98 s; `PooledReadStream` isn't in the profile the images were compiled
from, which may be it, and wasn't checked.

**Memory at the hub, in full** (the kernel counts 88 MB of virtual pages, 47 MB of images, 60 MB physical, 11 MB of
stacks; 296 MB free):

- The C heap is 25 MB with nothing free in it, and 20 MB more in blocks of 256 KB and up, which xsdk maps apart.
  Whose they are wasn't measured: xsdk keeps no record
  of who asked for a block, and recording that is the way in.
- The collector has 31 MB for 15 MB of live objects (a 4 MB nursery, and room the last collection freed), and a card
  table of 8 MB: a fixed cost of the runtime on this console (CONSOLE.md says why it wasn't cut).
- The images are `default.xex`, 30.2 MB in memory against 20.7 MB as a file, and the .ni.dll files, 16.8 MB. The
  10 MB the second round couldn't place is the XEX's own: 8 MB of it the JIT's pool, of which a launch uses 0.6 MB
  and a tour with the suites 1.5-1.9 MB. `Adk360AotJitPool` could make it 4 MB; it stays 8, since a full pool ends
  the app and plugins' code goes there too. adkmedia.dll isn't loaded until something plays.

### A fourth round: whose memory it is (2026-12-24)

**The C heap has owners now.** A host linked to count them (dotnet-runtime-xenon's CONSOLE.md, "Who holds the C
heap"; the debug server's `memory.owners` writes the list) says of the 44 MB live at the hub: 21.9 MB is the
assemblies themselves, 53 of the package's 94, each read whole into memory because the console maps no files
(CoreLib 4.9 MB, System.Private.Xml 3.1, Avalonia.Base 2.6, SharpCompress 2.5, Avalonia.Controls 1.4, this app 1.1,
System.Security.Cryptography 1.0); 18.8 MB is the runtime's data about classes and methods; Skia 2.6 MB;
vulkan4xenon 0.6 MB. After a tour of the pages Skia has 14.6 MB and the runtime 43.3 MB. `assemblies` lists what is
loaded, and `env:XSDK_LOAD_TRACE=1` in app.txt says what loaded each.

Nothing was won from it. SharpCompress, System.Private.Xml and the cryptography library aren't used by the hub, but
they are loaded by it: loading an image's assemblies at their first use instead (a runtime option, with the checks
it skips made another way) left 50-51 loaded instead of 53, freed nothing that could be measured and cost 0.1 s,
because classes name their fields' types and those names load the assemblies anyway. It was taken out. What would
free the memory is less to load: the updater's zip reader and the XML reader behind interfaces in assemblies of
their own that nothing at the hub names, or IL trimmed to what plug-ins may call. Neither was tried.

**The tiles' pixels come from a pool.** With the file buffers gone, the large objects of a first scroll were the
decoded pictures: `memory.large` (new; large objects allocated since its last reset, by class) counted 63 `int[]`,
8.2 MB, by the hub and 29 more in two shelves' first scrolls, up to 262 KB each (a 256 by 256 picture from Aurora's
or NXE's art), held until its bitmap is made. `ArtImage.Rent` borrows them from a pool of the app's own that keeps four
a size (the shared pool keeps 32 a size for each core, which for arrays this size is no bound), `ImageService` gives
them back when the bitmap exists or the picture is dropped, and the copies `ReadPixels` and the blank check made go
through a pool as well. The pictures were checked by eye and by number: five read-backs of the screen (the apps
shelf before and after its first scroll, further along, back again, and the games shelf) differ from the build
without the pool only inside the header's row, where the clock is. The apps shelf's first scroll, the build without against the build with (the shared pool, as
first written), four runs each in turn at 1080p:

| | without | with |
|---|---|---|
| ms a frame | 23.8, 24.7, 24.8, 25.5 | 22.0, 23.2, 23.5, 24.1 |
| frames over 50 ms | 1, 2, 3, 3 | 1, 1, 2, 2 |
| collections of the whole heap finished during the run | 1, 1, 1, 1 | 1, 0, 0, 0 |

The collection that still came in one run of the eleven made of the pooled builds brought a frame of 124 ms with it:
rarer again, not gone, and what asked for it wasn't found. The large objects a scroll still allocates are the
picture files' bytes (`byte[]` of 12 to 131 KB, read whole before they are decoded), which were left.

**The profile was recorded again** on this build (15 974 methods; `PooledReadStream` and the pools are in it). It
changed nothing that can be measured: `main` to the first frame was 3.01-3.03 s with the old profile and 3.00-3.06 s
with the new one (six launches each, in turn), and the second round's build, measured in the same session, starts in
2.99-3.03 s, not the 2.98 s it had the day before. The 0.03-0.1 s the third round seemed to lose was one session
against another. The bounded pools came after that recording, so their 14 methods (9 KB) are compiled by
the JIT at the first picture; a recording that has them was merged and tried, and started in 3.01-3.07 s (nine
launches) against 3.00-3.04 s (six, in turn), so it was left out.

**A crash of the debug server's `memory` command**, in since the third round: its call for the collector's sizes
waited for the collector's lock inside a P/Invoke, which the runtime answers by ending the app (status 134) when the
lock is held just then. One long session's exit record shows it and another ended the same way (of four this round) before it was
understood; with the command in a loop from two connections while a third scrolls it happened at once, and after
the host's fix 800 calls passed.
Only a build with the debug server could reach it.

**Against the build from before the first round**, both on the devkit in one session at 1080p, the same Data folder:

| | before the four rounds | now |
|---|---|---|
| `main` to the first frame, no debug server (3 launches) | 3.97-4.02 s | 3.02 s |
| launch to the hub drawn, with the debug server (3 launches) | 5.38-5.40 s | 4.65-4.70 s |
| memory free at the hub | 298.1 MB | 306.0 MB |
| memory free after a tour of the pages and shelves | 197.8 MB | 234.3 MB |
| the suite's apps shelf, scrolled right after its section is switched to: ms a frame / 95th / frames over 50 ms | 25.6 / 67 / 9, 22.5 / 63 / 8, 25.8 / 78 / 9 | 20.9 / 46 / 2 |
| the suite's games shelf: ms a frame / 95th | 18.6 / 28, 19.0 / 30, 19.1 / 29 | 18.6 / 31 |
| a title's page opened | 454, 543, 472 ms | 442 ms |
| the apps shelf's first scroll with the collections logged: ms a frame | 22.0, 29.8, 22.1 | 23.5, 24.1 |
| its longest frame | 67, 154, 62 ms | 60, 56 ms |
| collections of the whole heap during it | 0, 4, 0 | 0, 0 |
| all six suites | | 78 passed, 0 failed, 8 skipped |

The right-hand column is one session of the round's last host and code. The package built from the commit differs
from it in a comment and in a line only the PC build runs; it passed the six suites again (78 passed, 0 failed,
8 skipped), 600 `memory` calls beside scrolling, and starts in 3.02-3.05 s. The three builds of this round before it (the shared
pool; the bounded one; both before the host's fix) gave, where they were measured: 3.01-3.09 s to the first frame,
4.66-4.69 s to the hub, 308.4 and 309.9 MB free at the hub, 229.7 and 239.8 MB after the tour, the suite's apps shelf
at 20.7 / 37 / 2, 20.0 / 36 / 2 and 20.5 / 33 / 2, a title's page in 543, 567 and 505 ms, and the logged first scroll
at 20.2, 23.5, 24.0, 23.9 and 23.8 ms with no collection of the whole heap. So the tour's figure moves by 10 MB from
run to run and a title's page by 100 ms, in either build; and a first scroll that meets no collection of the whole
heap is no faster than it was before the first round (22 ms then, 20-24 now, with two or three collections of the
nursery where the old build had one): what the rounds took out of it is the slow case.

**The JIT's pool** is 8 MB of the image and Silverdash has used 0.6-0.7 MB of it by the hub, 1.0-1.3 MB after a tour
and 1.5-1.9 MB after the tour and the six suites (over 60 runs, none with a plug-in installed). `Adk360AotJitPool`
at 4 MB would give 4 MB back and leave 2.1 MB over the most seen. A plug-in's image is compiled on the console at
its first use, so its code comes out of the pool only when that leaves no image (`aot\<id>.tried`), and what one
takes then hasn't been measured; a full pool ends the app. So it stays 8 until a plug-in on the JIT has been
measured: if the largest takes under 2 MB, 4 MB is the size to build with.

### A start, step by step (2026-12-24)

Where a start's time goes, from the host's `main` to the hub on screen, and why. Measured on the devkit at 1080p from
the hard drive, without the debug server, with a library of 2 441 packages and 182 games with Aurora art, a profile
signed in. The steps come from a traced start (`env:XSDK_START_TRACE=1` in `app.txt`; the fork's CONSOLE.md and the
kit's docs/console-runs.md, "A start, step by step", say what it prints), four launches, median and range; the
totals from launches without the trace, which costs a start about 70 ms: six before (the first, 5.25 s to the
splash released, is left out of the range below) and five after.

**What "the hub drawn" is.** Silverdash holds its splash until the home shows its content and no picture of the first
screen is pending (`Dashboard.DismissSplashWhenReady`). The "first frame presented" that the earlier rounds timed is a
frame of the splash alone, with the hub under it: nothing changes on screen then. The hub is on screen when the splash
is released and the app's next frame is shown; it then fades in over 700 ms and takes input meanwhile.

| | before this round | now |
|---|---|---|
| `main` to the first frame presented (the splash alone) | 3.05–3.08 s | 3.37–3.40 s |
| `main` to the splash released | 4.82–4.89 s | **3.78–3.84 s** |
| `main` to the hub on screen (traced) | 4.94 s | **4.06 s** |
| `main` to the fade's end (traced) | 5.77 s | 4.87 s |
| the splash picture on screen after `main` | 0.59 s | 0.16 s |

Two things found by the trace made the difference, and neither was work:

- **The saved library was read politely.** The reader of the library's cache stands aside while the user moves
  (500 ms of quiet) and while a profile is being read. At a start, showing the hub counts as a move, and the console
  reports the profile that is already signed in as a sign-in, which the reader waited a second for
  (`ProfileSettleMs`). The cache's 0.2 s of reading and building ended 1.6 s after it began. A start's first read no longer
  stands aside (`LibraryCache.Paced`): the library is there 0.25 s after the hub is made, before the first frame, and
  the splash goes 1.03 s sooner. The first frame is 0.3 s later for it, as the home's tiles are now made before it
  instead of after, under the same splash.
- **The splash picture took 450 ms to read**, in 3 607 reads of 1 KB through the C library's buffer (the fork's host,
  `read_picture`). It's now one read, 40 ms. That put the picture on screen 0.43 s sooner; the start is no shorter
  for it, as the main thread waits for the native images in that time anyway.

Reading cover pixels without the 250 ms of quiet under the splash was tried too and changed nothing (3.82 s both
ways): not kept.

#### The steps

Before `main`, from the launch command: 0.28 s for the console to leave the dashboard and start the title, 0.79 s
for the kernel to load `default.xex` (20.7 MB: read, checked and relocated, about 26 MB a second), and 0.04 s to
`main`. 1.1 s that only a smaller `default.xex` shortens.

From `main`, the main thread's steps one after another (hardware thread 0), each with what it waits for:

| step | ms | share | what it is |
|---|---|---|---|
| native images loaded, splash up | 596 (595–599) | 15% | The 22 native images (13.9 MB) load on a thread of their own on hardware thread 5, one `XexLoadImage` each, 591 ms: 7 ms for a small one, 118 ms for Avalonia.Base's 3.4 MB, 111 ms for CoreLib's 3.1 MB. Main reads `splash.raw` (40 ms), opens the GPU (57 ms), shows the splash (62 ms), and then **waits 437 ms** for the images. Disk and kernel. |
| the runtime started | 113 | 3% | `mono_jit_init`: CoreLib's 4.9 MB read (36 ms), its image taken up, the root domain and its first classes. |
| `Main` entered | 213 (206–217) | 5% | The app's assembly and the 19 it needs first, read whole: 14.7 MB in 31 reads, 162 ms of the 213 on disk. The resolve-ahead thread starts here (hardware thread 4) and runs 1.3 s beside the next steps: 11 274 methods' tables, 6.6 MB more of assemblies read. |
| `Main` to `XboxApp.Run` | 392 (383–398) | 10% | App storage and the log file opened (236 ms: the first files, directories, encodings and time zone, 21 of the JIT's methods), crash handlers, the staged-install check, the saved display mode (11 ms together), the language and its strings (126 ms). CPU: first calls. |
| the GPU open | 92 | 2% | The console's writer, vulkan4xenon's device on the splash's display, the font files' headers (438 small reads, 14 ms). |
| Avalonia set up | 388 (379–397) | 10% | Avalonia configured (20 ms), its platform services (110), `App.Initialize` (72), the theme's styles (147), the rest (40). No disk; 586 compiled methods called for the first time (213 ms with the classes they bring in), 29 through the JIT (33 ms). |
| to `Dashboard.Start` | 122 | 3% | The fonts' thread started (two files, 437 KB, read on hardware thread 5 meanwhile); `SharpCompress.dll` loaded, 2.5 MB read in 21 ms, though nothing is unpacked at a start. |
| services and modules made | 124 | 3% | The context, the library service (its thread starts reading at the end of the next step), the modules. |
| the hub made | 289 (288–290) | 7% | `HubPage` and its controls from compiled XAML: 769 methods' first calls. |
| the window made | 245 (245–254) | 6% | The top level, its compositor and renderer; the kit's `SplashScreen` reads `splash.raw` again (3.6 MB, 30 ms); a collection (25 ms). The library's cache is read and unpacked beside it (0.25 s, its own thread). |
| the window shown | 246 (244–249) | 6% | Fonts added (7 ms after 100 ms of styles), the first layout: measure and arrange of the whole tree. 27 methods through the JIT (29 ms). |
| the first jobs run | 365 (364–366) | 9% | The dispatcher's queue: the sign-in, the library published, **the home built (200 ms)**: its tiles and their bindings, the theme shown. Drive checks run beside it on other threads (262 opens and stats, most of their time an empty DVD drive answering in 25–30 ms). |
| the first frame presented | 276 (271–282) | 7% | The render thread (hardware thread 2) draws the first frame, 170–240 ms: Skia's first pass, shaders from the cache, glyphs, uploads; then the vertical blank. Main waits for it. Still the splash on screen. |
| no picture pending | 394 | 10% | The first screen's 30 covers, on worker threads: 1 168 opens and stats (298 ms) and 592 reads (5 MB, 196 ms) in Aurora's asset files, and their decoding. Main runs frames and waits. |
| the hub on screen | 200 | 5% | Three frames with everything ready, then the splash is released (34 ms), the app's frames let through (100 ms), the first one drawn and shown (60–90 ms). |
| **total** | **4 056** | | then 0.82 s of fade, during which the hub already takes input |

Off the path, or too small to have a row: the settings (19 small file calls from 1.2 s on, 2 ms); plug-ins (none
installed here: one folder looked for); the theme (the built-in one, shown twice within the first jobs); the drives
(the USB stick and the system partitions answer in a millisecond; 43 questions to the empty DVD drive took 0.84 s
between them, on other threads); the network (nothing before the hub in these starts; a console that has lost its
clock asks a time server, in the background); xsdk's own set-up, inside the 0.04 s before `main`.

After that: the games section is built as the fade starts (it's the next one over), the apps section 0.5 s later, the other four some seconds later, once the hub is idle. The drives are listed again in the background, standing aside for the
user as before.

#### What the time is

- **The disk**: on the path, about 270 ms of the main thread's own reads (17.6 MB of assemblies in 184 ms,
  `splash.raw` twice, fonts) and the reading part of the native images' 591 ms. How much of that is reading wasn't
  measured: files come off this drive at 95–135 MB a second, which would make 13.9 MB of images 0.10–0.15 s, and the
  rest the kernel's work on each image (checking, relocating, binding). So about 0.4 s of the 4.06 s is disk, a tenth,
  and the images' other 0.45 s is waited for all the same. Beside the
  path, on other threads: 6.9 MB of assemblies for the resolve-ahead thread (100 ms), the covers (6.2 MB, 200 ms),
  the library's cache (0.6 MB, 6 ms). The files are read at 95–135 MB a second; opening one is 0.1–0.3 ms on the
  hard drive. Every other `open` was a `stat` of the same path first: 172 calls, 19 ms on main in all.
- **The JIT**: 161 methods on the main thread up to the first frame, 184 ms in the traced starts, of which 45 ms are
  the trace's own (`string.Join<long>` for its counters). About 140 ms, 3.5% of the start, is left: generic
  instances over value types that no image holds (86 methods, most of the time:
  `ConcurrentDictionary<IntPtr, SKObject>` alone is 34 ms), runtime-invoke and delegate wrappers (70 methods,
  45 ms), a compiled regular expression (10 ms), and the few methods this round changed (the profile wasn't recorded
  again: about 10 ms). 47 methods more on other threads. There is no interpreter in the runtime as built.
- **Compiled methods' first calls**: 4 000 on the main thread, 0.81 s counting everything each sets off: the
  classes, vtables and generic instances it brings in, and an assembly's read where it is the first to need one (so
  this figure overlaps the disk's and can't be added to it): the largest single thing, a fifth of the start, and the runtime's code rather than the
  app's (sampled, 45% of the main thread's time between `.NET`'s start and the first frame is in the runtime's
  metadata and class set-up, about 15% in compiled managed code; those
  starts had the debug server on). The resolve-ahead thread already takes 1.3 s of the
  same work off the path.
- **Collections**: two or three of the nursery, 17–26 ms each. No whole-heap one.
- **Waits on the path**: 437 ms for the native images, 170–240 ms for the first render, 394 ms for the covers.

#### What could still go, and the floor

| what | how much | what makes it hard |
|---|---|---|
| The runtime started while the images still load (CoreLib's first), or the images on two threads | 100–300 ms | An assembly loaded before its image is registered runs through the JIT, so each has to wait for its own image; whether the kernel loads two images at once isn't known. They stay separate files either way. |
| The home's covers kept ready-made (one file of the first screen's decoded tiles), or fewer file probes (over a thousand opens and stats for 30 covers) | 100–300 ms | A cache to keep true to the art folders; the probes are the cheap half. |
| The hub on screen as soon as its tiles are there, covers fading in | up to 394 ms | A choice of looks, not of speed. |
| Generic instances and wrappers into the images | about 100 ms | Why the profile's compile leaves these instances out hasn't been looked into; wrappers for every signature cost 12 MB of image and 1.1 s when tried. |
| The first files and the language off the path (the log file opened on its thread, strings read ahead) | 50–150 ms | First-call cost moves rather than goes unless it runs beside the main thread. |
| The home built from fewer first calls, the first layout and render | 100–200 ms | Spread thin over Avalonia's own set-up; no one hot function. |
| Releasing the splash a frame after the last cover, the kit's second read of `splash.raw`, `SharpCompress.dll` loaded when first used | 50–130 ms | Little. |

Taken together, with what is reasonable: about **3.0–3.3 s from `main` to the hub on screen** on this library, 2.6 s
or so with the covers fading in after. Under that, the start is the runtime's first-call work on one thread and
1.1 s of kernel loading before `main`, and both go only with less code: a smaller host, or fewer classes touched.

### A fifth round: the start's pieces, one at a time (2026-12-24)

The table of "what could still go" above, taken from the top. Same devkit, 1080p, hard drive, library and profile;
every figure is `main` to the splash released (the hub is on screen a frame later, 0.03–0.05 s), from starts without
the trace and without the debug server, four or five to a build unless said. The native images stay one `.ni.dll`
an assembly: 23 of them now, 13.9 MB.

| build, each on top of the one before | `main` to the splash released |
|---|---|
| the fourth round's (above) | 3.78–3.88 s (six), 3.79–3.82 s again at the end |
| the runtime started while the images load | 3.68–3.80 s |
| Aurora art found where it was found before, `SharpCompress.dll` not loaded, `splash.raw` read off the main thread, the splash released after two ready frames | 3.51–3.55 s |
| the splash's first frame rendered while the home is built, pictures unpaced under the splash, generic instances and a shared wrapper in the images | 3.29–3.42 s |
| Aurora's folders listed as the dashboard starts | 3.22–3.35 s |
| the profile recorded again (twice), `Adk360.NativeImages` compiled ahead of time | 3.23–3.38 s, 3.25–3.40 s again |
| generic instances placed by their assemblies' references (below): the same images but for where a few instances sit | 3.21–3.35 s; 3.25–3.43 s later (eight) |
| the images loaded on two threads | **3.24–3.33 s** (eight, in turn with the row above's eight) |

What each was:

- **The runtime starts while the images load** (the fork's CONSOLE.md, "The runtime starts while the images load").
  The main thread waited 437 ms for the images; it waits 150–220 ms for those it needs sooner than the loader has
  them, and `Main` is entered at 0.83–0.85 s instead of 0.92 s. A second loader thread takes another 0.05 s off
  (means of eight starts each, 3.30 s against 3.35 s; the main thread waits 104 ms). Holding the resolve-ahead
  thread back until the images were in cost 0.1 s: left out.
- **Aurora's art.** One title ID had 47 folders in Aurora's data (its games share an ID), and every library entry with
  that ID walked them all, once for its icon and once for its cover: 453 opens for icons and 165 for covers before
  the home's 30 pictures were in. `AuroraArt` remembers which folder gave a title's picture, or that none did, until
  the folders are listed again: 54 and 54 opens. Listing the folders (0.15 s) was done when the first picture was
  asked for; it starts with the dashboard's services now, on a thread of its own, and the refresh that follows the
  library's first read within five seconds takes its answer.
- **The splash's first frame beside the home's build** (the kit's docs/console-runs.md). The first render takes
  0.2 s whatever it draws, and the main thread used to build the home (0.37 s of jobs) and then wait for it. Now the
  render thread draws the splash while the home is built. `FirstPresented` comes earlier for it, so plug-ins are
  started on `SplashScreen.Dismissed`.
- **Pictures under the splash aren't paced** (`ImageService.Eager`, until the splash is dismissed). Covers waited a
  quarter second for the UI to be still before each read, and their pixels were turned into bitmaps only when the
  UI thread was idle: courtesy to a user who is scrolling, with a splash over the screen and nobody to feel it.
- **The JIT's share**, up to the splash's release in a traced start (all threads; the trace compiles a few methods
  of its own): 231 methods and 298 ms in the fourth round's build, 133 methods and 137–147 ms now. Generic
  instances the profile named but no image held (the fork's CONSOLE.md,
  "Runtime-invoke wrappers shared, profile instances placed") were most of it: each goes into the image of the
  assembly that references all the others it names, so that no image names an assembly its own doesn't reference
  (the first version of the rule did, and such an image goes stale in the build's cache without a word); the profile was recorded again on the
  new build and merged, twice, as each build's new code was missing from the one before; `Adk360.NativeImages`
  (a small assembly asked which images are missing at every start, 20 ms through the JIT) is in
  `aot-assemblies.txt`. By themselves the recordings changed no start time that four launches could show.
- **Small ones.** `StoreInstaller` named SharpCompress in a static field, so the 2.5 MB assembly was read at every
  start: the field is in a nested class now and the assembly loads at the first archive. The kit reads `splash.raw`
  once, off the main thread, into native memory. The splash is released after two frames with nothing pending
  instead of three. Opening the log file on a thread of its own was tried and changed nothing (1.221 s against
  1.219 s to `XboxApp.Run`): taken out again.

**Before `main`.** The launch command to `main` is 1.06–1.09 s: 0.27 s until the title starts, then 0.79 s in which
the kernel loads the 20.7 MB `default.xex`, in every run. What is in it is in the fork's CONSOLE.md ("What is in a
20.7 MB `default.xex`"): Skia 9 MB, OpenSSL 3.3, the runtime 3.1, HarfBuzz 2.1; no ICU, no managed code, and the
JIT's pool isn't in the file. Linked without the Skia and HarfBuzz entry points Silverdash can't call
(`-p:Adk360AotRelink=true`, new in the kit) it is 18.6 MB and loads in 0.74 s, 57 ms sooner: `main` came
1.00–1.02 s after the launch command instead of 1.05–1.08 s. It needs WSL and the runtime built from source, and
links whichever xsdk the kit is configured with, so the project doesn't set it: built through the property here,
against the configured xsdk, which lacks the `adk` branch's lock changes the measured hosts have, a build of
earlier in the day reached `main` at 1.00–1.02 s and released its splash 3.49–3.54 s after it, later on the whole
than the full host (two starts; not a like-for-like pair).

**The harness.** `ui.state` has `contentShown`: a frame presented that isn't the held splash's. The test tools'
"hub drawn" was the first frame, which is the splash; they read `contentShown` now. With the debug server polled the
figure is about 0.4 s later than the marks of an unpolled start, so it serves to compare suites, not to time a start.

#### All five rounds

Each build run again on 2026-12-24 in one session, four starts each (the final build eleven: the eight of the loader comparison and three after its suites), without
the trace or the debug server. The launch command is XBDM's `magicboot`; `main` came 1.06–1.09 s after it in every
build.

| build | `main` to the first frame (the splash) | `main` to the splash released | launch command to the splash released |
|---|---|---|---|
| before the first round (2026-12-23, morning) | 4.01–4.06 s | 4.51–4.58 s | 5.57–5.66 s |
| before the fourth round (the third's final) | 3.00–3.03 s | 4.78–5.08 s | 5.84–6.16 s |
| before this round (the step-by-step pass) | 3.39–3.41 s | 3.79–3.82 s | 4.86–4.89 s |
| now | 3.07–3.16 s | **3.22–3.38 s** | **4.29–4.45 s** |

The first three rounds brought the first frame a second sooner and the hub 0.2–0.5 s later: it was the splash's
frame they timed, and the splash's release hung on waits (a second's settling after the sign-in notification, the
library's read standing aside for a UI that had just "moved"), which the step-by-step pass removed. The two oldest
builds ran here over the `Data` folder the newer builds had left (library cache, settings), not the one of their
day.

What is left in a start of 3.3 s: 0.85 s until `Main` (the runtime's start and the images), 0.9 s of Avalonia's and
the kit's set-up, 0.6 s of the dashboard's services and the hub, 0.4 s for the window and its first layout, and 0.6 s
of first jobs, in which the home is built and its 30 covers become bitmaps on the UI thread. A file of the first
screen's tiles ready-made would take the covers' share of the last (not measured apart from the home's build); it
wasn't made, as it has to be kept true to the art folders, the library and the theme. OpenSSL out of the XEX
(3.3 MB, about 0.13 s before `main`) needs a title DLL of its own.

#### After a review (2026-12-24)

A review of the round's changes found these, fixed the same day (the runtime's and the kit's are in the fork's
CONSOLE.md, "After a review", and the kit's docs/console-runs.md):

- **Aurora's folders, looked for again.** The refresh after the library's first read stood on the look of a second
  before and did nothing more, so a USB drive that came up just after that look was missed until the next refresh,
  and a title's "no picture" stayed remembered as long. The refresh still stands on a recent look, but another is
  made once that look is five seconds old (`AuroraArt.Changed` tells the pictures to be read again if it found
  something else): 0.15 s of listing on a pool thread, about six seconds into a start.
- **The library's first read is unpaced only up to the first section it shows** (`LibraryCache.Paced`). It was off
  for the whole first read, which shows its sections as it goes: the later ones were read without standing aside
  for the user, who may already be moving.
- **"The first frame presented" in the log** is the splash's frame while the splash is held, and says so; the line
  "the splash dismissed, the home's frames follow" marks the home's. A shell's problem text is shown when the splash
  is dismissed, not under it.
- **`OpenStream`** closes the file and returns its buffer when the file's length can't be read.

`main` to the splash released, before and after all the review's fixes (fork, kit and here), on the devkit in two
batches of one session (each in turn with a third build that read the same in both): 3.31–3.50 s (mean 3.40 s, eight starts) and 3.30–3.39 s (mean 3.32 s, eight); the package built
last, 3.28–3.29 s (four). Both are of the tree
after the `pc-features` merge, which starts about 0.1 s later than the table's last row. A traced start of it has
65 more methods going through the JIT (198 against 133, 0.25 s against 0.14 s, all threads), as the profile was
recorded before the merge, and these fixes add six (compiler-made names that moved): the profile is to be recorded
again.

## XAML layouts (2026-12-10)

The pages' layouts went from code (`X.Layout.cs`, an `InitializeLayout()` building the tree) to `X.axaml`, as the
Silverlight build had them; so did the hub's home, profile, media and settings views. The look is the same: the
names, sizes, margins and brushes are those the code set (the theme's brushes through `{x:Static t:Theme...}`, the
strings through `{p:Str Key}`, `Pages/StrExtension.cs`). The player's round buttons are a control of their own,
`RoundButton`. `AvaloniaUseCompiledBindingsByDefault` is on, so a binding added to a page is compiled (it needs the
page's `x:DataType`); the pages have none yet, and the code sets their text as before. The `.axaml` files sit beside
each one's code, `X.axaml.cs` (`X.cs` until 2026-12-13), in `src/Silverdash360`, the project's folder since
2026-12-13 (the Avalonia previewer in VS Code takes the first project file above an `.axaml` file). The previewer
makes a page with a constructor without parameters, so each page has one at its end that only calls
`InitializeComponent()`: `[Obsolete(..., true)]`, so code that calls it doesn't build (the XAML compiler checks
`Obsolete` on types and properties, not constructors). At the end, so the methods before it keep their numbers and
the lambdas their names in `app.aotprofile`.
That constructor also fills the page with sample content (`Pages/DesignSamples.cs`: rows, titles with their covers,
filters and tabs, the splash as a picture), so the preview looks like the page in use; the hub gets sample sections
(the home, profile and settings views fill themselves when `Design.IsDesignMode`, through their `DesignContent()`).
Built, each page's own members keep their names: only members are added. On the PC, the pages can be drawn as the
previewer makes them with Avalonia.Headless and Skia (each page's constructor without parameters, in a 1280 by 720
window, `Design.IsDesignMode` set), which is how the samples were checked (2026-12-13).

`app.aotprofile` was recorded again (the ADK's docs/aot.md): on the devkit on the JIT build, then on the AOT build
made from that, and once more on the JIT build through every page (the debug server's `ui.navigate` reaches them
all now: `media`, `wallpaper`, `update`, `player` and `picture` were added for it), all merged with the profile
before, whose art downloads, title details and the like a session doesn't always reach: 14041 methods, 883 more,
every page's compiled XAML (`!XamlIlPopulate`) among them. A run with the profiler on stops answering a while after
it writes the profile (with the profiler off the same session exits normally), so fetch the profile after the run,
from a reboot.

### Measured

On the devkit (no display, so frames don't wait on a TV), the builds before (efaf97f, with its own profile) and after
(with the new one) were sent and run in turn: before, after, before, after, three launches a turn, each from a
reboot, timed by the startup marks (`host: main` is zero) and by the debug server. Medians, with the range; the
`.ni.dll` build is Silverdash's ("Startup", above), the linked one `-NoDll`:

| build | launches | launch to hub drawn | main to first frame | first frame begun to presented | `Dashboard.Start` to hub made |
|---|---|---|---|---|---|
| `.ni.dll`, code layouts | 4 | 5.89 s (5.87–5.90) | 3.71 s | 0.40 s | 0.443 s |
| `.ni.dll`, XAML | 6 | 5.75 s (5.60–5.83) | 3.59 s | 0.37 s | 0.404 s |
| linked, code layouts | 6 | 5.58 s (5.56–5.68) | 3.27 s | 0.40 s | 0.440 s |
| linked, XAML | 6 | 5.45 s (5.36–5.51) | 3.13 s | 0.38 s | 0.403 s |
| JIT, code layouts | 6 | 18.52 s (18.19–18.62) | 16.84 s | 4.42 s | 1.88 s |
| JIT, XAML | 6 | 17.29 s (17.27–17.37) | 15.98 s | 2.85 s | 1.95 s |

"Launch to hub drawn" is from the magicboot command to `ui.state` answering with the hub and a frame presented, so it
includes the XEX's load. With AOT the XAML build reaches the hub 0.13–0.14 s sooner, in either layout: building the
hub takes 0.04 s less and the window's first frame starts sooner. With the JIT, building the hub takes 0.07 s more,
but the first frame 1.6 s less (not broken down further). The `.ni.dll` images cost 0.3 s against the linked ones
here. An earlier session the same day had the linked builds 1.1 s sooner from the launch (4.44 and 4.30 s, the same
0.14 s apart), all of it before `main`; the app's folder on the console still held another build's `.ni.dll` files
then, and the time from `main` on was the same. The covers' arrival (6–24 s) depends on the network more than on the
build and isn't compared. Managed memory at the hub was 24–28 MB in every build.

Two of about 50 launches didn't come up and left no error the scripts kept: one of the linked XAML build (its log
ends two seconds after the hub was built) and, most likely, one of the `.ni.dll` build before XAML. Both builds have
it, then; it wasn't looked into further.

Then the app's performance suite (`tests/run_tests.py --suite performance`), a tour of the hub's sections (RB and LB
through all of them twice, `ui.timeline`; each section's grid scrolled 20 steps each way) and title pages opened 15
times (the first three titles five times each, `ui.navigate`, which waits 400 ms for the page to settle), one launch
each:

| | `.ni.dll` before | `.ni.dll` after | linked before | linked after | JIT before | JIT after |
|---|---|---|---|---|---|---|
| games scroll, average / 95th (suite) | 19.6 / 32 ms | 19.4 / 31 ms | 16.3 / 23 ms | 16.4 / 25 ms | 16.3 / 31 ms | 16.3 / 26 ms |
| apps scroll, average / 95th (suite) | 19.6 / 33 ms | 20.5 / 30 ms | 17.0 / 23 ms | 15.9 / 23 ms | 16.6 / 23 ms | 16.9 / 25 ms |
| next section (RB): first frame, worst frame (tour) | 39 / 189 ms | 38 / 350 ms | 27 / 215 ms | 29 / 209 ms | 27 / 207 ms | 27 / 206 ms |
| previous section (LB): first frame, worst frame | 32 / 189 ms | 33 / 205 ms | 20 / 216 ms | 20 / 218 ms | 19 / 219 ms | 19 / 240 ms |
| section press: handler, first frame (suite) | 15 / 64 ms | 16 / 64 ms | 14 / 60 ms | 16 / 56 ms | 16 / 62 ms | 16 / 61 ms |
| games / apps / settings scroll, average (tour) | 19.4 / 19.4 / 18.2 ms | 19.4 / 19.4 / 18.3 ms | 14.3 / 15.3 / 10.0 ms | 14.6 / 16.1 / 9.6 ms | 14.4 / 15.5 / 9.1 ms | 14.3 / 15.6 / 9.1 ms |
| a title's page, 15 opens, median | 473 ms (suite, 3) | 417 ms | 388, 384 ms | 387 ms | 544 ms (suite, 3) | 584 ms (suite, 3) |
| managed memory after a collect (tour) | 25.4 MB | 24.1 MB | 24.0 MB | 24.1 MB | 24.5 MB | 24.3 MB |

The linked and JIT columns are from the session before the profile took in every page and the console's folder was
cleared, but for the title pages (15 opens, after both). Scrolling, moving between sections and opening a title's
page are the same before and after within the runs' noise (a single worst frame moves by 100–150 ms from run to run);
the `.ni.dll` build's frames are a few milliseconds longer than the linked one's in both. The functional suite passes
on the XAML builds, JIT, linked and `.ni.dll` (14 passed, the one skipped as before), and a walk through every page
on the devkit finds each and no exception. Every page and section compared pixel for pixel in xenia (`--hid=nop`,
else xenia turns the PC's keys into pad presses and the pages move on their own) matched but for the clock, the
logo's swap and the letter tiles, whose colour comes from `string.GetHashCode`, different in every run.

## Fonts (2026-12-07)

The Avalonia build doesn't use the ADK's Inter (the project sets `Adk360InterFont` to false). `Program.UseFonts`
hands the ADK's `AppFonts` the fonts in `Fonts\` beside default.xex:

| file | what | size |
|---|---|---|
| NotoSans-Regular.ttf, NotoSans-Bold.ttf | Latin, Greek, Cyrillic, every text's default | 192, 193 KB |
| NotoSansSC-Avalonia.ttf | Simplified Chinese: the zh-hans strings, GB2312 level 1 | 1.2 MB |
| NotoSansTC-Avalonia.ttf | Traditional Chinese: the zh-hant strings, Big5's common characters; first for zh-hant | 2.0 MB |
| NotoSansJP-Avalonia.ttf | Japanese: the ja strings, kana, JIS level 1 | 1.3 MB |
| NotoSansKR-Avalonia.ttf | Korean: the ko strings, KS X 1001's hangul | 0.5 MB |

The CJK fonts are fallbacks, the console language's first (as each draws the characters they share its own
language's way), and each is read the first time a text needs it. Game names in other scripts come out in whichever
font has the character.

`tools/avalonia_fonts.py <folder>` makes them from Noto Sans's and Noto Sans CJK's variable fonts in `<folder>`
(NotoSans.ttf, NotoSansSC.ttf, NotoSansJP.ttf, NotoSansKR.ttf), with fontTools. It fixes the weight and sets Noto
Sans's width to 92.5, where its letters are as wide as Segoe's, so the hub's sections and labels fit as they do in
the Silverlight build. It keeps only the characters the strings, the sources and the character sets above use. Run
it again when the strings gain characters: it reports any it found in no font. The licenses (OFL 1.1) go into the
package's `licenses\` folder.

The translations' `.resources` go beside default.xex too, as the Silverlight build makes them (`BuildTranslations`
in the project); before, only English was packaged. From the assembly opened to the hub's first frame, on the
devkit: 3.02 s with Inter, 3.00 s with these fonts, about 0.6 s more on a Chinese, Japanese or Korean console.
`app.aotprofile` was recorded again with the fonts in.

## The clock (2026-12-07)

A console whose clock battery ran out starts in 2005, and then every HTTPS certificate looks not yet valid: art and
update checks fail. `Services\TimeSync.cs`, shared with the Silverlight build, handles it. Once the settings are read,
if the clock is older than the build (`BuildInfo.BuiltTicks`), it asks time.windows.com over SNTP and sets the clock
as the Xbox Dashboard does (`XConfig.SetSystemTime`, then `NoteSystemTime`), in UTC; not when Xbox Live sets
the clock. The hub's clock and file dates show it in the console's time zone (`ConsoleSettings.LocalNow`): .NET's own
local time is UTC on the console. The setting "Set the clock from the internet" turns it off. It's on by default
and is new on the welcome screen (version 3). On the devkit after a power cycle, the clock went from 2005-11-22 to the
right time 0.3 s after the settings loaded.

## Native 1080p (2026-12-07)

Silverlight draws the dashboard at 1920x1080 on a 1080p TV, and its text was sharper than ours at 1280x720, scaled by
the console. The kit now draws at 1920x1080 where the output is 1080p and widescreen, the 1280x720 layout at a render
scaling of 1.5 (the ADK's `docs/console-runs.md`, "Native 1080p"); nothing in the app changed. Read back with
`ui.screenshot`, the hub's text matched the Silverlight build's. The first frame came as soon as before; scrolling the
hub's first row cost about 30% more render time a frame (14.3 ms against 10.8 ms to the right). `env:ADK360_DISPLAY=720p`
in `app.txt` draws at 1280x720 again, to compare.

## Images decoded on the UI thread, still (2026-12-08)

A profile of the kit's tile bench found 7% of the UI thread in `ImageService.DecodeNext`, decoding box fronts (JPEG)
and icons (PNG) when the user is quiet, as Silverlight needed. Decoding on the readers' workers instead, and handing
the UI thread finished images, made scrolling worse on the kit: the games shelf into new tiles averaged 34.3-34.6 ms
a frame against 31.6-33.0, with frames of 173-180 ms against at most 63 (two runs each, alternated, with the
runtime's threads spread). Likely causes, not measured: the workers then decode while the shelf scrolls, one of them beside the UI thread on its
core, and their allocations start collections in the middle of it; the quiet-time decode waits for none of that. It
stays on the UI thread.

## Shells (2026-12-08)

The hub is one shell (`Shells/HubShell.cs`) of the dashboard, so another look, such as one of blades, can sit beside it.
`Program.cs` makes the services, the shelves (`Lists/Shelf.cs`) and the shell the `Shell` setting names, read with
`Settings.ReadNow` before anything is shown, as the language is; the shell puts its home page in the frame, and the
pages every shell opens (a title, search, settings, files, media, the player, themes) are registered beside it. What
HubPage did besides drawing the hub (the welcome screen, the display setting on trial, the update check and offer) is
`ShellFlows`, in the same order. The sections' lists are in `Lists/` with no Avalonia or kit controls in them: a shelf's
titles with its letters, the home section's recent titles and apps, the settings and media menus (`MenuEntry`) and the
profile card; the hub's modules draw them as grids. The debug server's ui commands ask the shell (`IDashboardShell`)
for sections by id, its status line and its parts, with the same replies as before.

A shell can also be a plugin, built apart from Silverdash: `Shells\<id>.dll` beside `default.xex`, with an assembly
attribute `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]` naming its `IDashboardShell`
(made with a `DashboardContext`). Only the plugin the `Shell` setting names is loaded, by its path, else by its name
from beside `default.xex`. Since 2026-12-10 its native image is compiled on the console the first time it's used
and loaded at every start after that (`Shells/PluginImages.cs`, the kit's `Adk360.NativeImages`; Xbox360ADK
docs\aot.md, "Compiling on the console"): the plugin is copied beside `default.xex` as `<id>.dll`, where the host's
compiler and the runtime's list of assemblies find it, the title starts again to compile it ("Compiling, please
wait" over the splash) and starts the app again, which writes `aot\<id>.ni.dll` and loads it. A changed plugin is
copied and compiled again; a compile that leaves no image isn't tried again for the same file (`aot\<id>.tried`), and
the plugin runs on the JIT, as it does in a `-NoDll` build, whose host can't compile. On the devkit, with Blades: the
first switch to it compiles in one extra start, writing the image took 3.8 s once, and every start after loads it in
0.16 s; from `main` to the first frame took 7.4 s against 8.7 s on the JIT (the debug server drew it 9.6 s after the
launch, against 10.8 s). The plugin references Silverdash's, the kit's and Avalonia's assemblies without copying them, as a second copy would give types the app doesn't know. One that can't be
loaded or made, declares another `ApiVersion`, or fails while it registers or shows its home page gives the hub,
logged as "Shell: ..."; so does a file named `shell-hub` beside `default.xex`, a way back that needs no UI. Settings
lists "Dashboard style" when there's more than the hub (the plugins by file name, none loaded for it): A shows the
styles as a menu (ChoiceMenu, since 2026-12-12), and the one picked is saved and the dashboard starts again with it. The first plugin is the Blades shell, in its own repo
(Silverdash360-Blades).

A shell can also give its own pages in place of Silverdash's (since 2026-12-10, `Shells/ShellPages.cs`): one that is
also an `IShellPages` is asked, for each page `Program.cs` registers, by its address (`TitlePage.Address` and so on),
for a page of its own (`Func<AppPage> PageFor(string address)`, null for none). Where it gives none, Silverdash's page is
used; one that fails to be made is logged as "Shell: ..." and Silverdash's is made instead. A shell's page gets the same
query as Silverdash's would (`NavigationArgs.Query`) and opens others by the same addresses, so the hub's links, the
debug server's `ui.navigate` and the shell's own menus reach it alike; past that it can draw and work as it likes.
`Program.cs` registers the pages through `ShellPages.Register` with the same lambdas in the same order as before, since
the AOT profile names lambdas by their place. The debug server's commands that reach into Silverdash's own page
classes (the player's and the pictures' `Current`) don't see a shell's pages. A shell's own System settings page goes
back to the page Silverdash was started again from (`ShellFlows` opens it at the categories) by asking
`SystemSettingsPage.TakeResumeStep(group, settings, out next)` on each page it shows: the next page's `?group=`, or
null for the display setting on trial (`?trial=1`), as Silverdash's own page does.

## Releases and updates (2026-12-13)

A release carries three zips, which `tools\Release-Xbox360.ps1 -Version <version>` builds (AOT) and writes to `dist\`:

- `Silverdash360-Xbox360-<version>.zip`, the package (the ADK's `package` or `aot` output, rooted at the zip's root),
  which this build's updater takes (`UpdateService.ZipPrefix`). Other platforms' zips can sit beside it.
- `AutoUpdate.zip`, the same file in every release (the script has its SHA-256 and takes no other): the last Silverlight
  build, 0.5.2, from the `silverlight-autoupdate` branch
  (its `AUTOUPDATE.md`). The Silverlight builds' updater (0.5.0 and older) takes a release's first zip by name, which
  this is (GitHub lists assets by name). It installs that like any update; the AutoUpdate build then takes the
  release's Xbox360 zip, downloads it to the drive, unpacks it a file at a time and starts the Avalonia build. On the
  devkit it did so from the hub with a 31 MB AOT package: 32 MB managed at most, 264 MB free at least, images kept.
- `Silverdash360-<version>.zip`, the same zip by another name (the same SHA-256, since 2026-12-22), for the Silverlight base
  package's `install_updates.cmd` and `install_updates.command` (already on people's PCs), which take only a zip of
  that name (digits and dots, hence the version's). The package has a `NativeImage.txt` of comments only for them,
  which nothing else reads: without one they skip every `.ni.dll` and delete
  those beside the files they copy, so the dashboard would start on the JIT; a comment names no runtime file, so the
  images are copied. Tried with the Windows script over the 0.5.0 package (Windows PowerShell 5, a fake GitHub on the
  PC, 2026-12-13): 160 files in, every package file the same as built, the 20 images kept; the Silverlight files left
  beside them go into `bak` at the first start (below). The Avalonia zip needs no base package, so this one is only
  for people who have one and can be dropped later. Started from PowerShell 7, the script fails at `Get-FileHash`
  (Windows PowerShell gets PowerShell 7's module path); a double-click doesn't.

The rest of this section is what happens when a Silverlight build installs the Avalonia package itself, without the
AutoUpdate build (as tried before it existed). It installs the package as it is: it needs `Silverdash360.dll`, which the package has, and
it keeps `.ni.dll` images only when its runtime matches `NativeImage.txt`, which the package hasn't: an `aot`
package would lose its images while `ni.txt` still names them (not tried; the package tested had no images). Its
updater swaps each file through `<name>.new` and `<name>.old`, so every name in the package must stay within 38
characters (the drive's 42 less four); the ADK cuts assemblies and images to 38 since 2026-12-13
(`System.ComponentModel.EventBased~1.dll`).

An update moves every file it replaces into `bak`, under its own path, then each DLL beside `default.xex` that neither
the package's `files.txt` (the ADK writes it, every file of the package) nor `ni.txt` names: the host loads every DLL in
its folder, and the Silverlight build left about 70 (mscorlib, System, agcore, its `.ni.dll` images). `bak` then holds the
version before, whole, until the next update empties it. The AutoUpdate build does the same before it starts this one.
After a copy from a PC, `UpdateService.CleanUp` moves the leftover DLLs at the first start. A folder, not a `.bak` suffix: `Microsoft.Web.Media.SmoothStreaming.dll.bak` is 44 characters. Settings and
the library in `Data` carry over.

This build's own updater downloads the zip to `_release` in the dashboard's folder (the store's download, checked
against the release's size and SHA-256), unpacks it there with SharpCompress, and renames each file into place, the
old one into `bak`. Nothing of the zip is held in memory.

Since 2026-12-31 the files are put in place by the Xbox 360 ADK's updater (`AppUpdater`, its `docs/updater.md`)
instead of `UpdateService`'s own swap: the new version's planner (`updater\planner.dll`, with
`src/Silverdash360/UpdatePlanner.cs` in it) plans and does the job in the running dashboard, `updater\updater.xex`
finishes it with `default.xex`, and each version settles in once at its first start, where the planner deletes what
the Silverlight builds and 1.0.0 left (their images, manifests and splash pictures; `.old` and `.new` files).
On the retail console (2026-12-31), builds of this commit as 1.1.5, 1.2.0 and 999.0.0 each updated to the next in
17 s: 156 of 159 steps in the dashboard, 3 by `updater.xex`. 1.1.0 can't update itself on the console (its own
swap fails there): it gets here through the updater plugin from the store.

Measured on the devkit (512 MB, retail memory):

| | took | managed at most | free at least |
|---|---|---|---|
| Silverlight 0.5.0 → this package, from the hub (336 titles, art) | about 20 s | 260 MB | 2 MB |
| Silverlight 0.5.0 → this package, from the welcome page | about 20 s | 249 MB | 41 MB |
| This build → this package | about 7 s | 21 MB | 284 MB |

The Silverlight build's updater holds the zip (27 MB), every unpacked file (65 MB) and its reader's copies, so the
first update to the Avalonia build only just fits; a larger package would not. The old in-memory updater in this
build took over eight minutes and 170 MB without finishing, which is why it now unpacks to the drive.
