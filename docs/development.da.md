# Udvikling { #development }

Silverdash360 er C# og XAML til Xbox 360's Silverlight-platform, bygget med [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK'et.

## Byg det { #building }

Du skal bruge det, Silverlight360 skal bruge (se dens [kom i gang-vejledning](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), herunder en runtime-profil (se [Runtimen](#the-runtime)). Først, én gang efter kloning, i PowerShell:

```powershell
.\tools\Configure.ps1
```

Den finder Silverlight360: `-Sdk <folder>`, miljøvariablen `SILVERLIGHT360`, den sidste konfiguration eller en klon `Silverlight360` ved siden af dette repository; uden nogen af dem tilbyder den at klone den der (`-CloneSdk` uden at spørge). Derefter kører den Silverlight360's egen `tools\Configure.ps1`, som tjekker MSBuild, Silverlight 3 SDK og runtime-profilen, henter XboxNGen og finder xenia-edge (eller tilbyder at downloade det); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` og `-NonInteractive` gives videre til den. Så downloader den udgivelsen af [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), som pakken skal bruge til HTTPS, tjekker den mod dens SHA-256 og pakker den ud i `lib\Silverlight360.Https` (git ignorerer den). Til sidst tjekker den, hvad dette repositorys andre værktøjer skal bruge, alt sammen valgfrit, da bygning ikke kræver noget af det: Python 3.7 eller nyere til `tools\deploy.py`, `tools\screenshot.py` og testene, GitHub CLI til `tools\Release.ps1` og MkDocs til dokumentationen. Det, den fandt, skrives i `config.json` (git ignorerer den), så de andre værktøjer ikke skal have `-Sdk`; `.\tools\Configure.ps1 -Show` udskriver det. Kør den igen efter at have installeret noget, den melder mangler, eller for at opdatere XboxNGen.

Derefter:

```powershell
.\tools\Build.ps1 -Debug
```

Hvert build er et af to:

- `-Debug` starter med fejlfindingsserveren slået til (se nedenfor) og ender i `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` og testene bruger det.
- `-Release` starter med fejlfindingsserveren slået fra, indtil Indstillinger > **Fejlfindingsserver** slår den til, og ender i `src\Silverdash360\bin\Release\xbox\`. Builds til andre er disse. `tools\Run.ps1 -Release` kører det.

Begge kompilerer `Silverdash360.dll` til et native image, `Silverdash360.ni.dll`, med [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (som SDK'ets `Build-XboxApp.ps1` gør som standard; se dens side om [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), så dashboardets kode kører kompileret i stedet for gennem runtimens IL-fortolker: på en konsol kører dens benchmarks ti til hundreder af gange hurtigere. Det kører [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b eller nyere), det, `tools\Configure.ps1` satte op, i et minut eller deromkring, og kan ikke, mens en anden xenia-edge kører. `-NoNGen` bygger uden imaget, hurtigere; den pakke kører fortolket. Imaget er ikke signeret, hvilket de konsoller, Silverdash360 kører på, tillader.

Et image er bundet til præcis den `Silverdash360.dll`, det blev lavet ud fra: et, der ligger ved siden af en nyere `Silverdash360.dll`, stopper runtimen, når den starter. Et build har altid et, der passer, eller intet, og `tools\deploy.py`, `tools\Run.ps1 -Install` og opdateringen i appen omdøber eller sletter et installeret image, når det, de lægger ind, ikke har et. Indstillingerne viser **XboxNGen**, mens imaget er indlæst, som XboxNGens licens beder om.

`-AppOnly` skriver kun Silverdash360's egne filer, uden runtimen, men med det native image, i `bin\<Debug|Release>\app\`. Imaget laves først i hele pakken, som forbliver i `bin\<Debug|Release>\xbox\`, og passer kun til en runtime, der er lavet ud fra den samme donorapp som SDK'ets profil (Plex', som basispakkens er); `-NoNGen` udelader det. `-Sdk` vælger et andet SDK end det, `Configure.ps1` fandt, ligesom miljøvariablen `SILVERLIGHT360` gør.

Pakken kører som den titel, SDK'ets runtime-profil kom fra (Plex som standard), så den startes som den app. Fejlfindingsserveren lytter på port 4601 uden adgangskode, og derfor lader Release-builds den være slået fra: slår man den til, kan alle på netværket styre dashboardet.

## Runtimen { #the-runtime }

Silverdash360 kører på den Silverlight-platform, konsollens egne apps blev leveret med: runtimen (`default.xex`, `xcoreclr.dll`, `agcore.dll` og resten) og dens framework-assemblies. De er Microsofts og donorappens, så GitHub-udgivelser har kun Silverdash360's egne filer, og brugerne får runtimen med basispakken fra [Digiex-tråden](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (se [Installation](install.md)). For at bygge Silverdash360, eller for at lave basispakken, laver du selv runtimen ud fra Plex-appen til Xbox 360, version 0.0.0.7, udpakket; [Silverlight360s kom i gang-vejledning](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) siger, hvor du får den, og hvordan du pakker den ud. I PowerShell i mappen Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Runtimen er den mappe `runtime\plex-2015\package`, den laver, én gang for alle versioner af Silverdash360. Et build sætter den og Silverdash360's filer sammen; det samme gør det at kopiere filerne fra en udgivelses zip oven i en kopi af den mappe. Pakkens `default.xex` er platformens, ændret til at droppe donorappens titel, så den kun starter på en konsol, der kører homebrew.

## Udgivelser { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` laver et Release-build af Silverdash360's egne filer (`Build.ps1 -Release -AppOnly`, dem, SDK'ets `XboxAppOnly` viser), zipper dem med en `INSTALL.txt` og udgiver zip-filen på GitHub Releases med commits siden sidste udgivelse som noter. Zip-filen har ingen `default.xex`, runtime eller framework-assemblies, og heller ingen images af dem: de er Microsofts og donorappens, og scriptet stopper, hvis en af dem er der, så den, der installerer den, lægger den oven i basispakken eller en runtime-profil, vedkommende selv har lavet.

Zip-filen har også altid det native image af sin `Silverdash360.dll`, som buildet laver i hele Release-pakken, og `NativeImage.txt`, den runtime, imaget blev lavet mod: hvert af runtimens native images og `xcoreclr.dll`, med størrelse. Basispakkens runtime er den (Plex'). Opdateringen i appen installerer kun imaget, når filerne i dashboardets mappe passer til optegnelsen; ellers udelader den imaget, og dashboardet kører fortolket. `INSTALL.txt` siger, at man skal udelade det i hånden over en anden runtime.

Hver udgivelse har en højere version end den forrige, tagget `v<version>`. Det er `Silverdash360Version` i `Silverdash360.csproj`, når den er højere end den sidste udgivelses, så en minor- eller major-version kan sættes i hånden; ellers hæver scriptet den sidste udgivelses patchnummer (eller den del, `-Bump Minor` eller `-Bump Major` angiver). En ny version committes til projektfilen, og den commit pushes, så udgivelsen bygges og tagges ud fra den; alt før den skal allerede være committet og pushet. Udgivelsens titel har det buildnummer, indstillingerne viser. Scriptet kræver, at GitHub CLI (`gh`) er logget på. `-DryRun` viser versionen, bygger zip-filen og viser noterne uden at committe, pushe eller udgive. `-Highlight 'Huge performance improvements'` sætter linjer øverst i noterne, over commits; opdateringsskærmen viser noternes første linjer. `-NotesFile <file>` bruger en Markdown-fil med noter skrevet til dashboardets brugere i stedet for commits; opdateringsskærmen viser dens første 12 linjer som almindelig tekst, så skriv det vigtigste først, en linje for hver.

`.\tools\Release.ps1 -Console` laver den basispakke, som [Digiex-tråden](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) tilbyder, og udgiver intet: hele Release-pakken, runtime inklusive, i en mappe `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) til at kopiere til konsollen. Den har donorappens og Microsofts filer, så den lægges på Digiex frem for på GitHub. Ved siden af mappen har den `install_updates.cmd` og `install_updates.command` (`tools\package`), som downloader den nyeste GitHub-udgivelse og lægger dens filer i mappen, som dashboardets egen opdatering gør: kontrolleret mod GitHubs SHA-256, uden `INSTALL.txt` og uden de native images over en anden runtime end den, `NativeImage.txt` angiver.

## Dokumentationen { #the-documentation }

Dette websted er mappen `docs`, bygget med [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Et push til `master`, der ændrer den, udgiver den på GitHub Pages (`.github/workflows/docs.yml`). For at se den først:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Fejlfindingsserver og test { #debug-server-and-tests }

Mens fejlfindingsserveren er slået til (fra starten i et Debug-build; i et Release-build når Indstillinger > **Fejlfindingsserver** slår den til), tager den imod kommandoer på TCP-port 4601, en linje hver, og svarer med en linje JSON: hvad biblioteket indeholder, konsollens funktioner kaldt direkte, hukommelse, loggen, hvad der er på skærmen, knaptryk, billedhastigheder og benchmarks af dashboardets eget arbejde. Indstillingerne viser dens adresse. Indstillingen gemmes, så et build, der lægges oven i et, der har den slået til, starter med den slået til; den har ingen adgangskode, så alle på netværket kan styre dashboardet, mens den er slået til.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Den første kører API-, funktions- og ydelsestestene mod konsollen og kan sammenligne ydelsen med en tidligere kørsel; den anden er en shell til at skrive kommandoer i. Se [tests/README.md](../tests/README.md) for kommandoerne, protokollen og hvordan man tilføjer test.

For at lægge et nyt build på konsollen og starte det, over dashboardets egen FTP-server og fejlfindingsserveren:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Den finder ud af, hvor dashboardet kører fra (ellers `/Hdd1/Apps/Silverdash360`), uploader kun de filer, der er ændret, starter det nye build gennem en mellemliggende mappe, så ingen kørende fil overskrives, tjekker, at det kom op, og kører de test, der er angivet efter `--`. Se [Deploying a build](../tests/README.md#deploying-a-build).

## Kør i xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` giver xenia sin egen indholdsmappe, så dashboardet kan prøves på et kendt sæt pakker uden at røre xenias (se [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Dashboardet skal bruge XAM-funktionerne nedenfor, som xenia-edge ikke har endnu; de ligger på branchen `pr-dashboard-content` og skal foreslås til xenia-edge.

| Funktion | Hvad dashboardet bruger den til |
|---|---|
| `XamContentAggregateCreateEnumerator` | Hver pakke til hver titel, som konsollens dashboard viser dem |
| `XamContentGetMetaDataInternal` | En pakkeheaders navne, beskrivelse og billeder |
| `XamContentLaunchImageInternalEx` | Start af en pakke |

xenias harddisk har kun sin mappe `Content`, så et build, der køres fra `bin\Debug\xbox`, kan ikke gemme sit bibliotek, sine billeder eller logfiler. For at få det til at gemme dem skal det installeres under indholdsmappen: `-Install` kopierer buildet til `<ContentRoot>\Silverdash360` og kører det derfra, hvor dashboardet finder sig selv som `/Hdd1/Content/Silverdash360` og gemmer sine data i `Data` ved siden af. `-Fresh` sletter den `Data` først, som en ny installation.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Skærmbilleder til dokumentationen { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tager dokumentationens skærmbilleder fra et kørende dashboard; `tools/Screenshots.ps1` gør det i xenia, ét sprog ad gangen, som en konsol indstillet til det sprog og et land, der taler det, med testbibliotekets titler:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

De engelske er `docs/images/<name>.webp`, andre `<name>.<language>.webp`, som dokumentationens sider på det sprog viser ([Oversæt dokumentationen](translating.md#translating-the-docs)).

### Testbiblioteket { #the-test-library }

For at prøve brugerfladen med et bibliotek af enhver størrelse, hvor der er lidt installeret, som i xenia, har Debug-builds et testbibliotek: opdigtede pakker til rigtige titler, vist sammen med konsollens egne. Hylderne, filtrene, søgning, lager og titelsider behandler dem som rigtige pakker, og deres omslagsbilleder og oplysninger kommer fra x360db og xdb efter titel-id, som enhver titels gør. Intet af dem ligger på et drev, så at starte et siger kun, at det er i testbiblioteket, og de gemmes ikke i bibliotekets cache.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (eller fejlfindingsserverens `library.test`, også på en konsol) tager, hvor mange titler af hver slags: Xbox 360-spil, Arcade, Indie og XNA, spil til original Xbox og apps, op til 50 af hver her, eller `all` for dem alle, omkring 7.000, eller `off`. `library.test` læser biblioteket igen med det samme. I xenia skal du holde dig til omkring 300 af hver slags: med flere stopper xenia med "Overflowed stackpoints", mens biblioteket læses, hvilket en konsol ikke gør (den viser 1.000 af hver slags, omkring 3.800 titler, ved siden af sine egne). De første 12 spil har hver en tilføjelse, en titelopdatering og et gemt spil, til titelsidens indhold. De ligger på deres eget lagerenhed, **Testbibliotek** i hyldernes indstillinger.

Titlerne er `tests/library/TestLibrary.tsv`, som `tools/test_library.py` laver: Xbox 360-spillene fra x360db's `games.json`, spillene til original Xbox fra xdb og apps fra et udpakket app-dump (`--apps <folder>`, hver apps mappe med sin `default.xex`, læst med xextool). Kør den igen for at opdatere titlerne.

For at logge en profil på ved starten skal du give `--logged_profile_slot_0_xuid=<offline XUID>` i `-ExtraArgs`; xenia gemmer de flag, den får, i sin konfiguration, så ryd den linje der for igen at starte uden nogen logget på. Log på og af, mens dashboardet kører, sker i xenias Profile-menu.

Dashboardet skriver, hvad det gør, til xenias log som `(DbgPrint) [Silverdash] ...`. Til FTP-serveren skal du køre med `--systemlink_transport=off` (for eksempel `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): ellers bærer xenias System Link-emulering dashboardets sockets, og intet lytter på pc'en. xenia flytter port 21 til 10021, og harddisken har kun sin mappe `Content` der.

## Sådan virker det { #how-it-works }

Alt er C#. Konsollens egne funktioner kaldes med `DllImport` efter ordinal, med strukturer givet som fastlåste big-endian-buffere: `NativeBuffer` og `BigEndian`, fra Silverlight360's fælles bibliotek, Silverlight360.Common ([dets dokumentation](https://digiex.github.io/Silverlight360/common-library/)), som SDK'ets build refererer til og pakker ved siden af `Silverdash360.dll`, med sit eget native image.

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

Biblioteket læses, som konsollens dashboard læser det:

1. **Indhold**: `XamContentAggregateCreateEnumerator` over alle titler, for fælles indhold og for den profil, der er logget på, som returnerer `XCONTENT_DATA_INTERNAL`-poster på 0x200 byte: af alle typer ved en første start eller en fuld opdatering, ellers af de typer, der starter spil og apps (se nedenfor).
2. **Metadata**: `XamContentGetMetaDataInternal` pr. pakke, for navne, beskrivelse, udgiver, version, størrelse og miniaturer.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` til gamerkortet, `XamUserCreateTitlesPlayedEnumerator` og `XamUserCreateAchievementEnumerator`, og `XamReadTile` til spilfelter og gamerbilleder.
4. **Start**: `XamContentLaunchImageInternalEx` med pakkens post, efter at det er tjekket, at den ikke er delvist downloadet eller beskadiget. En eksekverbar fil fra en mappe Apps eller Games starter med `XamLoaderLaunchTitleEx` og flag 0, med sin mappe som drevet D:.
5. **FTP**: konsollens Winsock (.NET `Socket`, `Services/NetSockets.cs`) på sine egne tråde, og kernens filkald på drevenes enhedsstier.

`LibraryCache` gemmer posterne og headernes metadata i mappen `Data` i den mappe, dashboardet er installeret i: konsollens pakker og eksekverbare filer i Apps og Games, de samme, uanset hvem der er logget på, i `library.bin`, og hver profils egne pakker (dens gemte spil og temaer) i `Profiles\<offline XUID>.bin`. En pakke er profilens, når profilens optælling fandt den, uanset hvad dens posts XUID siger. Ved en start vises det gemte bibliotek først, konsollens pakker med den påloggede profils. Derefter vises kun de typer, der starter spil og apps, med diskinstallationer og temaer, igen: på en konsol koster hver type, der vises, over 2 s, uanset hvor få pakker den har, plus omkring 16 ms pr. pakke, og de er nogle hundrede af tusinder. De ni typer vises på én gang, en tråd hver, da konsollens optællinger overlapper: 25 s efter hinanden, 13 s på én gang (fejlfindingsserverens `library.types` tager tid på begge). Tilføjelser, gemte spil, avatarelementer, videoer og resten forbliver som gemt; en titels side viser den titels pakker igen (en tilføjelse, der indeholder en app, som Air Band gør, beholder det, der blev fundet i den), og **Opdater bibliotek** i indstillingerne viser alt. Kun pakker, som filerne ikke kender, får deres headere læst. Når ingen er logget på, vises kun konsollens. En profil, der logger på eller af fra guiden, ændrer kun profilens del: den nye profils fil og optælling læses, de titler, den og den gamle profil berører, bygges igen (eller kopieres, når kun deres spillestatistik og gemte spil ændres), og konsollens pakker forbliver, som de er. Et logon under en opdatering sætter opdateringen på pause, indtil profilen vises. Fejlfindingsserverens `library.profile` tager tid på det trin for trin og tjekker det mod et helt build. Læsning af biblioteket, billederne og Marketplace holder pause, mens brugeren bevæger sig (`UiIdle`), og en gemning skrives til en ny fil, før den gamle erstattes, så det at starte et spil midt i ikke mister den.

**Temaer**: det tema, der er i brug, gemmes pr. profil i `Data\CurrentTheme\<offline XUID>`: dets baggrunde og de farver, der er udregnet ud fra den første, med `theme.txt`, der navngiver temaet (`package:<title>/<file>` eller `builtin:<n>`). En start læser kun profilens temavalg; når det navngiver det gemte tema, kommer baggrundene og farverne derfra, uden at pakken monteres, eller en baggrund samples igen. Temafiler ændres ikke, så navnet er det eneste, der sammenlignes. Listen over de indbyggede temaer læses fra DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` på en konsol) kun, når temavælgeren vil have den. Et billedtema, der er lavet i Xbox Dashboard, gemmer sin baggrund som rå pixels i stedet for en JPEG: ` RGB`, bredden og højden som big-endian-ord, derefter rød-, grøn- og blå-byte en række ad gangen; `WallpaperImage` gør dem til en `WriteableBitmap`s pixels i baggrunden. Det valgte tema er også hver profils, og ingen logget på's, i `Data\ThemeChoice\<offline XUID or Nobody>.txt`; en uden valg følger Xbox Dashboards tema, som for ingen logget på er Silverdashs eget udseende. Temaer fra editoren gemmes pr. profil i `Data\CustomTheme` og, når de er gemt til alle, i `Data\SavedThemes`.

**Medier**: platformens afspiller afspiller kun fra en URI, så dashboardet serverer en fil på et drev til den over HTTP på selve konsollen (port 4602, med en nøgle, der findes på ved hver start, i hver URL). En medieservers filer går gennem den samme server, da afspilleren ikke vil afspille fra en anden maskine. Medieservere findes med en SSDP-søgning og gennemses gennem deres ContentDirectory; `tests/dlna_server.py` er en lille en til at prøve det.

**Billeder** (`Services/MarketplaceArt.cs`): omslag, baggrund, banner og felt kommer først fra [x360db](https://github.com/xenia-manager/x360db), dets egne kopier på GitHub Pages (`titles/<title ID>/artwork/`; et spil til original Xbox under dets Xbox Originals-udgivelse, som Marketplace har det), gemt som `Data\Art\<title ID>\x360db-<file>`, for det, der ikke allerede er gemt fra Marketplace (billeder gemt derfra bliver). Et omslag til et spil til original Xbox, som x360db ikke har, kommer fra [xdb](https://github.com/xemu-project/xdb), dets omslags miniature på 256 gange 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, så 4D530002 er `MS/002`), under spillets eget id, gemt som `xdb-boxartlg.jpg`; uden dem, og til skærmbilleder, fra Xbox Marketplace (`download.xbox.com` og kataloget, over HTTP). En titels oplysninger (dens navn, beskrivelse, genre, udvikler, udgiver og udgivelsesdato) kommer også fra x360db's `info.json`, gemt som `x360db-info.json`, og fra kataloget kun for en titel, x360db ikke har. GitHub serverer kun HTTPS. Platformens `HttpWebRequest` kan HTTPS, men kun med konsollens gamle certifikatudstedere (den når `api.github.com` og GitHub Pages i dag, ikke `github.com` eller `example.com`) og på UI-tråden, så det går gennem [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl på Mbed TLS med TLS 1.2 og 1.3, som `https360.dll` ved siden af `default.xex` med `cacert.pem`, Mozillas rodcertifikater, kaldt gennem `HttpsClient` i `Silverlight360.Https.dll`, som projektet refererer til. Appen starter den med en heap på 16 MB (`App.xaml.cs`), ikke bibliotekets 96 MB. `tools\Configure.ps1` downloader dem fra dens GitHub-udgivelse, kontrolleret mod dens SHA-256, til `lib/Silverlight360.Https` (git ignorerer den); en nyere udgivelse er en ændring af `$httpsVersion` og `$httpsSha256` der. Den indlæses på 0x8D000000, en base, der er ledig i en Silverlight-apps proces på konsollen. En fil, en kilde ikke har, efterlader en markør `.missing`, der spørges igen efter 7 dage, og en kilde, der ikke kan nås, lades være i 2 minutter uden at holde den anden tilbage. Fejlfindingsserverens `net.https <url>` laver en forespørgsel gennem Silverlight360.Https. `net.dropin` registrerer Silverlight360.Https' drop-in (`HttpsRequestCreator`) til `https://`, indtil dashboardet starter igen, så `net.fetch` (en `HttpWebRequest`) og `net.webclient` (en `WebClient` GET, eller med en body en POST) går gennem den; dashboardet selv registrerer den ikke.

**Systemindstillinger** (`Services/ConsoleSettings.cs`): Xbox Dashboards konsolindstillinger (dash 2.0.17559), læst og skrevet, som den gør: XConfig-indstillinger gennem `ExGetXConfigSetting`/`ExSetXConfigSetting` (brugerkategori 3, Xbox-kategori 7), videodriverens indstillinger (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` og systemcontrolleren til fjernbetjeningen. Netværksindstillinger (`Services/NetworkSettings.cs`, `Native/XNet.cs`) går gennem xams netværkskonfiguration (`XnpLoadConfigParams`/`XnpSaveConfigParams`, derefter `XnpConfig`; xam gemmer den krypteret i XConfig-kategori 5) og den trådløse adapters indstillinger (`XNetGetOpt`/`XNetSetOpt`); Netværksstatistik måler med konsollens sockets, et UDP-ekko til `x1ds.xboxlive.com:3074`, en upload til `networktest.xboxlive.com` og en HTTP-download fra `speedtest.xboxlive.com`, som Xbox Dashboard gør. Systeminfo (`Services/SystemInfo.cs`) læser serienummeret og konsol-id'et med `XeKeysGetKey`/`XeKeysGetConsoleID`, kernens versioner fra dens exports og supportkoderne, som Xbox Dashboard bygger dem, undtagen E og P: `XamPackageManagerGetAuthoritativeManifestVersion` vælter konsollen, når en app kalder den, så de to udelades. Til en HDMI- eller DVI-skærm tilføjer opløsningslisten de tilstande, `VdEnumerateVideoModes` giver, men den kalder tilbage i managed kode, hvilket konsollens runtime afviser (xenias skærm kommer aldrig så langt); HDTV-listen vises i stedet. En opløsning registreres med `VdSetDisplayModeOverride` til skærmens næste start. Dens lister, de 83 tidszoner, 42 landestandarder og sproglisterne, ligger i `ConsoleSettingsTables.cs`. Xbox Dashboard tager en videoindstilling i brug ved at nulstille sin egen skærm; Silverdash360 starter igen i stedet og gemmer, for en opløsning, den gamle i `Data\display-trial.txt` for at sætte den tilbage, medmindre starten i den nye bekræftes inden for 10 sekunder. Startes det igen fra en side med indstillinger, går det tilbage til den side gennem sektionen Indstillinger og Systemindstillinger (`Data\settings-return.txt`), så B kommer tilbage samme vej. Systemcontrollerens set-kommandoer (Fjernbetjenings 0x95) sendes uden svarbuffer: `HalSendSMCMessage` venter på et svar med kernen holdt, og de sender intet. Fejlfindingsserverens `xconfig.get <category> <setting> <size>` og `xconfig.av` læser dem.

**Opdateringer**: den nyeste udgivelse kommer fra GitHubs API over HTTPS gennem Silverlight360.Https (se **Billeder**), på en baggrundstråd, og zip-filen fra udgivelsens download, der følger dens omdirigering til GitHubs fillager. 0.1.4 og ældre henter gennem platformens `HttpWebRequest`, som når GitHubs API med konsollens egne certifikatudstedere; Silverlight360.Https holder opdateringer i gang, hvis GitHubs certifikater flytter til en udsteder, konsollen ikke kender. Zip-filen kontrolleres mod udgivelsens størrelse og SHA-256, dens filer skrives ved siden af dashboardets som `.new`, hver kørende fil omdøbes til `.old` (systemet tillader det for en fil i brug), og den nye sættes på dens plads; en fejl lægger de gamle tilbage. En udgivelses native image lægges kun ind over den runtime, dens `NativeImage.txt` angiver; uden den omdøber opdateringen også en installeret `Silverdash360.ni.dll` til `.old`, og dashboardet kører fortolket. Dashboardet starter igen, og den næste start sletter `.old`-filerne. Debug-builds søger ikke af sig selv; fejlfindingsserverens `update.check`, `update.verify` og `update.install` tester det.

## Udvid det { #extending-it }

- **En ny hubsektion**: implementer `IDashboardModule` (eller afled fra `DashboardModule`), og føj den til `ModuleRegistry`, eller kald `ModuleRegistry.Register`, før hubben vises. En sektion giver en visning, en overskrift, en rækkefølge og en forklaring og overlader D-pad'ens venstre og højre kant til hubben med `ForwardEdges`.
- **En ny grundlæggende indstilling**: føj en `BasicSetting` til `BasicSettings.All` med `Since` én højere end den nyeste. Indstillingerne viser den, og velkomstskærmen åbner én gang efter den opdatering, der bringer den, med den markeret som ny.
- **Skelne flere apps fra spil**: føj en `ITitleClassifier` til `Library.Classifiers`. Klassifikatorerne spørges i rækkefølge, og det første svar vinder.
- **En anden indholdskilde**: implementer `IContentSource`, for eksempel til at vise pakker fra et netværksshare, og giv den til `Library`.
- **En ny visning af titler**: `TileGrid` tager enhver `ITileTemplate`. `RowTemplate` laver rækker ud fra en `RowData`-beskrivelse, og `CoverTileTemplate` laver omslag.
