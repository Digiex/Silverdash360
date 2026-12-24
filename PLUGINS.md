# Plugins

A plugin adds things to what every shell shows:
- titles to the games and apps shelves, or a shelf of its own;
- sources to media;
- entries to settings;
- items to the recent list;
- pages of its own.

Three kinds of plugin set what it has to do:

- **An emulator**: its games are among the console's own in Games. Each has a picture and a page, can be found by
  search, and starts the emulator with that game. The last one played shows in the recent list.
- **A streaming service**: it shows up in media beside the drives and media servers, and plays through Silverdash's
  player. What was being watched shows in the recent list.
- **An app built as pages**: it is in Apps like any app. Choosing it opens its pages inside Silverdash, with nothing
  else started.

The code is in `src/Silverdash360/Plugins/`. Three sample plugins are in `plugins/`:

| Sample | What it shows |
|---|---|
| `weather` | The ADK's WeatherApp sample as an app. It has a page the plugin draws, a setting, and an entry in settings' own list. |
| `starfall` | The ADK's StarfallApp sample as a game among the console's. It has an action on its title page and a setting. |
| `streams` | Public test streams under Media, over https and HLS through the relay. Each one played goes on the recent list. |

## How it fits in

- **Every shell draws the same lists**, so a plugin adds to those lists and shows up in every shell, with no shell
  changed. The lists are:
  - the shelves, `DashboardContext.Shelves` (`Lists/Shelf.cs`);
  - the recent list, `HomeLists.Recent`;
  - media, `MediaMenu.Entries`;
  - settings, `SettingsMenu.Entries`.

  `ModuleRegistry.Register` adds a section to the hub alone, so it is not the hook for plugins.
- **A title is a `TitleEntry` everywhere.** Pages, search, the shelves' filters and letters, and the shells all take
  one, so a plugin's title is a `TitleEntry` too. Its `Plugin` field says where it came from.
- **Shells are separate.** The assemblies in `Shells\` are shells: one look at a time, picked by the `Shell` setting.
  Plugins are in `Plugins\`. Any number of them run at once, under whichever shell is in use.

## A plugin on disk

```
Plugins\
  <id>\
    plugin.dll          the assembly, with [assembly: SilverdashPlugin(...)]
    plugin.json         what Silverdash reads without loading the assembly
    Assets\             the plugin's own files: pictures, Strings\<language>.txt
Data\Plugins\<id>\      what the plugin keeps: settings.txt, and its files (ReadData, WriteData)
```

`plugin.json` is read at every start, before anything else of the plugin's. That is how settings can list a plugin,
and say why it is off, without loading it:

```json
{
  "id": "retro", "name": "Retro games", "version": "1.2.0", "api": 1, "author": "...",
  "description": "...",
  "assembly": "Someone.Retro",
  "shelves": [ { "id": "retro", "name": "Retro", "order": 35 } ]
}
```

- **`id`**
  - It is the folder's name. A folder whose name differs is an error.
  - It must match the attribute's id.
  - It prefixes the plugin's keys: a title's key is `retro:<key>`.
- **`api`** is the `PluginHost.ApiVersion` it was built for (1 now). Silverdash runs the ones from
  `PluginHost.OldestApiVersion` to its own; any other plugin is left off, and settings says why. The store hides plugins
  whose entry gives an `api` this Silverdash doesn't take, and an install checks the package's before it replaces
  anything.
- **`minSilverdash`** (optional) is the lowest Silverdash version it runs on, such as `1.0`, checked the same way.
- **`assembly`** (optional) is the assembly's name, which its native image goes by.
  - Without it, the name is read from `plugin.dll`'s metadata.
  - It must be a name no other assembly in the app uses, such as `<Author>.<Plugin>`. The native image is compiled
    from a copy beside `default.xex`, where names are flat, so a plugin whose name is taken is left off.
- **`shelves`** (optional) are sections of the plugin's own, made with the games and apps shelves, before any plugin
  code runs. Their ids must not be taken (`games`, `apps`, `home`, `media`, `store`, `me`, `settings`). The `order` places a
  shelf among the sections: games are 20, apps 30.

## Writing one

A plugin is a .NET 10 class library built against Silverdash's own build. `plugins/Plugin.targets` sets it up. A
project sets `PluginId` and `AssemblyName`, then imports the targets:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <PluginId>retro</PluginId>
    <AssemblyName>Someone.Retro</AssemblyName>
  </PropertyGroup>
  <Import Project="..\Plugin.targets" />
</Project>
```

