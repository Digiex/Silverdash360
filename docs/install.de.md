# Installation { #installing }

Silverdash360 ist ein einziger Download von [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): ein Ordner mit allem, was es braucht, den Sie auf die Konsole kopieren.

## Was Sie brauchen { #what-you-need }

- **Eine Xbox 360, auf der Homebrew läuft** (RGH oder JTAG). Silverdash360 ist nicht für eine Retail-Konsole signiert und startet deshalb nicht auf einer.
- **Eine Möglichkeit, Dateien auf die Konsole zu kopieren**, etwa einen FTP-Client oder ein USB-Laufwerk.

## 1. Herunterladen { #1-download-it }

Laden Sie bei der [neuesten Version](https://github.com/Digiex/Silverdash360/releases/latest) **`Silverdash360-Xbox360-<version>.zip`** herunter, etwa `Silverdash360-Xbox360-1.0.0.zip`, und entpacken Sie die Datei in einen neuen Ordner namens `Silverdash360`.

!!! note "Welche Datei?"
    Zu einer Version gehören mehrere ZIP-Dateien. Für eine Neuinstallation auf der Konsole oder ein Update von Hand brauchen Sie nur `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` ist für Konsolen, auf denen noch Silverdash360 0.5.0 oder älter läuft: Deren Update-Funktion holt sie sich selbst und wechselt damit zur neuen Version (siehe [Aktualisieren](updating.md#from-050-or-older)). Installieren Sie sie nicht von Hand.
    - `Silverdash360-<version>.zip` enthält dieselben Dateien für die `install_updates`-Skripte des alten Basispakets. Sie brauchen sie nicht.
    - `Silverdash360-Windows-<version>.zip` ist Silverdash360 für einen PC: siehe [Auf einem PC](pc.md).

    Das Basispaket von Digiex wird nicht mehr gebraucht: Die ZIP-Datei enthält alles, mit der eigenen Lizenz in `LICENSE.md` und denen der enthaltenen Software in `THIRD-PARTY-NOTICES.md` und im Ordner `licenses`.

## 2. Auf die Konsole kopieren { #2-copy-it-to-the-console }

Kopieren Sie den Ordner `Silverdash360` über FTP oder von einem USB-Laufwerk auf die Festplatte der Konsole, etwa nach `Hdd1:\Apps\Silverdash360`.

## 3. Starten { #3-start-it }

Starten Sie `default.xex` in diesem Ordner mit Ihrem Dateimanager oder Launcher. Beim ersten Start werden Sie mit ein paar grundlegenden Einstellungen begrüßt, etwa ob der FTP-Server mit Silverdash360 starten soll (siehe [Willkommensbildschirm](settings.md#welcome-screen)), und jedes Paket auf der Konsole wird gelesen, was bei einer großen Sammlung ein oder zwei Minuten dauert; die Spiele und Apps erscheinen nach und nach, und spätere Starts sind schnell.

Silverdash360 speichert seine Einstellungen, die gelesene Bibliothek und die heruntergeladenen Cover in einem Ordner `Data` neben `default.xex`. Wenn Sie `Data` löschen, beginnt es von vorn.

## Weiter { #next }

- Neue Versionen installieren sich selbst, wenn Sie es sagen: siehe [Aktualisieren](updating.md).
- Wie Sie sich zurechtfinden, steht unter [Bedienung](getting-around.md).
- Wenn etwas nicht stimmt, lesen Sie [Fehlerbehebung](troubleshooting.md).
- Wie Sie Silverdash360 selbst bauen, steht unter [Entwicklung](development.md).
