# Installazione

Silverdash360 è composta da due parti: un pacchetto base con tutto ciò che serve per eseguirla, dal [thread di Silverdash360 su Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), e i file dell'ultimo aggiornamento da [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), che vanno sopra.

## Cosa ti serve

- **Una Xbox 360 che esegue homebrew** (RGH o JTAG). Silverdash360 non è firmata per una console retail, quindi su una console retail non si avvia.
- **Un modo per copiare file sulla console**, come un client FTP o un'unità USB.

## 1. Scaricare il pacchetto base

Scarica il pacchetto base, ad esempio `Silverdash360-0.1.2-console.zip`, dal primo post del [thread di Silverdash360 su Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), ed estrailo. Contiene una cartella `Silverdash360` con tutto ciò che serve a Silverdash360.

## 2. Aggiungere l'ultimo aggiornamento

Il pacchetto base non viene aggiornato a ogni versione, quindi aggiungi i file della più recente. Accanto alla sua cartella `Silverdash360` ci sono due script che lo fanno: scaricano l'ultima release da GitHub, la verificano e mettono i suoi file nella cartella:

- **Windows 10 o successivo**: fai doppio clic su `install_updates.cmd`.
- **macOS 12 o successivo**: fai doppio clic su `install_updates.command`. Se macOS dice che non può verificare la presenza di malware, fai clic destro sul file, scegli **Apri**, poi di nuovo **Apri**; oppure esegui `bash install_updates.command` nel Terminale.

Come l'aggiornamento sulla console stessa, tralasciano le immagini native quando il runtime del pacchetto non è quello per cui sono state create. Eseguine di nuovo uno ogni volta che esce una release più recente, prima di copiare la cartella sulla console.

Oppure a mano:

1. Scarica lo zip dell'[ultima release](https://github.com/Digiex/Silverdash360/releases/latest) su GitHub, ad esempio `Silverdash360-0.1.2.zip`.
2. Estrai tutto il suo contenuto nella cartella `Silverdash360` del pacchetto base, sostituendo i file presenti. `LICENSE.md`, `INSTALL.txt` e `NativeImage.txt` si possono tralasciare.

Se l'ultima release ha la stessa versione del pacchetto base, non c'è nulla da aggiungere.

## 3. Copiarla sulla console

Copia la cartella `Silverdash360` sul disco rigido della console, ad esempio in `Hdd1:\Apps\Silverdash360`, via FTP o da un'unità USB.

## 4. Avviarla

Avvia `default.xex` in quella cartella con il tuo file manager o launcher. Al primo avvio ti accoglie con alcune impostazioni di base, come avviare il server FTP insieme a Silverdash360 (vedi [Schermata di benvenuto](settings.md#welcome-screen)), e legge tutti i pacchetti della console, il che richiede un minuto o due con una collezione grande; giochi e app compaiono man mano, e gli avvii successivi sono rapidi.

Silverdash360 conserva le sue impostazioni, la raccolta che ha letto e le copertine che ha scaricato in una cartella `Data` accanto a `default.xex`. Se elimini `Data`, ricomincia da zero.

## Poi

- Le nuove versioni si installano da sole quando lo decidi tu: vedi [Aggiornamento](updating.md).
- Per orientarti, vedi [Muoversi](getting-around.md).
- Per compilare Silverdash360 da solo, o creare il pacchetto base dall'app su cui viene eseguita, vedi [Sviluppo](development.md).
