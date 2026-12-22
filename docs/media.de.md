# Medien { #media }

Der Bereich **medien** führt auf, wo Ihre Musik, Videos und Bilder sind:

![Medien](images/media.webp)


- **Die Laufwerke**: die Festplatte, USB-Laufwerke und eine Daten-Disc.
- **Medienserver** in Ihrem Netzwerk, die über DLNA freigeben, etwa Windows Media Player, Plex und Kodi. Nach ihnen wird gesucht, während Sie im Bereich Medien bleiben.
- **Heruntergeladene Videos**: die Filme, Serien und Trailer, die Sie von Xbox LIVE heruntergeladen haben, mit ihren Bildern. Ein Video, das seit dem letzten **Bibliothek aktualisieren** in den Einstellungen heruntergeladen wurde, erscheint nach dem nächsten.
- **Disc abspielen**, mit einem DVD-Film oder einem Spiel im Laufwerk.

Eine Quelle öffnet sich als Ordner. LB und RB filtern sie: alle, Musik, Videos oder Bilder.

## Abspielen { #playing }

A auf einem Lied oder Video spielt es ab, und danach den Rest seiner Art im Ordner. Während der Wiedergabe:

| Taste | |
|---|---|
| A | Spielt ab und hält an |
| LB und RB | 10 Sekunden zurück und vor |
| X und Y | Das vorige und das nächste im Ordner |
| Links und rechts, der linke Stick oder LT und RT | Bewegt sich auf der Leiste, umso schneller, je weiter Sie drücken oder ziehen; sobald Sie loslassen, läuft die Wiedergabe von dort |
| Unten, dann links und rechts | Geht zu den Schaltflächen unter der Leiste; A drückt eine, oben führt zurück zur Leiste |
| Rechter Stick, gedrückt | Blendet die Details ein und aus: Formate, Bitraten und Bildraten |
| B | Geht zurück |

Die Steuerung erscheint, wenn Sie eine Taste drücken, und verschwindet bei Videos nach vier Sekunden. Während ein Video läuft, bleibt der Bildschirmschoner der Konsole aus. Ein Video hält an, solange der Guide offen ist, und läuft weiter, wenn Sie ihn schließen; Musik spielt weiter.

**Eine Fernbedienung** funktioniert auch, die der Xbox oder eine für Windows Media Center: Ihre Tasten für Wiedergabe, Pause, Stopp, Überspringen, Vorspulen und Zurückspulen tun im Player und bei einer Diashow, was sie sagen. Anderswo in Silverdash360 öffnet Wiedergabe das Ausgewählte, die Tasten zum Überspringen gehen zum nächsten oder vorigen Bereich, und Vorspulen und Zurückspulen bewegen sich in einem Regal um einen Bildschirm: siehe [Steuerung](getting-around.md#controls).

### Tonspuren und Untertitel { #audio-tracks-and-subtitles }

Wenn ein Video mehr als eine Tonspur oder Untertitel hat, stehen die Schaltflächen dafür hinter den anderen unter der Leiste. A auf einer führt die Spuren auf. Silverdash360 merkt sich die Sprache, die Sie wählen, und verwendet sie für die nächsten Videos, die sie haben; bis Sie eine wählen, ist der Ton in der Sprache der Konsole, wenn es ihn gibt, und Untertitel erscheinen nur, wenn sie als erzwungen markiert sind.

Untertitel können in der Datei sein (SRT, ASS, SSA, WebVTT und MP4-Text) oder in einer eigenen Datei neben dem Video mit demselben Namen, etwa `Film.srt` oder `Film.en.srt` für `Film.mkv`. Sie werden als einfacher Text angezeigt. Untertitel, die Bilder sind, wie auf DVDs und Blu-rays, werden nicht angezeigt.

Bilder gehen nach links und rechts, und A startet eine Diashow.

## Formate { #formats }

- **Video**: MP4-, M4V-, MOV-, MKV-, WebM-, AVI-, WMV-, MPEG-, TS-, VOB-, FLV- und OGV-Dateien mit H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 und anderen gängigen Videoformaten darin.
- **Musik**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 und DTS.
- **Bilder**: JPEG und PNG.

Dafür muss nichts auf der Konsole installiert werden. RealMedia-Dateien werden abgeblendet aufgeführt und nicht abgespielt.

720p läuft gut, auch mit HEVC; bei 1080p kommt es auf die Datei an, und eine mit hoher Bitrate kann Bilder auslassen oder ruckeln. Die Windows Media-Formate wurden bisher nur wenig auf einer Konsole getestet.

## Medienserver { #media-servers }

Die Dateien eines Medienservers werden direkt vom Server abgespielt. Bietet der Server eine Datei in mehreren Formen an, nimmt Silverdash360 die erste, mit der die Konsole Schritt halten kann. Antwortet ein Server 15 Sekunden lang nicht, wird er aufgegeben, und einer, der die Verbindung abbricht, wird erneut gefragt. Wenn Ihrer nicht aufgeführt ist:

- Prüfen Sie, ob seine DLNA-Freigabe eingeschaltet ist. In Plex ist das **Settings, DLNA, Enable the DLNA server**.
- Die Konsole und der Server müssen im selben Netzwerk sein, und das Netzwerk muss Multicast durchlassen, was manche WLAN-Konfigurationen blockieren.