The targets give the project these references, and copy none of them:
- `Silverdash360` (Silverdash360.dll, which the project in `src/Silverdash360` builds);
- the ADK's `Adk360.Controls` and `Adk360.Platform`;
- Avalonia 12.2.1, for its XAML compiler.

The app has all of these at run time. A second copy would make types the app doesn't know.

A plugin can only use the framework assemblies Silverdash's package has. `System.Text.Json` isn't one of them, so the
Weather sample reads its JSON with Silverdash's `JsonReader` (`Silverdash360.Core`). A library of the plugin's own
goes in its folder as `<assembly name>.dll`, where Silverdash finds it when the plugin asks for it. It runs through
the JIT.

`Silverdash360Bin` is where Silverdash's build is: `src\Silverdash360\bin\<configuration>\net10.0\` by
default. Build Silverdash first, then the plugin:

```
dotnet build -c Release src\Silverdash360
dotnet build -c Release plugins\weather\Weather.csproj
```

The build lays the plugin out in `bin\Release\Plugins\<id>\` with `plugin.dll`, `plugin.json` and `Assets\`. Copy
that folder into `Plugins\` beside `default.xex`, by FTP or XBDM, and start Silverdash again.

### The code

```csharp
[assembly: SilverdashPlugin("retro", typeof(RetroPlugin), PluginHost.ApiVersion)]

public sealed class RetroPlugin : IPlugin
{
    // On a worker thread, once the first frame is up. Register what the plugin adds; leave slow work to what's
    // registered, which Silverdash calls when it needs it.
    public void Start(PluginHost host)
    {
        host.AddTitles(new RomTitles(host));
        host.AddSetting(PluginSetting.Text("folder", "ROM folder", "Where the ROMs are, such as /Usb0/Roms"));
        host.AddPage("system", args => PluginPageContent.Of(new SystemList(host, args)));
    }

    // Silverdash is about to start a title or start again: stop threads, write what's kept, within 2 seconds. Start is
    // called again when the title didn't start after all.
    public void Stop() { }
}
```

Everything a plugin uses is in `Silverdash360.Plugins` (`PluginApi.cs`, `PluginHost.cs`). The app types it takes from
elsewhere are few, all already shared with the shells:
- `TitleKind`;
- `MenuEntry`;
- `IMediaSource`, `MediaEntry` and `MediaKind`.

For pages it can also use the ADK's controls. `PluginHost.ApiVersion` covers only that surface, and moves apart from
`ShellRegistry.ApiVersion`.

`PluginHost` is the plugin's handle on Silverdash:

| Member | What it is |
|---|---|
| `Id`, `Name` | the plugin's id and name, from plugin.json |
| `Folder`, `FolderPath` | `Plugins\<id>` for System.IO, and the same folder as the file browser names it (`/Hdd1/...`) |
| `Settings` | the plugin's own keys: `Get`, `Set`, `GetBool`, `SetBool`, kept in `Data\Plugins\<id>\settings.txt` |
| `ReadData(name)`, `WriteData(name, bytes)` | files the plugin keeps in `Data\Plugins\<id>\`; they block, so not on the UI thread |
| `Files` | the console's drives, as the file browser has them |
| `Picture(key, read, done)` | decodes a picture through the dashboard's image queue and limits |
| `Relay(uri, headers)` | an `http://127.0.0.1` address the player can open for `uri`, https too, fetched with those headers (see "Media") |
| `Text(key, fallback)` | a string in the language shown, from `Assets\Strings\<language>.txt` (key=value), else `en.txt` |
| `AddTitles`, `AddMediaSource`, `AddSetting`, `AddMainSetting`, `AddPage`, `AddRecent`, `HidePlayed` | what the plugin adds (below) |
| `TitlesChanged()`, `MediaChanged()` | what it lists changed: Silverdash asks again and the shell refreshes |
| `Navigate(page, query)`, `OpenTitle(key)`, `OpenMedia(source, folder)`, `Play(list, entry)`, `ShowStatus(text)` | going places |
| `Launch(path, folder, commandLine)` | starts an executable (`/Hdd1/...`) with its folder as D: and a command line; Silverdash ends |
| `Log(...)` | a line in Silverdash's log, after the plugin's id |

