# Utvikling { #development }

Silverdash360 er C# og XAML for Silverlight-plattformen på Xbox 360, bygget med [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK-en.

## Bygge { #building }

Du trenger det Silverlight360 trenger (se [kom i gang-veiledningen](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), inkludert en runtimeprofil (se [Runtimen](#the-runtime)). Først, én gang etter kloningen, i PowerShell:

```powershell
.\tools\Configure.ps1
```

Det finner Silverlight360: `-Sdk <folder>`, miljøvariabelen `SILVERLIGHT360`, den siste konfigurasjonen eller en klon `Silverlight360` ved siden av dette kodelageret; finnes ingen, tilbyr det å klone den der (`-CloneSdk` uten å spørre). Deretter kjører det Silverlight360s egen `tools\Configure.ps1`, som kontrollerer MSBuild, Silverlight 3 SDK og runtimeprofilen, henter XboxNGen og finner xenia-edge (eller tilbyr å laste den ned); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` og `-NonInteractive` sendes videre til det. Så laster det ned utgivelsen av [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), som pakken trenger for HTTPS, kontrollerer den mot SHA-256-summen og pakker den ut i `lib\Silverlight360.Https` (git ignorerer den). Til slutt kontrollerer det hva de andre verktøyene i dette kodelageret trenger, alt valgfritt, siden byggingen ikke trenger noe av det: Python 3.7 eller nyere for `tools\deploy.py`, `tools\screenshot.py` og testene, GitHub CLI for `tools\Release.ps1` og MkDocs for dokumentasjonen. Det det fant, lagres i `config.json` (git ignorerer den), så de andre verktøyene ikke trenger `-Sdk`; `.\tools\Configure.ps1 -Show` skriver det ut. Kjør det igjen etter at du har installert noe det melder at mangler, eller for å oppdatere XboxNGen.

Deretter:

```powershell
.\tools\Build.ps1 -Debug
```

Hvert bygg er ett av to:

- `-Debug` starter med feilsøkingsserveren på (se nedenfor) og havner i `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` og testene bruker det.
- `-Release` starter med feilsøkingsserveren av, til Innstillinger > **Feilsøkingsserver** slår den på, og havner i `src\Silverdash360\bin\Release\xbox\`. Bygg for andre er slike. `tools\Run.ps1 -Release` kjører det.

Begge kompilerer `Silverdash360.dll` til en native image, `Silverdash360.ni.dll`, med [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (slik SDK-ens `Build-XboxApp.ps1` gjør som standard; se siden om [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), så dashbordets kode kjører kompilert i stedet for gjennom runtimens IL-tolk: på en konsoll kjører ytelsestestene titalls til hundrevis av ganger raskere. Det kjører [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b eller nyere), den `tools\Configure.ps1` satte opp, i et minutt eller så, og kan ikke gjøre det mens en annen xenia-edge kjører. `-NoNGen` bygger uten bildet, raskere; den pakken kjører tolket. Bildet er usignert, noe konsollene Silverdash360 kjører på, tillater.

Et bilde er bundet til nøyaktig den `Silverdash360.dll` det ble laget fra: et som blir liggende ved siden av en nyere `Silverdash360.dll`, stopper runtimen når den starter. Et bygg har alltid et som passer, eller ingen, og `tools\deploy.py`, `tools\Run.ps1 -Install` og oppdateringen i appen gir nytt navn til eller sletter et installert bilde når det de legger inn, ikke har noe. Innstillingene viser **XboxNGen** mens bildet er lastet inn, slik lisensen til XboxNGen ber om.

`-AppOnly` skriver bare Silverdash360s egne filer, uten runtimen, men med native image, til `bin\<Debug|Release>\app\`. Bildet lages først i hele pakken, som blir værende i `bin\<Debug|Release>\xbox\`, og passer bare en runtime laget fra den samme donorappen som SDK-ens profil (Plex, slik grunnpakkens er); `-NoNGen` utelater det. `-Sdk` velger en annen SDK enn den `Configure.ps1` fant, slik miljøvariabelen `SILVERLIGHT360` gjør.

Pakken kjører som tittelen SDK-ens runtimeprofil kom fra (Plex som standard), så den startes som den appen. Feilsøkingsserveren lytter på port 4601 uten passord, og det er derfor Release-bygg har den av: slår du den på, kan hvem som helst på nettverket styre dashbordet.

## Runtimen { #the-runtime }

Silverdash360 kjører på Silverlight-plattformen som konsollens egne apper ble levert med: runtimen (`default.xex`, `xcoreclr.dll`, `agcore.dll` og resten) og rammeverkets assemblyer. De er Microsofts og donorappens, så utgivelsene på GitHub har bare Silverdash360s egne filer, og brukerne får runtimen med grunnpakken fra [Digiex-tråden](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (se [Installering](install.md)). For å bygge Silverdash360, eller for å lage grunnpakken, lager du runtimen selv fra Plex-appen for Xbox 360, versjon 0.0.0.7, pakket ut; [kom i gang-veiledningen for Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) sier hvor du får tak i den og hvordan du pakker den ut. I PowerShell i mappen Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Runtimen er mappen `runtime\plex-2015\package` som det lager, én gang for alle versjoner av Silverdash360. Et bygg setter den og filene til Silverdash360 sammen; det samme gjør det å kopiere filene i en utgivelses zip over en kopi av den mappen. Pakkens `default.xex` er plattformens, endret slik at donorappens tittel er fjernet, så den starter bare på en konsoll som kjører homebrew.

## Utgivelser { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` lager et Release-bygg av Silverdash360s egne filer (`Build.ps1 -Release -AppOnly`, de som SDK-ens `XboxAppOnly` viser), zipper dem med en `INSTALL.txt` og publiserer zip-filen på GitHub Releases med commitene siden forrige utgivelse som utgivelsesnotater. Zip-filen har ingen `default.xex`, runtime eller rammeverksassemblyer, og ingen bilder av dem: de er Microsofts og donorappens, og skriptet stopper hvis en av dem er der, så den som installerer den, legger den over grunnpakken eller en egen runtimeprofil.

Zip-filen har alltid også native image av sin `Silverdash360.dll`, som bygget lager i hele Release-pakken, og `NativeImage.txt`, runtimen bildet ble laget mot: hver av runtimens native images og `xcoreclr.dll`, med størrelsen. Grunnpakkens runtime er den (Plex). Oppdateringen i appen installerer bildet bare når filene i dashbordets mappe stemmer med oppføringen; ellers utelater den bildet, og dashbordet kjører tolket. `INSTALL.txt` sier at det skal utelates for hånd over en annen runtime.

Hver utgivelse har en høyere versjon enn den forrige, merket `v<version>`. Det er `Silverdash360Version` i `Silverdash360.csproj` når den er høyere enn forrige utgivelses, så en minor- eller major-versjon kan settes for hånd; ellers øker skriptet patch-nummeret til forrige utgivelse (eller delen som `-Bump Minor` eller `-Bump Major` angir). En ny versjon blir committet til prosjektfilen og den commiten pushet, så utgivelsen bygges og merkes fra den; alt før den må allerede være committet og pushet. Utgivelsens tittel har byggnummeret innstillingene viser. Skriptet trenger GitHub CLI (`gh`) pålogget. `-DryRun` viser versjonen, bygger zip-filen og viser notatene, uten å committe, pushe eller publisere. `-Highlight 'Huge performance improvements'` legger linjer øverst i notatene, over commitene; oppdateringsskjermen viser de første linjene i notatene. `-NotesFile <file>` bruker en Markdown-fil med notater skrevet for dashbordets brukere i stedet for commitene; oppdateringsskjermen viser de første 12 linjene som ren tekst, så sett det viktigste først, én linje hver.

`.\tools\Release.ps1 -Console` lager grunnpakken som [Digiex-tråden](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) tilbyr, og gir ikke ut noe: hele Release-pakken, runtimen inkludert, i en mappe `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) til å kopiere til konsollen. Den har donorappens og Microsofts filer, så den legges ut på Digiex i stedet for på GitHub. Ved siden av mappen har den `install_updates.cmd` og `install_updates.command` (`tools\package`), som laster ned den nyeste utgivelsen fra GitHub og legger filene i mappen slik dashbordets egen oppdatering gjør: kontrollert mot SHA-256 fra GitHub, uten `INSTALL.txt`, og uten de native imagene over en annen runtime enn den `NativeImage.txt` oppgir.

## Dokumentasjonen { #the-documentation }

Dette nettstedet er mappen `docs`, bygget med [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). En push til `master` som endrer den, publiserer den til GitHub Pages (`.github/workflows/docs.yml`). For å forhåndsvise den:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Feilsøkingsserver og tester { #debug-server-and-tests }

Mens feilsøkingsserveren er på (fra starten i et Debug-bygg; i et Release-bygg når Innstillinger > **Feilsøkingsserver** slår den på), tar den imot kommandoer på TCP-port 4601, én per linje, og svarer med en linje JSON: hva biblioteket inneholder, konsollens funksjoner kalt direkte, minne, loggen, hva som er på skjermen, knappetrykk, bildefrekvenser og ytelsestester av dashbordets eget arbeid. Innstillingene viser adressen. Innstillingen lagres, så et bygg som legges over et der den er på, starter med den på; den har ikke noe passord, så hvem som helst på nettverket kan styre dashbordet mens den er på.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Den første kjører API-, funksjons- og ytelsestestene mot konsollen og kan sammenligne ytelsen med en tidligere kjøring; den andre er et skall for å skrive kommandoer. Se [tests/README.md](../tests/README.md) for kommandoene, protokollen og hvordan du legger til tester.

For å legge et nytt bygg på konsollen og starte det, over dashbordets egen FTP-server og feilsøkingsserveren:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Det finner ut hvor dashbordet kjører fra (ellers `/Hdd1/Apps/Silverdash360`), laster bare opp filene som er endret, starter det nye bygget gjennom en mellomlagringsmappe så ingen fil som kjører, blir overskrevet, kontrollerer at det kom opp, og kjører testene som er oppgitt etter `--`. Se [Deploying a build](../tests/README.md#deploying-a-build).

## Kjøre i xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` gir xenia en egen innholdsmappe, så dashbordet kan prøves på et kjent sett med pakker uten å røre xenias (se [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Dashbordet trenger XAM-funksjonene nedenfor, som xenia-edge ikke har ennå; de ligger på grenen `pr-dashboard-content`, og skal foreslås for xenia-edge.

| Funksjon | Hva dashbordet bruker den til |
|---|---|
| `XamContentAggregateCreateEnumerator` | Alle pakker for alle titler, slik konsollens dashbord viser dem |
| `XamContentGetMetaDataInternal` | Navnene, beskrivelsen og bildene i et pakkehode |
| `XamContentLaunchImageInternalEx` | Starte en pakke |

xenias harddisk har bare mappen `Content`, så et bygg som kjøres fra `bin\Debug\xbox`, kan ikke lagre biblioteket, bildene eller loggene sine. For at det skal lagre dem, installerer du det under innholdsmappen: `-Install` kopierer bygget til `<ContentRoot>\Silverdash360` og kjører det derfra, der dashbordet finner seg selv som `/Hdd1/Content/Silverdash360` og lagrer dataene sine i `Data` ved siden av. `-Fresh` sletter den `Data` først, som ved en ny installasjon.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Skjermbilder til dokumentasjonen { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tar dokumentasjonens skjermbilder fra et dashbord som kjører; `tools/Screenshots.ps1` gjør det i xenia, ett språk om gangen, som en konsoll satt til det språket og et land som snakker det, med titlene i testbiblioteket:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

De engelske er `docs/images/<name>.webp`, andre `<name>.<language>.webp`, som dokumentasjonens sider på det språket viser ([Oversette dokumentasjonen](translating.md#translating-the-docs)).

### Testbiblioteket { #the-test-library }

For å prøve brukergrensesnittet med et bibliotek av hvilken som helst størrelse der lite er installert, som i xenia, har Debug-bygg et testbibliotek: oppdiktede pakker for ekte titler, vist sammen med konsollens egne. Hyllene, filtrene, søket, lagringen og tittelsidene behandler dem som ekte pakker, og omslagsbildene og informasjonen kommer fra x360db og xdb etter tittel-ID, slik for alle titler. Ingen av dem ligger på en stasjon, så å starte en sier bare at den er i testbiblioteket, og de lagres ikke i bibliotekshurtigbufferen.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (eller feilsøkingsserverens `library.test`, også på en konsoll) tar hvor mange titler av hver type: Xbox 360-spill, Arcade, Indie og XNA, spill for original Xbox og apper, opptil 50 av hver her, eller `all` for alle, omtrent 7000, eller `off`. `library.test` leser biblioteket på nytt med en gang. I xenia, hold deg til 300 eller så av hver type: med flere stopper xenia med "Overflowed stackpoints" mens biblioteket leses, noe en konsoll ikke gjør (den viser 1000 av hver type, omtrent 3800 titler, ved siden av sine egne). De 12 første spillene har hvert et spilltillegg, en titteloppdatering og et lagret spill, for innholdet på tittelsiden. De ligger på en egen lagringsenhet, **Testbibliotek** i hyllenes alternativer.

Titlene er `tests/library/TestLibrary.tsv`, som `tools/test_library.py` lager: Xbox 360-spillene fra x360dbs `games.json`, spillene for original Xbox fra xdb, og appene fra en utpakket appdump (`--apps <folder>`, hver apps mappe med `default.xex`, lest med xextool). Kjør det på nytt for å oppdatere titlene.

For å logge på en profil ved oppstart sender du `--logged_profile_slot_0_xuid=<offline XUID>` i `-ExtraArgs`; xenia tar vare på flaggene det får, i konfigurasjonen sin, så fjern den linjen der for å starte uten noen pålogget igjen. Å logge på og av mens dashbordet kjører, gjøres i Profile-menyen i xenia.

Dashbordet skriver hva det gjør, til xenias logg som `(DbgPrint) [Silverdash] ...`. For FTP-serveren, kjør med `--systemlink_transport=off` (for eksempel `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): ellers bærer xenias System Link-emulering dashbordets sockets, og ingenting lytter på PC-en. xenia flytter port 21 til 10021, og harddisken har bare mappen `Content` der.

## Slik fungerer det { #how-it-works }

Alt er C#. Konsollens egne funksjoner kalles med `DllImport` etter ordinal, med strukturer sendt som festede big-endian-buffere: `NativeBuffer` og `BigEndian`, fra Silverlight360s felles bibliotek, Silverlight360.Common ([dokumentasjonen](https://digiex.github.io/Silverlight360/common-library/)), som SDK-ens bygg refererer til og pakker ved siden av `Silverdash360.dll`, med sin egen native image.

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

Biblioteket leses slik konsollens dashbord leser det:

1. **Innhold**: `XamContentAggregateCreateEnumerator` over alle titler, for felles innhold og for den påloggede profilen, som returnerer `XCONTENT_DATA_INTERNAL`-oppføringer på 0x200 byte: av alle typer ved første oppstart eller en full oppdatering, ellers av typene som starter spill og apper (se nedenfor).
2. **Metadata**: `XamContentGetMetaDataInternal` per pakke, for navn, beskrivelse, utgiver, versjon, størrelse og miniatyrbilder.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` for gamerkortet, `XamUserCreateTitlesPlayedEnumerator` og `XamUserCreateAchievementEnumerator`, og `XamReadTile` for spillfliser og gamerbilder.
4. **Oppstart**: `XamContentLaunchImageInternalEx` med pakkens oppføring, etter en kontroll av at den ikke er delvis nedlastet eller skadet. En kjørbar fil fra en mappe Apps eller Games starter med `XamLoaderLaunchTitleEx` og flagg 0, med mappen sin som stasjonen D:.
5. **FTP**: konsollens Winsock (`Socket`: `Services/NetSockets.cs`) på egne tråder, og kjernens filkall på stasjonenes enhetsstier.

`LibraryCache` lagrer oppføringene og metadataene fra hodene i mappen `Data` i mappen dashbordet er installert i: konsollens pakker og de kjørbare filene i Apps og Games, de samme uansett hvem som er pålogget, i `library.bin`, og hver profils egne pakker (lagrede spill og temaer) i `Profiles\<offline XUID>.bin`. En pakke hører til profilen når profilens oppramsing fant den, uansett hva XUID-en i oppføringen sier. Ved oppstart vises det lagrede biblioteket først, konsollens pakker med den påloggede profilens. Deretter vises bare typene som starter spill og apper, med plateinstallasjoner og temaer, på nytt: på en konsoll koster hver type som vises, over 2 s uansett hvor få pakker den har, pluss omtrent 16 ms per pakke, og de er noen hundre av tusenvis. De ni typene vises samtidig, én tråd hver, siden konsollens oppramsinger overlapper: 25 s etter hverandre, 13 s samtidig (feilsøkingsserverens `library.types` tar tiden på begge). Spilltillegg, lagrede spill, avatarelementer, videoer og resten forblir slik de ble lagret; en tittels side viser den tittelens pakker på nytt (et spilltillegg som inneholder en app, slik Air Band gjør, beholder det som ble funnet i det), og **Oppdater biblioteket** i innstillingene viser alt. Bare pakker filene ikke kjenner, får hodene sine lest. Når ingen er pålogget, vises bare konsollens. Når en profil logger på eller av fra guiden, endres bare profilens del: den nye profilens fil og oppramsing leses, titlene den og den gamle profilen berører, bygges på nytt (eller kopieres, når bare spillstatistikken og de lagrede spillene endres), og konsollens pakker forblir som de er. En pålogging under en oppdatering setter oppdateringen på pause til profilen vises. Feilsøkingsserverens `library.profile` tar tiden på det steg for steg og kontrollerer det mot en hel oppbygging. Lesingen av biblioteket, bildene og Marketplace tar pause mens brukeren beveger seg (`UiIdle`), og en lagring skrives til en ny fil før den gamle erstattes, så det å starte et spill midt i ikke gjør at den går tapt.

**Temaer**: temaet som er i bruk, lagres per profil i `Data\CurrentTheme\<offline XUID>`: bakgrunnsbildene og fargene som er regnet ut fra det første, med `theme.txt` som oppgir temaet (`package:<title>/<file>` eller `builtin:<n>`). En oppstart leser bare profilens temavalg; når det oppgir det lagrede temaet, kommer bakgrunnsbildene og fargene derfra, uten at pakken monteres eller et bakgrunnsbilde analyseres på nytt. Temafiler endres ikke, så navnet er alt som sammenlignes. Listen over de innebygde temaene leses fra DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` på en konsoll) bare når temavelgeren vil ha den. Et bildetema laget i Xbox-dashbordet lagrer bakgrunnsbildet sitt som rå piksler i stedet for en JPEG: ` RGB`, bredden og høyden som big-endian-ord, deretter røde, grønne og blå byte én rad om gangen; `WallpaperImage` gjør dem om til pikslene i en `WriteableBitmap` i bakgrunnen. Temaet som er valgt, er også per profil, og for ingen pålogget, i `Data\ThemeChoice\<offline XUID or Nobody>.txt`; en uten valg følger temaet i Xbox-dashbordet, som for ingen pålogget er Silverdashs eget utseende. Temaer fra redigeringen lagres per profil i `Data\CustomTheme` og, lagret for alle, i `Data\SavedThemes`.

**Medier**: plattformens spiller spiller bare av fra en URI, så dashbordet serverer en fil på en stasjon til den over HTTP på selve konsollen (port 4602, med en nøkkel som lages ved hver oppstart, i hver URL). Filene på en medieserver går gjennom den samme serveren, siden spilleren ikke spiller av fra en annen maskin. Medieservere blir funnet med et SSDP-søk og bla gjennom via ContentDirectory; `tests/dlna_server.py` er en liten en til å prøve det med.

**Bilder** (`Services/MarketplaceArt.cs`): omslagsbildet, bakgrunnen, banneret og flisen kommer først fra [x360db](https://github.com/xenia-manager/x360db), dets egne kopier på GitHub Pages (`titles/<title ID>/artwork/`; et spill for original Xbox under Xbox Originals-utgivelsen, slik Marketplace har den), lagret som `Data\Art\<title ID>\x360db-<file>`, for det som ikke allerede er lagret fra Marketplace (bilder lagret derfra blir værende). Omslagsbildet til et spill for original Xbox som x360db ikke har, kommer fra [xdb](https://github.com/xemu-project/xdb), miniatyren på 256 ganger 365 av omslaget (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, så 4D530002 er `MS/002`), under spillets egen ID, lagret som `xdb-boxartlg.jpg`; uten dem, og for skjermbilder, fra Xbox Marketplace (`download.xbox.com` og katalogen, over HTTP). Informasjonen om en tittel (navnet, beskrivelsen, sjangeren, utvikleren, utgiveren og utgivelsesdatoen) kommer også fra x360dbs `info.json`, lagret som `x360db-info.json`, og fra katalogen bare for en tittel x360db ikke har. GitHub serverer bare HTTPS. Plattformens `HttpWebRequest` kan HTTPS, men bare med konsollens gamle sertifiseringsinstanser (den når `api.github.com` og GitHub Pages i dag, ikke `github.com` eller `example.com`) og på UI-tråden, så det går gjennom [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl på Mbed TLS med TLS 1.2 og 1.3, som `https360.dll` ved siden av `default.xex` med `cacert.pem`, Mozillas rotsertifikater, kalt gjennom `HttpsClient` i `Silverlight360.Https.dll`, som prosjektet refererer til. Appen starter det med en heap på 16 MB (`App.xaml.cs`), ikke bibliotekets 96 MB. `tools\Configure.ps1` laster dem ned fra utgivelsen på GitHub, kontrollert mot SHA-256-summen, til `lib/Silverlight360.Https` (git ignorerer den); en nyere utgivelse er en endring av `$httpsVersion` og `$httpsSha256` der. Det lastes inn på 0x8D000000, en base som er ledig i prosessen til en Silverlight-app på konsollen. En fil en kilde ikke har, etterlater en `.missing`-markør, som spørres om igjen etter 7 dager, og en kilde som ikke kan nås, blir latt være i 2 minutter uten å holde igjen den andre. Feilsøkingsserverens `net.https <url>` gjør en forespørsel gjennom Silverlight360.Https. `net.dropin` registrerer drop-in-en til Silverlight360.Https (`HttpsRequestCreator`) for `https://` til dashbordet starter på nytt, så `net.fetch` (en `HttpWebRequest`) og `net.webclient` (en `WebClient` GET, eller med en body en POST) går gjennom den; dashbordet selv registrerer den ikke.

**Systeminnstillinger** (`Services/ConsoleSettings.cs`): konsollinnstillingene i Xbox-dashbordet (dash 2.0.17559) lest og skrevet slik det gjør: XConfig-innstillinger gjennom `ExGetXConfigSetting`/`ExSetXConfigSetting` (brukerkategori 3, Xbox-kategori 7), alternativene til skjermdriveren (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` og systemkontrolleren for fjernkontrollen. Nettverksinnstillinger (`Services/NetworkSettings.cs`, `Native/XNet.cs`) går gjennom nettverkskonfigurasjonen i xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, deretter `XnpConfig`; xam lagrer den kryptert i XConfig-kategori 5) og alternativene til den trådløse adapteren (`XNetGetOpt`/`XNetSetOpt`); Nettverksstatistikk måler med konsollens sockets, et UDP-ekko til `x1ds.xboxlive.com:3074`, en opplasting til `networktest.xboxlive.com` og en HTTP-nedlasting fra `speedtest.xboxlive.com`, slik Xbox-dashbordet gjør. Systeminformasjon (`Services/SystemInfo.cs`) leser serienummeret og konsoll-ID-en med `XeKeysGetKey`/`XeKeysGetConsoleID`, kjernens versjoner fra eksportene, og støttekodene slik Xbox-dashbordet bygger dem, unntatt E og P: `XamPackageManagerGetAuthoritativeManifestVersion` får konsollen til å krasje når en app kaller den, så de to utelates. For en HDMI- eller DVI-skjerm legger oppløsningslisten til modusene `VdEnumerateVideoModes` gir, men den kaller tilbake til administrert kode, noe konsollens runtime nekter (xenias skjerm kommer aldri så langt); HDTV-listen vises i stedet. En oppløsning registreres med `VdSetDisplayModeOverride` til skjermens neste oppstart. Listene, de 83 tidssonene, 42 nasjonale innstillingene og språklistene, ligger i `ConsoleSettingsTables.cs`. Xbox-dashbordet tar en skjerminnstilling i bruk ved å tilbakestille sin egen skjerm; Silverdash360 starter på nytt i stedet, og for en oppløsning lagrer det den gamle i `Data\display-trial.txt` for å sette den tilbake med mindre oppstarten i den nye bekreftes innen 10 sekunder. Startet på nytt fra en innstillingsside, går det tilbake til den siden gjennom delen Innstillinger og Systeminnstillinger (`Data\settings-return.txt`), så B kommer tilbake samme vei. Systemkontrollerens set-kommandoer (0x95 for Fjernkontroll) sendes uten svarbuffer: `HalSendSMCMessage` venter på et svar mens kjernen holdes, og de sender ikke noe. Feilsøkingsserverens `xconfig.get <category> <setting> <size>` og `xconfig.av` leser dem.

**Oppdateringer**: den nyeste utgivelsen kommer fra GitHubs API over HTTPS gjennom Silverlight360.Https (se **Bilder**), på en bakgrunnstråd, og zip-filen fra utgivelsens nedlasting, med omdirigeringen til GitHubs fillagring fulgt. 0.1.4 og eldre henter gjennom plattformens `HttpWebRequest`, som når GitHubs API med konsollens egne sertifiseringsinstanser; Silverlight360.Https holder oppdateringene i gang hvis GitHubs sertifikater flyttes til en instans konsollen ikke kjenner. Zip-filen kontrolleres mot utgivelsens størrelse og SHA-256, filene skrives ved siden av dashbordets som `.new`, hver fil som kjører, får nytt navn til `.old` (systemet tillater det for en fil som er i bruk), og den nye legges på plassen; en feil legger de gamle tilbake. En utgivelses native image legges bare inn over runtimen som `NativeImage.txt` oppgir; uten den gir oppdateringen også en installert `Silverdash360.ni.dll` nytt navn til `.old`, og dashbordet kjører tolket. Dashbordet starter på nytt, og neste oppstart sletter `.old`-filene. Debug-bygg ser ikke etter av seg selv; feilsøkingsserverens `update.check`, `update.verify` og `update.install` tester det.

## Utvide det { #extending-it }

- **En ny del i huben**: implementer `IDashboardModule` (eller arv fra `DashboardModule`), og legg den til i `ModuleRegistry`, eller kall `ModuleRegistry.Register` før huben vises. En del gir en visning, en overskrift, en rekkefølge og en knappeforklaring, og gir venstre og høyre kant av styrekrysset til huben med `ForwardEdges`.
- **En ny grunnleggende innstilling**: legg til en `BasicSetting` i `BasicSettings.All` med `Since` én høyere enn den nyeste. Innstillingene viser den, og velkomstskjermen åpnes én gang etter oppdateringen som har den, med den merket ny.
- **Skille flere apper fra spill**: legg til en `ITitleClassifier` i `Library.Classifiers`. Klassifikatorene spørres i rekkefølge, og det første svaret vinner.
- **En annen innholdskilde**: implementer `IContentSource`, for eksempel for å vise pakker fra en nettverksressurs, og send den til `Library`.
- **En ny visning av titler**: `TileGrid` tar hvilken som helst `ITileTemplate`. `RowTemplate` lager rader fra en `RowData`-beskrivelse, og `CoverTileTemplate` lager omslag.
