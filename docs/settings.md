# Settings

![Settings](images/settings.webp)

| Setting | |
|---|---|
| **Theme** | The wallpapers and colours: see [Themes](#themes) |
| **Dashboard style** | Silverdash360's own hub or another style that's installed, shown when there is one: see [Dashboard style](#dashboard-style) |
| The plugins' own settings | Such as the Weather plugin's, for the plugins that have some |
| **Plugins** | The plugins installed, shown when there are some: what each adds and its settings, and a switch to turn it off. See [The store](store.md) for getting them |
| **Language** | The language Silverdash360 is in: the console's, as its own apps pick it, or another there's a translation for. Silverdash360 starts again in the one picked: see [Translating](translating.md#which-language-is-shown) |
| **Set the clock from the internet** | Sets the console's clock when it's clearly wrong: see [The clock](#the-clock) |
| **System settings** | The console's own settings, as the Xbox Dashboard has them: see [System settings](#system-settings) |
| **Storage** | Everything stored, largest first |
| **Search** | Find a game or app |
| **File browser** | Every file on the console's drives |
| **FTP server** | The console's drives over the network, on or off now: see [FTP server](#ftp-server) |
| **Start the FTP server with Silverdash** | Starts it whenever Silverdash360 starts |
| **FTP user name**, **FTP password** | What FTP clients log in with |
| **Welcome screen** | The basic settings, as at the first start: see [Welcome screen](#welcome-screen) |
| **Scan folders** | More folders to look in for games and apps, besides each drive's `Games` and `Apps`: see [Scan folders](#scan-folders) |
| **Refresh library** | Reads every package again, add-ons, saves and videos too, for when something is missing or out of date |
| **Removed from the library** | The games and apps taken out with **Remove from library** on their pages; A on one puts it back: see [A title's details](games-and-apps.md#a-titles-details) |
| **Sign in** | Signs a profile in |
| **System version**, **Console time** | The console's |
| **Running as title**, **Running from** | The title ID Silverdash360 runs as, and its folder |
| **Version** | Silverdash360's version, build and commit. It also says when some of Silverdash360's files are missing: install it again then |
| **Check for updates** | Looks for a new version: see [Updating](updating.md) |
| **About**, **Digiex**, **Built with** | Where Silverdash360, its makers and the kit it's made with are on the web. On a [PC](pc.md), A opens the page in your browser, and **Game and app sources** switches each launcher's and store's games on or off |
| **Return to the Xbox Dashboard** | Leaves Silverdash360 for the console's own dashboard, as **Xbox Dashboard** in apps does, even where Silverdash360 is the default dashboard |
| **Debug server** | For testing and development, off unless you turn it on: see [Debug server](#debug-server). With it on, anyone on your network can control Silverdash360 |

## System settings

**System settings** has the Xbox Dashboard's Console Settings and Network Settings, page by page in its order, with its choices, and changes them as it does:

| Page | Settings |
|---|---|
| **Display** | HDTV Settings (or Screen Resolution), Screen Format, Reference Levels (or Black Level), PAL Settings, HDMI Color Space, Display Discovery, Screen Saver, 3D TV, TV Size |
| **Audio** | Digital Output, Sound Effects, Ratings Collection Sound |
| **Language and Locale** | Language, Locale |
| **Clock** | Date and Time, Time Format, Time Zone, Daylight Saving |
| **Startup and Shutdown** | Startup, Auto-Off, Background Downloads |
| **Auto-Play**, **Auto-Downloads**, **Remote Control** | On or off, and which remotes |
| **System Info** | The console's serial number and ID, the versions, and the codes support asks for |
| **Console Name** | Xbox 360, Living Room, Family Room, Game Room, Bedroom, or a name of your own (Custom...) |
| **Network Settings** | Configure Network (IP Settings, DNS Settings, Wireless, PPPoE Settings, Advanced Settings, Restore to Factory Defaults), Test Xbox Live Connection, Network Statistics, and the address, mask, gateway and DNS servers in use |

Only what your cable, TV and region have is shown, as in the Xbox Dashboard: PAL Settings, for one, only on a PAL console. TV Size is shown for a TV that gives its size; the Xbox Dashboard shows it only for a 3D TV, as 3D games use it. Most changes take effect at once.

- **HDTV Settings** lists what your display takes, as the Xbox Dashboard does: its best resolution first as **Optimal Resolution**, 480p, 720p, 1080i and 1080p (greyed when an HDMI TV doesn't take them), then the others it takes. Silverdash360 starts again in the one chosen and asks whether to keep it. If you don't say yes within 10 seconds, as when the TV shows nothing, it tries the console's next timing for that resolution (HDMI, DVI and VGA), and when there's none, goes back to the old resolution.
- **PAL Settings**: kept only if you say yes within 10 seconds too.
- **Screen Format**, **Reference Levels** and **HDMI Color Space**: Silverdash360 starts again to use them.
- **Display Discovery** and **3D TV**: the console restarts, once you say yes to restarting now. Turning Display Discovery off goes to 640 x 480, normal screen format and digital stereo, as the Xbox Dashboard does.
- **Time Zone** and **Daylight Saving** keep the clock at the same local time, unless Xbox Live sets the clock; **Date and Time** can't be changed then either.
- **Startup**: from the next start. A dashboard set up with DashLaunch starts in place of the Xbox Dashboard.

- **Network Settings**: each page's **Done** saves its settings, and the network uses them at once. **Wireless** lists the networks found, strongest first; choosing one asks for its key, then says within 20 seconds whether the console joined it. The console uses a plugged-in network cable instead, so with one in, the network is only saved. **Test Xbox Live Connection** checks the network, the Internet and Xbox Live. **Network Statistics** does too, then measures latency and packet loss, upload and download speeds against Xbox Live's test servers, and on wireless the signal strength and Wi-Fi speed. Each test takes about 10 seconds.

- **System Info**: the Xbox Dashboard's hidden **Reset System Settings** is here too. On the System Info page, press the Xbox Dashboard's button sequence (LT, RT, X, Y, LB, RB); after you say yes, the console's settings go back to the factory's and it restarts. Your games, profiles and saves stay.

Connected Devices isn't here yet, nor Network Settings' PC and Windows Media Center tests, ad-hoc networks and wireless bridges.

## DashLaunch

On a console with [DashLaunch](https://github.com/cOzInABox/dashLaunch), **DashLaunch** opens its settings: what starts with the console, the quick launch buttons, its five plugins, and its patches and network options. Each option is listed by the name it has in DashLaunch's `launch.ini`, with what it does under it.

- **Where they're kept.** DashLaunch reads the first `launch.ini` it finds: on the USB drives, then the hard drive, then the console's built-in memory. Silverdash360 edits the first one on a USB drive or the hard drive, and the page names it.
- **A file in the console's built-in memory** (a built-in memory unit or the flash) is shown but never changed by these settings. With no file on a drive, the page lists its settings and offers **Copy it to a drive to change it**: the copy starts with the same settings, and DashLaunch reads it in place of the built-in one whenever that drive is connected as the console starts. The drive suggested is the one the plugins it loads are on, else the hard drive, where the store puts DashLaunch plugins. With no file anywhere, it offers to make an empty one.
- **When they apply.** A change is saved at once, and DashLaunch uses it the next time the console starts. The file as it was before the last change is kept beside it as `launch.ini.bak`. The file as it was before Silverdash first changed it is kept as `launch.ini.original`, which is written once and never again.
- **Paths.** A program is picked from the library, or typed as DashLaunch writes it, such as `Hdd:\Apps\Name\default.xex`. DashLaunch reads only letters, digits, spaces and `. _ - ( ) $` in a path.
- **Asked first.** Turning the Guide off (`nohud`), letting the console find system updates (`noupdater` off) and unblocking Xbox Live (`liveblock` off) are asked about before they're saved.

The rest of the file, comments and options Silverdash360 doesn't know included, is written back as it was.

## The clock

A console that's been without power can come back with its clock years off, and then no secure connection works: no art, no store, no updates. With **Set the clock from the internet** on, as it is unless you turn it off, Silverdash360 asks an internet time server when the clock is older than your version of Silverdash360, and sets it. It leaves the clock alone otherwise. The time zone and daylight saving are the console's own settings.

Times and dates are written the way your language and country do, and the hub's clock goes by the console's **Time Format**.

## Dashboard style

A dashboard style replaces the whole look, with the same games, apps, media and settings in it. **Dashboard style** lists the ones in Silverdash360's folder, and A on one starts Silverdash360 again in it. A new style is compiled for the console first, which takes a while once. If a style doesn't start, Silverdash360 shows its own hub, says why, and doesn't try that style again until you pick it again or it's updated. On a PC a style is shown as soon as it's picked, without starting again.

## Welcome screen

![Welcome](images/welcome.webp)

The welcome screen, **Welcome to Silverdash360**, opens at the first start with the basic settings: the language, setting the clock from the internet, and whether the FTP server starts with Silverdash360, with its user name and password once it does. It opens again after an update that adds basic settings, with those marked **new**: so it does after moving from 0.5.0 or older. Continue or B goes on to Silverdash360. **Welcome screen** in settings opens it any time.

## Themes

![Theme](images/theme.webp)

The theme follows the console dashboard's own by default (**Same as the Xbox Dashboard**), so your wallpapers come with you. **Theme** lists the themes built into the console's dashboard and those installed on the console; A uses one. Each profile keeps the theme it picked, and so does nobody signed in: signing out shows the one picked with nobody signed in, or Silverdash360's own colours if none was. The built-in themes (Spectrum, Day and Night) are read from the console's own dashboard files, so they're the ones your dashboard version has; the dashboard's Xbox 360 theme isn't among those files, so Silverdash360 shows its own colours for it. A theme's four wallpapers go to the sections as they went to the first dashboard's blades: the first (Xbox Live's) to home, apps and me, the second to games, the third to media and the fourth (System's) to settings. Its colours go to Silverdash360's. **Silverdash** is Silverdash360's own colours and no wallpaper. **Blades (Default)** and **Blades (Carbon)** are colours after the two styles of the first Xbox 360 dashboard, with no wallpaper; as its blades did, each section has a colour of its own: me is Xbox Live's orange, games green, media blue, apps the Marketplace blade's and settings the System blade's. Picture themes made in the Xbox Dashboard from your own pictures work too. If the dashboard's theme for your profile is a theme package that's no longer installed, such as one from an older dashboard, Silverdash360 shows its own colours and settings names the missing theme.

## Theme editor

**Edit current theme**, the first row of **Theme**, makes a theme of your own, starting from the one shown:

![Theme editor](images/theme-editor.webp)


- **Colours**: the accent, secondary text, panels, the selected panel and the three colours of the background. A on one opens a grid of colours; the dashboard takes each on as you move, A keeps it and B puts the old one back.
- **Wallpapers 1 to 4**: for home, apps and me, for games, for media, and for settings, as a theme's are. A wallpaper can be none, a JPEG or PNG picture on the console's drives (up to 4 MB), or any wallpaper of the built-in and installed themes, shown behind the list as you pick.
- **Save** makes it the custom theme of the profile signed in (or of nobody signed in, when nobody is) and uses it. **Save for nobody signed in too** also keeps it for when nobody is signed in.
- **Save as...** asks for a name and keeps it in Silverdash360 for everyone on the console; it's listed in **Theme** under that name. X on a saved theme there, twice, deletes it.

B leaves without saving and puts the colours back. Once saved, **Custom theme** in the theme list picks it again; it's listed for a profile that has one, or for nobody signed in when there's one for nobody.

## Storage

![Storage](images/storage.webp)

Everything stored on the console, largest first, by kind: games, apps, add-ons, title updates, saves and media. LB and RB filter it. A opens the title a package belongs to. Add-ons and saves are as Silverdash360 last read them: when you opened their title's page, or at the last **Refresh library**.

## File browser

Every folder and file on the console's drives. A opens a folder, plays a song, video or picture, or starts a `.xex`, or an original Xbox `.xbe` in the console's emulator. A content package shows its name and picture. A `.xex` or `.xbe` shows its game's or app's icon: its own when the file can be read, or else the library's or, with the console online, x360db's. Most games' files are encrypted, so theirs come from the latter two.

Y on a `.xex` or `.xbe` adds it to the library, wherever it is: pick **Games** or **Apps** for the shelf it's listed on. Y on one added before moves it to the other shelf, or **Remove from library** takes it out again; the file itself stays where it is. See [What's listed](games-and-apps.md#whats-listed).

Y on a folder has the library scan it: see [Scan folders](#scan-folders).

## Scan folders

Silverdash360 looks for games and apps in each drive's `Games` and `Apps` folders. If you keep them elsewhere, or sorted into folders of their own such as `Games\360`, add those folders to scan:

1. In the [file browser](#file-browser), go to the folder that holds the games' folders, such as `Hdd1\Games\360`.
2. Select it (don't open it) and press Y.
3. Pick **Scan for games** or **Scan for apps**.

Each folder in it is then looked in as the ones in `Games` are: its `default.xex`, or for apps also the `.xex` named after the folder (`Aurora\Aurora.xex`), and listed with the games or the apps. Only the folders right inside it are looked in, not folders inside those. The library is read again at once, and a game already found elsewhere is listed once.

A Games on Demand or Arcade package in a named folder under `Content\0000000000000000` isn't found by scanning that folder: the console reads those from the title's own folder. The library moves them there itself, as [Games and apps](games-and-apps.md#whats-listed) describes, the next time it reads the games. **Refresh library** does that read.

**Scan folders** in settings lists the folders scanned, with **Add a folder** to go to the drives. Y on one in the list scans it for the other shelf, or **Stop scanning** takes its games out of the library; the files stay where they are. A folder on a USB drive that isn't plugged in shows as not connected and is looked in again when it's back.

Original Xbox games kept as folders, with a `default.xbe` instead of a `default.xex`, are found the same way, so `Games\OG` can be scanned for games too.

## FTP server

The FTP server shares the console's drives while Silverdash360 runs. **FTP server** turns it on and off with A, and shows the address, user name and password while it's on. With **Start the FTP server with Silverdash** on, it starts by itself each time.

The user name is `xbox` and the password six digits made up at the first start; both stay the same until you change them. A on **FTP user name** or **FTP password** opens the console's keyboard to change it.

- Connect with plain FTP, such as FileZilla with **Only use plain FTP**; there's no TLS.
- Each drive is a folder: `Hdd1`, `Usb0` to `Usb2`, `Mu0`, `Mu1`, the console's built-in memory unit (`FlashMu`, `IntMu` or `MmcMu`, by the console's model), `Dvd` (read-only) and `Flash`, the console's flash memory with the system's own files (read-only).
- You can download, upload, rename and delete, and make and remove folders.
- FTP sends the password unencrypted, so use it on a network you trust.

## Debug server

**Debug server**, the last setting, turns on a TCP port (4601) that takes commands from a PC: what tests, `tools\deploy.py` and the other tools in the [repository](https://github.com/Digiex/Silverdash360) use (see [Debug server and tests](development.md#debug-server-and-tests)). A turns it on and off at once, and it stays as you left it the next time Silverdash360 starts. It's off unless you turn it on; builds made for testing have it on.

**It has no password.** While it's on, anyone on your network can control Silverdash360, read the files on the console's drives and start programs. Leave it off unless you're testing or developing, and then use it on a network you trust.