## Games and apps

`host.AddTitles(source)` registers an `ITitleSource`. Its `List()` gives `PluginTitle`s, on a worker thread, and may
take seconds. Each `PluginTitle` has these fields:

| Field | What it is |
|---|---|
| `Key` | unique in the plugin and the same from run to run. The title's key is `<id>:<Key>`. |
| `Name`, `Publisher`, `Description` | as the title page and the shelves show them |
| `Kind` | `Game` or `App`: the shelf it joins |
| `Shelf` | one of the plugin's declared shelves instead, by id |
| `Collection` | such as "Mega Drive": the title's source line, and a choice in the shelf's filter |
| `Icon`, `BoxArt`, `Backdrop` | `Func<byte[]>`: a PNG or JPEG, read on a worker thread only when it's shown |
| `Start` | what A does, on the UI thread: `host.Launch(...)`, or `host.Navigate(...)` for a page app |
| `Actions` | `MenuEntry`s on its page after Play |
| `PlayedAs` | the title ID it starts as, such as an emulator's, for the recent list |

How Silverdash takes them:
- **The library.** `PluginRegistry` lists every source once the plugins have started, and again on `TitlesChanged`.
  It makes a `TitleEntry` of each title, with `TitleId` 0, the key, and `Plugin`.
  - `Library.SetPluginTitles` keeps them apart from the console's titles, and merges them into what's shown: `Titles`,
    `Games` and `Apps`, in their order, `Find(key)`, and search.
  - The console's titles show first. A plugin's titles join when its source answers.
  - Plugin titles aren't in the library cache.
- **Where code assumes a console title**, a title with `Plugin` set goes to the plugin instead:
  - Starting it: `DashboardContext.Launch` calls `PluginRegistry.Start`, which writes the recent line, then calls
    `Start`.
  - Its pictures: `ImageService.TitleArt`, `BoxArt` and `Backdrop`.
  - Its source line: `Source` is `Collection`, or the plugin's name.
  - It counts as installed.
  - Its page: `TitlePage` has Play, then its `Actions`. It has no stored content, rename or Marketplace details.
