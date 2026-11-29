# Giochi e app { #games-and-apps }

Le sezioni **giochi** e **app** sono scaffali di tutto ciò che è installato sul disco rigido e sulle unità USB della console. Ogni titolo ha la sua copertina da [x360db](https://github.com/xenia-manager/x360db), un archivio delle immagini dell'Xbox Marketplace, oppure dall'Xbox Marketplace stesso, da cui la prende la dashboard della console, o l'immagine del pacchetto stesso.

**Xbox Dashboard** è sempre tra le app: avvia la dashboard della console dalla sua memoria flash. Avvia quella dashboard anche dove Silverdash360 è impostata come dashboard predefinita, come con DashLaunch, cosa che uscire verso la dashboard predefinita non farebbe.

| | |
|---|---|
| ![Giochi come copertine](images/games-covers.webp) | ![Giochi come elenco](images/games-list.webp) |
| ![App come copertine](images/apps-covers.webp) | ![App come elenco](images/apps-list.webp) |

## Cosa viene elencato { #whats-listed }

- **Giochi Xbox 360**: dischi installati, Games on Demand e Arcade, giochi Indie e XNA e demo.
- **Giochi della prima Xbox**, ognuno come titolo a sé: quelli installati, e quelli tenuti come cartella con un `default.xbe` in `Games` o in una [cartella di ricerca](settings.md#scan-folders), come `Games\OG\Halo`. Un gioco in cartella prende il nome dal suo `default.xbe`, e si avvia nell'emulatore della prima Xbox della console stessa, come Xbox Dashboard avvia un disco: serve l'emulatore installato, ed esegue i giochi che l'emulatore supporta.
- **App**, come le app multimediali, distinte dai giochi dal loro ID del titolo.
- **Homebrew**: un `default.xex` in ogni cartella delle cartelle `Apps` e `Games` di un'unità (`Hdd1`, da `Usb0` a `Usb2`), e i file `.xex` direttamente in `Apps`. Una cartella di `Apps` senza `default.xex` si avvia dal `.xex` con il nome della cartella, come `Aurora\Aurora.xex`, oppure dal suo unico `.xex`; una che ne ha diversi e nessuno con il suo nome non viene elencata. Ognuno prende il nome dalla sua cartella, a meno che un pacchetto o il tuo profilo non gli dia un nome, o che tu non glielo dia con [immagini tue](#your-own-art-and-details).
- **Cartelle che hai scelto di cercare** in [Cartelle di ricerca](settings.md#scan-folders), come `Games\360`, esaminate come `Games` e `Apps`.
- **Eseguibili che hai aggiunto** nell'[esplora file](settings.md#file-browser) con Y, ovunque si trovino, sullo scaffale che hai scelto: **Giochi** o **App**. Uno che si trova già in `Apps` o `Games` passa allo scaffale che hai scelto. Un `default.xex` prende il nome dalla sua cartella, un altro `.xex` dal proprio, ed entrambi possono avere accanto [immagini tue](#your-own-art-and-details).
- **Le scorciatoie QuickBoot** compaiono come l'app o il gioco che avviano; una scorciatoia e la cartella che avvia sono elencate una volta sola.
- **I titoli senza niente da avviare**, come un gioco di cui restano solo salvataggi o estensioni, sono nascosti finché non li mostri con le opzioni dello scaffale.

Silverdash360 conserva ciò che ha letto, quindi si avvia rapidamente. All'avvio mostra la raccolta salvata e cerca solo ciò che avvia giochi e app, e i temi, man mano che vanno e vengono; i estensioni, gli aggiornamenti e i salvataggi di un titolo vengono elencati di nuovo quando apri la sua pagina. **Aggiorna raccolta** nelle impostazioni rilegge tutto.

Le copertine e i dettagli dello store vengono scaricati in background e conservati nella cartella `Data\Art`, quindi in seguito ci sono anche senza Internet. La copertina, lo sfondo, il banner e il riquadro vengono prima da x360db, a meno che non siano già conservati dal Marketplace, e la copertina di un gioco della prima Xbox che x360db non ha da [xdb](https://github.com/xemu-project/xdb). I dettagli dello store, cioè la descrizione, il genere, lo sviluppatore, l'editore e la data di uscita, vengono anch'essi da x360db, o dal Marketplace per un titolo che x360db non ha; le schermate vengono dal Marketplace. Un titolo che nessuno dei due conosce riceve una copertina del suo tipo con la sua icona o le sue iniziali.

## Immagini e dettagli tuoi { #your-own-art-and-details }

Un gioco o un'app tenuti come cartella, un `default.xex` (o il `.xex` di un'app, come `Aurora.xex`) in una cartella di `Apps` o `Games`, possono avere immagini, un nome e una descrizione tuoi. Crea una cartella chiamata `Silverdash360Art` accanto al suo `.xex`, organizzata come la cartella di un titolo in [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| File | Cos'è | Dimensioni |
|---|---|---|
| `artwork\boxart.jpg` | Il fronte della confezione nella pagina del titolo | 219 per 300 (o quella forma) |
| `artwork\background.jpg` | Lo sfondo dietro la pagina del titolo | 1280 per 720 |
| `artwork\icon.png` | Il riquadro sugli scaffali | 64 per 64 o più grande, quadrato |
| `info.json` | Il nome, la descrizione, l'editore, lo sviluppatore, il genere e la data di uscita | |

Ogni file è facoltativo, e le immagini possono stare direttamente in `Silverdash360Art` invece che in `artwork`. Le immagini sono JPEG o PNG, fino a 8 MB ciascuna. La cartella di un titolo da x360db si può copiare così com'è: il suo `info.json` e la sua cartella `artwork` sono ciò che Silverdash360 legge.

`info.json` è quello di x360db: serve solo `title`, e tutto il resto si può omettere.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Ciò che c'è in `Silverdash360Art` ha la precedenza su tutto ciò che viene scaricato e sul nome e sulla descrizione forniti dai file del gioco. Silverdash360 si limita a leggere la cartella, e il gioco non ci guarda mai, quindi non interferisce con i file del gioco stesso. Un nuovo nome compare quando la raccolta viene riletta, al prossimo avvio o con **Aggiorna raccolta**; le immagini compaiono la prossima volta che il titolo viene mostrato.

## Copertine ed elenchi { #covers-and-lists }

Y passa uno scaffale tra le copertine, due righe che scorrono di lato, e un elenco con dimensioni e progressi negli obiettivi. LT e RT si spostano di una schermata alla volta.

Uno scaffale ordinato per nome e abbastanza lungo ha un riquadro con la lettera all'inizio dei titoli di ogni lettera. A su una lettera mostra solo le lettere, per saltare lungo lo scaffale; A di nuovo su una lettera mostra tutto, con quella lettera dove si trovava.

## Le opzioni dello scaffale { #the-shelfs-options }

BACK su uno scaffale ne apre le opzioni. A cambia un'impostazione, X la riporta indietro di un passo e B termina; lo scaffale si adegua subito e le conserva:

| Opzione | |
|---|---|
| **Mostra** | Titoli installati (predefinito), un tipo (Giochi Xbox 360, Arcade, Indipendenti e XNA, Demo, Xbox Original, Homebrew), i titoli non installati, o tutto |
| **Memorizzato su** | Un'unità, o tutte |
| **Ordina per** | Nome, dimensioni o ultimo gioco |
| **Vista** | Copertine o elenco |
| **Pulsante A** | Se A avvia un titolo o ne mostra i dettagli; START fa l'altra cosa |

## I dettagli di un titolo { #a-titles-details }

La pagina di un titolo ha il suo sfondo, la descrizione dello store, lo sviluppatore, il genere e la data di uscita, e due elenchi tra cui LB e RB si alternano: **obiettivi**, i tuoi progressi, quando hai effettuato l'accesso e ci hai giocato, e **contenuti**, ciò che è memorizzato per il titolo (il gioco, gli aggiornamenti del titolo, i estensioni, i salvataggi) con le dimensioni. **Gioca** lo avvia, con **Gioca dal disco** quando il suo disco è nell'unità e un **Gioca disco** per ogni disco di un gioco che ne ha diversi, e un **Gioca versione** per ogni versione precedente di un gioco conservata accanto alla più recente, come può succedere con i giochi arcade; **Obiettivi** e **Contenuto memorizzato** portano agli elenchi. Un titolo senza obiettivi, come un gioco della prima Xbox o un'app, non ha l'elenco degli obiettivi.

**Rinomina** dà al titolo un nome tuo con la tastiera della console, che da quel momento gli scaffali, la ricerca e la sua pagina mostrano, al posto di qualsiasi altro. **Usa il suo nome** rimette il nome che aveva. I nomi sono conservati in `Data\names.txt`.

| | |
|---|---|
| ![Obiettivi](images/title-details.webp) | ![Contenuto memorizzato](images/title-content.webp) |

## Dischi { #discs }

Un disco nell'unità viene per primo in riprendi a giocare, con un piccolo disco sulla copertina. Un disco di gioco si avvia; un disco di file si apre in multimedia; un film in DVD, un CD audio o un disco della prima Xbox viene riprodotto dal lettore della console stessa. Per un gioco con più dischi, la sua pagina ha un **Gioca disco** per ognuno. Y in inizio apre e chiude il vano disco.
