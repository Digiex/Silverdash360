# Sviluppo { #development }

Silverdash360 è in C# e XAML su .NET 10 e Avalonia, compilata per Xbox 360 con l'[Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Compilazione { #building }

Ti servono Windows, l'[SDK di .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) e l'Xbox360ADK in una cartella chiamata `Xbox360ADK` accanto a questo repository, o in qualsiasi altro posto se la variabile d'ambiente `ADK360` ne indica la cartella. Lo zip del kit tra le sue [release](https://github.com/Digiex/Xbox360ADK/releases) contiene il runtime della console già compilato; a un clone del suo repository ne serve uno [compilato dai sorgenti](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Per la compilazione anticipata serve anche [xenia-edge](https://github.com/has207/xenia-edge), la cui posizione va indicata al kit una volta sola, dalla sua cartella in PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Poi, dalla stessa cartella:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Il pacchetto è in `src\Silverdash360\bin\Release\xbox\`: contiene tutto ciò che serve a Silverdash360 per girare, quindi copia la cartella sulla console e avvia il suo `default.xex`.

- `-Aot` compila il codice in anticipo in immagini native, i file `.ni.dll`. Il compilatore è quello della console stessa, quindi gira in xenia, o su un kit di sviluppo con `-CompileOn Devkit`. `aot-assemblies.txt` elenca gli assembly che compila e `app.aotprofile` i metodi. Vedi la pagina [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) del kit.
- Senza, la build è più rapida e non richiede xenia, ma la console compila il codice mentre lo esegue: così Silverdash360 impiegava 18 secondi ad avviarsi, contro circa 5.
- Il server di debug è disattivato finché Impostazioni > **Server di debug** non lo attiva. Un file chiamato `debug-server` accanto a `default.xex` lo attiva a ogni esecuzione finché è lì, per i test. Non ha password, quindi non includere quel file nelle build per altre persone.

La versione per PC è un progetto a sé: vedi [Su un PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) contiene note su come è nata la versione per la console e su cosa è stato misurato, e [PLUGINS.md](../PLUGINS.md) spiega come creare plugin e stili della dashboard.

## Pubblicare una release { #releasing }

