# Installing

Silverdash360 is one download from [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): a folder with everything it needs, which you copy to the console.

## What you need

- **An Xbox 360 that runs homebrew** (RGH or JTAG). Silverdash360 isn't signed for a retail console, so it won't start on one.
- **A way to copy files to the console**, such as an FTP client or a USB drive.

## 1. Download it

On the [latest release](https://github.com/Digiex/Silverdash360/releases/latest), download **`Silverdash360-Xbox360-<version>.zip`**, such as `Silverdash360-Xbox360-1.0.0.zip`, and extract it into a new folder called `Silverdash360`.

!!! note "Which file?"
    A release has several zips. For a new install on the console, or to update it by hand, you want only `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` is for consoles that still run Silverdash360 0.5.0 or older: their updater takes it by itself and moves on to the new version (see [Updating](updating.md#from-050-or-older)). Don't install it by hand.
    - `Silverdash360-<version>.zip` is the same files for the old base package's `install_updates` scripts. You don't need it.
    - `Silverdash360-Windows-<version>.zip` is Silverdash360 for a PC: see [On a PC](pc.md).

    The base package from Digiex isn't needed any more: the zip has everything, with its license in `LICENSE.md` and those of the software in it in `THIRD-PARTY-NOTICES.md` and the `licenses` folder.

## 2. Copy it to the console

Copy the `Silverdash360` folder to the console's hard drive, such as to `Hdd1:\Apps\Silverdash360`, over FTP or from a USB drive.

## 3. Start it

Start `default.xex` in that folder with your file manager or launcher. The first start welcomes you with a few basic settings, such as starting the FTP server with Silverdash360 (see [Welcome screen](settings.md#welcome-screen)), and reads every package on the console, which takes a minute or two with a large collection; the games and apps fill in as it goes, and later starts are quick.

Silverdash360 keeps its settings, the library it read and the box art it downloaded in a `Data` folder next to `default.xex`. Deleting `Data` starts it afresh.

## Next

- New versions install themselves when you say so: see [Updating](updating.md).
- To find your way around, see [Getting around](getting-around.md).
- If something isn't right, see [Troubleshooting](troubleshooting.md).
- To build Silverdash360 yourself, see [Development](development.md).
