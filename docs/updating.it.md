# Aggiornamento

Silverdash360 cerca una nuova versione su GitHub pochi secondi dopo l'avvio, appena lasci stare il controller per un momento. La console deve essere connessa a Internet; Xbox LIVE non serve.

Quando c'è una nuova versione, mostra le novità e chiede:

| Scelta | |
|---|---|
| **Aggiorna ora** | Scarica la nuova versione, la installa e la avvia. Ci vogliono pochi secondi. |
| **Più tardi** (o B) | Lo chiede di nuovo al prossimo avvio di Silverdash360. |
| **Ignora questa versione** | Non chiede più di questa versione. Una più recente viene proposta come al solito. |

**Cerca aggiornamenti** nelle impostazioni controlla in qualsiasi momento, e propone anche una versione che hai ignorato.

## Come si installa un aggiornamento

Prima di cambiare qualsiasi cosa, l'aggiornamento viene confrontato con la release su GitHub: la dimensione e lo SHA-256 devono corrispondere. Poi Silverdash360 mette ogni nuovo file accanto a quello che sostituisce, li scambia e si riavvia. L'immagine nativa della release, `Silverdash360.ni.dll` (il codice di Silverdash360 compilato con [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), che è molto più veloce), viene installata solo se la console ha il runtime per cui è stata compilata, quello del pacchetto base; altrimenti Silverdash360 la tralascia e funziona senza, più lentamente. Se un passaggio non riesce, i vecchi file vengono rimessi al loro posto e tutto continua come prima. Le tue impostazioni e la tua raccolta nella cartella `Data` restano come sono.

## Aggiornare a mano

Senza la console collegata a internet, o per tenere aggiornata una copia di Silverdash360 su un PC, aggiorna il pacchetto base su un PC e copialo sulla console. Non tutte le release hanno un nuovo pacchetto base, quindi anche un pacchetto base appena scaricato va aggiornato.

Automaticamente, con gli script del pacchetto base: accanto alla sua cartella `Silverdash360` ci sono `install_updates.cmd` e `install_updates.command`, che scaricano l'ultima release da GitHub, la verificano e mettono i suoi file nella cartella.

- **Windows 10 o successivo**: fai doppio clic su `install_updates.cmd`.
- **macOS 12 o successivo**: fai doppio clic su `install_updates.command`. Se macOS dice che non può verificare la presenza di malware, fai clic destro sul file, scegli **Apri**, poi di nuovo **Apri**; oppure esegui `bash install_updates.command` nel Terminale.

Oppure a mano:

1. Scarica lo zip dell'[ultima release](https://github.com/Digiex/Silverdash360/releases/latest) su GitHub, ad esempio `Silverdash360-0.5.0.zip`.
2. Estrai tutto il suo contenuto nella cartella `Silverdash360`, sostituendo i file presenti. `LICENSE.md`, `INSTALL.txt` e `NativeImage.txt` si possono tralasciare.

Poi copia la cartella `Silverdash360` sulla console sopra quella vecchia, sostituendone i file. Le tue impostazioni e la tua libreria nella sua cartella `Data` restano come sono. I file del runtime sono gli stessi in ogni pacchetto base, quindi un pacchetto base più vecchio aggiornato così vale quanto uno nuovo.

Se hai installato Silverdash360 su un runtime creato da te invece che sul pacchetto base, e non è lo stesso indicato in `NativeImage.txt`, tralascia `Silverdash360.ni.dll`: con quel file Silverdash360 non si avvia su un altro runtime. Gli script lo tralasciano da soli.

La versione 0.1.0 non cerca aggiornamenti, quindi l'aggiornamento da questa alla 0.1.1 o successiva si fa una volta a mano.

## Quale versione hai

**Versione** nelle impostazioni la mostra, ad esempio `0.1.1, build 50 (commit 80c3ccc)`.