1. I test passano su una console, anche su quelle retail (`tests/run_tests.py`), con la build che sta per uscire.
2. `docs` e le sue immagini dicono cosa fa la nuova versione, e `Silverdash360Version` nel file di progetto è la nuova versione. Fai un commit.
3. `AutoUpdate.zip` è quello del branch `silverlight-autoupdate` (il suo `AUTOUPDATE.md`), l'ultima versione per Silverlight, che porta a questa le console con la 0.5.0 o una precedente; è lo stesso in ogni release.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` crea gli zip in `dist` e li controlla: che tutto sia in un commit, che la versione sia superiore a quella dell'ultima release, che il pacchetto sia di questo commit, che le sue immagini native e le licenze ci siano, e che non vi sia rimasto nulla di un test. `-Trial` trasforma in avvisi ciò che trova, per gli zip che restano sul tuo PC. `.\tools\Release-Windows.ps1` crea quello per PC, `Silverdash360-Windows-<version>.zip` (Windows a 64 bit con il proprio .NET, e `files.txt` con il nome di ogni file), con gli stessi controlli; l'aggiornamento della versione per PC accetta solo quello.
5. Compila `dist\release-notes.md`. La schermata di aggiornamento della 0.5.0 mostra le prime 12 righe come testo semplice, quindi per prima cosa va spiegato come si svolge l'aggiornamento.
6. Esegui il test di aggiornamento, che ogni release deve superare: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Per lo zip per Xbox 360 e lo zip per Windows in `dist` fa sì che l'ultima release si aggiorni da sola alla nuova versione, e che la nuova versione si aggiorni da sola a una successiva (lo stesso commit compilato di nuovo come 999.0.0), ciascuna con il proprio aggiornamento da un server sul PC che risponde come fa GitHub. Lo zip per Windows viene provato sul PC, senza finestra; lo zip per Xbox 360 su una console con una dashboard in esecuzione e il suo server di debug attivo, in una cartella propria del test (`-Folder`). Ciò che è passato finisce in `dist\Silverdash360-<version>-update-test.json` con lo SHA-256 di ogni zip, quindi uno zip creato di nuovo ha bisogno di nuovo del suo test. I dettagli sono in `tests/README.md`.
7. Assegna al commit il tag `v<version>`, fai il push del tag e pubblica con `.\tools\Publish-Release.ps1`: una pre-release con i quattro zip e i loro file `.sha256`. Non pubblica nulla se entrambi gli zip, così come sono ora, non hanno superato il test di aggiornamento (`-Check` controlla soltanto). Controlla che `AutoUpdate.zip` sia il primo per nome: la 0.5.0 prende il primo zip che c'è.
8. Provala dai file stessi di GitHub prima che venga proposta a ogni dashboard: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` su una console (`update.url` sulla 0.5.2, vedi `AUTOUPDATE.md`). Poi rendila l'ultima release: `gh release edit v<version> --prerelease=false --latest`. Conserva `Silverdash360-<version>-build.txt`: contiene i commit e il runtime da cui è stata compilata la release.

## La documentazione { #the-documentation }

Questo sito è la cartella `docs`, compilata con [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Un push su `master` che la modifica la pubblica su GitHub Pages (`.github/workflows/docs.yml`). Per vederne un'anteprima:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Server di debug e test { #debug-server-and-tests }

Mentre il server di debug è attivo (quando Impostazioni > **Server di debug** lo attiva, o dall'avvio con un file `debug-server` accanto a `default.xex`), riceve comandi sulla porta TCP 4601, una riga ciascuno, e risponde con una riga di JSON: cosa contiene la raccolta, le funzioni della console chiamate direttamente, la memoria, il log, cosa c'è sullo schermo, pressioni dei pulsanti, frame rate e benchmark del lavoro della dashboard stessa. Le impostazioni mostrano il suo indirizzo. L'impostazione viene conservata, quindi una build installata sopra una che lo ha attivo si avvia con il server attivo; non ha password, quindi chiunque sulla rete può controllare la dashboard mentre è attivo.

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

Con una build pronta, dalla cartella del kit:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Mostra il log della dashboard man mano che viene scritto e ferma xenia dopo i secondi indicati. La dashboard legge i suoi pacchetti con funzioni della console che le versioni meno recenti di xenia-edge non hanno, quindi usane una attuale. Lì Impostazioni di sistema non può leggere le impostazioni della console.

xenia dà al titolo che avvia un'unità propria, quindi la dashboard non può sapere da dove gira, e il disco rigido di xenia ha solo la sua cartella `Content`. Perché conservi le impostazioni, la raccolta e le immagini, copia il pacchetto in `Content\Silverdash360` nella cartella dei contenuti di xenia ed eseguilo da lì: la dashboard si trova come `/Hdd1/Content/Silverdash360` e conserva i suoi dati in `Data` accanto. Elimina `Data` per ripartire come una nuova installazione.

### Schermate per la documentazione { #screenshots-for-the-docs }

`tools/docs_screenshots.py` cattura le schermate della documentazione da una dashboard in esecuzione con il server di debug attivo, su una console o in xenia, una lingua alla volta. `--test-library` riempie gli scaffali con i titoli della raccolta di prova per le schermate:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Quelle in inglese sono `docs/images/<name>.webp`, le altre `<name>.<language>.webp`, che mostrano le pagine della documentazione in quella lingua ([Tradurre la documentazione](translating.md#translating-the-docs)).

### La raccolta di prova { #the-test-library }

Per provare l'interfaccia con una raccolta di qualsiasi dimensione dove c'è poco installato, come in xenia, c'è una raccolta di prova: pacchetti inventati per titoli reali, elencati con quelli della console. Gli scaffali, i filtri, la ricerca, le periferiche di memorizzazione e le pagine dei titoli li trattano come pacchetti reali, e le loro copertine e i loro dettagli vengono da x360db e xdb in base all'ID del titolo, come per qualsiasi titolo. Niente di loro è su un'unità, quindi avviarne uno dice solo che è nella raccolta di prova, e non vengono conservati nella cache della raccolta.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Ha bisogno di `tests/library/TestLibrary.tsv` copiato accanto a `default.xex`, perché i pacchetti non lo contengono. Il `library.test` del server di debug riceve quanti titoli di ogni tipo: giochi Xbox 360, Arcade, Indie e XNA, giochi della prima Xbox e app, qui fino a 50 ciascuno, o `all` per tutti, circa 7.000, o `off`. `library.test` rilegge subito la raccolta. In xenia, resta sui 300 circa per tipo: con di più, xenia si ferma con "Overflowed stackpoints" mentre legge la raccolta, cosa che una console non fa (ne mostra 1.000 per tipo, circa 3.800 titoli, accanto ai suoi). I primi 12 giochi hanno ciascuno un'estensione, un aggiornamento del titolo e un salvataggio, per i contenuti della pagina del titolo. Sono su una periferica di memorizzazione propria, **Raccolta di prova** nelle opzioni degli scaffali.

I titoli sono `tests/library/TestLibrary.tsv`, che crea `tools/test_library.py`: i giochi Xbox 360 da `games.json` di x360db, i giochi della prima Xbox da xdb, e le app da un dump di app estratto (`--apps <folder>`, la cartella di ogni app con il suo `default.xex`, letta con xextool). Eseguilo di nuovo per aggiornare i titoli.

Per far accedere un profilo all'avvio, avvia xenia con `--logged_profile_slot_0_xuid=<offline XUID>`; xenia conserva nella sua configurazione i flag che riceve, quindi cancella quella riga lì per ripartire senza nessun accesso. L'accesso e l'uscita mentre la dashboard è in esecuzione si fanno dal menu Profile di xenia.

Per il server di debug e il server FTP, avvia xenia con `--systemlink_transport=off`, se ha quell'opzione: altrimenti l'emulazione System Link di xenia trasporta i socket della dashboard e niente è in ascolto sul PC. xenia sposta la porta 21 su 10021, e lì il disco rigido ha solo la sua cartella `Content`.

## Come funziona { #how-it-works }

È tutto in C#. Le funzioni della console stessa vengono chiamate con `DllImport` per ordinale, con le strutture passate come buffer big-endian bloccati in memoria: `NativeBuffer` e `BigEndian`, in `Common/`. Ciò che la console ha in comune per qualsiasi app, il suo schermo, i controller, la Guida, le griglie di riquadri, la tastiera su schermo e il lettore multimediale, è dell'Xbox360ADK.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

La raccolta viene letta come la legge la dashboard della console:

1. **Contenuti**: `XamContentAggregateCreateEnumerator` su ogni titolo, per i contenuti comuni e per il profilo che ha effettuato l'accesso, che restituisce record `XCONTENT_DATA_INTERNAL` da 0x200 byte: di ogni tipo al primo avvio o in un aggiornamento completo, altrimenti dei tipi che avviano giochi e app (vedi sotto).
2. **Metadati**: `XamContentGetMetaDataInternal` per pacchetto, per nomi, descrizione, editore, versione, dimensioni e miniature.
3. **Profilo**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` per la scheda del giocatore, `XamUserCreateTitlesPlayedEnumerator` e `XamUserCreateAchievementEnumerator`, e `XamReadTile` per i riquadri dei giochi e le immagini del giocatore.
4. **Avvio**: `XamContentLaunchImageInternalEx` con il record del pacchetto, dopo aver controllato che non sia scaricato in parte o danneggiato. Un eseguibile da una cartella Apps o Games si avvia con `XamLoaderLaunchTitleEx` e flag 0, con la sua cartella come unità D:.
5. **FTP**: i `Socket` bloccanti di .NET (`Services/NetSockets.cs`, sopra i socket di xsdk sul Winsock della console) su thread propri, con ogni attesa affidata a un `Poll` di 250 ms al massimo così che chiudere un socket la interrompa, e le chiamate ai file del kernel sui percorsi dei dispositivi delle unità.

