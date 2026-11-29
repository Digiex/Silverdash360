# Spiele und Apps { #games-and-apps }

Die Bereiche **spiele** und **apps** sind Regale mit allem, was auf der Festplatte und den USB-Laufwerken der Konsole installiert ist. Jeder Titel hat sein Cover von [x360db](https://github.com/xenia-manager/x360db), einem Archiv der Bilder des Xbox Marketplace, sonst vom Xbox Marketplace selbst, wo es auch die Xbox Steuerung herholt, oder das eigene Bild des Pakets.

**Xbox Dashboard** ist immer unter den Apps: Es startet die Xbox Steuerung aus dem Flash-Speicher der Konsole. Es startet sie auch dort, wo Silverdash360 als Standard-Dashboard eingerichtet ist, etwa mit DashLaunch, was das Beenden zum Standard-Dashboard nicht tun würde.

| | |
|---|---|
| ![Spiele als Cover](images/games-covers.webp) | ![Spiele als Liste](images/games-list.webp) |
| ![Apps als Cover](images/apps-covers.webp) | ![Apps als Liste](images/apps-list.webp) |

## Was aufgeführt wird { #whats-listed }

- **Xbox 360-Spiele**: installierte Discs, Games on Demand und Arcade, Indie- und XNA-Spiele und Demos.
- **Spiele der ersten Xbox**, jedes als eigener Titel: installierte, und solche, die als Ordner mit einer `default.xbe` in `Games` oder einem [durchsuchten Ordner](settings.md#scan-folders) liegen, etwa `Games\OG\Halo`. Ein Ordnerspiel wird nach seiner `default.xbe` benannt und startet im Original-Xbox-Emulator der Konsole, so wie die Xbox Steuerung eine Disc startet: Der Emulator muss installiert sein, und es laufen die Spiele, die der Emulator unterstützt.
- **Apps**, etwa Medien-Apps, die anhand ihrer Titel-ID von Spielen unterschieden werden.
- **Homebrew**: eine `default.xex` in jedem Ordner der Ordner `Apps` und `Games` eines Laufwerks (`Hdd1`, `Usb0` bis `Usb2`), und `.xex`-Dateien direkt in `Apps`. Ein Ordner in `Apps` ohne `default.xex` startet mit der `.xex`, die wie der Ordner heißt, etwa `Aurora\Aurora.xex`, sonst mit seiner einzigen `.xex`; einer mit mehreren, von denen keine wie er heißt, wird nicht aufgeführt. Jeder wird nach seinem Ordner benannt, außer ein Paket oder Ihr Profil benennt ihn, oder Sie benennen ihn mit [eigenen Bildern](#your-own-art-and-details).
- **Ordner, die Sie zum Durchsuchen gewählt haben**, unter [Durchsuchte Ordner](settings.md#scan-folders), etwa `Games\360`, werden so durchsucht wie `Games` und `Apps`.
- **Programme, die Sie im [Datei-Browser](settings.md#file-browser) mit Y hinzugefügt haben**, wo immer sie liegen, in dem Regal, das Sie gewählt haben: **Spiele** oder **Apps**. Eines, das schon in `Apps` oder `Games` liegt, wechselt in das gewählte Regal. Eine `default.xex` wird nach ihrem Ordner benannt, eine andere `.xex` nach sich selbst, und beide können [eigene Bilder](#your-own-art-and-details) neben sich haben.
- **QuickBoot-Verknüpfungen** erscheinen als die App oder das Spiel, das sie starten; eine Verknüpfung und der Ordner, den sie startet, werden einmal aufgeführt.
- **Titel, die nichts zu starten haben**, etwa ein Spiel, von dem nur Spielstände oder Add-ons übrig sind, sind ausgeblendet, bis Sie sie mit den Optionen des Regals anzeigen.

Silverdash360 behält, was es gelesen hat, und startet deshalb schnell. Beim Start zeigt es die gespeicherte Bibliothek und sucht nur nach dem, was Spiele und Apps startet, und nach Themen, da diese kommen und gehen; die Add-ons, Updates und Spielstände eines Titels werden neu aufgeführt, wenn Sie seine Seite öffnen. **Bibliothek aktualisieren** in den Einstellungen liest alles erneut.

Cover und Store-Details werden im Hintergrund heruntergeladen und im Ordner `Data\Art` aufbewahrt, sodass sie danach auch ohne Internet da sind. Cover, Hintergrund, Banner und Kachel kommen zuerst von x360db, außer sie liegen schon vom Marketplace vor, und das Cover eines Spiels der ersten Xbox, das x360db nicht hat, von [xdb](https://github.com/xemu-project/xdb). Die Store-Details, also Beschreibung, Genre, Entwickler, Herausgeber und Erscheinungsdatum, kommen ebenfalls von x360db, oder vom Marketplace für einen Titel, den x360db nicht hat; Screenshots kommen vom Marketplace. Ein Titel, den keiner von beiden kennt, bekommt ein Cover seiner Art mit seinem Symbol oder seinen Initialen.

## Eigene Bilder und Details { #your-own-art-and-details }

Ein Spiel oder eine App, die als Ordner vorliegt, also eine `default.xex` (oder die eigene `.xex` einer App, etwa `Aurora.xex`) in einem Ordner von `Apps` oder `Games`, kann eigene Bilder, einen eigenen Namen und eine eigene Beschreibung haben. Legen Sie neben ihrer `.xex` einen Ordner namens `Silverdash360Art` an, aufgebaut wie der Ordner eines Titels in [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Datei | Was es ist | Größe |
|---|---|---|
| `artwork\boxart.jpg` | Die Vorderseite der Hülle auf der Seite des Titels | 219 mal 300 (oder dieses Format) |
| `artwork\background.jpg` | Der Hintergrund hinter der Seite des Titels | 1280 mal 720 |
| `artwork\icon.png` | Die Kachel in den Regalen | 64 mal 64 oder größer, quadratisch |
| `info.json` | Name, Beschreibung, Herausgeber, Entwickler, Genre und Erscheinungsdatum | |

Jede Datei ist optional, und die Bilder können statt in `artwork` auch direkt in `Silverdash360Art` liegen. Bilder sind JPEG oder PNG, jeweils bis 8 MB. Der Ordner eines Titels aus x360db kann so, wie er ist, hineinkopiert werden: Seine `info.json` und sein Ordner `artwork` sind das, was Silverdash360 liest.

`info.json` ist die von x360db: Nur `title` ist nötig, alles andere kann wegbleiben.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Was in `Silverdash360Art` liegt, geht allem Heruntergeladenen vor und auch dem Namen und der Beschreibung, die die Dateien des Spiels angeben. Silverdash360 liest den Ordner nur, und das Spiel schaut nie hinein, er stört also die eigenen Dateien des Spiels nicht. Ein neuer Name erscheint, sobald die Bibliothek erneut gelesen wird, beim nächsten Start oder mit **Bibliothek aktualisieren**; Bilder erscheinen, wenn der Titel das nächste Mal angezeigt wird.

## Cover und Listen { #covers-and-lists }

Y schaltet ein Regal zwischen Covern, zwei Reihen, die seitwärts scrollen, und einer Liste mit Größen und Erfolgsfortschritt um. LT und RT bewegen sich einen Bildschirm weit.

Ein Regal, das nach Name sortiert und lang genug ist, hat vor den Titeln jedes Buchstabens eine Buchstabenkachel. A auf einem Buchstaben zeigt nur die Buchstaben, um durch das Regal zu springen; A auf einem Buchstaben zeigt wieder alles, mit diesem Buchstaben dort, wo er war.

## Die Optionen des Regals { #the-shelfs-options }

BACK in einem Regal öffnet seine Optionen. A ändert eine Einstellung, X stellt sie einen Schritt zurück, und B ist fertig; das Regal folgt sofort und behält sie:

| Option | |
|---|---|
| **Anzeigen** | Installierte Titel (der Standard), eine Art (Xbox 360-Spiele, Arcade, Indie und XNA, Demos, Original-Xbox, Homebrew), die nicht installierten Titel oder alles |
| **Gespeichert auf** | Ein Laufwerk oder alle |
| **Sortieren nach** | Name, Größe oder zuletzt gespielt |
| **Ansicht** | Cover oder Liste |
| **A-Taste** | Ob A einen Titel spielt oder seine Details zeigt; START tut das andere |

## Die Details eines Titels { #a-titles-details }

Die Seite eines Titels hat seinen Hintergrund, die Beschreibung aus dem Store, Entwickler, Genre und Erscheinungsdatum, und zwei Listen, zwischen denen LB und RB wechseln: **erfolge**, Ihr Fortschritt darin, wenn Sie angemeldet sind und ihn gespielt haben, und **inhalte**, was dafür gespeichert ist (das Spiel, Titel-Updates, Add-ons, Spielstände), mit Größen. **Spielen** startet ihn, dazu **Von Disc spielen**, wenn seine Disc im Laufwerk liegt, ein **Disc spielen** für jede Disc eines Spiels mit mehreren, und ein **Version spielen** für jede ältere Version eines Spiels, die neben der neuesten liegt, wie es Arcade-Spiele haben können; **Erfolge** und **Gespeicherte Inhalte** führen zu den Listen. Ein Titel ohne Erfolge, etwa ein Spiel der ersten Xbox oder eine App, hat keine Erfolgsliste.

**Umbenennen** gibt dem Titel mit der Tastatur der Konsole einen eigenen Namen, den die Regale, die Suche und seine Seite von da an zeigen, statt jedes anderen. **Eigenen Namen verwenden** stellt den Namen wieder her, den er hatte. Die Namen werden in `Data\names.txt` gespeichert.

| | |
|---|---|
| ![Erfolge](images/title-details.webp) | ![Gespeicherte Inhalte](images/title-content.webp) |

## Discs { #discs }

Eine Disc im Laufwerk steht unter weiterspielen an erster Stelle, mit einer kleinen Disc auf ihrem Cover. Eine Spiel-Disc startet; eine Disc mit Dateien öffnet sich unter Medien; ein DVD-Film, eine Audio-CD oder eine Disc der ersten Xbox läuft im eigenen Player der Konsole. Bei einem Spiel mit mehreren Discs hat seine Seite ein **Disc spielen** für jede. Y auf der Startseite öffnet und schließt das Laufwerk.
