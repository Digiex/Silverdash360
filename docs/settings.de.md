# Einstellungen { #settings }

![Einstellungen](images/settings.webp)

| Einstellung | |
|---|---|
| **Thema** | Die Hintergrundbilder und Farben: siehe [Themen](#themes) |
| **Dashboard-Stil** | Der eigene Hub von Silverdash360 oder ein anderer installierter Stil, wird angezeigt, wenn es einen gibt: siehe [Dashboard-Stil](#dashboard-style) |
| Die eigenen Einstellungen der Plug-ins | Etwa die des Plug-ins Weather, bei Plug-ins, die welche haben |
| **Plug-ins** | Die installierten Plug-ins, wird angezeigt, wenn es welche gibt: was jedes hinzufügt, seine Einstellungen und ein Schalter, um es auszuschalten. Woher Sie sie bekommen, steht unter [Der Store](store.md) |
| **Sprache** | Die Sprache von Silverdash360: die der Konsole, so wie ihre eigenen Apps sie wählen, oder eine andere, für die es eine Übersetzung gibt. Silverdash360 startet in der gewählten neu: siehe [Übersetzen](translating.md#which-language-is-shown) |
| **Uhr über das Internet stellen** | Stellt die Uhr der Konsole, wenn sie eindeutig falsch geht: siehe [Die Uhr](#the-clock) |
| **Systemeinstellungen** | Die Einstellungen der Konsole, wie die Xbox Steuerung sie hat: siehe [Systemeinstellungen](#system-settings) |
| **Speicher** | Alles Gespeicherte, das Größte zuerst |
| **Suche** | Ein Spiel oder eine App finden |
| **Datei-Browser** | Alle Dateien auf den Laufwerken der Konsole |
| **FTP-Server** | Die Laufwerke der Konsole über das Netzwerk, jetzt ein oder aus: siehe [FTP-Server](#ftp-server) |
| **FTP-Server mit Silverdash starten** | Startet ihn bei jedem Start von Silverdash360 |
| **FTP-Benutzername**, **FTP-Passwort** | Womit sich FTP-Clients anmelden |
| **Willkommensbildschirm** | Die grundlegenden Einstellungen, wie beim ersten Start: siehe [Willkommensbildschirm](#welcome-screen) |
| **Durchsuchte Ordner** | Weitere Ordner, in denen nach Spielen und Apps gesucht wird, neben `Games` und `Apps` jedes Laufwerks: siehe [Durchsuchte Ordner](#scan-folders) |
| **Bibliothek aktualisieren** | Liest jedes Paket erneut, auch Add-ons, Spielstände und Videos, für den Fall, dass etwas fehlt oder veraltet ist |
| **Anmelden** | Meldet ein Profil an |
| **Systemversion**, **Konsolenzeit** | Die der Konsole |
| **Läuft als Titel**, **Läuft aus** | Die Titel-ID, als die Silverdash360 läuft, und sein Ordner |
| **Version** | Version, Build und Commit von Silverdash360. Zeigt auch an, wenn Dateien von Silverdash360 fehlen: Installieren Sie es dann neu |
| **Nach Updates suchen** | Sucht nach einer neuen Version: siehe [Aktualisieren](updating.md) |
| **Über Silverdash360**, **Digiex**, **Erstellt mit Xbox360ADK** | Wo Silverdash360, seine Entwickler und das Kit, mit dem es erstellt ist, im Web zu finden sind |
| **Zurück zur Xbox Steuerung** | Verlässt Silverdash360 zur Xbox Steuerung, wie **Xbox Dashboard** unter den Apps, auch dort, wo Silverdash360 das Standard-Dashboard ist |
| **Debug-Server** | Für Tests und Entwicklung, aus, solange Sie ihn nicht einschalten: siehe [Debug-Server](#debug-server). Wenn er an ist, kann jeder in Ihrem Netzwerk Silverdash360 steuern |

## Systemeinstellungen { #system-settings }

**Systemeinstellungen** enthält die Konsoleneinstellungen und Netzwerkeinstellungen der Xbox Steuerung, Seite für Seite in ihrer Reihenfolge, mit ihren Auswahlmöglichkeiten, und ändert sie so, wie sie es tut:

| Seite | Einstellungen |
|---|---|
| **Anzeige** | HDTV-Einstellungen (oder Bildschirmauflösung), Bildschirmformat, Referenzpegel (oder Schwarzwert), PAL-Einstellungen, HDMI-Farbraum, Anzeigeerkennung, Bildschirmschoner, 3D-Fernsehen, Fernsehergröße |
| **Audio** | Digitalausgang, Soundeffekte, Datensammlungston |
| **Sprache und Region** | Sprache, Region |
| **Uhr** | Datum und Zeit, Zeitformat, Zeitzone, Sommerzeit |
| **Hoch- und Herunterfahren** | Starten, Automatische Abschaltung, Herunterladen im Hintergrund |
| **Automatische Wiedergabe**, **Automatisches Herunterladen**, **Fernbedienung** | Ein oder aus, und welche Fernbedienungen |
| **Systeminformationen** | Seriennummer und ID der Konsole, die Versionen und die Codes, nach denen der Support fragt |
| **Konsolenname** | Xbox 360, Living Room, Family Room, Game Room, Bedroom oder ein eigener Name (Benutzerdefiniert...) |
| **Netzwerkeinstellungen** | Netzwerk konfigurieren (IP-Einstellungen, DNS-Einstellungen, Drahtlos, PPPoE-Einstellungen, Erweiterte Einstellungen, Werkseitige Voreinstellungen wiederherstellen), Xbox Live-Verbindung testen, Netzwerkstatistik, und die verwendete Adresse, Maske, Gateway und DNS-Server |

Es wird nur angezeigt, was Ihr Kabel, Ihr Fernseher und Ihre Region haben, wie in der Xbox Steuerung: PAL-Einstellungen etwa nur auf einer PAL-Konsole. Fernsehergröße wird für einen Fernseher angezeigt, der seine Größe angibt; die Xbox Steuerung zeigt sie nur für einen 3D-Fernseher, da 3D-Spiele sie verwenden. Die meisten Änderungen gelten sofort.

- **HDTV-Einstellungen** führt auf, was Ihre Anzeige annimmt, wie die Xbox Steuerung: ihre beste Auflösung zuerst als **Automatische Auflösung**, 480p, 720p, 1080i und 1080p (ausgegraut, wenn ein HDMI-Fernseher sie nicht annimmt), dann die anderen, die sie annimmt. Silverdash360 startet in der gewählten neu und fragt, ob sie behalten werden soll. Wenn Sie nicht innerhalb von 10 Sekunden Ja sagen, etwa weil der Fernseher nichts zeigt, versucht es das nächste Timing der Konsole für diese Auflösung (HDMI, DVI und VGA), und wenn es keines gibt, kehrt es zur alten Auflösung zurück.
- **PAL-Einstellungen**: werden ebenfalls nur behalten, wenn Sie innerhalb von 10 Sekunden Ja sagen.
- **Bildschirmformat**, **Referenzpegel** und **HDMI-Farbraum**: Silverdash360 startet neu, um sie zu verwenden.
- **Anzeigeerkennung** und **3D-Fernsehen**: Die Konsole startet neu, sobald Sie einem sofortigen Neustart zustimmen. Wird die Anzeigeerkennung ausgeschaltet, geht es auf 640 x 480, normales Bildschirmformat und digitales Stereo, wie in der Xbox Steuerung.
- **Zeitzone** und **Sommerzeit** halten die Uhr auf derselben Ortszeit, außer Xbox Live stellt die Uhr; **Datum und Zeit** kann dann auch nicht geändert werden.
- **Starten**: ab dem nächsten Start. Ein mit DashLaunch eingerichtetes Dashboard startet anstelle der Xbox Steuerung.

- **Netzwerkeinstellungen**: **Fertig** auf jeder Seite speichert ihre Einstellungen, und das Netzwerk verwendet sie sofort. **Drahtlos** führt die gefundenen Netzwerke auf, das stärkste zuerst; wenn Sie eines wählen, wird nach seinem Schlüssel gefragt, und dann innerhalb von 20 Sekunden gemeldet, ob die Konsole ihm beigetreten ist. Die Konsole verwendet stattdessen ein eingestecktes Netzwerkkabel, ist eines eingesteckt, wird das Netzwerk also nur gespeichert. **Xbox Live-Verbindung testen** prüft das Netzwerk, das Internet und Xbox Live. **Netzwerkstatistik** ebenfalls, und misst dann Latenz und Paketverlust, Upload- und Download-Geschwindigkeit gegen die Testserver von Xbox Live, und bei WLAN die Signalstärke und die WLAN-Geschwindigkeit. Jeder Test dauert etwa 10 Sekunden.

- **Systeminformationen**: Das versteckte **Systemeinstellungen zurücksetzen** der Xbox Steuerung gibt es hier auch. Drücken Sie auf der Seite Systeminformationen die Tastenfolge der Xbox Steuerung (LT, RT, X, Y, LB, RB); nachdem Sie Ja gesagt haben, werden die Einstellungen der Konsole auf die Werkseinstellungen zurückgesetzt, und sie startet neu. Ihre Spiele, Profile und Spielstände bleiben.

Angeschlossene Geräte gibt es hier noch nicht, ebenso wenig die PC- und Windows Media Center-Tests der Netzwerkeinstellungen, Ad-hoc-Netzwerke und WLAN-Bridges.

## Die Uhr { #the-clock }

Bei einer Konsole, die ohne Strom war, kann die Uhr danach um Jahre falsch gehen, und dann funktioniert keine sichere Verbindung: keine Cover, kein Store, keine Updates. Wenn **Uhr über das Internet stellen** eingeschaltet ist, und das ist es, solange Sie es nicht ausschalten, fragt Silverdash360 einen Zeitserver im Internet, wenn die Zeit der Uhr älter ist als Ihre Version von Silverdash360, und stellt sie. Sonst lässt es die Uhr in Ruhe. Zeitzone und Sommerzeit sind die Einstellungen der Konsole.

Uhrzeiten und Daten werden so geschrieben, wie es in Ihrer Sprache und Ihrem Land üblich ist, und die Uhr im Hub richtet sich nach dem **Zeitformat** der Konsole.

## Dashboard-Stil { #dashboard-style }

Ein Dashboard-Stil ersetzt das ganze Aussehen, mit denselben Spielen, Apps, Medien und Einstellungen darin. **Dashboard-Stil** führt die Stile im Ordner von Silverdash360 auf, und A auf einem startet Silverdash360 darin neu. Ein neuer Stil wird zuerst für die Konsole kompiliert, was einmal eine Weile dauert. Wenn ein Stil nicht startet, zeigt Silverdash360 seinen eigenen Hub, nennt den Grund und versucht es mit diesem Stil erst wieder, wenn Sie ihn erneut wählen oder er aktualisiert wurde.

## Willkommensbildschirm { #welcome-screen }

![Willkommen](images/welcome.webp)

Der Willkommensbildschirm, **Willkommen bei Silverdash360**, öffnet sich beim ersten Start mit den grundlegenden Einstellungen: die Sprache, das Stellen der Uhr über das Internet und ob der FTP-Server mit Silverdash360 startet, und wenn ja, sein Benutzername und Passwort. Er öffnet sich erneut nach einem Update, das grundlegende Einstellungen hinzufügt, und diese sind als **neu** markiert: so auch nach dem Umstieg von 0.5.0 oder älter. Weiter oder B geht zu Silverdash360. **Willkommensbildschirm** in den Einstellungen öffnet ihn jederzeit.

## Themen { #themes }

![Thema](images/theme.webp)

Das Thema folgt standardmäßig dem der Xbox Steuerung (**Wie die Xbox Steuerung**), Ihre Hintergrundbilder kommen also mit. **Thema** führt die in die Xbox Steuerung integrierten Themen und die auf der Konsole installierten auf; A verwendet eines. Jedes Profil behält das Thema, das es gewählt hat, und so auch „niemand angemeldet“: Beim Abmelden erscheint das Thema, das gewählt wurde, während niemand angemeldet war, oder die eigenen Farben von Silverdash360, wenn keines gewählt wurde. Die integrierten Themen (Spectrum, Day und Night) werden aus den Dateien der Xbox Steuerung gelesen, es sind also die, die Ihre Dashboard-Version hat; das Xbox 360-Thema des Dashboards ist nicht unter diesen Dateien, daher zeigt Silverdash360 dafür seine eigenen Farben. Die vier Hintergrundbilder eines Themas gehen an die Bereiche, wie sie an die Blades des ersten Dashboards gingen: das erste (das von Xbox Live) an Startseite, Apps und Ich, das zweite an Spiele, das dritte an Medien und das vierte (das von System) an Einstellungen. Seine Farben werden die von Silverdash360. **Silverdash** sind die eigenen Farben von Silverdash360, ohne Hintergrundbild. **Blades (Standard)** und **Blades (Carbon)** sind Farben nach den zwei Stilen des ersten Xbox 360-Dashboards, ohne Hintergrundbild; wie bei seinen Blades hat jeder Bereich seine eigene Farbe: Ich ist das Orange von Xbox Live, Spiele grün, Medien blau, Apps die des Marketplace-Blades und Einstellungen die des System-Blades. Bilderthemen, die in der Xbox Steuerung aus Ihren eigenen Bildern erstellt wurden, funktionieren auch. Ist das Thema des Dashboards für Ihr Profil ein Themenpaket, das nicht mehr installiert ist, etwa eines aus einem älteren Dashboard, zeigt Silverdash360 seine eigenen Farben, und die Einstellungen nennen das fehlende Thema.

## Themen-Editor { #theme-editor }

**Aktuelles Thema bearbeiten**, die erste Zeile von **Thema**, erstellt ein eigenes Thema, ausgehend vom angezeigten:

![Themen-Editor](images/theme-editor.webp)


- **Farben**: der Akzent, sekundärer Text, Felder, das ausgewählte Feld und die drei Farben des Hintergrunds. A auf einer öffnet ein Farbraster; das Dashboard übernimmt jede, während Sie sich bewegen, A behält sie und B stellt die alte wieder her.
- **Hintergrundbild 1 bis 4**: für Startseite, Apps und Ich, für Spiele, für Medien und für Einstellungen, wie bei einem Thema. Ein Hintergrundbild kann keines sein, ein JPEG- oder PNG-Bild auf den Laufwerken der Konsole (bis 4 MB) oder ein beliebiges Hintergrundbild der integrierten und installierten Themen, das beim Auswählen hinter der Liste angezeigt wird.
- **Speichern** macht es zum eigenen Thema des angemeldeten Profils (oder von „niemand angemeldet“, wenn niemand angemeldet ist) und verwendet es. **Auch speichern, wenn niemand angemeldet ist** behält es auch für die Zeit, in der niemand angemeldet ist.
- **Speichern unter...** fragt nach einem Namen und speichert es in Silverdash360 für alle auf der Konsole; es steht unter diesem Namen in **Thema**. X auf einem gespeicherten Thema dort, zweimal, löscht es.

B verlässt den Editor ohne Speichern und stellt die Farben wieder her. Ist es gespeichert, wählt **Eigenes Thema** in der Themenliste es wieder; es wird für ein Profil aufgeführt, das eines hat, oder für „niemand angemeldet“, wenn es eines für niemanden gibt.

## Speicher { #storage }

![Speicher](images/storage.webp)

Alles, was auf der Konsole gespeichert ist, das Größte zuerst, nach Art: Spiele, Apps, Add-ons, Titel-Updates, Spielstände und Medien. LB und RB filtern es. A öffnet den Titel, zu dem ein Paket gehört. Add-ons und Spielstände sind so, wie Silverdash360 sie zuletzt gelesen hat: als Sie die Seite ihres Titels geöffnet haben oder beim letzten **Bibliothek aktualisieren**.

## Datei-Browser { #file-browser }

Alle Ordner und Dateien auf den Laufwerken der Konsole. A öffnet einen Ordner, spielt ein Lied, Video oder Bild ab oder startet eine `.xex`, oder eine `.xbe` der ersten Xbox im Emulator der Konsole. Ein Inhaltspaket zeigt seinen Namen und sein Bild. Eine `.xex` oder `.xbe` zeigt das Symbol ihres Spiels oder ihrer App: ihr eigenes, wenn die Datei gelesen werden kann, sonst das aus der Bibliothek oder, wenn die Konsole online ist, das von x360db. Die Dateien der meisten Spiele sind verschlüsselt, ihre Symbole kommen also aus den beiden letzten.

Y auf einer `.xex` oder `.xbe` fügt sie der Bibliothek hinzu, wo immer sie liegt: Wählen Sie **Spiele** oder **Apps** für das Regal, in dem sie aufgeführt wird. Y auf einer, die schon hinzugefügt ist, verschiebt sie in das andere Regal, oder **Aus Bibliothek entfernen** nimmt sie wieder heraus; die Datei selbst bleibt, wo sie ist. Siehe [Was aufgeführt wird](games-and-apps.md#whats-listed).

Y auf einem Ordner lässt die Bibliothek ihn durchsuchen: siehe [Durchsuchte Ordner](#scan-folders).

## Durchsuchte Ordner { #scan-folders }

Silverdash360 sucht in den Ordnern `Games` und `Apps` jedes Laufwerks nach Spielen und Apps. Wenn Sie sie anderswo aufbewahren, oder in eigene Ordner sortiert wie `Games\360`, fügen Sie diese Ordner zum Durchsuchen hinzu:

1. Gehen Sie im [Datei-Browser](#file-browser) zu dem Ordner, der die Ordner der Spiele enthält, etwa `Hdd1\Games\360`.
2. Wählen Sie ihn aus (ohne ihn zu öffnen) und drücken Sie Y.
3. Wählen Sie **Nach Spielen durchsuchen** oder **Nach Apps durchsuchen**.

Jeder Ordner darin wird dann so durchsucht wie die in `Games`: nach seiner `default.xex`, oder bei Apps auch nach der `.xex`, die wie der Ordner heißt (`Aurora\Aurora.xex`), und bei den Spielen oder den Apps aufgeführt. Durchsucht werden nur die Ordner direkt darin, nicht die Ordner in diesen. Die Bibliothek wird sofort erneut gelesen, und ein Spiel, das schon anderswo gefunden wurde, wird einmal aufgeführt.

**Durchsuchte Ordner** in den Einstellungen führt die durchsuchten Ordner auf, mit **Ordner hinzufügen**, um zu den Laufwerken zu gehen. Y auf einem in der Liste durchsucht ihn für das andere Regal, oder **Nicht mehr durchsuchen** nimmt seine Spiele aus der Bibliothek; die Dateien bleiben, wo sie sind. Ein Ordner auf einem USB-Laufwerk, das nicht eingesteckt ist, wird als nicht verbunden angezeigt und wieder durchsucht, wenn es zurück ist.

Spiele der ersten Xbox, die als Ordner vorliegen, mit einer `default.xbe` statt einer `default.xex`, werden genauso gefunden, also kann auch `Games\OG` nach Spielen durchsucht werden.

## FTP-Server { #ftp-server }

Der FTP-Server gibt die Laufwerke der Konsole frei, solange Silverdash360 läuft. **FTP-Server** schaltet ihn mit A ein und aus und zeigt Adresse, Benutzername und Passwort, solange er läuft. Ist **FTP-Server mit Silverdash starten** eingeschaltet, startet er jedes Mal von selbst.

Der Benutzername ist `xbox` und das Passwort sechs Ziffern, die beim ersten Start erzeugt werden; beide bleiben gleich, bis Sie sie ändern. A auf **FTP-Benutzername** oder **FTP-Passwort** öffnet die Tastatur der Konsole, um ihn zu ändern.

- Verbinden Sie sich mit einfachem FTP, etwa mit FileZilla und **Only use plain FTP**; TLS gibt es nicht.
- Jedes Laufwerk ist ein Ordner: `Hdd1`, `Usb0` bis `Usb2`, `Mu0`, `Mu1` und `Dvd` (schreibgeschützt).
- Sie können herunterladen, hochladen, umbenennen und löschen, und Ordner anlegen und entfernen.
- FTP sendet das Passwort unverschlüsselt, verwenden Sie es also in einem Netzwerk, dem Sie vertrauen.

## Debug-Server { #debug-server }

**Debug-Server**, die letzte Einstellung, schaltet einen TCP-Port (4601) ein, der Befehle von einem PC entgegennimmt: das, was Tests, `tools\deploy.py` und die anderen Werkzeuge im [Repository](https://github.com/Digiex/Silverdash360) verwenden (siehe [Debug-Server und Tests](development.md#debug-server-and-tests)). A schaltet ihn sofort ein und aus, und er bleibt beim nächsten Start von Silverdash360 so, wie Sie ihn gelassen haben. Er ist aus, solange Sie ihn nicht einschalten; Builds zum Testen haben ihn eingeschaltet.

**Er hat kein Passwort.** Solange er an ist, kann jeder in Ihrem Netzwerk Silverdash360 steuern, die Dateien auf den Laufwerken der Konsole lesen und Programme starten. Lassen Sie ihn aus, außer Sie testen oder entwickeln, und verwenden Sie ihn dann in einem Netzwerk, dem Sie vertrauen.
