# Silverdash360 on a PC

The same dashboard runs in a window or full screen on Windows 10 and 11, 64-bit, with the games of the launchers and stores on the PC as its library. It's built from the same code as the Xbox 360 version. A release carries it as `Silverdash360-Windows-<version>.zip`, with its own .NET: unzip it into a folder you can write to (not Program Files, so it can update itself) and start `Silverdash360.exe`.

## What it does

- **Games** are the ones installed through Steam, Epic Games, GOG, the EA app, Ubisoft Connect, Battle.net, Rockstar Games, Amazon Games, itch and the Xbox app (Game Pass and the Microsoft Store's games): see [Where games and apps come from](#where-games-and-apps-come-from). Starting one asks its launcher to start it, as from the launcher's own library. A game installed or removed while Silverdash360 is open shows once its window is active again.
- **Apps** has the Microsoft Store apps that suit a TV (video and music apps), and the launchers and stores themselves, Steam's Big Picture among them, besides what you add.
- **Your own programs and shortcuts** (`.exe` and `.lnk`) are added from **settings > File browser**: pick one and press Y (F2) to add it to Games or Apps, or to take it out again. The first places in the browser are the desktop and the Start menu, where most programs have a shortcut, and after them **Microsoft Store apps**: every installed Store app, which has no shortcut file, to add the same way when it wasn't found by itself. Pressed on a folder, Y scans it from then on: the programs in it, and in each folder in it the program named after the folder, or its only one.
- **Jump back in** goes by Steam's times and by what you started here.
- Other files open in the program Windows has for them.

Covers and names of your own work as on the console: a `Silverdash360Art` folder beside the program (see [Games and apps](games-and-apps.md)), or **Rename**, **Change box art** and **Change background** on its page. The page also has **Remove from library**, and for what's started as a program **Launch parameters**: what's added to its command line, such as `-windowed`. They're kept by title in `title-options.txt` (the pictures in `TitleArt`) with the other [files](#its-files), so reading the library again doesn't lose them.

Links open in your browser: **About**, **Digiex** and **Built with** in settings, and **Read more in the browser** on the update page, which opens the release's page.

What needs the console isn't there: content packages, achievements, media, system settings and the FTP server. Nor are plugins that call the console.

**The store** lists what runs on a PC: the items whose `platform` is `windows` or `managed` (plugins and shells that run on both). The console's apps and games, and ConsoleMods.org's section, aren't shown. A plugin goes in the `Plugins` folder beside the program, as on the console.

## Where games and apps come from

Each launcher and store is read from what it keeps on the PC about its installs. Nobody is signed in, and nothing of theirs is changed. Finding the games and apps asks nothing of any server. Covers the launchers don't keep on the PC are then fetched from the stores' servers, which is on until you switch it off: [What the covers send](#what-the-covers-send) says what goes out.

| Source | Read from | A game starts by |
|---|---|---|
| Steam | `steamapps\libraryfolders.vdf` and each `appmanifest_*.acf`; covers from `appcache\librarycache` | `steam://rungameid/<id>`; with launch parameters, `steam.exe -applaunch <id>` and the parameters |
| Epic Games | The `.item` files in `ProgramData\Epic\EpicGamesLauncher\Data\Manifests`, without add-ons and what's half installed | `com.epicgames.launcher://apps/...?action=launch&silent=true` |
| GOG | The registry's `GOG.com\Games`, without add-ons | The game's own program, so it needs no GOG Galaxy |
| EA app | Windows' installed programs whose uninstaller is EA's, and each game's `__Installer\installerdata.xml` | `origin2://game/launch?offerIds=<id>`, else the game's program |
| Ubisoft Connect | The registry's `Ubisoft\Launcher\Installs` | `uplay://launch/<id>/0` |
| Battle.net | Windows' installed programs whose uninstaller is Blizzard's | `Battle.net.exe --exec="launch <code>"` for the games it knows a code of, else `battlenet://<game>`, which opens the game's page in Battle.net |
| Rockstar Games | The registry's `Rockstar Games` | The launcher with `-launchTitleInFolder`, and your launch parameters after it |
| Amazon Games | This user's installed programs whose uninstaller is Amazon's | `amazon-games://play/<id>` |
| itch | The folders in `%APPDATA%\itch\apps`, named by their receipts | The game's own program |
| Xbox / Microsoft Store (games) | Windows' list of this user's packages: those the Xbox app installed, or with a `MicrosoftGame.config` | The package's app (`shell:AppsFolder\<family>!<app>`) |
| Microsoft Store (apps) | The same list: the apps that suit a TV | The package's app |

A launcher's own cover is used where it keeps one on the PC (Steam's). Where it keeps none, the cover and the backdrop come from that launcher's own servers, as the console's come from the Marketplace: an Epic game's from the addresses in the launcher's catalogue on the PC, an Xbox app game's from Microsoft's catalogue (its poster and wide art, asked by the package's name), a GOG game's from GOG's catalogue, and a Steam game's from Steam's servers when its folder has none. A Microsoft Store app, and the Xbox app among the launchers, gets a cover the same way when the store has a poster or box art of it, and otherwise keeps its logo: its package's app list icon at 256 pixels, which fills the tile where a tile logo is a small mark in an empty square, or the largest logo the package has when it has no such icon. Rockstar's, EA's and Ubisoft's launchers have no catalogue that answers without an account, so their games are looked up by name in Steam's catalogue, and get the cover of the game there with the same name (editions aside); one that Steam doesn't sell stays without. A picture is kept in the data folder once fetched, and a game with none isn't asked about again for a week. **Covers from the internet**, the last row of **settings > Game and app sources**, turns this off. Games of the launchers left (Battle.net, Amazon, itch), and all games while that's off, show their program's icon until you give them a picture. A game two launchers have is listed once, by the first of them in the table: the same install folder, or the same name. The EA app, Ubisoft Connect, Battle.net, Amazon Games and itch were made from their formats and tried on made-up install records only; tell us when one of them misses a game.

### What the covers send

Covers from the internet is on until you switch it off. With it on, each game or app with no cover on the PC is asked about at its own store, with nothing about you or the PC in the request besides what any web request carries (your address, and `Silverdash360/<version>` as the program asking):

| Whose game or app | What is sent | To |
|---|---|---|
| Steam | the game's Steam number | Steam (`api.steampowered.com`) |
| Epic | nothing but the request for the picture, at the address the launcher's own catalogue on the PC has for it | Epic (`cdn1.epicgames.com`) |
| GOG | the game's GOG number | GOG (`api.gog.com`) |
| Xbox app games, the Xbox app itself, Microsoft Store apps (those for a TV, and any you add from **Microsoft Store apps** in the file browser) | the package's family name, such as `Some.App_abcdefghjkmnp` | Microsoft (`displaycatalog.mp.microsoft.com`) |
| Rockstar, EA app, Ubisoft Connect | the game's name as the launcher has it, as a search | Steam (`store.steampowered.com`), then the Steam number of the game found |
| Battle.net, Amazon Games, itch, programs and shortcuts you added | nothing | nobody |

A packaged app is asked about only when it came from the Microsoft Store: one that Gaming Services installed, or whose package the Store signed. An app installed from elsewhere (sideloaded, or registered from a folder by a developer) is never asked about, as its name is nobody else's to know; it keeps its logo. A Ubisoft game whose name the launcher's records don't give is listed by its folder's name, and that name is not searched for. The pictures themselves are then fetched from the address the store answered with. Requests go by https only, and only to the stores' own servers (Microsoft's, Steam's, GOG's and Epic's: names ending in `microsoft.com`, `s-microsoft.com`, `xboxlive.com`, `steampowered.com`, `steamstatic.com`, `gog.com`, `gog-statics.com`, `epicgames.com` or `unrealengine.com`), whatever address a launcher's file or a server's answer names. A game whose answer was no use (an error, or something that isn't a picture) is asked about again after six hours, and a server that didn't answer or asks for fewer requests is left alone for a minute.

**Which Store apps are for a TV.** An app is listed when its package is one of the media apps known by name (`KnownMediaApps` in `StoreSources.cs`: Netflix, Disney+, Prime Video, Spotify, Plex, Kodi and the like), or when its manifest says it's made for one: it targets the Xbox (`Windows.Xbox`), or it plays in the background (`backgroundMediaPlayback`) and uses the music or video library. Windows' own apps and tools aren't listed, nor are games, which the Xbox source has. Another app is added by its shortcut, as any program is.

**Settings > Game and app sources** switches each source on or off, and **Launchers and stores** the list of the launchers themselves. The library is read again at once.

## Controls

| Controller | Keyboard | Mouse | |
|---|---|---|---|
| D-pad, left stick | Arrow keys | Point at it; the wheel | Move |
| A | Enter | Click | Select |
| B | Esc | Right click, or the mouse's Back button | Back |
| Start on a game or app | F5 | Right click on it | Its page: play, rename, pictures, parameters, remove |
| X | F1 | | Search |
| Y | F2 | | The page's other action |
| LB, RB | F3, F4 | Click a section's name | Sections |
| Start | F5 | | Details, or play |
| Back | F6 | | Shelf options |
| | F11, Alt+Enter | | Full screen |

The bottom of the screen names the keys or buttons of what you used last. Any controller Windows sees as an Xbox one works. Controllers do nothing here while another window is in front, so a game has its controller to itself.

## Updates

As on the console: at the start it asks GitHub for the latest release, and offers it when it's newer and has a `Silverdash360-Windows-` zip (**settings > Check for updates** asks at once). The update downloads the zip, checks its size and SHA-256, moves the program's files into `bak` and puts the new ones in their place, then starts the new version with the same options. The console's zips are never taken, nor is the PC's by the console. A run with `--debug-server` doesn't look by itself; the debug server's `update.check <version> <url>` looks at another answer of GitHub's, such as one a server on this PC gives, to try an update.

## Plugins and dashboard styles

Plugins are in `Plugins` beside the program and dashboard styles in `Shells`, as on the console, and the [store](store.md) installs plugins there. On a PC none of it needs a restart: a plugin installed, updated, removed or turned off, by the store, in settings or by copying files, is in use or gone a moment later, and a dashboard style is shown as soon as it's picked. How that works, and what a plugin's author should know about it, is in [PLUGINS.md](../PLUGINS.md), "On a PC: no restart".

## Its files

Settings, the log and what you added are in `%LOCALAPPDATA%\Silverdash360`. Deleting that folder starts afresh.

## Command line

| Option | |
|---|---|
| `--windowed` | A window for this run, whatever the setting is. |
| `--data <folder>` | Another folder for its files. Each folder has a Silverdash360 of its own; starting a second for the same one shows the first. |
| `--steam <folder>` | Steam's folder, when it isn't the one Windows' registry names. |
| `--dry-run` | Starts nothing and opens no page in the browser: the log says what would have been. |
| `--list-sources [names]` | Prints how many games and apps each source finds on this PC, and ends; with `names`, each one's name and how it starts. Nothing is written or started. |
| `--sources <folder>` | A made-up PC in place of this one's launchers, for tests: `registry.txt` has a registry value a line (key, tab, name, tab, value), and the folders `ProgramData`, `LocalAppData` and `AppData` stand for Windows'. `endpoints.txt` names the tests' own server in place of the stores' (a name, tab, address), and `scan-delay.txt` has how many milliseconds a scan of the sources takes, to test what goes on meanwhile. |
| `--headless` | No window: drawn in memory and driven through the debug server, for tests. Controllers aren't read. |
| `--debug-server` | The [debug server](development.md#debug-server-and-tests), reachable from this PC only. |

## Building it

You need the .NET 10 SDK, and the [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) cloned beside this repository. The console's runtime and tools aren't needed.

```powershell
dotnet build src\Silverdash360.Pc -c Release
src\Silverdash360.Pc\bin\Release\net10.0-windows\Silverdash360.exe
```

## How it's made

`src\Silverdash360.Pc` compiles the console version's sources, which `src\Silverdash360\Silverdash360.Shared.targets` lists for both, on Avalonia's desktop platform. The kit's `XboxApp.RunDesktop` gives it the console's screen, controller events and controls in a window (the kit's docs, "Running on a PC").

- Files that call the console are replaced by the project's own, with the same classes: `XboxFileSystem` (the PC's drives), `ExecutableScanner` (the sources' games and apps, and what was added), `ProfileService`, `SystemService` (starting things) and `PcArt` (Steam's pictures and Windows' icons).
- Smaller differences are under `#if SILVERDASH_PC` in the shared files. The console build doesn't define it.
- A string whose key ends in `.Pc` is shown on a PC in place of the one without it (`Strings.Get`).
- The file browser's root has, before the drives, the desktop, the Start menu's two folders (the user's and every user's) and **Microsoft Store apps**: the packaged apps, which are in no folder, as `ExecutableScanner.StoreApps` lists them. One is added by its path there (`/StoreApps/<package family name>`), kept with the added programs, and is then a `PcGame` of the Store's source: started, and given its icon and cover, as the apps found by themselves.
- `PcOnlineArt` fetches and keeps the covers the launchers don't keep on the PC; `ImageService` asks it where the console asks the Marketplace. The debug server's `ui.screenshot` keeps a PNG of the window's contents in the data folder's `Screenshots`, also in a run without a window. `pc.covers` counts each source's covers, kept and fetched, and `pc.art <source> <id>` fetches one.
- Each launcher or store is an `IGameSource` in `Services\Sources`, listed in `GameSources.All`: it says whether it's installed, its games (`PcGame`: a name, a folder, what starts it and whether that takes parameters, pictures) and its own launcher. They read the PC through `PcEnvironment` (the registry, Windows' folders), which `FixtureEnvironment` replaces with a folder for the tests. A new source is a class there and a line in `GameSources.All`.
- Titles have IDs of their own (`PcTitles`): `53` and Steam's app ID for its games, a letter for each other source with a hash of the game's ID there, and `57` and a hash of the path for what was added.
- `python tests\pc_tests.py` tests it with no window and nothing started: the sources on a made-up PC, then the program run with `--headless --dry-run` through the debug server (the sources' switches, right click, a title's actions, the links, the covers from made-up stores on this PC, a scan that takes its time, and a second run that reads back what the first set). The debug server's `pc.scan` says whether the sources have been asked this run and whether they're being asked now, `ui.open <address>` opens an address as a link does (with `--dry-run` nothing opens), and `update.page <address>` gives the page Read more would open for a release that names that address.