`LibraryCache` conserva i record e i metadati delle intestazioni nella cartella `Data` della cartella in cui è installata la dashboard: i pacchetti della console e gli eseguibili di Apps e Games, uguali chiunque abbia effettuato l'accesso, in `library.bin`, e i pacchetti propri di ogni profilo (i suoi salvataggi e temi) in `Profiles\<offline XUID>.bin`. Un pacchetto è del profilo quando l'enumerazione del profilo l'ha trovato, qualunque XUID dica il suo record. All'avvio viene mostrata prima la raccolta salvata, i pacchetti della console con quelli del profilo che ha effettuato l'accesso. Poi vengono rielencati solo i tipi che avviano giochi e app, con le installazioni dei dischi e i temi: su una console ogni tipo elencato costa più di 2 s per quanto pochi pacchetti abbia, più circa 16 ms a pacchetto, e quelli sono poche centinaia su migliaia. I nove tipi vengono elencati insieme, un thread ciascuno, perché gli elenchi della console si sovrappongono: 25 s uno dopo l'altro, 13 s insieme (il `library.types` del server di debug cronometra entrambi). Estensioni, salvataggi, oggetti degli avatar, video e il resto restano come sono stati salvati; la pagina di un titolo rielenca i pacchetti di quel titolo (un'estensione che contiene un'app, come Air Band, conserva ciò che vi è stato trovato), e **Aggiorna raccolta** nelle impostazioni rielenca tutto. Solo i pacchetti che i file non conoscono hanno le intestazioni lette. Quando nessuno ha effettuato l'accesso, vengono mostrati solo quelli della console. Un profilo che accede o esce dalla Guida cambia solo la parte del profilo: vengono letti il file e l'enumerazione del nuovo profilo, i titoli toccati da esso e dal vecchio profilo vengono ricostruiti (o copiati, quando cambiano solo le statistiche di gioco e i salvataggi), e i pacchetti della console restano come sono. Un accesso durante un aggiornamento mette in pausa l'aggiornamento finché il profilo non viene mostrato. Il `library.profile` del server di debug cronometra quel passaggio fase per fase e lo confronta con una ricostruzione completa. La lettura della raccolta, delle immagini e del Marketplace si mette in pausa mentre l'utente si sposta (`UiIdle`), e un salvataggio viene scritto in un nuovo file prima che il vecchio venga sostituito, così avviare un gioco a metà non lo fa perdere.

