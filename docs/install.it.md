# Installazione { #installing }

Silverdash360 è un solo download da [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): una cartella con tutto ciò che le serve, da copiare sulla console.

## Cosa ti serve { #what-you-need }

- **Una Xbox 360 che esegue homebrew** (RGH o JTAG). Silverdash360 non è firmata per una console retail, quindi su una console retail non si avvia.
- **Un modo per copiare file sulla console**, come un client FTP o un'unità USB.

## 1. Scaricarla { #1-download-it }

Dall'[ultima release](https://github.com/Digiex/Silverdash360/releases/latest), scarica **`Silverdash360-Xbox360-<version>.zip`**, ad esempio `Silverdash360-Xbox360-1.0.0.zip`, ed estrailo in una nuova cartella chiamata `Silverdash360`.

!!! note "Quale file?"
    Una release ha diversi zip. Per una nuova installazione sulla console, o per aggiornarla a mano, ti serve solo `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` è per le console che eseguono ancora Silverdash360 0.5.0 o precedente: il loro programma di aggiornamento lo prende da solo e passa alla nuova versione (vedi [Aggiornamento](updating.md#from-050-or-older)). Non installarlo a mano.
    - `Silverdash360-<version>.zip` contiene gli stessi file, per gli script `install_updates` del vecchio pacchetto base. Non ti serve.
    - `Silverdash360-Windows-<version>.zip` è Silverdash360 per PC: vedi [Su un PC](pc.md).

    Il pacchetto base da Digiex non serve più: lo zip contiene tutto, con la sua licenza in `LICENSE.md` e quelle del software al suo interno in `THIRD-PARTY-NOTICES.md` e nella cartella `licenses`.

## 2. Copiarla sulla console { #2-copy-it-to-the-console }

Copia la cartella `Silverdash360` sul disco rigido della console, ad esempio in `Hdd1:\Apps\Silverdash360`, via FTP o da un'unità USB.

## 3. Avviarla { #3-start-it }

Avvia `default.xex` in quella cartella con il tuo file manager o launcher. Al primo avvio ti accoglie con alcune impostazioni di base, come avviare il server FTP insieme a Silverdash360 (vedi [Schermata di benvenuto](settings.md#welcome-screen)), e legge tutti i pacchetti della console, il che richiede un minuto o due con una collezione grande; giochi e app compaiono man mano, e gli avvii successivi sono rapidi.

Silverdash360 conserva le sue impostazioni, la raccolta che ha letto e le copertine che ha scaricato in una cartella `Data` accanto a `default.xex`. Se elimini `Data`, ricomincia da zero.

## Poi { #next }

- Le nuove versioni si installano da sole quando lo decidi tu: vedi [Aggiornamento](updating.md).
- Per orientarti, vedi [Muoversi](getting-around.md).
- Se qualcosa non va, vedi [Risoluzione dei problemi](troubleshooting.md).
- Per compilare Silverdash360 da solo, vedi [Sviluppo](development.md).
