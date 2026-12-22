# Aktualisieren { #updating }

Silverdash360 sucht einige Sekunden nach dem Start auf GitHub nach einer neuen Version, sobald Sie den Controller einen Moment nicht benutzt haben. Dafür muss die Konsole mit dem Internet verbunden sein; Xbox LIVE ist nicht nötig.

Wenn es eine neue Version gibt, zeigt es, was darin neu ist, und fragt:

| Auswahl | |
|---|---|
| **Jetzt aktualisieren** | Lädt die neue Version herunter, installiert sie und startet sie. |
| **Später** (oder B) | Fragt beim nächsten Start von Silverdash360 erneut. |
| **Diese Version überspringen** | Fragt nicht mehr nach dieser Version. Eine neuere wird wie gewohnt angeboten. |

**Nach Updates suchen** in den Einstellungen sucht jederzeit und bietet auch eine übersprungene Version an.

## Wie ein Update installiert wird { #how-an-update-installs }

Silverdash360 lädt `Silverdash360-Xbox360-<version>.zip` der neuen Version herunter und gleicht die Datei mit der Version auf GitHub ab, bevor etwas geändert wird: Ihre Größe und ihr SHA-256 müssen übereinstimmen. Dann legt es jede neue Datei neben die, die sie ersetzt, tauscht sie aus und startet neu. Die ZIP-Datei ist das ganze Silverdash360, einschließlich der Laufzeitumgebung, auf der es läuft, und seines kompilierten Codes, sodass alle Teile gemeinsam ersetzt werden. Schlägt ein Schritt fehl, werden die alten Dateien zurückgelegt und es läuft weiter wie zuvor. Ihre Einstellungen und Ihre Bibliothek im Ordner `Data` bleiben, wie sie sind.

Die ersetzten Dateien und Bibliotheken, die die neue Version nicht mehr verwendet, kommen in einen Ordner `bak` neben `default.xex`. Er enthält bis zum nächsten Update die Version, die Sie vorher hatten, sodass Sie [zu ihr zurückkehren](troubleshooting.md#going-back-to-the-version-before) können. Sie können ihn löschen.

## Von 0.5.0 oder älter { #from-050-or-older }

Versionen bis 0.5.0 laufen auf Silverlight. Ihre Update-Funktion kann die neue Version nicht direkt installieren, deshalb sind es zwei Schritte, die beide von selbst ablaufen:

1. Die alte Version bietet das Update wie gewohnt an. **Jetzt aktualisieren** installiert `AutoUpdate.zip` aus der neuen Version, eine letzte Silverlight-Version (0.5.2), deren einzige Aufgabe der Umstieg ist, und startet sie.
2. Einige Sekunden nachdem der Hub erscheint, lädt 0.5.2 `Silverdash360-Xbox360-<version>.zip` herunter, installiert die Datei ohne Nachfrage und startet die neue Version. Das dauert ein oder zwei Minuten, von einem USB-Laufwerk länger.

Wenn Sie schon 0.5.1 haben, kann es die neue Version nicht herunterladen: [Aktualisieren Sie stattdessen von Hand](#updating-by-hand). Ihre Einstellungen bleiben erhalten.

Lassen Sie die Konsole in Ruhe, bis die neue Version startet. Wenn etwas schiefgeht, etwa weil die Netzwerkverbindung abbricht, meldet 0.5.2 es und läuft weiter. Beim nächsten Start zeigt es den Update-Bildschirm, und **Jetzt aktualisieren** versucht es dort noch einmal. Wenn sich Silverdash360 während des Umstiegs schließt, statt neu zu starten, starten Sie es selbst: Es macht dort weiter, wo es war.

Wenn der Bildschirm länger als zwei Minuten schwarz oder eingefroren bleibt, während eine Version die nächste startet, schalten Sie die Konsole aus und wieder ein; der Umstieg geht von selbst weiter. Das ist auf Konsolen vorgekommen, die Silverdash360 mit DashLaunch starten und ein Stealth-Plug-in (Proto) laden.

Ihre Einstellungen, Ihre Bibliothek und Ihre Themen werden übernommen. Die alte Version samt ihrer Laufzeitumgebung liegt im Ordner `bak`. Der Willkommensbildschirm erscheint noch einmal, mit den neuen Einstellungen.

## Von Hand aktualisieren { #updating-by-hand }

Wenn die Konsole nicht mit dem Internet verbunden ist, laden Sie das Update auf einem PC herunter und kopieren die Dateien hinüber:

1. Laden Sie `Silverdash360-Xbox360-<version>.zip` der [neuesten Version](https://github.com/Digiex/Silverdash360/releases/latest) auf GitHub herunter.
2. Entpacken Sie die Datei, kopieren Sie ihren Inhalt über den Ordner `Silverdash360` auf der Konsole und ersetzen Sie die vorhandenen Dateien.

Ihre Einstellungen und Ihre Bibliothek in seinem Ordner `Data` bleiben, wie sie sind. Das geht von jeder älteren Version aus, auch von denen für Silverlight.

Die Skripte `install_updates.cmd` und `install_updates.command` des alten Basispakets funktionieren ebenfalls weiterhin: Sie verwenden `Silverdash360-<version>.zip` der neuen Version, die dieselben Dateien enthält.

## Welche Version Sie haben { #which-version-you-have }

**Version** in den Einstellungen zeigt sie an, etwa `1.0.0, Build 120 (Commit 7e1b3a3)`.
