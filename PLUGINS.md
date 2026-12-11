# Plugins: a design (2026-12-11)

A plugin adds things to what every shell shows: titles to the games and apps shelves, sources to media, entries to
settings, items to the recent list, and pages of its own. Three kinds of plugin set what it has to do:

- **An emulator**: its games are among the console's own in Games. Each has a picture and a page, can be found by
  search, and starts the emulator with that game. The last one played shows in the recent list.
- **A streaming service**: it shows up in media beside the drives and media servers, signs in from its settings, and
  plays through Silverdash's player. What was being watched shows in the recent list.
- **An app built as pages**: it is in Apps like any app. Choosing it opens its pages inside Silverdash, with nothing
  else started.

This is a design; none of it is built yet. The phases at the end say in what order to build it.

## What's there now

- **Shells are already plugins of a kind.** `Shells\<id>.dll` beside `default.xex` holds one assembly with
  `[assembly: DashboardShell(...)]`, and `ShellRegistry` (`Shells/IDashboardShell.cs`) loads it. Only the shell the
  `Shell` setting names is loaded, from its native image (`PluginImages`), and it falls back to the hub. A shell is a
  look; it adds nothing to what is listed.
- **Every shell draws the same lists.** The hub and the shells built apart all take their content from a few shared
  places:
  - the shelves, `DashboardContext.Shelves` (`Lists/Shelf.cs`), each shelf selecting from `Library`;
  - the recent list, `HomeLists.Recent`, which puts the disc first and then `Library.Recent`, the profile's played
    titles;
  - media, `MediaMenu.Entries`, with the drives, downloaded videos, the disc and the `IMediaSource`s of
    `MediaService`;
  - settings, `SettingsMenu.Entries`, a list of `MenuEntry`s.

  A plugin that adds to these places shows up in every shell, with no shell changed. That is the main choice of this
  design. `ModuleRegistry.Register` adds a section to the hub alone, so it is not the hook for plugins.
- **A title is a `TitleEntry` everywhere.** Pages, search, the shelves' filters and letters, and the shells all take one
  (about 20 casts in Silverdash itself, more in the shells built apart). A new item type would mean changing every shell, so a plugin's title is a
  `TitleEntry` too (see "Games and apps").

## Terms

- The assemblies in `Shells\` stay **shells**.
- **Plugins** are what this design adds. They live in a folder of their own, because `ShellRegistry` takes every
  `Shells\*.dll` for a shell.
- Several plugins run at once, and they run alongside whichever shell is in use.

## A plugin on disk

```
Plugins\
  <id>\
    plugin.dll          the assembly, with [assembly: SilverdashPlugin(...)]
    plugin.json         what Silverdash reads without loading the assembly (below)
    Assets\             the plugin's pictures and strings, read through its PluginHost
Data\Plugins\<id>\      what the plugin keeps: settings, sign-in, caches (made by Silverdash)
```

`plugin.json` is read first, so settings can list a plugin, and say why it is off, without loading it:

```json
{ "id": "retro", "name": "Retro games", "version": "1.2.0", "api": 1, "author": "...",
  "adds": ["titles", "settings"] }
```

- **`id`** is lower-case letters, digits and `-`. It names the folders, prefixes the plugin's keys (`retro:...`) and
  must match the attribute.
- **`api`** must equal `PluginHost.ApiVersion`, or the plugin is left off and settings says why.
- **`adds`** says which slots the plugin fills, so a plugin that adds only media isn't asked for titles.

The assembly's name must be one no other assembly in the app uses, for example `<Author>.<Plugin>`. The native image
is compiled from a copy beside `default.xex` (`PluginImages`), where names are flat. A plugin whose assembly name is
already taken is left off.

## The code a plugin writes

Everything a plugin uses is in a new namespace, `Silverdash360.Plugins`. The few app types it takes from elsewhere are
`TitleEntry`, `IMediaSource`/`MediaEntry` and `MenuEntry`, all already shared by the shells, plus the ADK's controls
for pages. `PluginHost.ApiVersion` covers that surface only. It moves apart from `ShellRegistry.ApiVersion`, so a
change to a shell's interface doesn't stop plugins working.

```csharp
[assembly: SilverdashPlugin("retro", typeof(RetroPlugin), PluginHost.ApiVersion)]

public sealed class RetroPlugin : IPlugin
{
    // On a worker thread, after the shell's home is shown. Register what the plugin adds; do no slow work here.
    public void Start(PluginHost host)
    {
        host.AddTitles(new RomTitles(host));         // games among the console's
        host.AddSettings(new RetroSettings(host));   // its entries under Settings > Plugins > Retro games
        host.AddPage("system", args => new SystemPage(host, args));
    }