**Temi**: il tema in uso viene conservato per profilo in `Data\CurrentTheme\<offline XUID>`: i suoi sfondi e i colori ricavati dal primo, con `theme.txt` che indica il tema (`package:<title>/<file>` o `builtin:<n>`). Un avvio legge solo la scelta del tema del profilo; quando indica il tema conservato, gli sfondi e i colori vengono da lì, senza montare il pacchetto né campionare di nuovo uno sfondo. I file dei temi non cambiano, quindi viene confrontato solo il nome. L'elenco dei temi integrati viene letto dal DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` su una console) solo quando lo vuole il selettore dei temi. Un tema immagine creato in Xbox Dashboard conserva il suo sfondo come pixel grezzi anziché come JPEG: ` RGB`, la larghezza e l'altezza come word big-endian, poi i byte di rosso, verde e blu una riga alla volta; `WallpaperImage` li trasforma in background nei pixel di un `WriteableBitmap`. Anche il tema scelto è di ogni profilo, e di nessun accesso, in `Data\ThemeChoice\<offline XUID or Nobody>.txt`; uno senza scelta segue il tema di Xbox Dashboard, che per nessun accesso è l'aspetto proprio di Silverdash. I temi dell'editor vengono conservati per profilo in `Data\CustomTheme` e, salvati per tutti, in `Data\SavedThemes`.

**Multimedia**: la musica e i video vengono riprodotti dal `MediaPlayer` del kit (FFmpeg, in `adkmedia.dll`, caricata quando si riproduce qualcosa per la prima volta), che apre un file su un'unità dal suo percorso di dispositivo e uno di un server multimediale dal suo URL. `LocalMediaServer`, un server HTTP sulla console stessa (porta 4602, con una chiave generata a ogni avvio in ogni URL), serve le immagini e i flussi inoltrati dai plugin. I server multimediali vengono trovati con una ricerca SSDP e sfogliati attraverso il loro ContentDirectory; `tests/dlna_server.py` è un piccolo server per provarlo.

