# Updating

Silverdash360 looks for a new version on GitHub a few seconds after it starts, once you've left the controller alone for a moment. It needs the console to be on the internet; it doesn't need Xbox LIVE.

When there's a new version, it shows what's new in it and asks:

| Choice | |
|---|---|
| **Update now** | Downloads the new version, installs it and starts it. |
| **Later** (or B) | Asks again the next time Silverdash360 starts. |
| **Skip this version** | Doesn't ask about this version again. A newer one is offered as usual. |

**Check for updates** in settings looks any time, and offers a version you skipped too.

## When the certificate can't be checked

Silverdash360 checks that it's GitHub it's talking to by its certificate. That can't be done when the console's clock is wrong, or when GitHub's certificate comes from an authority this version of Silverdash360 doesn't know. The update is offered all the same, so that you aren't left on an old version, and the update screen says that its certificate couldn't be checked. Someone on your network, or between it and GitHub, could then have put another file in the update's place, and the SHA-256 check doesn't rule that out, as it comes from the same place. If that worries you, set the console's clock and choose **Check for updates** again, or [update by hand](#updating-by-hand).

A certificate that's another server's is never accepted. Only updates are treated this way: the store and the art still need a certificate that checks out.

## How an update installs

Silverdash360 downloads the release's `Silverdash360-Xbox360-<version>.zip` and checks it against the release on GitHub before anything is changed: its size and its SHA-256 must match. It then puts each new file next to the one it replaces, swaps them, and starts again. The zip is the whole of Silverdash360, the runtime it runs on and its compiled code included, so every part is replaced together. If a step fails, the old files are put back and it carries on as it was. Your settings and library in the `Data` folder stay as they are.

The files it replaces, and libraries the new version no longer uses, go into a `bak` folder beside `default.xex`. It holds the version you had until the next update, so you can [go back to it](troubleshooting.md#going-back-to-the-version-before). You can delete it.

## From 0.5.0 or older { #from-050-or-older }

Versions up to 0.5.0 run on Silverlight. Their updater can't install the new version directly, so it takes two steps, both by themselves:

1. The old version offers the update as usual. **Update now** installs `AutoUpdate.zip` from the release, a last Silverlight version (0.5.2) whose only job is to move on, and starts it.
2. A few seconds after the hub shows, 0.5.2 downloads `Silverdash360-Xbox360-<version>.zip`, installs it without asking and starts the new version. It takes a minute or two, longer from a USB drive.

If you already have 0.5.1, it can't download the new version: [update by hand](#updating-by-hand) instead. Your settings stay.

Leave the console alone until the new version starts. If something goes wrong, such as the network dropping, 0.5.2 says so and keeps running. The next time it starts, it shows the update screen, and **Update now** there tries again. If Silverdash360 closes during the move instead of starting again, start it yourself: it goes on from where it was.

If the screen stays black or frozen for more than two minutes when a version starts the next, turn the console off and on again; the move goes on by itself. This has been seen on consoles that start Silverdash360 with DashLaunch and load a stealth plugin (Proto).

Your settings, library and themes carry over. The old version, its runtime included, is in the `bak` folder. The welcome screen shows once more, with the settings that are new.

## Updating by hand

Without the console on the internet, update on a PC and copy the files over:

1. Download `Silverdash360-Xbox360-<version>.zip` from the [latest release](https://github.com/Digiex/Silverdash360/releases/latest) on GitHub.
2. Extract it, and copy its files over the `Silverdash360` folder on the console, replacing the files that are there.

Your settings and library in its `Data` folder stay as they are. This works from any older version, Silverlight ones included.

The old base package's `install_updates.cmd` and `install_updates.command` still work too: they take the release's `Silverdash360-<version>.zip`, which has the same files.

## Which version you have

**Version** in settings shows it, such as `1.0.0, build 120 (commit 7e1b3a3)`.
