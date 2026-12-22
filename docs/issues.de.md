# Probleme und Ideen { #problems-and-ideas }

Probleme und Funktionswünsche gehören zu [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), wo sie verfolgt werden, bis sie behoben oder erledigt sind. Sie brauchen ein GitHub-Konto, das kostenlos ist. Für Fragen und Gespräche über Silverdash360 gibt es den [Silverdash360-Thread auf Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Bevor Sie eines eröffnen, sehen Sie die [offenen Issues](https://github.com/Digiex/Silverdash360/issues) durch, falls es schon da ist. Ein 👍 auf einem Issue sagt, dass Sie es auch möchten, und ein Kommentar kann ergänzen, was bei Ihnen anders ist.

## Ein Problem melden { #reporting-a-problem }

Lesen Sie zuerst [Fehlerbehebung](troubleshooting.md). Wenn es dort nicht steht, [melden Sie das Problem](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Das Formular fragt nach:

- **Was passiert ist**, und was Sie stattdessen erwartet haben.
- **Wie es dazu kommt**: der Bereich, die Seite oder der Titel, und die Tasten, die Sie gedrückt haben.
- **Die Version**: **Version** in den Einstellungen, etwa `1.0.0, Build 700 (Commit 3c4fe74)`, und ob es nach einem Update von 0.5.0 oder älter angefangen hat. Es lohnt sich, zuerst auf die [neueste Version](updating.md) zu aktualisieren, falls es schon behoben ist.
- **Die Konsole**: **Systemversion** in den Einstellungen, und ob es eine Retail-Konsole (RGH, JTAG), ein Development Kit oder der Emulator xenia ist.
- **Der Dashboard-Stil und die Plug-ins**, falls Sie welche haben: Beides steht in den Einstellungen. Ob es auch ohne sie passiert, hilft sehr: siehe [Fehlerbehebung](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Das Protokoll**, wenn möglich: `Data\Logs\silverdash.log.last` im Ordner von Silverdash360, aus dem Lauf, bei dem etwas schiefging, oder `silverdash.log`, solange es noch läuft. Wenn sich Silverdash360 von selbst geschlossen hat oder nicht startet, fügen Sie `default.log` (oder `default.log.last` aus dem Lauf davor) neben `default.xex` hinzu, und ein Foto der Meldung, falls die Konsole eine gezeigt hat. Kopieren Sie die Dateien mit dem [FTP-Server](settings.md#ftp-server) herunter und ziehen Sie sie in das Formular. Sie enthalten Ihren Gamertag und die Namen Ihrer Spiele und Apps.

Ein Screenshot oder ein Foto des Bildschirms hilft auch.

## Eine Funktion wünschen { #asking-for-a-feature }

[Wünschen Sie sich eine Funktion](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): was Silverdash360 tun soll, und wobei es Ihnen helfen würde. Wie die Xbox Steuerung oder ein anderes Dashboard es macht, ist nützlich zu wissen.

Um es selbst zu beheben oder zu bauen, siehe [Mitwirken](contributing.md): Pull Requests sind willkommen.
