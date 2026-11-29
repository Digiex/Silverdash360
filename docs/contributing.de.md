# Mitwirken { #contributing }

Beiträge sind willkommen: Fehlerbehebungen, Funktionen, Dokumentation, Tests auf Ihrer Konsole und gute Fehlerberichte. Pull Requests gehen an [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Wie Sie helfen können { #ways-to-help }

- **Melden Sie Probleme und Ideen** auf [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): siehe [Probleme und Ideen](issues.md).
- **Testen Sie auf Ihrer Konsole**, besonders mit einer großen Sammlung, USB-Laufwerken, Medienservern oder Themen, die andere vielleicht nicht haben, und sagen Sie, was funktioniert und was nicht.
- **Übersetzen Sie es** in Ihre Sprache: siehe [Übersetzen](translating.md).
- **Verbessern Sie die Dokumentation**: Jede Seite hier hat einen Bearbeiten-Link zu ihrer Datei im Ordner `docs`.
- **Beheben Sie etwas oder fügen Sie eine Funktion hinzu**, mit einem Pull Request.

## Bevor Sie anfangen { #before-you-start }

Für eine kleine Fehlerbehebung genügt ein Pull Request allein. Für eine neue Funktion oder eine größere Änderung eröffnen Sie zuerst ein [Issue](https://github.com/Digiex/Silverdash360/issues) oder kommentieren ein vorhandenes, damit wir uns einigen können, wie es funktionieren soll, bevor Sie Zeit darauf verwenden. Issues mit den Labels [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) und [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) sind ein guter Anfang.

## Eine Änderung machen { #making-a-change }

1. Forken Sie das Repository und erstellen Sie einen Branch von `master`.
2. Richten Sie den Build ein: Führen Sie `.\tools\Configure.ps1` aus, das das SDK [Silverlight360](https://github.com/Digiex/Silverlight360) findet oder klont und einrichtet, und erstellen Sie selbst eine Laufzeitumgebung (siehe [Entwicklung](development.md#building) und [Die Laufzeitumgebung](development.md#the-runtime)).
3. Nehmen Sie die Änderung vor, im Stil des umgebenden Codes.
4. Probieren Sie sie auf einer Konsole aus, auf der Homebrew läuft, oder in [xenia-edge](development.md#running-in-xenia-edge): ein Debug-Build, `tools\deploy.py`, um ihn auf die Konsole zu bringen, und die Tests in `tests` (siehe [Debug-Server und Tests](development.md#debug-server-and-tests)).
5. Aktualisieren Sie die Dokumentation in `docs`, wenn Sie ändern, was Benutzer sehen oder tun.
6. Eröffnen Sie einen Pull Request gegen `master`.

## Pull Requests { #pull-requests }

- Beschränken Sie jeden auf eine Änderung, damit er sich leicht prüfen lässt; eine Fehlerbehebung und eine unabhängige Funktion sind zwei Pull Requests.
- Sagen Sie, was er ändert und warum, welches Issue er behebt (`Fixes #12`), und wie Sie ihn getestet haben: auf welcher Konsole oder in xenia, und welche Testsuites bestanden wurden.
- Screenshots helfen bei allem, was auf dem Bildschirm ist: `tools\screenshot.py` nimmt sie von einem laufenden Debug-Build auf (siehe die [README der Tests](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Commit-Nachrichten sagen in einer kurzen ersten Zeile, was die Änderung tut, etwa „Keep a theme pick for each profile“.
- Er muss sich mit `tools\Build.ps1 -Release` ohne neue Warnungen bauen lassen.

## Was nicht hinein darf { #what-cant-go-in }

- **Die Laufzeitumgebung und die Dateien der Spender-App**: `default.xex`, `xcoreclr.dll`, die Framework-Assemblys und alles andere aus der Plex-App oder von Microsoft. Digiex darf sie nicht weitergeben, daher kommen sie nie ins Repository oder in eine Version auf GitHub.
- **Code oder Dateien aus dem Xbox 360 SDK** oder aus Projekten anderer, deren Lizenzen das nicht erlauben.
- **Alles aus der Firmware einer Konsole**, etwa die Dateien ihres Dashboards: Silverdash360 liest sie stattdessen auf der Konsole.

## Lizenz { #license }

Silverdash360 steht unter der [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) mit einer zusätzlichen Bedingung. Mit dem Eröffnen eines Pull Requests stimmen Sie zu, dass Ihr Beitrag unter denselben Bedingungen lizenziert wird.

## Fragen { #questions }

Fragen Sie im [Silverdash360-Thread auf Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) oder in dem Issue, an dem Sie arbeiten.