- **Shelf options.** When a shelf has plugin titles, its Show filter gains these choices:
  - "The console's" (titles from no plugin), and "Silverdash games" or "Silverdash apps" (every plugin's titles);
  - each plugin by name;
  - each of a plugin's collections, when it has more than one.

  A shell's games or apps section lists the console's and Silverdash's as entries, but not each plugin or collection.
- **A shelf of its own.** A shelf declared in plugin.json is made with the others (`Shelves.Create`), so every shell
  shows it as a section. It holds the plugin's titles whose `Shelf` is its id.

## Media

`host.AddMediaSource(source)` adds an `IMediaSource`, the interface the drives and media servers implement.
- `MediaMenu.Entries` lists it after the media servers.
- `MediaService.Find` finds it by key.
- `MediaPage` browses it.
- `PlayMedia` plays it.

Three more interfaces on the source are optional:

- **`IMediaSourceArt`**: a picture for an entry, read on a worker thread.
- **`IMediaSourceState`**:
  - `Detail` is the menu entry's line (signed in as..., not signed in).
  - `CanOpen` says whether the source opens.
  - `Open` is what A does when it can't, such as opening the plugin's sign-in page.
- **`IMediaSourcePage`**: one of the plugin's pages, opened instead of the media page, for a service whose browsing
  doesn't fit folders.

What the player can play limits what a streaming plugin can do (the ADK's `docs/media.md`):
- **No https or headers.** The player plays from a file or from `http://`, HLS included, but not `https://`, and it
  sends no request headers. `PluginHost.Relay(uri, headers)` covers both:
  - It gives an address on Silverdash's media server (`LocalMediaServer`, port 4602, `/fetch/`).
  - The server fetches `uri` through HttpClient, https included, with the headers and the player's range. It hands
    over the answer as it comes.
  - An HLS playlist has each URL turned into a relay address with the same headers: variants, segments, keys and maps.
    A master playlist keeps one variant, the best up to 3 Mbit/s: the player opens every variant listed at once, and
    it decodes in software.
  - `PlayerSource` returns that address. The player doesn't connect to it: the media server's addresses go to the
    player's callback I/O (the ADK's `MediaPlayer.Open(url, fetch)`), which the server answers directly, so no socket
    on loopback carries the stream and the player's pace holds the fetch back.
- **Sockets.** The ADK's host gives the app 128 TCP sockets (XAM's own default is 32), shared by the media server's
  fetches, the debug server, the FTP server and every plugin's, and a closed socket stays held for a while. The relay
  uses at most 4 connections per server, kept between requests, each with the title's 63 KB receive buffer (4.2 MB/s
  from a server 15 ms away, where a stream needs under 1). XAM keeps what all the app's sockets have received and not
  read in one pool of about 270 KB: several sockets with buffers above 64 KB stall each other, or get reset, as soon
  as their readers fall behind (the ADK's `docs/media.md`, "Network memory"). A plugin should keep the title's
  buffer, and its connections few: one `HttpClient`, kept.
- **No DRM.** A service whose streams have DRM can't play.

## Settings

When any plugin is installed, settings has a **Plugins** entry, after Dashboard style. Its page lists each plugin with
its version, author and state: on, off, failed, or a change waiting for the next start. A plugin's own page has these
rows:
- **Turned on.** On a console it takes effect at the next start, as an assembly in use can't be replaced there; on a
  PC at once (see [On a PC: no restart](#on-a-pc-no-restart)). The setting is `plugin.<id>` in Silverdash's settings.
  An off plugin isn't loaded at all.
- **The settings the plugin declares.** Each shell draws them; the values go in the plugin's `Settings`:
  - `PluginSetting.Switch(key, title, on)`: A turns it on and off.
  - `PluginSetting.Choice(key, title, values, names)`: with two values A goes to the other; with more, A shows them
    as a menu, the one in use marked.
  - `PluginSetting.Text(key, title, description)`: typed on the console's keyboard.
  - `PluginSetting.Action(title, run)`: A runs it.

  `Changed` is called after a value changes.
- **Its version.**
- **Why it failed**, when it did.

`host.AddMainSetting(() => entry)` adds one entry to settings' own list, after Dashboard style. It is for something
the user changes often, such as a sign-in. A plugin has one; a second call replaces the first.

## Recents

The profile's played titles can't hold a plugin's: an emulator's game is played as the emulator, and a page app or a
video isn't a title at all. Silverdash keeps its own list as well:

- **`Data\recent.txt`** (`RecentStore`) has one line per item: the time, the key, and the title ID it starts as. The
  newest are last, and 100 lines are kept.
  - Starting a plugin title writes its line **before** the title starts, because starting another title ends
    Silverdash.
  - `host.AddRecent(key, name, art, start)` writes a line too. It puts an item on the list that isn't a title, such
    as a video to go on watching: a `TitleEntry` of `TitleKind.Media`, which no shelf shows. A starts it.
- **`HomeLists.Recent`** merges the two lists by time, the disc still first:
  - Silverdash's lines whose item a running plugin still has;
  - the profile's played titles.
- **No double entries.**
  - When a line has a title ID (`PlayedAs`), the profile's entry for that ID is dropped if it was played from a
    minute before the line to 12 hours after. The game shows once, as the game.
  - `host.HidePlayed(titleId)` keeps an ID off the list for good, such as an emulator played alone.
- A plugin title's `LastPlayed` comes from its line, so a shelf sorted by Last played puts it in its place.

## Pages

A plugin can't use a shell's look, because the shells are built apart and the user picks one. `host.AddPage(name,
make)` registers a page. `make` gets `PageArgs` (the name, the query, whether it's shown again on the way back) and
returns `PluginPageContent`, one of two kinds:

- **A list page (`ListPage`)**: a title, a line under it, rows (`ListRow`: title, subtitle, detail, art, what A does,
  dimmed), a legend and an empty text. The plugin raises `Changed` when the rows change.
  - Silverdash's page draws it as its list pages are.
  - A shell that is an `IShellPages` may draw it its own way, from `PluginPages.Resolve`.
- **A view**: any Avalonia control, which fills the page. The plugin draws it, so it looks the same in every shell. B
  goes back unless the view handles it.

`Left` is called when the page is left.

Every plugin page is at one address, `/Pages/PluginPage.xaml?plugin=<id>&page=<name>&...`. Its factory is asked when
the page is opened, so a plugin that started late still has its pages, and the frame's routes are fixed at the start.
Silverdash's own plugin pages are there too: the list of plugins (`page=plugins`), and a plugin's page in settings
(`page=settings&id=<id>`).

## Loading, threads and failures

Every plugin runs in Silverdash's process, with nothing between them. A plugin that crashes the runtime crashes the
dashboard. What can be done is done:

- **At the start, in this order** (`Dashboard.Start`):
  1. Every plugin.json is read (`PluginRegistry.Discover`).
  2. The shelves are made.
  3. The assemblies of the plugins that are on are loaded (`LoadAssemblies`).
  4. The shell is made.
  5. Once the first frame is presented, each plugin is made and its `Start` called, in turn, on one worker thread
     (`StartAll`). The titles are listed after that.

  An assembly loaded from its native image takes a few milliseconds. What the plugins add appears as the library's
  titles do, through `Library.Changed`.
- **Native images.** A plugin is compiled to native code on the console the first time it's loaded, as a shell is
  (`PluginImages`).
  - The compile runs in place of the app: the title starts again, compiles every new plugin and style in one go, with a
    screen that names them, and starts the app again.
  - A changed `plugin.dll` is compiled again, because its image fits only the file it was made from. A new Silverdash
    compiles them all again, because an image is also tied to the assemblies it was compiled against.
  - A compile that fails is tried once more, then left until the plugin or Silverdash changes.
  - A plugin that can't be compiled, or whose assembly name can't be read, runs through the JIT.
  - The images of plugins that are gone are deleted at the start.
- **The JIT's memory.** Code with no native image (a plugin not compiled, a library in its folder, generic instances
  the compiler didn't see, `System.Linq.Expressions`, `dynamic`) is compiled into one fixed pool of 8 MB for the
  whole run, of which Silverdash uses up to about 1.3. Nothing in it is freed. When it's full the app ends, with a
  message that says so. Avoid `dynamic` and compiled expressions, and ship few libraries.
- **Threads.**
  - Worker threads: `Start`, `List`, art, media calls and `Stop`.
  - The UI thread: page factories, a title's `Start` and actions, list rows' `Run`, and settings' `Changed`.
- **Errors.** Every call into a plugin is in a try/catch:
  - A plugin that fails to load, or whose `Start` throws, is off for the run. Settings shows the error.
  - A `List` that throws leaves that source's titles out. The error shows on the plugin's page.
  - A setting, a menu entry, a title's `Start` or a media source that throws shows "<plugin> failed" with the error at
    the bottom of the screen, and the dashboard goes on.
  - A page that fails shows a page saying so.
  - A picture that fails isn't shown.
- **The way out.** A file named `plugins-off` beside `default.xex` starts Silverdash with no plugin loaded, whatever
  the settings say, as `shell-hub` does for shells.
- **Stopping.** `Stop` is called on every running plugin before Silverdash starts a title, starts again, or returns to
  the console's dashboard; on a PC also before the plugin is replaced, removed or turned off while Silverdash runs.

### On a PC: no restart

On a PC ([docs/pc.md](docs/pc.md)) plugins and shells follow their folders while Silverdash runs
(`PluginImages.HotReload`). A console is as described above: a plugin's file is in use until Silverdash ends, and its
native image is compiled at a start.

- **How they're loaded.** Each plugin and shell is loaded from its file's bytes into an assembly context of its own
  (`Silverdash360.Pc/Services/PluginContext.cs`). The file stays free to be written over or deleted, and a second
  version of the same assembly name can be loaded while the first is still in memory. Silverdash360, the ADK,
  Avalonia and .NET come from the app, so `IPlugin` is the app's; a library beside `plugin.dll` is loaded the same
  way, with it.
- **What starts it.** `PluginRegistry.Rescan` reads `Plugins\` again. It's called a moment after anything in
  `Plugins\` or `Shells\` changes (`PluginWatcher`: a copy by hand, a build's output, the store), and when a plugin is
  turned on or off. The store puts a plugin in place, or deletes it, at once (`StoreInstaller`), with no
  `StorePending` and no **Restart Silverdash** row.
- **A plugin that went, changed or was turned off** (its `plugin.json` or `plugin.dll` differs in size or time) is
  taken off: `Stop` is called, with two seconds to finish, and its titles, recent items, media sources, settings,
  pages and decoded pictures go. If one of its pages is the page shown, that page is left.
- **A plugin that's new** is read, loaded and started as at a start, and its titles listed. A changed plugin is
  taken off and then is new.
- **Shelves.** When the shelves the running plugins declare change, the shelves and the shell are made again
  (`Dashboard.RemakeShell`). The page shown stays, and B goes back to the new home; when the home is the page shown,
  it's shown again at the section it was at.
- **Shells.** Picking another dashboard style makes it at once and shows its home, with nothing to go back to. The
  shell in use is made again when its file in `Shells\` is replaced; when the file is taken away the hub is shown,
  saying why. A shell that's made again isn't told that the one before is gone: what that one subscribed to stays
  subscribed, so a shell shouldn't do lasting work from events alone.
- **What isn't replaced.** A plugin's or shell's old code stays in memory until nothing uses it, which may be never:
  a thread it left running goes on running, so `Stop` has to end what `Start` began. Compiled XAML and files read
  from the plugin's folder are the new version's. `avares://` addresses into a plugin's own assembly are untried
  with plugins loaded this way, and Avalonia finds such an assembly by its name, so an updated plugin may get its
  earlier version's: read a plugin's files from its folder (`host.Folder`) instead.
- **Debug server:** `plugin.rescan` reads the folder now, `plugin.enable <id> on|off` is the switch, `shell.pick <id>`
  picks a style and `shell.info` says which is in use. `tests/pc_plugin_tests.py` drives all of this with no window.
- **Debug server** (`Debugging/PluginCommands.cs`):
  - `plugin.list`: each plugin's state, error, assembly, titles, pages and shelves.
  - `plugin.titles <id>`: what its sources last gave.
  - `plugin.relist <id>`: lists its titles again.
  - `plugin.page <id> <page> [key=value...]`: opens one of its pages. `""` as the id opens Silverdash's own,
    `plugins` or `settings id=<id>`.
  - `plugin.recent`: `recent.txt`'s lines and the recent list as shown.

## An emulator plugin

No emulator plugin is built yet. One would work like this:
1. `Start` registers a title source. It also adds settings: the ROM folders (text, or the file browser's folder
   picking) and the emulator's path.
2. `List` scans the folders for each system's extensions. It gives each ROM a `PluginTitle` with:
   - `Collection` set to the system;
   - `Icon` and `BoxArt` read from a picture beside the ROM, or in an art folder;
   - `PlayedAs` set to the emulator's title ID;
   - `Start` calling `host.Launch(emulatorXex, null, "\"" + romPath + "\"")`.
3. The game is in Games among the console's, or on the plugin's own shelf. The filter shows one system, and the
   recent list shows the game.

This relies on the emulator reading the ROM from its command line, which `XamLoaderLaunchTitleEx` passes. An
emulator that doesn't read one can only be started, not given a game.

## Decided

- **Folder.** Plugins are in `Plugins\`, and shells stay in `Shells\`.
- **Signing.** Plugins aren't signed or listed anywhere: whatever is in `Plugins\` is loaded unless it's turned off.
- **Welcome screen.** It doesn't offer the plugins.
- **Removing a plugin.** Deleting its folder removes it. Its data in `Data\Plugins\<id>\` and its lines in
  `recent.txt` are left, and `recent.txt` stops showing them.
