# Silverdash360 on a PC

The same dashboard runs in a window or full screen on Windows 10 and 11, 64-bit, with Steam's games as its library. It's built from the same code as the Xbox 360 version, and there's no download of it yet: build it yourself (below).

## What it does

- **Games** are the ones Steam has installed, with Steam's covers and pictures. Starting one asks Steam to start it, as from Steam's own library. Silverdash360 reads Steam's files and changes nothing in them, and asks nothing of Steam's servers. A game installed or removed while it's open shows once its window is active again.
- **Apps** is empty until you add some.
- **Your own programs and shortcuts** (`.exe` and `.lnk`) are added from **settings > File browser**: pick one and press Y (F2) to add it to Games or Apps, or to take it out again. The first places in the browser are the desktop and the Start menu, where most programs have a shortcut. Pressed on a folder, Y scans it from then on: the programs in it, and in each folder in it the program named after the folder, or its only one.
- **Jump back in** goes by Steam's times and by what you started here.
- Other files open in the program Windows has for them.

Covers and names of your own work as on the console: a `Silverdash360Art` folder beside the program (see [Games and apps](games-and-apps.md)), or **Rename** on its page.

What needs the console isn't there: content packages, achievements, media, system settings, the FTP server and updating itself. Nor are plugins that call the console.

**The store** lists what runs on a PC: the items whose `platform` is `windows` or `managed` (plugins and shells that run on both). The console's apps and games, and ConsoleMods.org's section, aren't shown. A plugin goes in the `Plugins` folder beside the program, as on the console.

## Controls

| Controller | Keyboard | Mouse | |
|---|---|---|---|
| D-pad, left stick | Arrow keys | Point at it; the wheel | Move |
| A | Enter | Click | Select |
| B | Esc | Right click, or the mouse's Back button | Back |
| X | F1 | | Search |
| Y | F2 | | The page's other action |
| LB, RB | F3, F4 | Click a section's name | Sections |
| Start | F5 | | Details, or play |
| Back | F6 | | Shelf options |
| | F11, Alt+Enter | | Full screen |

The bottom of the screen names the keys or buttons of what you used last. Any controller Windows sees as an Xbox one works. Controllers do nothing here while another window is in front, so a game has its controller to itself.

## Its files

Settings, the log and what you added are in `%LOCALAPPDATA%\Silverdash360`. Deleting that folder starts afresh.

## Command line

| Option | |
|---|---|
| `--windowed` | A window for this run, whatever the setting is. |
| `--data <folder>` | Another folder for its files. Each folder has a Silverdash360 of its own; starting a second for the same one shows the first. |
| `--steam <folder>` | Steam's folder, when it isn't the one Windows' registry names. |
| `--dry-run` | Starts nothing: the log says what would have been. |
| `--debug-server` | The [debug server](development.md#debug-server-and-tests), reachable from this PC only. |

## Building it

You need the .NET 10 SDK, and the [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) cloned beside this repository. The console's runtime and tools aren't needed.

```powershell
dotnet build src\Silverdash360.Pc -c Release
src\Silverdash360.Pc\bin\Release\net10.0-windows\Silverdash360.exe
```

## How it's made

`src\Silverdash360.Pc` compiles the console version's sources, which `src\Silverdash360\Silverdash360.Shared.targets` lists for both, on Avalonia's desktop platform. The kit's `XboxApp.RunDesktop` gives it the console's screen, controller events and controls in a window (the kit's docs, "Running on a PC").

- Files that call the console are replaced by the project's own, with the same classes: `XboxFileSystem` (the PC's drives), `ExecutableScanner` (Steam's games, from `SteamLibrary`, and what was added), `ProfileService`, `SystemService` (starting things) and `PcArt` (Steam's pictures and Windows' icons).
- Smaller differences are under `#if SILVERDASH_PC` in the shared files. The console build doesn't define it.
- A string whose key ends in `.Pc` is shown on a PC in place of the one without it (`Strings.Get`).
- Titles have IDs of their own (`PcTitles`): `53` and Steam's app ID for its games, `57` and a hash of the path for what was added.
