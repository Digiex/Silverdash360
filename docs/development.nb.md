# Utvikling { #development }

Silverdash360 er C# og XAML på .NET 10 og Avalonia, bygget for Xbox 360 med [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Bygge { #building }

Du trenger Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) og Xbox360ADK i en mappe som heter `Xbox360ADK`, ved siden av dette kodelageret, eller hvor som helst når miljøvariabelen `ADK360` oppgir mappen. Zip-filen blant ADK-ens [utgivelser](https://github.com/Digiex/Xbox360ADK/releases) har konsollens runtime ferdig bygget; en klon av kodelageret trenger en som er [bygget fra kildekoden](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). For å kompilere på forhånd trengs også [xenia-edge](https://github.com/has207/xenia-edge), som du oppgir til ADK-en én gang, fra mappen til ADK-en i PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Deretter, fra den samme mappen:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Pakken ligger i `src\Silverdash360\bin\Release\xbox\`: alt Silverdash360 kjører på, er i den, så kopier mappen til konsollen og start `default.xex` i den.

- `-Aot` kompilerer koden på forhånd til native images, `.ni.dll`-filene. Kompilatoren er konsollens egen, så den kjører i xenia, eller på en utviklingskonsoll med `-CompileOn Devkit`. `aot-assemblies.txt` viser assemblyene den kompilerer, og `app.aotprofile` metodene. Se ADK-ens side [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md).
- Uten den går byggingen raskere og trenger ikke xenia, men konsollen kompilerer koden mens den kjører: Silverdash360 brukte 18 sekunder på å starte på den måten, mot omtrent 5.
- Feilsøkingsserveren er av til Innstillinger > **Feilsøkingsserver** slår den på. En fil med navnet `debug-server` ved siden av `default.xex` slår den på ved hver kjøring så lenge filen ligger der, til testing. Serveren har ikke noe passord, så utelat filen fra bygg for andre.

Versjonen for PC er et eget prosjekt: se [På en PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) har notater om hvordan konsollens versjon ble til og hva som ble målt, og [PLUGINS.md](../PLUGINS.md) handler om å lage programtillegg og dashbordstiler.

## Gi ut en ny versjon { #releasing }

1. Testene går gjennom på en konsoll, også på vanlige retail-konsoller (`tests/run_tests.py`), med bygget som skal ut.
2. `docs` og bildene der sier hva den nye versjonen gjør, og `Silverdash360Version` i prosjektfilen er den nye versjonen. Lag en commit.
3. `AutoUpdate.zip` kommer fra grenen `silverlight-autoupdate` (se `AUTOUPDATE.md` der), den siste versjonen for Silverlight, som flytter konsoller med 0.5.0 eller eldre til denne; den er den samme i hver utgivelse.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` bygger zip-filene i `dist` og kontrollerer dem: at alt er committet, at versjonen er høyere enn forrige utgivelses, at pakken er fra denne committen, at native images og lisenser er med, og at ingenting fra en test ligger igjen i den. `-Trial` gjør det den finner, om til advarsler, for zip-filer som blir på PC-en din. `.\tools\Release-Windows.ps1` bygger PC-ens, `Silverdash360-Windows-<version>.zip` (64-biters Windows med sin egen .NET, og `files.txt` som oppgir hver fil), med de samme kontrollene; oppdateringen i PC-versjonen tar bare den.
5. Fyll ut `dist\release-notes.md`. Oppdateringsskjermen i 0.5.0 viser de første 12 linjene som ren tekst, så hvordan oppdateringen foregår, kommer først.
6. Kjør oppdateringstesten, som hver utgivelse må bestå: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. For Xbox 360-zip-filen og Windows-zip-filen i `dist` lar testen den forrige utgivelsen oppdatere seg selv til den nye versjonen, og den nye versjonen oppdatere seg selv til en senere (den samme committen bygget på nytt som 999.0.0), hver gjennom sin egen oppdatering fra en server på PC-en som svarer slik GitHub gjør. Windows-zip-filen prøves på PC-en, uten vindu; Xbox 360-zip-filen på en konsoll der et dashbord kjører med feilsøkingsserveren på, i testens egen mappe (`-Folder`). Det som besto, havner i `dist\Silverdash360-<version>-update-test.json` med SHA-256 for hver zip-fil, så en zip-fil som bygges på nytt, må testes på nytt. `tests/README.md` har detaljene.
7. Merk committen med taggen `v<version>`, push taggen, og publiser med `.\tools\Publish-Release.ps1`: en forhåndsutgivelse (pre-release) med de fire zip-filene og `.sha256`-filene deres. Den publiserer ingenting med mindre begge zip-filene, slik de er nå, har bestått oppdateringstesten (`-Check` kontrollerer bare). Kontroller at `AutoUpdate.zip` er den første etter navn: 0.5.0 tar den første zip-filen som finnes.
8. Prøv den fra GitHubs egne filer før alle dashbord får tilbud om den: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` på en konsoll (`update.url` på 0.5.2, se `AUTOUPDATE.md`). Gjør den deretter til den nyeste: `gh release edit v<version> --prerelease=false --latest`. Ta vare på `Silverdash360-<version>-build.txt`: den har commitene og runtimen utgivelsen ble bygget fra.

## Dokumentasjonen { #the-documentation }

Dette nettstedet er mappen `docs`, bygget med [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). En push til `master` som endrer den, publiserer den til GitHub Pages (`.github/workflows/docs.yml`). For å forhåndsvise den:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Feilsøkingsserver og tester { #debug-server-and-tests }

Mens feilsøkingsserveren er på (når Innstillinger > **Feilsøkingsserver** har slått den på, eller fra starten med en fil `debug-server` ved siden av `default.xex`), tar den imot kommandoer på TCP-port 4601, én per linje, og svarer med en linje JSON: hva biblioteket inneholder, konsollens funksjoner kalt direkte, minne, loggen, hva som er på skjermen, knappetrykk, bildefrekvenser og ytelsestester av dashbordets eget arbeid. Innstillingene viser adressen. Innstillingen lagres, så et bygg som legges over et der den er på, starter med den på; den har ikke noe passord, så hvem som helst på nettverket kan styre dashbordet mens den er på.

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

Når et bygg er laget, fra mappen til ADK-en:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Den skriver ut dashbordets logg etter hvert som den skrives, og stopper xenia etter det oppgitte antallet sekunder. Dashbordet leser pakkene sine med funksjoner i konsollen som eldre versjoner av xenia-edge ikke har, så bruk en oppdatert. Systeminnstillinger kan ikke lese konsollens innstillinger der.

xenia gir en tittel det starter, en egen stasjon, så dashbordet kan ikke vite hvor det kjører fra, og xenias harddisk har bare mappen `Content`. For at det skal ta vare på innstillingene, biblioteket og bildene sine, kopierer du pakken til `Content\Silverdash360` i xenias innholdsmappe og kjører den derfra: dashbordet finner seg selv som `/Hdd1/Content/Silverdash360` og lagrer dataene sine i `Data` ved siden av. Slett `Data` for å starte som ved en ny installasjon.

### Skjermbilder til dokumentasjonen { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tar dokumentasjonens skjermbilder fra et dashbord som kjører med feilsøkingsserveren på, på en konsoll eller i xenia, ett språk om gangen. `--test-library` fyller hyllene med titlene i testbiblioteket til dem:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

De engelske er `docs/images/<name>.webp`, andre `<name>.<language>.webp`, som dokumentasjonens sider på det språket viser ([Oversette dokumentasjonen](translating.md#translating-the-docs)).

### Testbiblioteket { #the-test-library }

For å prøve brukergrensesnittet med et bibliotek av hvilken som helst størrelse der lite er installert, som i xenia, finnes det et testbibliotek: oppdiktede pakker for ekte titler, vist sammen med konsollens egne. Hyllene, filtrene, søket, lagringen og tittelsidene behandler dem som ekte pakker, og omslagsbildene og informasjonen kommer fra x360db og xdb etter tittel-ID, slik for alle titler. Ingen av dem ligger på en stasjon, så å starte en sier bare at den er i testbiblioteket, og de lagres ikke i bibliotekshurtigbufferen.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Det trenger `tests/library/TestLibrary.tsv` kopiert til mappen med `default.xex`, siden pakkene ikke har den. Feilsøkingsserverens `library.test` tar hvor mange titler av hver type: Xbox 360-spill, Arcade, Indie og XNA, spill for original Xbox og apper, opptil 50 av hver her, eller `all` for alle, omtrent 7000, eller `off`. `library.test` leser biblioteket på nytt med en gang. I xenia, hold deg til 300 eller så av hver type: med flere stopper xenia med "Overflowed stackpoints" mens biblioteket leses, noe en konsoll ikke gjør (den viser 1000 av hver type, omtrent 3800 titler, ved siden av sine egne). De 12 første spillene har hvert et spilltillegg, en titteloppdatering og et lagret spill, for innholdet på tittelsiden. De ligger på en egen lagringsenhet, **Testbibliotek** i hyllenes alternativer.

Titlene er `tests/library/TestLibrary.tsv`, som `tools/test_library.py` lager: Xbox 360-spillene fra x360dbs `games.json`, spillene for original Xbox fra xdb, og appene fra en utpakket appdump (`--apps <folder>`, hver apps mappe med `default.xex`, lest med xextool). Kjør det på nytt for å oppdatere titlene.

For å logge på en profil ved oppstart starter du xenia med `--logged_profile_slot_0_xuid=<offline XUID>`; xenia tar vare på flaggene det får, i konfigurasjonen sin, så fjern den linjen der for å starte uten noen pålogget igjen. Å logge på og av mens dashbordet kjører, gjøres i Profile-menyen i xenia.

For feilsøkingsserveren og FTP-serveren starter du xenia med `--systemlink_transport=off`, hvis det har det alternativet: ellers bærer xenias System Link-emulering dashbordets sockets, og ingenting lytter på PC-en. xenia flytter port 21 til 10021, og harddisken har bare mappen `Content` der.

## Slik fungerer det { #how-it-works }

Alt er C#. Konsollens egne funksjoner kalles med `DllImport` etter ordinal, med strukturer sendt som festede big-endian-buffere: `NativeBuffer` og `BigEndian`, i `Common/`. Det i konsollen som er felles for alle apper, skjermen, kontrollerne, guiden, flisrutenettene, skjermtastaturet og mediespilleren, er fra Xbox360ADK.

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

Biblioteket leses slik konsollens dashbord leser det:

1. **Innhold**: `XamContentAggregateCreateEnumerator` over alle titler, for felles innhold og for den påloggede profilen, som returnerer `XCONTENT_DATA_INTERNAL`-oppføringer på 0x200 byte: av alle typer ved første oppstart eller en full oppdatering, ellers av typene som starter spill og apper (se nedenfor).
2. **Metadata**: `XamContentGetMetaDataInternal` per pakke, for navn, beskrivelse, utgiver, versjon, størrelse og miniatyrbilder.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` for gamerkortet, `XamUserCreateTitlesPlayedEnumerator` og `XamUserCreateAchievementEnumerator`, og `XamReadTile` for spillfliser og gamerbilder.
4. **Oppstart**: `XamContentLaunchImageInternalEx` med pakkens oppføring, etter en kontroll av at den ikke er delvis nedlastet eller skadet. En kjørbar fil fra en mappe Apps eller Games starter med `XamLoaderLaunchTitleEx` og flagg 0, med mappen sin som stasjonen D:.
5. **FTP**: .NETs blokkerende `Socket`-er (`Services/NetSockets.cs`, over xsdks sockets på konsollens Winsock) på egne tråder, der hver venting er en `Poll` på høyst 250 ms, så den stopper når en socket lukkes, og kjernens filkall på stasjonenes enhetsstier.

`LibraryCache` lagrer oppføringene og metadataene fra hodene i mappen `Data` i mappen dashbordet er installert i: konsollens pakker og de kjørbare filene i Apps og Games, de samme uansett hvem som er pålogget, i `library.bin`, og hver profils egne pakker (lagrede spill og temaer) i `Profiles\<offline XUID>.bin`. En pakke hører til profilen når profilens oppramsing fant den, uansett hva XUID-en i oppføringen sier. Ved oppstart vises det lagrede biblioteket først, konsollens pakker med den påloggede profilens. Deretter vises bare typene som starter spill og apper, med plateinstallasjoner og temaer, på nytt: på en konsoll koster hver type som vises, over 2 s uansett hvor få pakker den har, pluss omtrent 16 ms per pakke, og de er noen hundre av tusenvis. De ni typene vises samtidig, én tråd hver, siden konsollens oppramsinger overlapper: 25 s etter hverandre, 13 s samtidig (feilsøkingsserverens `library.types` tar tiden på begge). Spilltillegg, lagrede spill, avatarelementer, videoer og resten forblir slik de ble lagret; en tittels side viser den tittelens pakker på nytt (et spilltillegg som inneholder en app, slik Air Band gjør, beholder det som ble funnet i det), og **Oppdater biblioteket** i innstillingene viser alt. Bare pakker filene ikke kjenner, får hodene sine lest. Når ingen er pålogget, vises bare konsollens. Når en profil logger på eller av fra guiden, endres bare profilens del: den nye profilens fil og oppramsing leses, titlene den og den gamle profilen berører, bygges på nytt (eller kopieres, når bare spillstatistikken og de lagrede spillene endres), og konsollens pakker forblir som de er. En pålogging under en oppdatering setter oppdateringen på pause til profilen vises. Feilsøkingsserverens `library.profile` tar tiden på det steg for steg og kontrollerer det mot en hel oppbygging. Lesingen av biblioteket, bildene og Marketplace tar pause mens brukeren beveger seg (`UiIdle`), og en lagring skrives til en ny fil før den gamle erstattes, så det å starte et spill midt i ikke gjør at den går tapt.

**Temaer**: temaet som er i bruk, lagres per profil i `Data\CurrentTheme\<offline XUID>`: bakgrunnsbildene og fargene som er regnet ut fra det første, med `theme.txt` som oppgir temaet (`package:<title>/<file>` eller `builtin:<n>`). En oppstart leser bare profilens temavalg; når det oppgir det lagrede temaet, kommer bakgrunnsbildene og fargene derfra, uten at pakken monteres eller et bakgrunnsbilde analyseres på nytt. Temafiler endres ikke, så navnet er alt som sammenlignes. Listen over de innebygde temaene leses fra DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` på en konsoll) bare når temavelgeren vil ha den. Et bildetema laget i Xbox-dashbordet lagrer bakgrunnsbildet sitt som rå piksler i stedet for en JPEG: ` RGB`, bredden og høyden som big-endian-ord, deretter røde, grønne og blå byte én rad om gangen; `WallpaperImage` gjør dem om til pikslene i en `WriteableBitmap` i bakgrunnen. Temaet som er valgt, er også per profil, og for ingen pålogget, i `Data\ThemeChoice\<offline XUID or Nobody>.txt`; en uten valg følger temaet i Xbox-dashbordet, som for ingen pålogget er Silverdashs eget utseende. Temaer fra redigeringen lagres per profil i `Data\CustomTheme` og, lagret for alle, i `Data\SavedThemes`.

**Medier**: musikk og videoer spilles av gjennom ADK-ens `MediaPlayer` (FFmpeg, i `adkmedia.dll`, som lastes inn første gang noe spilles av), som åpner en fil på en stasjon med enhetsstien og en fil på en medieserver med URL-en. `LocalMediaServer`, en HTTP-server på selve konsollen (port 4602, med en nøkkel som lages ved hver oppstart, i hver URL), serverer bilder og strømmene programtillegg videresender. Medieservere blir funnet med et SSDP-søk og bladd gjennom via ContentDirectory; `tests/dlna_server.py` er en liten en til å prøve det med.

**Bilder** (`Services/MarketplaceArt.cs`): omslagsbildet, bakgrunnen, banneret og flisen kommer først fra [x360db](https://github.com/xenia-manager/x360db), dets egne kopier på GitHub Pages (`titles/<title ID>/artwork/`; et spill for original Xbox under Xbox Originals-utgivelsen, slik Marketplace har den), lagret som `Data\Art\<title ID>\x360db-<file>`, for det som ikke allerede er lagret fra Marketplace (bilder lagret derfra blir værende). Omslagsbildet til et spill for original Xbox som x360db ikke har, kommer fra [xdb](https://github.com/xemu-project/xdb), miniatyren på 256 ganger 365 av omslaget (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, så 4D530002 er `MS/002`), under spillets egen ID, lagret som `xdb-boxartlg.jpg`; uten dem, og for skjermbilder, fra Xbox Marketplace (`download.xbox.com` og katalogen, over HTTP). Informasjonen om en tittel (navnet, beskrivelsen, sjangeren, utvikleren, utgiveren og utgivelsesdatoen) kommer også fra x360dbs `info.json`, lagret som `x360db-info.json`, og fra katalogen bare for en tittel x360db ikke har. HTTPS går gjennom .NETs `HttpClient` (`Compat/Https.cs`), med TLS fra OpenSSL i `default.xex` og Mozillas rotsertifikater i `ssl\cert.pem`. En fil en kilde ikke har, etterlater en `.missing`-markør, som spørres om igjen etter 7 dager, og en kilde som ikke kan nås, blir latt være i 2 minutter uten å holde igjen den andre. Feilsøkingsserverens `net.https <url>` gjør en forespørsel på samme måte.

**Systeminnstillinger** (`Services/ConsoleSettings.cs`): konsollinnstillingene i Xbox-dashbordet (dash 2.0.17559) lest og skrevet slik det gjør: XConfig-innstillinger gjennom `ExGetXConfigSetting`/`ExSetXConfigSetting` (brukerkategori 3, Xbox-kategori 7), alternativene til skjermdriveren (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` og systemkontrolleren for fjernkontrollen. Nettverksinnstillinger (`Services/NetworkSettings.cs`, `Native/XNet.cs`) går gjennom nettverkskonfigurasjonen i xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, deretter `XnpConfig`; xam lagrer den kryptert i XConfig-kategori 5) og alternativene til den trådløse adapteren (`XNetGetOpt`/`XNetSetOpt`); Nettverksstatistikk måler med konsollens sockets, et UDP-ekko til `x1ds.xboxlive.com:3074`, en opplasting til `networktest.xboxlive.com` og en HTTP-nedlasting fra `speedtest.xboxlive.com`, slik Xbox-dashbordet gjør. Systeminformasjon (`Services/SystemInfo.cs`) leser serienummeret og konsoll-ID-en med `XeKeysGetKey`/`XeKeysGetConsoleID`, kjernens versjoner fra eksportene, og støttekodene slik Xbox-dashbordet bygger dem, unntatt E og P: `XamPackageManagerGetAuthoritativeManifestVersion` får konsollen til å krasje når en app kaller den, så de to utelates. For en HDMI- eller DVI-skjerm legger oppløsningslisten til modusene `VdEnumerateVideoModes` gir, og når de ikke kan hentes, vises HDTV-listen i stedet. En oppløsning registreres med `VdSetDisplayModeOverride`, og `VdSetDisplayMode` setter deretter utgangen i modusen som innstillingene og overstyringen gir. Kjernen glemmer overstyringen når en tittel avsluttes, og regner ut modusen fra innstillingene alene, og på HDMI gir de bare moduser på 60 Hz; derfor lagres en modus de ikke gir (576p, 720p eller 1080p på 50 Hz, eller en timing som prøves), i `Data\display-mode.txt` og settes på nytt ved hver oppstart før skjermen åpnes (`Services/DisplayModes.cs`), og forkastes når kabelen byttes. Listene, de 83 tidssonene, 42 nasjonale innstillingene og språklistene, ligger i `ConsoleSettingsTables.cs`. Silverdash360 starter deretter på nytt, for å åpne skjermen i den nye størrelsen, og for en oppløsning lagrer det den gamle i `Data\display-trial.txt` for å sette den tilbake med mindre oppstarten i den nye bekreftes innen 10 sekunder. Startet på nytt fra en innstillingsside, går det tilbake til den siden gjennom delen Innstillinger og Systeminnstillinger (`Data\settings-return.txt`), så B kommer tilbake samme vei. Systemkontrollerens set-kommandoer (0x95 for Fjernkontroll) sendes uten svarbuffer: `HalSendSMCMessage` venter på et svar mens kjernen holdes, og de sender ikke noe. Feilsøkingsserverens `xconfig.get <category> <setting> <size>` og `xconfig.av` leser dem. `display.state` gir modusen til utgangen, kabelen, videoflaggene og modusene skjermen tar imot; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` setter en hvilken som helst modus kjernen har en timing for på den frekvensen, slik Skjerm-innstillingene gjør (oppløsningsinnstillingen og kabelens timing, 0x2B), sier om innstillingene alene gir den, tar den i bruk og starter på nytt (med `test` spør den bare); `display.state` viser overstyringen som gjelder; `display.regs <index> [count]` leser registrene til skjermkontrolleren; `display.clear` fjerner overstyringen og den lagrede modusen.

**Oppdateringer**: den nyeste utgivelsen kommer fra GitHubs API over HTTPS, på en bakgrunnstråd, og `Silverdash360-Xbox360-<version>.zip` fra den lastes ned til `_release` i dashbordets mappe, kontrolleres mot utgivelsens størrelse og SHA-256 og pakkes ut der. Hver fil flyttes så på plass med et navnebytte, og den som erstattes, flyttes til `bak` (systemet tillater det for en fil som er i bruk), sammen med DLL-ene som `files.txt` i den nye versjonen ikke oppgir, siden konsollens runtime laster inn hver DLL i mappen; en feil legger de gamle tilbake. Deretter starter dashbordet på nytt. Feilsøkingsserverens `update.check`, `update.verify` og `update.install` tester det.

## Utvide det { #extending-it }

- **Et annet utseende**: implementer `IDashboardShell`, og legg det til med `ShellRegistry.Register` under en ID; innstillingen `Shell` velger det ved neste oppstart (er ID-en ukjent, starter huben). Et skall har sin egen startside og eventuelle egne sider, og gir delene sine ID-er for feilsøkingsserveren og `ShellFlows`; det tegner listene i `Lists/` på sin egen måte og åpner de felles sidene gjennom `DashboardContext`. Lag en `ShellFlows`, og si fra når startsiden vises og forlates, så velkomstskjermen, skjermprøven og oppdateringer tilbys som i huben. Et skall kan også bygges for seg, som et programtillegg: én assembly i `Shells\` ved siden av `default.xex` med `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, som refererer til bygget av Silverdash uten å kopiere det (kodelageret Silverdash360-Blades er et slikt). Innstillingene tilbyr da "Dashbordstil"; en fil med navnet `shell-hub` ved siden av `default.xex` starter huben uansett hva innstillingen sier.
- **En ny del i huben**: implementer `IDashboardModule` (eller arv fra `DashboardModule`), og legg den til i `ModuleRegistry`, eller kall `ModuleRegistry.Register` før huben vises. En del gir en visning, en overskrift, en rekkefølge og en knappeforklaring, og gir venstre og høyre kant av styrekrysset til huben med `ForwardEdges`.
- **En ny grunnleggende innstilling**: legg til en `BasicSetting` i `BasicSettings.All` med `Since` én høyere enn den nyeste. Innstillingene viser den, og velkomstskjermen åpnes én gang etter oppdateringen som har den, med den merket ny.
- **Skille flere apper fra spill**: legg til en `ITitleClassifier` i `Library.Classifiers`. Klassifikatorene spørres i rekkefølge, og det første svaret vinner.
- **En annen innholdskilde**: implementer `IContentSource`, for eksempel for å vise pakker fra en nettverksressurs, og send den til `Library`.
- **En ny visning av titler**: ADK-ens `TileGrid` tar hvilken som helst `ITileTemplate`. Dens `RowTemplate` lager rader fra en `RowData`-beskrivelse, og `CoverTileTemplate` her lager omslag.
