# Utveckling { #development }

Silverdash360 är C# och XAML på .NET 10 och Avalonia, byggd för Xbox 360 med [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Bygga { #building }

Du behöver Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) och Xbox360ADK i en mapp som heter `Xbox360ADK` bredvid det här kodförrådet, eller var som helst om miljövariabeln `ADK360` anger dess mapp. Zip-filen bland ADK:ns [versioner](https://github.com/Digiex/Xbox360ADK/releases) har konsolens runtime färdigbyggd; en klon av dess kodförråd behöver en som är [byggd från källkoden](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). För att kompilera i förväg behövs också [xenia-edge](https://github.com/has207/xenia-edge), som du anger för ADK:n en gång, från ADK:ns mapp i PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Sedan, från samma mapp:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Paketet finns i `src\Silverdash360\bin\Release\xbox\`: allt som Silverdash360 körs på finns i det, så kopiera mappen till konsolen och starta dess `default.xex`.

- `-Aot` kompilerar koden i förväg till native images, `.ni.dll`-filerna. Kompilatorn är konsolens egen, så den körs i xenia, eller på en utvecklingskonsol med `-CompileOn Devkit`. `aot-assemblies.txt` listar de assemblyer som kompileras och `app.aotprofile` metoderna. Se ADK:ns sida [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md).
- Utan den går bygget snabbare och behöver ingen xenia, men konsolen kompilerar koden medan den körs: Silverdash360 tog 18 sekunder att starta på det sättet, mot ungefär 5.
- Felsökningsservern är av tills Inställningar > **Felsökningsserver** slår på den. En fil med namnet `debug-server` bredvid `default.xex` slår på den vid varje körning så länge filen finns där, för testning. Servern har inget lösenord, så ta inte med filen i byggen för andra.

Versionen för dator är ett eget projekt: se [På en dator](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) har anteckningar om hur konsolens version kom till och vad som mättes, och [PLUGINS.md](../PLUGINS.md) handlar om att göra insticksprogram och dashboardstilar.

## Släppa en version { #releasing }

1. Testerna går igenom på en konsol, även på vanliga retail-konsoler (`tests/run_tests.py`), med det bygge som ska släppas.
2. `docs` och dess bilder säger vad den nya versionen gör, och `Silverdash360Version` i projektfilen är den nya versionen. Gör en commit.
3. `AutoUpdate.zip` kommer från grenen `silverlight-autoupdate` (dess `AUTOUPDATE.md`), den sista versionen för Silverlight, som flyttar konsoler med 0.5.0 eller äldre till den här; den är densamma varje gång.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` bygger zip-filerna i `dist` och kontrollerar dem: att allt är committat, att versionsnumret är högre än den förra versionens, att paketet är från denna commit, att dess native images och licenser finns där och att inget från ett test är kvar i det. `-Trial` gör om det den hittar till varningar, för zip-filer som stannar på din dator. `.\tools\Release-Windows.ps1` bygger datorns, `Silverdash360-Windows-<version>.zip` (64-bitars Windows med sin egen .NET, och `files.txt` som namnger varje fil), med samma kontroller; datorversionens uppdatering tar bara den.
5. Fyll i `dist\release-notes.md`. Uppdateringsskärmen i 0.5.0 visar de första 12 raderna som oformaterad text, så hur uppdateringen går till kommer först.
6. Kör uppdateringstestet, som varje version måste klara: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. För Xbox 360-zip-filen och Windows-zip-filen i `dist` låter testet den förra versionen uppdatera sig själv till den nya, och den nya uppdatera sig själv till en senare (samma commit byggd igen som 999.0.0), var och en genom sin egen uppdatering från en server på datorn som svarar som GitHub gör. Windows-zip-filen provas på datorn, utan fönster; Xbox 360-zip-filen på en konsol där en dashboard körs med felsökningsservern på, i en egen mapp för testet (`-Folder`). Det som gick igenom hamnar i `dist\Silverdash360-<version>-update-test.json` med varje zip-fils SHA-256, så en zip-fil som byggs igen behöver testas igen. `tests/README.md` har detaljerna.
7. Tagga committen `v<version>`, pusha taggen och publicera med `.\tools\Publish-Release.ps1`: en förhandsversion (pre-release) med de fyra zip-filerna och deras `.sha256`-filer. Den publicerar ingenting om inte båda zip-filerna, som de är nu, har klarat uppdateringstestet (`-Check` kontrollerar bara). Kontrollera att `AutoUpdate.zip` är den första i namnordning: 0.5.0 tar den första zip-fil som finns.
8. Prova den från GitHubs egna filer innan varje dashboard erbjuds den: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` på en konsol (`update.url` i 0.5.2, se `AUTOUPDATE.md`). Gör den sedan till den senaste: `gh release edit v<version> --prerelease=false --latest`. Behåll `Silverdash360-<version>-build.txt`: den har commitarna och den runtime som versionen byggdes från.

## Dokumentationen { #the-documentation }

Den här webbplatsen är mappen `docs`, byggd med [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). En push till `master` som ändrar den publicerar den på GitHub Pages (`.github/workflows/docs.yml`). För att förhandsgranska den:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Felsökningsserver och tester { #debug-server-and-tests }

Medan felsökningsservern är på (när Inställningar > **Felsökningsserver** har slagit på den, eller från starten med en fil `debug-server` bredvid `default.xex`) tar den emot kommandon på TCP-port 4601, ett per rad, och svarar med en rad JSON: vad biblioteket innehåller, konsolens funktioner anropade direkt, minne, loggen, vad som finns på skärmen, knapptryckningar, bildfrekvenser och prestandatester av dashboardens eget arbete. Inställningarna visar dess adress. Inställningen sparas, så ett bygge som läggs över ett där den är på startar med den på; den har inget lösenord, så vem som helst i nätverket kan styra dashboarden medan den är på.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Det första kör API-, funktions- och prestandatesterna mot konsolen och kan jämföra prestanda med en tidigare körning; det andra är ett skal där du skriver kommandon. Se [tests/README.md](../tests/README.md) för kommandona, protokollet och hur du lägger till tester.

För att lägga ett nytt bygge på konsolen och starta det, via dashboardens egen FTP-server och felsökningsservern:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Den tar reda på var dashboarden körs från (annars `/Hdd1/Apps/Silverdash360`), laddar bara upp filerna som har ändrats, startar det nya bygget genom en mellanlagringsmapp så att ingen fil som körs skrivs över, kontrollerar att det kom igång och kör testerna som anges efter `--`. Se [Deploying a build](../tests/README.md#deploying-a-build).

## Köra i xenia-edge { #running-in-xenia-edge }

När ett bygge är gjort, från ADK:ns mapp:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Den skriver ut dashboardens logg allteftersom den skrivs och stoppar xenia efter det angivna antalet sekunder. Dashboarden läser sina paket med funktioner i konsolen som äldre versioner av xenia-edge inte har, så använd en aktuell. Systeminställningar kan inte läsa konsolens inställningar där.

xenia ger en titel som den startar en egen enhet, så dashboarden kan inte avgöra var den körs från, och xenias hårddisk har bara sin mapp `Content`. För att den ska spara sina inställningar, sitt bibliotek och sina bilder kopierar du paketet till `Content\Silverdash360` i xenias innehållsmapp och kör det därifrån: dashboarden hittar sig själv som `/Hdd1/Content/Silverdash360` och sparar sina data i `Data` bredvid. Ta bort `Data` för att börja som vid en ny installation.

### Skärmbilder till dokumentationen { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tar dokumentationens skärmbilder från en dashboard som körs med felsökningsservern på, på en konsol eller i xenia, ett språk i taget. `--test-library` fyller hyllorna med testbibliotekets titlar till dem:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Engelska är `docs/images/<name>.webp`, andra `<name>.<language>.webp`, som dokumentationens sidor på det språket visar ([Översätta dokumentationen](translating.md#translating-the-docs)).

### Testbiblioteket { #the-test-library }

För att prova gränssnittet med ett bibliotek av valfri storlek där lite är installerat, som i xenia, finns ett testbibliotek: påhittade paket för riktiga titlar, listade med konsolens egna. Hyllorna, filtren, sökningen, lagringen och titelsidorna behandlar dem som riktiga paket, och deras omslagsbilder och information kommer från x360db och xdb efter titel-ID, som för alla titlar. Inget av dem finns på en enhet, så att starta ett säger bara att det finns i testbiblioteket, och de sparas inte i bibliotekscachen.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Det behöver `tests/library/TestLibrary.tsv` kopierad bredvid `default.xex`, eftersom paketen inte har den. Felsökningsserverns `library.test` tar hur många titlar av varje sort: Xbox 360-spel, Arcade, Indie och XNA, spel till original-Xbox och appar, upp till 50 var här, eller `all` för alla, ungefär 7 000, eller `off`. `library.test` läser biblioteket igen direkt. I xenia, håll dig till ungefär 300 av varje sort: med fler stoppar xenia med "Overflowed stackpoints" medan biblioteket läses, vilket en konsol inte gör (den visar 1 000 av varje sort, ungefär 3 800 titlar, bredvid sina egna). De första 12 spelen har vart och ett ett speltillägg, en titeluppdatering och ett sparat spel, för titelsidans innehåll. De ligger på en egen lagringsenhet, **Testbibliotek** i hyllornas alternativ.

Titlarna är `tests/library/TestLibrary.tsv`, som `tools/test_library.py` gör: Xbox 360-spelen från x360db:s `games.json`, spelen till original-Xbox från xdb, och apparna från en uppackad appdump (`--apps <folder>`, varje apps mapp med dess `default.xex`, läst med xextool). Kör den igen för att uppdatera titlarna.

För att logga in en profil vid starten startar du xenia med `--logged_profile_slot_0_xuid=<offline XUID>`; xenia sparar flaggorna den får i sin konfiguration, så ta bort den raden där för att starta utan inloggad profil igen. Att logga in och ut medan dashboarden körs görs i xenias Profile-meny.

För felsökningsservern och FTP-servern startar du xenia med `--systemlink_transport=off`, om den har det alternativet: annars bär xenias System Link-emulering dashboardens sockets och inget lyssnar på datorn. xenia flyttar port 21 till 10021, och hårddisken har bara sin mapp `Content` där.

## Så fungerar den { #how-it-works }

Allt är C#. Konsolens egna funktioner anropas med `DllImport` efter ordningsnummer, med strukturer som skickas som fästa big-endian-buffertar: `NativeBuffer` och `BigEndian`, i `Common/`. Det i konsolen som är gemensamt för alla appar, dess skärm, handkontroller, guide, rutnät, skärmtangentbord och mediespelare, är Xbox360ADK:s.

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

Biblioteket läses på samma sätt som konsolens dashboard läser det:

1. **Innehåll**: `XamContentAggregateCreateEnumerator` över alla titlar, för gemensamt innehåll och för den inloggade profilen, som returnerar `XCONTENT_DATA_INTERNAL`-poster på 0x200 byte: av alla typer vid en första start eller en fullständig uppdatering, annars av de typer som startar spel och appar (se nedan).
2. **Metadata**: `XamContentGetMetaDataInternal` per paket, för namn, beskrivning, utgivare, version, storlek och miniatyrbilder.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` för gamerkortet, `XamUserCreateTitlesPlayedEnumerator` och `XamUserCreateAchievementEnumerator`, och `XamReadTile` för spelrutor och gamerbilder.
4. **Start**: `XamContentLaunchImageInternalEx` med paketets post, efter en kontroll av att det inte är delvis nedladdat eller skadat. En körbar fil från en mapp Apps eller Games startar med `XamLoaderLaunchTitleEx` och flaggorna 0, med sin mapp som enheten D:.
5. **FTP**: .NET:s blockerande `Socket`-objekt (`Services/NetSockets.cs`, över xsdk:s sockets på konsolens Winsock) i egna trådar, där varje väntan är en `Poll` på högst 250 ms så att den avbryts när en socket stängs, och kärnans filanrop på enheternas enhetssökvägar.

`LibraryCache` sparar posterna och huvudets metadata i mappen `Data` i mappen där dashboarden är installerad: konsolens paket och de körbara filerna i Apps och Games, desamma oavsett vem som är inloggad, i `library.bin`, och varje profils egna paket (dess sparade spel och teman) i `Profiles\<offline XUID>.bin`. Ett paket är profilens när profilens uppräkning hittade det, vad dess posts XUID än säger. Vid en start visas det sparade biblioteket först, konsolens paket med den inloggade profilens. Sedan listas bara de typer som startar spel och appar, med skivinstallationer och teman, igen: på en konsol kostar varje typ som listas över 2 s hur få paket den än har, plus ungefär 16 ms per paket, och de är några hundra av tusentals. De nio typerna listas samtidigt, en tråd var, eftersom konsolens listningar överlappar: 25 s en efter en, 13 s samtidigt (felsökningsserverns `library.types` tar tid på båda). Speltillägg, sparade spel, avatarföremål, videor och resten förblir som de sparades; en titels sida listar den titelns paket igen (ett speltillägg som innehåller en app, som Air Band gör, behåller det som hittades i det), och **Uppdatera biblioteket** i inställningarna listar allt. Bara paket som filerna inte känner till får sina huvuden lästa. När ingen är inloggad visas bara konsolens. När en profil loggar in eller ut från guiden ändras bara profilens del: den nya profilens fil och uppräkning läses, titlarna som den och den gamla profilen berör byggs igen (eller kopieras, när bara deras spelstatistik och sparade spel ändras), och konsolens paket förblir som de är. En inloggning under en uppdatering pausar uppdateringen tills profilen visas. Felsökningsserverns `library.profile` tar tid på det steg för steg och kontrollerar det mot en hel uppbyggnad. Läsningen av biblioteket, bilderna och Marketplace pausar medan användaren rör sig (`UiIdle`), och en sparning skrivs till en ny fil innan den gamla ersätts, så att den inte går förlorad om ett spel startas mitt i.

**Teman**: temat som används sparas per profil i `Data\CurrentTheme\<offline XUID>`: dess bakgrundsbilder och färgerna som räknats fram från den första, med `theme.txt` som namnger temat (`package:<title>/<file>` eller `builtin:<n>`). En start läser bara profilens temaval; när det namnger det sparade temat kommer bakgrundsbilderna och färgerna därifrån, utan att paketet monteras eller en bakgrundsbild provtas igen. Temafiler ändras inte, så namnet är allt som jämförs. Listan över de inbyggda temana läses från DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` på en konsol) bara när temaväljaren vill ha den. Ett bildtema som gjorts i Xbox Dashboard sparar sin bakgrundsbild som råa pixlar i stället för en JPEG: ` RGB`, bredden och höjden som big-endian-ord, sedan röda, gröna och blå byte en rad i taget; `WallpaperImage` gör om dem till pixlarna i en `WriteableBitmap` i bakgrunden. Temat som valts är också varje profils, och det för ingen inloggad, i `Data\ThemeChoice\<offline XUID or Nobody>.txt`; en utan val följer Xbox Dashboards tema, som för ingen inloggad är Silverdashs eget utseende. Teman från redigeraren sparas per profil i `Data\CustomTheme` och, när de sparas för alla, i `Data\SavedThemes`.

**Media**: musik och videor spelas upp genom ADK:ns `MediaPlayer` (FFmpeg, i `adkmedia.dll`, som läses in när något spelas upp första gången), som öppnar en fil på en enhet med dess enhetssökväg och en mediaservers med dess URL. `LocalMediaServer`, en HTTP-server på själva konsolen (port 4602, med en nyckel som slumpas fram vid varje start i varje URL), serverar bilder och de strömmar som insticksprogram vidarebefordrar. Mediaservrar hittas med en SSDP-sökning och bläddras genom sin ContentDirectory; `tests/dlna_server.py` är en liten en att prova med.

**Bilder** (`Services/MarketplaceArt.cs`): omslagsbild, bakgrund, banner och ruta kommer i första hand från [x360db](https://github.com/xenia-manager/x360db), dess egna kopior på GitHub Pages (`titles/<title ID>/artwork/`; ett spel till original-Xbox under sin Xbox Originals-utgåva, som Marketplace har den), sparade som `Data\Art\<title ID>\x360db-<file>`, för det som inte redan är sparat från Marketplace (bilder som sparats därifrån blir kvar). Omslagsbilden för ett spel till original-Xbox som x360db inte har kommer från [xdb](https://github.com/xemu-project/xdb), omslagets miniatyr på 256 gånger 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, så 4D530002 är `MS/002`), under spelets eget ID, sparad som `xdb-boxartlg.jpg`; utan dem, och för skärmbilder, från Xbox Marketplace (`download.xbox.com` och katalogen, över HTTP). En titels information (dess namn, beskrivning, genre, utvecklare, utgivare och utgivningsdatum) kommer också från x360db:s `info.json`, sparad som `x360db-info.json`, och från katalogen bara för en titel som x360db inte har. HTTPS går genom .NET:s `HttpClient` (`Compat/Https.cs`), med TLS från OpenSSL i `default.xex` och Mozillas rotcertifikat i `ssl\cert.pem`. En fil som en källa inte har lämnar en `.missing`-markering, som frågas efter igen efter 7 dagar, och en källa som inte kan nås lämnas i 2 minuter utan att hålla upp den andra. Felsökningsserverns `net.https <url>` gör en förfrågan på samma sätt.

**Systeminställningar** (`Services/ConsoleSettings.cs`): Xbox Dashboards konsolinställningar (dash 2.0.17559) lästa och skrivna som den gör: XConfig-inställningar genom `ExGetXConfigSetting`/`ExSetXConfigSetting` (användarkategori 3, Xbox-kategori 7), videodrivrutinens alternativ (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` och systemstyrenheten för fjärrkontrollen. Nätverksinställningar (`Services/NetworkSettings.cs`, `Native/XNet.cs`) går genom xams nätverkskonfiguration (`XnpLoadConfigParams`/`XnpSaveConfigParams`, sedan `XnpConfig`; xam sparar den krypterad i XConfig-kategori 5) och den trådlösa adapterns alternativ (`XNetGetOpt`/`XNetSetOpt`); Nätverksstatistik mäter med konsolens sockets, ett UDP-eko till `x1ds.xboxlive.com:3074`, en uppladdning till `networktest.xboxlive.com` och en HTTP-nedladdning från `speedtest.xboxlive.com`, som Xbox Dashboard gör. Systeminformation (`Services/SystemInfo.cs`) läser serienumret och konsol-ID:t med `XeKeysGetKey`/`XeKeysGetConsoleID`, kärnans versioner från dess exporter, och supportkoderna som Xbox Dashboard bygger dem, utom E och P: `XamPackageManagerGetAuthoritativeManifestVersion` får konsolen att krascha när en app anropar den, så de två utelämnas. För en HDMI- eller DVI-skärm lägger upplösningslistan till lägena som `VdEnumerateVideoModes` ger, och när de inte kan listas visas HDTV-listan i stället. En upplösning registreras med `VdSetDisplayModeOverride`, och `VdSetDisplayMode` ställer sedan utgången i det läge som inställningarna och åsidosättningen ger. Kärnan glömmer åsidosättningen när en titel avslutas och räknar ut läget enbart från inställningarna, och på HDMI ger de bara lägen på 60 Hz; därför sparas ett läge som de inte ger (576p, 720p eller 1080p i 50 Hz, eller en timing som provas) i `Data\display-mode.txt` och ställs in igen vid varje start innan skärmen öppnas (`Services/DisplayModes.cs`), och släpps när kabeln byts. Dess listor, de 83 tidszonerna, 42 språkversionerna och språklistorna, finns i `ConsoleSettingsTables.cs`. Silverdash360 startar sedan om, för att öppna sin skärm i den nya storleken, och för en upplösning sparar den den gamla i `Data\display-trial.txt` för att sätta tillbaka om inte starten i den nya bekräftas inom 10 sekunder. När den startas om från en inställningssida går den tillbaka till den sidan genom avsnittet Inställningar och Systeminställningar (`Data\settings-return.txt`), så att B går tillbaka samma väg. Systemstyrenhetens set-kommandon (Fjärrkontrolls 0x95) skickas utan svarsbuffert: `HalSendSMCMessage` väntar på ett svar medan kärnan hålls, och de skickar inget. Felsökningsserverns `xconfig.get <category> <setting> <size>` och `xconfig.av` läser dem. `display.state` ger utgångens läge, kabeln, videoflaggorna och de lägen som skärmen tar emot; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` ställer in vilket läge som helst som kärnan har en timing för i den frekvensen, som inställningarna under Display gör (upplösningsinställningen och kabelns timing, 0x2B), säger om inställningarna ensamma ger det, tar det i bruk och startar om (med `test` frågar den bara); `display.state` visar åsidosättningen som gäller; `display.regs <index> [count]` läser skärmstyrenhetens register; `display.clear` rensar åsidosättningen och det sparade läget.

**Uppdateringar**: den senaste versionen kommer från GitHubs API över HTTPS, i en bakgrundstråd, och dess `Silverdash360-Xbox360-<version>.zip` laddas ned till `_release` i dashboardens mapp, kontrolleras mot versionens storlek och SHA-256 och packas upp där. Varje fil läggs sedan på plats genom ett namnbyte och den som den ersätter flyttas till `bak` (systemet tillåter det för en fil som används), tillsammans med de DLL-filer som den nya versionens `files.txt` inte namnger, eftersom konsolens runtime läser in varje DLL i mappen; ett fel sätter tillbaka de gamla. Därefter startar dashboarden om. Felsökningsserverns `update.check`, `update.verify` och `update.install` testar det.

## Bygga ut den { #extending-it }

- **Ett annat utseende**: implementera `IDashboardShell` och lägg till det med `ShellRegistry.Register` under ett id; inställningen `Shell` väljer det vid nästa start (är id:t okänt startar navet). Ett skal har sin startsida och eventuella egna sidor, och namnger sina avsnitt med id för felsökningsservern och `ShellFlows`; det ritar listorna i `Lists/` på sitt eget sätt och öppnar de gemensamma sidorna genom `DashboardContext`. Skapa en `ShellFlows` och säg till när startsidan visas och lämnas, så att välkomstskärmen, skärmtestet och uppdateringar erbjuds som i navet. Ett skal kan också byggas separat, som ett insticksprogram: en assembly i `Shells\` bredvid `default.xex` med `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, som refererar till Silverdashs bygge utan att kopiera det (kodförrådet Silverdash360-Blades är ett sådant). Inställningarna erbjuder då "Dashboardstil"; en fil med namnet `shell-hub` bredvid `default.xex` startar navet vad inställningen än säger.
- **Ett nytt avsnitt i navet**: implementera `IDashboardModule` (eller ärv från `DashboardModule`) och lägg till det i `ModuleRegistry`, eller anropa `ModuleRegistry.Register` innan navet visas. Ett avsnitt ger en vy, en rubrik, en ordning och en knappförklaring, och lämnar styrknappens vänstra och högra kanter till navet med `ForwardEdges`.
- **En ny grundläggande inställning**: lägg till en `BasicSetting` i `BasicSettings.All` med `Since` ett högre än den nyaste. Inställningarna listar den, och välkomstskärmen öppnas en gång efter uppdateringen som tar med den, med den märkt ny.
- **Skilja fler appar från spel**: lägg till en `ITitleClassifier` i `Library.Classifiers`. Klassificerarna tillfrågas i ordning och det första svaret vinner.
- **En annan innehållskälla**: implementera `IContentSource`, till exempel för att lista paket från en nätverksresurs, och skicka den till `Library`.
- **En ny vy av titlar**: ADK:ns `TileGrid` tar vilken `ITileTemplate` som helst. Dess `RowTemplate` gör rader från en `RowData`-beskrivning, och `CoverTileTemplate` här gör omslag.
