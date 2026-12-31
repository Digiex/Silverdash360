# Development

Silverdash360 is C# and XAML on .NET 10 and Avalonia, built for the Xbox 360 with the [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Building

You need Windows, the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and the Xbox360ADK in a folder called `Xbox360ADK` beside this repository, or anywhere with the `ADK360` environment variable naming its folder. The kit's zip from its [releases](https://github.com/Digiex/Xbox360ADK/releases) has the console's runtime built already; a clone of its repository needs one [built from source](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Compiling ahead of time also needs [xenia-edge](https://github.com/has207/xenia-edge), which the kit is told about once, from its folder in PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Then, from the same folder:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

The package is in `src\Silverdash360\bin\Release\xbox\`: everything Silverdash360 runs on is in it, so copy the folder to the console and start its `default.xex`.

- `-Aot` compiles the code ahead of time into native images, the `.ni.dll` files. The compiler is the console's own, so it runs in xenia, or on a development kit with `-CompileOn Devkit`. `aot-assemblies.txt` lists the assemblies it compiles and `app.aotprofile` the methods. See the kit's [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) page.
- Without it, the build is quicker and needs no xenia, but the console compiles the code as it runs: Silverdash360 took 18 seconds to start that way, against about 5.
- The debug server is off until Settings > **Debug server** turns it on. A file named `debug-server` beside `default.xex` turns it on for each run while it's there, for testing. It has no password, so leave the file out of builds for others.

The version for a PC is a project of its own: see [On a PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) has notes on how the console's version came to be and what was measured, and [PLUGINS.md](../PLUGINS.md) is about making plugins and dashboard styles.

## Releasing

1. The tests pass on a console, retail ones too (`tests/run_tests.py`), with the build that's going out.
2. `docs` and its pictures say what the new version does, and `Silverdash360Version` in the project file is the new version. Commit.
3. `AutoUpdate.zip` is the `silverlight-autoupdate` branch's (its `AUTOUPDATE.md`), the last version for Silverlight, which moves consoles on 0.5.0 or older to this one; it's the same in every release.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` builds the zips into `dist` and checks them: everything committed, the version above the last release's, the package of this commit, its native images and licenses there, nothing left from a test in it. `-Trial` turns what it finds into warnings, for zips that stay on your PC. `.\tools\Release-Windows.ps1` builds the PC's, `Silverdash360-Windows-<version>.zip` (64-bit Windows with its own .NET, and `files.txt` naming every file), with the same checks; the PC build's updater takes only that one.
5. Fill in `dist\release-notes.md`. The update screen of 0.5.0 shows the first 12 lines as plain text, so how the update goes comes first.
6. Run the update test, which every release must pass: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. For the Xbox 360 zip and the Windows zip in `dist` it has the last release update itself to the new version, and the new version update itself to a later one (the same commit built again as 999.0.0), each through its own updater from a server on the PC that answers as GitHub does. The Windows zip is tried on the PC, with no window; the Xbox 360 zip on a console with a dashboard running and its debug server on, in a folder of the test's own (`-Folder`). What passed goes into `dist\Silverdash360-<version>-update-test.json` with each zip's SHA-256, so a zip built again needs its test again. `tests/README.md` has the details. 1.1.0 can't update itself on a console, so from it the Xbox 360 zip's first update goes through the store's updater plugin, as it does for its users: add `-ViaPlugin <a checkout of Silverdash360-Updater>`. The Xbox 360 zip is built with the runtime the kit's releases carry (`runtime\release` in a clone of the kit, else `runtime\xenon`; `-RuntimeProfile` on `Release-Xbox360.ps1` names another).
7. Tag the commit `v<version>`, push the tag, and publish with `.\tools\Publish-Release.ps1`: a pre-release with the four zips and their `.sha256` files. It publishes nothing unless both zips passed the update test as they are now (`-Check` only checks). Check that `AutoUpdate.zip` is the first by name: 0.5.0 takes the first zip there is.
8. Try it from GitHub's own files before every dashboard is offered it: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` on a console (`update.url` on 0.5.2, see `AUTOUPDATE.md`). Then make it the latest: `gh release edit v<version> --prerelease=false --latest`. Keep `Silverdash360-<version>-build.txt`: it has the commits and the runtime the release was built from.

## The documentation

This site is the `docs` folder, built with [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). A push to `master` that changes it publishes it to GitHub Pages (`.github/workflows/docs.yml`). To preview it:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Debug server and tests

While the debug server is on (once Settings > **Debug server** turns it on, or from the start with a `debug-server` file beside `default.xex`), it takes commands on TCP port 4601, one line each, and answers with a line of JSON: what the library holds, the console's functions called directly, memory, the log, what's on screen, button presses, frame rates and benchmarks of the dashboard's own work. Settings shows its address. The setting is kept, so a build deployed over one with it on starts with it on; it has no password, so anyone on the network can control the dashboard while it's on.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

The first runs the API, functional and performance tests against the console and can compare performance with an earlier run; the second is a shell for typing commands. See [tests/README.md](../tests/README.md) for the commands, the protocol and adding tests.

To put a new build on the console and start it, over the dashboard's own FTP server and the debug server:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

It finds where the dashboard runs from (else `/Hdd1/Apps/Silverdash360`), uploads only the files that changed, starts the new build through a staging folder so no running file is overwritten, checks it came up, and runs the tests given after `--`. See [Deploying a build](../tests/README.md#deploying-a-build).

## Running in xenia-edge

With a build made, from the kit's folder:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

It prints the dashboard's log as it's written and stops xenia after the seconds given. The dashboard reads its packages with functions of the console that older versions of xenia-edge don't have, so use a current one. System settings can't read the console's settings there.

xenia gives a title it starts a drive of its own, so the dashboard can't tell where it runs from, and xenia's hard drive has only its `Content` folder. To have it keep its settings, library and art, copy the package to `Content\Silverdash360` in xenia's content folder and run it from there: the dashboard finds itself as `/Hdd1/Content/Silverdash360` and keeps its data in `Data` beside it. Delete `Data` to start as a new install.

### Screenshots for the docs

`tools/docs_screenshots.py` takes the docs' screenshots from a running dashboard with the debug server on, on a console or in xenia, a language at a time. `--test-library` fills the shelves with the test library's titles for them:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

English ones are `docs/images/<name>.webp`, others `<name>.<language>.webp`, which the docs' pages in that language show ([Translating the docs](translating.md#translating-the-docs)).

### The test library

To try the UI with a library of any size where there's little installed, as in xenia, there is a test library: made-up packages for real titles, listed with the console's own. The shelves, filters, search, storage and title pages treat them as real packages, and their box art and details come from x360db and xdb by title ID, as any title's do. Nothing of them is on a drive, so starting one only says it's in the test library, and they aren't kept in the library cache.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

It needs `tests/library/TestLibrary.tsv` copied beside `default.xex`, as packages don't have it. The debug server's `library.test` takes how many titles of each kind: Xbox 360 games, Arcade, Indie and XNA, original Xbox games and apps, up to 50 each here, or `all` for every one, about 7,000, or `off`. `library.test` reads the library again at once. In xenia, keep to 300 or so of each kind: with more, xenia stops with "Overflowed stackpoints" while the library is read, which a console doesn't (it shows 1,000 of each kind, about 3,800 titles, beside its own). The first 12 games each have an add-on, a title update and a save, for the title page's content. They're on a storage device of their own, **Test library** in the shelves' options.

The titles are `tests/library/TestLibrary.tsv`, which `tools/test_library.py` makes: the Xbox 360 games from x360db's `games.json`, the original Xbox games from xdb, and the apps from an extracted app dump (`--apps <folder>`, each app's folder with its `default.xex`, read with xextool). Run it again to bring the titles up to date.

To sign a profile in at the start, start xenia with `--logged_profile_slot_0_xuid=<offline XUID>`; xenia keeps the flags it's given in its config, so clear that line there to start with nobody signed in again. Signing in and out while the dashboard runs is xenia's Profile menu.

For the debug server and the FTP server, start xenia with `--systemlink_transport=off`, if it has that option: otherwise xenia's System Link emulation carries the dashboard's sockets and nothing listens on the PC. xenia moves port 21 to 10021, and the hard drive has only its `Content` folder there.

## How it works

Everything is C#. The console's own functions are called with `DllImport` by ordinal, with structures passed as pinned big-endian buffers: `NativeBuffer` and `BigEndian`, in `Common/`. What the console has in common for any app, its screen, controllers, Guide, grids of tiles, on-screen keyboard and media player, is the Xbox360ADK's.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

The library is read the way the console's dashboard reads it:

1. **Content**: `XamContentAggregateCreateEnumerator` over every title, for common content and for the signed-in profile, returning 0x200-byte `XCONTENT_DATA_INTERNAL` records: of every type on a first start or a full refresh, otherwise of the types that start games and apps (see below).
2. **Metadata**: `XamContentGetMetaDataInternal` per package, for names, description, publisher, version, size and thumbnails.
3. **Profile**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` for the gamer card, `XamUserCreateTitlesPlayedEnumerator` and `XamUserCreateAchievementEnumerator`, and `XamReadTile` for game tiles and gamer pictures.
4. **Launching**: `XamContentLaunchImageInternalEx` with the package's record, after checking it isn't partly downloaded or damaged. An executable from an Apps or Games folder starts with `XamLoaderLaunchTitleEx` and flags 0, with its folder as the D: drive.
5. **FTP**: .NET's blocking `Socket`s (`Services/NetSockets.cs`, over xsdk's sockets on the console's Winsock) on threads of its own, each wait a `Poll` of 250 ms at most so that closing a socket stops it, and the kernel's file calls on the drives' device paths.

`LibraryCache` keeps the records and the header metadata in the `Data` folder of the folder the dashboard is installed in: the console's packages and the Apps and Games executables, the same whoever is signed in, in `library.bin`, and each profile's own packages (its saves and themes) in `Profiles\<offline XUID>.bin`. A package is the profile's when the profile's enumeration found it, whatever its record's XUID says. On a start the saved library is shown first, the console's packages with the signed-in profile's. Then only the types that start games and apps, with disc installs and themes, are listed again: on a console each type listed costs over 2 s however few packages it has, plus about 16 ms a package, and those are a few hundred of thousands. The nine types are listed at once, a thread each, as the console's listings overlap: 25 s one after another, 13 s at once (the debug server's `library.types` times both). Add-ons, saves, avatar items, videos and the rest stay as saved; a title's page lists that title's packages again (an add-on holding an app, as Air Band is, keeps what was found in it), and **Refresh library** in settings lists everything. Only packages the files don't know have their headers read. With nobody signed in, only the console's are shown. A profile signing in or out from the Guide changes only the profile's part: the new profile's file and enumeration are read, the titles it and the old profile touch are built again (or copied, when only their played stats and saves change), and the console's packages stay as they are. A sign-in during a refresh pauses the refresh until the profile is shown. The debug server's `library.profile` times that step by step and checks it against a whole build. Reading the library, the art and the Marketplace pause while the user moves (`UiIdle`), and a save is written to a new file before the old one is replaced, so starting a game part way through doesn't lose it.

**Themes**: the theme in use is kept per profile in `Data\CurrentTheme\<offline XUID>`: its wallpapers and the colours worked out from the first, with `theme.txt` naming the theme (`package:<title>/<file>` or `builtin:<n>`). A start reads only the profile's theme choice; when it names the kept theme, the wallpapers and colours come from there, without mounting the package or sampling a wallpaper again. Theme files don't change, so the name is all that's compared. The built-in themes' list is read from the DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` on a console) only when the theme picker wants it. A picture theme made in the Xbox Dashboard keeps its wallpaper as raw pixels rather than a JPEG: ` RGB`, the width and height as big-endian words, then red, green and blue bytes a row at a time; `WallpaperImage` turns those into a `WriteableBitmap`'s pixels in the background. The theme picked is each profile's too, and nobody signed in's, in `Data\ThemeChoice\<offline XUID or Nobody>.txt`; one with no pick follows the Xbox Dashboard's theme, which for nobody signed in is Silverdash's own look. Themes from the editor are kept per profile in `Data\CustomTheme` and, saved for everyone, in `Data\SavedThemes`.

**Media**: music and videos play through the kit's `MediaPlayer` (FFmpeg, in `adkmedia.dll`, loaded when something first plays), which opens a file on a drive by its device path and a media server's by its URL. `LocalMediaServer`, an HTTP server on the console itself (port 4602, with a key made up at each start in every URL), serves pictures, and the streams plugins relay. Media servers are found with an SSDP search and browsed through their ContentDirectory; `tests/dlna_server.py` is a small one for trying it.

**Art on the drives**: `ImageService` asks for a title's box front and backdrop in this order: Aurora's (`Services/AuroraArt.cs`), the user's `Silverdash360Art` (`Services/CustomArt.cs`), the game's own `nxeart` (`Services/Files/NxeArt.cs`), then what's downloaded, below. Aurora keeps a folder for each game, `Data\GameData\<title ID>_<its own number>`, with `GC<title ID>.asset` (the cover, a whole wrap of 900 by 600 whose front is shown), `BK` (the background) and `GL` (the icon and a banner); `Services/AuroraAsset.cs` reads them, DXT or uncompressed textures behind a header of 2 KB. A tile's cover is made at half size as it's read, 212 by 300, as the Marketplace's are, and a title's page shows it whole. The debug server's `images.aurora` says where Aurora was found, how many games it has folders for and what reading its pictures took.

**Art** (`Services/MarketplaceArt.cs`): box art, the background, the banner and the tile come first from [x360db](https://github.com/xenia-manager/x360db), its own copies on GitHub Pages (`titles/<title ID>/artwork/`; an original Xbox game's under its Xbox Originals release, as the Marketplace has it), kept as `Data\Art\<title ID>\x360db-<file>`, for what isn't kept from the Marketplace already (art kept from it stays). An original Xbox game's box art that x360db doesn't have comes from [xdb](https://github.com/xemu-project/xdb), its cover's 256 by 365 thumbnail (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, so 4D530002 is `MS/002`), under the game's own ID, kept as `xdb-boxartlg.jpg`; without them, and for screenshots, from the Xbox Marketplace (`download.xbox.com` and the catalog, over HTTP). A title's details (its name, description, genre, developer, publisher and release date) come from x360db's `info.json` too, kept as `x360db-info.json`, and from the catalog only for a title x360db hasn't got. HTTPS goes through .NET's `HttpClient` (`Compat/Https.cs`), with TLS from the OpenSSL in `default.xex` and Mozilla's root certificates in `ssl\cert.pem`. A file a source doesn't have leaves a `.missing` marker, asked again after 7 days, and a source that can't be reached is left for 2 minutes without holding up the other. The debug server's `net.https <url>` makes a request the same way.

**System settings** (`Services/ConsoleSettings.cs`): the Xbox Dashboard's Console Settings (dash 2.0.17559) read and written as it does: XConfig settings through `ExGetXConfigSetting`/`ExSetXConfigSetting` (user category 3, Xbox category 7), the video driver's options (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` and the system controller for the remote. Network Settings (`Services/NetworkSettings.cs`, `Native/XNet.cs`) goes through xam's network configuration (`XnpLoadConfigParams`/`XnpSaveConfigParams`, then `XnpConfig`; xam keeps it encrypted in XConfig category 5) and the wireless adapter's options (`XNetGetOpt`/`XNetSetOpt`); Network Statistics measures with the console's sockets, a UDP echo to `x1ds.xboxlive.com:3074`, an upload to `networktest.xboxlive.com` and an HTTP download from `speedtest.xboxlive.com`, as the Xbox Dashboard does. System Info (`Services/SystemInfo.cs`) reads the serial number and console ID with `XeKeysGetKey`/`XeKeysGetConsoleID`, the kernel's versions from its exports, and the support codes as the Xbox Dashboard builds them, except E and P: `XamPackageManagerGetAuthoritativeManifestVersion` takes the console down when an app calls it, so those two are left out. For an HDMI or DVI display the resolution list adds the modes `VdEnumerateVideoModes` gives, and when they can't be listed, the HDTV list is shown instead. A resolution is recorded with `VdSetDisplayModeOverride`, and `VdSetDisplayMode` then puts the output in the mode the settings and the override give. The kernel forgets the override when a title ends and works the mode out from the settings alone, and on HDMI those give only 60 Hz modes; so a mode they don't give (576p, 720p or 1080p at 50 Hz, or a timing on trial) is kept in `Data\display-mode.txt` and set again at each start before the display opens (`Services/DisplayModes.cs`), and dropped when the cable changes. Its lists, the 83 time zones, 42 locales and the language lists, are in `ConsoleSettingsTables.cs`. Silverdash360 then starts again, to open its display at the new size, and for a resolution keeps the old one in `Data\display-trial.txt` to put back unless the start in the new one is confirmed within 10 seconds. Started again from a page of settings, it goes back to that page through the Settings section and System settings (`Data\settings-return.txt`), so B comes back the same way. The system controller's set commands (Remote Control's 0x95) go with no reply buffer: `HalSendSMCMessage` waits for a reply with the kernel held, and they send none. The debug server's `xconfig.get <category> <setting> <size>` and `xconfig.av` read them. `display.state` gives the output's mode, the cable, the video flags and the modes the display takes; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` sets any mode the kernel has a timing for at that rate, as the Display settings do (the resolution setting and the cable's timing, 0x2B), says whether the settings alone give it, takes it into use and starts again (with `test`, only asks); `display.state` shows the override in force; `display.regs <index> [count]` reads the display controller's registers; `display.clear` clears the override and the saved mode.

**Updates**: the latest release comes from GitHub's API over HTTPS, on a background thread, and its `Silverdash360-Xbox360-<version>.zip` is downloaded to `_release` in the dashboard's folder, checked against the release's size and SHA-256, and unpacked there. The Xbox 360 ADK's updater (`AppUpdater`) then puts the files in place: the new version's own planner, `updater\planner.dll` (which `src/Silverdash360/UpdatePlanner.cs` is compiled into), is loaded by the running version, plans the job and does its steps, each file moved into place and the one it replaces into `bak`, with the DLLs the new version's `files.txt` doesn't name, as the console's runtime loads every DLL in the folder. What the running dashboard can't do, replace its own `default.xex`, is left to `updater\updater.xex`, which the dashboard starts in its place and which starts the new version. A job cut short (the power, the Guide, the window closed) is gone on with at the next start; one that fails has the version in `bak` put back, once. On its first start, however it got there, a version settles in (`updater\version` tells): the planner deletes what the Silverlight builds and 1.0.0 left in the folder. `updating.txt` is the journal of a swap by 1.1.0 and older, which a start still finishes or undoes. The debug server's `update.check`, `update.verify` and `update.install` test it.

**Installing a disc** (`Services/Install/`): `DiscInstaller` runs one install at a time on its own thread, as a package or as files. For a package it opens the drive itself, under its file system, reads the game volume's directories (`GdfVolume`) to find the sectors that hold anything and the executable's title, disc and version (`GameInfo`), and `SvodWriter` writes the volume into data files of 170 MB with a SHA-1 hash over every 4096-byte block, in the layout its comment describes; `GamePackage` then writes the header file, last, so a package without one is an install that was cut off and is cleared by the next. The files way copies the mounted disc's tree into `Games/<name>.part` and renames it when it's whole. Only the kernel-facing parts are the console's own: the readers and writers are behind `IDiscReader` and `IInstallFolder`, so the writer also runs on a PC. `tests/disc_image.py` makes a game volume up and reads a package back the way the console does, from the header's description alone, checking every hash; `tests/pc_tests.py` runs the writer against it (the debug server's `install.image`). On a console, `disc.install` installs from the disc, or from a file holding a volume or a folder standing in for one, `disc.verify` has the console open the package and compares its files with the volume's, and `disc.pretend` has the dashboard take the drive as holding a game disc, to try the page and its menus without one. What has been tried so far is the writer on a made-up volume, on a PC and on a console (which opened the package and gave every file back), and the copy from a folder; an install from a real game disc, and starting a game installed this way, haven't been yet.

## Extending it

- **Another look**: implement `IDashboardShell` and add it with `ShellRegistry.Register` under an id; the `Shell` setting picks it at the next start (no id it knows, and the hub starts). A shell has its home page and any pages of its own, and names its sections by id for the debug server and `ShellFlows`; it draws the lists in `Lists/` its own way and opens the shared pages through `DashboardContext`. Make a `ShellFlows` and say when the home page is shown and left, so the welcome screen, the display trial and updates are offered as in the hub. A shell can also be built apart, as a plugin: one assembly in `Shells\` beside `default.xex` with `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, referencing Silverdash's build without copying it (the Silverdash360-Blades repo is one). Settings then offers "Dashboard style"; a file named `shell-hub` beside `default.xex` starts the hub whatever the setting says.
- **A new hub section**: implement `IDashboardModule` (or derive from `DashboardModule`) and add it to `ModuleRegistry`, or call `ModuleRegistry.Register` before the hub is shown. A section gives a view, a header, an order and a legend, and hands the D-pad's left and right edges to the hub with `ForwardEdges`.
- **A new basic setting**: add a `BasicSetting` to `BasicSettings.All` with `Since` one higher than the newest. Settings lists it, and the welcome screen opens once after the update that brings it, with it marked new.
- **Telling more apps from games**: add an `ITitleClassifier` to `Library.Classifiers`. Classifiers are asked in order and the first answer wins.
- **Another content source**: implement `IContentSource`, for example to list packages from a network share, and pass it to `Library`.
- **A new view of titles**: the kit's `TileGrid` takes any `ITileTemplate`. Its `RowTemplate` makes rows from a `RowData` description, and `CoverTileTemplate` here makes covers.
