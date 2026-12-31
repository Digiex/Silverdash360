# Testing on a console

The dashboard has a debug server: a TCP port that takes commands while it runs, for testing and debugging on a console that has no development kit. The tests here drive it from a PC.

Every build has the server (`src\Silverdash360\Debugging\`); Settings > **Debug server**, the last setting, turns it on and off at once, and the choice is kept. It's off by default (on in a build that defines `DEBUG_SERVER`). A file named `debug-server` beside `default.xex` turns it on for that run, from the start, without changing the setting.

**It takes no password.** While it's on, anyone on the network can read what the dashboard knows, read files on its drives and drive its UI. Use it on a network you trust, and leave it off on builds for others.

## Deploying a build

`tools/deploy.py` updates the dashboard on the console and starts the new build, so a change can go from the PC to the console and through the tests with one command:

```bash
python tools/deploy.py 192.168.1.20
python tools/deploy.py 192.168.1.20 -- --suite functional
```

With the dashboard running, it:

1. asks the dashboard where it runs from (`app.location`: the folder its D: drive links to). That's the target, unless it's on no drive the dashboard knows or one that can't be written, such as the disc; then the target is `/Hdd1/Apps/Silverdash360`. `--target` picks another.
2. starts the dashboard's FTP server with anonymous logins allowed until the dashboard starts again (`ftp.anonymous`; a build without it gives its user and password through `ftp.start`) and uploads the files that changed since the last deploy. A `.deploy-manifest.json` in the folder keeps each file's hash, so after the first time it's usually only `Silverdash360.dll`.
3. starts the new build (`app.launch`), waits for its debug server and checks it's the build uploaded (`.deploy-id`).
4. runs `tests/run_tests.py` with what comes after `--`, if anything does.

A running dashboard's files aren't overwritten. When the target is where it runs from, the build goes to `<target>/_update` instead, with a `deploy-install.txt` naming the target and the changed files. The dashboard started from there copies those files into the target and starts it. If that fails, it starts the dashboard from `_update`, and deploy.py prints the error and the log. The first time, `_update` gets the whole package (about 107 MB); after that, only what changed. `--mode direct` uploads into the target anyway, and `--mode staging` stages even when the target isn't the running folder.

When the dashboard isn't running, give another FTP server with `--ftp host:port --user ... --password ...` (a homebrew dashboard's, for one); the files go straight into the target, and you start it yourself. `--no-launch` uploads without starting anything, and `--full` uploads every file.

The package is the Avalonia build's, `src/Silverdash360/bin/Release/xbox` (README.md, "Building it yourself"); `--package` names another. Staging needs the running build's debug server, since that build does the install.

`tools/screenshot.py` saves what the dashboard shows as a PNG: the dashboard draws its screen into a file (`ui.screenshot`), and the script copies it off over the dashboard's FTP server.

```
python tools/screenshot.py 192.168.1.20 menu.png
```

Only what the dashboard draws is in it: the Guide, the console's notifications and video that the player puts on screen itself are missing.

`tools/docs_screenshots.py` takes the screenshots in `docs/images`, which the README, the docs and the website show. It goes to each screen, waits for its covers and the Silverdash360 logo, draws them all, then copies them off and saves them at 960x540; the shelves' views and the theme are put back afterwards. `--only` takes some of them again, `--title` and `--query` pick the title page and the search shown, and `--theme` takes them with another theme.

```
python tools/docs_screenshots.py 192.168.1.20
python tools/docs_screenshots.py 192.168.1.20 --only home games-covers
```

They show the console's own titles, profile and theme.

In xenia, run with `--systemlink_transport=off` (if your build has that option; one without it doesn't start with it) and `--ftp-port 2121`, since xenia moves ports below 1024, and with a `--target` under `/Hdd1/Content`, the only folder of its hard drive xenia has. xenia mounts a launched title's folder as `\Device\Package_0`, a relaunched one's too, and read-only without `--allow_game_relative_writes=true` (which the kit's `Test-XboxApp.ps1` gives), so `app.location` can't name it, and an update doesn't install there even when it can be written: a throwaway build whose `AppFolder.Path` gives `/Hdd1/Content/Silverdash360` for that device does it. Relaunching needs xenia-edge's `pr-socket-accept-relaunch` fix: before it, a title that relaunched while a thread waited in `accept` crashed the emulator at its next socket.

## The PC version's tests

`python tests/pc_tests.py` tests the PC version (docs/pc.md) on the PC it's built on, with no window and nothing started: build `src\Silverdash360.Pc` in Release first. It makes up a PC in a temporary folder (launchers' install records with made-up games), checks what each source lists there and how each game would start, then runs the program with `--headless --dry-run --debug-server` on it and drives it: the sources' switches in settings, the right mouse button on a tile, a title's actions (box art, background, launch parameters, removing and putting back), the links, whose pages are only recorded, the covers fetched from the launchers' servers, which a server of the test's own on this PC stands for, and updates from servers whose certificates can't be checked (made with `openssl`, Git for Windows' will do; skipped without it). The real PC's launchers aren't read; `Silverdash360.exe --list-sources` prints what they have.

`python tests/pc_plugin_tests.py` tests plugins and dashboard styles loaded while the PC version runs (PLUGINS.md, "On a PC: no restart"), the same way: no window, nothing started, nothing asked of the internet. It builds two versions of a test plugin and of a test style (`tests/plugins/reload`, `tests/plugins/hotshell`) against the PC build and runs a copy of that build from a temporary folder, so the build's own `Plugins` folder isn't touched. Without ever restarting it, it copies the plugin in, writes the second version over it, deletes it while its page is shown, turns it off and on, has the store install, update and remove it (an index of the test's own, the packages from a server on this PC), and picks, replaces and takes away the style.

## The update test before a release

No release is published until it has updated itself twice: `tools\Test-ReleaseUpdate.ps1` runs it and `tools\Publish-Release.ps1` refuses without its result. For each of the two zips a release carries for a dashboard's own updater (`Silverdash360-Xbox360-<version>.zip` and `Silverdash360-Windows-<version>.zip`) it takes three zips: the last release's, the one going out, and the same commit built again under a later, made-up version (999.0.0). `tests/release_update.py` then has each installed by the version before it:

1. The last release, unpacked as a new install, is told to look for an update (`update.check`) at a server on this PC that answers as GitHub does (`tests/release_server.py`: the release with each file's size and SHA-256, and the file sent on to another address with `%20` in it, as GitHub's storage is). It finds the new version, A is pressed on its update page, and it downloads, installs and starts it.
2. The new version, as that left it, is offered the later version the same way, and installs and starts that.

After each, the run that answers must be the new one. It names its version to the server when it asks (`User-Agent`), every file of the zip is there as the zip has it (by size and CRC on a PC, by size on a console), the version replaced is in `bak`, nothing of the swap is left (`_release`, `updating.txt`, `.new` and `.old` files), and two files that aren't a build's are still there. The old version must also have asked for the zip itself, at the address it was sent on to.

The Windows zip is tried on this PC: a copy in a temporary folder, run with `--headless --dry-run --debug-server`, so no window opens, and with a made-up PC that has no launchers. Close a Silverdash360 that runs with its debug server first, as the copy listens on the same port. The Xbox 360 zip needs a console with a dashboard running and its debug server on (`-Console`): that dashboard carries the files over (`net.receive`), starts the copy (`app.launch`) and is started again at the end. The copy goes to `-Folder` (`/Hdd1/Apps/Silverdash360-UpdateTest` by default), which must be new or one the test made: it leaves a file named `update-test` there, and a `debug-server` file, which turns that copy's debug server on. The folder stays afterwards, holding the later version; delete it, or leave it for the next test, which writes the last release over it.

    .\tools\Test-ReleaseUpdate.ps1 -Console 192.168.1.20
    .\tools\Test-ReleaseUpdate.ps1 -Platform Windows
    .\tools\Publish-Release.ps1 -Check

When both updates of a zip pass, its name and SHA-256 go into `dist\Silverdash360-<version>-update-test.json`, with the versions and how long each update took. A run that fails, times out or stops part way takes that zip's result out of the file and ends with an error. `Publish-Release.ps1` wants a result for both zips whose SHA-256 is the file's own, that started from the last release, has both updates, and, for the Xbox 360 zip, ran on a console; a zip built again after its test needs the test again. It has no switch to leave the test out.

It doesn't try the first step of a console on 0.5.0 or older, which goes through `AutoUpdate.zip` (the same file in every release), nor GitHub itself: try an update from the release's own files once it's out as a pre-release (docs/development.md, "Releasing").

## Running the tests

You need Python 3, with nothing else installed. Start the dashboard, find the console's address under Settings > Debug server, and then (a development kit has two addresses: XBDM's, and the title's, which Settings shows and XBDM's `altaddr` command gives; use the title's):

```bash
python tests/run_tests.py 192.168.1.20
```

| Option | |
|---|---|
| `--suite api,functional` | Which suites to run: `api`, `functional`, `plugins`, `media`, `formats`, `performance` (all of these by default), `store`, `upgrade` (only when named, as they install things on the console). |
| `-k name`, `-x name` | Only the tests whose name contains it, or all but them. |
| `--quick` | Fewer iterations: for xenia, and for a quick check. |
| `--json results.json` | Writes the results, notes and metrics. |
| `--save-baseline perf.json` | Writes the performance metrics, to compare later runs with. |
| `--baseline perf.json` | Fails when a metric got worse than that file's by more than `--tolerance` (25% by default). |

The exit code is 0 when everything passed and nothing regressed.

The suites:

- **api**: the protocol, and the console's functions the dashboard uses: system version and memory, sign-in, content enumeration, package headers, tiles, played titles and achievements, the network address, and file system listings and reads.
- **functional**: the library loads and its lists agree, titles are found by key and ID, search finds what it should, a refresh keeps the library, the cache holds what the library has, the hub's sections and bumpers, the D-pad moving a selection, A opening a title and B coming back, every other page opening with the focus on it and closing (the console's settings and the display's state not in xenia, which hasn't the kernel's list of display modes), picking each language (the one picked before is put back), the display's state (only read), the clock, several clients, the log.
- **plugins**: Silverdash's own plugin pages, and how plugins and shells load and fail: one that works, one whose `Start` throws, a broken `plugin.json`, a wrong ID, a newer API, no DLL, and a shell that throws. Those need a package with them in it:

  ```bash
  python tests/plugin_package.py build/plugin-package
  ```

  It adds them to a copy of the Release build. Run that in xenia, or on a console in a folder of its own, and then the suite.
- **media**: the media section's sources, a media server (found by the search, or the one `SILVERDASH_DLNA` gives by its description URL), a picture shown, a video playing in the player with its position going on, a drive's file and an HTTPS one through the console's media server. The picture and video are made with the PC's ffmpeg, sent to the dashboard's `Data` folder and deleted again; where that can't be, it looks for some on the drives and servers, and skips what it doesn't find.
- **formats**: short clips made with the PC's ffmpeg, one for each container and codec, each sent to the console, played for a few seconds and deleted: the position has to advance, sound play and video frames be decoded; plus seeking, video in a codec the player hasn't, and a file that isn't media. In xenia, whose copy of the dashboard can't be written to, serve them from the PC instead: `python tests/media_clips.py build/clips --serve 8300`, with `SILVERDASH_FORMATS_URL=http://<pc>:8300`.
- **store** (only when named): the list, and installing, updating and removing `Adk360-StoreTest`, the store's own test app. It's skipped if that app's folder is already there, and no other app is touched.
- **upgrade** (only when named): installs the Release build over the dashboard that runs, as an update does, and checks that every file is there, the `Data` folder kept, and a library no build has and files left by a swap tidied away; and that a zip with no build in it is refused. It runs only where the dashboard's folder has a file named `upgrade-test`: use a copy in a folder of its own.
- **performance**: the benchmarks (interpreted code next to the framework's, and the dashboard's own work on the library on the console), searching, reading the cache, enumerating and reading headers, a full refresh, memory, the frame rate when idle and while scrolling the games and apps, and opening a title's page.

Performance numbers depend on the library, so compare runs on the same console with the same content. The console's clock counts whole milliseconds; each metric has a noise floor below which a difference doesn't count as a regression.

### In xenia

Run xenia-edge with `--systemlink_transport=off`, or its System Link emulation takes the socket and nothing listens on the PC. The port is above 1024, so xenia doesn't move it.

Then, while it runs, point the tests at `127.0.0.1` with `--quick`.

## Commands by hand

`tests/debugclient.py` is an interactive shell:

```bash
python tests/debugclient.py 192.168.1.20
```

```
> library
> library.search halo
> ui.press rb
> bench record.parse 500
> memory collect
> log 20
```

`help` lists every command with its arguments. The main ones:

| Command | |
|---|---|
| `info`, `memory [collect]`, `log [count] [text]` | The console, memory (managed and the kernel's counts), the latest log lines (the last 1000 are kept), or the latest with the text in them. |
| `time` | The runtime's local time and zone (`TimeZoneInfo.Local`, its offsets in January and July, `TZ`) beside the console's local time by its settings, which should agree. |
| `log.write <text>` | Writes `Marker: <text>` to the log, to find a moment by in it later. |
| `log.file [count] [text]` | The latest lines of `default.log`, the console output since the start (the runtime's lines too), which XBDM can't read while the dashboard runs; with text, only lines with it. |
| `library`, `library.titles`, `library.title`, `library.content`, `library.search` | What the library holds. |
| `library.refresh [full]`, `library.wait`, `cache.load` | Refreshing, and reading the cache: the console's packages and the signed-in profile's. |
| `library.types [parallel]` | The listings a start makes, one after another or at once, timed. |
| `xam.*`, `net.address`, `fs.*` | The console's functions, called directly. Only reads, but for `fs.delete <path>`, which deletes one file, and `fs.mkdir <path>`, which makes a folder (and those above it) for `net.receive` to write into. |
| `ui.state`, `ui.section`, `ui.navigate`, `ui.back`, `ui.press`, `ui.key` | What's on screen, and driving it. |
| `ui.fps`, `ui.scroll` | Frame rate when idle, and while moving a grid's selection a step per frame, with the steps' own work and the tiles made. |
| `bench.list`, `bench <name> [iterations]` | Timed runs of the dashboard's work. |
| `ui.timeline <button> [ms]`, `ui.motion [name value]...` | What a press costs: its own work, the first frame after it, a page's arrival and readiness, the frame gaps; and the animation settings, changed live. |
| `media.sources`, `media.search`, `media.add <url>`, `media.list`, `media.play`, `media.state`, `media.next` | The media section: sources, media servers, folders, playing and what the player is doing. |
| `app.location`, `app.launch [path]`, `ftp.start [port]`, `ftp.anonymous [on\|off]`, `ftp.stop` | Where the dashboard runs from, starting a build, and the FTP server, for deploy.py. `ftp.anonymous` lets `anonymous` log in with any password until the dashboard starts again; it's never saved. |
| `net.offline [off\|dns\|noroute]` | Makes requests to the internet fail as on a console without it, leaving servers on the network alone: `dns` as with no network or DNS server, `noroute` as when the router has no internet, so requests wait until they time out. |
| `syscache.find [name]`, `fs.copydevice <devicePath> <path>` | Files the system keeps in the hard drive's system cache, such as the dashboard parts it downloads (`Dash.MP.ContentExplorer.lex`): which mount of the cache opens and what's in it whose name contains `name`, and copying a file by its kernel path to one the FTP server serves, such as `/Hdd1/ContentExplorer.lex`. |
| `ui.screenshot [name]` | Draws the screen into `Screenshots\<name>.argb` in the data folder, for `tools/screenshot.py` and `tools/docs_screenshots.py`. `ui.state` says how many images are still loading (`imagesPending`) and how much of the hub's logo shows (`logoShown`). |

A controller's button events can't be made from code, so `ui.press` does what the button does instead: it calls the focused grid's `TileGrid.Press`, then the hub's `HubPage.Press`, then the frame's back for B. Pages with their own button handling, such as the search page's keyboard, aren't reached that way. `ui.key <name or hex code> [keyboard|remote] [count]` goes the whole way: it gives the app a key of a USB keyboard or a button of a remote as the console would, and says which device the legends are for.

## A media server for testing

`tests/dlna_server.py` serves a folder as a DLNA media server: SSDP, ContentDirectory browsing and files with byte ranges.

```bash
python tests/dlna_server.py path/to/media
```

On a PC whose firewall drops SSDP answers to other programs (Windows does unless the program is allowed), the search finds nothing; add the server by URL instead, with the debug server's `media.add http://<pc>:8200/description.xml` or `SILVERDASH_DLNA` for the tests.

## Tuning the animations on a console

`src/Silverdash360/Controls/Motion.cs` holds every animation's length and what it animates: the grids' scroll, a hub section sliding in, page transitions, and whether a grid draws its tiles into one cached bitmap. `ui.motion` shows them and changes any while the dashboard runs, so they can be tried on the console without a build:

```
> ui.motion
> ui.motion scrollMs 120 sectionMs 140
> ui.timeline right
> ui.timeline a 1000
> ui.motion cacheGrids false        (taken by grids made from now: change section)
> ui.motion platformPages true      (pages made from now keep the platform's transitions)
```

`ui.timeline` presses a button and reports, in milliseconds from the press: `handlerMs`, the press's own work; `firstFrameMs`, the first frame drawn after it; `navigatedMs` and `readyMs`, when a new page arrived and when its transition ended and it took input; and the frame gaps (`frameMsMax`, `framesOver50ms`). The performance suite's `press_timing` records the same for a move, a section switch, opening a title and coming back, to compare with `--baseline`. Write the values that feel best into Motion.cs.

## The protocol

A plain TCP connection to port 4601. The server sends a greeting, then answers each line with one line of JSON:

```
{"ok":true,"command":"hello","result":{"server":"Silverdash360 debug server","protocol":1,"commands":36}}
library.search "two words"
{"ok":true,"command":"library.search","ms":4,"result":{"query":"two words",...}}
no.such.command
{"ok":false,"command":"no.such.command","ms":0,"error":"Unknown command no.such.command. \"help\" lists them."}
```

A line is a command and its arguments, separated by spaces; an argument with spaces goes in double quotes. `ms` is how long the command took on the console. `quit` closes the connection. Several clients can connect at once.

## Adding to it

- **A command**: add it to one of the `IDebugCommands` classes in `src\Silverdash360\Debugging\`, or make a class of your own and list it in `DebugServer.StartDefault`. A command gets a `DebugRequest` and returns its result: a `JsonObject`, a list, a string or a number. Throw a `DebugException` for a failure the client should see. Work that touches the UI goes through `UiThread.Invoke`.
- **A benchmark**: `Add` it in `BenchCommands`' constructor, with a function that prepares what it needs and returns one iteration.
- **A test**: a function in one of `tests/suites/*.py` marked with `@test('suite')`. `tests/transfer.py` sends it files to the console. It gets a context: `t.call(command, args...)`, `t.check(condition, message)`, `t.equal(actual, expected, what)`, `t.skip(reason)`, `t.note(text)`, `t.metric(name, value)`, and `t.library()`, which waits until a library is shown (`settled=True` also waits for a refresh to end). See `tests/harness.py`.

Keep in mind that the console is slow next to a PC: a command that loops over thousands of items takes far longer there than in xenia.
