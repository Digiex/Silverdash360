# Multimedia { #media }

La sezione **multimedia** elenca dove si trovano la tua musica, i tuoi video e le tue immagini:

![Multimedia](images/media.webp)


- **Le unità**: il disco rigido, le unità USB e un disco di dati.
- **I server multimediali** della tua rete che condividono via DLNA, come Windows Media Player, Plex e Kodi. Vengono cercati quando resti sulla sezione multimedia.
- **Video scaricati**: i film, le serie TV e i trailer che hai scaricato da Xbox LIVE, con le loro immagini. Un video scaricato dopo l'ultimo **Aggiorna raccolta** nelle impostazioni compare dopo il successivo.
- **Riproduci disco**, con un film in DVD o un gioco nell'unità.

Una sorgente si apre come cartelle. LB e RB le filtrano: tutto, musica, video o immagini.

## Riproduzione { #playing }

A su un brano o un video lo riproduce, e poi il resto dei file dello stesso tipo nella cartella. Durante la riproduzione:

| Pulsante | |
|---|---|
| A | Riproduce e mette in pausa |
| LB e RB | 10 secondi indietro e avanti |
| X e Y | Il precedente e il successivo nella cartella |
| Sinistra e destra, la levetta sinistra, o LT e RT | Si sposta lungo la barra, più in fretta quanto più spingi o premi; la riproduzione riparte da lì quando rilasci |
| Giù, poi sinistra e destra | Passa ai pulsanti sotto la barra; A ne preme uno, su torna alla barra |
| Levetta destra, premuta | Mostra e nasconde i dettagli: formati, bitrate e frequenze dei fotogrammi |
| B | Torna indietro |

I comandi compaiono quando premi un pulsante e spariscono dopo quattro secondi di video. Mentre un video è in riproduzione, lo screen saver della console non si attiva. Un video va in pausa mentre la Guida è aperta e riprende quando la chiudi; la musica continua.

**Un telecomando** funziona anch'esso, quello Xbox o uno per Windows Media Center: i suoi pulsanti di riproduzione, pausa, arresto, salto, avanti veloce e riavvolgimento fanno ciò che indicano nel lettore e in una presentazione. Altrove in Silverdash360, il pulsante di riproduzione apre ciò che è selezionato, quelli di salto passano alla sezione successiva o precedente, e avanti veloce e riavvolgimento spostano di una schermata lungo uno scaffale: vedi [Comandi](getting-around.md#controls).

### Tracce audio e sottotitoli { #audio-tracks-and-subtitles }

Quando un video ha più di una traccia audio, o ha i sottotitoli, i pulsanti relativi si trovano dopo gli altri sotto la barra. A su uno elenca le tracce. Silverdash360 ricorda la lingua che scegli e la usa per i video successivi che ce l'hanno; finché non ne scegli una, l'audio è nella lingua della console quando c'è, e compaiono solo i sottotitoli contrassegnati come forzati.

I sottotitoli possono essere nel file (SRT, ASS, SSA, WebVTT e testo MP4), o in un file a sé accanto al video con lo stesso nome, come `Film.srt` o `Film.en.srt` per `Film.mkv`. Compaiono come testo semplice. I sottotitoli che sono immagini, come nei DVD e nei Blu-ray, non vengono mostrati.

Le immagini scorrono a sinistra e a destra, e A avvia una presentazione.

## Formati { #formats }

- **Video**: file MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV e OGV, con video H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 e altri comuni.
- **Musica**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 e DTS.
- **Immagini**: JPEG e PNG.

Per questi non serve installare nulla sulla console. I file RealMedia sono elencati in grigio, e non vengono riprodotti.

Il 720p si riproduce bene, HEVC compreso; il 1080p dipende dal file, e uno con un bitrate alto può perdere fotogrammi o andare a scatti. I formati Windows Media finora sono stati provati poco su una console.

## Server multimediali { #media-servers }

I file di un server multimediale vengono riprodotti direttamente dal server. Quando il server offre un file in più di una forma, Silverdash360 prende la prima a cui la console riesce a stare dietro. Se un server smette di rispondere per 15 secondi, Silverdash360 rinuncia, e se interrompe la connessione, la richiesta viene ripetuta. Se il tuo non è elencato:

- Controlla che la condivisione DLNA sia attiva. In Plex è **Settings, DLNA, Enable the DLNA server**.
- La console e il server devono essere sulla stessa rete, e la rete deve lasciar passare il multicast, che alcune configurazioni Wi-Fi bloccano.
