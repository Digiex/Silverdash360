# Updating

Silverdash360 looks for a new version on GitHub a few seconds after it starts, once you've left the controller alone for a moment. It needs the console to be on the internet; it doesn't need Xbox LIVE.

When there's a new version, it shows what's new in it and asks:

| Choice | |
|---|---|
| **Update now** | Downloads the new version, installs it and starts it. It takes a few seconds. |
| **Later** (or B) | Asks again the next time Silverdash360 starts. |
| **Skip this version** | Doesn't ask about this version again. A newer one is offered as usual. |

**Check for updates** in settings looks any time, and offers a version you skipped too.

## How an update installs

The update is checked against the release on GitHub before anything is changed: its size and its SHA-256 must match. Silverdash360 then puts each new file next to the one it replaces, swaps them, and starts again. The release's native image, `Silverdash360.ni.dll` (Silverdash360's code compiled with [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), which runs much faster), goes in only when the console has the runtime it was compiled for, the base package's; otherwise Silverdash360 leaves it out and runs without it, slower. If a step fails, the old files are put back and it carries on as it was. Your settings and library in the `Data` folder stay as they are.

## Updating by hand

Without the console on the internet, or to keep a copy of Silverdash360 on a PC up to date, update the base package on a PC and copy it to the console. Not every release has a new base package, so a base package just downloaded wants updating too.

Automatically, with the base package's scripts: beside its `Silverdash360` folder are `install_updates.cmd` and `install_updates.command`, which download the latest release from GitHub, check it and put its files into the folder.

- **Windows 10 or later**: double-click `install_updates.cmd`.
- **macOS 12 or later**: double-click `install_updates.command`. If macOS says it can't check it for malicious software, right-click it, choose **Open**, then **Open** again; or run `bash install_updates.command` in Terminal.

Or by hand:

1. Download the zip of the [latest release](https://github.com/Digiex/Silverdash360/releases/latest) on GitHub, such as `Silverdash360-0.5.0.zip`.
2. Extract everything in it into the `Silverdash360` folder, replacing the files that are there. `LICENSE.md`, `INSTALL.txt` and `NativeImage.txt` can be left out.

Then copy the `Silverdash360` folder to the console over the old one, replacing its files. Your settings and library in its `Data` folder stay as they are. The runtime files are the same in every base package, so an older base package updated this way is as good as a new one.

If you installed Silverdash360 over a runtime you made yourself rather than the base package, and it isn't the same as the one `NativeImage.txt` lists, leave `Silverdash360.ni.dll` out: Silverdash360 doesn't start with it over another runtime. The scripts leave it out for you.

Version 0.1.0 doesn't look for updates, so updating from it to 0.1.1 or later is done by hand once.

## Which version you have

**Version** in settings shows it, such as `0.1.1, build 50 (commit 80c3ccc)`.
