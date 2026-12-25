# Silverdash360

A dashboard for the Xbox 360. It lists the games and apps on your console, with their box art, and starts them; plays your music, videos and pictures from the console's drives and from media servers on your network; and shares the console's drives over FTP. It runs on .NET 10 and Avalonia, built with the [Xbox 360 Homebrew App Development Kit](https://github.com/Digiex/Xbox360ADK).

**[Documentation](https://digiex.github.io/Silverdash360/)** · **[Download](https://github.com/Digiex/Silverdash360/releases/latest)** · **[Digiex](https://digiex.net)**

| | |
|---|---|
| ![Home](docs/images/home.webp) | ![Games as covers](docs/images/games-covers.webp) |
| Home: recently played and the apps | A shelf of covers, with a letter heading each letter |
| ![Games as a list](docs/images/games-list.webp) | ![Title details](docs/images/title-details.webp) |
| The same shelf as a list | A title's details and achievements |
| ![Media](docs/images/media.webp) | ![Theme](docs/images/theme.webp) |
| The drives, media servers and downloaded videos | Themes, and a theme editor of your own |

## Features

- **Games and apps** from the hard drive and USB drives: Games on Demand, Arcade, Indie, demos, original Xbox games and homebrew in `Apps` and `Games` folders, with box art from [x360db](https://github.com/xenia-manager/x360db) and the Xbox Marketplace and store details from the Marketplace, kept for offline use.
- **Jump back in** with the titles you played last, and the disc in the drive first.
- **Install a game from its disc** to a drive, as a game package or as a folder of its files.
- **Covers or a list**, sorted and filtered as you like, with letters to jump through a long shelf.
- **Media**: music, videos and pictures from the drives, data discs and DLNA media servers such as Plex, and the videos you downloaded from Xbox LIVE.
- **Your profile**, gamerscore and achievements. Each profile has its own saves, theme and played titles, and it works with nobody signed in too.
- **Themes**: the console dashboard's themes with their wallpapers, its built-in Spectrum, Day and Night, the first dashboard's Blades colours, and a theme editor to mix your own.
- **The store**: install homebrew apps, games and plugins on the drive you pick, from the Silverdash360 store and ConsoleMods.org's Homebrew Store, and keep them up to date.
- **Search**, **storage**, a **file browser** and an **FTP server**.
- **Updates itself** when there's a new version.

## Installing

You need an Xbox 360 that runs homebrew (RGH or JTAG).

1. Download `Silverdash360-Xbox360-<version>.zip` from the [latest release](https://github.com/Digiex/Silverdash360/releases/latest) and extract it into a folder called `Silverdash360`.
2. Copy the folder to the console, such as to `Hdd1:\Apps\Silverdash360`.
3. Start its `default.xex`.

The [installation guide](https://digiex.github.io/Silverdash360/install/) has each step and says what the release's other zips are for. After that, Silverdash360 offers each new version itself; a console still on 0.5.0 or older moves to it [in two steps](https://digiex.github.io/Silverdash360/updating/#from-050-or-older), by itself.

## Controls

| Button | |
|---|---|
| D-pad, left stick | Move |
| A | Play on home; open or select elsewhere |
| B | Back |
| START | A title's details on home |
| X | Search; your friends on me |
| Y | Open or close the disc tray on home; covers or a list on the shelves; sign in on me |
| BACK | A shelf's options |
| LB, RB | Switch sections at once |
| Left, right at a section's end | The next section, after a short pause |
| LT, RT | A screen back or forward |

More in the [documentation](https://digiex.github.io/Silverdash360/getting-around/).

## Problems and ideas

[Report a problem](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml) or [request a feature](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml) on GitHub Issues; look through the [open issues](https://github.com/Digiex/Silverdash360/issues) first. [Problems and ideas](https://digiex.github.io/Silverdash360/issues/) says what helps. For questions and chat, there's the [Silverdash360 thread on Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

## Contributing

Contributions and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) for how, and [Development](docs/development.md) for building and testing.

## Building it yourself

Set up the [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) (its getting started guide), cloned beside this
repository or named by the `ADK360` environment variable, then, from the ADK's folder:

```powershell
.\tools\Build-XboxApp.ps1 -Project <this repository>\src\Silverdash360\Silverdash360.csproj -Aot
```

The package is `src\Silverdash360\bin\Release\xbox`: copy the folder to the console and start its
`default.xex`. [AVALONIA.md](AVALONIA.md) has how it's put together, and [tests/README.md](tests/README.md) the debug
server and tests. The same code also makes a version for a Windows PC, with the games of Steam and the other launchers on it: [On a PC](docs/pc.md). The versions up to 0.5.2 ran on Silverlight; the last of them is on the `silverlight-autoupdate` branch.

## License

Silverdash360 is licensed under the PolyForm Noncommercial License 1.0.0, with an additional condition: projects made with it must reference this repository. See [LICENSE.md](LICENSE.md).

It's built with the [Xbox360ADK](https://github.com/Digiex/Xbox360ADK), which has its own license; [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists what a release holds besides (.NET, Avalonia, Skia, FFmpeg and others), and their license texts are in its `licenses` folder. Two files of the [Silverlight360](https://github.com/Digiex/Silverlight360) SDK are in `src/Silverdash360/Common`, under its license. The fonts are Noto Sans and Noto Sans CJK, under the SIL Open Font License 1.1 (`src/Silverdash360/Assets/Fonts`), and `src/Silverdash360/ssl/cert.pem` is Mozilla's root certificates, under MPL 2.0.

## Trademarks

Xbox, Xbox 360, Xbox LIVE and Silverlight are trademarks of the Microsoft group of companies. Plex, Bungie and the names and art of the other games, apps and themes shown in the screenshots belong to their owners. Silverdash360 isn't affiliated with or endorsed by any of them.
