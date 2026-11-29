# Fehlerbehebung { #troubleshooting }

## Es startet nicht oder kehrt zum Dashboard der Konsole zurück { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Prüfen Sie, ob der Ordner alles aus dem Basispaket enthält (`default.xex`, `xcoreclr.dll`, `agcore.dll` und den Rest) und die Dateien des Updates darüber (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Siehe [Installation](install.md).
- Eine selbst erstellte Laufzeitumgebung muss aus Plex v0.0.0.7 stammen: siehe [Die Laufzeitumgebung](development.md#the-runtime).
- Auf der Konsole muss Homebrew laufen.

## Ein Spiel oder eine App fehlt { #a-game-or-app-is-missing }

- Die Regale zeigen nur installierte Titel. BACK im Regal, **Anzeigen**, **Alles** zeigt auch den Rest.
- **Bibliothek aktualisieren** in den Einstellungen liest jedes Paket erneut.
- Nach Homebrew wird in den Ordnern `Apps` und `Games` von `Hdd1` und `Usb0` bis `Usb2` gesucht, ein Ordner für jedes, mit einer `default.xex` darin. Der Ordner einer App in `Apps` ohne eine solche braucht eine `.xex`, die wie der Ordner heißt (`Aurora\Aurora.xex`), oder nur eine einzige `.xex`.

## Ein Add-on, Spielstand oder heruntergeladenes Video fehlt { #an-add-on-save-or-downloaded-video-is-missing }

Ein Start sucht nur nach neuen Spielen, Apps und Themen. Die Add-ons, Updates und Spielstände eines Titels werden erneut gelesen, wenn Sie seine Seite öffnen; **Bibliothek aktualisieren** in den Einstellungen liest alles, auch heruntergeladene Videos.

## Das Cover oder das Thema fehlt { #the-box-art-or-the-theme-is-missing }

- Cover kommen von x360db, sonst vom Xbox Marketplace, wenn ein Titel zum ersten Mal angezeigt wird, die Konsole braucht also einmal Internet. Ein Titel, den keiner von beiden hat, bekommt ein Cover seiner Art.
- Das verwendete Thema wird gespeichert und erscheint daher beim Start sofort. Beim ersten Mal, oder nachdem Sie ein anderes gewählt haben, erscheint es, sobald sein Paket gefunden wurde.
- Jedes Profil hat sein eigenes Thema, und „niemand angemeldet“ auch: siehe [Themen](settings.md#themes).

## Ein Video wird nicht abgespielt { #a-video-doesnt-play }

Unter [Medien](media.md#formats) stehen die Formate, die die Konsole abspielt. MKV- und AVI-Dateien werden aufgeführt, können aber nicht abgespielt werden.

## Ein Medienserver wird nicht aufgeführt { #a-media-server-isnt-listed }

Siehe [Medienserver](media.md#media-servers).

## Von vorn beginnen { #starting-afresh }

Silverdash360 speichert seine Einstellungen, die gelesene Bibliothek, die Cover und seine Protokolle im Ordner `Data` neben seiner `default.xex`. Löschen Sie den Ordner oder eine Datei darin, um ohne sie zu starten:

| In `Data` | |
|---|---|
| `settings.txt` | Ihre Regaloptionen und anderen Einstellungen |
| `library.bin` | Die gelesenen Spiele, Apps und anderen Pakete der Konsole, für jedes Profil dieselben, damit es schnell startet |
| `Profiles` | Die eigenen Pakete jedes Profils, etwa seine Spielstände und Themen, eine Datei pro Profil |
| `ThemeChoice` | Das Thema, das jedes Profil gewählt hat, und das für „niemand angemeldet“ |
| `CurrentTheme` | Das verwendete Thema jedes Profils, damit es sofort erscheint |
| `CustomTheme` | Die im Themen-Editor erstellten Themen, die jedes Profils und die von „niemand angemeldet“ |
| `SavedThemes` | Die mit **Speichern unter...** gespeicherten Themen, für alle |
| `Art` | Die heruntergeladenen Cover und Store-Details |
| `Logs` | Was es getan hat: `silverdash.log` für diesen Lauf, `silverdash.log.last` für den davor |

Wenn nichts davon hilft, [melden Sie das Problem](issues.md#reporting-a-problem) auf GitHub; `Logs\silverdash.log.last` aus dem Lauf, bei dem etwas schiefging, hilft.
