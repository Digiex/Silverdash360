# Development

Silverdash360 is C# and XAML for the Xbox 360's Silverlight platform, built with the [Silverlight360](https://github.com/Digiex/Silverlight360) SDK.

## Building

You need what Silverlight360 needs (see its [getting started guide](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), including a runtime profile (see [The runtime](#the-runtime)). First, once after cloning, in PowerShell:

```powershell
.\tools\Configure.ps1
```

It finds Silverlight360: `-Sdk <folder>`, the `SILVERLIGHT360` environment variable, the last configuration, or a `Silverlight360` clone next to this repository; with none, it offers to clone it there (`-CloneSdk` without asking). It then runs Silverlight360's own `tools\Configure.ps1`, which checks MSBuild, the Silverlight 3 SDK and the runtime profile, gets XboxNGen and finds xenia-edge (or offers to download it); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` and `-NonInteractive` go to it. Then it downloads [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https)'s release, which the package needs for HTTPS, checks it against its SHA-256 and unpacks it into `lib\Silverlight360.Https` (git ignores it). Last it checks what this repository's other tools need, all optional, as building needs none of it: Python 3.7 or later for `tools\deploy.py`, `tools\screenshot.py` and the tests, the GitHub CLI for `tools\Release.ps1` and MkDocs for the docs. What it found goes to `config.json` (git ignores it), so the other tools need no `-Sdk`; `.\tools\Configure.ps1 -Show` prints it. Run it again after installing something it reports missing, or to update XboxNGen.

Then:

```powershell
.\tools\Build.ps1 -Debug
```

Every build is one of two:

- `-Debug` starts with the debug server on (see below) and lands in `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` and the tests use it.
- `-Release` starts with the debug server off, until Settings > **Debug server** turns it on, and lands in `src\Silverdash360\bin\Release\xbox\`. Builds for others are these. `tools\Run.ps1 -Release` runs it.

Both compile `Silverdash360.dll` to a native image, `Silverdash360.ni.dll`, with [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (as the SDK's `Build-XboxApp.ps1` does by default; see its [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) page), so the dashboard's code runs compiled instead of through the runtime's IL interpreter: on a console its benchmarks run tens to hundreds of times faster. That runs [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b or later), the one `tools\Configure.ps1` set up, for a minute or so, and can't while another xenia-edge runs. `-NoNGen` builds without the image, quicker; that package runs interpreted. The image is unsigned, which the consoles Silverdash360 runs on allow.

An image is bound to the exact `Silverdash360.dll` it was made from: one left beside a newer `Silverdash360.dll` stops the runtime as it starts. A build always has a matching one or none, and `tools\deploy.py`, `tools\Run.ps1 -Install` and the in-app update rename or delete an installed image when what they put in has none. Settings lists **XboxNGen** while the image is loaded, as XboxNGen's license asks.

`-AppOnly` writes Silverdash360's own files alone, without the runtime but with the native image, into `bin\<Debug|Release>\app\`. The image is made in the whole package first, which stays in `bin\<Debug|Release>\xbox\`, and fits only a runtime made from the same donor app as the SDK's profile (Plex's, as the base package's is); `-NoNGen` leaves it out. `-Sdk` picks another SDK than the one `Configure.ps1` found, as the `SILVERLIGHT360` environment variable does.

The package runs as the title the SDK's runtime profile came from (Plex by default), so it's started like that app. The debug server listens on port 4601 without a password, which is why Release builds leave it off: turning it on lets anyone on the network control the dashboard.

## The runtime

Silverdash360 runs on the Silverlight platform the console's own apps shipped with: the runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` and the rest) and its framework assemblies. They're Microsoft's and the donor app's, so GitHub releases have only Silverdash360's own files, and users get the runtime with the base package from the [Digiex thread](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (see [Installing](install.md)). To build Silverdash360, or to make the base package, make the runtime yourself from the Plex app for Xbox 360, version 0.0.0.7, extracted; the [Silverlight360 getting started guide](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) says where to get it and how to extract it. In PowerShell in the Silverlight360 folder:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

The runtime is the `runtime\plex-2015\package` folder it makes, once for every version of Silverdash360. A build puts it and Silverdash360's files together; so does copying a release zip's files over a copy of that folder. The package's `default.xex` is the platform's, changed to drop the donor app's title, so it starts only on a console that runs homebrew.

## The Avalonia build

The next version runs on .NET 10 and Avalonia, with the [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) beside this repository in place of Silverlight360. It's on the `avalonia-port` branch, where the rest of this page (`Configure.ps1`, `Build.ps1`, `Release.ps1`, the Silverlight runtime) doesn't apply:

```powershell
cd ..\Xbox360ADK
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

The package is in `src\Silverdash360\bin\Release\xbox\`. A file named `debug-server` beside its `default.xex` turns the debug server on for a test; `PLUGINS.md` has plugins and `AVALONIA.md` how it's made.

### Releasing it

1. The tests pass on a console, retail ones too (`tests/run_tests.py`), with the build that's going out.
2. `docs` and its pictures say what the new version does, and `Silverdash360Version` in the project file is the new version. Commit.
3. `AutoUpdate.zip` is the `silverlight-autoupdate` branch's (its `AUTOUPDATE.md`); it's the same in every release.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` builds the zips into `dist` and checks them: everything committed, the version above the last release's, the package of this commit, its native images and licenses there, nothing left from a test in it. `-Trial` turns what it finds into warnings, for zips that stay on your PC. `.\tools\Release-Windows.ps1` builds the PC's, `Silverdash360-Windows-<version>.zip` (64-bit Windows with its own .NET, and `files.txt` naming every file), with the same checks; the PC build's updater takes only that one.
5. Fill in `dist\release-notes.md`. The update screen of 0.5.0 shows the first 12 lines as plain text, so how the update goes comes first.
6. Tag the commit `v<version>`, push the tag, and make the release a draft with the four zips and their `.sha256` files. Check that `AutoUpdate.zip` is the first by name: 0.5.0 takes the first zip there is.
7. Try it before it's public: a server on the PC that answers as GitHub does, and `update.url` on a console with 0.5.0 (`AUTOUPDATE.md`).
8. Publish the draft. Keep `Silverdash360-<version>-build.txt`: it has the commits and the runtime the release was built from.

## Releases

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` makes a Release build of Silverdash360's own files (`Build.ps1 -Release -AppOnly`, the ones the SDK's `XboxAppOnly` lists), zips them with an `INSTALL.txt`, and publishes the zip on GitHub Releases with the commits since the last release as its notes. The zip has no `default.xex`, runtime or framework assemblies, nor images of them: those are Microsoft's and the donor app's, and the script stops if one is there, so whoever installs it lays it over the base package or a runtime profile of their own.

The zip always has the native image of its `Silverdash360.dll` too, which the build makes in the whole Release package, and `NativeImage.txt`, the runtime the image was made against: each of the runtime's native images and `xcoreclr.dll`, with its size. The base package's runtime is that one (Plex's). The in-app update installs the image only when the files in the dashboard's folder match the record; otherwise it leaves the image out and the dashboard runs interpreted. `INSTALL.txt` says to leave it out by hand over another runtime.

Every release has a higher version than the last, tagged `v<version>`. That's `Silverdash360Version` in `Silverdash360.csproj` when it's higher than the last release's, so a minor or major version can be set by hand; otherwise the script raises the last release's patch number (or the part `-Bump Minor` or `-Bump Major` names). A new version is committed to the project file and that commit pushed, so the release is built and tagged from it; everything before it has to be committed and pushed already. The release's title has the build number settings shows. The script needs the GitHub CLI (`gh`) signed in. `-DryRun` shows the version, builds the zip and shows the notes, without committing, pushing or publishing. `-Highlight 'Huge performance improvements'` puts lines at the top of the notes, above the commits; the update screen shows the notes' first lines. `-NotesFile <file>` uses a Markdown file of notes written for the dashboard's users instead of the commits; the update screen shows its first 12 lines as plain text, so put what matters most first, a line each.

`.\tools\Release.ps1 -Console` makes the base package that the [Digiex thread](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) offers, and releases nothing: the whole Release package, runtime included, in a `Silverdash360` folder (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) to copy to the console. It has the donor app's and Microsoft's files, so it's posted on Digiex rather than on GitHub. Beside the folder it has `install_updates.cmd` and `install_updates.command` (`tools\package`), which download the latest GitHub release and put its files into the folder as the dashboard's own update does: checked against GitHub's SHA-256, without `INSTALL.txt`, and without the native images over another runtime than `NativeImage.txt` lists.

## The documentation

This site is the `docs` folder, built with [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). A push to `master` that changes it publishes it to GitHub Pages (`.github/workflows/docs.yml`). To preview it:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Debug server and tests

While the debug server is on (from the start in a Debug build; in a Release build once Settings > **Debug server** turns it on), it takes commands on TCP port 4601, one line each, and answers with a line of JSON: what the library holds, the console's functions called directly, memory, the log, what's on screen, button presses, frame rates and benchmarks of the dashboard's own work. Settings shows its address. The setting is kept, so a build deployed over one with it on starts with it on; it has no password, so anyone on the network can control the dashboard while it's on.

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

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` gives xenia a content folder of its own, so the dashboard can be tried on a known set of packages without touching xenia's (see [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). The dashboard needs the XAM functions below, which xenia-edge doesn't have yet; they're on the `pr-dashboard-content` branch, to be proposed to xenia-edge.

| Function | What the dashboard uses it for |
|---|---|
| `XamContentAggregateCreateEnumerator` | Every package of every title, as the console's dashboard lists them |
| `XamContentGetMetaDataInternal` | A package header's names, description and art |
| `XamContentLaunchImageInternalEx` | Starting a package |

xenia's hard drive has only its `Content` folder, so a build run from `bin\Debug\xbox` can't save its library, art or logs. To have it save them, install it under the content folder: `-Install` copies the build to `<ContentRoot>\Silverdash360` and runs it from there, where the dashboard finds itself as `/Hdd1/Content/Silverdash360` and keeps its data in `Data` beside it. `-Fresh` deletes that `Data` first, as a new install.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Screenshots for the docs

`tools/docs_screenshots.py` takes the docs' screenshots from a running dashboard; `tools/Screenshots.ps1` does it in xenia, a language at a time, as a console set to that language and a country that speaks it, with the test library's titles:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

English ones are `docs/images/<name>.webp`, others `<name>.<language>.webp`, which the docs' pages in that language show ([Translating the docs](translating.md#translating-the-docs)).

### The test library

To try the UI with a library of any size where there's little installed, as in xenia, Debug builds have a test library: made-up packages for real titles, listed with the console's own. The shelves, filters, search, storage and title pages treat them as real packages, and their box art and details come from x360db and xdb by title ID, as any title's do. Nothing of them is on a drive, so starting one only says it's in the test library, and they aren't kept in the library cache.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (or the debug server's `library.test`, on a console too) takes how many titles of each kind: Xbox 360 games, Arcade, Indie and XNA, original Xbox games and apps, up to 50 each here, or `all` for every one, about 7,000, or `off`. `library.test` reads the library again at once. In xenia, keep to 300 or so of each kind: with more, xenia stops with "Overflowed stackpoints" while the library is read, which a console doesn't (it shows 1,000 of each kind, about 3,800 titles, beside its own). The first 12 games each have an add-on, a title update and a save, for the title page's content. They're on a storage device of their own, **Test library** in the shelves' options.

The titles are `tests/library/TestLibrary.tsv`, which `tools/test_library.py` makes: the Xbox 360 games from x360db's `games.json`, the original Xbox games from xdb, and the apps from an extracted app dump (`--apps <folder>`, each app's folder with its `default.xex`, read with xextool). Run it again to bring the titles up to date.

To sign a profile in at the start, pass `--logged_profile_slot_0_xuid=<offline XUID>` in `-ExtraArgs`; xenia keeps the flags it's given in its config, so clear that line there to start with nobody signed in again. Signing in and out while the dashboard runs is xenia's Profile menu.

The dashboard writes what it does to xenia's log as `(DbgPrint) [Silverdash] ...`. For the FTP server, run with `--systemlink_transport=off` (for example `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): otherwise xenia's System Link emulation carries the dashboard's sockets and nothing listens on the PC. xenia moves port 21 to 10021, and the hard drive has only its `Content` folder there.

## How it works

Everything is C#. The console's own functions are called with `DllImport` by ordinal, with structures passed as pinned big-endian buffers: `NativeBuffer` and `BigEndian`, from Silverlight360's common library, Silverlight360.Common ([its docs](https://digiex.github.io/Silverlight360/common-library/)), which the SDK's build references and packages beside `Silverdash360.dll`, with its own native image.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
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

**Media**: the platform's player plays only from a URI, so the dashboard serves a file on a drive to it over HTTP on the console itself (port 4602, with a key made up at each start in every URL). A media server's files go through the same server, as the player won't play from another machine. Media servers are found with an SSDP search and browsed through their ContentDirectory; `tests/dlna_server.py` is a small one for trying it.

**Art** (`Services/MarketplaceArt.cs`): box art, the background, the banner and the tile come first from [x360db](https://github.com/xenia-manager/x360db), its own copies on GitHub Pages (`titles/<title ID>/artwork/`; an original Xbox game's under its Xbox Originals release, as the Marketplace has it), kept as `Data\Art\<title ID>\x360db-<file>`, for what isn't kept from the Marketplace already (art kept from it stays). An original Xbox game's box art that x360db doesn't have comes from [xdb](https://github.com/xemu-project/xdb), its cover's 256 by 365 thumbnail (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, so 4D530002 is `MS/002`), under the game's own ID, kept as `xdb-boxartlg.jpg`; without them, and for screenshots, from the Xbox Marketplace (`download.xbox.com` and the catalog, over HTTP). A title's details (its name, description, genre, developer, publisher and release date) come from x360db's `info.json` too, kept as `x360db-info.json`, and from the catalog only for a title x360db hasn't got. GitHub serves only HTTPS. The platform's `HttpWebRequest` does HTTPS, but only with the console's old certificate authorities (it reaches `api.github.com` and GitHub Pages today, not `github.com` or `example.com`) and on the UI thread, so it goes through [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl on Mbed TLS with TLS 1.2 and 1.3, as `https360.dll` beside `default.xex` with `cacert.pem`, Mozilla's root certificates, called through `HttpsClient` in `Silverlight360.Https.dll`, which the project references. The app starts it with a 16 MB heap (`App.xaml.cs`), not the library's 96 MB. `tools\Configure.ps1` downloads them from its GitHub release, checked against its SHA-256, into `lib/Silverlight360.Https` (git ignores it); a newer release is a change of `$httpsVersion` and `$httpsSha256` there. It loads at 0x8D000000, a base free in a Silverlight app's process on the console. A file a source doesn't have leaves a `.missing` marker, asked again after 7 days, and a source that can't be reached is left for 2 minutes without holding up the other. The debug server's `net.https <url>` makes a request through Silverlight360.Https. `net.dropin` registers Silverlight360.Https's drop-in (`HttpsRequestCreator`) for `https://` until the dashboard starts again, so `net.fetch` (an `HttpWebRequest`) and `net.webclient` (a `WebClient` GET, or with a body a POST) go through it; the dashboard itself doesn't register it.

**System settings** (`Services/ConsoleSettings.cs`): the Xbox Dashboard's Console Settings (dash 2.0.17559) read and written as it does: XConfig settings through `ExGetXConfigSetting`/`ExSetXConfigSetting` (user category 3, Xbox category 7), the video driver's options (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` and the system controller for the remote. Network Settings (`Services/NetworkSettings.cs`, `Native/XNet.cs`) goes through xam's network configuration (`XnpLoadConfigParams`/`XnpSaveConfigParams`, then `XnpConfig`; xam keeps it encrypted in XConfig category 5) and the wireless adapter's options (`XNetGetOpt`/`XNetSetOpt`); Network Statistics measures with the console's sockets, a UDP echo to `x1ds.xboxlive.com:3074`, an upload to `networktest.xboxlive.com` and an HTTP download from `speedtest.xboxlive.com`, as the Xbox Dashboard does. System Info (`Services/SystemInfo.cs`) reads the serial number and console ID with `XeKeysGetKey`/`XeKeysGetConsoleID`, the kernel's versions from its exports, and the support codes as the Xbox Dashboard builds them, except E and P: `XamPackageManagerGetAuthoritativeManifestVersion` takes the console down when an app calls it, so those two are left out. For an HDMI or DVI display the resolution list adds the modes `VdEnumerateVideoModes` gives, but that calls back into managed code, which the console's runtime refuses (xenia's display never gets that far); the HDTV list is shown instead. A resolution is recorded with `VdSetDisplayModeOverride`, and `VdSetDisplayMode` then puts the output in the mode the settings and the override give. The kernel forgets the override when a title ends and works the mode out from the settings alone, and on HDMI those give only 60 Hz modes; so a mode they don't give (576p, 720p or 1080p at 50 Hz, or a timing on trial) is kept in `Data\display-mode.txt` and set again at each start before the display opens (`Services/DisplayModes.cs`), and dropped when the cable changes. Its lists, the 83 time zones, 42 locales and the language lists, are in `ConsoleSettingsTables.cs`. Silverdash360 then starts again, to open its display at the new size, and for a resolution keeps the old one in `Data\display-trial.txt` to put back unless the start in the new one is confirmed within 10 seconds. Started again from a page of settings, it goes back to that page through the Settings section and System settings (`Data\settings-return.txt`), so B comes back the same way. The system controller's set commands (Remote Control's 0x95) go with no reply buffer: `HalSendSMCMessage` waits for a reply with the kernel held, and they send none. The debug server's `xconfig.get <category> <setting> <size>` and `xconfig.av` read them. `display.state` gives the output's mode, the cable, the video flags and the modes the display takes; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` sets any mode the kernel has a timing for at that rate, as the Display settings do (the resolution setting and the cable's timing, 0x2B), says whether the settings alone give it, takes it into use and starts again (with `test`, only asks); `display.state` shows the override in force; `display.regs <index> [count]` reads the display controller's registers; `display.clear` clears the override and the saved mode.

**Updates**: the latest release comes from GitHub's API over HTTPS through Silverlight360.Https (see **Art**), on a background thread, and the zip from the release's download, following its redirect to GitHub's file storage. 0.1.4 and earlier fetch through the platform's `HttpWebRequest`, which reaches GitHub's API with the console's own certificate authorities; Silverlight360.Https keeps updates working if GitHub's certificates move to an authority the console doesn't know. The zip is checked against the release's size and SHA-256, its files written next to the dashboard's as `.new`, each running file renamed to `.old` (the system allows that for a file in use) and the new one put in its place; a failure puts the old ones back. A release's native image goes in only over the runtime its `NativeImage.txt` records; without it, the update renames an installed `Silverdash360.ni.dll` to `.old` as well, and the dashboard runs interpreted. The dashboard starts again, and the next start deletes the `.old` files. Debug builds don't look by themselves; the debug server's `update.check`, `update.verify` and `update.install` test it.

## Extending it

- **Another look**: implement `IDashboardShell` and add it with `ShellRegistry.Register` under an id; the `Shell` setting picks it at the next start (no id it knows, and the hub starts). A shell has its home page and any pages of its own, and names its sections by id for the debug server and `ShellFlows`; it draws the lists in `Lists/` its own way and opens the shared pages through `DashboardContext`. Make a `ShellFlows` and say when the home page is shown and left, so the welcome screen, the display trial and updates are offered as in the hub. A shell can also be built apart, as a plugin: one assembly in `Shells\` beside `default.xex` with `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, referencing Silverdash's build without copying it (the Silverdash360-Blades repo is one). Settings then offers "Dashboard style"; a file named `shell-hub` beside `default.xex` starts the hub whatever the setting says.
- **A new hub section**: implement `IDashboardModule` (or derive from `DashboardModule`) and add it to `ModuleRegistry`, or call `ModuleRegistry.Register` before the hub is shown. A section gives a view, a header, an order and a legend, and hands the D-pad's left and right edges to the hub with `ForwardEdges`.
- **A new basic setting**: add a `BasicSetting` to `BasicSettings.All` with `Since` one higher than the newest. Settings lists it, and the welcome screen opens once after the update that brings it, with it marked new.
- **Telling more apps from games**: add an `ITitleClassifier` to `Library.Classifiers`. Classifiers are asked in order and the first answer wins.
- **Another content source**: implement `IContentSource`, for example to list packages from a network share, and pass it to `Library`.
- **A new view of titles**: `TileGrid` takes any `ITileTemplate`. `RowTemplate` makes rows from a `RowData` description, and `CoverTileTemplate` makes covers.
