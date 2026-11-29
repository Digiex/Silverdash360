# Risoluzione dei problemi { #troubleshooting }

## Non si avvia, o torna alla dashboard della console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Controlla che la cartella abbia tutto ciò che c'è nel pacchetto base (`default.xex`, `xcoreclr.dll`, `agcore.dll` e il resto) e, sopra, i file dell'aggiornamento (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Vedi [Installazione](install.md).
- Un runtime creato da te deve venire da Plex v0.0.0.7: vedi [Il runtime](development.md#the-runtime).
- La console deve eseguire homebrew.

## Manca un gioco o un'app { #a-game-or-app-is-missing }

- Gli scaffali mostrano solo i titoli installati. BACK sullo scaffale, **Mostra**, **Tutto** mostra anche il resto.
- **Aggiorna raccolta** nelle impostazioni rilegge tutti i pacchetti.
- Gli homebrew vengono cercati nelle cartelle `Apps` e `Games` di `Hdd1` e da `Usb0` a `Usb2`, ciascuno in una cartella con dentro un `default.xex`. La cartella di un'app in `Apps` che non ce l'ha deve avere un `.xex` con il nome della cartella (`Aurora\Aurora.xex`), o un solo `.xex`.

## Manca un'estensione, un salvataggio o un video scaricato { #an-add-on-save-or-downloaded-video-is-missing }

All'avvio vengono cercati solo nuovi giochi, app e temi. Le estensioni, gli aggiornamenti e i salvataggi di un titolo vengono riletti quando apri la sua pagina; **Aggiorna raccolta** nelle impostazioni rilegge tutto, anche i video scaricati.

## Manca la copertina o il tema { #the-box-art-or-the-theme-is-missing }

- La copertina viene da x360db, oppure dall'Xbox Marketplace, la prima volta che un titolo viene mostrato, quindi la console ha bisogno di Internet almeno una volta. Un titolo che nessuno dei due ha riceve una copertina del suo tipo.
- Il tema in uso viene conservato, quindi compare subito all'avvio. La prima volta, o dopo averne scelto un altro, compare quando il suo pacchetto è stato trovato.
- Ogni profilo ha il suo tema, e ce l'ha anche la situazione senza accesso: vedi [Temi](settings.md#themes).

## Un video non viene riprodotto { #a-video-doesnt-play }

Vedi [Multimedia](media.md#formats) per i formati che la console riproduce. I file MKV e AVI sono elencati ma non si possono riprodurre.

## Un server multimediale non è elencato { #a-media-server-isnt-listed }

Vedi [Server multimediali](media.md#media-servers).

## Ricominciare da capo { #starting-afresh }

Silverdash360 conserva le sue impostazioni, la raccolta che ha letto, le copertine e i suoi log nella cartella `Data` accanto al suo `default.xex`. Elimina la cartella, o un file al suo interno, per ripartire senza:

| In `Data` | |
|---|---|
| `settings.txt` | Le tue opzioni degli scaffali e le altre impostazioni |
| `library.bin` | I giochi, le app e gli altri pacchetti della console che ha letto, uguali per ogni profilo, così si avvia rapidamente |
| `Profiles` | I pacchetti propri di ogni profilo, come i suoi salvataggi e temi, un file per profilo |
| `ThemeChoice` | Il tema scelto da ogni profilo, e quello per quando nessuno ha effettuato l'accesso |
| `CurrentTheme` | Il tema in uso per ogni profilo, così compare subito |
| `CustomTheme` | I temi creati nell'editor dei temi, di ogni profilo e di nessun accesso |
| `SavedThemes` | I temi salvati con **Salva con nome...**, per tutti |
| `Art` | Le copertine e i dettagli dello store che ha scaricato |
| `Logs` | Ciò che ha fatto: `silverdash.log` per questa esecuzione, `silverdash.log.last` per quella precedente |

Se niente di tutto questo aiuta, [segnala il problema](issues.md#reporting-a-problem) su GitHub; `Logs\silverdash.log.last` dell'esecuzione andata male è utile.
