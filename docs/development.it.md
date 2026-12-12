# Sviluppo { #development }

Silverdash360 è in C# e XAML per la piattaforma Silverlight di Xbox 360, compilata con l'SDK [Silverlight360](https://github.com/Digiex/Silverlight360).

## Compilazione { #building }

Ti serve ciò che serve a Silverlight360 (vedi la sua [guida introduttiva](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), compreso un profilo del runtime (vedi [Il runtime](#the-runtime)). Prima di tutto, una volta dopo aver clonato, in PowerShell:

```powershell
.\tools\Configure.ps1
```

Trova Silverlight360: `-Sdk <folder>`, la variabile d'ambiente `SILVERLIGHT360`, l'ultima configurazione, o un clone di `Silverlight360` accanto a questo repository; se non c'è nessuno di questi, propone di clonarlo lì (`-CloneSdk` senza chiedere). Poi esegue il `tools\Configure.ps1` di Silverlight360 stesso, che controlla MSBuild, l'SDK di Silverlight 3 e il profilo del runtime, scarica XboxNGen e trova xenia-edge (o propone di scaricarlo); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` e `-NonInteractive` vengono passati a quello. Poi scarica la release di [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), che serve al pacchetto per HTTPS, la verifica con il suo SHA-256 e la estrae in `lib\Silverlight360.Https` (git la ignora). Infine controlla ciò che serve agli altri strumenti di questo repository, tutto facoltativo, perché per compilare non serve niente di questo: Python 3.7 o successivo per `tools\deploy.py`, `tools\screenshot.py` e i test, la GitHub CLI per `tools\Release.ps1` e MkDocs per la documentazione. Ciò che ha trovato va in `config.json` (git lo ignora), così gli altri strumenti non hanno bisogno di `-Sdk`; `.\tools\Configure.ps1 -Show` lo stampa. Eseguilo di nuovo dopo aver installato qualcosa che segnala come mancante, o per aggiornare XboxNGen.

Poi:

```powershell
.\tools\Build.ps1 -Debug
```

Ogni build è di uno di due tipi:

- `-Debug` si avvia con il server di debug attivo (vedi sotto) e finisce in `src\Silverdash360\bin\Debug\xbox\`. La usano `tools\deploy.py`, `tools\Run.ps1` e i test.
- `-Release` si avvia con il server di debug disattivato, finché Impostazioni > **Server di debug** non lo attiva, e finisce in `src\Silverdash360\bin\Release\xbox\`. Le build per gli altri sono queste. `tools\Run.ps1 -Release` la esegue.

Entrambe compilano `Silverdash360.dll` in un'immagine nativa, `Silverdash360.ni.dll`, con [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (come fa per impostazione predefinita il `Build-XboxApp.ps1` dell'SDK; vedi la sua pagina sulle [immagini native](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), così il codice della dashboard gira compilato invece che attraverso l'interprete IL del runtime: su una console i suoi benchmark girano da decine a centinaia di volte più veloci. Questo esegue [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b o successivo), quello configurato da `tools\Configure.ps1`, per circa un minuto, e non può farlo mentre è in esecuzione un altro xenia-edge. `-NoNGen` compila senza l'immagine, più rapidamente; quel pacchetto gira interpretato. L'immagine non è firmata, cosa che le console su cui gira Silverdash360 permettono.

Un'immagine è legata all'esatto `Silverdash360.dll` da cui è stata creata: una lasciata accanto a un `Silverdash360.dll` più recente blocca il runtime all'avvio. Una build ha sempre un'immagine corrispondente o nessuna, e `tools\deploy.py`, `tools\Run.ps1 -Install` e l'aggiornamento nell'app rinominano o eliminano un'immagine installata quando ciò che installano non ne ha. Le impostazioni elencano **XboxNGen** mentre l'immagine è caricata, come chiede la licenza di XboxNGen.

`-AppOnly` scrive solo i file di Silverdash360, senza il runtime ma con l'immagine nativa, in `bin\<Debug|Release>\app\`. L'immagine viene prima creata nel pacchetto completo, che resta in `bin\<Debug|Release>\xbox\`, e va bene solo per un runtime creato dalla stessa app donatrice del profilo dell'SDK (quella di Plex, come quello del pacchetto base); `-NoNGen` la tralascia. `-Sdk` sceglie un SDK diverso da quello trovato da `Configure.ps1`, come fa la variabile d'ambiente `SILVERLIGHT360`.

Il pacchetto gira come il titolo da cui viene il profilo del runtime dell'SDK (Plex per impostazione predefinita), quindi si avvia come quell'app. Il server di debug è in ascolto sulla porta 4601 senza password, ed è per questo che le build Release lo lasciano disattivato: attivarlo permette a chiunque sulla rete di controllare la dashboard.

## Il runtime { #the-runtime }

Silverdash360 gira sulla piattaforma Silverlight con cui sono uscite le app della console stessa: il runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` e il resto) e i suoi assembly del framework. Sono di Microsoft e dell'app donatrice, quindi le release su GitHub contengono solo i file di Silverdash360, e gli utenti ricevono il runtime con il pacchetto base dal [thread su Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (vedi [Installazione](install.md)). Per compilare Silverdash360, o per creare il pacchetto base, crea il runtime da solo dall'app Plex per Xbox 360, versione 0.0.0.7, estratta; la [guida introduttiva di Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) dice dove trovarla e come estrarla. In PowerShell nella cartella di Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Il runtime è la cartella `runtime\plex-2015\package` che crea, una volta per tutte le versioni di Silverdash360. Una build mette insieme quella e i file di Silverdash360; lo stesso fa copiare i file dello zip di una release sopra una copia di quella cartella. Il `default.xex` del pacchetto è quello della piattaforma, modificato per eliminare il titolo dell'app donatrice, quindi si avvia solo su una console che esegue homebrew.

## Release { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` crea una build Release dei soli file di Silverdash360 (`Build.ps1 -Release -AppOnly`, quelli elencati da `XboxAppOnly` dell'SDK), li comprime in uno zip con un `INSTALL.txt`, e pubblica lo zip su GitHub Releases con i commit dall'ultima release come note. Lo zip non contiene `default.xex`, il runtime o gli assembly del framework, né immagini di essi: sono di Microsoft e dell'app donatrice, e lo script si ferma se ce n'è uno, quindi chi lo installa lo mette sopra il pacchetto base o un profilo del runtime suo.

Lo zip contiene sempre anche l'immagine nativa del suo `Silverdash360.dll`, che la build crea nel pacchetto Release completo, e `NativeImage.txt`, il runtime con cui è stata creata l'immagine: ognuna delle immagini native del runtime e `xcoreclr.dll`, con le dimensioni. Il runtime del pacchetto base è quello (di Plex). L'aggiornamento nell'app installa l'immagine solo quando i file nella cartella della dashboard corrispondono a quanto registrato; altrimenti tralascia l'immagine e la dashboard gira interpretata. `INSTALL.txt` dice di tralasciarla a mano sopra un altro runtime.

Ogni release ha una versione più alta dell'ultima, con il tag `v<version>`. È `Silverdash360Version` in `Silverdash360.csproj` quando è più alta di quella dell'ultima release, così una versione minor o major si può impostare a mano; altrimenti lo script aumenta il numero di patch dell'ultima release (o la parte indicata da `-Bump Minor` o `-Bump Major`). Una nuova versione viene committata nel file di progetto e quel commit viene pushato, così la release viene compilata e taggata da lì; tutto ciò che viene prima deve essere già committato e pushato. Il titolo della release ha il numero di build che mostrano le impostazioni. Lo script richiede la GitHub CLI (`gh`) con l'accesso effettuato. `-DryRun` mostra la versione, crea lo zip e mostra le note, senza committare, pushare o pubblicare. `-Highlight 'Huge performance improvements'` mette delle righe in cima alle note, sopra i commit; la schermata di aggiornamento mostra le prime righe delle note. `-NotesFile <file>` usa un file Markdown di note scritte per gli utenti della dashboard invece dei commit; la schermata di aggiornamento ne mostra le prime 12 righe come testo semplice, quindi metti per primo ciò che conta di più, una riga ciascuno.

`.\tools\Release.ps1 -Console` crea il pacchetto base offerto dal [thread su Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), e non pubblica nessuna release: il pacchetto Release completo, runtime compreso, in una cartella `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) da copiare sulla console. Contiene i file dell'app donatrice e di Microsoft, quindi viene pubblicato su Digiex anziché su GitHub. Accanto alla cartella ha `install_updates.cmd` e `install_updates.command` (`tools\package`), che scaricano l'ultima release da GitHub e mettono i suoi file nella cartella come fa l'aggiornamento della dashboard stessa: verificati con lo SHA-256 di GitHub, senza `INSTALL.txt`, e senza le immagini native sopra un runtime diverso da quello elencato in `NativeImage.txt`.

## La documentazione { #the-documentation }

Questo sito è la cartella `docs`, compilata con [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Un push su `master` che la modifica la pubblica su GitHub Pages (`.github/workflows/docs.yml`). Per vederne un'anteprima:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Server di debug e test { #debug-server-and-tests }

Mentre il server di debug è attivo (dall'avvio in una build Debug; in una build Release quando Impostazioni > **Server di debug** lo attiva), riceve comandi sulla porta TCP 4601, una riga ciascuno, e risponde con una riga di JSON: cosa contiene la raccolta, le funzioni della console chiamate direttamente, la memoria, il log, cosa c'è sullo schermo, pressioni dei pulsanti, frame rate e benchmark del lavoro della dashboard stessa. Le impostazioni mostrano il suo indirizzo. L'impostazione viene conservata, quindi una build installata sopra una che lo ha attivo si avvia con il server attivo; non ha password, quindi chiunque sulla rete può controllare la dashboard mentre è attivo.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Il primo esegue i test di API, funzionali e di prestazioni sulla console e può confrontare le prestazioni con un'esecuzione precedente; il secondo è una shell per digitare comandi. Vedi [tests/README.md](../tests/README.md) per i comandi, il protocollo e come aggiungere test.

Per mettere una nuova build sulla console e avviarla, attraverso il server FTP della dashboard stessa e il server di debug:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Trova da dove gira la dashboard (altrimenti `/Hdd1/Apps/Silverdash360`), carica solo i file cambiati, avvia la nuova build attraverso una cartella di appoggio così nessun file in esecuzione viene sovrascritto, controlla che sia partita, ed esegue i test indicati dopo `--`. Vedi [Installare una build](../tests/README.md#deploying-a-build).

## Esecuzione in xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` dà a xenia una cartella dei contenuti propria, così la dashboard si può provare su un insieme noto di pacchetti senza toccare quelli di xenia (vedi [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). La dashboard ha bisogno delle funzioni XAM qui sotto, che xenia-edge non ha ancora; sono nel branch `pr-dashboard-content`, da proporre a xenia-edge.

| Funzione | A cosa serve alla dashboard |
|---|---|
| `XamContentAggregateCreateEnumerator` | Ogni pacchetto di ogni titolo, come li elenca la dashboard della console |
| `XamContentGetMetaDataInternal` | I nomi, la descrizione e le immagini dell'intestazione di un pacchetto |
| `XamContentLaunchImageInternalEx` | Avviare un pacchetto |

Il disco rigido di xenia ha solo la sua cartella `Content`, quindi una build eseguita da `bin\Debug\xbox` non può salvare la sua raccolta, le immagini o i log. Perché li salvi, installala sotto la cartella dei contenuti: `-Install` copia la build in `<ContentRoot>\Silverdash360` e la esegue da lì, dove la dashboard si trova come `/Hdd1/Content/Silverdash360` e conserva i suoi dati in `Data` accanto. `-Fresh` elimina prima quel `Data`, come una nuova installazione.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Schermate per la documentazione { #screenshots-for-the-docs }

`tools/docs_screenshots.py` cattura le schermate della documentazione da una dashboard in esecuzione; `tools/Screenshots.ps1` lo fa in xenia, una lingua alla volta, come una console impostata su quella lingua e su un paese che la parla, con i titoli della raccolta di prova:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Quelle in inglese sono `docs/images/<name>.webp`, le altre `<name>.<language>.webp`, che mostrano le pagine della documentazione in quella lingua ([Tradurre la documentazione](translating.md#translating-the-docs)).

### La raccolta di prova { #the-test-library }

Per provare l'interfaccia con una raccolta di qualsiasi dimensione dove c'è poco installato, come in xenia, le build Debug hanno una raccolta di prova: pacchetti inventati per titoli reali, elencati con quelli della console. Gli scaffali, i filtri, la ricerca, le periferiche di memorizzazione e le pagine dei titoli li trattano come pacchetti reali, e le loro copertine e i loro dettagli vengono da x360db e xdb in base all'ID del titolo, come per qualsiasi titolo. Niente di loro è su un'unità, quindi avviarne uno dice solo che è nella raccolta di prova, e non vengono conservati nella cache della raccolta.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (o il `library.test` del server di debug, anche su una console) riceve quanti titoli di ogni tipo: giochi Xbox 360, Arcade, Indie e XNA, giochi della prima Xbox e app, qui fino a 50 ciascuno, o `all` per tutti, circa 7.000, o `off`. `library.test` rilegge subito la raccolta. In xenia, resta sui 300 circa per tipo: con di più, xenia si ferma con "Overflowed stackpoints" mentre legge la raccolta, cosa che una console non fa (ne mostra 1.000 per tipo, circa 3.800 titoli, accanto ai suoi). I primi 12 giochi hanno ciascuno un'estensione, un aggiornamento del titolo e un salvataggio, per i contenuti della pagina del titolo. Sono su una periferica di memorizzazione propria, **Raccolta di prova** nelle opzioni degli scaffali.

I titoli sono `tests/library/TestLibrary.tsv`, che crea `tools/test_library.py`: i giochi Xbox 360 da `games.json` di x360db, i giochi della prima Xbox da xdb, e le app da un dump di app estratto (`--apps <folder>`, la cartella di ogni app con il suo `default.xex`, letta con xextool). Eseguilo di nuovo per aggiornare i titoli.

Per far accedere un profilo all'avvio, passa `--logged_profile_slot_0_xuid=<offline XUID>` in `-ExtraArgs`; xenia conserva nella sua configurazione i flag che riceve, quindi cancella quella riga lì per ripartire senza nessun accesso. L'accesso e l'uscita mentre la dashboard è in esecuzione si fanno dal menu Profile di xenia.

La dashboard scrive ciò che fa nel log di xenia come `(DbgPrint) [Silverdash] ...`. Per il server FTP, esegui con `--systemlink_transport=off` (per esempio `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): altrimenti l'emulazione System Link di xenia trasporta i socket della dashboard e niente è in ascolto sul PC. xenia sposta la porta 21 su 10021, e lì il disco rigido ha solo la sua cartella `Content`.

## Come funziona { #how-it-works }

È tutto in C#. Le funzioni della console stessa vengono chiamate con `DllImport` per ordinale, con le strutture passate come buffer big-endian bloccati in memoria: `NativeBuffer` e `BigEndian`, dalla libreria comune di Silverlight360, Silverlight360.Common ([la sua documentazione](https://digiex.github.io/Silverlight360/common-library/)), che la build dell'SDK referenzia e impacchetta accanto a `Silverdash360.dll`, con la sua immagine nativa.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

La raccolta viene letta come la legge la dashboard della console:

1. **Contenuti**: `XamContentAggregateCreateEnumerator` su ogni titolo, per i contenuti comuni e per il profilo che ha effettuato l'accesso, che restituisce record `XCONTENT_DATA_INTERNAL` da 0x200 byte: di ogni tipo al primo avvio o in un aggiornamento completo, altrimenti dei tipi che avviano giochi e app (vedi sotto).
2. **Metadati**: `XamContentGetMetaDataInternal` per pacchetto, per nomi, descrizione, editore, versione, dimensioni e miniature.
3. **Profilo**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` per la scheda del giocatore, `XamUserCreateTitlesPlayedEnumerator` e `XamUserCreateAchievementEnumerator`, e `XamReadTile` per i riquadri dei giochi e le immagini del giocatore.
4. **Avvio**: `XamContentLaunchImageInternalEx` con il record del pacchetto, dopo aver controllato che non sia scaricato in parte o danneggiato. Un eseguibile da una cartella Apps o Games si avvia con `XamLoaderLaunchTitleEx` e flag 0, con la sua cartella come unità D:.
5. **FTP**: il Winsock della console (.NET `Socket`, `Services/NetSockets.cs`) su thread propri, e le chiamate ai file del kernel sui percorsi dei dispositivi delle unità.

`LibraryCache` conserva i record e i metadati delle intestazioni nella cartella `Data` della cartella in cui è installata la dashboard: i pacchetti della console e gli eseguibili di Apps e Games, uguali chiunque abbia effettuato l'accesso, in `library.bin`, e i pacchetti propri di ogni profilo (i suoi salvataggi e temi) in `Profiles\<offline XUID>.bin`. Un pacchetto è del profilo quando l'enumerazione del profilo l'ha trovato, qualunque XUID dica il suo record. All'avvio viene mostrata prima la raccolta salvata, i pacchetti della console con quelli del profilo che ha effettuato l'accesso. Poi vengono rielencati solo i tipi che avviano giochi e app, con le installazioni dei dischi e i temi: su una console ogni tipo elencato costa più di 2 s per quanto pochi pacchetti abbia, più circa 16 ms a pacchetto, e quelli sono poche centinaia su migliaia. I nove tipi vengono elencati insieme, un thread ciascuno, perché gli elenchi della console si sovrappongono: 25 s uno dopo l'altro, 13 s insieme (il `library.types` del server di debug cronometra entrambi). Estensioni, salvataggi, oggetti degli avatar, video e il resto restano come sono stati salvati; la pagina di un titolo rielenca i pacchetti di quel titolo (un'estensione che contiene un'app, come Air Band, conserva ciò che vi è stato trovato), e **Aggiorna raccolta** nelle impostazioni rielenca tutto. Solo i pacchetti che i file non conoscono hanno le intestazioni lette. Quando nessuno ha effettuato l'accesso, vengono mostrati solo quelli della console. Un profilo che accede o esce dalla Guida cambia solo la parte del profilo: vengono letti il file e l'enumerazione del nuovo profilo, i titoli toccati da esso e dal vecchio profilo vengono ricostruiti (o copiati, quando cambiano solo le statistiche di gioco e i salvataggi), e i pacchetti della console restano come sono. Un accesso durante un aggiornamento mette in pausa l'aggiornamento finché il profilo non viene mostrato. Il `library.profile` del server di debug cronometra quel passaggio fase per fase e lo confronta con una ricostruzione completa. La lettura della raccolta, delle immagini e del Marketplace si mette in pausa mentre l'utente si sposta (`UiIdle`), e un salvataggio viene scritto in un nuovo file prima che il vecchio venga sostituito, così avviare un gioco a metà non lo fa perdere.

**Temi**: il tema in uso viene conservato per profilo in `Data\CurrentTheme\<offline XUID>`: i suoi sfondi e i colori ricavati dal primo, con `theme.txt` che indica il tema (`package:<title>/<file>` o `builtin:<n>`). Un avvio legge solo la scelta del tema del profilo; quando indica il tema conservato, gli sfondi e i colori vengono da lì, senza montare il pacchetto né campionare di nuovo uno sfondo. I file dei temi non cambiano, quindi viene confrontato solo il nome. L'elenco dei temi integrati viene letto dal DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` su una console) solo quando lo vuole il selettore dei temi. Un tema immagine creato in Xbox Dashboard conserva il suo sfondo come pixel grezzi anziché come JPEG: ` RGB`, la larghezza e l'altezza come word big-endian, poi i byte di rosso, verde e blu una riga alla volta; `WallpaperImage` li trasforma in background nei pixel di un `WriteableBitmap`. Anche il tema scelto è di ogni profilo, e di nessun accesso, in `Data\ThemeChoice\<offline XUID or Nobody>.txt`; uno senza scelta segue il tema di Xbox Dashboard, che per nessun accesso è l'aspetto proprio di Silverdash. I temi dell'editor vengono conservati per profilo in `Data\CustomTheme` e, salvati per tutti, in `Data\SavedThemes`.

**Multimedia**: il lettore della piattaforma riproduce solo da un URI, quindi la dashboard gli serve un file su un'unità via HTTP sulla console stessa (porta 4602, con una chiave generata a ogni avvio in ogni URL). I file di un server multimediale passano dallo stesso server, perché il lettore non riproduce da un'altra macchina. I server multimediali vengono trovati con una ricerca SSDP e sfogliati attraverso il loro ContentDirectory; `tests/dlna_server.py` è un piccolo server per provarlo.

**Immagini** (`Services/MarketplaceArt.cs`): la copertina, lo sfondo, il banner e il riquadro vengono prima da [x360db](https://github.com/xenia-manager/x360db), dalle sue copie su GitHub Pages (`titles/<title ID>/artwork/`; per un gioco della prima Xbox sotto la sua release Xbox Originals, come la ha il Marketplace), conservate come `Data\Art\<title ID>\x360db-<file>`, per ciò che non è già conservato dal Marketplace (le immagini conservate da lì restano). La copertina di un gioco della prima Xbox che x360db non ha viene da [xdb](https://github.com/xemu-project/xdb), la miniatura 256 per 365 della sua copertina (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, quindi 4D530002 è `MS/002`), sotto l'ID del gioco stesso, conservata come `xdb-boxartlg.jpg`; senza di esse, e per le schermate, dall'Xbox Marketplace (`download.xbox.com` e il catalogo, via HTTP). I dettagli di un titolo (il nome, la descrizione, il genere, lo sviluppatore, l'editore e la data di uscita) vengono anch'essi dall'`info.json` di x360db, conservato come `x360db-info.json`, e dal catalogo solo per un titolo che x360db non ha. GitHub serve solo HTTPS. L'`HttpWebRequest` della piattaforma fa HTTPS, ma solo con le vecchie autorità di certificazione della console (oggi raggiunge `api.github.com` e GitHub Pages, non `github.com` o `example.com`) e sul thread dell'interfaccia, quindi passa da [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl su Mbed TLS con TLS 1.2 e 1.3, come `https360.dll` accanto a `default.xex` con `cacert.pem`, i certificati radice di Mozilla, chiamata attraverso `HttpsClient` in `Silverlight360.Https.dll`, che il progetto referenzia. L'app la avvia con un heap da 16 MB (`App.xaml.cs`), non i 96 MB della libreria. `tools\Configure.ps1` li scarica dalla sua release su GitHub, verificati con il suo SHA-256, in `lib/Silverlight360.Https` (git la ignora); una release più recente è una modifica di `$httpsVersion` e `$httpsSha256` lì. Si carica a 0x8D000000, una base libera nel processo di un'app Silverlight sulla console. Un file che una sorgente non ha lascia un indicatore `.missing`, richiesto di nuovo dopo 7 giorni, e una sorgente che non si riesce a raggiungere viene lasciata stare per 2 minuti senza bloccare l'altra. Il `net.https <url>` del server di debug fa una richiesta attraverso Silverlight360.Https. `net.dropin` registra il drop-in di Silverlight360.Https (`HttpsRequestCreator`) per `https://` fino al prossimo avvio della dashboard, così `net.fetch` (un `HttpWebRequest`) e `net.webclient` (un GET di `WebClient`, o con un corpo un POST) passano da lì; la dashboard stessa non lo registra.

**Impostazioni di sistema** (`Services/ConsoleSettings.cs`): le Impostazioni della console di Xbox Dashboard (dash 2.0.17559) lette e scritte come fa lei: le impostazioni XConfig attraverso `ExGetXConfigSetting`/`ExSetXConfigSetting` (categoria utente 3, categoria Xbox 7), le opzioni del driver video (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` e il system controller per il telecomando. Impostazioni di rete (`Services/NetworkSettings.cs`, `Native/XNet.cs`) passa dalla configurazione di rete di xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, poi `XnpConfig`; xam la conserva cifrata nella categoria XConfig 5) e dalle opzioni dell'adattatore wireless (`XNetGetOpt`/`XNetSetOpt`); Statistiche di rete misura con i socket della console, un echo UDP verso `x1ds.xboxlive.com:3074`, un upload verso `networktest.xboxlive.com` e un download HTTP da `speedtest.xboxlive.com`, come fa Xbox Dashboard. Informazioni di sistema (`Services/SystemInfo.cs`) legge il numero di serie e l'ID della console con `XeKeysGetKey`/`XeKeysGetConsoleID`, le versioni del kernel dalle sue esportazioni, e i codici per l'assistenza come li costruisce Xbox Dashboard, tranne E e P: `XamPackageManagerGetAuthoritativeManifestVersion` blocca la console quando un'app la chiama, quindi quei due sono tralasciati. Per uno schermo HDMI o DVI l'elenco delle risoluzioni aggiunge le modalità fornite da `VdEnumerateVideoModes`, ma quella richiama codice gestito, cosa che il runtime della console rifiuta (lo schermo di xenia non arriva mai a quel punto); viene invece mostrato l'elenco HDTV. Una risoluzione viene registrata con `VdSetDisplayModeOverride` per il prossimo avvio dello schermo. I suoi elenchi, gli 83 fusi orari, le 42 impostazioni internazionali e gli elenchi delle lingue, sono in `ConsoleSettingsTables.cs`. Xbox Dashboard mette in uso un'impostazione video reimpostando il proprio schermo; Silverdash360 invece si riavvia, e per una risoluzione conserva quella vecchia in `Data\display-trial.txt` per rimetterla a meno che l'avvio con la nuova non venga confermato entro 10 secondi. Riavviata da una pagina di impostazioni, torna a quella pagina attraverso la sezione Impostazioni e Impostazioni di sistema (`Data\settings-return.txt`), così B torna indietro per la stessa strada. I comandi di impostazione del system controller (lo 0x95 di Telecomando) vengono inviati senza buffer di risposta: `HalSendSMCMessage` aspetta una risposta con il kernel bloccato, e quelli non ne inviano. Il `xconfig.get <category> <setting> <size>` e lo `xconfig.av` del server di debug le leggono.

**Aggiornamenti**: l'ultima release viene dall'API di GitHub via HTTPS attraverso Silverlight360.Https (vedi **Immagini**), su un thread in background, e lo zip dal download della release, seguendo il suo reindirizzamento verso l'archiviazione dei file di GitHub. La 0.1.4 e le precedenti scaricano attraverso l'`HttpWebRequest` della piattaforma, che raggiunge l'API di GitHub con le autorità di certificazione della console stessa; Silverlight360.Https mantiene funzionanti gli aggiornamenti se i certificati di GitHub passano a un'autorità che la console non conosce. Lo zip viene verificato con le dimensioni e lo SHA-256 della release, i suoi file scritti accanto a quelli della dashboard come `.new`, ogni file in esecuzione rinominato in `.old` (il sistema lo permette per un file in uso) e quello nuovo messo al suo posto; un errore rimette quelli vecchi. L'immagine nativa di una release viene installata solo sopra il runtime registrato nel suo `NativeImage.txt`; altrimenti l'aggiornamento rinomina anche un `Silverdash360.ni.dll` installato in `.old`, e la dashboard gira interpretata. La dashboard si riavvia, e l'avvio successivo elimina i file `.old`. Le build Debug non controllano da sole; il `update.check`, l'`update.verify` e l'`update.install` del server di debug lo provano.

## Estenderla { #extending-it }

- **Una nuova sezione dell'hub**: implementa `IDashboardModule` (o deriva da `DashboardModule`) e aggiungila a `ModuleRegistry`, o chiama `ModuleRegistry.Register` prima che venga mostrato l'hub. Una sezione fornisce una vista, un'intestazione, un ordine e una legenda, e passa all'hub i bordi sinistro e destro del pad direzionale con `ForwardEdges`.
- **Una nuova impostazione di base**: aggiungi un `BasicSetting` a `BasicSettings.All` con `Since` di uno più alto del più recente. Le impostazioni la elencano, e la schermata di benvenuto si apre una volta dopo l'aggiornamento che la porta, con l'impostazione segnata come nuova.
- **Distinguere altre app dai giochi**: aggiungi un `ITitleClassifier` a `Library.Classifiers`. I classificatori vengono interpellati in ordine e vince la prima risposta.
- **Un'altra sorgente di contenuti**: implementa `IContentSource`, per esempio per elencare i pacchetti da una condivisione di rete, e passala a `Library`.
- **Una nuova vista dei titoli**: `TileGrid` accetta qualsiasi `ITileTemplate`. `RowTemplate` crea righe da una descrizione `RowData`, e `CoverTileTemplate` crea copertine.
