# Fehlerbehebung { #troubleshooting }

## Es startet nicht oder kehrt zum Dashboard der Konsole zurück { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Prüfen Sie, ob der Ordner alle Dateien aus `Silverdash360-Xbox360-<version>.zip` enthält, etwa `default.xex`, `Silverdash360.dll`, die Dateien, die auf `.ni.dll` enden, und die Ordner `Fonts` und `ssl`. Fehlt eine Datei, hilft es, den ganzen Inhalt der ZIP-Datei noch einmal über den Ordner zu kopieren. Siehe [Installation](install.md).
- Auf der Konsole muss Homebrew laufen.
- Wenn es noch startete, bevor Sie ein Plug-in hinzugefügt oder den Dashboard-Stil geändert haben, lesen Sie den nächsten Abschnitt. Wenn nur nichts zu sehen ist, siehe [Kein Bild](#no-picture-after-changing-the-display-mode).
- `default.log` neben `default.xex` zeigt, wie weit es gekommen ist: siehe [Protokolle](#logs).

## Es startet nach einem Plug-in oder Dashboard-Stil nicht mehr { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Legen Sie über FTP oder an einem PC eine leere Datei mit einem dieser Namen neben `default.xex` und starten Sie es erneut:

| Datei | |
|---|---|
| `plugins-off` | Startet ohne Plug-ins |
| `shell-hub` | Startet mit dem eigenen Hub von Silverdash360, egal was bei **Dashboard-Stil** eingestellt ist |

Schalten Sie dann das Plug-in in den Einstellungen aus, wählen Sie dort einen anderen Stil oder entfernen Sie das Plug-in im Store, und löschen Sie die Datei. Bis sie gelöscht ist, läuft jeder Start ohne sie.

Die Namen haben keine Endung: Windows hängt an eine neue Datei möglicherweise `.txt` an. Schalten Sie im Explorer **Dateinamenerweiterungen** ein, um das zu sehen.

## Es startet nach dem Hinzufügen eines Plug-ins zweimal { #it-starts-twice-after-adding-a-plugin }

Neue und aktualisierte Plug-ins und Dashboard-Stile werden für die Konsole kompiliert, wenn sie zum ersten Mal verwendet werden. Silverdash360 zeigt an, welche es sind, kompiliert sie alle und startet von selbst neu. Lassen Sie die Konsole so lange eingeschaltet. Das geschieht einmal für jede Version eines Plug-ins und einmal für alle, nachdem Silverdash360 selbst aktualisiert wurde.

Für jedes gibt es höchstens zwei Versuche. Eines, das sich nicht kompilieren lässt, läuft trotzdem, nur langsamer.

## Kein Bild nach dem Ändern des Anzeigemodus { #no-picture-after-changing-the-display-mode }

Eine neue Auflösung wird nach 10 Sekunden auf die alte zurückgesetzt, wenn Sie nicht bestätigen, dass Sie sie sehen. Warten Sie also zuerst ab.

Ein Modus, den Sie behalten haben, wird bei jedem Start von Silverdash360 verwendet, auch wenn die Konsole inzwischen an einem anderen Fernseher hängt. Kann dieser ihn nicht anzeigen, verschwindet das Bild, wenn Silverdash360 startet, und kommt in anderen Apps wieder. Löschen Sie `display-mode.txt` im Ordner `Data`, um zur Einstellung der Konsole zurückzukehren. Wenn der [Debug-Server](settings.md#debug-server) eingeschaltet ist, bewirkt `display.clear` dasselbe von einem PC aus.

## Ein Spiel oder eine App fehlt { #a-game-or-app-is-missing }

- Die Regale zeigen nur installierte Titel. BACK im Regal, **Anzeigen**, **Alles** zeigt auch den Rest.
- **Bibliothek aktualisieren** in den Einstellungen liest jedes Paket erneut.
- Nach Homebrew wird in den Ordnern `Apps` und `Games` von `Hdd1` und `Usb0` bis `Usb2` gesucht, ein Ordner für jedes, mit einer `default.xex` darin. Der Ordner einer App in `Apps` ohne eine solche braucht eine `.xex`, die wie der Ordner heißt (`Aurora\Aurora.xex`), oder nur eine einzige `.xex`.

## Ein Add-on, Spielstand oder heruntergeladenes Video fehlt { #an-add-on-save-or-downloaded-video-is-missing }

Ein Start sucht nur nach neuen Spielen, Apps und Themen. Die Add-ons, Updates und Spielstände eines Titels werden erneut gelesen, wenn Sie seine Seite öffnen; **Bibliothek aktualisieren** in den Einstellungen liest alles, auch heruntergeladene Videos.

## Cover, der Store oder Updates werden nicht geladen { #art-the-store-or-updates-dont-load }

- Prüfen Sie Datum und Uhrzeit der Konsole. Sichere Verbindungen werden abgelehnt, wenn die Uhr um Jahre falsch geht, was vorkommt, wenn eine Konsole ohne Strom war. **Uhr über das Internet stellen** in den Einstellungen, standardmäßig eingeschaltet, stellt sie, wenn ihre Zeit älter ist als Ihre Version von Silverdash360; eine falsche Uhr, deren Zeit danach liegt, wird nicht bemerkt. Stellen Sie sie dann in den Einstellungen der Konsole.
- Die Konsole muss mit dem Internet verbunden sein. Xbox LIVE braucht sie nicht, und Xbox LIVE kann blockiert bleiben.

## Das Cover oder das Thema fehlt { #the-box-art-or-the-theme-is-missing }

- Cover kommen von x360db, sonst vom Xbox Marketplace, wenn ein Titel zum ersten Mal angezeigt wird, die Konsole braucht also einmal Internet. Ein Titel, den keiner von beiden hat, bekommt ein Cover seiner Art.
- Das verwendete Thema wird gespeichert und erscheint daher beim Start sofort. Beim ersten Mal, oder nachdem Sie ein anderes gewählt haben, erscheint es, sobald sein Paket gefunden wurde.
- Jedes Profil hat sein eigenes Thema, und „niemand angemeldet“ auch: siehe [Themen](settings.md#themes).

## Ein Video wird nicht abgespielt { #a-video-doesnt-play }

- **Dieses Video ist kopiergeschützt**: Manche auf Xbox LIVE gekauften Videos sind verschlüsselt, und nur das eigene Dashboard der Konsole kann sie abspielen.
- Unter [Medien](media.md#formats) stehen die Formate. Eine abgeblendet aufgeführte Datei hat eines, das Silverdash360 nicht abspielen kann, etwa RealMedia.
- Die Konsole dekodiert Videos ohne Hilfe ihres Grafikchips, daher können 1080p-Dateien mit hoher Bitrate ruckeln. Eine 720p-Version der Datei läuft flüssiger.

## Ein Medienserver wird nicht aufgeführt { #a-media-server-isnt-listed }

Siehe [Medienserver](media.md#media-servers).

## Von vorn beginnen { #starting-afresh }

Silverdash360 speichert seine Einstellungen, die gelesene Bibliothek, die Cover und seine Protokolle im Ordner `Data` neben seiner `default.xex`. Löschen Sie den Ordner oder eine Datei darin, um ohne sie zu starten:

| In `Data` | |
|---|---|
| `settings.txt` | Ihre Regaloptionen und anderen Einstellungen |
| `library.bin` | Die gelesenen Spiele, Apps und anderen Pakete der Konsole, für jedes Profil dieselben, damit es schnell startet |
| `Profiles` | Die eigenen Pakete jedes Profils, etwa seine Spielstände und Themen, eine Datei pro Profil |
| `recent.txt` | Was Sie zuletzt aus Silverdash360 gespielt haben |
| `Plugins` | Was jedes Plug-in speichert, ein Ordner pro Plug-in |
| `store-index.json` | Die Liste der Apps im Store, wie zuletzt heruntergeladen |
| `display-mode.txt` | Ein von Ihnen behaltener Anzeigemodus, den die Einstellungen der Konsole nicht speichern können |
| `ThemeChoice` | Das Thema, das jedes Profil gewählt hat, und das für „niemand angemeldet“ |
| `CurrentTheme` | Das verwendete Thema jedes Profils, damit es sofort erscheint |
| `CustomTheme` | Die im Themen-Editor erstellten Themen, die jedes Profils und die von „niemand angemeldet“ |
| `SavedThemes` | Die mit **Speichern unter...** gespeicherten Themen, für alle |
| `Art` | Die heruntergeladenen Cover und Store-Details |
| `Screenshots` | Über den Debug-Server aufgenommene Screenshots |
| `Logs` | Was es getan hat: siehe [Protokolle](#logs) |

## Protokolle { #logs }

- `Data\Logs\silverdash.log` enthält, was Silverdash360 in diesem Lauf getan hat, und `silverdash.log.last`, was es im Lauf davor getan hat. Sie werden laufend geschrieben und sind daher auch nach einem Absturz bis zu diesem Punkt vollständig.
- `default.log` neben `default.xex` enthält dieselben Zeilen und die der Laufzeitumgebung, schon bevor Silverdash360 selbst läuft. Dort sehen Sie nach, wenn es nicht startet. Das aus dem Lauf davor ist `default.log.last`.
- Wenn sich Silverdash360 wegen eines Fehlers von selbst beendet, zeigt die Konsole eine Meldung mit der Ursache, dem Exitcode und dem Protokoll, in dem Sie nachsehen können: sofort oder beim nächsten Start von Silverdash360. Ein Foto davon hilft in einer Problemmeldung. Manche Abstürze hinterlassen keine Meldung, nur das Protokoll.

## Was im Ordner liegt { #whats-in-the-folder }

Der Ordner enthält Silverdash360 und alles, worauf es läuft. Neben den Dateien aus der ZIP-Datei kann er Folgendes enthalten:

| Im Ordner | | Kann gelöscht werden |
|---|---|---|
| `Data` | Ihre Einstellungen, Ihre Bibliothek und die Cover: siehe [Von vorn beginnen](#starting-afresh) | Ja, aber es beginnt dann von vorn |
| `bak` | Die Version vor dem letzten Update: siehe [Zurückkehren](#going-back-to-the-version-before) | Ja |
| `last-exit.txt` | Warum sich der letzte Lauf von selbst beendet hat, für die Meldung beim nächsten Start, der die Datei löscht | Ja |
| `default.log.last` | `default.log` aus dem Lauf davor | Ja |
| `_release` | Ein Update, das gerade entpackt wird | Ja, solange kein Update läuft. Jeder Start löscht ihn |
| `_update` | Ein Build, den die Werkzeuge der Entwickler geschickt haben | Ja |
| `aot` | Für diese Konsole kompilierte Plug-ins | Ja. Sie werden bei der nächsten Verwendung neu kompiliert |
| `Plugins`, `Shells` | Plug-ins und Dashboard-Stile | Nur um sie zu entfernen. Bei denen, die der Store installiert hat, erledigt er das |

Behalten Sie den Rest: die `.dll`-Dateien, auch die mit `.ni.dll`, `Assets`, `Fonts`, `ssl` (die Zertifikate, mit denen sichere Verbindungen geprüft werden) sowie `files.txt` und `ni.txt`, die Listen, nach denen sich ein Update richtet.

## Zur vorherigen Version zurückkehren { #going-back-to-the-version-before }

Ein Update legt die Version, die es ersetzt, in den Ordner `bak` neben `default.xex`. So kehren Sie über FTP von einem PC aus oder mit einem Dateimanager auf der Konsole zu ihr zurück, während Silverdash360 nicht läuft:

1. Löschen Sie im Ordner `Silverdash360` die `default.xex` und alle `.dll`-Dateien daneben.
2. Kopieren Sie alles aus `bak` in den Ordner `Silverdash360` und ersetzen Sie die vorhandenen Dateien.
3. Starten Sie `default.xex`.

Ihre Einstellungen in `Data` bleiben. `bak` behält nur die letzte Version, bis zum nächsten Update. Wenn Sie aktualisieren, indem Sie Dateien von einem PC kopieren, landen dort nur übrig gebliebene Bibliotheken. Kopieren Sie den Ordner also vorher von der Konsole herunter, wenn Sie vielleicht zurückkehren möchten.

### Zu 0.5.0, der Silverlight-Version { #going-back-to-050 }

Nach dem Umstieg von 0.5.0 oder älter enthält `bak` die vollständige 0.5.2, die letzte Silverlight-Version: Mit den Schritten oben startet sie wieder. Sie bietet die neue Version auf ihrem Update-Bildschirm an; **Diese Version überspringen** sorgt dort dafür, dass sie nicht mehr fragt. Nach dem ersten eigenen Update der neuen Version ist sie nicht mehr in `bak`. Kopieren Sie danach das alte Basispaket mit `Silverdash360-0.5.0.zip` aus den [Veröffentlichungen](https://github.com/Digiex/Silverdash360/releases) in einen eigenen Ordner, nicht über die neue Version.

## In xenia { #in-xenia }

Im Emulator xenia läuft Silverdash360, um sich umzusehen, aber nicht alles funktioniert dort: Niemand ist angemeldet, der Store hat kein Laufwerk zum Installieren, die Tastatur der Konsole öffnet sich nicht, und die Seite Anzeige in den **Systemeinstellungen** kann den Lauf beenden.

## Immer noch ein Problem? { #still-stuck }

Wenn nichts davon hilft, [melden Sie das Problem](issues.md#reporting-a-problem) auf GitHub; `Logs\silverdash.log.last` aus dem Lauf, bei dem etwas schiefging, hilft.
