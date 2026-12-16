# Troubleshooting

## It doesn't start, or goes back to the console's dashboard

- Check the folder has every file from `Silverdash360-Xbox360-<version>.zip`, such as `default.xex`, `Silverdash360.dll`, the files ending in `.ni.dll`, and the `Fonts` and `ssl` folders. Copying the whole zip's contents again over the folder fixes a file that went missing. See [Installing](install.md).
- The console has to run homebrew.
- If it started before you added a plugin or changed the dashboard style, see the next section. If it only shows nothing, see [No picture](#no-picture-after-changing-the-display-mode).
- `default.log` beside `default.xex` says how far it got: see [Logs](#logs).

## It stopped starting after a plugin or a dashboard style

Put an empty file with one of these names beside `default.xex`, over FTP or on a PC, and start it again:

| File | |
|---|---|
| `plugins-off` | Starts without any plugin |
| `shell-hub` | Starts with Silverdash360's own hub, whatever **Dashboard style** says |

Then turn the plugin off or pick another style in settings, or remove the plugin in the store, and delete the file. Until it's deleted, every start goes without them.

The names have no ending: Windows may add `.txt` to a new file, so turn on **File name extensions** in Explorer to see it.

## It starts twice after adding a plugin

A new or updated plugin is compiled for the console the first time it's used. Silverdash360 says so, starts again, compiles it and comes back by itself. Leave the console on until it has. It happens once for each version of a plugin.

## No picture after changing the display mode

A new resolution goes back to the old one after 10 seconds unless you say you can see it, so wait first.

A mode you kept is used at every start of Silverdash360, also after the console is moved to another TV. If that TV can't show it, the picture goes away when Silverdash360 starts and comes back in other apps. Delete `display-mode.txt` in its `Data` folder to go back to the console's own setting. With the [debug server](settings.md#debug-server) on, `display.clear` does the same from a PC.

## A game or app is missing

- The shelves show installed titles only. BACK on the shelf, **Show**, **Everything** shows the rest too.
- **Refresh library** in settings reads every package again.
- Homebrew is looked for in the `Apps` and `Games` folders of `Hdd1` and `Usb0` to `Usb2`, a folder each with a `default.xex` in it. An app's folder in `Apps` without one needs a `.xex` named after the folder (`Aurora\Aurora.xex`), or only one `.xex`.

## An add-on, save or downloaded video is missing

A start looks only for new games, apps and themes. A title's add-ons, updates and saves are read again when you open its page; **Refresh library** in settings reads everything, downloaded videos too.

## Art, the store or updates don't load

- Check the console's date and time. Secure connections are refused when the clock is years off, which happens when a console has been without power. **Set the clock from the internet** in settings, on by default, sets it when it's older than your version of Silverdash360; a wrong clock that's later than that isn't noticed, so set it in the console's settings.
- The console needs to be on the internet. It doesn't need Xbox LIVE, and Xbox LIVE can stay blocked.

## The box art or the theme is missing

- Box art comes from x360db, or else the Xbox Marketplace, the first time a title is shown, so the console needs the internet once. A title neither has gets a cover of its kind.
- The theme in use is kept, so it shows straight away at a start. The first time, or after picking another, it shows once its package has been found.
- Each profile has its own theme, and so has nobody signed in: see [Themes](settings.md#themes).

## A video doesn't play

- See [Media](media.md#formats) for the formats. A file that's listed dimmed is in one Silverdash360 can't play, such as RealMedia.
- The console decodes video without help from its graphics chip, so 1080p files with a high bitrate can stutter. A 720p version of the file plays more smoothly.

## A media server isn't listed

See [Media servers](media.md#media-servers).

## Starting afresh

Silverdash360 keeps its settings, the library it read, the box art and its logs in the `Data` folder next to its `default.xex`. Delete the folder, or a file in it, to start without it:

| In `Data` | |
|---|---|
| `settings.txt` | Your shelf options and other settings |
| `library.bin` | The console's games, apps and other packages it read, the same for every profile, so it starts quickly |
| `Profiles` | Each profile's own packages, such as its saves and themes, a file per profile |
| `recent.txt` | What you played lately from Silverdash360 |
| `Plugins` | What each plugin keeps, a folder per plugin |
| `store-index.json` | The store's list of apps, as last downloaded |
| `display-mode.txt` | A display mode you kept that the console's own settings can't hold |
| `ThemeChoice` | The theme each profile picked, and the one for nobody signed in |
| `CurrentTheme` | The theme in use for each profile, so it shows straight away |
| `CustomTheme` | The themes made in the theme editor, each profile's and nobody signed in's |
| `SavedThemes` | The themes saved with **Save as...**, for everyone |
| `Art` | The box art and store details it downloaded |
| `Screenshots` | Screenshots taken over the debug server |
| `Logs` | What it did: see [Logs](#logs) |

## Logs

- `Data\Logs\silverdash.log` is what Silverdash360 did in this run, and `silverdash.log.last` in the run before. They're written as it goes, so a crash leaves them whole up to that point.
- `default.log` beside `default.xex` has the same lines and the runtime's own, from before Silverdash360 itself is running. It's the one to look at when it doesn't start. Each start writes a new one, so copy it before you start again.

## What's in the folder

The folder has Silverdash360 and everything it runs on. Beside the files from the zip it can have:

| In the folder | | Safe to delete |
|---|---|---|
| `Data` | Your settings, library and art: see [Starting afresh](#starting-afresh) | Yes, but it starts afresh |
| `bak` | Libraries an older version left, moved out of the way | Yes |
| `_release` | An update being unpacked | Yes, while no update is running. Each start deletes it |
| `_update` | A build sent by the developers' tools | Yes |
| `aot` | Plugins compiled for this console | Yes. They're compiled again when next used |
| `Plugins`, `Shells` | Plugins and dashboard styles | Only to remove them. The store does it for the ones it installed |

Keep the rest: the `.dll` files, `.ni.dll` ones included, `Assets`, `Fonts`, `ssl` (the certificates secure connections are checked with), and `files.txt` and `ni.txt`, the lists an update goes by.

## Going back to 0.5.0

Version 0.5.0 ran on Silverlight, and the new version can't put it back: after the first start the old files are gone, apart from the libraries in `bak`. To run it again, copy the old base package with `Silverdash360-0.5.0.zip` from the [releases](https://github.com/Digiex/Silverdash360/releases) into a folder of its own, not over the new version. It starts with settings of its own, and offers the update again.

If you think you'll want to go back, copy the whole `Silverdash360` folder off the console before you update.

## In xenia

The xenia emulator runs Silverdash360 for a look around, but not all of it works there: nobody is signed in, the store has no drive to install to, the console's keyboard doesn't open, and the Display page in **System settings** can end the run.

## Still stuck

When something here doesn't help, [report the problem](issues.md#reporting-a-problem) on GitHub; `Logs\silverdash.log.last` from the run that went wrong helps.
