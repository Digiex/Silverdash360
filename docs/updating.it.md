# Aggiornamento { #updating }

Silverdash360 cerca una nuova versione su GitHub pochi secondi dopo l'avvio, appena lasci stare il controller per un momento. La console deve essere connessa a Internet; Xbox LIVE non serve.

Quando c'è una nuova versione, mostra le novità e chiede:

| Scelta | |
|---|---|
| **Aggiorna ora** | Scarica la nuova versione, la installa e la avvia. |
| **Più tardi** (o B) | Lo chiede di nuovo al prossimo avvio di Silverdash360. |
| **Ignora questa versione** | Non chiede più di questa versione. Una più recente viene proposta come al solito. |

**Cerca aggiornamenti** nelle impostazioni controlla in qualsiasi momento, e propone anche una versione che hai ignorato.

## Come si installa un aggiornamento { #how-an-update-installs }

Silverdash360 scarica il file `Silverdash360-Xbox360-<version>.zip` della release e, prima di cambiare qualsiasi cosa, lo confronta con la release su GitHub: la dimensione e lo SHA-256 devono corrispondere. Poi mette ogni nuovo file accanto a quello che sostituisce, li scambia e si riavvia. Lo zip è Silverdash360 al completo, compresi il runtime su cui gira e il suo codice compilato, quindi tutte le parti vengono sostituite insieme. Se un passaggio non riesce, i vecchi file vengono rimessi al loro posto e tutto continua come prima. Le tue impostazioni e la tua raccolta nella cartella `Data` restano come sono.

I file che sostituisce, e le librerie che la nuova versione non usa più, finiscono in una cartella `bak` accanto a `default.xex`. Contiene la versione che avevi fino al prossimo aggiornamento, quindi puoi [tornare a quella](troubleshooting.md#going-back-to-the-version-before). Puoi eliminarla.

## Dalla 0.5.0 o precedente { #from-050-or-older }

Le versioni fino alla 0.5.0 girano su Silverlight. Il loro programma di aggiornamento non può installare direttamente la nuova versione, quindi servono due passaggi, entrambi automatici:

1. La vecchia versione propone l'aggiornamento come al solito. **Aggiorna ora** installa `AutoUpdate.zip` dalla release, un'ultima versione Silverlight (0.5.2) il cui unico compito è passare a quella nuova, e la avvia.
2. Pochi secondi dopo la comparsa dell'hub, la 0.5.2 scarica `Silverdash360-Xbox360-<version>.zip`, lo installa senza chiedere e avvia la nuova versione. Ci vogliono un minuto o due, di più da un'unità USB.

Se hai già la 0.5.1, questa non riesce a scaricare la nuova versione: [aggiorna a mano](#updating-by-hand). Le tue impostazioni restano.

Non toccare la console finché non si avvia la nuova versione. Se qualcosa va storto, ad esempio se cade la rete, la 0.5.2 lo dice e continua a funzionare. Al prossimo avvio mostra la schermata di aggiornamento, e lì **Aggiorna ora** ci riprova. Se durante il passaggio Silverdash360 si chiude invece di riavviarsi, avviala tu: riprende da dove era rimasta.

Se lo schermo resta nero o bloccato per più di due minuti quando una versione avvia la successiva, spegni e riaccendi la console; il passaggio prosegue da solo. È stato visto su console che avviano Silverdash360 con DashLaunch e caricano un plugin stealth (Proto).

Le tue impostazioni, la tua raccolta e i tuoi temi vengono mantenuti. La vecchia versione, compreso il suo runtime, è nella cartella `bak`. La schermata di benvenuto compare ancora una volta, con le impostazioni nuove.

## Aggiornare a mano { #updating-by-hand }

Senza la console collegata a Internet, aggiorna da un PC e copia i file sulla console:

1. Scarica `Silverdash360-Xbox360-<version>.zip` dall'[ultima release](https://github.com/Digiex/Silverdash360/releases/latest) su GitHub.
2. Estrailo e copia i suoi file sopra la cartella `Silverdash360` della console, sostituendo i file presenti.

Le tue impostazioni e la tua raccolta nella sua cartella `Data` restano come sono. Funziona da qualsiasi versione precedente, comprese quelle Silverlight.

Funzionano ancora anche `install_updates.cmd` e `install_updates.command` del vecchio pacchetto base: prendono il file `Silverdash360-<version>.zip` della release, che contiene gli stessi file.

## Quale versione hai { #which-version-you-have }

**Versione** nelle impostazioni la mostra, ad esempio `1.0.0, build 120 (commit 7e1b3a3)`.
