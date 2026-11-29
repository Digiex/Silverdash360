# Silverdash360

Silverdash360 ist ein Dashboard für die Xbox 360: Es zeigt die Spiele und Apps auf Ihrer Konsole mit ihren Covern an und startet sie. Es spielt auch Ihre Musik, Videos und Bilder ab, von den Laufwerken der Konsole und von Medienservern in Ihrem Netzwerk, und gibt die Laufwerke der Konsole über FTP frei. Es ist in C# auf der konsoleneigenen Silverlight-Plattform mit [Silverlight360](https://github.com/Digiex/Silverlight360) geschrieben.

| | |
|---|---|
| ![Startseite](images/home.webp) | ![Spiele als Cover](images/games-covers.webp) |
| Startseite: zuletzt gespielt und die Apps | Ein Regal voller Cover, mit einer Überschrift für jeden Buchstaben |
| ![Spiele als Liste](images/games-list.webp) | ![Titeldetails](images/title-details.webp) |
| Dasselbe Regal als Liste | Die Details und Erfolge eines Titels |
| ![Medien](images/media.webp) | ![Profil](images/profile.webp) |
| Die Laufwerke, Medienserver und heruntergeladenen Videos | Ihr Profil und die Titel, die Sie gespielt haben |
| ![Suche](images/search.webp) | ![Einstellungen](images/settings.webp) |
| Suche beim Tippen | Einstellungen |
| ![Thema](images/theme.webp) | ![Themen-Editor](images/theme-editor.webp) |
| Themen | Der Themen-Editor |

## Was es kann

- **Spiele und Apps**: alles, was auf der Festplatte und auf USB-Laufwerken installiert ist, Games on Demand, Arcade, Indie und Demos, Spiele der ersten Xbox und Homebrew in den Ordnern `Apps` und `Games`, mit Covern und Store-Details aus dem Xbox Marketplace. [Spiele und Apps](games-and-apps.md)
- **Weiterspielen**: die zuletzt gespielten Titel und die Disc im Laufwerk, auf der Startseite.
- **Medien**: Musik, Videos und Bilder von den Laufwerken, von Daten-Discs und von DLNA-Medienservern wie Plex, und die Videos, die Sie von Xbox LIVE heruntergeladen haben. [Medien](media.md)
- **Ihr Profil**: Gamertag, Gamerscore und Erfolge. Jedes Profil hat seine eigenen Spielstände, sein Thema und seine gespielten Titel, und Silverdash360 bemerkt, wenn Sie sich über den Guide an- und abmelden. Es funktioniert auch, wenn niemand angemeldet ist. [Bedienung](getting-around.md#me)
- **Themen**: die Themen des Konsolen-Dashboards mit ihren Hintergrundbildern, seine integrierten Themen Spectrum, Day und Night, die Blades-Farben des ersten Dashboards und ein Themen-Editor, um eigene zusammenzustellen, jedes Profil mit seinem eigenen. [Einstellungen](settings.md#themes)
- **FTP-Server, Datei-Browser und Speicher**: die Laufwerke der Konsole über das Netzwerk, jede Datei darauf und was den Platz belegt. [Einstellungen](settings.md)
- **Updates**: Es meldet, wenn es eine neue Version gibt, und installiert sie. [Aktualisieren](updating.md)
- **Willkommensbildschirm**: die grundlegenden Einstellungen beim ersten Start und die neuen nach einem Update. [Einstellungen](settings.md#welcome-screen)

## Erste Schritte

1. [Installieren Sie es](install.md): Sie brauchen eine Xbox 360, auf der Homebrew läuft, das Basispaket von Digiex und das neueste Update von GitHub.
2. Finden Sie sich zurecht: [Bedienung](getting-around.md) erklärt die Steuerung.
3. Wenn etwas nicht stimmt, lesen Sie [Fehlerbehebung](troubleshooting.md), und [melden Sie es](issues.md) auf GitHub, wenn es dort nicht steht. Ideen für Funktionen gehören auch dorthin.

Silverdash360 wird von [Digiex](https://digiex.net) entwickelt. Der Quellcode ist auf [GitHub](https://github.com/Digiex/Silverdash360); unter [Entwicklung](development.md) steht, wie Sie es selbst bauen. Beiträge und Pull Requests sind willkommen: siehe [Mitwirken](contributing.md).
