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

Auf einem PC legt `install_updates.cmd` (Windows) oder `install_updates.command` (macOS) des Basispakets die neueste Version in dessen Ordner `Silverdash360`, zum Kopieren auf die Konsole: siehe [Das neueste Update hinzufügen](install.md#2-das-neueste-update-hinzufugen). Von Hand laden Sie die ZIP-Datei der [neuesten Version](https://github.com/Digiex/Silverdash360/releases/latest) herunter und kopieren ihren Inhalt über die Dateien im Ordner von Silverdash360 auf der Konsole, wobei Sie sie ersetzen. Die Dateien der Laufzeitumgebung bleiben, wie sie sind. Wenn Sie Silverdash360 nicht über das Basispaket, sondern über eine selbst erstellte Laufzeitumgebung installiert haben und diese nicht dieselbe ist, die `NativeImage.txt` angibt, lassen Sie `Silverdash360.ni.dll` weg: Mit ihr startet Silverdash360 über einer anderen Laufzeitumgebung nicht.

Version 0.1.0 sucht nicht nach Updates, daher wird das Update von ihr auf 0.1.1 oder neuer einmal von Hand gemacht.

## Welche Version Sie haben

**Version** in den Einstellungen zeigt sie an, etwa `0.1.1, Build 50 (Commit 80c3ccc)`.
