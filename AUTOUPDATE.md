# The AutoUpdate build (2026-12-13)

This branch is the last Silverlight build of Silverdash360, 0.5.2. It moves a console from the Silverlight build to the
Avalonia build, and does nothing else. Every Avalonia release carries its zip as
`AutoUpdate.zip`, which doesn't change from one release to the next.

0.5.1, its first version, was released on its own on 2026-12-22 and can't download a release from GitHub: the address
GitHub redirects to has `%20` in it, which 0.5.1 turned into a space ("URL rejected: Bad query"). A console on 0.5.1
stays on it until the Avalonia zip is unpacked over it by hand. A test server has to redirect to such an address too.

## How a console moves on

1. A Silverlight build (0.5.0 or older) sees a release newer than itself. Its updater takes the release's first zip by
   name, which is `AutoUpdate.zip`: GitHub lists a release's assets by name, and `A` sorts before `Silverdash360-…`.
   It installs that zip as it would any update and starts again.
2. This build starts, and once the hub has been left alone for a few seconds it asks GitHub for the latest release. A
   release newer than this build with a `Silverdash360-Xbox360-*.zip` is the Avalonia build; the check takes that zip, never
   `AutoUpdate.zip`. What it does with it depends on what the first check that could read GitHub's answer found, noted
   as `update.first` in `Data\settings.txt`:
   - **A newer release** (`newer`): 0.5.0 updated to this build's zip in an Avalonia release. It opens the update screen
     and installs at once, without asking. A version skipped in an older build is installed too.
   - **This build** (`current`): 0.5.0 updated to a release of this build's own, before the Avalonia build was out. Later releases
     are offered as any update, with **Update now**, **Later** and **Skip this version**, and a skipped one isn't offered
     by itself again.
3. The Avalonia build starts, in a folder that no longer has the Silverlight runtime: this build moved it into `bak`
   (see "Swap" below). Settings and the library in `Data` carry over.

If an install fails (the network drops, the drive is full), the update screen says so and the dashboard keeps running as
this build. Where it installs by itself, it does so only once for each release: the attempt is noted (`update.attempted` in
`Data\settings.txt`) before it starts, and after that the next start shows the ordinary update screen, with **Update
now**, **Later** and **Skip this version**. A console put back to this build from `bak` gets that screen too.

## How it installs

- **Download:** https360's `Download` writes the zip straight to `game:\_release\release.zip`. `game:` is the
  dashboard's folder. GitHub's API answers the asset's URL with a redirect to its file storage when asked for
  `application/octet-stream`, and the download follows that redirect. The zip is checked against the release's size
  and SHA-256, read from the file.
- **Unzip:** one file at a time into `_release\files`. A stored file is copied. A compressed one is wrapped in a zip of
  its own and inflated by the application's resource reader on the UI thread, so only one file is in memory at a time.
  Every file is checked against its CRC. An empty file is just created, because the resource reader gives nothing for
  one.
- **Swap:** each file it replaces, `default.xex` included, is moved into `bak` under its own path, and the new one is
  renamed into place. Then every DLL beside `default.xex` that the package's `files.txt` and `ni.txt` don't name (the
  Silverlight runtime, its framework, their `.ni.dll` images) goes into `bak` too, so the new host starts without them.
  A failure part way puts everything back. `bak` then holds this build; the Avalonia build leaves it there until its
  own next update.

Older builds held the whole zip and every unpacked file in memory: 260 MB managed for the Avalonia package, and 2 MB
free at the lowest from the hub. On the devkit (512 MB, retail memory), the whole chain ran from the hub. 0.5.0
installed `AutoUpdate.zip`, this build installed a 31 MB AOT package (158 files, 20 images), and the Avalonia build
started:

| | Took | Managed at most | Free at least |
|---|---|---|---|
| This build: download and install | about 75 s, mostly unpacking (2.5 files a second) | 32 MB | 264 MB |

## Zips and folders

Windows PowerShell's `Compress-Archive` writes folders in entry names with `\` (`licenses\NotoSansSC-OFL.txt`). The
Silverlight updater asks the resource reader for `licenses/NotoSansSC-OFL.txt`, finds nothing, and installs nothing.
0.5.0 turned down this build's zip on the devkit for that reason. `tools\Release.ps1` now writes its zips itself, with
`/`. This build's own one-file zips use `/` too, so a package zipped either way installs.

## Making AutoUpdate.zip

```powershell
.\tools\Release.ps1 -DryRun
```

The zip is `src\Silverdash360\bin\Release\release\Silverdash360-0.5.2.zip`; attach it to every Avalonia release as
`AutoUpdate.zip`. A `-DryRun` commits, pushes and publishes nothing. The script counts only the `v0.*` releases: a
bridge numbered above an Avalonia release would never update to it.

## Trying it without GitHub

The debug server's `update.url <url>` points the check at another server, and the setting is kept until
`update.url` is run with no URL. A server on the PC answers `/latest` as GitHub's API would, with an `AutoUpdate.zip`
asset and a `Silverdash360-Xbox360-<version>.zip` asset. Its asset URL redirects to the file when asked for
`application/octet-stream`. With `update.url=http://<pc>:<port>/latest` in `Data\settings.txt`, the start after
0.5.0 installs `AutoUpdate.zip` runs the whole chain.

## Known

- Once on the devkit, the first start of this build right after 0.5.0 installed it stopped about two seconds in,
  after a handled `ArgumentException` from XNA's `GamerServicesDispatcher`, and the console went back to its own
  shell. Starting it again worked, and the next full run didn't do it.
- The PC scripts in the base package (`install_updates.cmd` and `install_updates.command`) take
  `Silverdash360-<version>.zip`, which an Avalonia release doesn't have.
