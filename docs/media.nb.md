# Medier { #media }

Delen **medier** viser hvor musikken, videoene og bildene dine er:

![Medier](images/media.webp)


- **Stasjonene**: harddisken, USB-stasjoner og en dataplate.
- **Medieservere** på nettverket ditt som deler over DLNA, for eksempel Windows Media Player, Plex og Kodi. Det letes etter dem når du blir værende på delen medier.
- **Nedlastede videoer**: filmene, TV-programmene og trailerne du lastet ned fra Xbox LIVE, med bildene sine. En video som er lastet ned siden forrige **Oppdater biblioteket** i innstillingene, vises etter den neste.
- **Spill plate**, med en DVD-film eller et spill i stasjonen.

En kilde åpnes som mapper. LB og RB filtrerer dem: alt, musikk, videoer eller bilder.

## Avspilling { #playing }

A på en sang eller en video spiller den av, og deretter resten av samme type i mappen. Mens den spilles av:

| Knapp | |
|---|---|
| A | Spiller av og setter på pause |
| LB og RB | 10 sekunder bakover og fremover |
| X og Y | Forrige og neste i mappen |
| Venstre og høyre, venstre spak, eller LT og RT | Flytter langs linjen, raskere jo lenger du skyver eller trykker inn; avspillingen fortsetter derfra når du slipper |
| Ned, deretter venstre og høyre | Går til knappene under linjen; A trykker på en, opp går tilbake til linjen |
| Høyre spak, trykket inn | Viser og skjuler detaljene: formater, bithastigheter og bildefrekvenser |
| B | Går tilbake |

Kontrollene vises når du trykker på en knapp, og forsvinner etter fire sekunder av videoen. Mens en video spilles av, er konsollens skjermsparer av. En video settes på pause mens guiden er åpen, og fortsetter når du lukker den; musikk fortsetter å spille.

**En fjernkontroll** fungerer også, Xbox sin egen eller en for Windows Media Center: knappene for å spille av, sette på pause, stoppe, hoppe og spole frem og tilbake gjør det de sier i spilleren og for en lysbildefremvisning. Ellers i Silverdash360 åpner avspillingsknappen det som er valgt, hoppeknappene går til neste eller forrige del, og spoleknappene flytter en skjerm langs en hylle: se [Kontroller](getting-around.md#controls).

### Lydspor og undertekster { #audio-tracks-and-subtitles }

Når en video har mer enn ett lydspor, eller har undertekster, ligger knapper for dem etter de andre under linjen. A på en av dem viser sporene. Silverdash360 husker språket du velger, og bruker det for de neste videoene som har det; til du velger et, er lyden på konsollens språk når det finnes, og undertekster vises bare for det som er merket som tvunget.

Undertekster kan ligge i filen (SRT, ASS, SSA, WebVTT og MP4-tekst), eller i en egen fil ved siden av videoen med samme navn, for eksempel `Film.srt` eller `Film.en.srt` for `Film.mkv`. De vises som ren tekst. Undertekster som er bilder, som på DVD- og Blu-ray-plater, vises ikke.

Bilder blas til venstre og høyre, og A starter en lysbildefremvisning.

## Formater { #formats }

- **Video**: filer i MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV og OGV, med H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 og annen vanlig video i.
- **Musikk**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 og DTS.
- **Bilder**: JPEG og PNG.

Ingenting må installeres på konsollen for dem. RealMedia-filer vises nedtonet og spilles ikke av.

720p spilles godt av, også HEVC; 1080p avhenger av filen, og en med høy bithastighet kan miste bilder eller hakke. Windows Media-formatene er foreløpig lite testet på en konsoll.

## Medieservere { #media-servers }

Filene på en medieserver spilles av rett fra serveren. Når serveren tilbyr en fil i mer enn én form, tar Silverdash360 den første konsollen klarer å holde følge med. En server som slutter å svare i 15 sekunder, blir gitt opp, og en som bryter tilkoblingen, blir spurt på nytt. Hvis din ikke vises:

- Kontroller at DLNA-deling er på. I Plex er det **Settings, DLNA, Enable the DLNA server**.
- Konsollen og serveren må være på samme nettverk, og nettverket må slippe gjennom multicast, noe enkelte Wi-Fi-oppsett blokkerer.
