# The store

The **store** section, after games and apps, installs homebrew apps, games and plugins on the console and keeps them up to date. It lists:

- **The Silverdash360 store's own apps**, under **Apps**, **Games**, **Plugins** and **Shells**: releases their developers publish on GitHub and register with [the store](https://github.com/Digiex/Silverdash360-Store). Each download is checked against the size and SHA-256 the store recorded.
- **ConsoleMods.org Homebrew Store**: the apps and games of Derf's Xbox 360 Homebrew Store, from [ConsoleMods.org's wiki](https://consolemods.org/wiki/Xbox_360:Homebrew_Store), in a section of their own. The store links to them as the wiki lists them; it doesn't host or check them.
- **Updates**: installed apps the store has a newer release of, with **Update all**.
- **Installed**: what the store installed, wherever it is.

The store's list is read from GitHub when you stay on the section, and again after half an hour. Without the internet it shows the list it read last.

## Installing

Press A on an app, then **Install**. An app or game asks which drive it goes on, the hard drive or a USB drive: an app goes in that drive's `Apps` folder and a game in its `Games` folder, in a folder named as the store names it, such as `Apps\DashLaunch`. It's listed under games or apps as soon as it's in place. An app with several programs and no `default.xex` asks which one is listed; you can add another in the [file browser](settings.md#file-browser) later.

The page shows the download and unpacking as they go, and **Cancel** there stops them. An install also stops by itself when the drive hasn't the room for it, or when the server sends nothing for a minute. The package is unpacked in a hidden `Apps\_store` folder on the same drive and moved into place only when it's whole, so a failed install leaves nothing half done. What a crash or a power cut leaves in `_store` is cleared the next time the store is read. Files keep the dates the archive gives them.

**Replacing an install.** When the app's folder is already there, whether from the store or copied over by hand, Silverdash asks before replacing it, once the new release is unpacked. **Replace it** and **Keep the one that's there** each show their version, number of files, size and newest file's date, with the larger and the newer marked. The comparison counts only the files the new release has, so an emulator's saves or settings in the folder don't make the old one look bigger or newer. B keeps the one that's there. An **Update** doesn't ask: you picked it by its version.

A **plugin** goes in Silverdash360's own `Plugins` folder, without asking for a drive. Silverdash is using its plugins while it runs, so a plugin installed or updated is put in place the next time it starts: **Restart Silverdash** on the plugin's page does that. It's then compiled for the console, with any other new ones at the same time, and Silverdash360 starts once more: see [It starts twice after adding a plugin](troubleshooting.md#it-starts-twice-after-adding-a-plugin). On a PC none of that is needed: a plugin installed, updated or removed is in use, or gone, at once.

Apps and plugins that need a newer Silverdash360 than yours aren't listed, and no update of one you have is offered until you've updated Silverdash360.

Items that come in several downloads, or that go somewhere other than a folder of `Apps` or `Games` (such as a profile's packages or a drive's root), say so on their page and can't be installed from Silverdash yet. Shells can't either.

### DashLaunch plugins

A DashLaunch plugin isn't an app: it loads each time the console starts and stays loaded under every game and dashboard. The store asks before installing one. It goes in `Hdd1:\DashLaunch\<name>`, and its file is written into a free plugin slot of DashLaunch's `launch.ini`, so it loads from the console's next start. That needs a `launch.ini` on a drive: when DashLaunch's is in the console's built-in memory, copy it to a drive in [Settings > DashLaunch](settings.md#dashlaunch) first. DashLaunch has five slots: when all are taken, nothing is installed, and [Settings > DashLaunch](settings.md#dashlaunch) > Plugins is where to free one. Uninstalling a plugin empties its slot. An update keeps the slot the plugin has and takes no new one: a plugin whose slot you emptied stays out, and its page in the store has **Have DashLaunch load its plugin** to put it back. An update never turns an app into a DashLaunch plugin; the store says to uninstall it and install it anew from its page, where it asks.

**An app that comes with a DashLaunch plugin.** Some apps have a plugin of their own in the same download. The app is installed like any other, and Silverdash then asks whether DashLaunch should load its plugin; on yes it goes into a free slot of `launch.ini`. The app's page in the store shows whether the plugin is loaded, and A there starts or stops that. DashLaunch can only be told to load it from the hard drive, the first USB drive or a memory unit, so install such an app on one of those. An update leaves a plugin that's loaded as it was when the console won't let its file go, and says so: restart the console and update again. Uninstalling the app empties the slot.

## Updates

Each app the store installs keeps the store's details of the release it came from in its folder, in `silverdash-store.json`. That's how Silverdash knows the version installed, on whichever drive it is, even after the drive was in another console. When the store has another release, the app shows **Update** and appears under **Updates**.

An update goes on the drive the app is on. Its files replace the old ones, and anything else in the folder stays, such as an emulator's saves and settings. An app the store's list names no version for has no updates; install it again to get the store's copy.

An app that's already on the console but wasn't installed by the store, such as one copied over FTP, shows **Install over it**: it puts the store's release on top of it, after asking as above, and from then on it's updated like the others.

## Uninstalling

**Uninstall** on an installed app's page deletes its folder, including anything the app kept in it, after asking. A plugin is taken off the next time Silverdash starts.

## For developers

The store's own listings, how to publish one and the format Silverdash reads are in [the store's repository](https://github.com/Digiex/Silverdash360-Store), and the Xbox 360 ADK packages an app for it ([its docs](https://digiex.github.io/Xbox360ADK/store/)).

Silverdash's side is in `src/Silverdash360/Services/Store`: `StoreService` reads the list and keeps what's installed, `StoreInstaller` downloads, unpacks and places packages, and `Lists/StorePages.cs` is the section and its pages, which every dashboard style shows. Packages are unpacked with [SharpCompress](https://github.com/adamhathcock/sharpcompress) 0.50.12 (MIT), not 1.0.0, which decodes a solid 7z block from its start again for each file (on the console, 35 seconds against 1.3 for 360sweeper's 208 files). Its Deflate is swapped for the runtime's (`SystemDeflateCompressionProvider`, System.IO.Compression's native zlib-ng): on the console a 47 MB zip unpacks in 2.6 seconds against 18 with SharpCompress's managed one. SharpCompress doesn't check what it unpacks, so each file's CRC-32 is checked as it's written. The debug server's `store.*` commands install, update and remove apps without the controller, and `store.age` makes an installed app look out of date to test updates.
