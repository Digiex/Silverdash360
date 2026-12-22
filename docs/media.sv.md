# Media { #media }

Avsnittet **media** listar var din musik, dina videor och bilder finns:

![Media](images/media.webp)


- **Enheterna**: hårddisken, USB-enheter och en dataskiva.
- **Mediaservrar** i ditt nätverk som delar via DLNA, till exempel Windows Media Player, Plex och Kodi. De letas efter när du stannar på avsnittet media.
- **Nedladdade videor**: filmerna, TV-programmen och trailrarna du laddade ned från Xbox LIVE, med sina bilder. En video som laddats ned sedan senaste **Uppdatera biblioteket** i inställningarna visas efter nästa.
- **Spela skiva**, med en DVD-film eller ett spel i enheten.

En källa öppnas som mappar. LB och RB filtrerar dem: allt, musik, videor eller bilder.

## Uppspelning { #playing }

A på en låt eller en video spelar upp den, och sedan resten av samma sort i mappen. Medan den spelas upp:

| Knapp | |
|---|---|
| A | Spelar upp och pausar |
| LB och RB | 10 sekunder bakåt och framåt |
| X och Y | Föregående och nästa i mappen |
| Vänster och höger, vänster spak, eller LT och RT | Flyttar längs fältet, snabbare ju längre du för spaken eller trycker in; uppspelningen fortsätter därifrån när du släpper |
| Ned, sedan vänster och höger | Går till knapparna under fältet; A trycker på en, upp går tillbaka till fältet |
| Höger spak, intryckt | Visar och döljer detaljerna: format, bithastigheter och bildfrekvenser |
| B | Går tillbaka |

Kontrollerna visas när du trycker på en knapp och försvinner efter fyra sekunder av videon. Medan en video spelas upp är konsolens skärmsläckare av. En video pausas medan guiden är öppen och fortsätter när du stänger den; musik fortsätter att spelas.

**En fjärrkontroll** fungerar också, Xbox egen eller en för Windows Media Center: dess knappar för att spela upp, pausa, stoppa, hoppa och spola framåt och bakåt gör det de säger i spelaren och för ett bildspel. På andra ställen i Silverdash360 öppnar uppspelningsknappen det som är valt, hoppknapparna går till nästa eller föregående avsnitt, och spolknapparna flyttar en skärm längs en hylla: se [Kontroller](getting-around.md#controls).

### Ljudspår och undertexter { #audio-tracks-and-subtitles }

När en video har mer än ett ljudspår, eller har undertexter, finns knappar för dem efter de andra under fältet. A på en listar spåren. Silverdash360 kommer ihåg språket du väljer och använder det för följande videor som har det; tills du väljer ett är ljudet på konsolens språk när det finns, och undertexter visas bara för det som är märkt som tvingat.

Undertexter kan finnas i filen (SRT, ASS, SSA, WebVTT och MP4-text), eller i en egen fil bredvid videon med samma namn, till exempel `Film.srt` eller `Film.en.srt` för `Film.mkv`. De visas som vanlig text. Undertexter som är bilder, som på dvd- och Blu-ray-skivor, visas inte.

Bilder bläddras åt vänster och höger, och A startar ett bildspel.

## Format { #formats }

- **Video**: filer i MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV och OGV, med H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 och annan vanlig video i.
- **Musik**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 och DTS.
- **Bilder**: JPEG och PNG.

Inget behöver installeras på konsolen för dem. RealMedia-filer listas nedtonade och spelas inte upp.

720p spelas upp bra, även HEVC; 1080p beror på filen, och en med hög bithastighet kan tappa bildrutor eller hacka. Windows Media-formaten har hittills testats lite på en konsol.

## Mediaservrar { #media-servers }

En mediaservers filer spelas upp direkt från servern. När servern erbjuder en fil i mer än en form tar Silverdash360 den första som konsolen hinner med. En server som slutar svara i 15 sekunder ges upp, och en som bryter anslutningen tillfrågas igen. Om din inte finns i listan:

- Kontrollera att dess DLNA-delning är på. I Plex är det **Settings, DLNA, Enable the DLNA server**.
- Konsolen och servern måste vara i samma nätverk, och nätverket måste släppa igenom multicast, vilket vissa Wi-Fi-konfigurationer blockerar.
