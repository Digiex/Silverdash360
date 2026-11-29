# Aktualisieren

Silverdash360 sucht einige Sekunden nach dem Start auf GitHub nach einer neuen Version, sobald Sie den Controller einen Moment nicht benutzt haben. Dafür muss die Konsole mit dem Internet verbunden sein; Xbox LIVE ist nicht nötig.

Wenn es eine neue Version gibt, zeigt es, was darin neu ist, und fragt:

| Auswahl | |
|---|---|
| **Jetzt aktualisieren** | Lädt die neue Version herunter, installiert sie und startet sie. Das dauert ein paar Sekunden. |
| **Später** (oder B) | Fragt beim nächsten Start von Silverdash360 erneut. |
| **Diese Version überspringen** | Fragt nicht mehr nach dieser Version. Eine neuere wird wie gewohnt angeboten. |

**Nach Updates suchen** in den Einstellungen sucht jederzeit und bietet auch eine übersprungene Version an.

## Wie ein Update installiert wird

Bevor etwas geändert wird, wird das Update mit der Version auf GitHub abgeglichen: Seine Größe und sein SHA-256 müssen übereinstimmen. Dann legt Silverdash360 jede neue Datei neben die, die sie ersetzt, tauscht sie aus und startet neu. Das native Image der Version, `Silverdash360.ni.dll` (der Code von Silverdash360, kompiliert mit [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), der viel schneller läuft), wird nur installiert, wenn die Konsole die Laufzeitumgebung hat, für die es kompiliert wurde, die des Basispakets; sonst lässt Silverdash360 es weg und läuft ohne es, langsamer. Schlägt ein Schritt fehl, werden die alten Dateien zurückgelegt und es läuft weiter wie zuvor. Ihre Einstellungen und Ihre Bibliothek im Ordner `Data` bleiben, wie sie sind.

## Von Hand aktualisieren

Wenn die Konsole nicht mit dem Internet verbunden ist oder Sie eine Kopie von Silverdash360 auf einem PC aktuell halten möchten, aktualisieren Sie das Basispaket auf einem PC und kopieren es auf die Konsole. Nicht jede Version hat ein neues Basispaket, daher muss auch ein gerade heruntergeladenes Basispaket aktualisiert werden.

Automatisch, mit den Skripten des Basispakets: Neben seinem Ordner `Silverdash360` liegen `install_updates.cmd` und `install_updates.command`, die die neueste Version von GitHub herunterladen, sie prüfen und ihre Dateien in den Ordner legen.

- **Windows 10 oder neuer**: Doppelklicken Sie auf `install_updates.cmd`.
- **macOS 12 oder neuer**: Doppelklicken Sie auf `install_updates.command`. Wenn macOS meldet, dass es die Datei nicht auf Schadsoftware prüfen kann, klicken Sie mit der rechten Maustaste darauf, wählen Sie **Öffnen** und dann noch einmal **Öffnen**; oder führen Sie `bash install_updates.command` im Terminal aus.

Oder von Hand:

1. Laden Sie die ZIP-Datei der [neuesten Version](https://github.com/Digiex/Silverdash360/releases/latest) auf GitHub herunter, etwa `Silverdash360-0.5.0.zip`.
2. Entpacken Sie alles darin in den Ordner `Silverdash360` und ersetzen Sie die vorhandenen Dateien. `LICENSE.md`, `INSTALL.txt` und `NativeImage.txt` können Sie weglassen.

Kopieren Sie dann den Ordner `Silverdash360` über den alten auf die Konsole und ersetzen Sie dessen Dateien. Ihre Einstellungen und Ihre Bibliothek in seinem Ordner `Data` bleiben, wie sie sind. Die Dateien der Laufzeitumgebung sind in jedem Basispaket dieselben, daher ist ein älteres, auf diese Weise aktualisiertes Basispaket so gut wie ein neues.

Wenn Sie Silverdash360 nicht über das Basispaket, sondern über eine selbst erstellte Laufzeitumgebung installiert haben und diese nicht dieselbe ist, die `NativeImage.txt` angibt, lassen Sie `Silverdash360.ni.dll` weg: Mit ihr startet Silverdash360 über einer anderen Laufzeitumgebung nicht. Die Skripte lassen sie von selbst weg.

Version 0.1.0 sucht nicht nach Updates, daher wird das Update von ihr auf 0.1.1 oder neuer einmal von Hand gemacht.

## Welche Version Sie haben

**Version** in den Einstellungen zeigt sie an, etwa `0.1.1, Build 50 (Commit 80c3ccc)`.
