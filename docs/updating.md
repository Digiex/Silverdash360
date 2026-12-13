# Updating

Silverdash360 looks for a new version on GitHub a few seconds after it starts, once you've left the controller alone for a moment. It needs the console to be on the internet; it doesn't need Xbox LIVE.

When there's a new version, it shows what's new in it and asks:

| Choice | |
|---|---|
| **Update now** | Downloads the new version, installs it and starts it. |
| **Later** (or B) | Asks again the next time Silverdash360 starts. |
| **Skip this version** | Doesn't ask about this version again. A newer one is offered as usual. |

**Check for updates** in settings looks any time, and offers a version you skipped too.

## How an update installs

Silverdash360 downloads the release's `Silverdash360-Xbox360-<version>.zip` and checks it against the release on GitHub before anything is changed: its size and its SHA-256 must match. It then puts each new file next to the one it replaces, swaps them, and starts again. The zip is the whole of Silverdash360, the runtime it runs on and its compiled code included, so every part is replaced together. If a step fails, the old files are put back and it carries on as it was. Your settings and library in the `Data` folder stay as they are.

At the next start, files an older version had and the new one doesn't, such as libraries it no longer uses, are moved into a `bak` folder beside `default.xex`. They can be deleted.

## From 0.5.0 or older { #from-050-or-older }

Versions up to 0.5.0 run on Silverlight. Their updater can't install the new version directly, so it takes two steps, both by themselves:

1. The old version offers the update as usual. **Update now** installs `AutoUpdate.zip` from the release, a last Silverlight version (0.5.1) whose only job is to move on, and starts it.
2. A few seconds after the hub shows, 0.5.1 downloads `Silverdash360-Xbox360-<version>.zip`, installs it without asking and starts the new version. Unpacking takes a minute or two.

Leave the console alone until the new version starts. If something goes wrong, such as the network dropping, 0.5.1 says so and keeps running, and tries again at its next start. Your settings, library and themes carry over. The Silverlight runtime's files are moved into `bak`.

## Updating by hand

Without the console on the internet, update on a PC and copy the files over:

1. Download `Silverdash360-Xbox360-<version>.zip` from the [latest release](https://github.com/Digiex/Silverdash360/releases/latest) on GitHub.
2. Extract it, and copy its files over the `Silverdash360` folder on the console, replacing the files that are there.

Your settings and library in its `Data` folder stay as they are. This works from any older version, Silverlight ones included.

The old base package's `install_updates.cmd` and `install_updates.command` still work too: they take the release's `Silverdash360-<version>.zip`, which has the same files.

## Which version you have

**Version** in settings shows it, such as `1.0.0, build 120 (commit 7e1b3a3)`.