    // Silverdash is leaving (a title is starting) or the plugin is turned off: stop threads, write what's kept.
    public void Stop() { }
}
```

`PluginHost` is the plugin's one handle on Silverdash:

| Member | What it is |
|---|---|
| `Id`, `Folder`, `DataFolder` | the plugin's id, `Plugins\<id>\` and `Data\Plugins\<id>\` |
| `Settings` | the plugin's own keys, kept in `Data\Plugins\<id>\settings.txt` |
| `Files` | the console's drives, the same file system the file browser uses |
| `Images` | decoding a picture from a file, bytes or a URL, through `ImageService`'s queue and limits |
| `Http`, `Https` | the plain-socket client (`Services/Media/Http.cs`) and the ADK's `Https360` |
| `Relay(uri, headers)` | an `http://127.0.0.1` address, served by Silverdash's local server, that fetches `uri` with those headers (for the player, which has no https; see "Media") |
| `Strings` | the plugin's strings in the language shown, from `Assets\Strings\<lang>.txt` |
| `Navigate(page, query)`, `OpenTitle(item)`, `ShowStatus(text)` | going to the plugin's pages, a title's page, and the footer's message |
| `Launch(path, folder, commandLine)` | starts an executable with its folder as D: and a command line; records the recent item first (see "Recents") |
| `Changed(slot)` | tells Silverdash that what the plugin lists has changed, so it asks again and the shell refreshes |
| `Log(...)` | lines in Silverdash's log, prefixed with the plugin's id |

## Games and apps

```csharp
public interface ITitleSource
{
    /// <summary>Every title the plugin has, on a worker thread; may take seconds (a scan, a fetch).</summary>
    IEnumerable<PluginTitle> List();
}

public sealed class PluginTitle
{
    public string Key;              // unique within the plugin; the title's key is "<plugin id>:<Key>"
    public string Name;
    public TitleKind Kind;          // Game or App: which shelf it joins
    public string Collection;       // such as "Mega Drive": the shelf's filter, and the title's source line
    public string Publisher, Description;
    public DateTime? Released;
    public Func<PluginArt> Art;     // icon, box art, backdrop: files, bytes or URLs, asked only when shown
    public Action Start;            // A on the title: host.Launch(...), or host.Navigate(...) for a page app
    public IList<MenuEntry> Actions;// more on its page, under Play (manage saves, choose a core, ...)
}
```

- **Joining the library.** `Library` asks each title source after its own read, on its worker thread. It makes a
  `TitleEntry` for each `PluginTitle`, with:
  - `TitleId` 0;
  - `Key` set to `"<plugin id>:<Key>"`;
  - a new `TitleEntry.Plugin` field that holds the `PluginTitle` and its plugin.

  It then merges them into `Titles`, `Games` and `Apps`, so the shelves, letters, sorting, search (`SearchIndex`
  reads `SearchText`) and `Library.Find(key)` take them as they are. A source that is slow doesn't hold up the
  console's own titles: they show first, and the plugin's join when it answers (`Library.Changed`). Plugin titles
  are not cached in `LibraryCache`; the plugin keeps its own cache in its data folder.
- **Where `TitleEntry` code assumes a console title**, a title with `Plugin` set goes to the plugin instead:
  - **Starting it:** `DashboardContext.Launch` calls `Start`.
  - **Its pictures:** `ImageService.TitleArt`, `BoxArt` and `Backdrop` call `Art`. `CustomArt` still applies on top,
    so the user can set art for a plugin's titles as for any other.
  - **Its source line:** `Source` is `Collection`.
  - **Its state:** it counts as installed (`IsInstalled` true). It has no content, achievements or gamerscore, and
    the title page hides those parts when there are none.
  - **Its page:** `TitlePage` puts `Actions` under Play.
- **Shelf options.** A "Source" filter joins the others in `ShelfOptions`: the console's titles, then each
  plugin's collections. That lets the user show only Mega Drive games, or hide all emulator games. A setting per
  plugin, "Show in Games", can also keep a plugin's titles off the shelves and on its own page.
- **A shelf of its own.** A plugin may ask for a whole shelf with `host.AddShelf(id, header, order)`. `Shelves.Create`
  makes it like games and apps, selecting the plugin's titles of that shelf id, so every shell shows it as a section.
  This is for a plugin that brings hundreds of titles that don't belong among the console's. The plain default is to
  join Games.

## Media

A streaming service is an `IMediaSource`, the interface the drives and media servers already implement. The plugin
adds it with `host.AddMediaSource(source)`, and `MediaMenu.Entries` lists it after the media servers. `MediaPage`
browses it, and `PlayMedia` plays it through `MediaService`, as it does for a server. Some additions, all optional:

- **`IMediaSourceArt`:** a picture per entry (posters, covers), loaded through `PluginHost.Images`. Today
  `MediaEntry.ArtUrl` is plain `http`, which the media page loads itself.
