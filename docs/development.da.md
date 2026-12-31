# Udvikling { #development }

Silverdash360 er C# og XAML på .NET 10 og Avalonia, bygget til Xbox 360 med [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Byg det { #building }

Du skal bruge Windows, [.NET 10 SDK'et](https://dotnet.microsoft.com/download/dotnet/10.0) og Xbox360ADK i en mappe ved navn `Xbox360ADK` ved siden af dette repository, eller et hvilket som helst sted, når miljøvariablen `ADK360` angiver dens mappe. Kittets zip-fil fra dets [udgivelser](https://github.com/Digiex/Xbox360ADK/releases) har konsollens runtime bygget allerede; en klon af dets repository skal bruge en, der er [bygget fra kildekoden](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). At kompilere på forhånd kræver også [xenia-edge](https://github.com/has207/xenia-edge), som kittet får at vide om én gang, fra dets mappe i PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Derefter, fra samme mappe:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Pakken ligger i `src\Silverdash360\bin\Release\xbox\`: alt, hvad Silverdash360 kører på, er i den, så kopiér mappen til konsollen, og start dens `default.xex`.

- `-Aot` kompilerer koden på forhånd til native images, `.ni.dll`-filerne. Compileren er konsollens egen, så den kører i xenia eller på et udviklingskit med `-CompileOn Devkit`. `aot-assemblies.txt` angiver de assemblies, den kompilerer, og `app.aotprofile` metoderne. Se kittets side [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md).
- Uden den går buildet hurtigere og kræver ikke xenia, men konsollen kompilerer koden, mens den kører: Silverdash360 var 18 sekunder om at starte på den måde mod omkring 5.
- Fejlfindingsserveren er slået fra, indtil Indstillinger > **Fejlfindingsserver** slår den til. En fil ved navn `debug-server` ved siden af `default.xex` slår den til ved hver kørsel, så længe den er der, til test. Den har ingen adgangskode, så udelad filen fra builds til andre.

Versionen til en pc er et projekt for sig: se [På en pc](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) har noter om, hvordan konsollens version blev til, og hvad der blev målt, og [PLUGINS.md](../PLUGINS.md) handler om at lave plugins og dashboardstile.

## Udgiv en version { #releasing }

1. Testene består på en konsol, også på retail-konsoller (`tests/run_tests.py`), med det build, der skal ud.
2. `docs` og billederne deri siger, hvad den nye version gør, og `Silverdash360Version` i projektfilen er den nye version. Commit.
3. `AutoUpdate.zip` er den fra branchen `silverlight-autoupdate` (dens `AUTOUPDATE.md`), den sidste version til Silverlight, som flytter konsoller på 0.5.0 eller ældre til denne; den er den samme i alle udgivelser.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` bygger zip-filerne i `dist` og tjekker dem: alt er committet, versionen er højere end den seneste udgivelses, pakken er fra dette commit, dens native images og licenser er der, og intet fra en test er efterladt i den. `-Trial` gør det, den finder, til advarsler, for zip-filer, der bliver på din pc. `.\tools\Release-Windows.ps1` bygger pc'ens, `Silverdash360-Windows-<version>.zip` (64-bit Windows med sin egen .NET og `files.txt`, der angiver hver fil), med de samme tjek; pc-buildets opdatering tager kun den.
5. Udfyld `dist\release-notes.md`. Opdateringsskærmen i 0.5.0 viser de første 12 linjer som ren tekst, så hvordan opdateringen foregår, kommer først.
6. Kør opdateringstesten, som hver udgivelse skal bestå: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. For Xbox 360-zip-filen og Windows-zip-filen i `dist` lader testen den seneste udgivelse opdatere sig selv til den nye version, og den nye version opdatere sig selv til en senere (det samme commit bygget igen som 999.0.0), hver gennem sin egen opdatering fra en server på pc'en, der svarer, som GitHub gør. Windows-zip-filen prøves på pc'en, uden vindue; Xbox 360-zip-filen på en konsol med et kørende dashboard og fejlfindingsserveren slået til, i testens egen mappe (`-Folder`). Det, der bestod, kommer i `dist\Silverdash360-<version>-update-test.json` med hver zip-fils SHA-256, så en zip-fil, der bygges igen, skal testes igen. `tests/README.md` har detaljerne.
7. Tag committet med `v<version>`, push tagget, og udgiv med `.\tools\Publish-Release.ps1`: en foreløbig udgivelse (pre-release) med de fire zip-filer og deres `.sha256`-filer. Den udgiver intet, medmindre begge zip-filer, som de er nu, har bestået opdateringstesten (`-Check` tjekker kun). Tjek, at `AutoUpdate.zip` er den første efter navn: 0.5.0 tager den første zip-fil, der er.
8. Prøv den fra GitHubs egne filer, før alle dashboards får den tilbudt: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` på en konsol (`update.url` på 0.5.2, se `AUTOUPDATE.md`). Gør den derefter til den seneste: `gh release edit v<version> --prerelease=false --latest`. Gem `Silverdash360-<version>-build.txt`: den har de commits og den runtime, udgivelsen blev bygget fra.

## Dokumentationen { #the-documentation }

Dette websted er mappen `docs`, bygget med [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Et push til `master`, der ændrer den, udgiver den på GitHub Pages (`.github/workflows/docs.yml`). For at se den først:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Fejlfindingsserver og test { #debug-server-and-tests }

Mens fejlfindingsserveren er slået til (når Indstillinger > **Fejlfindingsserver** slår den til, eller fra starten med en fil `debug-server` ved siden af `default.xex`), tager den imod kommandoer på TCP-port 4601, en linje hver, og svarer med en linje JSON: hvad biblioteket indeholder, konsollens funktioner kaldt direkte, hukommelse, loggen, hvad der er på skærmen, knaptryk, billedhastigheder og benchmarks af dashboardets eget arbejde. Indstillingerne viser dens adresse. Indstillingen gemmes, så et build, der lægges oven i et, der har den slået til, starter med den slået til; den har ingen adgangskode, så alle på netværket kan styre dashboardet, mens den er slået til.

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

Med et færdigt build, fra kittets mappe:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Den udskriver dashboardets log, mens den skrives, og stopper xenia efter det angivne antal sekunder. Dashboardet læser sine pakker med funktioner i konsollen, som ældre versioner af xenia-edge ikke har, så brug en aktuel. Systemindstillinger kan ikke læse konsollens indstillinger der.

xenia giver en titel, den starter, et drev for sig selv, så dashboardet ikke kan se, hvor det kører fra, og xenias harddisk har kun sin mappe `Content`. For at få det til at gemme sine indstillinger, sit bibliotek og sine billeder skal du kopiere pakken til `Content\Silverdash360` i xenias indholdsmappe og køre den derfra: dashboardet finder sig selv som `/Hdd1/Content/Silverdash360` og gemmer sine data i `Data` ved siden af. Slet `Data` for at starte som en ny installation.

### Skærmbilleder til dokumentationen { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tager dokumentationens skærmbilleder fra et kørende dashboard med fejlfindingsserveren slået til, på en konsol eller i xenia, ét sprog ad gangen. `--test-library` fylder hylderne med testbibliotekets titler til dem:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

De engelske er `docs/images/<name>.webp`, andre `<name>.<language>.webp`, som dokumentationens sider på det sprog viser ([Oversæt dokumentationen](translating.md#translating-the-docs)).

### Testbiblioteket { #the-test-library }

For at prøve brugerfladen med et bibliotek af enhver størrelse, hvor der er lidt installeret, som i xenia, er der et testbibliotek: opdigtede pakker til rigtige titler, vist sammen med konsollens egne. Hylderne, filtrene, søgning, lager og titelsider behandler dem som rigtige pakker, og deres omslagsbilleder og oplysninger kommer fra x360db og xdb efter titel-id, som enhver titels gør. Intet af dem ligger på et drev, så at starte et siger kun, at det er i testbiblioteket, og de gemmes ikke i bibliotekets cache.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Det kræver, at `tests/library/TestLibrary.tsv` er kopieret ved siden af `default.xex`, da pakker ikke har den. Fejlfindingsserverens `library.test` tager, hvor mange titler af hver slags: Xbox 360-spil, Arcade, Indie og XNA, spil til original Xbox og apps, op til 50 af hver her, eller `all` for dem alle, omkring 7.000, eller `off`. `library.test` læser biblioteket igen med det samme. I xenia skal du holde dig til omkring 300 af hver slags: med flere stopper xenia med "Overflowed stackpoints", mens biblioteket læses, hvilket en konsol ikke gør (den viser 1.000 af hver slags, omkring 3.800 titler, ved siden af sine egne). De første 12 spil har hver en tilføjelse, en titelopdatering og et gemt spil, til titelsidens indhold. De ligger på deres egen lagerenhed, **Testbibliotek** i hyldernes indstillinger.

Titlerne er `tests/library/TestLibrary.tsv`, som `tools/test_library.py` laver: Xbox 360-spillene fra x360db's `games.json`, spillene til original Xbox fra xdb og apps fra et udpakket app-dump (`--apps <folder>`, hver apps mappe med sin `default.xex`, læst med xextool). Kør den igen for at opdatere titlerne.

For at logge en profil på ved starten skal du starte xenia med `--logged_profile_slot_0_xuid=<offline XUID>`; xenia gemmer de flag, den får, i sin konfiguration, så ryd den linje der for igen at starte uden nogen logget på. Log på og af, mens dashboardet kører, sker i xenias Profile-menu.

Til fejlfindingsserveren og FTP-serveren skal du starte xenia med `--systemlink_transport=off`, hvis den har den indstilling: ellers bærer xenias System Link-emulering dashboardets sockets, og intet lytter på pc'en. xenia flytter port 21 til 10021, og harddisken har kun sin mappe `Content` der.

## Sådan virker det { #how-it-works }

Alt er C#. Konsollens egne funktioner kaldes med `DllImport` efter ordinal, med strukturer givet som fastlåste big-endian-buffere: `NativeBuffer` og `BigEndian`, i `Common/`. Det, konsollen har til fælles for enhver app, dens skærm, controllere, guiden, gitre af felter, skærmtastaturet og medieafspilleren, er Xbox360ADK's.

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

Biblioteket læses, som konsollens dashboard læser det:

1. **Indhold**: `XamContentAggregateCreateEnumerator` over alle titler, for fælles indhold og for den profil, der er logget på, som returnerer `XCONTENT_DATA_INTERNAL`-poster på 0x200 byte: af alle typer ved en første start eller en fuld opdatering, ellers af de typer, der starter spil og apps (se nedenfor).
2. **Metadata**: `XamContentGetMetaDataInternal` pr. pakke, for navne, beskrivelse, udgiver, version, størrelse og miniaturer.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` til gamerkortet, `XamUserCreateTitlesPlayedEnumerator` og `XamUserCreateAchievementEnumerator`, og `XamReadTile` til spilfelter og gamerbilleder.
4. **Start**: `XamContentLaunchImageInternalEx` med pakkens post, efter at det er tjekket, at den ikke er delvist downloadet eller beskadiget. En eksekverbar fil fra en mappe Apps eller Games starter med `XamLoaderLaunchTitleEx` og flag 0, med sin mappe som drevet D:.
5. **FTP**: .NET's blokerende `Socket`s (`Services/NetSockets.cs`, over xsdks sockets på konsollens Winsock) på sine egne tråde, hvor hver ventetid er et `Poll` på højst 250 ms, så lukning af en socket stopper den, og kernens filkald på drevenes enhedsstier.

`LibraryCache` gemmer posterne og headernes metadata i mappen `Data` i den mappe, dashboardet er installeret i: konsollens pakker og eksekverbare filer i Apps og Games, de samme, uanset hvem der er logget på, i `library.bin`, og hver profils egne pakker (dens gemte spil og temaer) i `Profiles\<offline XUID>.bin`. En pakke er profilens, når profilens optælling fandt den, uanset hvad dens posts XUID siger. Ved en start vises det gemte bibliotek først, konsollens pakker med den påloggede profils. Derefter vises kun de typer, der starter spil og apps, med diskinstallationer og temaer, igen: på en konsol koster hver type, der vises, over 2 s, uanset hvor få pakker den har, plus omkring 16 ms pr. pakke, og de er nogle hundrede af tusinder. De ni typer vises på én gang, en tråd hver, da konsollens optællinger overlapper: 25 s efter hinanden, 13 s på én gang (fejlfindingsserverens `library.types` tager tid på begge). Tilføjelser, gemte spil, avatarelementer, videoer og resten forbliver som gemt; en titels side viser den titels pakker igen (en tilføjelse, der indeholder en app, som Air Band gør, beholder det, der blev fundet i den), og **Opdater bibliotek** i indstillingerne viser alt. Kun pakker, som filerne ikke kender, får deres headere læst. Når ingen er logget på, vises kun konsollens. En profil, der logger på eller af fra guiden, ændrer kun profilens del: den nye profils fil og optælling læses, de titler, den og den gamle profil berører, bygges igen (eller kopieres, når kun deres spillestatistik og gemte spil ændres), og konsollens pakker forbliver, som de er. Et logon under en opdatering sætter opdateringen på pause, indtil profilen vises. Fejlfindingsserverens `library.profile` tager tid på det trin for trin og tjekker det mod et helt build. Læsning af biblioteket, billederne og Marketplace holder pause, mens brugeren bevæger sig (`UiIdle`), og en gemning skrives til en ny fil, før den gamle erstattes, så det at starte et spil midt i ikke mister den.

**Temaer**: det tema, der er i brug, gemmes pr. profil i `Data\CurrentTheme\<offline XUID>`: dets baggrunde og de farver, der er udregnet ud fra den første, med `theme.txt`, der navngiver temaet (`package:<title>/<file>` eller `builtin:<n>`). En start læser kun profilens temavalg; når det navngiver det gemte tema, kommer baggrundene og farverne derfra, uden at pakken monteres, eller en baggrund samples igen. Temafiler ændres ikke, så navnet er det eneste, der sammenlignes. Listen over de indbyggede temaer læses fra DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` på en konsol) kun, når temavælgeren vil have den. Et billedtema, der er lavet i Xbox Dashboard, gemmer sin baggrund som rå pixels i stedet for en JPEG: ` RGB`, bredden og højden som big-endian-ord, derefter rød-, grøn- og blå-byte en række ad gangen; `WallpaperImage` gør dem til en `WriteableBitmap`s pixels i baggrunden. Det valgte tema er også hver profils, og ingen logget på's, i `Data\ThemeChoice\<offline XUID or Nobody>.txt`; en uden valg følger Xbox Dashboards tema, som for ingen logget på er Silverdashs eget udseende. Temaer fra editoren gemmes pr. profil i `Data\CustomTheme` og, når de er gemt til alle, i `Data\SavedThemes`.

**Medier**: musik og videoer afspilles gennem kittets `MediaPlayer` (FFmpeg, i `adkmedia.dll`, der indlæses, når noget afspilles første gang), som åbner en fil på et drev efter dens enhedssti og en medieservers efter dens URL. `LocalMediaServer`, en HTTP-server på selve konsollen (port 4602, med en nøgle, der findes på ved hver start, i hver URL), serverer billeder og de streams, plugins sender videre. Medieservere findes med en SSDP-søgning og gennemses gennem deres ContentDirectory; `tests/dlna_server.py` er en lille en til at prøve det.

**Billeder** (`Services/MarketplaceArt.cs`): omslag, baggrund, banner og felt kommer først fra [x360db](https://github.com/xenia-manager/x360db), dets egne kopier på GitHub Pages (`titles/<title ID>/artwork/`; et spil til original Xbox under dets Xbox Originals-udgivelse, som Marketplace har det), gemt som `Data\Art\<title ID>\x360db-<file>`, for det, der ikke allerede er gemt fra Marketplace (billeder gemt derfra bliver). Et omslag til et spil til original Xbox, som x360db ikke har, kommer fra [xdb](https://github.com/xemu-project/xdb), dets omslags miniature på 256 gange 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, så 4D530002 er `MS/002`), under spillets eget id, gemt som `xdb-boxartlg.jpg`; uden dem, og til skærmbilleder, fra Xbox Marketplace (`download.xbox.com` og kataloget, over HTTP). En titels oplysninger (dens navn, beskrivelse, genre, udvikler, udgiver og udgivelsesdato) kommer også fra x360db's `info.json`, gemt som `x360db-info.json`, og fra kataloget kun for en titel, x360db ikke har. HTTPS går gennem .NET's `HttpClient` (`Compat/Https.cs`), med TLS fra OpenSSL i `default.xex` og Mozillas rodcertifikater i `ssl\cert.pem`. En fil, en kilde ikke har, efterlader en markør `.missing`, der spørges igen efter 7 dage, og en kilde, der ikke kan nås, lades være i 2 minutter uden at holde den anden tilbage. Fejlfindingsserverens `net.https <url>` laver en forespørgsel på samme måde.

**Systemindstillinger** (`Services/ConsoleSettings.cs`): Xbox Dashboards konsolindstillinger (dash 2.0.17559), læst og skrevet, som den gør: XConfig-indstillinger gennem `ExGetXConfigSetting`/`ExSetXConfigSetting` (brugerkategori 3, Xbox-kategori 7), videodriverens indstillinger (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` og systemcontrolleren til fjernbetjeningen. Netværksindstillinger (`Services/NetworkSettings.cs`, `Native/XNet.cs`) går gennem xams netværkskonfiguration (`XnpLoadConfigParams`/`XnpSaveConfigParams`, derefter `XnpConfig`; xam gemmer den krypteret i XConfig-kategori 5) og den trådløse adapters indstillinger (`XNetGetOpt`/`XNetSetOpt`); Netværksstatistik måler med konsollens sockets, et UDP-ekko til `x1ds.xboxlive.com:3074`, en upload til `networktest.xboxlive.com` og en HTTP-download fra `speedtest.xboxlive.com`, som Xbox Dashboard gør. Systeminfo (`Services/SystemInfo.cs`) læser serienummeret og konsol-id'et med `XeKeysGetKey`/`XeKeysGetConsoleID`, kernens versioner fra dens exports og supportkoderne, som Xbox Dashboard bygger dem, undtagen E og P: `XamPackageManagerGetAuthoritativeManifestVersion` vælter konsollen, når en app kalder den, så de to udelades. Til en HDMI- eller DVI-skærm tilføjer opløsningslisten de tilstande, `VdEnumerateVideoModes` giver, og når de ikke kan hentes, vises HDTV-listen i stedet. En opløsning registreres med `VdSetDisplayModeOverride`, og `VdSetDisplayMode` sætter derefter udgangen i den tilstand, som indstillingerne og tilsidesættelsen giver. Kernen glemmer tilsidesættelsen, når en titel slutter, og finder tilstanden ud fra indstillingerne alene, og på HDMI giver de kun tilstande på 60 Hz; så en tilstand, de ikke giver (576p, 720p eller 1080p ved 50 Hz, eller en timing på prøve), gemmes i `Data\display-mode.txt` og sættes igen ved hver start, før skærmen åbnes (`Services/DisplayModes.cs`), og droppes, når kablet skiftes. Dens lister, de 83 tidszoner, 42 landestandarder og sproglisterne, ligger i `ConsoleSettingsTables.cs`. Silverdash360 starter derefter igen for at åbne sin skærm i den nye størrelse og gemmer, for en opløsning, den gamle i `Data\display-trial.txt` for at sætte den tilbage, medmindre starten i den nye bekræftes inden for 10 sekunder. Startes det igen fra en side med indstillinger, går det tilbage til den side gennem sektionen Indstillinger og Systemindstillinger (`Data\settings-return.txt`), så B kommer tilbage samme vej. Systemcontrollerens set-kommandoer (Fjernbetjenings 0x95) sendes uden svarbuffer: `HalSendSMCMessage` venter på et svar med kernen holdt, og de sender intet. Fejlfindingsserverens `xconfig.get <category> <setting> <size>` og `xconfig.av` læser dem. `display.state` giver udgangens tilstand, kablet, videoflagene og de tilstande, skærmen tager imod; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` sætter enhver tilstand, kernen har en timing til ved den opdateringshastighed, som skærmindstillingerne gør (opløsningsindstillingen og kablets timing, 0x2B), siger, om indstillingerne alene giver den, tager den i brug og starter igen (med `test` spørges der kun); `display.state` viser den tilsidesættelse, der gælder; `display.regs <index> [count]` læser skærmcontrollerens registre; `display.clear` rydder tilsidesættelsen og den gemte tilstand.

**Opdateringer**: den nyeste udgivelse kommer fra GitHubs API over HTTPS, på en baggrundstråd, og dens `Silverdash360-Xbox360-<version>.zip` downloades til `_release` i dashboardets mappe, kontrolleres mod udgivelsens størrelse og SHA-256 og pakkes ud der. Hver fil omdøbes derefter på plads, og den, den erstatter, flyttes til `bak` (systemet tillader det for en fil i brug), sammen med de DLL-filer, den nye versions `files.txt` ikke nævner, da konsollens runtime indlæser hver DLL i mappen; en fejl lægger de gamle tilbage. Dashboardet starter derefter igen. Fejlfindingsserverens `update.check`, `update.verify` og `update.install` tester det.

## Udvid det { #extending-it }

- **Et andet udseende**: implementer `IDashboardShell`, og tilføj det med `ShellRegistry.Register` under et id; indstillingen `Shell` vælger det ved næste start (er det ikke et id, den kender, starter hubben). En shell har sin startside og eventuelle egne sider og navngiver sine sektioner efter id til fejlfindingsserveren og `ShellFlows`; den tegner listerne i `Lists/` på sin egen måde og åbner de fælles sider gennem `DashboardContext`. Lav en `ShellFlows`, og sig til, når startsiden vises og forlades, så velkomstskærmen, skærmprøven og opdateringer tilbydes som i hubben. En shell kan også bygges for sig, som et plugin: én assembly i `Shells\` ved siden af `default.xex` med `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, der refererer til Silverdashs build uden at kopiere det (repositoriet Silverdash360-Blades er et eksempel). Indstillingerne tilbyder så "Dashboardstil"; en fil ved navn `shell-hub` ved siden af `default.xex` starter hubben, uanset hvad indstillingen siger.
- **En ny hubsektion**: implementer `IDashboardModule` (eller afled fra `DashboardModule`), og føj den til `ModuleRegistry`, eller kald `ModuleRegistry.Register`, før hubben vises. En sektion giver en visning, en overskrift, en rækkefølge og en forklaring og overlader D-pad'ens venstre og højre kant til hubben med `ForwardEdges`.
- **En ny grundlæggende indstilling**: føj en `BasicSetting` til `BasicSettings.All` med `Since` én højere end den nyeste. Indstillingerne viser den, og velkomstskærmen åbner én gang efter den opdatering, der bringer den, med den markeret som ny.
- **Skelne flere apps fra spil**: føj en `ITitleClassifier` til `Library.Classifiers`. Klassifikatorerne spørges i rækkefølge, og det første svar vinder.
- **En anden indholdskilde**: implementer `IContentSource`, for eksempel til at vise pakker fra et netværksshare, og giv den til `Library`.
- **En ny visning af titler**: kittets `TileGrid` tager enhver `ITileTemplate`. Dets `RowTemplate` laver rækker ud fra en `RowData`-beskrivelse, og `CoverTileTemplate` her laver omslag.