**Immagini** (`Services/MarketplaceArt.cs`): la copertina, lo sfondo, il banner e il riquadro vengono prima da [x360db](https://github.com/xenia-manager/x360db), dalle sue copie su GitHub Pages (`titles/<title ID>/artwork/`; per un gioco della prima Xbox sotto la sua release Xbox Originals, come la ha il Marketplace), conservate come `Data\Art\<title ID>\x360db-<file>`, per ciò che non è già conservato dal Marketplace (le immagini conservate da lì restano). La copertina di un gioco della prima Xbox che x360db non ha viene da [xdb](https://github.com/xemu-project/xdb), la miniatura 256 per 365 della sua copertina (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, quindi 4D530002 è `MS/002`), sotto l'ID del gioco stesso, conservata come `xdb-boxartlg.jpg`; senza di esse, e per le schermate, dall'Xbox Marketplace (`download.xbox.com` e il catalogo, via HTTP). I dettagli di un titolo (il nome, la descrizione, il genere, lo sviluppatore, l'editore e la data di uscita) vengono anch'essi dall'`info.json` di x360db, conservato come `x360db-info.json`, e dal catalogo solo per un titolo che x360db non ha. HTTPS passa dall'`HttpClient` di .NET (`Compat/Https.cs`), con il TLS dell'OpenSSL in `default.xex` e i certificati radice di Mozilla in `ssl\cert.pem`. Un file che una sorgente non ha lascia un indicatore `.missing`, richiesto di nuovo dopo 7 giorni, e una sorgente che non si riesce a raggiungere viene lasciata stare per 2 minuti senza bloccare l'altra. Il `net.https <url>` del server di debug fa una richiesta allo stesso modo.

**Impostazioni di sistema** (`Services/ConsoleSettings.cs`): le Impostazioni della console di Xbox Dashboard (dash 2.0.17559) lette e scritte come fa lei: le impostazioni XConfig attraverso `ExGetXConfigSetting`/`ExSetXConfigSetting` (categoria utente 3, categoria Xbox 7), le opzioni del driver video (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` e il system controller per il telecomando. Impostazioni di rete (`Services/NetworkSettings.cs`, `Native/XNet.cs`) passa dalla configurazione di rete di xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, poi `XnpConfig`; xam la conserva cifrata nella categoria XConfig 5) e dalle opzioni dell'adattatore wireless (`XNetGetOpt`/`XNetSetOpt`); Statistiche di rete misura con i socket della console, un echo UDP verso `x1ds.xboxlive.com:3074`, un upload verso `networktest.xboxlive.com` e un download HTTP da `speedtest.xboxlive.com`, come fa Xbox Dashboard. Informazioni di sistema (`Services/SystemInfo.cs`) legge il numero di serie e l'ID della console con `XeKeysGetKey`/`XeKeysGetConsoleID`, le versioni del kernel dalle sue esportazioni, e i codici per l'assistenza come li costruisce Xbox Dashboard, tranne E e P: `XamPackageManagerGetAuthoritativeManifestVersion` blocca la console quando un'app la chiama, quindi quei due sono tralasciati. Per uno schermo HDMI o DVI l'elenco delle risoluzioni aggiunge le modalità fornite da `VdEnumerateVideoModes`, e quando non si possono elencare viene invece mostrato l'elenco HDTV. Una risoluzione viene registrata con `VdSetDisplayModeOverride` come modalità forzata, e `VdSetDisplayMode` mette poi l'uscita nella modalità che risulta dalle impostazioni e da quella forzata. Il kernel dimentica la modalità forzata quando un titolo termina e ricava la modalità dalle sole impostazioni, e su HDMI queste danno solo modalità a 60 Hz; quindi una modalità che non danno (576p, 720p o 1080p a 50 Hz, o una temporizzazione in prova) viene conservata in `Data\display-mode.txt` e impostata di nuovo a ogni avvio prima che si apra lo schermo (`Services/DisplayModes.cs`), e scartata quando cambia il cavo. I suoi elenchi, gli 83 fusi orari, le 42 impostazioni internazionali e gli elenchi delle lingue, sono in `ConsoleSettingsTables.cs`. Silverdash360 poi si riavvia, per aprire il suo schermo alle nuove dimensioni, e per una risoluzione conserva quella vecchia in `Data\display-trial.txt` per rimetterla a meno che l'avvio con la nuova non venga confermato entro 10 secondi. Riavviata da una pagina di impostazioni, torna a quella pagina attraverso la sezione Impostazioni e Impostazioni di sistema (`Data\settings-return.txt`), così B torna indietro per la stessa strada. I comandi di impostazione del system controller (lo 0x95 di Telecomando) vengono inviati senza buffer di risposta: `HalSendSMCMessage` aspetta una risposta con il kernel bloccato, e quelli non ne inviano. Il `xconfig.get <category> <setting> <size>` e lo `xconfig.av` del server di debug le leggono. `display.state` dà la modalità dell'uscita, il cavo, i flag video e le modalità accettate dallo schermo; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` imposta qualsiasi modalità per cui il kernel abbia una temporizzazione a quella frequenza, come fanno le impostazioni dello schermo (l'impostazione della risoluzione e la temporizzazione del cavo, 0x2B), dice se le sole impostazioni la danno, la mette in uso e riavvia (con `test`, chiede soltanto); `display.state` mostra la modalità forzata in vigore; `display.regs <index> [count]` legge i registri del controller dello schermo; `display.clear` cancella la modalità forzata e quella salvata.

**Aggiornamenti**: l'ultima release viene dall'API di GitHub via HTTPS, su un thread in background, e il suo `Silverdash360-Xbox360-<version>.zip` viene scaricato in `_release` nella cartella della dashboard, verificato con le dimensioni e lo SHA-256 della release, ed estratto lì. Ogni file viene poi messo al suo posto rinominandolo e quello che sostituisce viene spostato in `bak` (il sistema lo permette per un file in uso), insieme alle DLL che il `files.txt` della nuova versione non nomina, perché il runtime della console carica ogni DLL nella cartella; un errore rimette quelli vecchi. La dashboard poi si riavvia. L'`update.check`, l'`update.verify` e l'`update.install` del server di debug lo provano.

## Estenderla { #extending-it }

- **Un altro aspetto**: implementa `IDashboardShell` e aggiungilo con `ShellRegistry.Register` sotto un id; l'impostazione `Shell` lo sceglie al prossimo avvio (se non conosce l'id, si avvia l'hub). Una shell ha la sua pagina iniziale e tutte le pagine proprie che vuole, e nomina le sue sezioni per id per il server di debug e `ShellFlows`; disegna a modo suo gli elenchi in `Lists/` e apre le pagine condivise attraverso `DashboardContext`. Crea uno `ShellFlows` e indicagli quando la pagina iniziale viene mostrata e quando viene lasciata, così la schermata di benvenuto, la prova dello schermo e gli aggiornamenti vengono proposti come nell'hub. Una shell si può anche compilare a parte, come plugin: un assembly in `Shells\` accanto a `default.xex` con `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, che referenzi la build di Silverdash senza copiarla (il repository Silverdash360-Blades ne è un esempio). Le impostazioni offrono allora "Stile della dashboard"; un file chiamato `shell-hub` accanto a `default.xex` avvia l'hub qualunque cosa dica l'impostazione.
- **Una nuova sezione dell'hub**: implementa `IDashboardModule` (o deriva da `DashboardModule`) e aggiungila a `ModuleRegistry`, o chiama `ModuleRegistry.Register` prima che venga mostrato l'hub. Una sezione fornisce una vista, un'intestazione, un ordine e una legenda, e passa all'hub i bordi sinistro e destro del pad direzionale con `ForwardEdges`.
- **Una nuova impostazione di base**: aggiungi un `BasicSetting` a `BasicSettings.All` con `Since` di uno più alto del più recente. Le impostazioni la elencano, e la schermata di benvenuto si apre una volta dopo l'aggiornamento che la porta, con l'impostazione segnata come nuova.
- **Distinguere altre app dai giochi**: aggiungi un `ITitleClassifier` a `Library.Classifiers`. I classificatori vengono interpellati in ordine e vince la prima risposta.
- **Un'altra sorgente di contenuti**: implementa `IContentSource`, per esempio per elencare i pacchetti da una condivisione di rete, e passala a `Library`.
- **Una nuova vista dei titoli**: il `TileGrid` del kit accetta qualsiasi `ITileTemplate`. Il suo `RowTemplate` crea righe da una descrizione `RowData`, e il `CoverTileTemplate` di questo progetto crea copertine.