- **`IMediaSourceSearch`:** the media page offers Search when the source has it.
- **`IMediaSourceState`:** a line for the menu entry (signed in as..., not signed in) and whether it can be opened. A
  source that is signed out opens its sign-in page instead.
- **The source's own page.** A source may name one of the plugin's pages to open instead of `MediaPage`, for a
  service whose browsing doesn't fit folders, such as a home of rows or a guide. It still plays through
  `context.PlayMedia`.

What the player can play limits what a streaming plugin can do (the ADK's `docs/media.md`):

- The player uses FFmpeg, from a file or from `http://`. It takes HLS playlists, but not `https://` and not request
  headers.
- `PluginHost.Relay` covers both gaps. It registers an address on Silverdash's local server (`LocalMediaServer`, port
  4602) that fetches the real URL over `Https360` with the plugin's headers. It also rewrites an HLS playlist's
  segment URLs so they go through the relay too. `PlayerSource` then returns the relay's `http://127.0.0.1` address.
- There is no DRM. A service whose streams are encrypted with DRM can't play, and the design doesn't try to change
  that.

## Settings

Settings gains one entry, **Plugins**, when any plugin is installed. Its page lists each plugin with its version, and
says whether it is on, off, failed (the error) or built for another API version. A plugin's own page has two kinds of
entries:

