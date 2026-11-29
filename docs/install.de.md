# Installation

Silverdash360 besteht aus zwei Teilen: einem Basispaket mit allem, was es zum Laufen braucht, aus dem [Silverdash360-Thread auf Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), und den Dateien des neuesten Updates von [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), die darüber kommen.

## Was Sie brauchen

- **Eine Xbox 360, auf der Homebrew läuft** (RGH oder JTAG). Silverdash360 ist nicht für eine Retail-Konsole signiert und startet deshalb nicht auf einer.
- **Eine Möglichkeit, Dateien auf die Konsole zu kopieren**, etwa einen FTP-Client oder ein USB-Laufwerk.

## 1. Das Basispaket herunterladen

Laden Sie das Basispaket, etwa `Silverdash360-0.1.2-console.zip`, aus dem ersten Beitrag des [Silverdash360-Threads auf Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) herunter und entpacken Sie es. Es enthält einen Ordner `Silverdash360` mit allem, was Silverdash360 braucht.

## 2. Das neueste Update hinzufügen

Das Basispaket wird nicht mit jeder Version aktualisiert, fügen Sie ihm also die Dateien der neuesten hinzu. Neben seinem Ordner `Silverdash360` liegen zwei Skripte, die das erledigen: Sie laden die neueste Version von GitHub herunter, prüfen sie und legen ihre Dateien in den Ordner:

- **Windows 10 oder neuer**: Doppelklicken Sie auf `install_updates.cmd`.
- **macOS 12 oder neuer**: Doppelklicken Sie auf `install_updates.command`. Wenn macOS meldet, dass es die Datei nicht auf Schadsoftware prüfen kann, klicken Sie mit der rechten Maustaste darauf, wählen Sie **Öffnen** und dann noch einmal **Öffnen**; oder führen Sie `bash install_updates.command` im Terminal aus.

Wie das Update auf der Konsole selbst lassen sie die nativen Images weg, wenn die Laufzeitumgebung des Pakets nicht die ist, für die sie erstellt wurden. Führen Sie eines davon erneut aus, wann immer es eine neuere Version gibt, bevor Sie den Ordner auf die Konsole kopieren.

Oder von Hand:

1. Laden Sie die ZIP-Datei der [neuesten Version](https://github.com/Digiex/Silverdash360/releases/latest) auf GitHub herunter, etwa `Silverdash360-0.1.2.zip`.
2. Entpacken Sie alles darin in den Ordner `Silverdash360` des Basispakets und ersetzen Sie die vorhandenen Dateien. `LICENSE.md`, `INSTALL.txt` und `NativeImage.txt` können Sie weglassen.

Hat die neueste Version dieselbe Versionsnummer wie das Basispaket, gibt es nichts hinzuzufügen.

## 3. Auf die Konsole kopieren

Kopieren Sie den Ordner `Silverdash360` über FTP oder von einem USB-Laufwerk auf die Festplatte der Konsole, etwa nach `Hdd1:\Apps\Silverdash360`.

## 4. Starten

Starten Sie `default.xex` in diesem Ordner mit Ihrem Dateimanager oder Launcher. Beim ersten Start werden Sie mit ein paar grundlegenden Einstellungen begrüßt, etwa ob der FTP-Server mit Silverdash360 starten soll (siehe [Willkommensbildschirm](settings.md#welcome-screen)), und jedes Paket auf der Konsole wird gelesen, was bei einer großen Sammlung ein oder zwei Minuten dauert; die Spiele und Apps erscheinen nach und nach, und spätere Starts sind schnell.

Silverdash360 speichert seine Einstellungen, die gelesene Bibliothek und die heruntergeladenen Cover in einem Ordner `Data` neben `default.xex`. Wenn Sie `Data` löschen, beginnt es von vorn.

## Weiter

- Neue Versionen installieren sich selbst, wenn Sie es sagen: siehe [Aktualisieren](updating.md).
- Wie Sie sich zurechtfinden, steht unter [Bedienung](getting-around.md).
- Wie Sie Silverdash360 selbst bauen oder das Basispaket aus der App erstellen, auf der es läuft, steht unter [Entwicklung](development.md).
