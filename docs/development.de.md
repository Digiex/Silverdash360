# Entwicklung { #development }

Silverdash360 ist C# und XAML für die Silverlight-Plattform der Xbox 360, gebaut mit dem SDK [Silverlight360](https://github.com/Digiex/Silverlight360).

## Bauen { #building }

Sie brauchen, was Silverlight360 braucht (siehe seine [Anleitung für den Einstieg](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), einschließlich eines Laufzeitprofils (siehe [Die Laufzeitumgebung](#the-runtime)). Zuerst, einmal nach dem Klonen, in PowerShell:

```powershell
.\tools\Configure.ps1
```

Es findet Silverlight360: `-Sdk <folder>`, die Umgebungsvariable `SILVERLIGHT360`, die letzte Konfiguration oder einen Klon `Silverlight360` neben diesem Repository; gibt es keinen, bietet es an, ihn dort zu klonen (`-CloneSdk` ohne Nachfrage). Dann führt es das eigene `tools\Configure.ps1` von Silverlight360 aus, das MSBuild, das Silverlight 3 SDK und das Laufzeitprofil prüft, XboxNGen holt und xenia-edge findet (oder anbietet, es herunterzuladen); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` und `-NonInteractive` werden daran weitergegeben. Dann lädt es die Version von [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) herunter, die das Paket für HTTPS braucht, prüft sie gegen ihren SHA-256 und entpackt sie nach `lib\Silverlight360.Https` (git ignoriert es). Zuletzt prüft es, was die anderen Werkzeuge dieses Repositorys brauchen, alles optional, da das Bauen nichts davon braucht: Python 3.7 oder neuer für `tools\deploy.py`, `tools\screenshot.py` und die Tests, die GitHub CLI für `tools\Release.ps1` und MkDocs für die Dokumentation. Was es gefunden hat, kommt in `config.json` (git ignoriert es), sodass die anderen Werkzeuge kein `-Sdk` brauchen; `.\tools\Configure.ps1 -Show` gibt es aus. Führen Sie es erneut aus, nachdem Sie etwas installiert haben, das es als fehlend meldet, oder um XboxNGen zu aktualisieren.

Dann:

```powershell
.\tools\Build.ps1 -Debug
```

Jeder Build ist einer von zweien:

- `-Debug` startet mit eingeschaltetem Debug-Server (siehe unten) und landet in `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` und die Tests verwenden ihn.
- `-Release` startet mit ausgeschaltetem Debug-Server, bis Einstellungen > **Debug-Server** ihn einschaltet, und landet in `src\Silverdash360\bin\Release\xbox\`. Builds für andere sind solche. `tools\Run.ps1 -Release` führt ihn aus.

Beide kompilieren `Silverdash360.dll` zu einem nativen Image, `Silverdash360.ni.dll`, mit [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (wie es `Build-XboxApp.ps1` des SDK standardmäßig tut; siehe seine Seite [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), sodass der Code des Dashboards kompiliert läuft statt über den IL-Interpreter der Laufzeitumgebung: Auf einer Konsole laufen seine Benchmarks zehn- bis hundertfach schneller. Dafür läuft [xenia-edge](https://github.com/has207/xenia-edge) (Commit 1198c6b oder neuer), das von `tools\Configure.ps1` eingerichtete, etwa eine Minute lang, und das geht nicht, während ein anderes xenia-edge läuft. `-NoNGen` baut ohne das Image, schneller; dieses Paket läuft interpretiert. Das Image ist nicht signiert, was die Konsolen, auf denen Silverdash360 läuft, zulassen.

Ein Image ist an genau die `Silverdash360.dll` gebunden, aus der es erstellt wurde: Eines, das neben einer neueren `Silverdash360.dll` liegt, hält die Laufzeitumgebung beim Start an. Ein Build hat immer ein passendes oder keines, und `tools\deploy.py`, `tools\Run.ps1 -Install` und das Update in der App benennen ein installiertes Image um oder löschen es, wenn das, was sie einspielen, keines hat. Die Einstellungen führen **XboxNGen** auf, solange das Image geladen ist, wie die Lizenz von XboxNGen es verlangt.

`-AppOnly` schreibt nur die eigenen Dateien von Silverdash360, ohne die Laufzeitumgebung, aber mit dem nativen Image, nach `bin\<Debug|Release>\app\`. Das Image wird zuerst im ganzen Paket erstellt, das in `bin\<Debug|Release>\xbox\` bleibt, und passt nur zu einer Laufzeitumgebung aus derselben Spender-App wie das Profil des SDK (der von Plex, wie die des Basispakets); `-NoNGen` lässt es weg. `-Sdk` wählt ein anderes SDK als das, das `Configure.ps1` gefunden hat, wie die Umgebungsvariable `SILVERLIGHT360`.

Das Paket läuft als der Titel, aus dem das Laufzeitprofil des SDK stammt (standardmäßig Plex), und wird daher wie diese App gestartet. Der Debug-Server lauscht auf Port 4601 ohne Passwort, deshalb lassen Release-Builds ihn aus: Wer ihn einschaltet, lässt jeden im Netzwerk das Dashboard steuern.

## Die Laufzeitumgebung { #the-runtime }

Silverdash360 läuft auf der Silverlight-Plattform, mit der die eigenen Apps der Konsole ausgeliefert wurden: der Laufzeitumgebung (`default.xex`, `xcoreclr.dll`, `agcore.dll` und der Rest) und ihren Framework-Assemblys. Sie gehören Microsoft und der Spender-App, daher enthalten die Versionen auf GitHub nur die eigenen Dateien von Silverdash360, und Benutzer bekommen die Laufzeitumgebung mit dem Basispaket aus dem [Digiex-Thread](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (siehe [Installation](install.md)). Um Silverdash360 zu bauen oder das Basispaket zu erstellen, erstellen Sie die Laufzeitumgebung selbst aus der Plex-App für die Xbox 360, Version 0.0.0.7, entpackt; die [Anleitung für den Einstieg in Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) sagt, wo Sie sie bekommen und wie Sie sie entpacken. In PowerShell im Ordner von Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Die Laufzeitumgebung ist der Ordner `runtime\plex-2015\package`, den es erstellt, einmal für alle Versionen von Silverdash360. Ein Build fügt sie und die Dateien von Silverdash360 zusammen; ebenso das Kopieren der Dateien einer Versions-ZIP über eine Kopie dieses Ordners. Die `default.xex` des Pakets ist die der Plattform, so geändert, dass der Titel der Spender-App wegfällt, und startet deshalb nur auf einer Konsole, auf der Homebrew läuft.

## Versionen { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` erstellt einen Release-Build der eigenen Dateien von Silverdash360 (`Build.ps1 -Release -AppOnly`, die, die `XboxAppOnly` des SDK aufführt), packt sie mit einer `INSTALL.txt` in eine ZIP und veröffentlicht die ZIP auf GitHub Releases, mit den Commits seit der letzten Version als Hinweisen. Die ZIP enthält keine `default.xex`, Laufzeitumgebung oder Framework-Assemblys und auch keine Images davon: Die gehören Microsoft und der Spender-App, und das Skript bricht ab, wenn eines davon dabei ist, sodass, wer sie installiert, sie über das Basispaket oder ein eigenes Laufzeitprofil legt.

Die ZIP enthält immer auch das native Image ihrer `Silverdash360.dll`, das der Build im ganzen Release-Paket erstellt, und `NativeImage.txt`, die Laufzeitumgebung, für die das Image erstellt wurde: jedes der nativen Images der Laufzeitumgebung und `xcoreclr.dll`, mit seiner Größe. Die Laufzeitumgebung des Basispakets ist diese (die von Plex). Das Update in der App installiert das Image nur, wenn die Dateien im Ordner des Dashboards dem Eintrag entsprechen; sonst lässt es das Image weg, und das Dashboard läuft interpretiert. `INSTALL.txt` sagt, es über einer anderen Laufzeitumgebung von Hand wegzulassen.

Jede Version hat eine höhere Versionsnummer als die letzte, mit dem Tag `v<version>`. Das ist `Silverdash360Version` in `Silverdash360.csproj`, wenn sie höher ist als die der letzten Version, sodass eine Minor- oder Major-Version von Hand gesetzt werden kann; sonst erhöht das Skript die Patch-Nummer der letzten Version (oder den Teil, den `-Bump Minor` oder `-Bump Major` nennt). Eine neue Versionsnummer wird in die Projektdatei committet und dieser Commit gepusht, sodass die Version daraus gebaut und getaggt wird; alles davor muss schon committet und gepusht sein. Der Titel der Version enthält die Build-Nummer, die die Einstellungen zeigen. Das Skript braucht die GitHub CLI (`gh`), angemeldet. `-DryRun` zeigt die Versionsnummer, baut die ZIP und zeigt die Hinweise, ohne zu committen, zu pushen oder zu veröffentlichen. `-Highlight 'Huge performance improvements'` setzt Zeilen an den Anfang der Hinweise, über die Commits; der Update-Bildschirm zeigt die ersten Zeilen der Hinweise. `-NotesFile <file>` verwendet statt der Commits eine Markdown-Datei mit Hinweisen, die für die Benutzer des Dashboards geschrieben sind; der Update-Bildschirm zeigt ihre ersten 12 Zeilen als reinen Text, setzen Sie also das Wichtigste an den Anfang, eine Zeile je Punkt.

`.\tools\Release.ps1 -Console` erstellt das Basispaket, das der [Digiex-Thread](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) anbietet, und veröffentlicht nichts: das ganze Release-Paket, einschließlich Laufzeitumgebung, in einem Ordner `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`), zum Kopieren auf die Konsole. Es enthält die Dateien der Spender-App und von Microsoft, daher wird es auf Digiex statt auf GitHub veröffentlicht. Neben dem Ordner enthält es `install_updates.cmd` und `install_updates.command` (`tools\package`), die die neueste Version von GitHub herunterladen und ihre Dateien so in den Ordner legen, wie es das eigene Update des Dashboards tut: gegen den SHA-256 von GitHub geprüft, ohne `INSTALL.txt` und ohne die nativen Images über einer anderen Laufzeitumgebung als der, die `NativeImage.txt` aufführt.

## Die Dokumentation { #the-documentation }

Diese Website ist der Ordner `docs`, gebaut mit [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Ein Push nach `master`, der ihn ändert, veröffentlicht sie auf GitHub Pages (`.github/workflows/docs.yml`). Für eine Vorschau:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Debug-Server und Tests { #debug-server-and-tests }

Solange der Debug-Server läuft (in einem Debug-Build ab dem Start; in einem Release-Build, sobald Einstellungen > **Debug-Server** ihn einschaltet), nimmt er auf TCP-Port 4601 Befehle entgegen, je eine Zeile, und antwortet mit einer Zeile JSON: was die Bibliothek enthält, direkt aufgerufene Funktionen der Konsole, Speicher, das Protokoll, was auf dem Bildschirm ist, Tastendrücke, Bildraten und Benchmarks der eigenen Arbeit des Dashboards. Die Einstellungen zeigen seine Adresse. Die Einstellung bleibt erhalten, ein Build, der über einen mit eingeschaltetem Server eingespielt wird, startet also mit eingeschaltetem; er hat kein Passwort, also kann jeder im Netzwerk das Dashboard steuern, solange er an ist.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Der erste führt die API-, Funktions- und Leistungstests gegen die Konsole aus und kann die Leistung mit einem früheren Lauf vergleichen; der zweite ist eine Shell zum Eintippen von Befehlen. Unter [tests/README.md](../tests/README.md) stehen die Befehle, das Protokoll und wie Tests hinzugefügt werden.

Um einen neuen Build auf die Konsole zu bringen und zu starten, über den eigenen FTP-Server des Dashboards und den Debug-Server:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Es findet, von wo das Dashboard läuft (sonst `/Hdd1/Apps/Silverdash360`), lädt nur die geänderten Dateien hoch, startet den neuen Build über einen Zwischenordner, damit keine laufende Datei überschrieben wird, prüft, dass er hochgekommen ist, und führt die nach `--` angegebenen Tests aus. Siehe [Deploying a build](../tests/README.md#deploying-a-build).

## In xenia-edge ausführen { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` gibt xenia einen eigenen Inhaltsordner, sodass das Dashboard mit einem bekannten Satz Pakete ausprobiert werden kann, ohne die von xenia anzurühren (siehe [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Das Dashboard braucht die XAM-Funktionen unten, die xenia-edge noch nicht hat; sie sind im Branch `pr-dashboard-content` und sollen xenia-edge vorgeschlagen werden.

| Funktion | Wofür das Dashboard sie verwendet |
|---|---|
| `XamContentAggregateCreateEnumerator` | Jedes Paket jedes Titels, so wie das Dashboard der Konsole sie aufführt |
| `XamContentGetMetaDataInternal` | Namen, Beschreibung und Bilder aus dem Header eines Pakets |
| `XamContentLaunchImageInternalEx` | Ein Paket starten |

Die Festplatte von xenia hat nur ihren Ordner `Content`, ein aus `bin\Debug\xbox` gestarteter Build kann also seine Bibliothek, Bilder und Protokolle nicht speichern. Damit er sie speichert, installieren Sie ihn unter dem Inhaltsordner: `-Install` kopiert den Build nach `<ContentRoot>\Silverdash360` und startet ihn von dort, wo das Dashboard sich als `/Hdd1/Content/Silverdash360` findet und seine Daten in `Data` daneben speichert. `-Fresh` löscht dieses `Data` zuerst, wie bei einer Neuinstallation.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Screenshots für die Dokumentation { #screenshots-for-the-docs }

`tools/docs_screenshots.py` nimmt die Screenshots der Dokumentation von einem laufenden Dashboard auf; `tools/Screenshots.ps1` tut es in xenia, eine Sprache nach der anderen, als Konsole, die auf diese Sprache und ein Land eingestellt ist, in dem sie gesprochen wird, mit den Titeln der Testbibliothek:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Englische sind `docs/images/<name>.webp`, andere `<name>.<language>.webp`, die die Seiten der Dokumentation in dieser Sprache zeigen ([Die Dokumentation übersetzen](translating.md#translating-the-docs)).

### Die Testbibliothek { #the-test-library }

Um die Oberfläche mit einer Bibliothek beliebiger Größe auszuprobieren, wo wenig installiert ist, wie in xenia, haben Debug-Builds eine Testbibliothek: erfundene Pakete für echte Titel, aufgeführt neben denen der Konsole. Die Regale, Filter, Suche, Speicher und Titelseiten behandeln sie wie echte Pakete, und ihre Cover und Details kommen nach Titel-ID von x360db und xdb, wie bei jedem Titel. Nichts davon liegt auf einem Laufwerk, ein Start meldet also nur, dass es in der Testbibliothek ist, und sie werden nicht im Bibliotheks-Cache gespeichert.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (oder `library.test` des Debug-Servers, auch auf einer Konsole) nimmt, wie viele Titel jeder Art: Xbox 360-Spiele, Arcade, Indie und XNA, Spiele der ersten Xbox und Apps, hier bis zu 50 von jeder, oder `all` für alle, etwa 7.000, oder `off`. `library.test` liest die Bibliothek sofort neu. Bleiben Sie in xenia bei etwa 300 von jeder Art: Mit mehr hält xenia mit „Overflowed stackpoints“ an, während die Bibliothek gelesen wird, was eine Konsole nicht tut (sie zeigt 1.000 von jeder Art, etwa 3.800 Titel, neben ihren eigenen). Die ersten 12 Spiele haben je ein Add-on, ein Titel-Update und einen Spielstand, für die Inhalte der Titelseite. Sie liegen auf einem eigenen Speichergerät, **Testbibliothek** in den Optionen der Regale.

Die Titel sind `tests/library/TestLibrary.tsv`, das `tools/test_library.py` erstellt: die Xbox 360-Spiele aus `games.json` von x360db, die Spiele der ersten Xbox aus xdb und die Apps aus einem entpackten App-Dump (`--apps <folder>`, der Ordner jeder App mit ihrer `default.xex`, mit xextool gelesen). Führen Sie es erneut aus, um die Titel zu aktualisieren.

Um beim Start ein Profil anzumelden, übergeben Sie `--logged_profile_slot_0_xuid=<offline XUID>` in `-ExtraArgs`; xenia speichert die übergebenen Flags in seiner Konfiguration, löschen Sie diese Zeile dort also, um wieder ohne Anmeldung zu starten. An- und Abmelden, während das Dashboard läuft, geht über das Menü Profile von xenia.

Das Dashboard schreibt, was es tut, als `(DbgPrint) [Silverdash] ...` ins Protokoll von xenia. Für den FTP-Server starten Sie mit `--systemlink_transport=off` (zum Beispiel `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): Sonst trägt die System-Link-Emulation von xenia die Sockets des Dashboards, und auf dem PC lauscht nichts. xenia verlegt Port 21 auf 10021, und die Festplatte hat dort nur ihren Ordner `Content`.

## Wie es funktioniert { #how-it-works }

Alles ist C#. Die eigenen Funktionen der Konsole werden mit `DllImport` per Ordinal aufgerufen, mit Strukturen als fixierte Big-Endian-Puffer: `NativeBuffer` und `BigEndian`, aus der gemeinsamen Bibliothek von Silverlight360, Silverlight360.Common ([ihre Dokumentation](https://digiex.github.io/Silverlight360/common-library/)), die der Build des SDK referenziert und neben `Silverdash360.dll` ins Paket legt, mit ihrem eigenen nativen Image.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

Die Bibliothek wird so gelesen, wie das Dashboard der Konsole sie liest:

1. **Inhalte**: `XamContentAggregateCreateEnumerator` über jeden Titel, für allgemeine Inhalte und für das angemeldete Profil, das 0x200 Byte große `XCONTENT_DATA_INTERNAL`-Einträge liefert: aller Typen bei einem ersten Start oder einer vollständigen Aktualisierung, sonst der Typen, die Spiele und Apps starten (siehe unten).
2. **Metadaten**: `XamContentGetMetaDataInternal` je Paket, für Namen, Beschreibung, Herausgeber, Version, Größe und Vorschaubilder.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` für die Gamercard, `XamUserCreateTitlesPlayedEnumerator` und `XamUserCreateAchievementEnumerator`, und `XamReadTile` für Spielkacheln und Spielerbilder.
4. **Starten**: `XamContentLaunchImageInternalEx` mit dem Eintrag des Pakets, nachdem geprüft wurde, dass es nicht teilweise heruntergeladen oder beschädigt ist. Ein Programm aus einem Ordner Apps oder Games startet mit `XamLoaderLaunchTitleEx` und Flags 0, mit seinem Ordner als Laufwerk D:.
5. **FTP**: das Winsock der Konsole (.NET `Socket`, `Services/NetSockets.cs`) in eigenen Threads, und die Dateiaufrufe des Kernels auf den Gerätepfaden der Laufwerke.

`LibraryCache` speichert die Einträge und die Header-Metadaten im Ordner `Data` des Ordners, in dem das Dashboard installiert ist: die Pakete der Konsole und die Programme aus Apps und Games, gleich wer angemeldet ist, in `library.bin`, und die eigenen Pakete jedes Profils (seine Spielstände und Themen) in `Profiles\<offline XUID>.bin`. Ein Paket gehört dem Profil, wenn die Aufzählung des Profils es gefunden hat, gleich welche XUID sein Eintrag nennt. Beim Start wird zuerst die gespeicherte Bibliothek gezeigt, die Pakete der Konsole mit denen des angemeldeten Profils. Dann werden nur die Typen, die Spiele und Apps starten, mit Disc-Installationen und Themen, neu aufgezählt: Auf einer Konsole kostet jeder aufgezählte Typ über 2 s, wie wenige Pakete er auch hat, plus etwa 16 ms pro Paket, und diese sind ein paar hundert von Tausenden. Die neun Typen werden gleichzeitig aufgezählt, je einer in einem Thread, da sich die Aufzählungen der Konsole überlappen: 25 s nacheinander, 13 s gleichzeitig (`library.types` des Debug-Servers misst beides). Add-ons, Spielstände, Avatar-Gegenstände, Videos und der Rest bleiben wie gespeichert; die Seite eines Titels zählt die Pakete dieses Titels neu auf (ein Add-on, das eine App enthält, wie Air Band, behält, was darin gefunden wurde), und **Bibliothek aktualisieren** in den Einstellungen zählt alles auf. Nur bei Paketen, die die Dateien nicht kennen, werden die Header gelesen. Ist niemand angemeldet, werden nur die der Konsole gezeigt. Wenn sich ein Profil über den Guide an- oder abmeldet, ändert sich nur der Teil des Profils: Die Datei und Aufzählung des neuen Profils werden gelesen, die Titel, die es und das alte Profil berühren, werden neu aufgebaut (oder kopiert, wenn sich nur ihre Spielstatistiken und Spielstände ändern), und die Pakete der Konsole bleiben, wie sie sind. Eine Anmeldung während einer Aktualisierung hält die Aktualisierung an, bis das Profil angezeigt wird. `library.profile` des Debug-Servers misst diesen Schritt Schritt für Schritt und prüft ihn gegen einen vollständigen Aufbau. Das Lesen der Bibliothek, der Bilder und des Marketplace pausiert, während der Benutzer sich bewegt (`UiIdle`), und ein Speicherstand wird in eine neue Datei geschrieben, bevor die alte ersetzt wird, damit er nicht verloren geht, wenn mittendrin ein Spiel gestartet wird.

**Themen**: Das verwendete Thema wird pro Profil in `Data\CurrentTheme\<offline XUID>` gespeichert: seine Hintergrundbilder und die aus dem ersten berechneten Farben, mit `theme.txt`, das das Thema nennt (`package:<title>/<file>` oder `builtin:<n>`). Ein Start liest nur die Themenwahl des Profils; nennt sie das gespeicherte Thema, kommen Hintergrundbilder und Farben von dort, ohne das Paket einzuhängen oder ein Hintergrundbild erneut abzutasten. Themendateien ändern sich nicht, daher wird nur der Name verglichen. Die Liste der integrierten Themen wird aus dem DashPack gelesen (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` auf einer Konsole), nur wenn die Themenauswahl sie braucht. Ein in der Xbox Steuerung erstelltes Bilderthema speichert sein Hintergrundbild als rohe Pixel statt als JPEG: ` RGB`, Breite und Höhe als Big-Endian-Wörter, dann Rot-, Grün- und Blau-Bytes Zeile für Zeile; `WallpaperImage` macht daraus im Hintergrund die Pixel einer `WriteableBitmap`. Das gewählte Thema gehört ebenfalls jedem Profil, und „niemand angemeldet“, in `Data\ThemeChoice\<offline XUID or Nobody>.txt`; eines ohne Wahl folgt dem Thema der Xbox Steuerung, das für „niemand angemeldet“ das eigene Aussehen von Silverdash ist. Themen aus dem Editor werden pro Profil in `Data\CustomTheme` gespeichert und, für alle gespeichert, in `Data\SavedThemes`.

**Medien**: Der Player der Plattform spielt nur von einer URI ab, daher liefert das Dashboard ihm eine Datei auf einem Laufwerk über HTTP auf der Konsole selbst (Port 4602, mit einem bei jedem Start erzeugten Schlüssel in jeder URL). Die Dateien eines Medienservers gehen über denselben Server, da der Player nicht von einem anderen Rechner abspielt. Medienserver werden mit einer SSDP-Suche gefunden und über ihr ContentDirectory durchsucht; `tests/dlna_server.py` ist ein kleiner zum Ausprobieren.

**Bilder** (`Services/MarketplaceArt.cs`): Cover, Hintergrund, Banner und Kachel kommen zuerst von [x360db](https://github.com/xenia-manager/x360db), seinen eigenen Kopien auf GitHub Pages (`titles/<title ID>/artwork/`; die eines Spiels der ersten Xbox unter seiner Xbox Originals-Version, wie der Marketplace sie hat), gespeichert als `Data\Art\<title ID>\x360db-<file>`, für das, was nicht schon vom Marketplace gespeichert ist (von dort gespeicherte Bilder bleiben). Das Cover eines Spiels der ersten Xbox, das x360db nicht hat, kommt von [xdb](https://github.com/xemu-project/xdb), das 256 mal 365 große Vorschaubild seines Covers (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, 4D530002 ist also `MS/002`), unter der eigenen ID des Spiels, gespeichert als `xdb-boxartlg.jpg`; ohne sie, und für Screenshots, vom Xbox Marketplace (`download.xbox.com` und dem Katalog, über HTTP). Die Details eines Titels (Name, Beschreibung, Genre, Entwickler, Herausgeber und Erscheinungsdatum) kommen ebenfalls aus `info.json` von x360db, gespeichert als `x360db-info.json`, und nur für einen Titel, den x360db nicht hat, aus dem Katalog. GitHub liefert nur HTTPS. `HttpWebRequest` der Plattform kann HTTPS, aber nur mit den alten Zertifizierungsstellen der Konsole (es erreicht heute `api.github.com` und GitHub Pages, nicht `github.com` oder `example.com`) und im UI-Thread, daher geht es über [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl auf Mbed TLS mit TLS 1.2 und 1.3, als `https360.dll` neben `default.xex` mit `cacert.pem`, den Stammzertifikaten von Mozilla, aufgerufen über `HttpsClient` in `Silverlight360.Https.dll`, das das Projekt referenziert. Die App startet es mit einem Heap von 16 MB (`App.xaml.cs`), nicht den 96 MB der Bibliothek. `tools\Configure.ps1` lädt sie aus seiner Version auf GitHub herunter, gegen ihren SHA-256 geprüft, nach `lib/Silverlight360.Https` (git ignoriert es); eine neuere Version ist eine Änderung von `$httpsVersion` und `$httpsSha256` dort. Es wird bei 0x8D000000 geladen, einer Basis, die im Prozess einer Silverlight-App auf der Konsole frei ist. Eine Datei, die eine Quelle nicht hat, hinterlässt eine Markierung `.missing`, nach 7 Tagen wird erneut gefragt, und eine Quelle, die nicht erreichbar ist, bleibt 2 Minuten liegen, ohne die andere aufzuhalten. `net.https <url>` des Debug-Servers stellt eine Anfrage über Silverlight360.Https. `net.dropin` registriert den Drop-in von Silverlight360.Https (`HttpsRequestCreator`) für `https://`, bis das Dashboard neu startet, sodass `net.fetch` (ein `HttpWebRequest`) und `net.webclient` (ein `WebClient`-GET, oder mit Body ein POST) darüber gehen; das Dashboard selbst registriert ihn nicht.

**Systemeinstellungen** (`Services/ConsoleSettings.cs`): die Konsoleneinstellungen der Xbox Steuerung (Dash 2.0.17559), so gelesen und geschrieben, wie sie es tut: XConfig-Einstellungen über `ExGetXConfigSetting`/`ExSetXConfigSetting` (Benutzerkategorie 3, Xbox-Kategorie 7), die Optionen des Grafiktreibers (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` und der Systemcontroller für die Fernbedienung. Die Netzwerkeinstellungen (`Services/NetworkSettings.cs`, `Native/XNet.cs`) gehen über die Netzwerkkonfiguration von xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, dann `XnpConfig`; xam speichert sie verschlüsselt in XConfig-Kategorie 5) und die Optionen des WLAN-Adapters (`XNetGetOpt`/`XNetSetOpt`); die Netzwerkstatistik misst mit den Sockets der Konsole, einem UDP-Echo an `x1ds.xboxlive.com:3074`, einem Upload an `networktest.xboxlive.com` und einem HTTP-Download von `speedtest.xboxlive.com`, wie es die Xbox Steuerung tut. Systeminformationen (`Services/SystemInfo.cs`) liest Seriennummer und Konsolen-ID mit `XeKeysGetKey`/`XeKeysGetConsoleID`, die Versionen des Kernels aus seinen Exporten und die Support-Codes so, wie die Xbox Steuerung sie bildet, außer E und P: `XamPackageManagerGetAuthoritativeManifestVersion` bringt die Konsole zum Absturz, wenn eine App es aufruft, daher fehlen diese beiden. Für eine HDMI- oder DVI-Anzeige ergänzt die Auflösungsliste die Modi, die `VdEnumerateVideoModes` liefert, aber das ruft zurück in verwalteten Code, was die Laufzeitumgebung der Konsole verweigert (die Anzeige von xenia kommt nie so weit); stattdessen wird die HDTV-Liste gezeigt. Eine Auflösung wird mit `VdSetDisplayModeOverride` für den nächsten Start der Anzeige festgehalten. Ihre Listen, die 83 Zeitzonen, 42 Regionen und die Sprachlisten, stehen in `ConsoleSettingsTables.cs`. Die Xbox Steuerung übernimmt eine Videoeinstellung, indem sie ihre eigene Anzeige zurücksetzt; Silverdash360 startet stattdessen neu und behält bei einer Auflösung die alte in `Data\display-trial.txt`, um sie wiederherzustellen, wenn der Start in der neuen nicht innerhalb von 10 Sekunden bestätigt wird. Von einer Einstellungsseite aus neu gestartet, kehrt es über den Bereich Einstellungen und Systemeinstellungen zu dieser Seite zurück (`Data\settings-return.txt`), sodass B denselben Weg zurückführt. Die Set-Befehle des Systemcontrollers (0x95 der Fernbedienung) gehen ohne Antwortpuffer: `HalSendSMCMessage` wartet mit angehaltenem Kernel auf eine Antwort, und sie senden keine. `xconfig.get <category> <setting> <size>` und `xconfig.av` des Debug-Servers lesen sie.

**Updates**: Die neueste Version kommt von der API von GitHub über HTTPS durch Silverlight360.Https (siehe **Bilder**), in einem Hintergrund-Thread, und die ZIP vom Download der Version, der Weiterleitung zum Dateispeicher von GitHub folgend. 0.1.4 und älter holen über `HttpWebRequest` der Plattform, das die API von GitHub mit den eigenen Zertifizierungsstellen der Konsole erreicht; Silverlight360.Https hält Updates am Laufen, falls die Zertifikate von GitHub zu einer Stelle wechseln, die die Konsole nicht kennt. Die ZIP wird gegen Größe und SHA-256 der Version geprüft, ihre Dateien als `.new` neben die des Dashboards geschrieben, jede laufende Datei in `.old` umbenannt (das System erlaubt das für eine verwendete Datei) und die neue an ihre Stelle gesetzt; ein Fehler legt die alten zurück. Das native Image einer Version wird nur über der Laufzeitumgebung installiert, die ihre `NativeImage.txt` festhält; ohne sie benennt das Update auch eine installierte `Silverdash360.ni.dll` in `.old` um, und das Dashboard läuft interpretiert. Das Dashboard startet neu, und der nächste Start löscht die `.old`-Dateien. Debug-Builds suchen nicht von selbst; `update.check`, `update.verify` und `update.install` des Debug-Servers testen es.

## Erweitern { #extending-it }

- **Ein neuer Bereich im Hub**: Implementieren Sie `IDashboardModule` (oder leiten Sie von `DashboardModule` ab) und fügen Sie ihn zu `ModuleRegistry` hinzu, oder rufen Sie `ModuleRegistry.Register` auf, bevor der Hub angezeigt wird. Ein Bereich liefert eine Ansicht, eine Überschrift, eine Reihenfolge und eine Legende, und übergibt den linken und rechten Rand des Steuerkreuzes mit `ForwardEdges` an den Hub.
- **Eine neue grundlegende Einstellung**: Fügen Sie `BasicSettings.All` ein `BasicSetting` hinzu, mit `Since` um eins höher als das neueste. Die Einstellungen führen sie auf, und der Willkommensbildschirm öffnet sich einmal nach dem Update, das sie bringt, mit ihr als neu markiert.
- **Mehr Apps von Spielen unterscheiden**: Fügen Sie `Library.Classifiers` einen `ITitleClassifier` hinzu. Klassifizierer werden der Reihe nach gefragt, und die erste Antwort gilt.
- **Eine weitere Inhaltsquelle**: Implementieren Sie `IContentSource`, etwa um Pakete von einer Netzwerkfreigabe aufzuführen, und übergeben Sie sie an `Library`.
- **Eine neue Ansicht von Titeln**: `TileGrid` nimmt jedes `ITileTemplate`. `RowTemplate` erstellt Zeilen aus einer `RowData`-Beschreibung, und `CoverTileTemplate` erstellt Cover.