- **Settings Silverdash draws.** These are declared, not drawn: `PluginSetting.Switch(key, title)`, `.Choice(key,
  title, values)`, `.Text(key, title)` (typed on the console's keyboard) and `.Action(title, run)`. They work like
  `BasicSettings`: each shell draws them as its own settings rows, and the values are kept in the plugin's
  `Settings`.
- **On and off**, which every plugin has. Off takes effect at the next start, because an assembly can't be unloaded.
  Off means the plugin is not loaded at all.

A plugin may also add one entry to the main settings list, after Theme. That is for a plugin the user changes often,
such as a sign-in. More than one is refused, to keep the list short.

## Recents

Today the recent list is the profile's played titles, so starting an emulator records the emulator's title ID, not
the game. Silverdash keeps its own list as well:

- **`Data\recent.txt`**, with one line per item: the time, the key, and the title ID it started, if any. Silverdash
  stops running when another title starts, so `PluginHost.Launch` writes the line **before** it starts the
  executable. A page app or a media item writes its line when it is opened or played.
- **`HomeLists.Recent`** merges the two lists by time: the profile's played titles, and Silverdash's lines whose
  plugin is still loaded and still lists the key. The merged list keeps `RecentCount`. The disc still comes first.
- **No double entries.** When a line also records a title ID, the profile's entry for that ID, played within a few
  minutes of the line, is dropped. A game played through an emulator therefore shows once, as the game. A plugin can
  also name title IDs to keep off the recent list entirely, such as its emulator's, played alone or not.
- **Media in the recent list.** A media item is not a title. So that the shells take it as they are, a plugin's media
  item in the recent list is a `TitleEntry` of a new `TitleKind.Media`, which the shelves skip. `Start` plays it, or
  opens the source at it. A streaming plugin adds a "continue watching" item with
  `host.AddRecent(key, name, art, start)`.

## Pages

A plugin can't use a shell's look: the shells are built apart, and the user picks one. So pages come in two tiers:

- **List pages**, which each shell draws in its own look:
  - The plugin gives a title and a list of rows (`RowData`: a title, a subtitle, a detail, art), each with what A
    does. It may also give a pane of text and a picture for the row in focus, and the controller's legend.
  - Silverdash's page draws them in the hub; a shell that is an `IShellPages` draws them its own way.
  - This covers most of what an app or a service needs: menus, lists of things, a detail screen, sign-in with a code
    on screen.
- **Free pages**: an `AppPage` the plugin builds itself from the ADK's controls (`Adk360.Controls`). It has
  Silverdash's page frame (`PageChrome`: the heading, the legend, B to go back), but draws its content however it
  likes. This is for an app that is more than lists, such as a player, a map or a game board. It looks the same in
  every shell.

Every plugin page is at one address, `/Pages/PluginPage.xaml?plugin=<id>&page=<name>&...`, and the plugin's factory
is asked when the page is opened, not when it is registered. A plugin that loads late can therefore still have pages
opened, and the frame's routes don't change after the start.

## Loading, threads and failures

Every plugin runs in Silverdash's process, with nothing between them. A plugin that crashes the runtime crashes the
dashboard. What can be done is done:

- **When plugins load.** They load after the shell's home is first shown, on a worker thread, while the library
  reads. Loading them first would cost every start the time to load their assemblies; the home starts in about
  4.2 s, and that must not grow. What a plugin adds appears like the library's titles, through `Changed` and
  `Shell.Refresh`.
- **Native images.** A plugin is compiled to native code the first time, as a shell is (`PluginImages`). Today that
  is one restart per assembly. With several new plugins, that would be one restart each, so the compile step takes
  all plugins that have no image yet in one restart. A plugin that fails to compile runs through the JIT, as shells
  do.
- **Threads.** Silverdash calls a plugin's `List`, `Start` and media calls on worker threads, never on the UI
  thread. Page factories and the callbacks of list pages run on the UI thread. A call that takes longer than 10 s is
  logged, and its slot shows the plugin as still working.
- **Errors.** Every call into a plugin is in a try/catch:
  - An exception in `Start` turns the plugin off for this run, and settings shows the error.
  - An exception in a slot (such as `List`) empties that slot and logs it.
  - A page that fails to build shows a page saying so, and B goes back.
- **The way out.** A file named `plugins-off` beside `default.xex` starts Silverdash with no plugins loaded, whatever
  the settings say, like `shell-hub` for shells. That gets the user back if a plugin hangs the start.
- **Debug server.** It gets new commands:
  - `plugin.list`: the plugins, their state and errors;
  - `plugin.titles <id>`: what a title source last gave;
  - `plugin.page <id> <page>`: opens a page.

  The tests under `tests/` can then check a plugin as they check the shells.

## The three examples, end to end

**An emulator.**
- `Start` registers a title source, settings (the ROM folders, picked with the file browser in its folder-picking
  mode, and the emulator's path) and an optional shelf.
- `List` scans the folders for the extensions each system uses. It gives each ROM a `PluginTitle`: `Collection` is
  the system, `Art` is a picture beside the ROM (`<name>.png`) or in an art folder, and `Start` calls
  `host.Launch(emulator.xex, emulatorFolder, "\"" + romPath + "\"")`.
- The game is in Games among the console's own, and filtering by source shows only one system. The recent list shows
  the game, not the emulator.
- **It relies on the emulator taking the ROM on its command line**, which `XamLoaderLaunchTitleEx` passes. An
  emulator that doesn't read one can only be started, not given a game. That is a change in the emulator, not in
  Silverdash.

**A streaming service.**
- `Start` adds a media source and a sign-in setting. Signing in is a list page that shows a code and a URL, then
  waits until the service accepts the code.
- The source lists the service's catalogue as folders, or names its own page of rows. Playing an item gets its
  stream's address, passes it through `host.Relay` with the service's token, and plays it through Silverdash's
  player.
- On leaving, it adds a "continue watching" item to the recent list.
- It needs the service to give an HLS or progressive stream that has no DRM.

**An app built as pages.**
- `Start` adds one `PluginTitle` of kind `App`, whose `Start` is `host.Navigate("home")`, and the pages.
- In every shell, the app is in Apps; A opens its home page, and B comes back.
- Its list pages look like the shell in use. A free page looks the same in every shell.

## Phases

1. **The loader.**
   - `Plugins\<id>\`, `plugin.json`, the attribute, `IPlugin` and `PluginHost` with its settings, folders and log.
   - Loading after the home is shown, and compiling native images for all new plugins in one restart.
   - The Plugins page in settings with on and off, and `plugins-off`.
   - `plugin.list` on the debug server.
   - A sample plugin that only logs, to test the loader.
2. **Titles.**
   - `ITitleSource`, `TitleEntry.Plugin`, and the merge in `Library`.
   - Start, art, source line and actions through the plugin.
   - The Source filter in shelf options.
   - A sample title source that lists files of one extension from a folder.
3. **Recents.** `Data\recent.txt`, writing a line before launching, the merge without double entries, and
   `TitleKind.Media`.
4. **Pages.** The plugin page address, list pages drawn by the hub and by shells that draw their own, and free pages in
   `PageChrome`.
5. **Media.**
   - `AddMediaSource` and the optional interfaces.
   - `Relay` on the local server, with HLS playlists rewritten.
   - A sample source that reads a public HLS test stream through the relay.
6. **A shelf of its own and a main-settings entry**, once a real plugin needs them.

Each phase raises nothing in `ShellRegistry.ApiVersion`. A shell that wants to draw list pages itself implements one
more `IShellPages` address.

## Open questions

- **ROMs on the command line.** Which of the console's emulators read a ROM from their command line? This decides
  whether emulator plugins work with the emulators as they are.
- **Folder names.** Is `Plugins\` the right folder, or should shells move under it too? Moving shells would change
  where the Dashboard style setting looks for them.
- **Signing.** Should a plugin be signed or listed somewhere before Silverdash loads it? The app's own updates come
  from GitHub releases; plugins could be offered the same way, from a list the user adds to.
- **Plugins in the welcome screen.** Should the first-run welcome screen offer the plugins that are installed?
