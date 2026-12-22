# Risoluzione dei problemi { #troubleshooting }

## Non si avvia, o torna alla dashboard della console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Controlla che la cartella abbia tutti i file di `Silverdash360-Xbox360-<version>.zip`, come `default.xex`, `Silverdash360.dll`, i file che finiscono in `.ni.dll` e le cartelle `Fonts` e `ssl`. Se manca un file, basta copiare di nuovo tutto il contenuto dello zip sopra la cartella. Vedi [Installazione](install.md).
- La console deve eseguire homebrew.
- Se si avviava prima che aggiungessi un plugin o cambiassi lo stile della dashboard, vedi la sezione seguente. Se semplicemente non mostra nulla, vedi [Nessuna immagine](#no-picture-after-changing-the-display-mode).
- `default.log`, accanto a `default.xex`, dice fin dove è arrivata: vedi [Log](#logs).

## Non si avvia più dopo un plugin o uno stile della dashboard { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Metti un file vuoto con uno di questi nomi accanto a `default.xex`, via FTP o su un PC, e avviala di nuovo:

| File | |
|---|---|
| `plugins-off` | Si avvia senza alcun plugin |
| `shell-hub` | Si avvia con l'hub di Silverdash360, qualunque cosa dica **Stile della dashboard** |

Poi disattiva il plugin o scegli un altro stile nelle impostazioni, oppure rimuovi il plugin nel negozio, ed elimina il file. Finché non lo elimini, ogni avvio avviene senza di essi.

I nomi non hanno estensione: Windows può aggiungere `.txt` a un nuovo file, quindi attiva **Estensioni nomi file** in Esplora file per vederla.

## Si avvia due volte dopo l'aggiunta di un plugin { #it-starts-twice-after-adding-a-plugin }

I plugin e gli stili della dashboard nuovi e aggiornati vengono compilati per la console la prima volta che vengono usati. Silverdash360 dice quali, li compila tutti e si riavvia da sola. Lascia la console accesa finché non ha finito. Succede una volta per ogni versione di un plugin, e una volta per tutti dopo un aggiornamento di Silverdash360 stessa.

Per ciascuno si fanno al massimo due tentativi. Uno che non si può compilare funziona comunque, ma più lentamente.

## Nessuna immagine dopo aver cambiato la modalità dello schermo { #no-picture-after-changing-the-display-mode }

Una nuova risoluzione torna a quella precedente dopo 10 secondi, a meno che tu non confermi di vederla, quindi prima aspetta.

Una modalità che hai mantenuto viene usata a ogni avvio di Silverdash360, anche dopo aver spostato la console su un'altra TV. Se quella TV non può mostrarla, l'immagine sparisce all'avvio di Silverdash360 e torna nelle altre app. Elimina `display-mode.txt` nella sua cartella `Data` per tornare all'impostazione della console stessa. Con il [server di debug](settings.md#debug-server) attivo, `display.clear` fa lo stesso da un PC.

## Manca un gioco o un'app { #a-game-or-app-is-missing }

- Gli scaffali mostrano solo i titoli installati. BACK sullo scaffale, **Mostra**, **Tutto** mostra anche il resto.
- **Aggiorna raccolta** nelle impostazioni rilegge tutti i pacchetti.
- Gli homebrew vengono cercati nelle cartelle `Apps` e `Games` di `Hdd1` e da `Usb0` a `Usb2`, ciascuno in una cartella con dentro un `default.xex`. La cartella di un'app in `Apps` che non ce l'ha deve avere un `.xex` con il nome della cartella (`Aurora\Aurora.xex`), o un solo `.xex`.

## Manca un'estensione, un salvataggio o un video scaricato { #an-add-on-save-or-downloaded-video-is-missing }

All'avvio vengono cercati solo nuovi giochi, app e temi. Le estensioni, gli aggiornamenti e i salvataggi di un titolo vengono riletti quando apri la sua pagina; **Aggiorna raccolta** nelle impostazioni rilegge tutto, anche i video scaricati.

## Le copertine, il negozio o gli aggiornamenti non si caricano { #art-the-store-or-updates-dont-load }

- Controlla la data e l'ora della console. Le connessioni sicure vengono rifiutate quando l'orologio è sbagliato di anni, cosa che succede quando una console è rimasta senza corrente. **Imposta l'orologio da Internet** nelle impostazioni, attivo per impostazione predefinita, lo imposta quando è indietro rispetto alla tua versione di Silverdash360; un orologio sbagliato che è più avanti non viene notato, quindi impostalo nelle impostazioni della console.
- La console deve essere connessa a Internet. Xbox LIVE non serve, e può restare bloccato.

## Manca la copertina o il tema { #the-box-art-or-the-theme-is-missing }

- La copertina viene da x360db, oppure dall'Xbox Marketplace, la prima volta che un titolo viene mostrato, quindi la console ha bisogno di Internet almeno una volta. Un titolo che nessuno dei due ha riceve una copertina del suo tipo.
- Il tema in uso viene conservato, quindi compare subito all'avvio. La prima volta, o dopo averne scelto un altro, compare quando il suo pacchetto è stato trovato.
- Ogni profilo ha il suo tema, e ce l'ha anche la situazione senza accesso: vedi [Temi](settings.md#themes).

## Un video non viene riprodotto { #a-video-doesnt-play }

- **Questo video è protetto da copia**: alcuni video acquistati su Xbox LIVE sono crittografati, e solo la dashboard della console stessa può riprodurli.
- Vedi [Multimedia](media.md#formats) per i formati. Un file elencato in grigio è in un formato che Silverdash360 non può riprodurre, come RealMedia.
- La console decodifica i video senza l'aiuto del chip grafico, quindi i file 1080p con un bitrate alto possono andare a scatti. Una versione 720p del file è più fluida.

## Un server multimediale non è elencato { #a-media-server-isnt-listed }

Vedi [Server multimediali](media.md#media-servers).

## Ricominciare da capo { #starting-afresh }

Silverdash360 conserva le sue impostazioni, la raccolta che ha letto, le copertine e i suoi log nella cartella `Data` accanto al suo `default.xex`. Elimina la cartella, o un file al suo interno, per ripartire senza:

| In `Data` | |
|---|---|
| `settings.txt` | Le tue opzioni degli scaffali e le altre impostazioni |
| `library.bin` | I giochi, le app e gli altri pacchetti della console che ha letto, uguali per ogni profilo, così si avvia rapidamente |
| `Profiles` | I pacchetti propri di ogni profilo, come i suoi salvataggi e temi, un file per profilo |
| `recent.txt` | Ciò a cui hai giocato di recente da Silverdash360 |
| `Plugins` | Ciò che conserva ogni plugin, una cartella per plugin |
| `store-index.json` | L'elenco delle app del negozio, com'era all'ultimo download |
| `display-mode.txt` | Una modalità dello schermo che hai mantenuto e che le impostazioni della console stessa non possono contenere |
| `ThemeChoice` | Il tema scelto da ogni profilo, e quello per quando nessuno ha effettuato l'accesso |
| `CurrentTheme` | Il tema in uso per ogni profilo, così compare subito |
| `CustomTheme` | I temi creati nell'editor dei temi, di ogni profilo e di nessun accesso |
| `SavedThemes` | I temi salvati con **Salva con nome...**, per tutti |
| `Art` | Le copertine e i dettagli dello store che ha scaricato |
| `Screenshots` | Le schermate catturate tramite il server di debug |
| `Logs` | Ciò che ha fatto: vedi [Log](#logs) |

## Log { #logs }

- `Data\Logs\silverdash.log` è ciò che Silverdash360 ha fatto in questa esecuzione, e `silverdash.log.last` in quella precedente. Vengono scritti man mano, quindi un arresto anomalo li lascia completi fino a quel punto.
- `default.log`, accanto a `default.xex`, contiene le stesse righe e quelle del runtime stesso, da prima che Silverdash360 sia in esecuzione. È quello da guardare quando non si avvia. Quello dell'esecuzione precedente è `default.log.last`.
- Quando Silverdash360 si chiude da sola per un errore, la console mostra un messaggio con cosa è andato storto, il codice di uscita e quale log guardare: subito, o al successivo avvio di Silverdash360. Una foto del messaggio è utile per segnalare un problema. Alcuni arresti anomali non lasciano messaggi, solo il log.

## Cosa c'è nella cartella { #whats-in-the-folder }

La cartella contiene Silverdash360 e tutto ciò su cui gira. Oltre ai file dello zip può contenere:

| Nella cartella | | Si può eliminare |
|---|---|---|
| `Data` | Le tue impostazioni, la raccolta e le copertine: vedi [Ricominciare da capo](#starting-afresh) | Sì, ma ricomincia da capo |
| `bak` | La versione prima dell'ultimo aggiornamento: vedi [Tornare alla versione precedente](#going-back-to-the-version-before) | Sì |
| `last-exit.txt` | Perché l'ultima esecuzione si è chiusa da sola, per il messaggio al prossimo avvio, che lo elimina | Sì |
| `default.log.last` | Il `default.log` dell'esecuzione precedente | Sì |
| `_release` | Un aggiornamento in corso di estrazione | Sì, quando non è in corso un aggiornamento. Ogni avvio la elimina |
| `_update` | Una build inviata dagli strumenti degli sviluppatori | Sì |
| `aot` | Plugin compilati per questa console | Sì. Vengono compilati di nuovo al prossimo utilizzo |
| `Plugins`, `Shells` | Plugin e stili della dashboard | Solo per rimuoverli. Il negozio lo fa per quelli che ha installato |

Tieni il resto: i file `.dll`, compresi quelli `.ni.dll`, `Assets`, `Fonts`, `ssl` (i certificati con cui vengono verificate le connessioni sicure), e `files.txt` e `ni.txt`, gli elenchi su cui si basa un aggiornamento.

## Tornare alla versione precedente { #going-back-to-the-version-before }

Un aggiornamento mette la versione che sostituisce nella cartella `bak` accanto a `default.xex`. Per tornare a quella, via FTP da un PC o con un file manager sulla console, mentre Silverdash360 non è in esecuzione:

1. Nella cartella `Silverdash360`, elimina `default.xex` e tutti i file `.dll` accanto.
2. Copia tutto ciò che c'è in `bak` nella cartella `Silverdash360`, sostituendo i file presenti.
3. Avvia `default.xex`.

Le tue impostazioni in `Data` restano. `bak` conserva solo l'ultima versione, fino al prossimo aggiornamento. Se aggiorni copiando i file da un PC, lì finiscono solo le librerie rimaste inutilizzate, quindi copia prima la cartella fuori dalla console se pensi di voler tornare indietro.

### Alla 0.5.0, la versione Silverlight { #going-back-to-050 }

Dopo il passaggio dalla 0.5.0 o precedente, `bak` contiene la 0.5.2, l'ultima versione Silverlight, al completo: i passaggi qui sopra la avviano di nuovo. Propone la nuova versione nella sua schermata di aggiornamento, dove **Ignora questa versione** fa sì che non chieda più. Sparisce da `bak` dopo il primo aggiornamento della nuova versione stessa. Da quel momento, copia il vecchio pacchetto base con `Silverdash360-0.5.0.zip` dalle [release](https://github.com/Digiex/Silverdash360/releases) in una cartella a parte, non sopra la nuova versione.

## In xenia { #in-xenia }

L'emulatore xenia esegue Silverdash360 per darle un'occhiata, ma non tutto funziona: nessuno ha effettuato l'accesso, il negozio non ha unità su cui installare, la tastiera della console non si apre e la pagina Schermo in **Impostazioni di sistema** può interrompere l'esecuzione.

## Se il problema resta { #still-stuck }

Se niente di tutto questo aiuta, [segnala il problema](issues.md#reporting-a-problem) su GitHub; `Logs\silverdash.log.last` dell'esecuzione andata male è utile.
