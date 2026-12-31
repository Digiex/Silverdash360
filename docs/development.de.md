# Entwicklung { #development }

Silverdash360 ist C# und XAML auf .NET 10 und Avalonia, gebaut für die Xbox 360 mit dem [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Bauen { #building }

Sie brauchen Windows, das [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) und das Xbox360ADK in einem Ordner namens `Xbox360ADK` neben diesem Repository, oder an beliebiger Stelle, wenn die Umgebungsvariable `ADK360` seinen Ordner nennt. Die ZIP des Kits aus seinen [Versionen](https://github.com/Digiex/Xbox360ADK/releases) enthält die Laufzeitumgebung der Konsole schon gebaut; ein Klon seines Repositorys braucht eine [aus dem Quellcode gebaute](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Das Kompilieren im Voraus braucht außerdem [xenia-edge](https://github.com/has207/xenia-edge), das dem Kit einmal genannt wird, aus seinem Ordner in PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Dann, aus demselben Ordner:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Das Paket liegt in `src\Silverdash360\bin\Release\xbox\`: Alles, worauf Silverdash360 läuft, ist darin, kopieren Sie also den Ordner auf die Konsole und starten Sie seine `default.xex`.

- `-Aot` kompiliert den Code im Voraus zu nativen Images, den `.ni.dll`-Dateien. Der Compiler ist der der Konsole selbst, läuft also in xenia oder mit `-CompileOn Devkit` auf einem Development Kit. `aot-assemblies.txt` führt die Assemblys auf, die er kompiliert, und `app.aotprofile` die Methoden. Siehe die Seite [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) des Kits.
- Ohne die Option geht der Build schneller und braucht kein xenia, aber die Konsole kompiliert den Code, während er läuft: Silverdash360 brauchte so 18 Sekunden zum Starten, gegenüber etwa 5.
- Der Debug-Server ist aus, bis Einstellungen > **Debug-Server** ihn einschaltet. Eine Datei namens `debug-server` neben `default.xex` schaltet ihn zum Testen bei jedem Start ein, solange sie da ist. Er hat kein Passwort, lassen Sie die Datei also aus Builds für andere heraus.

Die Version für einen PC ist ein eigenes Projekt: siehe [Auf einem PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) enthält Notizen dazu, wie die Version für die Konsole entstanden ist und was gemessen wurde, und in [PLUGINS.md](../PLUGINS.md) geht es um das Erstellen von Plugins und Dashboard-Stilen.

## Veröffentlichen { #releasing }

1. Die Tests bestehen auf einer Konsole, auch auf Retail-Konsolen (`tests/run_tests.py`), mit dem Build, der herausgeht.
2. `docs` und die Bilder darin sagen, was die neue Version tut, und `Silverdash360Version` in der Projektdatei ist die neue Version. Committen Sie.
3. `AutoUpdate.zip` ist die des Branches `silverlight-autoupdate` (dessen `AUTOUPDATE.md`), der letzten Version für Silverlight, die Konsolen mit 0.5.0 oder älter auf diese umstellt; sie ist in jeder Version dieselbe.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` baut die ZIPs nach `dist` und prüft sie: alles committet, die Versionsnummer über der der letzten Version, das Paket aus diesem Commit, seine nativen Images und Lizenzen vorhanden, nichts von einem Test darin übrig. `-Trial` macht aus dem, was es findet, Warnungen, für ZIPs, die auf Ihrem PC bleiben. `.\tools\Release-Windows.ps1` baut die für den PC, `Silverdash360-Windows-<version>.zip` (64-Bit-Windows mit eigenem .NET und `files.txt`, die jede Datei nennt), mit denselben Prüfungen; das Update des PC-Builds nimmt nur diese.
5. Füllen Sie `dist\release-notes.md` aus. Der Update-Bildschirm von 0.5.0 zeigt die ersten 12 Zeilen als reinen Text, also kommt zuerst, wie das Update abläuft.
6. Führen Sie den Update-Test aus, den jede Version bestehen muss: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Für die ZIP für Xbox 360 und die ZIP für Windows in `dist` lässt er die letzte Version sich selbst auf die neue aktualisieren und die neue sich selbst auf eine spätere (derselbe Commit, noch einmal als 999.0.0 gebaut), jeweils über ihr eigenes Update von einem Server auf dem PC, der wie GitHub antwortet. Die ZIP für Windows wird auf dem PC ausprobiert, ohne Fenster; die ZIP für Xbox 360 auf einer Konsole mit laufendem Dashboard und eingeschaltetem Debug-Server, in einem eigenen Ordner des Tests (`-Folder`). Was bestanden hat, kommt mit dem SHA-256 jeder ZIP in `dist\Silverdash360-<version>-update-test.json`, sodass eine neu gebaute ZIP ihren Test erneut braucht. Die Einzelheiten stehen in `tests/README.md`.
7. Taggen Sie den Commit mit `v<version>`, pushen Sie das Tag und veröffentlichen Sie mit `.\tools\Publish-Release.ps1`: eine Vorabversion (Pre-Release) mit den vier ZIPs und ihren `.sha256`-Dateien. Es veröffentlicht nichts, solange nicht beide ZIPs so, wie sie jetzt sind, den Update-Test bestanden haben (`-Check` prüft nur). Prüfen Sie, dass `AutoUpdate.zip` dem Namen nach die erste ist: 0.5.0 nimmt die erste ZIP, die es gibt.
8. Probieren Sie sie mit GitHubs eigenen Dateien aus, bevor sie jedem Dashboard angeboten wird: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` auf einer Konsole (`update.url` bei 0.5.2, siehe `AUTOUPDATE.md`). Machen Sie sie dann zur neuesten Version: `gh release edit v<version> --prerelease=false --latest`. Bewahren Sie `Silverdash360-<version>-build.txt` auf: Darin stehen die Commits und die Laufzeitumgebung, aus denen die Version gebaut wurde.

## Die Dokumentation { #the-documentation }

Diese Website ist der Ordner `docs`, gebaut mit [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Ein Push nach `master`, der ihn ändert, veröffentlicht sie auf GitHub Pages (`.github/workflows/docs.yml`). Für eine Vorschau:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Debug-Server und Tests { #debug-server-and-tests }

Solange der Debug-Server läuft (sobald Einstellungen > **Debug-Server** ihn einschaltet, oder ab dem Start mit einer Datei `debug-server` neben `default.xex`), nimmt er auf TCP-Port 4601 Befehle entgegen, je eine Zeile, und antwortet mit einer Zeile JSON: was die Bibliothek enthält, direkt aufgerufene Funktionen der Konsole, Speicher, das Protokoll, was auf dem Bildschirm ist, Tastendrücke, Bildraten und Benchmarks der eigenen Arbeit des Dashboards. Die Einstellungen zeigen seine Adresse. Die Einstellung bleibt erhalten, ein Build, der über einen mit eingeschaltetem Server eingespielt wird, startet also mit eingeschaltetem; er hat kein Passwort, also kann jeder im Netzwerk das Dashboard steuern, solange er an ist.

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

Mit einem fertigen Build, aus dem Ordner des Kits:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Es gibt das Protokoll des Dashboards aus, während es geschrieben wird, und hält xenia nach den angegebenen Sekunden an. Das Dashboard liest seine Pakete mit Funktionen der Konsole, die ältere Versionen von xenia-edge nicht haben, verwenden Sie also eine aktuelle. Die Systemeinstellungen können die Einstellungen der Konsole dort nicht lesen.

xenia gibt einem Titel, den es startet, ein eigenes Laufwerk, das Dashboard kann also nicht erkennen, von wo es läuft, und die Festplatte von xenia hat nur ihren Ordner `Content`. Damit es seine Einstellungen, Bibliothek und Bilder behält, kopieren Sie das Paket nach `Content\Silverdash360` im Inhaltsordner von xenia und starten es von dort: Das Dashboard findet sich als `/Hdd1/Content/Silverdash360` und speichert seine Daten in `Data` daneben. Löschen Sie `Data`, um wie bei einer Neuinstallation zu starten.

### Screenshots für die Dokumentation { #screenshots-for-the-docs }

`tools/docs_screenshots.py` nimmt die Screenshots der Dokumentation von einem laufenden Dashboard mit eingeschaltetem Debug-Server auf, auf einer Konsole oder in xenia, eine Sprache nach der anderen. `--test-library` füllt die Regale dafür mit den Titeln der Testbibliothek:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Englische sind `docs/images/<name>.webp`, andere `<name>.<language>.webp`, die die Seiten der Dokumentation in dieser Sprache zeigen ([Die Dokumentation übersetzen](translating.md#translating-the-docs)).

### Die Testbibliothek { #the-test-library }

Um die Oberfläche mit einer Bibliothek beliebiger Größe auszuprobieren, wo wenig installiert ist, wie in xenia, gibt es eine Testbibliothek: erfundene Pakete für echte Titel, aufgeführt neben denen der Konsole. Die Regale, Filter, Suche, Speicher und Titelseiten behandeln sie wie echte Pakete, und ihre Cover und Details kommen nach Titel-ID von x360db und xdb, wie bei jedem Titel. Nichts davon liegt auf einem Laufwerk, ein Start meldet also nur, dass es in der Testbibliothek ist, und sie werden nicht im Bibliotheks-Cache gespeichert.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Sie braucht `tests/library/TestLibrary.tsv`, neben `default.xex` kopiert, da Pakete sie nicht enthalten. `library.test` des Debug-Servers nimmt, wie viele Titel jeder Art: Xbox 360-Spiele, Arcade, Indie und XNA, Spiele der ersten Xbox und Apps, hier bis zu 50 von jeder, oder `all` für alle, etwa 7.000, oder `off`. `library.test` liest die Bibliothek sofort neu. Bleiben Sie in xenia bei etwa 300 von jeder Art: Mit mehr hält xenia mit „Overflowed stackpoints“ an, während die Bibliothek gelesen wird, was eine Konsole nicht tut (sie zeigt 1.000 von jeder Art, etwa 3.800 Titel, neben ihren eigenen). Die ersten 12 Spiele haben je ein Add-on, ein Titel-Update und einen Spielstand, für die Inhalte der Titelseite. Sie liegen auf einem eigenen Speichergerät, **Testbibliothek** in den Optionen der Regale.

Die Titel sind `tests/library/TestLibrary.tsv`, das `tools/test_library.py` erstellt: die Xbox 360-Spiele aus `games.json` von x360db, die Spiele der ersten Xbox aus xdb und die Apps aus einem entpackten App-Dump (`--apps <folder>`, der Ordner jeder App mit ihrer `default.xex`, mit xextool gelesen). Führen Sie es erneut aus, um die Titel zu aktualisieren.

Um beim Start ein Profil anzumelden, starten Sie xenia mit `--logged_profile_slot_0_xuid=<offline XUID>`; xenia speichert die übergebenen Flags in seiner Konfiguration, löschen Sie diese Zeile dort also, um wieder ohne Anmeldung zu starten. An- und Abmelden, während das Dashboard läuft, geht über das Menü Profile von xenia.

Für den Debug-Server und den FTP-Server starten Sie xenia mit `--systemlink_transport=off`, wenn es diese Option hat: Sonst trägt die System-Link-Emulation von xenia die Sockets des Dashboards, und auf dem PC lauscht nichts. xenia verlegt Port 21 auf 10021, und die Festplatte hat dort nur ihren Ordner `Content`.

## Wie es funktioniert { #how-it-works }

Alles ist C#. Die eigenen Funktionen der Konsole werden mit `DllImport` per Ordinal aufgerufen, mit Strukturen als fixierte Big-Endian-Puffer: `NativeBuffer` und `BigEndian`, in `Common/`. Was die Konsole für jede App gemeinsam hat, ihren Bildschirm, die Controller, den Guide, Raster aus Kacheln, die Bildschirmtastatur und den Medienplayer, kommt vom Xbox360ADK.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

Die Bibliothek wird so gelesen, wie das Dashboard der Konsole sie liest:

1. **Inhalte**: `XamContentAggregateCreateEnumerator` über jeden Titel, für allgemeine Inhalte und für das angemeldete Profil, das 0x200 Byte große `XCONTENT_DATA_INTERNAL`-Einträge liefert: aller Typen bei einem ersten Start oder einer vollständigen Aktualisierung, sonst der Typen, die Spiele und Apps starten (siehe unten).
2. **Metadaten**: `XamContentGetMetaDataInternal` je Paket, für Namen, Beschreibung, Herausgeber, Version, Größe und Vorschaubilder.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` für die Gamercard, `XamUserCreateTitlesPlayedEnumerator` und `XamUserCreateAchievementEnumerator`, und `XamReadTile` für Spielkacheln und Spielerbilder.
4. **Starten**: `XamContentLaunchImageInternalEx` mit dem Eintrag des Pakets, nachdem geprüft wurde, dass es nicht teilweise heruntergeladen oder beschädigt ist. Ein Programm aus einem Ordner Apps oder Games startet mit `XamLoaderLaunchTitleEx` und Flags 0, mit seinem Ordner als Laufwerk D:.
5. **FTP**: die blockierenden `Socket`s von .NET (`Services/NetSockets.cs`, über die Sockets von xsdk auf dem Winsock der Konsole) in eigenen Threads, wobei jedes Warten ein `Poll` von höchstens 250 ms ist, sodass das Schließen eines Sockets es beendet, und die Dateiaufrufe des Kernels auf den Gerätepfaden der Laufwerke.

`LibraryCache` speichert die Einträge und die Header-Metadaten im Ordner `Data` des Ordners, in dem das Dashboard installiert ist: die Pakete der Konsole und die Programme aus Apps und Games, gleich wer angemeldet ist, in `library.bin`, und die eigenen Pakete jedes Profils (seine Spielstände und Themen) in `Profiles\<offline XUID>.bin`. Ein Paket gehört dem Profil, wenn die Aufzählung des Profils es gefunden hat, gleich welche XUID sein Eintrag nennt. Beim Start wird zuerst die gespeicherte Bibliothek gezeigt, die Pakete der Konsole mit denen des angemeldeten Profils. Dann werden nur die Typen, die Spiele und Apps starten, mit Disc-Installationen und Themen, neu aufgezählt: Auf einer Konsole kostet jeder aufgezählte Typ über 2 s, wie wenige Pakete er auch hat, plus etwa 16 ms pro Paket, und diese sind ein paar hundert von Tausenden. Die neun Typen werden gleichzeitig aufgezählt, je einer in einem Thread, da sich die Aufzählungen der Konsole überlappen: 25 s nacheinander, 13 s gleichzeitig (`library.types` des Debug-Servers misst beides). Add-ons, Spielstände, Avatar-Gegenstände, Videos und der Rest bleiben wie gespeichert; die Seite eines Titels zählt die Pakete dieses Titels neu auf (ein Add-on, das eine App enthält, wie Air Band, behält, was darin gefunden wurde), und **Bibliothek aktualisieren** in den Einstellungen zählt alles auf. Nur bei Paketen, die die Dateien nicht kennen, werden die Header gelesen. Ist niemand angemeldet, werden nur die der Konsole gezeigt. Wenn sich ein Profil über den Guide an- oder abmeldet, ändert sich nur der Teil des Profils: Die Datei und Aufzählung des neuen Profils werden gelesen, die Titel, die es und das alte Profil berühren, werden neu aufgebaut (oder kopiert, wenn sich nur ihre Spielstatistiken und Spielstände ändern), und die Pakete der Konsole bleiben, wie sie sind. Eine Anmeldung während einer Aktualisierung hält die Aktualisierung an, bis das Profil angezeigt wird. `library.profile` des Debug-Servers misst diesen Schritt Schritt für Schritt und prüft ihn gegen einen vollständigen Aufbau. Das Lesen der Bibliothek, der Bilder und des Marketplace pausiert, während der Benutzer sich bewegt (`UiIdle`), und ein Speicherstand wird in eine neue Datei geschrieben, bevor die alte ersetzt wird, damit er nicht verloren geht, wenn mittendrin ein Spiel gestartet wird.

**Themen**: Das verwendete Thema wird pro Profil in `Data\CurrentTheme\<offline XUID>` gespeichert: seine Hintergrundbilder und die aus dem ersten berechneten Farben, mit `theme.txt`, das das Thema nennt (`package:<title>/<file>` oder `builtin:<n>`). Ein Start liest nur die Themenwahl des Profils; nennt sie das gespeicherte Thema, kommen Hintergrundbilder und Farben von dort, ohne das Paket einzuhängen oder ein Hintergrundbild erneut abzutasten. Themendateien ändern sich nicht, daher wird nur der Name verglichen. Die Liste der integrierten Themen wird aus dem DashPack gelesen (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` auf einer Konsole), nur wenn die Themenauswahl sie braucht. Ein in der Xbox Steuerung erstelltes Bilderthema speichert sein Hintergrundbild als rohe Pixel statt als JPEG: ` RGB`, Breite und Höhe als Big-Endian-Wörter, dann Rot-, Grün- und Blau-Bytes Zeile für Zeile; `WallpaperImage` macht daraus im Hintergrund die Pixel einer `WriteableBitmap`. Das gewählte Thema gehört ebenfalls jedem Profil, und „niemand angemeldet“, in `Data\ThemeChoice\<offline XUID or Nobody>.txt`; eines ohne Wahl folgt dem Thema der Xbox Steuerung, das für „niemand angemeldet“ das eigene Aussehen von Silverdash ist. Themen aus dem Editor werden pro Profil in `Data\CustomTheme` gespeichert und, für alle gespeichert, in `Data\SavedThemes`.

**Medien**: Musik und Videos spielt der `MediaPlayer` des Kits ab (FFmpeg, in `adkmedia.dll`, geladen, wenn zum ersten Mal etwas abgespielt wird), der eine Datei auf einem Laufwerk über ihren Gerätepfad öffnet und die eines Medienservers über ihre URL. `LocalMediaServer`, ein HTTP-Server auf der Konsole selbst (Port 4602, mit einem bei jedem Start erzeugten Schlüssel in jeder URL), liefert Bilder und die Streams, die Plugins weiterleiten. Medienserver werden mit einer SSDP-Suche gefunden und über ihr ContentDirectory durchsucht; `tests/dlna_server.py` ist ein kleiner zum Ausprobieren.

**Bilder** (`Services/MarketplaceArt.cs`): Cover, Hintergrund, Banner und Kachel kommen zuerst von [x360db](https://github.com/xenia-manager/x360db), seinen eigenen Kopien auf GitHub Pages (`titles/<title ID>/artwork/`; die eines Spiels der ersten Xbox unter seiner Xbox Originals-Version, wie der Marketplace sie hat), gespeichert als `Data\Art\<title ID>\x360db-<file>`, für das, was nicht schon vom Marketplace gespeichert ist (von dort gespeicherte Bilder bleiben). Das Cover eines Spiels der ersten Xbox, das x360db nicht hat, kommt von [xdb](https://github.com/xemu-project/xdb), das 256 mal 365 große Vorschaubild seines Covers (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, 4D530002 ist also `MS/002`), unter der eigenen ID des Spiels, gespeichert als `xdb-boxartlg.jpg`; ohne sie, und für Screenshots, vom Xbox Marketplace (`download.xbox.com` und dem Katalog, über HTTP). Die Details eines Titels (Name, Beschreibung, Genre, Entwickler, Herausgeber und Erscheinungsdatum) kommen ebenfalls aus `info.json` von x360db, gespeichert als `x360db-info.json`, und nur für einen Titel, den x360db nicht hat, aus dem Katalog. HTTPS geht über `HttpClient` von .NET (`Compat/Https.cs`), mit TLS aus dem OpenSSL in `default.xex` und den Stammzertifikaten von Mozilla in `ssl\cert.pem`. Eine Datei, die eine Quelle nicht hat, hinterlässt eine Markierung `.missing`, nach 7 Tagen wird erneut gefragt, und eine Quelle, die nicht erreichbar ist, bleibt 2 Minuten liegen, ohne die andere aufzuhalten. `net.https <url>` des Debug-Servers stellt eine Anfrage auf demselben Weg.

**Systemeinstellungen** (`Services/ConsoleSettings.cs`): die Konsoleneinstellungen der Xbox Steuerung (Dash 2.0.17559), so gelesen und geschrieben, wie sie es tut: XConfig-Einstellungen über `ExGetXConfigSetting`/`ExSetXConfigSetting` (Benutzerkategorie 3, Xbox-Kategorie 7), die Optionen des Grafiktreibers (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` und der Systemcontroller für die Fernbedienung. Die Netzwerkeinstellungen (`Services/NetworkSettings.cs`, `Native/XNet.cs`) gehen über die Netzwerkkonfiguration von xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, dann `XnpConfig`; xam speichert sie verschlüsselt in XConfig-Kategorie 5) und die Optionen des WLAN-Adapters (`XNetGetOpt`/`XNetSetOpt`); die Netzwerkstatistik misst mit den Sockets der Konsole, einem UDP-Echo an `x1ds.xboxlive.com:3074`, einem Upload an `networktest.xboxlive.com` und einem HTTP-Download von `speedtest.xboxlive.com`, wie es die Xbox Steuerung tut. Systeminformationen (`Services/SystemInfo.cs`) liest Seriennummer und Konsolen-ID mit `XeKeysGetKey`/`XeKeysGetConsoleID`, die Versionen des Kernels aus seinen Exporten und die Support-Codes so, wie die Xbox Steuerung sie bildet, außer E und P: `XamPackageManagerGetAuthoritativeManifestVersion` bringt die Konsole zum Absturz, wenn eine App es aufruft, daher fehlen diese beiden. Für eine HDMI- oder DVI-Anzeige ergänzt die Auflösungsliste die Modi, die `VdEnumerateVideoModes` liefert, und wenn sie sich nicht auflisten lassen, wird stattdessen die HDTV-Liste gezeigt. Eine Auflösung wird mit `VdSetDisplayModeOverride` festgehalten, und `VdSetDisplayMode` bringt die Ausgabe dann in den Modus, den die Einstellungen und die Überschreibung ergeben. Der Kernel vergisst die Überschreibung, wenn ein Titel endet, und ermittelt den Modus allein aus den Einstellungen, und über HDMI ergeben diese nur Modi mit 60 Hz; deshalb wird ein Modus, den sie nicht ergeben (576p, 720p oder 1080p mit 50 Hz, oder ein Timing auf Probe), in `Data\display-mode.txt` gespeichert und bei jedem Start erneut gesetzt, bevor sich die Anzeige öffnet (`Services/DisplayModes.cs`), und verworfen, wenn das Kabel wechselt. Ihre Listen, die 83 Zeitzonen, 42 Regionen und die Sprachlisten, stehen in `ConsoleSettingsTables.cs`. Silverdash360 startet dann neu, um seine Anzeige in der neuen Größe zu öffnen, und behält bei einer Auflösung die alte in `Data\display-trial.txt`, um sie wiederherzustellen, wenn der Start in der neuen nicht innerhalb von 10 Sekunden bestätigt wird. Von einer Einstellungsseite aus neu gestartet, kehrt es über den Bereich Einstellungen und Systemeinstellungen zu dieser Seite zurück (`Data\settings-return.txt`), sodass B denselben Weg zurückführt. Die Set-Befehle des Systemcontrollers (0x95 der Fernbedienung) gehen ohne Antwortpuffer: `HalSendSMCMessage` wartet mit angehaltenem Kernel auf eine Antwort, und sie senden keine. `xconfig.get <category> <setting> <size>` und `xconfig.av` des Debug-Servers lesen sie. `display.state` liefert den Modus der Ausgabe, das Kabel, die Video-Flags und die Modi, die die Anzeige annimmt; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` setzt jeden Modus, für den der Kernel bei dieser Bildwiederholrate ein Timing hat, wie es die Anzeigeeinstellungen tun (die Auflösungseinstellung und das Timing des Kabels, 0x2B), sagt, ob die Einstellungen allein ihn ergeben, übernimmt ihn und startet neu (mit `test` wird nur gefragt); `display.state` zeigt die geltende Überschreibung; `display.regs <index> [count]` liest die Register des Display-Controllers; `display.clear` löscht die Überschreibung und den gespeicherten Modus.

**Updates**: Die neueste Version kommt von der API von GitHub über HTTPS, in einem Hintergrund-Thread, und ihre `Silverdash360-Xbox360-<version>.zip` wird nach `_release` im Ordner des Dashboards heruntergeladen, gegen Größe und SHA-256 der Version geprüft und dort entpackt. Jede Datei wird dann an ihre Stelle umbenannt und die, die sie ersetzt, nach `bak` verschoben (das System erlaubt das für eine verwendete Datei), zusammen mit den DLLs, die `files.txt` der neuen Version nicht nennt, da die Laufzeitumgebung der Konsole jede DLL im Ordner lädt; ein Fehler legt die alten zurück. Danach startet das Dashboard neu. `update.check`, `update.verify` und `update.install` des Debug-Servers testen es.

## Erweitern { #extending-it }

- **Ein anderes Aussehen**: Implementieren Sie `IDashboardShell` und fügen Sie es mit `ShellRegistry.Register` unter einer ID hinzu; die Einstellung `Shell` wählt es beim nächsten Start (ist es keine ID, die sie kennt, startet der Hub). Eine Shell hat ihre Startseite und beliebige eigene Seiten und benennt ihre Bereiche nach ID für den Debug-Server und `ShellFlows`; sie zeichnet die Listen in `Lists/` auf ihre eigene Art und öffnet die gemeinsamen Seiten über `DashboardContext`. Erstellen Sie ein `ShellFlows` und melden Sie, wann die Startseite angezeigt und verlassen wird, damit der Willkommensbildschirm, der Anzeigetest und Updates wie im Hub angeboten werden. Eine Shell kann auch separat gebaut werden, als Plugin: eine Assembly in `Shells\` neben `default.xex` mit `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, die den Build von Silverdash referenziert, ohne ihn zu kopieren (das Repository Silverdash360-Blades ist ein Beispiel). Die Einstellungen bieten dann „Dashboard-Stil“ an; eine Datei namens `shell-hub` neben `default.xex` startet den Hub, gleich was die Einstellung sagt.
- **Ein neuer Bereich im Hub**: Implementieren Sie `IDashboardModule` (oder leiten Sie von `DashboardModule` ab) und fügen Sie ihn zu `ModuleRegistry` hinzu, oder rufen Sie `ModuleRegistry.Register` auf, bevor der Hub angezeigt wird. Ein Bereich liefert eine Ansicht, eine Überschrift, eine Reihenfolge und eine Legende, und übergibt den linken und rechten Rand des Steuerkreuzes mit `ForwardEdges` an den Hub.
- **Eine neue grundlegende Einstellung**: Fügen Sie `BasicSettings.All` ein `BasicSetting` hinzu, mit `Since` um eins höher als das neueste. Die Einstellungen führen sie auf, und der Willkommensbildschirm öffnet sich einmal nach dem Update, das sie bringt, mit ihr als neu markiert.
- **Mehr Apps von Spielen unterscheiden**: Fügen Sie `Library.Classifiers` einen `ITitleClassifier` hinzu. Klassifizierer werden der Reihe nach gefragt, und die erste Antwort gilt.
- **Eine weitere Inhaltsquelle**: Implementieren Sie `IContentSource`, etwa um Pakete von einer Netzwerkfreigabe aufzuführen, und übergeben Sie sie an `Library`.
- **Eine neue Ansicht von Titeln**: `TileGrid` des Kits nimmt jedes `ITileTemplate`. Sein `RowTemplate` erstellt Zeilen aus einer `RowData`-Beschreibung, und das hiesige `CoverTileTemplate` erstellt Cover.
