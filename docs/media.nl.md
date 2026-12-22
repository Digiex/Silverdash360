# Media { #media }

De sectie **media** toont waar je muziek, video's en afbeeldingen staan:

![Media](images/media.webp)


- **De stations**: de harde schijf, USB-stations en een datadisc.
- **Mediaservers** in je netwerk die delen via DLNA, zoals Windows Media Player, Plex en Kodi. Er wordt naar gezocht als je op de sectie media blijft.
- **Gedownloade video's**: de films, tv-programma's en trailers die je van Xbox LIVE hebt gedownload, met hun afbeeldingen. Een video die is gedownload na de laatste **Bibliotheek vernieuwen** in de instellingen, verschijnt na de volgende.
- **Schijf afspelen**, met een dvd-film of een game in het station.

Een bron opent als mappen. LB en RB filteren ze: alles, muziek, video's of afbeeldingen.

## Afspelen { #playing }

A op een nummer of een video speelt het af, en daarna de rest van dezelfde soort in de map. Tijdens het afspelen:

| Knop | |
|---|---|
| A | Speelt af en pauzeert |
| LB en RB | 10 seconden terug en verder |
| X en Y | De vorige en de volgende in de map |
| Links en rechts, de linkerstick, of LT en RT | Beweegt over de balk, sneller naarmate je verder duwt of trekt; het speelt vanaf daar verder zodra je loslaat |
| Omlaag, daarna links en rechts | Gaat naar de knoppen onder de balk; A drukt op een ervan, omhoog gaat terug naar de balk |
| Rechterstick, ingedrukt | Toont en verbergt de details: indelingen, bitrates en framerates |
| B | Gaat terug |

De bediening verschijnt als je op een knop drukt en verdwijnt bij video na vier seconden. Terwijl een video speelt, blijft de schermbeveiliging van de console uit. Een video pauzeert zolang de Guide open is en gaat verder als je die sluit; muziek blijft spelen.

**Een afstandsbediening** werkt ook, die van de Xbox of een voor Windows Media Center: de knoppen voor afspelen, pauzeren, stoppen, overslaan, vooruitspoelen en terugspoelen doen wat ze zeggen in de speler en bij een diavoorstelling. Elders in Silverdash360 opent afspelen wat is geselecteerd, gaan de overslaanknoppen naar de volgende of de vorige sectie, en bewegen vooruitspoelen en terugspoelen een scherm langs een plank: zie [Bediening](getting-around.md#controls).

### Audiosporen en ondertiteling { #audio-tracks-and-subtitles }

Als een video meer dan één audiospoor heeft, of ondertiteling, staan de knoppen daarvoor na de andere onder de balk. A op een ervan toont de sporen. Silverdash360 onthoudt de taal die je kiest en gebruikt die voor de volgende video's die hem hebben; tot je er een kiest, is het geluid in de taal van de console als die er is, en verschijnt ondertiteling alleen als die als geforceerd is gemarkeerd.

Ondertiteling kan in het bestand zitten (SRT, ASS, SSA, WebVTT en MP4-tekst), of in een eigen bestand naast de video met dezelfde naam, zoals `Film.srt` of `Film.en.srt` voor `Film.mkv`. Die wordt als platte tekst getoond. Ondertiteling die uit afbeeldingen bestaat, zoals op dvd's en Blu-rays, wordt niet getoond.

Afbeeldingen gaan naar links en rechts, en A start een diavoorstelling.

## Indelingen { #formats }

- **Video**: MP4-, M4V-, MOV-, MKV-, WebM-, AVI-, WMV-, MPEG-, TS-, VOB-, FLV- en OGV-bestanden, met H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 en andere gangbare video erin.
- **Muziek**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 en DTS.
- **Afbeeldingen**: JPEG en PNG.

Er hoeft daarvoor niets op de console te worden geïnstalleerd. RealMedia-bestanden worden gedimd weergegeven, en worden niet afgespeeld.

720p speelt goed af, ook met HEVC; bij 1080p hangt het van het bestand af, en een bestand met een hoge bitrate kan beelden overslaan of haperen. De Windows Media-indelingen zijn tot nu toe weinig op een console getest.

## Mediaservers { #media-servers }

De bestanden van een mediaserver worden rechtstreeks vanaf de server afgespeeld. Als de server een bestand in meer dan één vorm aanbiedt, neemt Silverdash360 de eerste die de console kan bijhouden. Een server die 15 seconden niet antwoordt, wordt opgegeven, en een server die de verbinding verbreekt, wordt opnieuw gevraagd. Als de jouwe er niet bij staat:

- Controleer of het delen via DLNA aan staat. In Plex is dat **Settings, DLNA, Enable the DLNA server**.
- De console en de server moeten op hetzelfde netwerk zitten, en het netwerk moet multicast doorlaten, wat sommige wifi-opstellingen blokkeren.
