# Silverdash360: Silverlight 0.5.0 to the Avalonia release

Date: 2026-12-13

## Status of every item

As of 2026-12-22: 48 fixed, 25 partly, 3 with the code done but not tested, 1 as intended, 19 not, of 96. "No" means that no fix has been recorded or found in the commits since the review. "Partial" includes fixes whose code is done but only partly checked.

| Item | What | Severity | Fixed | Note |
|---|---|---|---|---|
| [1.1](#up-ftp) | FTP no longer starts with the dashboard, and the saved FTP user name and password are ignored | High | **Yes** |  |
| [1.2](#up-rollback) | There is no way back to Silverlight: the first Avalonia start deletes the Silverlight `default.xex.old`, and `bak` keeps only DLLs | Medium | **Yes** |  |
| [1.3](#up-bridge-loop) | The bridge installs at every start with no way out, so a lasting failure repeats a 31 MB download and an error screen at each boot | Medium | **Yes** |  |
| [1.4](#up-assets) | The upgrade chain depends on `AutoUpdate.zip` being the first `.zip` in the release's asset list, and nothing checks that | Medium | Partial |  |
| [1.5](#up-firststart) | First starts after the move: the bridge was once seen to exit to the console's shell, and the first Avalonia start runs with about 70 Silverlight DLLs still in the folder | Low | **Yes** |  |
| [1.6](#up-swap) | A power cut during the file swap can leave a mix of Silverlight and Avalonia files, and the next start deletes the `.old` copies | Low | No |  |
| [1.7](#up-leftovers) | `bak` is never deleted, Silverlight files that are not DLLs stay behind, and nothing checks free space | Low | No |  |
| [1.8](#up-welcome) | Every upgrader sees the welcome screen again, and its new clock-sync row is in English in every language except Finnish | Medium | Intended | Shows what's new, on purpose |
| [1.9](#up-skip) | Pressing Skip in 0.5.0 holds the move back until the next tag, and the double update screens are not explained | Low | Partial | The two steps are documented; skipping isn't |
| [1.10](#up-exe-cache) | Cached executable modified times may not match after the upgrade, so every executable header is read again once (inferred) | Low | No |  |
| [1.11](#up-old-builds) | Builds 0.1.1 to 0.1.3 install the bridge's XboxNGen image without checking the runtime | Low | No |  |
| [1.12](#up-titleid) | The dashboard now runs as title ID 5853444B ("XSDK"), which every ADK-built app shares | Low | **Yes** |  |
| [1.13](#up-tls) | HTTPS now reads `game:\ssl\cert.pem`; the old `cacert.pem` is left behind | Low | No |  |
| [1.14](#up-bridge-rules) | The frozen bridge sets rules every future Avalonia zip must follow, and nothing enforces them | Low | Partial |  |
| [1.15](#up-pc-route) | The PC route works with the legacy zip, but AUTOUPDATE.md says that zip doesn't exist, and the scripts fail under PowerShell 7 | Low | No |  |
| [2.1](#lack-signin) | Signing in or out is never noticed: the hub, Me, library and theme stay on the old profile, or on nobody | High | **Yes** | Not checked with a real sign-in |
| [2.2](#lack-log) | No log survives a crash: `Data\Logs\silverdash.log(.last)` is no longer written, `default.log` is overwritten at each start, and the docs and bug form still ask for the old file | High | **Yes** |  |
| [2.3](#lack-pads) | Only the controller in slot 1 drives the dashboard; Silverlight took input from all four | High | **Yes** |  |
| [2.4](#lack-interlaced) | On 480i, 576i and 1080i outputs the Guide and XAM screens don't appear | High | **Yes** | Fixed in xsdk; not checked in Silverdash |
| [2.5](#lack-strings) | 130 new strings are in English in every translation, including the hub's store header, and update errors are no longer translated | High | **Yes** |  |
| [2.6](#lack-tc-font) | Traditional Chinese has no Traditional font: the UI uses Simplified glyph shapes, and about 38% of common Big5 characters show as boxes | High | **Yes** |  |
| [2.7](#lack-cjk) | Japanese and Korean coverage shrank to subsets, common title symbols are in no font, and CJK fonts load on the UI thread | Medium | Partial |  |
| [2.8](#lack-keyboard) | The search keyboard lost each language's letters (ÅÄÖ, ÄÖÜß, Cyrillic, Greek) and shows English key names | Medium | **Yes** |  |
| [2.9](#lack-artcache) | Box art is no longer downloaded in the background for offline use (`MarketplaceArtCache` is never constructed) | Medium | **Yes** |  |
| [2.10](#lack-remote) | Media remote buttons and trigger winding no longer work in the player | Medium | Untested |  |
| [2.11](#lack-video-decode) | Video and audio now decode in software with FFmpeg; HD playback and the Windows Media formats are not verified on hardware | Medium | **Yes** |  |
| [2.12](#lack-adkmedia-retail) | The music and video stack has never run on a retail RGH or JTAG console | Medium | **Yes** | Tested on a retail kernel, 2026-12-21 |
| [2.13](#lack-1080i) | On 1080i, the frame is shrunk onto the kernel's front buffer and then scaled up, so it is softer than 720p scaled to 1080i (inferred) | Medium | Partial | Scaled directly now; sharpness not compared |
| [2.14](#lack-aspect) | Video ignores the sample aspect ratio, and 4:3 video on a 4:3 TV is boxed on all four sides | Medium | **Yes** |  |
| [2.15](#lack-display-geometry) | Display geometry gaps: 4:3 SD shows the UI at half size, VGA modes of other aspect ratios are stretched, and the safe area does not adapt to overscan | Low | Partial | Letterbox fixed; small UI on 4:3 SD and safe area remain |
| [2.16](#lack-pictures) | Pictures are decoded to 1280 px wide, so they are softer on 1080p and narrow images are upscaled in memory | Low | **Yes** |  |
| [2.17](#lack-splash) | The splash screen no longer waits for the hub's content | Low | **Yes** |  |
| [2.18](#lack-status) | The hub status line no longer shows "Reading content" or clears when the section changes | Low | **Yes** |  |
| [2.19](#lack-dlna-res) | Media server items now play the first resource, even when the server also offers a transcode | Low | **Yes** |  |
| [2.20](#lack-tracks) | The new containers play without subtitles or a choice of audio track | Low | **Yes** |  |
| [2.21](#lack-drm) | Downloaded Xbox Live videos fall back to the largest file in the package, and protected ones fail with an FFmpeg error | Low | **Yes** |  |
| [2.22](#lack-dimming) | The player never stops the console's screen dimming or auto-off (possible regression) | Low | Partial |  |
| [2.23](#lack-formatting) | Number and size formatting: the clock and decimals probably use the invariant culture, and store sizes have "MB" hard-coded | Low | **Yes** |  |
| [2.24](#lack-perf) | Performance: section changes have much worse worst-case frames, the shipping `.ni.dll` build is the slower variant, and memory use is higher | Medium | No |  |
| [3.1](#beh-crash) | Any unhandled exception on the UI thread or in an input handler ends the dashboard; in 0.5.0 it was logged, shown in the footer, and the dashboard kept running | High | **Yes** |  |
| [3.2](#beh-keyboard-throw) | Opening XAM's keyboard within about 0.4 s of the Guide or a dialog closing throws out of the frame loop and ends the dashboard | High | **Yes** |  |
| [3.3](#beh-chord) | Holding Back and Start together for one second quits the dashboard (the ADK's default exit chord is left on) | Medium | **Yes** |  |
| [3.4](#beh-deadzones) | Stick and trigger dead zones are XInput's raw values instead of the runtime's radial cut with rescaling, so sticks act at much smaller deflections | Medium | Partial |  |
| [3.5](#beh-repeat) | Held D-pad, stick and trigger scroll at different speeds, and a new quick-scroll mode hides the selection | Medium | No |  |
| [3.6](#beh-displaymode) | A saved display mode is forced at every start without checking that the TV can show it | Medium | Partial | Recovery is documented; the TV still isn't checked |
| [3.7](#beh-launchfail) | About 1 launch in 25 on the devkit did not come up, and no error was kept | Medium | Partial | 60 of 60 devkit starts came up, 2026-12-21; cause of the old failures unknown |
| [3.8](#beh-debugserver) | The debug server: the saved "on" setting is ignored at boot, a file now turns it on for good, and it has new commands that change state | Low | **Yes** |  |
| [3.9](#beh-clocksync) | Clock sync is new and on by default: it tries once, accepts an unauthenticated reply, and the bridge lacks it | Low | No |  |
| [3.10](#beh-keyboard-user) | XAM's keyboard goes to the first signed-in profile's controller, while Silverdash reads only slot 1 | Low | Untested |  |
| [3.11](#beh-input-edge) | Input edge cases: holds that continue after a disconnect or the Guide opening, the Guide button reaching the app, and one controller read per frame | Low | Untested |  |
| [3.12](#beh-guide-frames) | While the Guide is open, the dashboard keeps animating, reading the library and playing video, and presents every frame | Low | Partial |  |
| [3.13](#beh-exit-retail) | Leaving the dashboard on retail: one ADK app hung the console on its way back, exiting with the Guide open hangs, and Xbox Home has no recorded test | Low | Partial | Tested on retail, 2026-12-21; Xbox Home and the Guide aren't, and one plugin can hang a restart |
| [3.14](#beh-launch-untested) | Launching content packages, and Return to the Xbox Dashboard, have no recorded run on this build | Low | Partial | Packages and the Xbox Dashboard start on retail, 2026-12-21; discs and QuickBoot weren't tried |
| [3.15](#beh-navigation) | Navigation changes: a new Store section shifts the section positions, and shelf options open a menu for choices with more than two values | Low | No |  |
| [3.16](#beh-xenia-system) | System settings crash in the xenia emulator, which ends the app | Low | No |  |
| [4.1](#risk-retire) | The start-up tidy-up moves plugin and shell DLL copies into `bak` at every start, so their native images are lost, causing a recompile and restart or a fall-back to the JIT (inferred) | High | **Yes** |  |
| [4.2](#risk-uninstall) | The store removes an installed app the index no longer lists with one press of A, deleting its whole folder and saves without asking | High | **Yes** | Not run on a console yet |
| [4.3](#risk-plugin-callbacks) | Some plugin callbacks run on the UI thread without a guard, so a throw ends the dashboard, although PLUGINS.md says every call is wrapped | Medium | Partial |  |
| [4.4](#risk-plugin-stale) | A plugin's native image goes out of date at every Silverdash update and silently runs on the JIT from then on | Medium | **Yes** |  |
| [4.5](#risk-plugin-compile) | Each new plugin or shell costs two extra title starts behind an English "Compiling, please wait" screen, with no warning and nothing in the user docs | Medium | **Yes** |  |
| [4.6](#risk-plugin-name) | A plugin named like a package DLL that isn't loaded yet overwrites that DLL beside `default.xex` | Medium | **Yes** |  |
| [4.7](#risk-store-compat) | The store ignores `minSilverdash` and the plugin API version, and accepts only index schema 1 | Medium | **Yes** |  |
| [4.8](#risk-store-timeout) | Store downloads have no read timeout and no cancel, so a stalled server leaves the store "busy" until Silverdash restarts | Medium | **Yes** |  |
| [4.9](#risk-store-integrity) | Feed items and anything without a SHA-256 are installed with no integrity check, "attested" is display-only, and the index is unsigned | Medium | No |  |
| [4.10](#risk-dlna-hang) | Media server streams go straight to FFmpeg with no read timeout or reconnect, so a stalled server can block all later playback | Medium | Partial |  |
| [4.11](#risk-recent-times) | The recent list mixes UTC plugin times with console-local profile times, and plugin titles appear in every profile's played list | Medium | **Yes** |  |
| [4.12](#risk-store-storage) | Store storage: staging folders left by crashes are never cleaned, no install checks free space, and the icon cache is unbounded | Low | Partial |  |
| [4.13](#risk-store-ux) | Store behaviour: the replace question blocks the install worker, a different hash always counts as an update, and items that can't be installed are listed | Low | No |  |
| [4.14](#risk-plugin-cleanup) | Removing a plugin leaves its native-image files and address range behind, and shelves filtered to it go empty | Low | **Yes** |  |
| [4.15](#risk-aot-failures) | Native-image failures are not recovered: a truncated `.s` makes the plugin fail at every start, a lost image keeps it on the JIT, and missing app images go unnoticed | Low | **Yes** |  |
| [4.16](#risk-plugin-launch) | Plugins are stopped before a launch even when the launch then fails, and stay marked Running | Low | Partial |  |
| [4.17](#risk-shell-fail) | A shell plugin that fails to load drops to the hub silently, and is retried at every start | Low | Partial |  |
| [4.18](#risk-jit-pool) | A full JIT pool ends the app (exit status 3) | Low | Partial | A fault in native code leaves only the log |
| [4.19](#risk-relay) | The plugin relay replays plugin headers to anyone who holds a run's token, and caps HLS at 3 Mbit/s | Low | No |  |
| [4.20](#risk-plugin-strings) | The bundled plugins have no translations, and plugin text outside the font subsets shows boxes | Low | No |  |
| [4.21](#risk-log-growth) | `default.log` grows without limit, and past 1 MB a heartbeat line can stall the UI thread | Low | **Yes** |  |
| [5.1](#docs-install) | The installing page, README and site home still send users to the Silverlight base package, and nothing says which of the three release zips to download | High | **Yes** | |
| [5.2](#docs-updating) | updating.md does not describe the move from 0.5.0 and still gives XboxNGen and NativeImage.txt advice that is now harmful | High | **Yes** | |
| [5.3](#docs-troubleshooting) | Troubleshooting checks for Silverlight runtime files, and covers none of the Avalonia build's failures, escape hatches or new files | High | **Yes** | |
| [5.4](#docs-media) | The media docs, in all languages, still describe the Silverlight player | Medium | Partial | Text done in every language; screenshots old |
| [5.5](#docs-settings) | The settings and getting-around pages are out of date: XboxNGen is still listed, new entries are missing, there are now seven sections, and the keyboard is described wrongly | Medium | **Yes** | Settings screenshots not retaken |
| [5.6](#docs-translations) | The store page has no translations and its menu label is untranslated, and the planned doc rewrites need a full translation pass | Medium | Partial | The menu labels are translated; the store and PC pages are English everywhere |
| [5.7](#docs-translating) | The translating guide describes Silverlight fonts, platform strings and deleted tools, and the clipping check translators relied on is gone | Medium | **Yes** | |
| [5.8](#docs-dev) | The development and contributing docs give the Silverlight build steps and name tools that are gone | Medium | **Yes** | |
| [5.9](#docs-release) | Release tooling lacks 0.5.0's guards: no notes, no asset upload or order check, no clean-tree or version check, no zip validation, and it builds against a local ADK clone | Medium | **Yes** |  |
| [5.10](#docs-bugform) | The bug form and the Problems page don't ask about build, shell, plugins or console type, or for `default.log` | Low | **Yes** |  |
| [5.11](#docs-license) | The release package has no LICENSE.md or third-party notices | Low | **Yes** |  |
| [5.12](#docs-requirements) | The requirements say nothing about devkits, xenia limits, disk space or the base package no longer being needed | Low | Partial | Base package covered; devkits, xenia and space aren't |
| [5.13](#docs-index) | The site home page still says Silverlight, lists no store, plugins or styles, and every screenshot predates the port | Low | Partial | Intro fixed; features and screenshots aren't |
| [5.14](#docs-publish) | The docs publish automatically only from `master` | Low | No |  |
| [5.15](#tools-deploy) | `deploy.py`'s default staging mode no longer works: the Avalonia build never runs `SelfInstall` | High | **Yes** | Upload by FTP not tried |
| [5.16](#tools-tests) | The test suites don't cover most of what changed | High | Partial | New suites pass; gaps listed in the item |
| [5.17](#tools-screenshots) | `docs_screenshots.py` crashes at start, and `--review`, the search shot and 1080p scaling are broken | Medium | No |  |
| [5.18](#tools-perf) | The idle frame-rate metric is backwards on Avalonia, and start-up is not measured | Medium | No |  |
| [5.19](#tools-ci) | Nothing runs in CI except the docs build, and only on `master` | Medium | No |  |
| [5.20](#tools-debugserver) | No build turns the debug server on by default any more, but the tools and test docs assume Debug builds do | Low | Partial | `deploy.py` fixed; docs still old |

## About this document

This document compares two builds of Silverdash360:

- **The Silverlight release:** version 0.5.0, git tag `v0.5.0` (branch `master`, build 155). This is the latest public release. It runs on the Silverlight runtime on the console.
- **The bridge:** build 0.5.1 (branch `silverlight-autoupdate`), the last Silverlight build. It is shipped as a fixed `AutoUpdate.zip`. 0.5.0 installs it, and it then installs the Avalonia package.
- **The Avalonia (ADK) release:** the working tree on branch `avalonia-port` (HEAD), not yet released. It runs on Avalonia 12 and .NET 10 (Mono), built with the Xbox 360 Homebrew App Development Kit (ADK) 1.0.2, and is compiled ahead of time.

**How it was reviewed.** Reviewers each took one area: the upgrade path, pages and features, controller input, display output, the Guide and XAM dialogs, media playback, the store and plugins, ahead-of-time compiling, translations and fonts, stability and performance, docs, and tests and tooling. Every finding was then re-checked against the code by a second pass. Findings the re-check disproved were removed. Where the re-check corrected a detail, the corrected version is used here. Duplicates found by more than one area are merged into one item. Items marked "inferred" follow from reading the code and have not been seen on a console.

**Path conventions.**

| Prefix | Location |
|---|---|
| none | `avalonia-port` in this repo |
| `v0.5.0:` | the Silverlight tag |
| `bridge:` | the `silverlight-autoupdate` branch (0.5.1) |
| `ADK:` | the Xbox360ADK repository |
| `xsdk:` | the xsdk repository |
| `runtime:` | the .NET runtime fork for the console |

## Summary: top 10 issues to fix before release

1. [Unhandled exceptions in UI and input code now end the dashboard, including opening a keyboard just after a dialog closes](#beh-crash)
2. [FTP no longer starts with the dashboard, and the saved FTP user name and password are ignored](#up-ftp)
3. [Signing in or out is never noticed: the hub, Me, library and theme stay on the old profile](#lack-signin)
4. [The start-up tidy-up moves plugin and shell DLL copies into `bak` at every start, so their native images are lost (inferred)](#risk-retire)
5. [Only the controller in slot 1 drives the dashboard](#lack-pads)
6. [No log survives a crash, and the docs and bug form ask for a file that is no longer written](#lack-log)
7. [The install, update and troubleshooting docs describe the Silverlight build and say nothing about the two-step upgrade](#docs-install)
8. [The Guide and XAM screens are invisible on 480i, 576i and 1080i outputs](#lack-interlaced)
9. [The store deletes a delisted app, saves included, on one press of A](#risk-uninstall)
10. [130 new strings are untranslated in every language, and Traditional Chinese has no font](#lack-strings)

These are also cheap to fix and worth doing alongside the top 10:

- [turn off the Back+Start exit chord](#beh-chord)
- [apply the debug-server setting after settings load](#beh-debugserver)
- [restore the per-language search keyboard](#lack-keyboard)
- [restart the background art cache](#lack-artcache)

---

## 1. Upgrading from 0.5.0

<a id="up-ftp"></a>
**1.1 FTP no longer starts with the dashboard, and the saved FTP user name and password are ignored**

- **Status:** Fixed (2026-12-13): `Dashboard.Start` handles `Settings.Loaded` as 0.5.0 did: `Ftp.LoadSettings`, then `StartFtp` when auto-start is on, then `DebugServer.Apply`. `Ftp.Message` shows in the footer again, and a failed start is also logged. Checked in xenia with saved `ftp.autoStart=1`, `ftp.user=tester` and `ftp.password`: FTP listened on its own and the saved login worked.
- **Severity:** High
- **Who it affects:** Every user who had "Start with the dashboard" on, or who set their own FTP login. This includes anyone following the docs, which use FTP to fetch logs and to delete Data files during recovery.
- **What happens:**
  - In 0.5.0, a `Settings.Loaded` handler did three things: it called `Ftp.LoadSettings()` (which reads the saved user and password, or makes and saves a password the first time), started FTP when `ftp.autoStart` was on, and ran `DebugServer.Apply`.
  - On avalonia-port, `Dashboard.Start` calls only `TimeSync.WatchSettings`, `Settings.Load` and `DebugServer.Apply`. Nothing calls `FtpServer.LoadSettings`, and nothing starts FTP at boot. Settings and the welcome screen still show auto-start as On.
  - When FTP is started by hand, the user name stays the default `xbox`, and `Start` makes a new random password for that run only.
  - A changed user name or password is written to `settings.txt` but never read back at the next start, so saved PC client profiles stop working.
  - `Ftp.Message` (connect and disconnect messages in the footer) is no longer wired up either.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:80, v0.5.0:src/Silverdash360/App.xaml.cs:117-131.
  - Avalonia: src/Silverdash360/Program.cs:179-188; src/Silverdash360/Services/Ftp/FtpServer.cs:47-48, 65-76 (`LoadSettings`, no callers), 143-148; src/Silverdash360/Modules/BasicSettings.cs:58-93; docs/settings.md:115-117. The only `Settings.Loaded` subscribers are Lists/Shelf.cs:48, Services/TimeSync.cs:50 and Shells/ShellFlows.cs:37, and none of them touches FTP.
- **Suggested fix:**
  - In `Dashboard.Start`, add a `Settings.Loaded` handler that calls `Context.Ftp.LoadSettings()`, then `BasicSettings.StartFtp(Context)` if `AutoStart` is on, then `DebugServer.Apply(Context)`.
  - Wire `Context.Ftp.Message` to `ShowStatus` on the UI thread.
  - Add a functional test: set the user, password and auto-start keys, restart, and check that all three take effect.

<a id="up-rollback"></a>
**1.2 There is no way back to Silverlight: the first Avalonia start deletes the Silverlight `default.xex.old`, and `bak` keeps only DLLs**

- **Status:** Fixed (2026-12-17), checked on the devkit: an update, the bridge's and the dashboard's own, moves every file it replaces into `bak` (3a1368a; the bridge's 8b2bf3b), so `bak` holds the version before, whole, until the next update. troubleshooting.md says how to go back.
- **Severity:** Medium
- **Who it affects:** 0.5.0 users whose console does not run the Avalonia build well.
- **What happens:**
  - The bridge's swap renames each replaced Silverlight file, `default.xex` included, to `.old`.
  - At its first start the Avalonia build runs `CleanUp`. It deletes every `*.old` and `*.new` file up to two folders deep, then moves only top-level DLLs not listed in `files.txt` or `ni.txt` into `bak`.
  - After one Avalonia start, the Silverlight host XEX and every non-DLL Silverlight file the package overwrote are gone.
  - If the Avalonia build fails on a console, nothing restores Silverlight, and the debug server is off by default. Possible causes: the roughly 1-in-25 start failures ([3.7](#beh-launchfail)), a retail-only hang ([3.13](#beh-exit-retail)), or a crash before the first frame. Going back needs a PC or USB copy of the base package and the 0.5.0 zip.
  - 0.5.0 had no rollback either, but this update changes the runtime.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/UpdateService.cs:538-557.
  - Avalonia: bridge:src/Silverdash360/Services/UpdateService.cs:743-754; src/Silverdash360/Services/UpdateService.cs:409-426, 436-455, 460-491, 530-541; src/Silverdash360/Program.cs:100; AVALONIA.md:535-539; bridge:AUTOUPDATE.md:12-21.
- **Suggested fix:**
  - On the first Avalonia start, move `default.xex.old` and the other `.old` files from the Silverlight swap into `bak` instead of deleting them.
  - Have the first Avalonia start write a marker. If the next boot finds the marker still there, roll back or show recovery steps.
  - Document going back to 0.5.0 in troubleshooting.md.

<a id="up-bridge-loop"></a>
**1.3 The bridge installs at every start with no way out, so a lasting failure repeats a 31 MB download and an error screen at each boot**

- **Status:** Fixed (2026-12-17), checked on the devkit (the bridge's 8b2bf3b, 8aa6e4a): the bridge installs by itself once for each release. When that fails, its next start shows the ordinary update screen, with Update now, Later and Skip this version.
- **Severity:** Medium
- **Who it affects:** 0.5.0 users whose install of the Avalonia package keeps failing.
- **What happens:**
  - The bridge checks with `offerSkipped=true` and `Automatic=true`. `UpdatePage` starts installing at once and blocks B.
  - Some failures happen after the download: the drive filling while unpacking (there is no free-space check), a bad zip, a `game:` path mismatch, or the 600 s total timeout on a slow link. These repeat the download and the error screen at every start.
  - Corrected on re-check: a release without the Xbox360 zip makes the bridge do nothing, and a read-only folder fails before any download.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/HubPage.xaml.cs:491.
  - Avalonia: bridge:src/Silverdash360/Pages/HubPage.xaml.cs:493-499; bridge:src/Silverdash360/Pages/UpdatePage.xaml.cs:55-59, 90-93; bridge:src/Silverdash360/Services/UpdateService.cs:196-215, 312, 321, 326-336; bridge:AUTOUPDATE.md:15, 21.
- **Suggested fix:** The bridge is frozen once released, so decide this before release:
  - After N failed automatic attempts (counted in settings), fall back to an ordinary offer with Later and Skip.
  - Check free space before downloading (about 3.5 times the zip size).
  - Replace the total timeout with a stall timeout based on progress.

<a id="up-assets"></a>
**1.4 The upgrade chain depends on `AutoUpdate.zip` being the first `.zip` in the release's asset list, and nothing checks that**

- **Status:** Partly fixed (2026-12-16, 0b7e7f1): `Release-Xbox360.ps1` wants `AutoUpdate.zip`, and development.md's checklist has the assets' order checked on the draft. Nothing checks a published release.
- **Severity:** Medium
- **Who it affects:** Every 0.5.0 user, and every user of older Silverlight builds.
- **What happens:**
  - 0.1.1 through 0.5.0 install the first asset whose name ends in `.zip` (v0.4.0 and v0.1.1 use the same selection).
  - The chain assumes GitHub lists assets by name and that `AutoUpdate.zip` is attached before consoles check. `Release-Xbox360.ps1` uploads nothing and never checks the order, and the order was never tried against the real API.
  - Corrected on re-check, if the order goes wrong:
    - The legacy `Silverdash360-<v>.zip` sorts first when `AutoUpdate.zip` is missing. Its comment-only `NativeImage.txt` keeps the images. The in-memory install was measured working (2 MB free from the hub), and an out-of-memory failure leaves the old files in place, because unzipping happens before any write.
    - Only the case where the Xbox360 zip comes first drops every image while `ni.txt` still names them. That case was never tried.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/UpdateService.cs:172-195, 221-237, 392-398, 464-490; bridge:AUTOUPDATE.md:9-10.
  - Avalonia: tools/Release-Xbox360.ps1:16, 55-80; AVALONIA.md:513-514, 530, 549-551.
- **Suggested fix:**
  - Create the release as a draft, upload `AutoUpdate.zip` first, and publish only when every asset is attached.
  - Check the real order once with a throwaway release on a fork.
  - Have the release script check the API listing (see [5.9](#docs-release)).

<a id="up-firststart"></a>
**1.5 First starts after the move: the bridge was once seen to exit to the console's shell, and the first Avalonia start runs with about 70 Silverlight DLLs still in the folder**

- **Status:** Fixed (2026-12-17), checked on the devkit (the bridge's 8b2bf3b, 3a1368a): the update moves the DLLs the new version doesn't list into `bak` before the new version starts, so its first start has none of the Silverlight ones. The bridge's one early exit, after 0.5.0 installed it, was not seen again; updating.md says to start Silverdash360 again if it closes.
- **Severity:** Low
- **Who it affects:** 0.5.0 users during the move. Users who copy updates by PC are affected again at each copy.
- **What happens:**
  - Once on the devkit, the bridge's first start right after 0.5.0 installed it stopped about 2 s in, after a handled `ArgumentException` in XNA's `GamerServicesDispatcher`, and returned to the shell. Starting it again worked, and the cause is not known. As the DashLaunch default this looks like a failed update. Launched from another dashboard, the user may not know a second step is pending.
  - The first Avalonia start runs with the Silverlight runtime DLLs (mscorlib, System, agcore and their `.ni.dll` images) still beside `default.xex`. They move into `bak` only on a background thread after the runtime has started. This worked on the devkit and no failure has been seen, but it is untested on retail and after repeated PC copies.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/UpdateService.cs:619-622; v0.5.0:tools/package/install_updates.cmd:81-95.
  - Avalonia: bridge:AUTOUPDATE.md:72-74; src/Silverdash360/Program.cs:98-100; src/Silverdash360/Services/UpdateService.cs:68-74, 460-491; AVALONIA.md:535-538.
- **Suggested fix:**
  - Look for the bridge exit on a retail console. Failing that, tell users "if Silverdash closes after updating, start it again".
  - Retire unlisted DLLs before the runtime starts: in the bridge's swap, or in the host, which already reads `ni.txt`.

<a id="up-swap"></a>
**1.6 A power cut during the file swap can leave a mix of Silverlight and Avalonia files, and the next start deletes the `.old` copies**

- **Severity:** Low
- **Who it affects:** Users who lose power during the few seconds of renames.
- **What happens:**
  - Neither swap keeps a journal. The catch-and-restore covers exceptions only.
  - `CleanUp` at the next start deletes the `.old` files. A mix across runtimes is less likely to run than a mix of two Silverlight builds.
  - The window is short: renames of about 158 files on one drive, against about 75 s of unpacking. 0.5.0 had the same design.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/UpdateService.cs:410-452.
  - Avalonia: bridge:src/Silverdash360/Services/UpdateService.cs:736-776, 799-836; src/Silverdash360/Services/UpdateService.cs:346-386, 436-455.
- **Suggested fix:**
  - Write a marker (for example `_release/swap.txt`) before swapping and delete it after. At start, if the marker is present, roll back or finish the swap before `CleanUp` deletes anything.
  - Swap `default.xex` last.

<a id="up-leftovers"></a>
**1.7 `bak` is never deleted, Silverlight files that are not DLLs stay behind, and nothing checks free space**

- **Severity:** Low
- **Who it affects:** Users on small USB sticks or memory units.
- **What happens:**
  - `RetireUnlisted` moves about 70 Silverlight DLLs and images into `bak`. `CleanUp` skips `bak`, and nothing ever deletes it.
  - Silverlight files that are not DLLs stay where they are: `SplashScreenShell.png`, `cacert.pem`, the `Silverlight360.Https/` licence folder, `licenses/Selawik-OFL.txt`, `NativeImage.txt` and others.
  - The bridge and the Avalonia updater both stage the zip (about 31 MB) and the unpacked files (about 65 MB) in `_release` with no free-space check. 0.5.0 needed room only for `.new` copies of a few MB.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Silverdash360.csproj:178-224; v0.5.0:tools/Release.ps1:315-320; v0.5.0:src/Silverdash360/Services/UpdateService.cs:399-409.
  - Avalonia: src/Silverdash360/Services/UpdateService.cs:68-74, 274-296, 436-490; src/Silverdash360/Silverdash360.csproj:60-79; bridge:src/Silverdash360/Services/UpdateService.cs:258-291.
- **Suggested fix:**
  - Delete `bak` after a few good Avalonia starts, or offer to on the Storage page.
  - Add the Silverlight-only files to a list of retired files.
  - Check free space before downloading.
  - Mention `bak` in docs/updating.md.

<a id="up-welcome"></a>
**1.8 Every upgrader sees the welcome screen again, and its new clock-sync row is in English in every language except Finnish**

- **Status:** Intended: the welcome screen shows what's new after an upgrade, so it stays. Its clock row is translated into every language (99811b8, [2.5](#lack-strings)).
- **Severity:** Medium
- **Who it affects:** Every 0.5.0 user. Non-English users get the English row.
- **What happens:**
  - `BasicSettings` adds `Settings.ClockSync` with `Since = 3`. 0.5.0 and the bridge stop at 2, so the welcome screen (`Welcome.IntroUpdate`) is due at the first Avalonia start.
  - The new row and its description exist only in English and Finnish, so the first new text that upgraders in the other languages see is untranslated.
  - Clock sync is on by default and contacts time.windows.com (see [3.9](#beh-clocksync)).
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Modules/BasicSettings.cs:43; bridge BasicSettings.cs:43.
  - Avalonia: src/Silverdash360/Modules/BasicSettings.cs:45-58, 105-133; src/Silverdash360/Pages/WelcomePage.axaml.cs:50-56; src/Silverdash360/Shells/ShellFlows.cs:123; src/Silverdash360/Strings/Strings.resx:2858-2864; src/Silverdash360/Services/TimeSync.cs:16-33.
- **Suggested fix:**
  - Translate `Settings.ClockSync` and `Settings.ClockSync.Description` before release.
  - Say in the release notes that the welcome screen shows once to introduce clock sync.

<a id="up-skip"></a>
**1.9 Pressing Skip in 0.5.0 holds the move back until the next tag, and the double update screens are not explained**

- **Status:** Partly fixed in English (917f50c): updating.md explains the two steps. Nothing says yet that a skipped release can still be installed with Check for updates.
- **Severity:** Low
- **Who it affects:** 0.5.0 users.
- **What happens:**
  - 0.5.0 offers "Silverdash360 <Avalonia version> is out" with that release's notes, but installs `AutoUpdate.zip`. After restarting, 0.5.1 shows the same notes with "You have 0.5.1" and installs at once.
  - A user who pressed Skip in 0.5.0 has the tag stored in `update.skip` and is not offered the move again until a newer tag is published. The manual Check for updates still offers it.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/UpdateService.cs:130-135, 144-148; v0.5.0:src/Silverdash360/Pages/HubPage.xaml.cs:491; v0.5.0:src/Silverdash360/Modules/DashboardContext.cs:185.
  - Avalonia: bridge:src/Silverdash360/Pages/UpdatePage.xaml.cs:68-93; bridge:src/Silverdash360/Services/UpdateService.cs:148-155; src/Silverdash360/Services/UpdateService.cs:40, 158, 175.
- **Suggested fix:** Begin each Avalonia release's notes with a line such as "From 0.5.0: Silverdash updates twice and restarts twice; leave it running". The 0.5.0 screen shows the first 12 lines, so it must come first. Say that Check for updates still offers a skipped release.

<a id="up-exe-cache"></a>
**1.10 Cached executable modified times may not match after the upgrade, so every executable header is read again once (inferred)**

- **Severity:** Low
- **Who it affects:** Consoles with many executables.
- **What happens:**
  - `ExecutableScanner` reuses its cache only when the size and `Modified` match exactly.
  - 0.5.0 computed `Modified` with Silverlight's `ToLocalTime`. The Avalonia build uses `ConsoleSettings.ToLocal`. If the two differ, the first Avalonia start reads every XEX and XBE header again. No data is lost.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Core/FileTimes.cs:39.
  - Avalonia: src/Silverdash360/Core/FileTimes.cs:36-41; src/Silverdash360/Services/ExecutableScanner.cs:232-257; src/Silverdash360/Services/LibraryCache.cs:226, 289.
- **Suggested fix:** Compare by UTC file time, or allow whole-hour differences. Or measure the first start and accept the cost.

<a id="up-old-builds"></a>
**1.11 Builds 0.1.1 to 0.1.3 install the bridge's XboxNGen image without checking the runtime**

- **Severity:** Low
- **Who it affects:** The few users still on 0.1.1 to 0.1.3 who built their own runtime.
- **What happens:** `AutoUpdate.zip` carries `Silverdash360.ni.dll`. 0.1.1 to 0.1.3 have no `NativeImage.txt` check, so on a runtime they built themselves the bridge may not start. This was already true for every update those builds installed.
- **Evidence:**
  - Silverlight: v0.1.1:src/Silverdash360/Services/UpdateService.cs:158; v0.1.4:src/Silverdash360/Services/UpdateService.cs:29, 50.
  - Bridge: bridge:tools/Release.ps1:315, 333-338.
- **Suggested fix:** Note in the docs that such users should delete `Silverdash360.ni.dll` if the bridge doesn't start, or update by PC.

<a id="up-titleid"></a>
**1.12 The dashboard now runs as title ID 5853444B ("XSDK"), which every ADK-built app shares**

- **Status:** Fixed (2026-12-16), checked on the devkit: an ADK app runs as the Xbox Dashboard, FFFE07D1, unless `Adk360TitleId` and `Adk360TitleName` in its project set another, written by the same tool that sets the JIT pool (ADK 9371c26, 9713b12).
- **Severity:** Low
- **Who it affects:** Users with other ADK apps, and anyone who renamed Silverdash's library entry.
- **What happens:**
  - The Silverlight host had no title ID. The Avalonia `default.xex` gets elf2xex's default.
  - If a profile record or package already holds 5853444B, every ADK executable joins that one title, with its played stats, saves and art. Otherwise the first one found takes the entry.
  - A custom name on the old `xex:` key may no longer apply. Whether XAM records the dashboard as played is not known.
- **Evidence:**
  - Silverlight: the bridge's default.xex has no 0x00040006 header.
  - Avalonia: ADK:tools/Aot-XboxApp.ps1:181; xsdk:elf2xex.py:595; src/Silverdash360/Services/Library.cs:1594-1609; src/Silverdash360/Lists/SettingsMenu.cs:58.
- **Suggested fix:** Expose `--title-id` and `--title-name` through the ADK build, and give Silverdash its own ID in a homebrew range that is classed as an app.

<a id="up-tls"></a>
**1.13 HTTPS now reads `game:\ssl\cert.pem`; the old `cacert.pem` is left behind**

- **Severity:** Low
- **Who it affects:** Partial manual copies only.
- **What happens:** TLS moved from https360 with a root `cacert.pem` to `HttpClient` and OpenSSL with `ssl\cert.pem`. A copy missing `ssl\` breaks all HTTPS, just as a missing `Fonts\` breaks text. Every normal update path extracts the whole tree.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Silverdash360.csproj:221; v0.5.0:src/Silverdash360/App.xaml.cs:51.
  - Avalonia: src/Silverdash360/Compat/Https.cs:1-3, 87-104; src/Silverdash360/Silverdash360.csproj:58-62.
- **Suggested fix:**
  - Check that both release zips carry `ssl/cert.pem`.
  - Log a specific error when the CA file is missing.
  - Remove the old `cacert.pem` in `CleanUp`.

<a id="up-bridge-rules"></a>
**1.14 The frozen bridge sets rules every future Avalonia zip must follow, and nothing enforces them**

- **Status:** Partly fixed (2026-12-16, 0b7e7f1): `Release-Xbox360.ps1` checks the names' lengths, characters and separators and the files the updaters need. The rules aren't listed in one place.
- **Severity:** Low
- **Who it affects:** Future releases, for consoles still on Silverlight.
- **What happens:**
  - The bridge takes the first asset that starts with `Silverdash360-Xbox360-` and ends in `.zip`, with no version pattern, so a later `-symbols.zip` could be taken.
  - Its zip reader requires: `default.xex` and `Silverdash360.dll` at the root, store or deflate only, no encryption, no Zip64, names short enough to add `.old`, and no `_release/` prefix.
  - The Avalonia updater's reader is laxer, so a zip it accepts could still fail in the bridge.
- **Evidence:** bridge:src/Silverdash360/Services/UpdateService.cs:47, 50, 196-209, 445-505; src/Silverdash360/Services/UpdateService.cs:63, 204-216; tools/Release-Xbox360.ps1:61-64.
- **Suggested fix:**
  - Match assets exactly with `^Silverdash360-Xbox360-[0-9.]+\.zip$`.
  - Have the release script check root files, methods, name lengths and Zip64.
  - Run the bridge's zip reader as a test on each release zip.

<a id="up-pc-route"></a>
**1.15 The PC route works with the legacy zip, but AUTOUPDATE.md says that zip doesn't exist, and the scripts fail under PowerShell 7**

- **Severity:** Low
- **Who it affects:** Users who update with the 0.5.0-era `install_updates` scripts.
- **What happens:**
  - `Release-Xbox360.ps1` writes `Silverdash360-<v>.zip` with a comment-only `NativeImage.txt`, so the scripts copy the images too. The bridge's AUTOUPDATE.md "Known" section still says no such zip exists.
  - The `.cmd` script fails at `Get-FileHash` when started from PowerShell 7.
  - The scripts never delete anything, so each copy puts the Silverlight runtime back beside `default.xex` ([1.5](#up-firststart)).
  - The macOS script is untested.
- **Evidence:**
  - Silverlight: v0.5.0:tools/package/install_updates.cmd:27, 55-95, 103; v0.5.0:tools/package/install_updates.command:36, 74-103.
  - Avalonia: tools/Release-Xbox360.ps1:11-14, 66-76; bridge:AUTOUPDATE.md:75-76; AVALONIA.md:517-525.
- **Suggested fix:**
  - Fix the stale line in AUTOUPDATE.md.
  - In the docs, recommend the Xbox360 zip extracted into a clean folder with `Data` copied across.
  - Say to double-click the script rather than run it from PowerShell 7.

---

## 2. Features the Avalonia release lacks or reduces

<a id="lack-signin"></a>
**2.1 Signing in or out is never noticed: the hub, Me, library and theme stay on the old profile, or on nobody**

- **Status:** Fixed (2026-12-13), not yet checked with a real sign-in: the ADK's `Guide.SigninChanged` (new, raised for `XN_SYS_SIGNINCHANGED` from the listener the kit already reads) calls `Library.ProfileChanged`, as XNA's `SignedIn` and `SignedOut` did in 0.5.0. In xenia the start-up notification arrived 1.9 s after the library had read "nobody signed in" and reached `ProfileChanged`. xenia signs nobody in, so Y-to-sign-in, a Guide sign-out and a profile switch are still to be tried on a console.
- **Severity:** High
- **Who it affects:** Every user, on retail and devkit alike.
- **What happens:**
  - 0.5.0 subscribed to XNA's `SignedInGamer.SignedIn` and `SignedOut` and called `Library.ProfileChanged`. That reloads the gamer card, played titles, the profile's saves, its `ThemeChoice/<xuid>.txt` and its `CurrentTheme/<xuid>/` cache.
  - On avalonia-port `Library.ProfileChanged` has no caller. The ADK's `Guide.Poll` is the only XAM notification listener. It drains every notification and keeps only `XN_SYS_UI`, so the sign-in notification is dropped.
  - After Y on Me or Settings > Sign in, the hub still says "Not signed in", Me still says "Press Y to sign in", and there is no achievements tab and no played titles.
  - A Guide sign-out or profile switch leaves the old gamertag, saves, recent titles and theme on screen. `Context.UserIndex` still points at the old slot, so tile and achievement reads use the wrong slot.
  - At a cold boot with auto sign-in, a sign-in that lands after the first cached refresh is never picked up.
  - It corrects itself only on a library refresh or a restart. Saving a custom theme can write it under the profile on screen rather than the one signed in.
  - docs/index.md:23 still promises that Silverdash follows signing in and out.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:85-90; v0.5.0:src/Silverdash360/Services/Library.cs:229; v0.5.0:src/Silverdash360/Services/ThemeService.cs:337.
  - Avalonia: src/Silverdash360/Services/Library.cs:232 (no caller), 333, 809-835; src/Silverdash360/Program.cs:84-112; src/Silverdash360/Services/ProfileService.cs:222-235; src/Silverdash360/Modules/ProfileModule.cs:60; src/Silverdash360/Lists/SettingsMenu.cs:52-54; src/Silverdash360/Modules/DashboardContext.cs:76-79; ADK:library/Adk360.Platform/Guide.cs:214-235, 245.
- **Suggested fix:**
  - Create Silverdash's own `XamNotifyCreateListener` for the system area, polled from `XboxApp.Frame`. Each listener has its own queue. Alternatively, have the ADK raise an event for every notification it reads.
  - On `XN_SYS_SIGNINCHANGED`, call `Library.ProfileChanged` on the UI thread. Polling `XamUserGetSigninState` is a fallback.
  - Test Y-to-sign-in, a Guide sign-out, a profile switch and a cold boot with auto sign-in, on retail.

<a id="lack-log"></a>
**2.2 No log survives a crash: `Data\Logs\silverdash.log(.last)` is no longer written, `default.log` is overwritten at each start, and the docs and bug form still ask for the old file**

- **Status:** Fixed (2026-12-13): `Main` starts `LogFile` right after the console sink, writing each line to `Data\Logs\silverdash.log` as it goes and keeping the previous run's as `silverdash.log.last`, beside `default.log`. Unhandled exceptions reach it through `Log` (Core/Crashes.cs). The docs and the bug form ask for these files, which are now right again. Checked in xenia by killing the run twice: each killed run's 45 lines were in `silverdash.log` and then `.last`.
- **Severity:** High
- **Who it affects:** Every retail user reporting a bug, and the maintainer triaging it.
- **What happens:**
  - 0.5.0 called `LogFile.Start()` first thing. It kept the current log and the previous run's log as `.last`, so a crashed run's log survived the relaunch.
  - On avalonia-port `LogFile` is compiled but never started. `Log.Sink` is `Console.WriteLine`, which goes to xsdk's `game:\default.log`. xsdk opens that file with `FILE_OVERWRITE_IF` at every start and keeps no previous copy.
  - When the dashboard crashes and DashLaunch relaunches it ([3.1](#beh-crash)), the failing run's log is overwritten within a second.
  - docs/issues.md (all languages), docs/troubleshooting.md and the bug form still ask for `silverdash.log.last`. Upgraders will send a stale Silverlight log.
  - Nothing writes to `Data\Logs` any more: `Heartbeat.Start` is not called either, and the heartbeat goes to the console.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:39; v0.5.0:src/Silverdash360/Services/LogFile.cs:12-58.
  - Avalonia: src/Silverdash360/Program.cs:40, 170-178; src/Silverdash360/Services/LogFile.cs:26-58 (unused); src/Silverdash360/Debugging/SystemCommands.cs:61-62; xsdk:src/log.c:35-41, 88-91; docs/issues.md:15; docs/troubleshooting.md:47-49; .github/ISSUE_TEMPLATE/bug_report.yml:48-52.
- **Suggested fix:**
  - Call `LogFile.Start()` early in `Main`, chained with the console sink. Or have the ADK host rotate `default.log` to `default.log.last` before truncating it.
  - Log unhandled exceptions to the file before the process ends.
  - Update issues.md (and its translations), troubleshooting.md and bug_report.yml.
  - Consider deleting the stale `silverdash.log*` files at the first Avalonia start.

<a id="lack-pads"></a>
**2.3 Only the controller in slot 1 drives the dashboard; Silverlight took input from all four**

- **Status:** Fixed (2026-12-13) in the ADK: `XboxApp` reads all four controllers each frame through XAM's `XamInputGetState`, P/Invoked by ordinal (no host change), each with its own `GamePadInput`, Guide hold (`padHeld`) and BACK and START timer (`GamePadInputs`); the chord counts only on one controller. Events carry `UserIndex` (0-3; -1 when raised by code), `XboxApp.GamePads.LastUserIndex` is the controller that last pressed, and `XboxApp.GamePadUserIndex` (-1, all four, by default) limits input to one. Silverdash reads no controller itself, so it needs no change for the 0.5.0 behaviour. Checked with a headless unit-style check of the per-controller logic (the Guide hold included), in xenia (InputApp's check; Silverdash starts and its functional suite's pages open, its pad tests skipped for want of titles) and on the devkit with a probe app, slot 1 idle and XBDM autoinput driving slots 2 and 4: every event arrived with its slot, a split BACK+START didn't exit, one on slot 2 did. Not yet checked: Silverdash itself driven from slots 2-4, slot 1 empty, real second controllers, and the Guide hold on a console.
- **Severity:** High
- **Who it affects:** Any user with more than one controller, or whose controller is not in slot 1.
- **What happens:**
  - The Silverlight runtime polled all four controllers, and 0.5.0 never filtered on `PlayerIndex`.
  - The ADK reads one controller, `XamInputGetState(0, 0, ...)`, once a frame. Every page, `TileGrid`, the hub, B for back, and plugins hear only slot 1.
  - If slot 1's batteries die, or the controller in use is in slot 2 to 4 (a wired controller, or one synced second), the dashboard looks frozen. The Guide still answers any controller, which adds to the confusion.
  - Plugin games are slot-1-only too.
  - The workaround is to turn the controller off and on so it takes slot 1. Certain from the code; still to be confirmed on a console.
- **Evidence:**
  - Silverlight: Silverlight input RE notes (report.md:7-8); v0.5.0:src/Silverdash360/App.xaml.cs:104-111.
  - Avalonia: ADK:native/xenon_display.c:1194-1209; ADK:library/Adk360.Platform/GamePad.cs:226-229, 275-299; ADK:library/Adk360.Platform/XboxApp.cs:254, 270-275; ADK:library/Adk360.Controls/Pages.cs:210-216.
- **Suggested fix:**
  - Give `xenon_pad_state` a user index and poll indices 0 to 3 every frame, keeping one `GamePadInput` per controller or merging their states.
  - Apply the exit chord and `padHeld` per controller.
  - Expose the slot to plugins.
  - Test with two controllers and slot 1 turned off.

<a id="lack-interlaced"></a>
**2.4 On 480i, 576i and 1080i outputs the Guide and XAM screens don't appear**

- **Status:** Fixed in xsdk (2026-12-14), not yet checked in Silverdash on a console. xsdk 323a4eb shows XAM's surface on the kernel's mode, so the Guide shows at 1080i. f933f90 scales every output to 1280x720, 480i and 576i included, and its guide_check passed 8/8 at 480i, widescreen and 4:3, over composite on the devkit. The ADK's runtime profile is rebuilt on xsdk f933f90 and vulkan4xenon 4a0f222. Still open: the Guide at 576i, which needs a console whose region boots at 576i, and a rerun of the HDMI modes, 1080i especially, since the interleave change. No known-issue note in the docs until something is found to fail.
- **Severity:** High
- **Who it affects:** Composite users (always 480i or 576i), SD component users, and TVs set to 1080i.
- **What happens:**
  - On interlaced outputs the ADK draws onto the kernel's front buffer without its own scaler. xsdk's present path then does not show XAM's surface; its own log line says so.
  - The Guide, sign-in, gamer card, friends and achievements screens, and the keyboard, are invisible. XAM still holds the controller, so the dashboard looks frozen until the user backs out blind.
  - 0.5.0, as a normal Silverlight title, showed the Guide on these outputs.
  - From the code: ADK commit fbe76bd checked only the picture at 480i and 576i.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Native/Xam.cs:140-146.
  - Avalonia: src/Silverdash360/Services/ProfileService.cs:222-235; src/Silverdash360/Modules/ProfileModule.cs:60; src/Silverdash360/Lists/SettingsMenu.cs:54; xsdk (fork/adk):src/present.c:255-266, src/display.c:189-192, TODO.md:53-55, docs/PARITY.md:113; ADK:native/xenon_display.c:79-82, 999-1007.
- **Suggested fix:**
  - Treat this as a release blocker or document it clearly.
  - Test the Guide and sign-in at 480i and 1080i.
  - In xsdk, show XAM's surface in the kernel-mode path, or add interlaced scaling.
  - Until then, add a known issue telling users to switch to 480p, 720p (component), HDMI or VGA.

<a id="lack-strings"></a>
**2.5 130 new strings are in English in every translation, including the hub's store header, and update errors are no longer translated**

- **Status:** Fixed (2026-12-14): the 130 new keys are machine-translated into all 23 languages, matching each file's existing terms; es-es and pt-pt got only what differs. Plurals have each language's forms (Few and Many for pl, ru and uk; Few for cs and sk). The dead keys are pruned: `Shell.More`, `MediaSource.Http.Closed`/`NotHttp` and the eight `Update.*` errors; `App.InstallingUpdate` and `App.UpdateFailed` were already gone. The updater keeps the shared downloader's `Store.*` messages, which are now translated. `tools/strings.py` now also reads `{p:Str key}` in `.axaml`, which had made 23 used keys look unused. It reports no problems. Checked in xenia: the store section in Russian (plural forms right) and in Traditional Chinese. A native speaker's eye is still wanted, as for the earlier translations.
- **Severity:** High
- **Who it affects:** Every non-English user.
- **What happens:**
  - `Strings.resx` grew from 986 to 1116 keys. None of the 130 new keys is translated, except that Finnish has the two ClockSync keys. They include `Hub.Section.Store`, about 93 `Store.*` keys, `Plugins.*`, `Settings.Shell*`, `Settings.Plugins*`, `Settings.ClockSync*`, `Shelf.Kind.*`, `Library.Titles.*` and `Shell.More`.
  - An English "store" header sits between translated section names on the hub, and the store pages, plugin pages, shell picker and clock setting are all English.
  - The new plural keys have only the One and Other forms. pl, ru, uk, cs and sk will need Few and Many.
  - During an update download the progress line is the untranslated `Store.Downloading`, and failure reasons are English `Store.*` strings inside the translated `Update.InstallFailed`. The old `Update.*` error keys are now unused.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Strings/Strings.resx (986 keys, all translated); v0.5.0:src/Silverdash360/Services/UpdateService.cs:261, 289, 320.
  - Avalonia: src/Silverdash360/Strings/Strings.resx:1763, 2858, 3238, 3658; src/Silverdash360/Modules/StoreModule.cs:26; src/Silverdash360/Modules/DashboardModule.cs:123; src/Silverdash360/Services/UpdateService.cs:234-241, 272-292, 313; src/Silverdash360/Services/Store/StoreInstaller.cs:580-602, 694, 717, 737. `tools/strings.py check` reports "130 of 1116 strings not translated".
- **Suggested fix:**
  - Before release, translate at least `Hub.Section.Store`, `Settings.ClockSync*`, `Settings.Shell*`, `Settings.Plugins*` and the top-level store strings.
  - Add Few and Many forms.
  - Let the updater use its own `Update.*` keys.
  - Prune dead keys: `Shell.More`, `App.InstallingUpdate`, `App.UpdateFailed`, `MediaSource.Http.NotHttp` and the `Update.*` errors.
  - Re-run tools/avalonia_fonts.py after CJK translations land.

<a id="lack-tc-font"></a>
**2.6 Traditional Chinese has no Traditional font: the UI uses Simplified glyph shapes, and about 38% of common Big5 characters show as boxes**

- **Status:** Fixed (2026-12-14): `NotoSansTC-Avalonia.ttf` (Noto Sans TC, OFL, 2.0 MB) has the zh-hant strings and Big5's 5,401 common characters, and comes first for zh-hant. It is read lazily like the others, and its licence is in `licenses\`. The SC subset now holds only the zh-hans strings. Checked in xenia: zh-hant opened only the TC font, and the store section drew with it.
- **Severity:** High
- **Who it affects:** zh-hant users, and anyone with Traditional Chinese titles or file names.
- **What happens:**
  - 0.5.0 used the runtime's full Xbox TC font. The Avalonia build ships no TC font: zh-hant gets the default SC, JP, KR order.
  - The SC subset covers the UI strings, drawn in mainland glyph shapes, but 2077 of the 5401 Big5 level-1 hanzi are in no shipped font (for example 說, 戰, 鐵, 雙, 臺).
  - Game titles, file names, media folder names, and store or plugin text show boxes, or a mix of SC and JP shapes.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Core/Languages.cs:131, 141-166.
  - Avalonia: src/Silverdash360/Program.cs:52-68; tools/avalonia_fonts.py:25-29, 161-162; src/Silverdash360/Assets/Fonts/Avalonia/NotoSansSC-Avalonia.ttf (4268 code points).
- **Suggested fix:**
  - Add a lazily loaded Noto Sans TC subset (the zh-hant strings plus Big5 level 1), placed first for zh-hant consoles.
  - At minimum, add Big5 level 1 to the SC subset.

<a id="lack-cjk"></a>
**2.7 Japanese and Korean coverage shrank to subsets, common title symbols are in no font, and CJK fonts load on the UI thread**

- **Status:** Partly checked on the devkit (2026-12-17: the symbols and the CJK text show; the CJK order not looked at in each language) (412a39a): a small symbols font (`NotoSansSymbols-Avalonia.ttf`) has the symbols, arrows and circled numbers, and comes before the CJK fonts. The CJK order follows the console's language when the one shown isn't CJK. The kit reads only each font's table of characters until a text needs it, off the UI thread, and the console language's font is read ahead (ADK 106b7b0).
- **Severity:** Medium
- **Who it affects:** CJK users, and anyone with titles that use symbols such as ★, ①, Ⅱ or arrows, or Vietnamese letters.
- **What happens:**
  - The runtime's Xbox JK font was the default fallback for every language except zh-hans and zh-hant. It is replaced by subsets: JP 3460, KR 2662 and Noto Sans 1288 code points.
  - None of ★☆♪♥●○◆■□▲△▼①②③ⅠⅡⅢⅣ→←↑↓♂♀∞≠√ or ệ is in any shipped font. avalonia_fonts.py asks for the arrows, but the subset has none.
  - The CJK fallback order follows the chosen UI language, not the console language. A Japanese console with an English UI draws Japanese titles in SC shapes, where 0.5.0 kept JK shapes.
  - A character that no font has makes `AppFonts` read SC, then JP, then KR (about 3.1 MB) synchronously on the UI thread, at about 0.15 s per MB, the first time it is drawn.
  - On a CJK console, start-up takes about 0.6 s more (see [2.24](#lack-perf)).
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Core/Languages.cs:128-148; v0.5.0:tools/cjk_font.py:6-9.
  - Avalonia: tools/avalonia_fonts.py:23-29, 55-61, 161-166; src/Silverdash360/Program.cs:52-68; src/Silverdash360/Core/Languages.cs:93-97; ADK:library/Adk360.Platform/AppFonts.cs:14-17, 167-211; AVALONIA.md:410-418, 429-430.
- **Suggested fix:**
  - Add JIS and KS symbol rows plus U+2190-21FF, U+2460-24FF, U+25A0-25FF and U+2600-26FF to the subsets. Consider all hangul and Latin Extended Additional.
  - Pick the first CJK fallback from `Languages.ConsoleLanguage` when the UI language isn't CJK.
  - Preload the console language's CJK font off the UI thread.

<a id="lack-keyboard"></a>
**2.8 The search keyboard lost each language's letters (ÅÄÖ, ÄÖÜß, Cyrillic, Greek) and shows English key names**

- **Status:** Fixed (2026-12-13): SearchPage sets the keyboard's `Letters`, `SpaceText`, `DeleteText` and `ClearText` from `Controls.Keyboard.*`. The legend was already the translated `Search.Legend`. In the ADK, long key names are now shrunk to fit. Checked in xenia in Russian: the Latin and Cyrillic letters (72 keys), "пробел", "удал." and "очистить", and the Russian legend.
- **Severity:** Medium
- **Who it affects:** Every non-English user of Search. Russian, Ukrainian and Greek users cannot type titles in their own script.
- **What happens:**
  - 0.5.0's keyboard built its keys from `Controls.Keyboard.Letters` and translated the space, delete and clear keys.
  - `SearchPage` now uses the ADK's `OnScreenKeyboard` and sets only `SystemKeyboardTitle` and `SystemKeyboardDescription`. The keys stay A-Z and 0-9, the key names are English "space", "del" and "clear", and the legend reads "type", "delete" and "keyboard".
  - The four `Controls.Keyboard.*` strings are still translated but unused. Y still opens the console's keyboard.
  - docs/getting-around.md:35 still says the keys are the language's letters.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Controls/OnScreenKeyboard.cs:36-49, 148-150; v0.5.0:src/Silverdash360/Pages/SearchPage.xaml:34.
  - Avalonia: src/Silverdash360/Pages/SearchPage.axaml:27; src/Silverdash360/Pages/SearchPage.axaml.cs:45-66; ADK:library/Adk360.Controls/OnScreenKeyboard.cs:53-56, 150-158; src/Silverdash360/Strings/Strings.cs.resx:995-1004; tools/strings.py:69-73.
- **Suggested fix:**
  - Set `keyboard.Letters` from `Controls.Keyboard.Letters`, deduplicated and without whitespace.
  - Set `SpaceText`, `DeleteText` and `ClearText` from `Controls.Keyboard.*`.
  - Make the legend texts in the ADK settable.

<a id="lack-artcache"></a>
**2.9 Box art is no longer downloaded in the background for offline use (`MarketplaceArtCache` is never constructed)**

- **Status:** Fixed (2026-12-14): `Dashboard.Start` creates the `MarketplaceArtCache` again, kept in a static field, so after each refresh it keeps every title's art in `Data\Art`. Checked in xenia: with the art cache already full it reported "kept for 23 of 23 titles" 2 s after the first frame. With `Data\Art` set aside it downloaded 147 files within two minutes. The first frame came at the usual time (21-22 s in xenia).
- **Severity:** Medium
- **Who it affects:** Users who go offline, or whose clock or network breaks HTTPS.
- **What happens:**
  - 0.5.0 built a `MarketplaceArtCache`. After each library refresh it fetched covers, backgrounds, banners, details and screenshots for every title into `Data\Art`.
  - The class still compiles but nothing creates it; it was dropped with App.xaml.cs in commit 7905f71. Art is now fetched only for tiles and pages that are actually shown.
  - Art already in `Data\Art` is still read.
  - docs/games-and-apps.md:25 still promises background downloads.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:60, 73.
  - Avalonia: src/Silverdash360/Services/MarketplaceArtCache.cs:15-33, 63 (no caller); src/Silverdash360/Program.cs:84-98; src/Silverdash360/Services/ImageService.cs:164-193.
- **Suggested fix:** Construct it in `Dashboard.Start`, kept in a static field, and check that it doesn't hurt start-up or scrolling. If it was dropped on purpose, change the docs instead.

<a id="lack-remote"></a>
**2.10 Media remote buttons and trigger winding no longer work in the player**

- **Status:** Code done (2026-12-16), not tested with the hardware: needs a media remote, a USB keyboard and a chatpad (0df1db7, ADK 8f6cd45): the kit raises the media remote's buttons, USB keyboards and chatpads as events. The player takes them all, with the triggers winding again; elsewhere play is A, the skip buttons LB and RB, and fast forward and rewind move a screen. A keyboard's arrows, Enter, Escape and Page keys work everywhere, and typing goes into text fields and the search keyboard. Since 2026-12-21 every controller button has a key (F1 to F6) and a button on the Xbox and Media Center remotes, and the legends show the last used device's; checked in xenia with keystrokes made by `ui.key`, still not with the hardware.
- **Severity:** Medium
- **Who it affects:** Users of the Universal Media Remote, and users used to winding with the triggers.
- **What happens:**
  - 0.5.0 wrapped the player in `xbox:MediaTransport`, which handled the remote's `MediaCommand` events: A pauses, the triggers wind, B leaves.
  - The ADK reads only gamepad state. It has no keystroke or remote path, and `GamePadButton` has no remote buttons.
  - The new player controls are:
    - A: play or pause
    - LB and RB: back or forward 10 s
    - D-pad on the bar: scrub
    - Left stick: scrub
    - Right-stick click: statistics
    - X and Y: previous and next
  - LT and RT do nothing, although the ADK raises `TriggerMovedEvent`.
  - What the remote's D-pad did in 0.5.0, and what a Big Button pad does on either build, is still to be checked on a console.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/PlayerPage.xaml:15-18; v0.5.0:src/Silverdash360/Pages/PlayerPage.xaml.cs:16-22; Silverlight SDK docs input-and-focus.md:12, 78-80.
  - Avalonia: src/Silverdash360/Pages/PlayerPage.axaml.cs:1-13, 84-92, 248-318; ADK:library/Adk360.Platform/GamePad.cs:32-64, 192; ADK:native/xenon_display.c:1194-1209.
- **Suggested fix:**
  - Map LT and RT to scrubbing back and forward, with speed set by how far the trigger is pulled.
  - Add a keystroke poll (`XamInputGetKeystroke(Ex)`) to the ADK and map the remote's transport keys.
  - Document the new controls in docs/media.md.

<a id="lack-video-decode"></a>
**2.11 Video and audio now decode in software with FFmpeg; HD playback and the Windows Media formats are not verified on hardware**

- **Status:** Checked on the devkit (2026-12-16): short clips in 12 video and 9 audio formats, VC-1 with WMA Pro, and by the user HD files, HEVC too. media.md has the formats.
- **Severity:** Medium
- **Who it affects:** Users with high-bitrate HD files, or libraries in WMV or WMA.
- **What happens:**
  - 0.5.0 played mp3, wma, m4a, wmv, asf, mp4, m4v and mov through Silverlight's `MediaElement`.
  - The Avalonia build plays through the ADK's `MediaPlayer` over FFmpeg-xenon (`adkmedia.dll`) and accepts many more formats (mkv, webm, avi, ts, flac, opus and others).
  - On the devkit, 1080p H.264 at about 15 Mbit/s decodes at 25 to 29 fps. After tuning, the heaviest part of one test file played at 22.8 fps with 0.6 dropped. Heavier files make the decoder skip the loop filter and non-reference frames.
  - The console has no dedicated decode block, and nothing shows that 0.5.0 was faster, so this is a risk to measure, not a measured regression.
  - The Windows Media decoders (FFmpeg commit 17dc4b7) have played only in xenia: one wmv2/wmav2 file and one wma. VC-1 and WMV9 at HD, and WMA Pro and Lossless, are untested.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/Media/MediaEntry.cs:75-91; v0.5.0:src/Silverdash360/Pages/PlayerPage.xaml:15-18; v0.5.0:docs/media.md:19-23.
  - Avalonia: src/Silverdash360/Pages/PlayerPage.axaml.cs:1-3, 186-191, 462-519; src/Silverdash360/Services/Media/MediaService.cs:49-56; src/Silverdash360/Services/Media/MediaEntry.cs:82-111; AVALONIA.md:171-184; ADK:docs/media.md:22-24, 146-176.
- **Suggested fix:**
  - On a retail console, A/B the same 720p and 1080p WMV, VC-1 and H.264 files that 0.5.0 played, and record dropped frames.
  - Publish the limits in docs/media.md.
  - Show a hint when the decoder starts skipping frames.

<a id="lack-adkmedia-retail"></a>
**2.12 The music and video stack has never run on a retail RGH or JTAG console**

*Status, 2026-12-21: fixed (tested).* On an RGH console with the retail kernel (2.0.17559.0) and DashLaunch, `adkmedia.dll` loads at its base, all 24 format tests pass (H.264, HEVC, MPEG-2, MPEG-4, VP8, VP9, Theora, WMV, and 9 sound formats), and so do 9 of the 10 media tests; the tenth needs a media server on the network, and there was none.

- **Severity:** Medium
- **Who it affects:** Retail users of media playback.
- **What happens:**
  - `adkmedia.dll` loads at a fixed base, 0x88000000 to 0x88CC0000, chosen when the package is built. Whether an RGH system maps that range is still to be checked.
  - If it does, `MediaPlayer.Open` fails with a conflicting-address error.
  - Corrected on re-check: the nearby range 0x89000000 to 0x8A440000 was free on a retail run, and playback passes on the devkit. The E71-on-exit note is a general xsdk DLL caveat, not an adkmedia observation. AVALONIA.md:184 ("Not tried on a console") is stale.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/PlayerPage.xaml:16-18.
  - Avalonia: ADK:docs/media.md:19-24, 97-130, 168-171; ADK:docs/aot.md:245-246, 299-306; src/Silverdash360/Services/Media/MediaService.cs:49-56; src/Silverdash360/Pages/PlayerPage.axaml.cs:460-517.
- **Suggested fix:**
  - Make an RGH run part of the release gate: music and video from HDD, USB and a media server, then exits to a title and to the console's dashboard.
  - Show a specific error when the DLL fails to load.

<a id="lack-1080i"></a>
**2.13 On 1080i, the frame is shrunk onto the kernel's front buffer and then scaled up, so it is softer than 720p scaled to 1080i (inferred)**

- **Status:** Partly fixed in xsdk (2026-12-14): the 1280x720 frame is now scaled straight to 1080i, not through the kernel's smaller buffer. How sharp Silverdash looks there hasn't been compared.
- **Severity:** Medium
- **Who it affects:** Users with 1080i outputs.
- **What happens:**
  - On interlaced outputs, vulkan4xenon offers 1080p only when the output is not interlaced, so the 1280x720 frame goes through `open_scaled` onto the kernel's viewport (linear filtering, one mip level). The console then scales it up to 1920x1080.
  - The size of that viewport at 1080i (assumed about 640x480) has not been measured.
  - ADK:docs/getting-started.md:190 names only 480i and 576i as exceptions, which does not match the code.
- **Evidence:**
  - Silverlight: v0.5.0:docs/settings.md:46.
  - Avalonia: ADK:native/xenon_display.c:79-82, 269-272, 740-752, 999-1007; vulkan4xenon:src/display.c:11-13, 45-52; xsdk (fork/adk):src/display.c:159-166, 189-192, 230-244, docs/PARITY.md:147.
- **Suggested fix:**
  - Test at 1080i and fix the ADK doc.
  - In the long run, add interlaced scaling or ask for a 1280x720 front buffer.
  - Meanwhile, recommend 720p or 1080p in docs/settings.md.

<a id="lack-aspect"></a>
**2.14 Video ignores the sample aspect ratio, and 4:3 video on a 4:3 TV is boxed on all four sides**

- **Status:** Fixed (2026-12-17), checked on the devkit (ADK): the player shows a video at its own aspect ratio, the sample aspect ratio included, and fills a 4:3 screen with 4:3 video.
- **Severity:** Medium
- **Who it affects:** Users with anamorphic SD files (720x480 or 720x576 at 16:9, DVD-style) or 1440x1080 HDV, and 4:3 TV users.
- **What happens:**
  - `VideoView` fits the coded pixel size, because `adk_media` passes only width and height. 720x480 16:9 shows at 3:2, squeezed.
  - On a 4:3 TV, a 4:3 video is pillarboxed inside the 16:9 frame, which is then letterboxed, so it fills about 56% of the screen.
  - How 0.5.0's `MediaElement` handled aspect is not in the source.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/PlayerPage.xaml:16-18.
  - Avalonia: src/Silverdash360/Pages/PlayerPage.axaml:13-14; ADK:library/Adk360.Controls/VideoView.cs:166-175; ADK:native/media/adk_media.c:1847, 1930, 2106; ADK:native/xenon_display.c:740-752.
- **Suggested fix:**
  - Export FFmpeg's `sample_aspect_ratio` and apply it in `VideoView`.
  - Consider drawing the player page without the letterbox when both the output and the video are 4:3.

<a id="lack-display-geometry"></a>
**2.15 Display geometry gaps: 4:3 SD shows the UI at half size, VGA modes of other aspect ratios are stretched, and the safe area does not adapt to overscan**

- **Status:** Partly fixed in xsdk (2026-12-14): the letterbox follows the screen's shape. VGA is unchecked in Silverdash, and the half-size UI on 4:3 SD and the safe area are as they were.
- **Severity:** Low
- **Who it affects:** Users on 4:3 SD TVs, VGA monitors and overscanning CRTs.
- **What happens:**
  - On 4:3 SD the 16:9 1280x720 frame is letterboxed into about 640x360 lines with one-mip linear minification, so text is about half size and thin lines may shimmer. Some letterboxing is unavoidable for a fixed 16:9 layout, and 0.5.0 can't be compared from the source.
  - On progressive outputs, xsdk scales to fill the whole output based only on the widescreen flag. 1280x1024 with Normal is about 7% too tall, and 16:10 with Widescreen about 11% too tall. Normal is greyed out only for HDTV modes.
  - The Screen Format setting, which clears the Letterbox bit, is identical in both builds.
  - The 28 px bottom margin (status line and button legend) is unchanged from 0.5.0, but nothing adapts the safe area. This gap predates the port.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/ConsoleSettings.cs:369-378; v0.5.0:src/Silverdash360/Controls/Theme.cs:62-80; v0.5.0:src/Silverdash360/Pages/HubPage.xaml:22.
  - Avalonia: ADK:native/xenon_display.c:269-272, 740-752; xsdk (fork/adk):src/display.c:155-182, 200-210, 242-243; src/Silverdash360/Services/ConsoleSettings.cs:369-378, 564-567; src/Silverdash360/Controls/Theme.cs:79-91; src/Silverdash360/Shells/HubShell.cs:352.
- **Suggested fix:**
  - Use a box-filtered shrink in `place_quad`.
  - Have xsdk work out the letterbox from the output's real aspect ratio.
  - Raise the bottom margin to 36 px, or add a safe-area option.
  - In docs/settings.md, explain what each Screen Format choice shows and recommend 480p over composite.

<a id="lack-pictures"></a>
**2.16 Pictures are decoded to 1280 px wide, so they are softer on 1080p and narrow images are upscaled in memory**

- **Status:** Fixed (2026-12-17), checked on the devkit (0df1db7): a picture is decoded at the screen's size and never larger than it is.
- **Severity:** Low
- **Who it affects:** Picture viewer users, especially on 1080p.
- **What happens:**
  - 0.5.0 decoded pictures at full size.
  - The Avalonia build decodes every picture to exactly 1280 px wide (`DecodeToWidth`) while drawing at 1920x1080 on 1080p, so photos are upscaled 1.5x.
  - Narrow, tall images are scaled up: a 1000x20000 image becomes about 130 MB of BGRA. Wide panoramas end up only a few hundred pixels tall.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/PicturePage.xaml.cs:21-23, 149-163.
  - Avalonia: src/Silverdash360/Pages/PicturePage.axaml.cs:25-29, 188-203; AVALONIA.md:442-450; ADK:library/Adk360.Platform/XboxApp.cs:66, 192.
- **Suggested fix:** Decode to fit the physical screen in both dimensions, from `XboxApp.Gpu`, and never scale beyond the image's own size.

<a id="lack-splash"></a>
**2.17 The splash screen no longer waits for the hub's content**

- **Status:** Fixed (2026-12-17), checked on the devkit (cda74ac): the splash stays until the first page shows its content, 10 s at most, then fades: 4.3 s on the devkit. The other sections are built after it.
- **Severity:** Low
- **Who it affects:** Everyone, at start.
- **What happens:** 0.5.0 kept the splash up until the hub showed content and images had loaded (up to 10 s), then faded it over 700 ms. The ADK splash ends at the first frame unless the app holds it, and Silverdash never calls `SplashScreen.Hold`, so users see the hub build up with covers popping in.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:141-205.
  - Avalonia: src/Silverdash360/Pages/HubPage.axaml.cs:331-338; ADK:library/Adk360.Platform/XboxApp.cs:10, 304-306.
- **Suggested fix:** Hold the splash until `ShowsContent` is true and `Images.Pending == 0`, with a cap, if the start-up time allows.

<a id="lack-status"></a>
**2.18 The hub status line no longer shows "Reading content" or clears when the section changes**

- **Status:** Fixed (2026-12-17), checked on the devkit (cda74ac): the hub says it's reading content again, and the line clears when the section changes or the reading ends.
- **Severity:** Low
- **Who it affects:** Everyone.
- **What happens:** 0.5.0 reset the status line on every section change. Now, moving from a shelf to Media, Store or Settings leaves the previous title's name in the footer, and the "reading content" hint is gone. `Hub.ReadingContent` is unused.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/HubPage.xaml.cs:640.
  - Avalonia: src/Silverdash360/Pages/HubPage.axaml.cs:201-206.
- **Suggested fix:** In `OnSectionShown`, set the status to `Hub.ReadingContent` while the library loads, and to empty otherwise.

<a id="lack-dlna-res"></a>
**2.19 Media server items now play the first resource, even when the server also offers a transcode**

- **Status:** Fixed (2026-12-17), checked on the devkit (0df1db7): of a server's forms of an item, the player takes the first the console can keep up with, and the first one when none is.
- **Severity:** Low
- **Who it affects:** Users whose media server offers an original in an unusual container (MKV, AVI, TS) followed by a transcoded MP4.
- **What happens:** 0.5.0 skipped resources with an unknown MIME type, so it played the transcode. The Avalonia build accepts the original, which may be heavier to decode. Neither build chooses a resource by resolution or bitrate.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/Media/Dlna.cs:258-295.
  - Avalonia: src/Silverdash360/Services/Media/Dlna.cs:260-313.
- **Suggested fix:** Rank the resources by resolution and bitrate the player can decode in real time, and fall back to the first.

<a id="lack-tracks"></a>
**2.20 The new containers play without subtitles or a choice of audio track**

- **Status:** Fixed (2026-12-16), checked on the devkit (0df1db7, ADK): the player lists a video's audio tracks and its subtitles, in the file or beside it, and remembers the language picked.
- **Severity:** Low
- **Who it affects:** Users with MKV files that have several tracks.
- **What happens:** `adk_media` picks one video stream and one audio stream with `av_find_best_stream`. It has no subtitle support (embedded or external) and no way to choose a track. An MP3's cover art is probably shown as the video, which is untested and likely harmless.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/Media/MediaEntry.cs:77-84.
  - Avalonia: ADK:native/media/adk_media.c:1834-1838; src/Silverdash360/Pages/PlayerPage.axaml.cs:512-518.
- **Suggested fix:** Document that subtitles are not supported. Add an audio-track picker that prefers the console's language.

<a id="lack-drm"></a>
**2.21 Downloaded Xbox Live videos fall back to the largest file in the package, and protected ones fail with an FFmpeg error**

- **Status:** Fixed (2026-12-17), checked on the devkit (0df1db7): downloaded TV episodes keep the video outside the package, in `Data0000` files of 10 MB beside it, which is why none was found. They are read as one file now. An encrypted video says it's copy-protected. Checked again on 2026-12-18 with the kit's newer media library (FFmpeg-xenon be6ca05555, frame skipping in four levels): formats 24/24, media 10/10, the episode at 24 fps for 165 s with no frame dropped and free memory steady at about 95 MB, back to 210 MB after leaving the player. Again on 2026-12-18 with FFmpeg-xenon ceb0e1e9c8 (packed MPEG-4 B-frames unpacked, 10-bit HEVC in VMX128): formats 24/24, media 10/10.
- **Severity:** Low
- **Who it affects:** Users with downloaded marketplace videos.
- **What happens:** When no file in the package has a video extension, the Avalonia build hands FFmpeg the largest file over 1 MB. FFmpeg has no DRM support, so protected videos now show an FFmpeg error instead of 0.5.0's "no video in this download". Whether 0.5.0 could play protected downloads is not known.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/Media/DownloadedVideoSource.cs:71-134.
  - Avalonia: src/Silverdash360/Services/Media/DownloadedVideoSource.cs:73-186; PLUGINS.md:241.
- **Suggested fix:** Detect encrypted streams and say "protected video", and document it.

<a id="lack-dimming"></a>
**2.22 The player never stops the console's screen dimming or auto-off (possible regression)**

- **Status:** Partly checked on the devkit (2026-12-17: the kit reports the dimming off while a video plays and on when paused; whether the TV stays bright was not watched) (0df1db7, ADK): the kit turns the console's dimming off and on as the console's dashboard does (`ScreenSaver.Suppressed`), and the player does so while a video plays.
- **Severity:** Low
- **Who it affects:** Users watching long videos without touching the controller.
- **What happens:** Neither build's own code suppresses inactivity. Whether Silverlight's `MediaTransport` held off dimming is not known.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/PlayerPage.xaml:16-18.
  - Avalonia: src/Silverdash360/Pages/PlayerPage.axaml.cs:226-245, 575-611; src/Silverdash360/Native/XConfig.cs:112-114.
- **Suggested fix:** Turn the screen saver off while a video plays and back on when it pauses. Test with auto-off enabled.

<a id="lack-formatting"></a>
**2.23 Number and size formatting: the clock and decimals probably use the invariant culture, and store sizes have "MB" hard-coded**

- **Status:** Fixed (2026-12-17), checked on the devkit (412a39a): dates, times, numbers and sizes are written with the shown language's culture. The console's .NET has no culture data of its own, so Silverdash has the few patterns it needs (`Core/CultureData.cs`).
- **Severity:** Low
- **Who it affects:** Non-English users.
- **What happens:**
  - The .NET port uses invariant globalization, so `ToString("t")` probably gives a 24-hour clock and `.` as the decimal separator. This is not confirmed at runtime. Ignoring the console's Time Format setting is not new: 0.5.0 didn't read it either.
  - The store pages append a literal " MB" or " KB" to numbers formatted in the invariant culture, bypassing the translated `System.Size.*` formats.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/HubPage.xaml.cs:882; v0.5.0:src/Silverdash360/Services/SystemService.cs:160.
  - Avalonia: src/Silverdash360/Pages/HubPage.axaml.cs:500; src/Silverdash360/Services/SystemService.cs:149-173; src/Silverdash360/Services/ConsoleSettings.cs:783-787; src/Silverdash360/Lists/StorePages.cs:589, 599-602; src/Silverdash360/Services/Store/StoreInstaller.cs:580, 608-611.
- **Suggested fix:**
  - Format the clock from the console's Time Format setting.
  - Take the decimal separator from a per-language string.
  - Use `SystemService.FormatSize` in the store.

<a id="lack-perf"></a>
**2.24 Performance: section changes have much worse worst-case frames, the shipping `.ni.dll` build is the slower variant, and memory use is higher**

- **Severity:** Medium
- **Who it affects:** Everyone.
- **What happens:**
  - Warm shelf scrolling matches or beats Silverlight.
  - Section changes measured as follows:

    | | First frame | Worst frame |
    |---|---|---|
    | Silverlight | 30 ms (17 ms in the handler) | 58 ms |
    | `.ni.dll` build, RB | 38-39 ms | 189-350 ms |
    | `.ni.dll` build, LB | 32-33 ms | 189-205 ms |

  - The first pass over a shelf runs at about 40 ms a frame, and the first visit to a section costs about 100 ms.
  - Scroll frames in the `.ni.dll` build are 19.4-20.5 ms, against 14.3-16.4 ms in the linked build, and some headline figures came from the linked build with the display output off.
  - Start-up was 4.35-4.40 s in the linked build with the output off. From launch, the `.ni.dll` build takes 5.60-5.90 s, CJK consoles add about 0.6 s, and each new plugin adds a restart. The launch-to-hub figure includes loading the XEX, so it can't be compared directly with Silverlight's 4.5 s.
  - Managed memory went from 4.7 MB to 17.6-28 MB. The image cache grew from 120 images and 4 Mpixels to 400 images and 6 Mpixels. Evicted bitmaps are never disposed. 253 MB stayed free, so there is no risk measured today.
- **Evidence:** AVALONIA.md:210, 215, 224-230, 285-286, 357-397, 429; ADK:docs/console-runs.md:458-470; tools/Release-Xbox360.ps1:48; src/Silverdash360/Services/ImageService.cs:42, 48, 499-533; src/Silverdash360/Compat/Imaging.cs:52-62; v0.5.0:src/Silverdash360/Services/ImageService.cs:37-44.
- **Suggested fix:**
  - Profile the worst section-change frame on the `.ni.dll` build.
  - Quote release figures from that build, on retail, with a TV connected.
  - Dispose evicted bitmaps that no tile still shows, and clear the image cache when memory runs low.

---

## 3. Behaviour that changed

<a id="beh-crash"></a>
**3.1 Any unhandled exception on the UI thread or in an input handler ends the dashboard; in 0.5.0 it was logged, shown in the footer, and the dashboard kept running**

- **Status:** Fixed (2026-12-13): the ADK hands exceptions from `Frame`, `FirstPresented` and controller handlers to `Dispatcher.UIThread.UnhandledException` (its own exiting handler is gone; an unhandled one still logs and returns 1 through the cleanup), and Silverdash handles that event as 0.5.0 did (logged, throttled, `App.SomethingWentWrong` in the footer), logs other threads' and unobserved tasks' exceptions, and keeps its timers ticking after a throw. Checked in xenia with a temporary hook: posted, `Frame`, pad and timer exceptions were each logged once with the hub still navigable and the footer showing the message, and an unhandled one, or one on another thread, ended the run with status 1 after its log line.
- **Severity:** High
- **Who it affects:** Every user, whenever a latent bug fires.
- **What happens:**
  - 0.5.0's `Application_UnhandledException` logged the exception, set `e.Handled = true` and showed `App.SomethingWentWrong`.
  - The Avalonia app installs no handler. The ADK's handler logs and sets `exitCode ??= 1`, which ends the frame loop.
  - Every `Background.Run` callback, `Settings.Loaded` handler, timer tick and `Library.Changed` post runs on the UI thread through `Dispatcher.UIThread.Post`.
  - Gamepad events are raised straight from the frame loop by `pad.Update`, outside the dispatcher. An exception in a button handler leaves `XboxApp.Run` and `Main`, and the process dies without even the "unhandled" log line.
  - With Silverdash as the DashLaunch default this means a 4-5 s restart with state lost. Otherwise the user drops to another dashboard. On retail, an app exit has once hung the console ([3.13](#beh-exit-retail)).
  - The xenia System settings crash ([3.16](#beh-xenia-system)) is one visible case. Plugin callbacks without guards are another ([4.3](#risk-plugin-callbacks)).
  - `App.SomethingWentWrong` is now unused in all 24 languages.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml:5; v0.5.0:src/Silverdash360/App.xaml.cs:246-255.
  - Avalonia: src/Silverdash360/Program.cs:38-46; ADK:library/Adk360.Platform/XboxApp.cs:222-226, 260-299; ADK:library/Adk360.Platform/GamePad.cs:318-378; src/Silverdash360/Compat/Threading.cs:13; src/Silverdash360/Core/Background.cs:29.
- **Suggested fix:**
  - Subscribe to `Dispatcher.UIThread.UnhandledException` in `Main` or through an ADK hook: log it, set `e.Handled = true`, and show `App.SomethingWentWrong`.
  - In the ADK, wrap `GamePadInput.Update`, `Raise` and the `Frame` event in a try/catch that feeds the same handler, and don't end the loop on a handled exception.
  - Log `AppDomain.UnhandledException` and `TaskScheduler.UnobservedTaskException` to the log file.

<a id="beh-keyboard-throw"></a>
**3.2 Opening XAM's keyboard within about 0.4 s of the Guide or a dialog closing throws out of the frame loop and ends the dashboard**

- **Status:** Fixed (2026-12-16, d5547fc): `BasicSettings` catches the refusal and asks again every 400 ms, for up to 2.4 s; only then does it show `KeyboardDidntOpen`. Checked on the devkit: the keyboard opened again 0, 200, 400 and 800 ms after closing, and with a keyboard kept open the message showed and the dashboard went on.
- **Severity:** High
- **Who it affects:** Anyone who presses A on a text setting just after closing the Guide or the sign-in screen. Text settings include FTP user and password, System settings text, Rename, Theme editor > Save as, and plugin text settings.
- **What happens:**
  - `Guide.ShowKeyboardAsync` throws `GuideAlreadyVisibleException` synchronously when XAM refuses with `ERROR_ACCESS_DENIED`, which it does for 0.3-0.4 s after a dialog closes.
  - `BasicSettings.Ask` has no try/catch. Its `IsFaulted` branch, which shows `KeyboardDidntOpen`, can't see a synchronous throw.
  - The exception travels up `TileGrid.ItemInvoked` and `pad.Update` and out of `XboxApp.Run` ([3.1](#beh-crash)).
  - `padHeld` clears as soon as the buttons are released, which is still inside XAM's refusal window.
  - The ADK's own `OnScreenKeyboard` (Y on Search) catches this case. Inferred from the code; not reproduced on hardware.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Modules/BasicSettings.cs:142-168.
  - Avalonia: src/Silverdash360/Modules/BasicSettings.cs:153-171; ADK:library/Adk360.Platform/Guide.cs:17-19, 195-207, 283-290, 319-331; ADK:library/Adk360.Controls/TileGrid.cs:1866-1870; ADK:library/Adk360.Platform/XboxApp.cs:268-275. Callers: src/Silverdash360/Modules/SettingsModule.cs:39-46, src/Silverdash360/Lists/SettingsMenu.cs:94-99, src/Silverdash360/Pages/WelcomePage.axaml.cs:41, src/Silverdash360/Pages/SystemSettingsPage.axaml.cs:525-527, src/Silverdash360/Pages/ThemeEditorPage.axaml.cs:312, src/Silverdash360/Pages/TitlePage.axaml.cs:363, src/Silverdash360/Plugins/PluginsPage.cs:211; the ADK's guarded version is ADK:library/Adk360.Controls/OnScreenKeyboard.cs:104-117.
- **Suggested fix:**
  - Wrap the call in `Ask` in a try/catch and show `Settings.KeyboardDidntOpen`. Retry once after about 500 ms on `GuideAlreadyVisibleException`.
  - Add a console test: close the Guide and press A on the FTP user name at once.

<a id="beh-chord"></a>
**3.3 Holding Back and Start together for one second quits the dashboard (the ADK's default exit chord is left on)**

- **Status:** Fixed (2026-12-13): `Main` sets `XboxApp.ExitOnBackAndStart = false`. In the ADK the chord no longer counts while XAM has the controller (checked by a PC test of the per-controller input).
- **Severity:** Medium
- **Who it affects:** Users who run Silverdash as their dashboard.
- **What happens:**
  - `XboxApp.ExitOnBackAndStart` is true by default, and Silverdash never turns it off.
  - On the shelves, Back opens shelf options and Start opens details, so the press first triggers those actions and then quits.
  - The chord is checked outside the `padHeld` check. XAM withholds the controller while the Guide shows, but inside XAM's keyboard, Back and Start are editing keys.
  - 0.5.0 had no such chord. A deliberate one-second hold is needed, so exiting by accident is uncommon.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Modules/LibraryModule.cs:174-178.
  - Avalonia: ADK:library/Adk360.Platform/XboxApp.cs:11-14, 81, 276-285; src/Silverdash360/Program.cs:38-46; src/Silverdash360/Modules/LibraryModule.cs:140-155; src/Silverdash360/Modules/HomeModule.cs:89-91.
- **Suggested fix:** Set `XboxApp.ExitOnBackAndStart = false` in `Program.Main`. In the ADK, skip the chord while `padHeld` is set.

<a id="beh-deadzones"></a>
**3.4 Stick and trigger dead zones are XInput's raw values instead of the runtime's radial cut with rescaling, so sticks act at much smaller deflections**

- **Status:** Partly checked on the devkit (2026-12-17: an emulated stick does nothing at 14000 and moves one step at 26000; the rescaling and the trigger cut were not shown) (ADK 8f6cd45): sticks have the Silverlight runtime's radial cut at 15000 with what's left rescaled, and triggers its cut at 30.
- **Severity:** Medium
- **Who it affects:** Everyone, and especially owners of worn controllers with stick drift.
- **What happens:**
  - The Silverlight runtime cut the sticks at a radial 15000/32767 and rescaled what was left. The ADK cuts at 7849/32767 (left) and 8689/32767 (right) and passes the raw value. Silverdash kept the same thresholds.
  - Physical deflection needed, as a share of the stick's travel:

    | Action | 0.5.0 | Avalonia |
    |---|---|---|
    | Move a tile | about 76% | 55% (lets go below 30%) |
    | Scroll a description (right stick) | about 59% | about 26.5% |
    | Page with a trigger | about 56% | 50% |

  - Drift past about 27% now scrolls descriptions. The runtime figures come from reverse engineering, at medium-high confidence.
- **Evidence:**
  - Silverlight: Silverlight input RE notes (report.md:27-29); v0.5.0:src/Silverdash360/Controls/TileGrid.cs:68-71, 778-793; v0.5.0:src/Silverdash360/Controls/ScrollingText.cs:24, 100-102.
  - Avalonia: ADK:library/Adk360.Platform/GamePad.cs:232-233, 344-353; ADK:library/Adk360.Controls/TileGrid.cs:379-385, 1886-1908; src/Silverdash360/Controls/ScrollingText.cs:24, 100-102; src/Silverdash360/Pages/TitlePage.axaml.cs:62-69.
- **Suggested fix:** Use a radial 15000 cut with rescaling in `GamePadInput`, or raise the thresholds to their physical equivalents. Tune on a console with a worn controller.

<a id="beh-repeat"></a>
**3.5 Held D-pad, stick and trigger scroll at different speeds, and a new quick-scroll mode hides the selection**

- **Severity:** Medium
- **Who it affects:** Everyone.
- **What happens:**
  - Held D-pad:
    - 0.5.0 moved one line per runtime repeat: the first at 375 ms, then every 30 ms, up to about 31 lines/s.
    - `TileGrid` now glides at 16.7 tiles/s on shelves and 8.3 rows/s in lists, divided by the number of lines. After 1000 ms (shelves) or 500 ms (lists) it ramps up to 40 tiles/s over 1500 ms.
    - Lists start about 4x slower and catch up after about 1.6 s.
  - Held stick: 0.5.0 gave about 12-14 lines/s. The stick now uses the same glide.
  - Quick scroll is new and on by default: past 8 lines/s, the selection becomes a frame and the tiles move under it.
  - Triggers: 0.5.0 paged at 450 ms, then every 180 ms. They now page at 375 ms, then every 150-202 ms depending on the pull.
  - The hub keeps its 400 ms edge cooldown, and it refuses held moves at a section edge, which is an improvement.
- **Evidence:**
  - Silverlight: Silverlight input RE notes (report.md:19-22); v0.5.0:src/Silverdash360/Controls/TileGrid.cs:69-73, 156-188, 739-817; v0.5.0:src/Silverdash360/Pages/HubPage.xaml.cs:375-397.
  - Avalonia: ADK:library/Adk360.Platform/GamePad.cs:233, 241; ADK:library/Adk360.Controls/TileGrid.cs:62, 380-382, 521-578, 625-663, 726, 739-746, 1808-1955; ADK:library/Adk360.Controls/Hub.cs:166, 433-441.
- **Suggested fix:**
  - Decide whether to match 0.5.0; a list speed of about 1.0 with no delayed ramp would.
  - Let users turn quick scroll off.
  - Measure both builds side by side, and note the change in the release notes.

<a id="beh-displaymode"></a>
**3.6 A saved display mode is forced at every start without checking that the TV can show it**

- **Status:** Partly fixed (b5a8fd7): troubleshooting.md says how to recover. The mode is still forced without checking the TV, and there is no recovery button or file.
- **Severity:** Medium
- **Who it affects:** HDMI users who saved a 50 Hz, 576p or timing mode, then changed the TV or set the resolution in another dashboard.
- **What happens:**
  - New in this release: modes the console settings can't express are saved in `Data\display-mode.txt`. `Program.Main` re-applies them before anything is drawn, with `VdSetDisplayModeOverride` and `VdSetDisplayMode`.
  - `Restore` drops the saved mode only when the cable type changes or the kernel has no timing for it.
  - Moving to a display that can't take the mode on the same cable type gives no picture at every Silverdash start, and the 10-second trial does not run again.
  - Silverdash also overrides a resolution chosen later in another dashboard.
  - The only ways out are deleting the file over FTP or the debug server's `display.clear`. Only docs/development.md:172 mentions them.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/ConsoleSettings.cs:1048-1060, 1091-1169 (trial only, no saved mode).
  - Avalonia: src/Silverdash360/Program.cs:41-42; src/Silverdash360/Services/DisplayModes.cs:8-46, 57-84, 91-128; src/Silverdash360/Services/ConsoleSettings.cs:1100-1214; src/Silverdash360/Shells/ShellFlows.cs:80-110; src/Silverdash360/Debugging/DisplayCommands.cs:40-43.
- **Suggested fix:**
  - Save the display's EDID or identity with the mode, and drop the mode when either the display or the XConfig settings change.
  - Add a recovery: a button held at start, or a `display-reset` file like `shell-hub`.
  - Document the recovery in troubleshooting.md.

<a id="beh-launchfail"></a>
**3.7 About 1 launch in 25 on the devkit did not come up, and no error was kept**

*Status, 2026-12-21: partly.* 60 of 60 starts in a row came up on the devkit, in 2.5 to 2.7 s, so it wasn't seen again; at 1 in 25, 60 clean starts would still happen about 9% of the time. On the retail kernel every power-on came up too. The restarts that hung there are in [3.13](#beh-exit-retail).

- **Severity:** Medium
- **Who it affects:** Possibly everyone; the cause is not known.
- **What happens:**
  - 2 of about 50 devkit launches failed, with no log kept and no follow-up. It is unclear whether the app or the test scripts were at fault.
  - Neither build has a watchdog. 0.5.0's 10 s splash cap would not have helped with a hang.
- **Evidence:** AVALONIA.md:375-377; src/Silverdash360/Program.cs:160-178; v0.5.0:src/Silverdash360/App.xaml.cs:135-203.
- **Suggested fix:**
  - Reproduce with repeated cold launches on the devkit and retail.
  - Keep the previous log ([2.2](#lack-log)).
  - Write a start marker that the next start checks, and offer a safe start with plugins off and the plain hub.

<a id="beh-debugserver"></a>
**3.8 The debug server: the saved "on" setting is ignored at boot, a file now turns it on for good, and it has new commands that change state**

- **Status:** Fixed (2026-12-13): the setting is applied after settings load (with [1.1](#up-ftp)), so a server turned on in Settings is on after a restart (checked in xenia, without the file). The `debug-server` file now turns it on for that run only (`DebugServer.OnThisRun`) and no longer saves the setting; turning it off in Settings clears that. The Settings detail already says it takes no password. The new commands are unchanged.
- **Severity:** Low
- **Who it affects:** Users and helpers diagnosing retail problems, and LAN security.
- **What happens:**
  - `DebugServer.Apply` runs right after `Settings.Load`, but `Settings.Load` reads in the background, so `Apply` sees the release default (off). A server turned on in Settings is off after every restart. 0.5.0 applied the setting in `Settings.Loaded`.
  - A `debug-server` file beside `default.xex` turns the server on and saves the setting.
  - New commands include `store.install` and `store.uninstall`, `display.set`, `net.receive` (writes any path) and `net.download`.
  - The server still has no password, as in 0.5.0, which already had `ftp.start`, `app.launch` and `update.install`. The added exposure is small.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:124-131; v0.5.0:src/Silverdash360/Debugging/DebugServer.cs:15-38; v0.5.0:src/Silverdash360/Debugging/AppCommands.cs:36, 55-56.
  - Avalonia: src/Silverdash360/Program.cs:180-187; src/Silverdash360/Services/Settings.cs:33-62, 105-115; src/Silverdash360/Debugging/DebugServer.cs:34-39, 65-70, 100-108; src/Silverdash360/Debugging/NetCommands.cs:31-41, 199-237; src/Silverdash360/Debugging/StoreCommands.cs:29-38; src/Silverdash360/Debugging/DisplayCommands.cs:33-43.
- **Suggested fix:**
  - Call `DebugServer.Apply` from `Settings.Loaded`, together with the FTP fix ([1.1](#up-ftp)).
  - Make the file switch apply to that run only.
  - Warn in Settings that the server accepts commands from the network with no password.

<a id="beh-clocksync"></a>
**3.9 Clock sync is new and on by default: it tries once, accepts an unauthenticated reply, and the bridge lacks it**

- **Severity:** Low
- **Who it affects:** Consoles with a flat clock battery.
- **What happens:**
  - When the clock is older than the build date and Xbox Live didn't set it, Silverdash asks time.windows.com over SNTP and sets the system time. It does this once, when settings load, with 3 tries. The DNS lookup is outside the retry loop.
  - On wireless consoles the link may not be up yet. The failure is silent, every certificate then looks not yet valid, and the store shows a cryptic OpenSSL error.
  - A clock that is wrong but later than the build date is never corrected.
  - Replies are accepted from any source with no originate-timestamp check, though the time must still be later than the build date.
  - It was tested on the devkit only.
  - The bridge has no clock sync, so a console whose clock reset may fail the bridge's HTTPS step. Whether https360 checks certificate dates is not verified.
- **Evidence:**
  - Silverlight: none in v0.5.0 or the bridge.
  - Avalonia: src/Silverdash360/Services/TimeSync.cs:29-33, 42-60, 89-147; src/Silverdash360/Native/XConfig.cs:60-62, 290-325; src/Silverdash360/Program.cs:179; src/Silverdash360/Modules/BasicSettings.cs:50-54; AVALONIA.md:432-441.
- **Suggested fix:**
  - Retry when the network comes up, or after a certificate-validity error, and show "the clock is wrong".
  - Check the reply's source address and originate timestamp.
  - Test on RGH.

<a id="beh-keyboard-user"></a>
**3.10 XAM's keyboard goes to the first signed-in profile's controller, while Silverdash reads only slot 1**

- **Status:** Code done (2026-12-16), not tested with the hardware: needs two controllers (ADK 46f0d86): the console's keyboard and dialogs go to the controller that pressed last.
- **Severity:** Low
- **Who it affects:** Users with a profile signed in on slot 2-4 and nobody on slot 1.
- **What happens:**
  - 0.5.0 opened keyboards with `PlayerIndex.One`.
  - `ShowKeyboardAsync` defaults to `userIndex -1`, the first signed-in user. The keyboard then answers that controller (and its chatpad) while navigation reads slot 1 ([2.3](#lack-pads)).
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Modules/BasicSettings.cs:161; v0.5.0:src/Silverdash360/Controls/OnScreenKeyboard.cs:104.
  - Avalonia: src/Silverdash360/Modules/BasicSettings.cs:157; ADK:library/Adk360.Platform/Guide.cs:189-207, 255-265; ADK:library/Adk360.Controls/OnScreenKeyboard.cs:111; plugins/weather/MainView.axaml.cs:125.
- **Suggested fix:** Pass `userIndex: 0` until input is read per controller.

<a id="beh-input-edge"></a>
**3.11 Input edge cases: holds that continue after a disconnect or the Guide opening, the Guide button reaching the app, and one controller read per frame**

- **Status:** Code done (2026-12-16), not tested with the hardware: short presses checked with an emulated pad; unplugging needs a real one (ADK 8f6cd45, 46f0d86): the controllers are read on a thread every 8 ms with presses kept between frames. Everything is let go when a controller goes or the Guide opens, stays held back until it's all at rest after it closes, and the Guide button raises nothing.
- **Severity:** Low
- **Who it affects:** Edge cases.
- **What happens:**
  - While a controller is disconnected, or the Guide or a dialog is up, no release events are raised. Trigger paging keeps going to the end of the list, the player's stick scrub keeps moving and commits far away when input returns, and description scrolling continues.
  - `padHeld` clears on buttons only, so a stick or trigger still held after the Guide closes passes straight through.
  - The Guide bit (0x0400) maps to `GamePadButton.BigButton`, and the frames before `XN_SYS_UI` arrives are delivered. The player shows its controls on a Guide press, if `XamInputGetState` reports that bit, which is unverified. Silverlight never delivered the Guide button.
  - The controller is read once per frame on the UI thread. Silverlight used a 16 ms thread with a snapshot ring, so quick taps can now be lost in slow frames.
  - 0.5.0 had no stick scrub.
- **Evidence:**
  - Silverlight: Silverlight input RE notes (report.md:7-11); Silverlight SDK docs input-and-focus.md:9, 14.
  - Avalonia: ADK:library/Adk360.Platform/XboxApp.cs:258-285; ADK:library/Adk360.Platform/GamePad.cs:61-63, 220-222, 252, 279-305, 325-366; ADK:library/Adk360.Controls/TileGrid.cs:521-534; src/Silverdash360/Pages/PlayerPage.axaml.cs:85-125, 230, 248-255, 575-583; src/Silverdash360/Controls/ScrollingText.cs:100-112.
- **Suggested fix:**
  - When a read fails or `padHeld` turns on, send one zeroed state.
  - Require the sticks and triggers to be at rest before `padHeld` clears.
  - Mask out the Guide bit.
  - Poll on a small thread every 8-16 ms and latch presses between frames.
  - In `PlayerPage`, skip the stick scrub while `Guide.IsVisible`.

<a id="beh-guide-frames"></a>
**3.12 While the Guide is open, the dashboard keeps animating, reading the library and playing video, and presents every frame**

- **Status:** Partly checked on the devkit (2026-12-17: the Guide pauses the video and it goes on after; the animations were not looked at) (ADK 46f0d86, 0df1db7): animations stand still while the Guide or a dialog is open, and a video pauses and goes on after. Music goes on.
- **Severity:** Low
- **Who it affects:** Everyone; the cost is not measured.
- **What happens:**
  - XAM draws only into frames the title presents, so the ADK presents every vblank while the Guide is open, and for 8 s after any XAM notification. The listener takes every area, so friend and presence notifications keep resetting that window.
  - Silverdash has no Guide awareness. Hub animations, library reads, store downloads and video all continue. What 0.5.0's runtime did is not known.
  - ADK:docs/console-runs.md:246-251 still calls the toast issue open, though it was later fixed.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:85-96.
  - Avalonia: ADK:library/Adk360.Platform/XboxApp.cs:228-240, 262-269, 304-310; ADK:library/Adk360.Platform/Guide.cs:122-131, 219-222, 236, 245; src/Silverdash360/Pages/PlayerPage.axaml.cs:230, 575-605.
- **Suggested fix:**
  - Pause the player and idle work while `Guide.IsSystemUiOpen`.
  - Restart the 8 s window only for notifications that show toasts.
  - Measure frame times on the devkit with the Guide open.

<a id="beh-exit-retail"></a>
**3.13 Leaving the dashboard on retail: one ADK app hung the console on its way back, exiting with the Guide open hangs, and Xbox Home has no recorded test**

*Status, 2026-12-21: partly.* On an RGH console with the retail kernel and DashLaunch, with this build as the default item:

- `ui.exit` came back to the dashboard 4 of 4 times, and leaving while a video played, by `ui.exit` or by starting itself, 3 of 3.
- **One restart hung with the stealth plugin Proto 2.4.7 loaded** (DashLaunch `plugin1`). The kernel never loaded the next program; turning the console off and on recovered it. 30 other restarts with the plugin didn't hang, 8 of them the first after power-on; one more was given up on after 38 s, when some that worked took as long.
- **The Silverlight builds hang nearly always there:** started by DashLaunch at power-on, with Proto loaded, their first start of another title hung 6 of 6 times: three upgrade steps (0.5.0 to 0.5.1 twice, 0.5.1 to this build once) and three plain restarts of 0.5.0. Without Proto the same start worked 3 of 3 times. Started from another title rather than at power-on, the whole upgrade ran through with Proto loaded. Another plugin, UsbdSecPatch, was loaded in both cases. Other stealth plugins weren't tried.
- **It didn't hang again that evening, but it follows Proto's login.** The same console, by then with another NAND image and with Proto reading its keyvault from the disk, restarted 0.5.0 first thing after power-on 41 times. In the 5 where Proto finished logging in before the dashboard's program had loaded, all 5 went wrong: three took 11.5 to 12.3 s, one 20 s, and in one the whole console rebooted. In the 32 where the program loaded first, all took 4 to 5 s; so did 4 whose order wasn't recorded. A screen turned off, a USB stick, the time waited before the restart and the saved library list made no visible difference. Login can't be the whole story: in one of the morning's hangs the program had loaded first.
- **The morning's NAND image didn't bring the hang back:** flashed again that night, 11 of 11 first restarts of 0.5.0 came back, two of them slowly (11.6 s). Proto still read its keyvault from the disk, which it hadn't in the morning. Set aside unless it is seen again.
- **This build looked safer there:** in 25 power-ons Proto's login never came before its program had loaded, so what a restart does after that is not tested.
- An upgrade stopped this way isn't damaged: the new files are all in place, and it went on by itself after the console was turned off and on, both times. docs/updating.md says to do that.
- Not tested: Xbox Home, and leaving with the Guide open.

- **Severity:** Low
- **Who it affects:** Retail RGH and JTAG users.
- **What happens:**
  - One retail run exited cleanly (status 0) after being launched from Silverdash, then hung on the way back to the dashboard. This was not investigated. A second retail ADK run, PluginCheck, returned fine.
  - xsdk documents that a title which ends itself while the Guide is open hangs the console. The Avalonia build has more ways to end itself than 0.5.0:
    - an unhandled exception
    - a render failure
    - a plugin's compile-and-restart
    - the debug server's `ui.exit`
  - 0.5.0 also relaunched itself, through `XamLoaderLaunchTitleEx`.
  - No test is recorded of Xbox Home or Return to dashboard with Silverdash as the dashboard, including during video playback. The cold start is about 4.1-4.3 s.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/SystemService.cs:63-73, 90-107; v0.5.0:src/Silverdash360/Pages/LanguagePage.xaml.cs:101-115.
  - Avalonia: ADK:docs/aot.md:245-248, 296-303; ADK:docs/media.md:120-124; ADK:library/Adk360.Platform/XboxApp.cs:222-226, 277-285, 296-299, 330-334; src/Silverdash360/Shells/PluginImages.cs:60-64; src/Silverdash360/Debugging/UiCommands.cs:90-91; xsdk:docs/HARDWARE.md:3083-3094; xsdk:src/exit.c:52-63.
- **Suggested fix:**
  - On RGH, with Silverdash as the DashLaunch default and without it, test each exit path, plus Xbox Home from the hub, from video playback and during a store download.
  - Before `Run` returns or the host relaunches, wait while the system UI is open.
  - Postpone `CompileAndRestart` while the Guide is visible.

<a id="beh-launch-untested"></a>
**3.14 Launching content packages, and Return to the Xbox Dashboard, have no recorded run on this build**

*Status, 2026-12-21: partly.* On an RGH console with the retail kernel and DashLaunch, from a title's page:

| Started | Seen |
|---|---|
| Two arcade games | Their 12 achievements in the profile after, which only the running game writes. One had no record in it before |
| An app (YouTube) | A record in the profile after, none before |
| Games on Demand (Halo Waypoint) | The dashboard left; a record in the profile after, but whether there was one before wasn't checked |
| An original Xbox game | At the head of the recently played titles after |
| The Xbox Dashboard | It wrote its own cache files, and Silverdash360 wasn't started again as the default item |
| A homebrew folder XEX that returns by itself | Back on the dashboard |

One arcade game was started with the Proto plugin loaded, the rest of the packages and the Xbox Dashboard without it. Nobody watched the screen. Not tried: discs, a demo, an XNA game, a QuickBoot shortcut.

- **Severity:** Low
- **Who it affects:** Everyone who launches games.
- **What happens:**
  - The launch code is unchanged from 0.5.0. Folder XEX launches through `XamLoaderLaunchTitleEx` run on every deploy (`app.launch`).
  - Package launches and the `XSYSLAUNCH` exit have never been run under the Avalonia host. Nothing has been tried on retail with DashLaunch.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/SystemService.cs.
  - Avalonia: src/Silverdash360/Services/SystemService.cs:22-112; src/Silverdash360/Debugging/AppCommands.cs:36, 219-261; AVALONIA.md:146-148.
- **Suggested fix:** Run a launch matrix on retail RGH and the devkit:
  - a disc-installed game, Games on Demand, XBLA, a demo, an Indie or XNA game, an original Xbox game
  - a homebrew XEX, a QuickBoot shortcut
  - Play disc, and Return to dashboard
  - returning to Silverdash afterwards

  Record the results in AVALONIA.md.

<a id="beh-navigation"></a>
**3.15 Navigation changes: a new Store section shifts the section positions, and shelf options open a menu for choices with more than two values**

- **Severity:** Low
- **Who it affects:** Users who navigate by counting presses.
- **What happens:**
  - Store (Order 32) sits between Apps and Media, so RB counts land on different sections.
  - Wallpapers for Media, Me and Settings are mapped by ID and don't shift. Only Store falls back to its index.
  - On the shelf options page, settings with more than two choices (sort, storage, kind) open `ChoicePage` instead of stepping. Source filters per plugin and collection were added.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Modules/DashboardModule.cs:112-123; v0.5.0:src/Silverdash360/Pages/ShelfOptionsPage.xaml.cs:42.
  - Avalonia: src/Silverdash360/Modules/StoreModule.cs:25-71; src/Silverdash360/Modules/DashboardModule.cs:118-139; src/Silverdash360/Services/ThemeService.cs:603-626; src/Silverdash360/Pages/ShelfOptionsPage.axaml.cs:45, 112-120; src/Silverdash360/Modules/ShelfOptions.cs:118-205.
- **Suggested fix:**
  - Note both in the release notes.
  - Map a wallpaper slot for `store`.
  - Consider a setting to hide the Store section.

<a id="beh-xenia-system"></a>
**3.16 System settings crash in the xenia emulator, which ends the app**

- **Severity:** Low
- **Who it affects:** Emulator testers, and anyone working on docs or screenshots.
- **What happens:**
  - This is a known issue. xenia cannot read the console settings (XAM ordinal 638 is missing), and an unhandled exception now closes Silverdash ([3.1](#beh-crash)).
  - The display code adds `VdSetDisplayMode` and `VdQueryVideoMode` calls. The start-up restore is guarded, and new modes go through a trial.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Pages/SystemSettingsPage.xaml.cs.
  - Avalonia: src/Silverdash360/Pages/SystemSettingsPage.axaml.cs:199-210, 296-306; src/Silverdash360/Services/ConsoleSettings.cs:1208-1214; src/Silverdash360/Services/DisplayModes.cs:91-128; AVALONIA.md:187-189.
- **Suggested fix:** Guard the failing call so the page opens with that setting marked unavailable, and keep System settings in the hardware test suite.

---

## 4. Risks in new features

<a id="risk-retire"></a>
**4.1 The start-up tidy-up moves plugin and shell DLL copies into `bak` at every start, so their native images are lost, causing a recompile and restart or a fall-back to the JIT (inferred)**

- **Status:** Fixed (2026-12-13): seen on the devkit first, where it made a loop: each start moved the Starfall plugin copy into `bak`, so it was copied, compiled and restarted again. `RetireUnlisted` now spares DLLs that have a native image or a tried compile in `aot\`, or a line in `aot\images.txt`.
- **Severity:** High
- **Who it affects:** Users of store plugins and of the Blades shell, and plugin authors.
- **What happens:**
  - `PluginImages.Load` copies each plugin or shell to `<id>.dll` beside `default.xex`, so the compiler and the runtime can find it.
  - `UpdateService.CleanUp` runs at every start on the thread pool, before plugins load. It ends with `RetireUnlisted`, which moves every top-level DLL not named in `files.txt` or `ni.txt` into `bak`. Plugin copies are in neither list: their images are listed in `aot\images.txt`, which `RetireUnlisted` does not read.
  - At the next start, `Refresh` copies the plugin again (`copied=true`), which skips `NativeImages.Load`. The `.tried` file was deleted after the last successful load, so `CompileAndRestart` runs. The likely result is an extra compile and restart every other boot, per plugin. If the stamp happens to match, the plugin stays on the JIT for good.
  - `RetireUnlisted` (commit 83f359e, 2026-12-13) is newer than the Blades measurements (2026-12-10). The outcome also depends on whether a rename succeeds while Mono has the file open.
  - A wrong or truncated `files.txt` in a release would move live assemblies away, and there is no test.
- **Evidence:** src/Silverdash360/Shells/PluginImages.cs:27-66, 80-92; src/Silverdash360/Services/UpdateService.cs:409-433, 460-491; src/Silverdash360/Program.cs:100, 106-111; src/Silverdash360/Plugins/PluginRegistry.cs:262; src/Silverdash360/Shells/IDashboardShell.cs:195-202; ADK:library/Adk360.NativeImages/NativeImages.cs:161-168, 205-216; ADK:msbuild/Adk360.Build/Program.cs:263-276; AVALONIA.md:476-486, 535-538.
- **Suggested fix:**
  - Have `RetireUnlisted` skip the assembly names of discovered plugins and shells, and anything in `aot\images.txt`. Better still, retire only names that the previous build's `files.txt` listed, or known Silverlight runtime names.
  - Run `CleanUp` before `LoadAssemblies`.
  - Test Blades plus one plugin over three cold starts.

<a id="risk-uninstall"></a>
**4.2 The store removes an installed app the index no longer lists with one press of A, deleting its whole folder and saves without asking**

- **Status:** Fixed (2026-12-14), not yet run on a console: `InstalledRow` now goes through `ConfirmUninstall`, as listed apps do. The confirming choice now says "Deletes {folder}, with any saves and settings in it" (new key `Store.RemoveDeletes`, English only until the strings are translated). Builds clean. xenia can't show it: its hard drive has no Apps folder, and the store finds no home folder there, so it lists no plugins.
- **Severity:** High
- **Who it affects:** Store users whose app was delisted or blocklisted.
- **What happens:**
  - In Store > Installed, apps the loaded index no longer lists (labelled "No longer in the store") use `InstalledRow`. Its `Run` calls `Store.Uninstall` directly.
  - For apps and games, `Uninstall` runs `DeleteTree` on the folder, including emulator saves and settings, which docs/store.md says are kept.
  - Listed apps go through `ConfirmUninstall`, and docs/store.md:34 says uninstalling happens "after asking".
  - Corrected on re-check: the Installed list is reachable only after an index (live or the offline copy) has loaded.
- **Evidence:** src/Silverdash360/Lists/StorePages.cs:34-44, 85, 160-169, 240-251, 406-411, 675-697; src/Silverdash360/Services/Store/StoreInstaller.cs:453-486; src/Silverdash360/Strings/Strings.resx:3510-3511; docs/store.md:34.
- **Suggested fix:** Route `InstalledRow` through a page or `ConfirmUninstall`, and say in the confirmation that saves in the folder are deleted.

<a id="risk-plugin-callbacks"></a>
**4.3 Some plugin callbacks run on the UI thread without a guard, so a throw ends the dashboard, although PLUGINS.md says every call is wrapped**

- **Status:** Partly checked on the devkit (2026-12-17: a plugin that throws when started fails alone; one that throws later was not tried) (272919c): everything a plugin supplies is called in a guard, which says "<plugin> failed" at the bottom of the screen.
- **Severity:** Medium
- **Who it affects:** Plugin users, and plugin authors.
- **What happens:** Three plugin callbacks are called with no try/catch: a plugin's main settings entry (`entry.Run()` in `SettingsModule`), a media source's `Open` used as a menu entry's `Run`, and the Action setting in `PluginsPage`. An exception in any of them ends the app ([3.1](#beh-crash)). Plugins run in-process, so a throw on a plugin's own thread also ends the process.
- **Evidence:** src/Silverdash360/Modules/SettingsModule.cs:44; src/Silverdash360/Modules/MediaModule.cs:58; src/Silverdash360/Lists/MediaMenu.cs:102-126; src/Silverdash360/Plugins/PluginsPage.cs:129-139, 220-230; src/Silverdash360/Plugins/PluginRegistry.cs:555-575; PLUGINS.md:328.
- **Suggested fix:** Wrap every delegate a plugin supplies in the guard that `PluginPage.Run` uses, for example when `PluginRegistry` registers it.

<a id="risk-plugin-stale"></a>
**4.4 A plugin's native image goes out of date at every Silverdash update and silently runs on the JIT from then on**

- **Status:** Fixed (2026-12-17), checked on the devkit (272919c, ADK 9371c26): an image is tied to the app and framework it was compiled against, so a new Silverdash compiles the plugins again.
- **Severity:** Medium
- **Who it affects:** Every plugin user, after their first app update.
- **What happens:**
  - Plugins are compiled against `Silverdash360.dll`, and every build changes its MVID. Mono then marks the plugin's image out of date and sends its methods to the JIT.
  - `NativeImages.Load` checks only the plugin's own SHA-1 and that the DLL loads, so it reports success and never recompiles.
  - `UpdateService` clears no plugin images. 0.5.0 dropped stale images at update time.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/UpdateService.cs:495-515.
  - Avalonia: plugins/Plugin.targets:23; runtime:src/mono/mono/mini/aot-runtime.c:324-345; ADK:library/Adk360.NativeImages/NativeImages.cs:9-12, 117-153; ADK:docs/aot.md:287-291; src/Silverdash360/Shells/PluginImages.cs:41-48; src/Silverdash360/Services/UpdateService.cs:52-57.
- **Suggested fix:** Store a key for the framework (the MVIDs of `Silverdash360.dll` and CoreLib, or the hash of `ni.txt`) in `<id>.hash` and recompile when it differs. Or clear the plugin images after an update.

<a id="risk-plugin-compile"></a>
**4.5 Each new plugin or shell costs two extra title starts behind an English "Compiling, please wait" screen, with no warning and nothing in the user docs**

- **Status:** Fixed (2026-12-16), checked on the devkit with two plugins and a style (272919c, ADK 9371c26, runtime c5e676d): one restart compiles every new plugin and style, with a screen that names them in the language shown.
- **Severity:** Medium
- **Who it affects:** Plugin and shell users.
- **What happens:**
  - Silverdash's own 20 images ship pre-built, so the app itself never compiles on the console.
  - For each plugin that has no image, the dashboard restarts into a compile run and shows the host's hard-coded English text, in an ASCII bitmap font, for at least 2 s. It then starts again.
  - One plugin means three title starts: about 25 s in the ADK's PluginCheck test on retail. N new plugins mean N cycles.
  - Silverdash gives no warning beforehand. docs/store.md says only "Restart Silverdash", and AVALONIA.md:266 still says plugins run on the JIT.
  - Whether XAM toasts show over the compile screen was never checked on a console.
- **Evidence:** src/Silverdash360/Program.cs:106-108; src/Silverdash360/Plugins/PluginRegistry.cs:262; src/Silverdash360/Shells/PluginImages.cs:1-9, 58-64; ADK:library/Adk360.NativeImages/NativeImages.cs:90-115; runtime:src/mono/xsdk/tests/host.c:531-549, 622-631, 807-818, 838-848; ADK:docs/aot.md:266-301; PLUGINS.md:319-324; docs/store.md:20.
- **Suggested fix:**
  - Show a translated in-app notice before restarting.
  - Compile all pending plugins in one run.
  - Have the host read its message from a file the app writes.
  - Document the restart in store.md and settings.md, and fix AVALONIA.md:266.

<a id="risk-plugin-name"></a>
**4.6 A plugin named like a package DLL that isn't loaded yet overwrites that DLL beside `default.xex`**

*Status, 2026-12-21: fixed.* The package's own list of files (`files.txt`, `ni.txt`) now counts as taken, for plugins and shells, when they load, when the store installs them and when their images are written, and removing a plugin never deletes a package DLL. The store's `reserved.json` lists the ones its prefixes missed. `package_dll_kept` in the plugins suite installs a plugin that claims `SharpCompress` and checks that it's refused and the DLL untouched.

- **Severity:** Medium
- **Who it affects:** Users who install a plugin, by hand or from a catalogue, whose assembly name clashes with a package DLL.
- **What happens:**
  - "Taken" names are only assemblies already loaded, other plugins' names and shell IDs. `PluginImages.Refresh` then copies over the file with `overwrite: true`.
  - Package DLLs such as `SharpCompress.dll`, `MicroCom.Runtime.dll`, `adkmedia.dll` and many `System.*` assemblies can be replaced, which breaks the store, the updater or the player.
  - The store reserves only a few prefixes, and its reserved.json is empty. Shells get no name check at all.
- **Evidence:** src/Silverdash360/Plugins/PluginRegistry.cs:242, 253-262; src/Silverdash360/Shells/PluginImages.cs:28, 90; src/Silverdash360/Shells/IDashboardShell.cs:193-202; Silverdash360-Store FORMAT.md:109-112.
- **Suggested fix:**
  - Treat every file in `files.txt` and `ni.txt`, and every existing DLL, as taken.
  - Never overwrite a file the package owns.
  - Reserve the package's other DLL names in the store.

<a id="risk-store-compat"></a>
**4.7 The store ignores `minSilverdash` and the plugin API version, and accepts only index schema 1**

- **Status:** Fixed (2026-12-17), checked on the devkit (69292c0): the store reads schemas from 1 up, keeps to entries whose `api` and `minSilverdash` fit this Silverdash, and checks a plugin package's before it replaces anything.
- **Severity:** Medium
- **Who it affects:** Store users after future updates of Silverdash or the store.
- **What happens:**
  - `CheckPlugin` checks only the ID and that `plugin.dll` exists. An incompatible plugin installs, may need a compile restart, and only then shows "Failed".
  - `api` must equal `ApiVersion` exactly, so any API bump turns off every plugin while the store keeps offering the old builds.
  - View plugins can throw `MissingMethodException` after an Avalonia or Adk360 change.
  - `StoreIndex.Parse` rejects any schema other than 1, so publishing schema 2 shows "Unavailable" on every released console.
- **Evidence:** src/Silverdash360/Services/Store/StoreInstaller.cs:859-869; src/Silverdash360/Plugins/PluginRegistry.cs:200-203, 272-275; src/Silverdash360/Plugins/PluginHost.cs:25; src/Silverdash360/Services/Store/StoreIndex.cs:228-234; src/Silverdash360/Services/Store/StoreService.cs:143-168; PLUGINS.md:69, 143-144; Silverdash360-Store FORMAT.md:52, 155.
- **Suggested fix:**
  - Read `minSilverdash` and `api`, and hide incompatible entries.
  - Accept a range of API versions.
  - Accept schema 1 and later and ignore unknown fields, or keep publishing a schema-1 index alongside.

<a id="risk-store-timeout"></a>
**4.8 Store downloads have no read timeout and no cancel, so a stalled server leaves the store "busy" until Silverdash restarts**

- **Status:** Fixed (2026-12-16), checked on the devkit (69292c0): an install can be cancelled, stops when the server sends nothing for a minute, and checks the drive's free space and the download's size first. Leftovers in `_store` are cleared.
- **Severity:** Medium
- **Who it affects:** Store users on poor links.
- **What happens:**
  - Only the connect timeout (20 s) is set. `HttpClient.Timeout` is infinite, and `Copy` blocks in `Read`.
  - The store runs one job at a time, so every other install is refused with `Store.Busy`. Nothing in the UI cancels.
  - The size is checked only after the whole download, so an oversized response can fill the drive.
- **Evidence:** src/Silverdash360/Services/Store/StoreInstaller.cs:554-606; src/Silverdash360/Compat/Https.cs:102, 115-116, 172-176, 216-229; src/Silverdash360/Services/Store/StoreService.cs:267-306.
- **Suggested fix:**
  - Add an idle timeout and a Cancel row.
  - Stop as soon as the received bytes exceed the declared size.

<a id="risk-store-integrity"></a>
**4.9 Feed items and anything without a SHA-256 are installed with no integrity check, "attested" is display-only, and the index is unsigned**

- **Severity:** Medium
- **Who it affects:** Store users.
- **What happens:**
  - The size and hash are checked only when the index provides them. ConsoleMods feed items have neither, by design.
  - Redirects are followed with no https-only rule.
  - "Attested" is shown only when `via` is null, so nothing marks unchecked items.
  - Plugins from the store run in-process with full access and no signature.
  - The official store's pipeline does require https, a size and a SHA-256 for its own catalogue apps, so the main risk is a compromised index, a non-official index, or feed items.
- **Evidence:** src/Silverdash360/Services/Store/StoreIndex.cs:22, 34-38; src/Silverdash360/Services/Store/StoreInstaller.cs:554-603; src/Silverdash360/Lists/StorePages.cs:434-440; src/Silverdash360/Services/Store/StoreService.cs:29, 143-168; src/Silverdash360/Compat/Https.cs:150-160; PLUGINS.md:364; Silverdash360-Store FORMAT.md:171-176, 289-298; Silverdash360-Store store/catalogue.py:96-99.
- **Suggested fix:**
  - Mark and confirm unchecked items.
  - Refuse https-to-http redirects.
  - Consider signing index.json, at least for plugin entries.

<a id="risk-dlna-hang"></a>
**4.10 Media server streams go straight to FFmpeg with no read timeout or reconnect, so a stalled server can block all later playback**

- **Status:** Partly checked on the devkit (2026-12-17: opening from a server that never answers gives up after 15 s; a server that stalls in the middle of a video was not tried) (0df1db7, ADK): opening a video can be cancelled and gives up after 15 s.
- **Severity:** Medium
- **Who it affects:** Media server users, for example with a sleeping NAS or on Wi-Fi.
- **What happens:**
  - 0.5.0 relayed streams through its own server, with a timeout.
  - Now FFmpeg opens the server URL directly. Only `recv_buffer_size` is set: there is no `rw_timeout`, no `reconnect`, and no Silverdash User-Agent.
  - `adk_media_open` holds `players_lock` across `avformat_open_input`, and the interrupt checks only `quit`. A stalled open blocks forever, and every later open waits on the same lock until a restart.
  - A dropped connection is not retried.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/Media/Dlna.cs:173-176; v0.5.0:src/Silverdash360/Services/Media/LocalMediaServer.cs:284-328.
  - Avalonia: src/Silverdash360/Services/Media/Dlna.cs:179-183; src/Silverdash360/Services/Media/MediaService.cs:49-56; src/Silverdash360/Pages/PlayerPage.axaml.cs:462-519; ADK:native/media/adk_media.c:1767-1771, 1781-1832.
- **Suggested fix:**
  - Pass `rw_timeout`, `reconnect=1`, `reconnect_streamed=1` and the Silverdash User-Agent for http sources, or route them through `LocalMediaServer.Fetch`.
  - In the ADK, make a pending open cancellable and don't hold the lock across network I/O.

<a id="risk-recent-times"></a>
**4.11 The recent list mixes UTC plugin times with console-local profile times, and plugin titles appear in every profile's played list**

- **Status:** Fixed (2026-12-16), checked on the devkit (412a39a): local and UTC time come from .NET everywhere; Silverdash's own zone arithmetic is gone.
- **Severity:** Medium
- **Who it affects:** Users of plugins that add titles, in any time zone other than UTC.
- **What happens:**
  - On the console, .NET's local time zone is UTC. `MarkPlayed` (`ToLocalTime`) and `PluginRegistry` (`DateTime.Now`) give UTC, while profile times are console-local through `ConsoleSettings.ToLocal`. `Merge` compares profile times against UTC as if they were the same.
  - As a result:
    - Jump back in and the last-played sort are off by the zone offset.
    - Plugin titles show their dates in UTC.
    - In zones west of UTC, the de-duplication window misses, so an emulator's own entry shows beside the game it started.
  - `recent.txt` belongs to the console, so every profile (or nobody) sees plugin items in Me > played, with "0 of 0 achievements".
- **Evidence:** src/Silverdash360/Plugins/RecentStore.cs:1-4, 65, 78, 98-115, 143-145; src/Silverdash360/Plugins/PluginRegistry.cs:477-478, 500, 582; src/Silverdash360/Services/ProfileService.cs:160, 239; src/Silverdash360/Core/FileTimes.cs:36-41; src/Silverdash360/Services/ConsoleSettings.cs:995-998; src/Silverdash360/Modules/ShelfOptions.cs:237-238; src/Silverdash360/Services/Library.cs:523; src/Silverdash360/Lists/ProfileCard.cs:45-48; AVALONIA.md:437-439.
- **Suggested fix:**
  - Keep all times in one basis: use `ConsoleSettings.ToLocal` and `LocalNow` for plugin times, or convert profile times back to UTC.
  - Leave plugin titles out of `ProfileCard.Played`.
  - Test with a non-zero zone offset.

<a id="risk-store-storage"></a>
**4.12 Store storage: staging folders left by crashes are never cleaned, no install checks free space, and the icon cache is unbounded**

- **Status:** Partly checked on the devkit (2026-12-17: store suite, with a cancelled install; leftovers and the picture cap were not looked at) (69292c0): the size cap holds for downloads, store pictures are capped and only a small number kept, and a blocked read ends when it's cancelled.
- **Severity:** Low
- **Who it affects:** Store users.
- **What happens:**
  - A stage in `Apps\_store\<ticks>` left by a crash or power cut stays forever.
  - `Unpacked` is parsed but never used, so neither free space nor the unpacked size is checked.
  - `StorePages.Icons` keeps every icon (up to 1 MB each) for the session.
  - `AddArt` has no size cap and skips the offline rewrite.
- **Evidence:** src/Silverdash360/Services/Store/StoreInstaller.cs:271-275, 371-389, 872-905; src/Silverdash360/Services/Store/StoreIndex.cs:24, 40; src/Silverdash360/Services/UpdateService.cs:419-422; src/Silverdash360/Lists/StorePages.cs:25, 258-295.
- **Suggested fix:**
  - Clear `Apps\_store` at start when the store is idle.
  - Check free space against the package size plus `unpacked`.
  - Cap the icon cache.

<a id="risk-store-ux"></a>
**4.13 Store behaviour: the replace question blocks the install worker, a different hash always counts as an update, and items that can't be installed are listed**

- **Severity:** Low
- **Who it affects:** Store users.
- **What happens:**
  - `AskReplace` blocks the worker until `ChoiceMenu` answers. The question pops up over whatever page is open, and a custom shell page that never calls `Left` would hang the store.
  - Any different SHA-256 counts as an update, by design, so a withdrawn release can be offered as a downgrade, and Update all installs it without asking.
  - The Shells category, feed items with several parts, and feed items outside Apps or Games are listed but can't be installed. FORMAT.md promises placement the console doesn't do.
- **Evidence:** src/Silverdash360/Lists/StorePages.cs:53-68, 350-353, 538-578, 604-623; src/Silverdash360/Lists/ChoiceMenu.cs:43-62; src/Silverdash360/Pages/ChoicePage.axaml.cs:61-65; src/Silverdash360/Services/Store/StoreInstaller.cs:214-225; src/Silverdash360/Services/Store/StoreIndex.cs:101-123, 186-199; Silverdash360-Store FORMAT.md:116-117, 166, 280-282.
- **Suggested fix:**
  - Ask before downloading.
  - Offer an update only when the version is newer.
  - Dim entries that can't be installed.
  - Align FORMAT.md with the code.

<a id="risk-plugin-cleanup"></a>
**4.14 Removing a plugin leaves its native-image files and address range behind, and shelves filtered to it go empty**

- **Status:** Fixed (2026-12-17), checked on the devkit (272919c, ADK 9371c26): an image that's broken or lost is written again or left to the JIT, without an exception.
- **Severity:** Low
- **Who it affects:** Users who add and remove plugins.
- **What happens:**
  - `DropImage` deletes only `.ni.dll` and `.tried`. The `.s`, `.hash`, the copy beside `default.xex`, and the line in `images.txt` stay.
  - New images are placed above every recorded range, under 0x8C000000, so enough removed plugins eventually send new ones to the JIT without a word.
  - A shelf filtered by `plugin:<id>` or `collection:<id>:<name>` shows nothing until the filter is changed.
  - Keeping `Data\Plugins\<id>` is documented and intended.
- **Evidence:** src/Silverdash360/Services/Store/StoreInstaller.cs:453-552; ADK:library/Adk360.NativeImages/NativeImages.cs:96-100, 125-145, 205-215; src/Silverdash360/Modules/ShelfOptions.cs:68-72, 166-199; PLUGINS.md:366-367.
- **Suggested fix:**
  - Delete all of a plugin's image files and its `images.txt` line on removal.
  - Prune `images.txt` lines at start.
  - Fall back to "installed" when a filter names a plugin that isn't there.

<a id="risk-aot-failures"></a>
**4.15 Native-image failures are not recovered: a truncated `.s` makes the plugin fail at every start, a lost image keeps it on the JIT, and missing app images go unnoticed**

- **Status:** Fixed (2026-12-17), checked on the devkit (272919c, ADK 9371c26): the images of plugins and styles that are gone are deleted at the start, and their addresses freed.
- **Severity:** Low
- **Who it affects:** Users after a power cut or a full drive.
- **What happens:**
  - If a compile is cut off, the truncated `aot\<id>.s` makes `NiDll.Build` throw on every start. Store plugins are marked failed and shells fall back to the JIT. Nothing deletes the bad file. The compile itself takes about 0.12 s, so the window is tiny; a full drive is the likelier trigger.
  - If an image's write is lost after `images.txt` recorded it, the plugin stays on the JIT until its file changes.
  - Missing app images are only logged by the host, so those assemblies run on the JIT with no notice. A mixed manual copy JITs only the mismatched assemblies; the 17-18 s figure is for a fully JIT build.
  - `.tried` is written before compiling, so a cut compile leaves that plugin on the JIT for good.
- **Evidence:** runtime:src/mono/mono/mini/aot-compiler.c:15675-15677; ADK:library/Adk360.NativeImages/NativeImages.cs:96-99, 129-177; ADK:library/Adk360.NativeImages/NiDll.cs:584-586, 683; src/Silverdash360/Shells/PluginImages.cs:41-64; src/Silverdash360/Plugins/PluginRegistry.cs:262, 284-287; runtime:src/mono/xsdk/tests/host.c:485-523; AVALONIA.md:264-270, 363-371.
- **Suggested fix:**
  - Catch build and load failures, delete the bad files, and return false.
  - Write the `.s` to a temporary name and rename it when done.
  - Write `.tried` after the compile.
  - Report images that failed to register in Settings > Version.

<a id="risk-plugin-launch"></a>
**4.16 Plugins are stopped before a launch even when the launch then fails, and stay marked Running**

- **Status:** Partly checked on the devkit (2026-12-17: plugins stop and a title starts; a title that fails to start was not provoked) (272919c): plugins are stopped, for 2 s at most, before Silverdash leaves for a title or starts again, and started again when the title didn't start.
- **Severity:** Low
- **Who it affects:** Plugin users.
- **What happens:**
  - `StopAll` runs before the XAM call, synchronously and with no timeout. If the launch fails (for example, a USB drive was removed), the plugins have stopped but still show as Running.
  - Launches of console titles don't save settings first, which was also true in 0.5.0.
- **Evidence:** src/Silverdash360/Services/SystemService.cs:37, 59, 73, 97; src/Silverdash360/Plugins/PluginRegistry.cs:373-386; src/Silverdash360/Plugins/PluginHost.cs:292-294.
- **Suggested fix:**
  - Stop plugins only once the launch is about to succeed, or start them again if it fails.
  - Put a timeout on `Stop`.
  - Call `Settings.SaveNow()` before launching.

<a id="risk-shell-fail"></a>
**4.17 A shell plugin that fails to load drops to the hub silently, and is retried at every start**

- **Status:** Partly checked on the devkit (2026-12-17: a style that throws gives the hub instead; the line naming it was not seen) (272919c): a style that fails is named in the hub's status line with the reason, and isn't tried again until it or the choice changes.
- **Severity:** Low
- **Who it affects:** Shell users, especially after a `ShellRegistry.ApiVersion` bump.
- **What happens:**
  - `ShellRegistry.Create` logs the failure and returns the hub, without clearing the setting or telling the user.
  - "Dashboard style" lists every `*.dll` in `Shells\`, including libraries and builds for the wrong API.
- **Evidence:** src/Silverdash360/Shells/IDashboardShell.cs:143-190, 213-223; src/Silverdash360/Lists/SettingsMenu.cs:73-78, 124-131; AVALONIA.md:486-490.
- **Suggested fix:** Show a status line on the hub naming the shell and the reason, and mark broken entries in the menu.

<a id="risk-jit-pool"></a>
**4.18 A full JIT pool ends the app (exit status 3)**

- **Status:** Partly checked on the devkit (2026-12-17: after an abort, the box comes at the next start with the code and the log's name) (ADK 46f0d86, runtime c5e676d, xsdk 3224603): PLUGINS.md has the pool's limit. The previous run's log is kept as `default.log.last`, the host writes why it ended to `last-exit.txt`, and the console's message box shows the reason, the exit code and the log's name, at once or at the next start. A fault in native code leaves only the log.
- **Severity:** Low
- **Who it affects:** Plugin users, and plugin authors.
- **What happens:**
  - Code without an image goes into the host's fixed 8 MB JIT pool, because Silverdash doesn't set `Adk360AotJitPool`. When the pool fills, the app exits with status 3.
  - Silverdash itself uses about 0.45-1.3 MB. A heavy plugin that can't be compiled (for example one using Linq.Expressions, `dynamic` or compression) could fill it.
  - PLUGINS.md doesn't mention the limit.
- **Evidence:** ADK:docs/aot.md:73-95; src/Silverdash360/aot-assemblies.txt; AVALONIA.md:288-292; PLUGINS.md:306-324.
- **Suggested fix:** Document the limit, consider a larger pool, and make sure the exit leaves a log that survives the restart.

<a id="risk-relay"></a>
**4.19 The plugin relay replays plugin headers to anyone who holds a run's token, and caps HLS at 3 Mbit/s**

- **Severity:** Low
- **Who it affects:** Users of streaming plugins.
- **What happens:**
  - `/fetch/` replays stored headers for any client with the URL token, and the listener binds to every address. The token is random per run and now stays inside the process, so the practical exposure is small.
  - HLS picks a variant of at most 3 Mbit/s.
  - Relay URLs older than the last 64 header sets, or made before the host address changed, stop working.
- **Evidence:** src/Silverdash360/Services/Media/LocalMediaServer.cs:46-47, 95-131, 135-264, 316-400, 412-424, 515-518; src/Silverdash360/Services/NetSockets.cs:20-35; src/Silverdash360/Services/Media/MediaService.cs:51-54, 235-249; PLUGINS.md:222-241.
- **Suggested fix:**
  - Accept `/fetch/` from loopback only.
  - Make `Serves()` accept both the loopback and the console address.
  - Document the HLS cap.

<a id="risk-plugin-strings"></a>
**4.20 The bundled plugins have no translations, and plugin text outside the font subsets shows boxes**

- **Severity:** Low
- **Who it affects:** Non-English plugin users.
- **What happens:**
  - None of starfall, streams or weather has `Assets/Strings`.
  - Weather's condition names and its city prompt are hard-coded English.
  - Store listings exist in one language only, and plugin load errors are English.
  - avalonia_fonts.py scans only `src/Silverdash360`, so characters used only by plugins can be in no font.
- **Evidence:** src/Silverdash360/Plugins/PluginHost.cs:117-153; plugins/weather/Forecast.cs:32-54; plugins/weather/MainView.axaml.cs:125; src/Silverdash360/Plugins/PluginRegistry.cs:174, 251-270; src/Silverdash360/Plugins/PluginsPage.cs:86; tools/avalonia_fonts.py:53.
- **Suggested fix:**
  - Add `en.txt` and translations to the sample plugins, and route the weather text through `host.Text`.
  - Document in PLUGINS.md that the fonts are subsets.

<a id="risk-log-growth"></a>
**4.21 `default.log` grows without limit, and past 1 MB a heartbeat line can stall the UI thread**

- **Status:** Fixed (2026-12-17), checked on the devkit (cda74ac, xsdk 3224603): the heartbeat line is written only while the debug server is on, and the host's log stops at 1 MB.
- **Severity:** Low
- **Who it affects:** Long sessions.
- **What happens:** xsdk reserves 1 MB for the log, then grows it 16 KB at a time. The heartbeat writes from the UI thread every 5 s. 0.5.0's log had the same per-write cost from its first byte, so this is no worse than before.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Services/LogFile.cs:51-74.
  - Avalonia: src/Silverdash360/Program.cs:40, 168-178; xsdk:src/log.c:20-27, 87-91.
- **Suggested fix:** Write the heartbeat from a background thread, or only when the debug server is on. Cap or rotate the log.

---

## 5. Docs and support

<a id="docs-install"></a>
**5.1 The installing page, README and site home still send users to the Silverlight base package, and nothing says which of the three release zips to download**

- **Status:** Fixed in English (917f50c). The translated pages have it too since 2026-12-22, in all 22 languages.
- **Severity:** High
- **Who it affects:** Every new user.
- **What happens:**
  - install.md still describes a base package from Digiex plus a GitHub update copied over it. Only the example file names changed.
  - README's Installing section says releases are still Silverlight and that this branch has none. index.md step 1 requires the base package.
  - The release will carry three zips, `Silverdash360-Xbox360-<v>.zip`, `Silverdash360-<v>.zip` and `AutoUpdate.zip`, and no user doc names any of them. `AutoUpdate.zip` (the Silverlight bridge) is listed first.
- **Evidence:**
  - Silverlight: v0.5.0:docs/install.md:3, 10-28; v0.5.0:docs/index.md:31.
  - Avalonia: docs/install.md:3-28; README.md:28-38; docs/index.md:31; AVALONIA.md:508-524; tools/Release-Xbox360.ps1:9-16.
- **Suggested fix:**
  - Rewrite install.md as a single download: the Xbox360 zip, extracted to a folder, then start `default.xex`.
  - Add a box explaining which file to download.
  - Remove the base package from README and index.md.

<a id="docs-updating"></a>
**5.2 updating.md does not describe the move from 0.5.0 and still gives XboxNGen and NativeImage.txt advice that is now harmful**

- **Status:** Fixed in English (917f50c). The translated pages have it too since 2026-12-22, in all 22 languages.
- **Severity:** High
- **Who it affects:** Every 0.5.0 user, and users who update by hand.
- **What happens:**
  - The page says an update "takes a few seconds" and describes `Silverdash360.ni.dll` from XboxNGen, installed only on a matching runtime.
  - The real move from 0.5.0 is two installs and two restarts:
    1. 0.5.0 installs `AutoUpdate.zip` (about 20 s) and restarts.
    2. 0.5.1 installs the Avalonia package straight away without asking (about 75 s, mostly unpacking), then restarts into a different-looking dashboard.
    3. The welcome screen opens.
  - Nothing warns users not to power off, explains 0.5.1's possible exit to the shell, or mentions `bak`.
  - The by-hand section tells users to leave `Silverdash360.ni.dll` out, which in the Avalonia package is the app's own AOT image. It says LICENSE.md and INSTALL.txt can be left out, but the zips no longer contain them. It says nothing about `_release`, `files.txt`, `ni.txt` or `bak`.
  - The macOS script is untested, and the Windows script fails from PowerShell 7.
- **Evidence:**
  - Silverlight: v0.5.0:docs/updating.md:9, 17, 21.
  - Avalonia: docs/updating.md:9, 17, 21-35; docs/install.md:21, 26; bridge:AUTOUPDATE.md:6-18, 43-48, 72-74; AVALONIA.md:512-539; tools/Release-Xbox360.ps1:65-75; ADK:msbuild/Adk360.Build/Aot.cs:168-171.
- **Suggested fix:**
  - Add "Updating from 0.5.0 or older": two steps, about 1.5-2 minutes, don't switch off, the welcome screen will open, if it returns to the console's dashboard start it again, and it needs the internet.
  - Rewrite "How an update installs" for the Avalonia updater.
  - Split updating by hand into "fresh folder from the Xbox360 zip" and "legacy scripts", never remove `.ni.dll` files, and explain `bak`.

<a id="docs-troubleshooting"></a>
**5.3 Troubleshooting checks for Silverlight runtime files, and covers none of the Avalonia build's failures, escape hatches or new files**

- **Status:** Fixed in English (2026-12-16, b5a8fd7): `docs/troubleshooting.md` is rewritten for the Avalonia build, with `plugins-off`, `shell-hub`, the restart for compiling a plugin, `display-mode.txt`, the clock, video, the files in `Data` and the logs. The translated pages have it too since 2026-12-22, in all 22 languages.
- **Severity:** High
- **Who it affects:** Users whose install fails.
- **What happens:**
  - The first item tells users to check for `xcoreclr.dll`, `agcore.dll`, `AppManifest.xaml` and `XboxAppManifest.xml`, and to build the runtime from the donor app. That sends Avalonia users back to the Silverlight base package. The page is unchanged since 0.5.0.
  - Missing entirely:
    - the `plugins-off` and `shell-hub` files for a plugin or shell that crashes at start (described only in PLUGINS.md, AVALONIA.md and development.md)
    - `default.log`
    - a wrong clock breaking art, the store and updates, and the clock-sync setting
    - `display-mode.txt` recovery
    - the plugin compile restart
    - xenia limits
  - The "Starting afresh" table lacks `recent.txt`, `Plugins/<id>`, `store-index.json` and `display-mode.txt`. Nothing explains `bak`, `_release`, `aot`, `Fonts`, `ssl`, `files.txt` or `ni.txt`, what is safe to delete, or how to go back to 0.5.0 ([1.2](#up-rollback)).
  - "MKV and AVI can't be played" is now wrong.
  - Line 5 still gives the Silverlight file list.
- **Evidence:**
  - Silverlight: v0.5.0:docs/troubleshooting.md:3-49.
  - Avalonia: docs/troubleshooting.md:3-49; src/Silverdash360/Plugins/PluginRegistry.cs:82, 132; src/Silverdash360/Shells/IDashboardShell.cs:82, 146; src/Silverdash360/Services/UpdateService.cs:69-82; src/Silverdash360/Plugins/RecentStore.cs:18; src/Silverdash360/Services/Store/StoreService.cs:30; src/Silverdash360/Services/DisplayModes.cs:19; PLUGINS.md:306-336; AVALONIA.md:188-189, 432-441, 478-488; docs/development.md:172, 178.
- **Suggested fix:** Replace the first item with checks for the Avalonia package, then add entries for:
  - "It stopped starting after a style or plugin" (`shell-hub`, `plugins-off`)
  - "Art, store or updates don't load" (the clock)
  - "No picture after changing display mode"
  - Logs
  - What's in the folder
  - Going back to 0.5.0

  Update the Data table, and consider detecting a crash loop and setting `plugins-off` automatically.

<a id="docs-media"></a>
**5.4 The media docs, in all languages, still describe the Silverlight player**

- **Status:** Partly fixed (2026-12-16, b5a8fd7): the English text describes the new player, its formats and the media servers. The translated pages do too since 2026-12-22. The screenshots are still old.
- **Severity:** Medium
- **Who it affects:** Media users.
- **What happens:**
  - docs/media.md is unchanged. It still mentions the console's transport bar, the old format list, the Optional Media Update, MKV and AVI shown dimmed, and media server files fetched through Silverdash.
  - The FFmpeg player plays mkv, avi, flac, HEVC and more, and only RealMedia is shown dimmed. It has new controls (LB/RB, the scrub bar, statistics) and plugin media sources.
  - The screenshots are from the Silverlight build.
- **Evidence:**
  - Silverlight: v0.5.0:docs/media.md:15-27.
  - Avalonia: docs/media.md:15-27; docs/troubleshooting.md:27; src/Silverdash360/Services/Media/MediaEntry.cs:84-110; src/Silverdash360/Pages/PlayerPage.axaml.cs:1-13; AVALONIA.md:171-184.
- **Suggested fix:** Rewrite Playing, Formats and Media servers, covering formats, controls, HD limits, no subtitles and RealMedia. Then translate and retake the screenshots.

<a id="docs-settings"></a>
**5.5 The settings and getting-around pages are out of date: XboxNGen is still listed, new entries are missing, there are now seven sections, and the keyboard is described wrongly**

- **Status:** Fixed in English (2026-12-16, 0b7e7f1): settings.md and getting-around.md describe the settings, styles, plugins, clock, sections, keyboard and remote as they are. The translated pages have it too since 2026-12-22, in all 22 languages.
- **Severity:** Medium
- **Who it affects:** All users.
- **What happens:**
  - settings.md lists XboxNGen, which is gone. It lacks Dashboard style, Plugins and plugin entries, and "Set the clock from the internet". Its welcome-screen section mentions only FTP. (About, Digiex and Built with were already undocumented in 0.5.0.)
  - getting-around.md says the hub has six sections; the store makes seven. It says the keyboard has the language's letters ([2.8](#lack-keyboard)).
- **Evidence:**
  - Silverlight: v0.5.0:docs/settings.md:5-26, 59-63; v0.5.0:docs/getting-around.md:3, 35.
  - Avalonia: docs/settings.md:24, 63; docs/getting-around.md:3, 35; src/Silverdash360/Lists/SettingsMenu.cs:29-88; src/Silverdash360/Modules/BasicSettings.cs:45-57; src/Silverdash360/Modules/StoreModule.cs:27.
- **Suggested fix:**
  - Update the settings table from `SettingsMenu.Entries`.
  - Describe clock sync, and say upgraders will see the welcome screen again.
  - Say seven sections and link store.md.
  - Fix or caveat the keyboard text.

<a id="docs-translations"></a>
**5.6 The store page has no translations and its menu label is untranslated, and the planned doc rewrites need a full translation pass**

- **Severity:** Medium
- **Who it affects:** Users of the 22 translated sites.
- **What happens:**
  - store.md has 0 of 22 translations, and "The store" is missing from every locale's `nav_translations`, so translated sites show it in English.
  - The other pages are in sync today, but every rewrite above must be repeated in 22 languages, or the translated sites will keep the Silverlight instructions.
  - The translated development pages still describe the Silverlight build.
- **Evidence:** docs/store.md (no `store.*.md`); mkdocs.yml:52-55, 68-82, 491-505.
- **Suggested fix:**
  - Add "The store" to every locale's nav and translate store.md.
  - Plan the Avalonia doc rewrite as one English change followed by one translation pass before release. Otherwise, add a banner saying the English page is newer.

<a id="docs-translating"></a>
**5.7 The translating guide describes Silverlight fonts, platform strings and deleted tools, and the clipping check translators relied on is gone**

- **Status:** Fixed (2026-12-22), in all 22 translations too: the page says how the Avalonia build is made.
- **Severity:** Medium
- **Who it affects:** Translators.
- **What happens:**
  - translating.md is unchanged. It describes Xbox JK and TC, `tools/cjk_font.py`, `Microsoft.Xbox.Strings` resx files, `strings.py sdk`, `Build.ps1` and `Screenshots.ps1`, all of which are gone. `strings.py` now has check, add, pseudo, compile and dump.
  - `ui.clipped` and `Screenshots.ps1 -Review`, which listed text cut off on each screen, were removed. `docs_screenshots.py --review` still calls `ui.clipped`.
  - The font changed to Noto Sans at width 92.5, tuned for Latin text only. Combined with the 130 new strings, this makes the missing check matter.
- **Evidence:**
  - Silverlight: v0.5.0:docs/translating.md:24, 82, 94-108, 120-138, 144-149; v0.5.0:src/Silverdash360/Debugging/LayoutCommands.cs:20.
  - Avalonia: docs/translating.md:5-12, 24, 82, 94-148; src/Silverdash360/Debugging/UiCommands.cs:96; tools/docs_screenshots.py:191, 230; tools/strings.py:296-325, 431-440; src/Silverdash360/Core/Languages.cs:260-265; tools/avalonia_fonts.py:58-60.
- **Suggested fix:**
  - Rewrite the font and platform-strings sections for avalonia_fonts.py.
  - Port `ui.clipped`: walk the text labels and compare desired width with arranged width. Run it for ru, el, hu, de and fi.
  - Note which areas are newly untranslated.

<a id="docs-dev"></a>
**5.8 The development and contributing docs give the Silverlight build steps and name tools that are gone**

- **Status:** Fixed (2026-12-22), in all 22 translations too: the page says how the Avalonia build is made.
- **Severity:** Medium
- **Who it affects:** Contributors.
- **What happens:**
  - development.md documents `Configure.ps1`, `Build.ps1`, XboxNGen, `New-RuntimeProfile.ps1`, `Release.ps1` (`-Console`, `-DryRun`), `Run.ps1` and `Screenshots.ps1`. None of these exist on this branch.
  - contributing.md steps 2 and 3 still use them.
  - CONTRIBUTING.md names `master`, or `avalonia-port` for the port. After release, which branch is the default is undocumented.
  - Only README's "Building it yourself" section is correct.
- **Evidence:**
  - Silverlight: v0.5.0:docs/development.md:1-60; v0.5.0:docs/contributing.md:20, 32.
  - Avalonia: docs/development.md:1-60, 87-132; docs/contributing.md:20, 32; CONTRIBUTING.md:8; README.md:65-76.
- **Suggested fix:** Move AVALONIA.md's build, AOT, release and fonts parts into development.md. Drop the Silverlight-only sections. State the branch PRs target.

<a id="docs-release"></a>
**5.9 Release tooling lacks 0.5.0's guards: no notes, no asset upload or order check, no clean-tree or version check, no zip validation, and it builds against a local ADK clone**

- **Status:** Fixed (2026-12-16, 0b7e7f1): `Release-Xbox360.ps1` stops for uncommitted changes, a version that isn't above the last, a package of another commit, missing images or licences, files left by tests and names the updaters can't take. It makes the notes' template with the two-step update first, records what it was built from, and wants `AutoUpdate.zip`. development.md has the checklist.
- **Severity:** Medium
- **Who it affects:** The maintainer, and every user of a bad release.
- **What happens:**
  - v0.5.0's `Release.ps1` wrote notes and published the release. `Release-Xbox360.ps1` only writes the two zips and their checksums. Publishing, notes and attaching `AutoUpdate.zip` are manual, described in one comment line.
  - The notes matter: the 0.5.0 update screen shows their first 12 lines. Without `AutoUpdate.zip`, 0.5.0 takes the legacy zip ([1.4](#up-assets)). There is no CHANGELOG.
  - Version: the default is the csproj's 0.5.0, and nothing ties the version to the tag.
  - Clean tree: there is no check. A build from a dirty tree has `BuildInfo.Changed=true` and never checks for updates by itself. With the bridge frozen, nothing else would move those users on.
  - `-SkipBuild` accepts any package folder. That includes a JIT-only build: the current `bin\Release\xbox` has no `ni.txt` and no `.ni.dll`. It also includes a stray `debug-server` or `native-check` marker, which happened once, in the package used to test the bridge.
  - Nothing checks zip entry names, the bridge's zip rules ([1.14](#up-bridge-rules)), or the asset set.
  - The build uses the ADK clone beside the repo. Its untracked runtime was made from xsdk 5d95578 and vulkan4xenon 4c9c6c8, not the published 1.0.2 runtime (xsdk 06d0a0c, vulkan4xenon 02eed3b). The Guide freeze fix, xsdk b0251b8, is in both. The Guide over Silverdash has no recorded retail test since that fix.
- **Evidence:**
  - Silverlight: v0.5.0:tools/Release.ps1:8, 46, 55-60, 80-85, 110, 199-201, 275-277, 297, 356-372.
  - Avalonia: tools/Release-Xbox360.ps1:16, 25-28, 35-80; src/Silverdash360/Silverdash360.csproj:22-25, 84, 91-107, 136-139; src/Silverdash360/Shells/ShellFlows.cs:54-61; src/Silverdash360/Pages/UpdatePage.axaml.cs:22-23; src/Silverdash360/Program.cs:43-44, 181-185; ADK:dist/Xbox360ADK-1.0.2-sources.md; ADK:runtime/xenon/profile.json; docs/development.md:44-57.
- **Suggested fix:**
  - Port the clean-tree and `BuildInfo.Changed` checks.
  - Require `-Version` to be above the latest tag and check it against the built DLL.
  - Require `ni.txt`, `aot.txt` and every listed `.ni.dll`.
  - Refuse marker files, or zip exactly what `files.txt` lists.
  - Check entry names and the bridge's rules.
  - Write a notes template whose first lines cover the two-step update.
  - Build from the 1.0.2 packages (`Adk360FromPackage=true`), or record the runtime used.
  - Write a release checklist in development.md, including asset order and publishing the docs.

<a id="docs-bugform"></a>
**5.10 The bug form and the Problems page don't ask about build, shell, plugins or console type, or for `default.log`**

- **Status:** Fixed (2026-12-16, 0b7e7f1): the bug form asks for the kind of console, the style and plugins, what it was updated from, and the right logs.
- **Severity:** Low
- **Who it affects:** Support.
- **What happens:** The form is unchanged; its example version is "0.1.2, build 77". It doesn't ask which build (Silverlight or Avalonia), dashboard style, plugins, "since updating from 0.5.0", retail, devkit or xenia, and it doesn't ask for `default.log`.
- **Evidence:**
  - Silverlight: v0.5.0:.github/ISSUE_TEMPLATE/bug_report.yml:27-52.
  - Avalonia: .github/ISSUE_TEMPLATE/bug_report.yml:27-52; docs/issues.md:13-15.
- **Suggested fix:** Add those fields, and update the example and the log fields.

<a id="docs-license"></a>
**5.11 The release package has no LICENSE.md or third-party notices**

- **Status:** Fixed (2026-12-16, 0b7e7f1, cda74ac): the package, and so both zips, has `LICENSE.md`, `THIRD-PARTY-NOTICES.md` and a `licenses` folder with the texts of what's in it. install.md says so.
- **Severity:** Low
- **Who it affects:** Redistribution and licence compliance.
- **What happens:**
  - The package holds only the Noto OFL texts, FFMPEG-NOTICE.txt and COPYING.LGPLv2.1. It has no Silverdash LICENSE.md and no notices for .NET, Avalonia, Skia, SharpCompress or OpenSSL.
  - README points to the ADK's THIRD-PARTY-NOTICES.md for what the package holds, but that file isn't in the package.
  - install.md and updating.md still mention LICENSE.md and INSTALL.txt.
- **Evidence:**
  - Silverlight: v0.5.0:tools/Release.ps1:22, 128, 310.
  - Avalonia: tools/Release-Xbox360.ps1:56-75; README.md (License section); docs/install.md:26; docs/updating.md:31.
- **Suggested fix:** Add LICENSE.md and a THIRD-PARTY-NOTICES file to both zips, and fix the docs.

<a id="docs-requirements"></a>
**5.12 The requirements say nothing about devkits, xenia limits, disk space or the base package no longer being needed**

- **Status:** Partly fixed in English (917f50c): install.md says the base package isn't needed. Devkits, xenia's limits and the space needed are still missing.
- **Severity:** Low
- **Who it affects:** New users.
- **What happens:** "What you need" is unchanged. It doesn't mention devkit support, xenia limits (System settings, plugin compiles), space (31 MB zipped, plus `bak`, plus the unpacked copy during updates), or that neither the base package nor the Optional Media Update is needed any more.
- **Evidence:**
  - Silverlight: v0.5.0:docs/install.md:5-8.
  - Avalonia: docs/install.md:5-8; AVALONIA.md:188-189, 216, 516; ADK:docs/aot.md:310-312.
- **Suggested fix:** Extend "What you need" and add an "In xenia" note.

<a id="docs-index"></a>
**5.13 The site home page still says Silverlight, lists no store, plugins or styles, and every screenshot predates the port**

- **Status:** Partly fixed in English (917f50c): the intro no longer says Silverlight. The store, plugins, styles and new screenshots are still missing.
- **Severity:** Low
- **Who it affects:** Site visitors.
- **What happens:** index.md:3 says Silverlight. "What it does" has no store, plugins or styles. The images date from 2026-11-29. `tools/docs_screenshots.py` can retake them once it is fixed ([5.17](#tools-screenshots)).
- **Evidence:**
  - Silverlight: v0.5.0:docs/index.md:3, 18-27.
  - Avalonia: docs/index.md:3, 18-27; README.md:24; docs/development.md:109.
- **Suggested fix:** Update the intro and features, retake the screenshots including the store, and document how in development.md.

<a id="docs-publish"></a>
**5.14 The docs publish automatically only from `master`**

- **Severity:** Low
- **Who it affects:** Release-day accuracy.
- **What happens:** docs.yml publishes on a push to `master`, or by manual dispatch from any branch. The store page and the rewritten docs won't go live by themselves before the merge. The bridge's AUTOUPDATE.md "Known" line is stale ([1.15](#up-pc-route)).
- **Evidence:** .github/workflows/docs.yml:8-10, 55; CONTRIBUTING.md.
- **Suggested fix:** Publish the docs at the same moment as the release, and make it a checklist step.

### Developer tooling and tests

<a id="tools-deploy"></a>
**5.15 `deploy.py`'s default staging mode no longer works: the Avalonia build never runs `SelfInstall`**

- **Status:** Fixed (2026-12-16, 2d8491e): `Main` installs a staged build before anything else starts, and `deploy.py` puts the `debug-server` file in `_update`. Checked on the devkit with files copied over XBDM: a full install, a partial one, and a failed one, which left the old build running and gave its error. Uploading with `deploy.py` itself over FTP was not tried.
- **Severity:** High
- **Who it affects:** Developers and contributors.
- **What happens:**
  - Staging uploads to `_update`, launches it and waits for the build to install itself into the target folder.
  - Nothing calls `SelfInstall.Pending` or `SelfInstall.Run` any more, so the wait times out after 300 s and any `--suite` tests never run.
  - Only `--mode direct`, `--ftp` and `--no-launch` still work.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/App.xaml.cs:207-243.
  - Avalonia: src/Silverdash360/Debugging/SelfInstall.cs:56, 113; src/Silverdash360/Debugging/AppCommands.cs:118; tools/deploy.py:12-15, 160-178, 230-265; tests/README.md:15-20.
- **Suggested fix:** Call `SelfInstall.Pending` and `Run` from `Program.cs`, or make `--mode direct` the default.

<a id="tools-tests"></a>
**5.16 The test suites don't cover most of what changed**

- **Status:** Partly fixed (2026-12-16). New suites in `tests/`, all passed on the devkit:
  - `store`: the list, and `Adk360-StoreTest` installed, aged, updated and removed.
  - `plugins`: a good plugin, one that throws in `Start`, bad JSON, a wrong ID, a newer API, no DLL, and a shell that throws.
  - `formats`: 21 clips made with ffmpeg, each needing the position to advance, sound played and video frames decoded, plus seeking, an unknown video codec and a broken file.
  - `upgrade`: `update.install` of the built package, with a stray library, a leftover `.old` file and a file in `Data`.
  - In `functional` and `media`: every `ui.navigate` page, picking each language, the display's state, the clock, the player and picture pages, and the media server with ranges and HTTPS.

  Not covered yet:
  - the whole move from 0.5.0 through `AutoUpdate.zip`
  - removing or installing a store plugin, which takes a restart
  - changing the display mode, which needs somebody at the screen
  - each language as drawn after a restart
  - header relay, `tests/dlna_server.py` and the disc service
  - the `search [text]` and `system [page]` arguments and the `disc.*` commands, which are still missing
- **Severity:** High
- **Who it affects:** Release confidence.
- **What happens:** There is no automated check of:
  - The upgrade chain: asset order, `/` separators, package size, `RetireUnlisted`, carrying Data across. It was checked once by hand on the devkit. `update.install <zip>` exists on HEAD, and `update.url` exists only in the bridge.
  - The start-up tidy-up and `bak` ([4.1](#risk-retire)).
  - The store. No `store.*` command is used, although install, status, uninstall and `store.age` exist. Pending plugin removal at start is also untested.
  - Plugin and shell loading and their fallbacks. No `plugin.*` command is used, and the helpers assume `HubPage`.
  - Pages. Only search, storage and title are opened. System settings, Plugins, Update, Theme editor, Files, Language and Welcome are never opened. `ui.navigate` dropped the `search [text]` and `system [page]` arguments.
  - Media. The playback test prefers older formats and passes a player stuck Paused at position 0. The relay, `/fetch/`, HTTPS and header relay are untested; the `net.https`, `net.fetch` and `net.download` commands are unused.
  - Clock sync, display modes (`display.*`), CJK languages (`lang.pick`) and the disc service. The `disc.*` and `net.dropin` commands were removed.
- **Evidence:** tests/suites/functional.py:10-14, 214-254; tests/suites/media.py:14-49, 96-120; src/Silverdash360/Debugging/StoreCommands.cs:29-38; src/Silverdash360/Debugging/PluginCommands.cs:23-27; src/Silverdash360/Debugging/UiCommands.cs:56, 444-470; src/Silverdash360/Debugging/MediaCommands.cs:31-72, 275-296; src/Silverdash360/Debugging/ApiCommands.cs:51-53; src/Silverdash360/Debugging/NetCommands.cs:33-40; src/Silverdash360/Debugging/SystemCommands.cs:45; src/Silverdash360/Debugging/DisplayCommands.cs:33-45; src/Silverdash360/Debugging/LanguageCommands.cs:11-19; src/Silverdash360/Program.cs:96-103; ADK:library/Adk360.Platform/MediaPlayer.cs:25-35; v0.5.0:src/Silverdash360/Debugging/MediaCommands.cs:28, 33, 38.
- **Suggested fix:** Add suites for:
  - upgrade, seeded with a 0.5.0 folder
  - store, using the store's test apps, with install, age, update and uninstall, then a restart
  - plugins, using test plugins that are good, throw in Start, have bad JSON, or are a shell that throws
  - every `ui.navigate` target
  - a media format matrix through `media.open`, requiring the state to be Playing and the position to advance
  - relay and HTTPS against `tests/dlna_server.py`
  - display modes, on console only
  - languages

  Restore the `system [page]` and `search [text]` arguments, and port `disc.*`.

<a id="tools-screenshots"></a>
**5.17 `docs_screenshots.py` crashes at start, and `--review`, the search shot and 1080p scaling are broken**

- **Severity:** Medium
- **Who it affects:** Docs and translation work.
- **What happens:**
  - The script calls `ui.marquee off` with no condition, and `ui.marquee` is gone, so the run fails before the first shot.
  - `--review` calls `ui.clipped`, which is also gone.
  - The search query is ignored, so the search shot shows an empty search.
  - `Shot.scaled()` accepts only three quarters of 1280x720, but on a 1080p TV the screenshot is drawn at 1920x1080.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Debugging/LayoutCommands.cs:20, 42; v0.5.0:src/Silverdash360/Debugging/UiCommands.cs:47.
  - Avalonia: tools/docs_screenshots.py:141, 152-153, 186, 206, 230, 266; tools/screenshot.py:61-65; src/Silverdash360/Debugging/DebugServer.cs:103-104; src/Silverdash360/Debugging/UiCommands.cs:128, 445.
- **Suggested fix:**
  - Make `ui.marquee` optional.
  - Port `ui.clipped` and restore `search [text]`.
  - Scale screenshots from the size they were drawn at.

<a id="tools-perf"></a>
**5.18 The idle frame-rate metric is backwards on Avalonia, and start-up is not measured**

- **Severity:** Medium
- **Who it affects:** Performance tracking.
- **What happens:**
  - Avalonia draws only when something changes, so an idle hub should be near 0 fps. `ui.idle.fps` treats higher as better, so it flags the good case and passes a stuck animation.
  - The benchmarks still call `interp.loop` "interpreted code".
  - Nothing measures launch-to-hub time, or a plugin's first-use compile.
- **Evidence:** tests/suites/performance.py:11-17, 30-31, 68-74; src/Silverdash360/Debugging/UiCommands.cs:4-8, 1020; src/Silverdash360/Debugging/BenchCommands.cs:36.
- **Suggested fix:**
  - Make lower better, and fail above a small number.
  - Add a start-up metric.
  - Rename the interpreter note.

<a id="tools-ci"></a>
**5.19 Nothing runs in CI except the docs build, and only on `master`**

- **Severity:** Medium
- **Who it affects:** Maintainers.
- **What happens:** The single workflow runs `mkdocs build --strict`. It doesn't build the app, the plugins or the zips, and there are no tests that run on the PC. Logic such as `TextFold`, search, `UpdateService.Parse`, `StoreIndex`, `MediaFormats` and the zip layout could be tested without a console.
- **Evidence:** .github/workflows/docs.yml:8-25; tests/run_tests.py:81-86.
- **Suggested fix:**
  - Add a workflow on `avalonia-port` and PRs: `dotnet build` of the app and plugins, and a small xUnit project over that logic.
  - Run the release-zip checker when a package can be built.

<a id="tools-debugserver"></a>
**5.20 No build turns the debug server on by default any more, but the tools and test docs assume Debug builds do**

- **Status:** Partly fixed (2d8491e): `deploy.py` uploads the `debug-server` file. Some docstrings and the README still describe Debug builds and old settings.
- **Severity:** Low
- **Who it affects:** Developers.
- **What happens:**
  - v0.5.0's csproj defined `DEBUG_SERVER` for Debug builds. HEAD doesn't, so the server is off in every build until it is turned on in Settings or a `debug-server` file is placed.
  - deploy.py, run_tests.py, debugclient.py and tests/README.md say otherwise.
  - The README also documents settings that no longer exist (`cacheGrids`, `platformPages`, `logoShown`), an old `ui.press` path, "commands: 36" (HEAD has 111) and `-NoNGen`.
- **Evidence:**
  - Silverlight: v0.5.0:src/Silverdash360/Silverdash360.csproj:164-170.
  - Avalonia: src/Silverdash360/Debugging/DebugServer.cs:35-39; src/Silverdash360/Program.cs:181-187; tools/deploy.py:17-19, 41-42; tests/run_tests.py:9-10; tests/debugclient.py:3-4; tests/README.md:121-155; src/Silverdash360/Debugging/UiCommands.cs:212-230.
- **Suggested fix:** Restore the build property, or have deploy.py upload the marker file. Bring the README and docstrings up to date with HEAD.
