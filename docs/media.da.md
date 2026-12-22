# Medier { #media }

Sektionen **medier** viser, hvor din musik, dine videoer og billeder er:

![Medier](images/media.webp)


- **Drevene**: harddisken, USB-drev og en datadisk.
- **Medieservere** på dit netværk, der deler over DLNA, for eksempel Windows Media Player, Plex og Kodi. Der søges efter dem, når du bliver på sektionen medier.
- **Downloadede videoer**: de film, tv-programmer og trailere, du har downloadet fra Xbox LIVE, med deres billeder. En video, der er downloadet siden sidste **Opdater bibliotek** i indstillingerne, vises efter det næste.
- **Afspil disk**, med en DVD-film eller et spil i drevet.

En kilde åbner som mapper. LB og RB filtrerer dem: alt, musik, videoer eller billeder.

## Afspilning { #playing }

A på en sang eller en video afspiller den, og derefter resten af samme slags i mappen. Under afspilningen:

| Knap | |
|---|---|
| A | Afspiller og sætter på pause |
| LB og RB | 10 sekunder tilbage og frem |
| X og Y | Den forrige og den næste i mappen |
| Venstre og højre, venstre pind eller LT og RT | Flytter langs linjen, hurtigere jo længere du skubber eller trækker; der afspilles derfra, når du slipper |
| Ned, derefter venstre og højre | Går til knapperne under linjen; A trykker på en, op går tilbage til linjen |
| Højre pind, trykket ind | Viser og skjuler detaljerne: formater, bitrates og billedhastigheder |
| B | Går tilbage |

Betjeningen vises, når du trykker på en knap, og forsvinder efter fire sekunder ved video. Mens en video afspilles, holdes konsollens pauseskærm væk. En video sættes på pause, mens guiden er åben, og fortsætter, når du lukker den; musik spiller videre.

**En fjernbetjening** virker også, Xbox-konsollens eller en til Windows Media Center: dens knapper til afspilning, pause, stop, spring over, spol frem og spol tilbage gør det, de siger, i afspilleren og ved et diasshow. Andre steder i Silverdash360 åbner afspil det valgte, knapperne til at springe over går til den næste eller den forrige sektion, og spol frem og spol tilbage flytter en skærm langs en hylde: se [Betjening](getting-around.md#controls).

### Lydspor og undertekster { #audio-tracks-and-subtitles }

Når en video har mere end ét lydspor eller har undertekster, er der knapper til dem efter de andre under linjen. A på en viser sporene. Silverdash360 husker det sprog, du vælger, og bruger det til de næste videoer, der har det; indtil du vælger et, er lyden på konsollens sprog, når det findes, og undertekster vises kun for det, der er markeret som tvungent.

Undertekster kan være i filen (SRT, ASS, SSA, WebVTT og MP4-tekst) eller i en fil for sig selv ved siden af videoen med samme navn, for eksempel `Film.srt` eller `Film.en.srt` til `Film.mkv`. De vises som almindelig tekst. Undertekster, der er billeder, som på dvd'er og Blu-rays, vises ikke.

Billeder går til venstre og højre, og A starter et diasshow.

## Formater { #formats }

- **Video**: MP4-, M4V-, MOV-, MKV-, WebM-, AVI-, WMV-, MPEG-, TS-, VOB-, FLV- og OGV-filer med H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 og anden almindelig video i.
- **Musik**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 og DTS.
- **Billeder**: JPEG og PNG.

Der skal ikke installeres noget på konsollen til dem. RealMedia-filer vises nedtonet og afspilles ikke.

720p afspilles godt, også HEVC; 1080p afhænger af filen, og en med høj bitrate kan tabe billeder eller hakke. Windows Media-formaterne er indtil videre kun testet lidt på en konsol.

## Medieservere { #media-servers }

En medieservers filer afspilles direkte fra serveren. Når serveren tilbyder en fil i mere end én form, tager Silverdash360 den første, konsollen kan følge med til. En server, der ikke svarer i 15 sekunder, opgives, og en, der afbryder forbindelsen, spørges igen. Hvis din ikke vises:

- Tjek, at dens DLNA-deling er slået til. I Plex er det **Settings, DLNA, Enable the DLNA server**.
- Konsollen og serveren skal være på det samme netværk, og netværket skal lade multicast komme igennem, hvilket nogle Wi-Fi-opsætninger blokerer.
