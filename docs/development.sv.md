# Utveckling { #development }

Silverdash360 är C# och XAML för Xbox 360:s Silverlight-plattform, byggd med [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK:n.

## Bygga { #building }

Du behöver det som Silverlight360 behöver (se dess [kom igång-guide](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), inklusive en runtimeprofil (se [Runtime](#the-runtime)). Först, en gång efter kloningen, i PowerShell:

```powershell
.\tools\Configure.ps1
```

Den hittar Silverlight360: `-Sdk <folder>`, miljövariabeln `SILVERLIGHT360`, den senaste konfigurationen eller en klon `Silverlight360` bredvid det här kodförrådet; om ingen finns erbjuder den sig att klona den där (`-CloneSdk` utan att fråga). Sedan kör den Silverlight360:s egen `tools\Configure.ps1`, som kontrollerar MSBuild, Silverlight 3 SDK och runtimeprofilen, hämtar XboxNGen och hittar xenia-edge (eller erbjuder sig att ladda ned den); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` och `-NonInteractive` skickas vidare till den. Sedan laddar den ned versionen av [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), som paketet behöver för HTTPS, kontrollerar den mot dess SHA-256 och packar upp den i `lib\Silverlight360.Https` (git ignorerar den). Sist kontrollerar den vad det här kodförrådets andra verktyg behöver, allt valfritt, eftersom bygget inte behöver något av det: Python 3.7 eller senare för `tools\deploy.py`, `tools\screenshot.py` och testerna, GitHub CLI för `tools\Release.ps1` och MkDocs för dokumentationen. Det den hittade sparas i `config.json` (git ignorerar den), så att de andra verktygen inte behöver `-Sdk`; `.\tools\Configure.ps1 -Show` skriver ut det. Kör den igen efter att du har installerat något den rapporterar saknas, eller för att uppdatera XboxNGen.

Sedan:

```powershell
.\tools\Build.ps1 -Debug
```

Varje bygge är ett av två:

- `-Debug` startar med felsökningsservern på (se nedan) och hamnar i `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` och testerna använder det.
- `-Release` startar med felsökningsservern av, tills Inställningar > **Felsökningsserver** slår på den, och hamnar i `src\Silverdash360\bin\Release\xbox\`. Byggen för andra är sådana. `tools\Run.ps1 -Release` kör det.

Båda kompilerar `Silverdash360.dll` till en native image, `Silverdash360.ni.dll`, med [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (som SDK:ns `Build-XboxApp.ps1` gör som standard; se dess sida om [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), så att dashboardens kod körs kompilerad i stället för genom runtimens IL-tolk: på en konsol körs dess prestandatester tiotals till hundratals gånger snabbare. Det kör [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b eller senare), den som `tools\Configure.ps1` konfigurerade, i ungefär en minut, och kan inte göras medan en annan xenia-edge körs. `-NoNGen` bygger utan avbildningen, snabbare; det paketet körs tolkat. Avbildningen är osignerad, vilket konsolerna som Silverdash360 körs på tillåter.

En avbildning är bunden till exakt den `Silverdash360.dll` den gjordes från: en som ligger kvar bredvid en nyare `Silverdash360.dll` stoppar runtimen när den startar. Ett bygge har alltid en som passar eller ingen, och `tools\deploy.py`, `tools\Run.ps1 -Install` och uppdateringen i appen byter namn på eller tar bort en installerad avbildning när det de lägger in inte har någon. Inställningarna listar **XboxNGen** medan avbildningen är inläst, som XboxNGens licens begär.

`-AppOnly` skriver bara Silverdash360:s egna filer, utan runtimen men med native image, till `bin\<Debug|Release>\app\`. Avbildningen görs först i hela paketet, som stannar i `bin\<Debug|Release>\xbox\`, och passar bara en runtime som gjorts från samma donatorapp som SDK:ns profil (Plex, som baspaketets); `-NoNGen` utelämnar den. `-Sdk` väljer en annan SDK än den som `Configure.ps1` hittade, som miljövariabeln `SILVERLIGHT360` gör.

Paketet körs som titeln som SDK:ns runtimeprofil kom från (Plex som standard), så det startas som den appen. Felsökningsservern lyssnar på port 4601 utan lösenord, vilket är anledningen till att Release-byggen har den av: om den slås på kan vem som helst i nätverket styra dashboarden.

## Runtime { #the-runtime }

Silverdash360 körs på Silverlight-plattformen som konsolens egna appar levererades med: runtimen (`default.xex`, `xcoreclr.dll`, `agcore.dll` och resten) och dess ramverksassemblyer. De är Microsofts och donatorappens, så versionerna på GitHub har bara Silverdash360:s egna filer, och användare får runtimen med baspaketet från [Digiex-tråden](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (se [Installation](install.md)). För att bygga Silverdash360, eller för att göra baspaketet, gör du runtimen själv från Plex-appen för Xbox 360, version 0.0.0.7, uppackad; [Silverlight360:s kom igång-guide](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) säger var du får tag i den och hur du packar upp den. I PowerShell i mappen Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Runtimen är mappen `runtime\plex-2015\package` som den gör, en gång för alla versioner av Silverdash360. Ett bygge lägger ihop den och Silverdash360:s filer; det gör också att kopiera en versions zip-filer över en kopia av den mappen. Paketets `default.xex` är plattformens, ändrad så att donatorappens titel tas bort, så den startar bara på en konsol som kör homebrew.

## Versioner { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` gör ett Release-bygge av Silverdash360:s egna filer (`Build.ps1 -Release -AppOnly`, de som SDK:ns `XboxAppOnly` listar), zippar dem med en `INSTALL.txt` och publicerar zip-filen på GitHub Releases med commitarna sedan förra versionen som versionsinformation. Zip-filen har ingen `default.xex`, runtime eller ramverksassemblyer, och inga avbildningar av dem: de är Microsofts och donatorappens, och skriptet stoppar om en finns där, så den som installerar den lägger den över baspaketet eller en egen runtimeprofil.

Zip-filen har alltid också native image för sin `Silverdash360.dll`, som bygget gör i hela Release-paketet, och `NativeImage.txt`, runtimen som avbildningen gjordes mot: var och en av runtimens native images och `xcoreclr.dll`, med sin storlek. Baspaketets runtime är den (Plex). Uppdateringen i appen installerar avbildningen bara när filerna i dashboardens mapp stämmer med uppgifterna; annars utelämnar den avbildningen och dashboarden körs tolkat. `INSTALL.txt` säger att den ska utelämnas för hand över en annan runtime.

Varje version har ett högre versionsnummer än den förra, taggad `v<version>`. Det är `Silverdash360Version` i `Silverdash360.csproj` när det är högre än förra versionens, så att en minor- eller major-version kan sättas för hand; annars höjer skriptet förra versionens patchnummer (eller den del som `-Bump Minor` eller `-Bump Major` anger). Ett nytt versionsnummer committas till projektfilen och den commiten pushas, så att versionen byggs och taggas från den; allt före den måste redan vara committat och pushat. Versionens titel har byggnumret som inställningarna visar. Skriptet behöver GitHub CLI (`gh`) inloggad. `-DryRun` visar versionsnumret, bygger zip-filen och visar versionsinformationen, utan att committa, pusha eller publicera. `-Highlight 'Huge performance improvements'` lägger rader överst i versionsinformationen, ovanför commitarna; uppdateringsskärmen visar informationens första rader. `-NotesFile <file>` använder en Markdown-fil med versionsinformation skriven för dashboardens användare i stället för commitarna; uppdateringsskärmen visar dess första 12 rader som vanlig text, så lägg det viktigaste först, en rad var.

`.\tools\Release.ps1 -Console` gör baspaketet som [Digiex-tråden](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) erbjuder, och släpper ingenting: hela Release-paketet, runtimen inräknad, i en mapp `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) att kopiera till konsolen. Det har donatorappens och Microsofts filer, så det läggs upp på Digiex i stället för på GitHub. Bredvid mappen har det `install_updates.cmd` och `install_updates.command` (`tools\package`), som laddar ned den senaste versionen från GitHub och lägger dess filer i mappen som dashboardens egen uppdatering gör: kontrollerade mot GitHubs SHA-256, utan `INSTALL.txt`, och utan native images över en annan runtime än den som `NativeImage.txt` listar.

## Dokumentationen { #the-documentation }

Den här webbplatsen är mappen `docs`, byggd med [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). En push till `master` som ändrar den publicerar den på GitHub Pages (`.github/workflows/docs.yml`). För att förhandsgranska den:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Felsökningsserver och tester { #debug-server-and-tests }

Medan felsökningsservern är på (från starten i ett Debug-bygge; i ett Release-bygge när Inställningar > **Felsökningsserver** slår på den) tar den emot kommandon på TCP-port 4601, ett per rad, och svarar med en rad JSON: vad biblioteket innehåller, konsolens funktioner anropade direkt, minne, loggen, vad som finns på skärmen, knapptryckningar, bildfrekvenser och prestandatester av dashboardens eget arbete. Inställningarna visar dess adress. Inställningen sparas, så ett bygge som läggs över ett där den är på startar med den på; den har inget lösenord, så vem som helst i nätverket kan styra dashboarden medan den är på.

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

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` ger xenia en egen innehållsmapp, så att dashboarden kan provas på en känd uppsättning paket utan att röra xenias (se [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Dashboarden behöver XAM-funktionerna nedan, som xenia-edge inte har än; de finns på grenen `pr-dashboard-content`, för att föreslås för xenia-edge.

| Funktion | Vad dashboarden använder den till |
|---|---|
| `XamContentAggregateCreateEnumerator` | Alla paket för alla titlar, som konsolens dashboard listar dem |
| `XamContentGetMetaDataInternal` | Ett pakethuvuds namn, beskrivning och bilder |
| `XamContentLaunchImageInternalEx` | Starta ett paket |

xenias hårddisk har bara sin mapp `Content`, så ett bygge som körs från `bin\Debug\xbox` kan inte spara sitt bibliotek, sina bilder eller loggar. För att det ska spara dem installerar du det under innehållsmappen: `-Install` kopierar bygget till `<ContentRoot>\Silverdash360` och kör det därifrån, där dashboarden hittar sig själv som `/Hdd1/Content/Silverdash360` och sparar sina data i `Data` bredvid. `-Fresh` tar bort den `Data` först, som vid en ny installation.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Skärmbilder till dokumentationen { #screenshots-for-the-docs }

`tools/docs_screenshots.py` tar dokumentationens skärmbilder från en dashboard som körs; `tools/Screenshots.ps1` gör det i xenia, ett språk i taget, som en konsol inställd på det språket och ett land som talar det, med testbibliotekets titlar:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Engelska är `docs/images/<name>.webp`, andra `<name>.<language>.webp`, som dokumentationens sidor på det språket visar ([Översätta dokumentationen](translating.md#translating-the-docs)).

### Testbiblioteket { #the-test-library }

För att prova gränssnittet med ett bibliotek av valfri storlek där lite är installerat, som i xenia, har Debug-byggen ett testbibliotek: påhittade paket för riktiga titlar, listade med konsolens egna. Hyllorna, filtren, sökningen, lagringen och titelsidorna behandlar dem som riktiga paket, och deras omslagsbilder och information kommer från x360db och xdb efter titel-ID, som för alla titlar. Inget av dem finns på en enhet, så att starta ett säger bara att det finns i testbiblioteket, och de sparas inte i bibliotekscachen.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (eller felsökningsserverns `library.test`, även på en konsol) tar hur många titlar av varje sort: Xbox 360-spel, Arcade, Indie och XNA, spel till original-Xbox och appar, upp till 50 var här, eller `all` för alla, ungefär 7 000, eller `off`. `library.test` läser biblioteket igen direkt. I xenia, håll dig till ungefär 300 av varje sort: med fler stoppar xenia med "Overflowed stackpoints" medan biblioteket läses, vilket en konsol inte gör (den visar 1 000 av varje sort, ungefär 3 800 titlar, bredvid sina egna). De första 12 spelen har vart och ett ett speltillägg, en titeluppdatering och ett sparat spel, för titelsidans innehåll. De ligger på en egen lagringsenhet, **Testbibliotek** i hyllornas alternativ.

Titlarna är `tests/library/TestLibrary.tsv`, som `tools/test_library.py` gör: Xbox 360-spelen från x360db:s `games.json`, spelen till original-Xbox från xdb, och apparna från en uppackad appdump (`--apps <folder>`, varje apps mapp med dess `default.xex`, läst med xextool). Kör den igen för att uppdatera titlarna.

För att logga in en profil vid starten skickar du `--logged_profile_slot_0_xuid=<offline XUID>` i `-ExtraArgs`; xenia sparar flaggorna den får i sin konfiguration, så ta bort den raden där för att starta utan inloggad profil igen. Att logga in och ut medan dashboarden körs görs i xenias Profile-meny.

Dashboarden skriver vad den gör till xenias logg som `(DbgPrint) [Silverdash] ...`. För FTP-servern, kör med `--systemlink_transport=off` (till exempel `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): annars bär xenias System Link-emulering dashboardens sockets och inget lyssnar på datorn. xenia flyttar port 21 till 10021, och hårddisken har bara sin mapp `Content` där.

## Så fungerar den { #how-it-works }

Allt är C#. Konsolens egna funktioner anropas med `DllImport` efter ordningsnummer, med strukturer som skickas som fästa big-endian-buffertar: `NativeBuffer` och `BigEndian`, från Silverlight360:s gemensamma bibliotek, Silverlight360.Common ([dess dokumentation](https://digiex.github.io/Silverlight360/common-library/)), som SDK:ns bygge refererar till och paketerar bredvid `Silverdash360.dll`, med sin egen native image.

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

Biblioteket läses på samma sätt som konsolens dashboard läser det:

1. **Innehåll**: `XamContentAggregateCreateEnumerator` över alla titlar, för gemensamt innehåll och för den inloggade profilen, som returnerar `XCONTENT_DATA_INTERNAL`-poster på 0x200 byte: av alla typer vid en första start eller en fullständig uppdatering, annars av de typer som startar spel och appar (se nedan).
2. **Metadata**: `XamContentGetMetaDataInternal` per paket, för namn, beskrivning, utgivare, version, storlek och miniatyrbilder.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` för gamerkortet, `XamUserCreateTitlesPlayedEnumerator` och `XamUserCreateAchievementEnumerator`, och `XamReadTile` för spelrutor och gamerbilder.
4. **Start**: `XamContentLaunchImageInternalEx` med paketets post, efter en kontroll av att det inte är delvis nedladdat eller skadat. En körbar fil från en mapp Apps eller Games startar med `XamLoaderLaunchTitleEx` och flaggorna 0, med sin mapp som enheten D:.
5. **FTP**: konsolens Winsock (`Socket`: `Services/NetSockets.cs`) i egna trådar, och kärnans filanrop på enheternas enhetssökvägar.

`LibraryCache` sparar posterna och huvudets metadata i mappen `Data` i mappen där dashboarden är installerad: konsolens paket och de körbara filerna i Apps och Games, desamma oavsett vem som är inloggad, i `library.bin`, och varje profils egna paket (dess sparade spel och teman) i `Profiles\<offline XUID>.bin`. Ett paket är profilens när profilens uppräkning hittade det, vad dess posts XUID än säger. Vid en start visas det sparade biblioteket först, konsolens paket med den inloggade profilens. Sedan listas bara de typer som startar spel och appar, med skivinstallationer och teman, igen: på en konsol kostar varje typ som listas över 2 s hur få paket den än har, plus ungefär 16 ms per paket, och de är några hundra av tusentals. De nio typerna listas samtidigt, en tråd var, eftersom konsolens listningar överlappar: 25 s en efter en, 13 s samtidigt (felsökningsserverns `library.types` tar tid på båda). Speltillägg, sparade spel, avatarföremål, videor och resten förblir som de sparades; en titels sida listar den titelns paket igen (ett speltillägg som innehåller en app, som Air Band gör, behåller det som hittades i det), och **Uppdatera biblioteket** i inställningarna listar allt. Bara paket som filerna inte känner till får sina huvuden lästa. När ingen är inloggad visas bara konsolens. När en profil loggar in eller ut från guiden ändras bara profilens del: den nya profilens fil och uppräkning läses, titlarna som den och den gamla profilen berör byggs igen (eller kopieras, när bara deras spelstatistik och sparade spel ändras), och konsolens paket förblir som de är. En inloggning under en uppdatering pausar uppdateringen tills profilen visas. Felsökningsserverns `library.profile` tar tid på det steg för steg och kontrollerar det mot en hel uppbyggnad. Läsningen av biblioteket, bilderna och Marketplace pausar medan användaren rör sig (`UiIdle`), och en sparning skrivs till en ny fil innan den gamla ersätts, så att den inte går förlorad om ett spel startas mitt i.

**Teman**: temat som används sparas per profil i `Data\CurrentTheme\<offline XUID>`: dess bakgrundsbilder och färgerna som räknats fram från den första, med `theme.txt` som namnger temat (`package:<title>/<file>` eller `builtin:<n>`). En start läser bara profilens temaval; när det namnger det sparade temat kommer bakgrundsbilderna och färgerna därifrån, utan att paketet monteras eller en bakgrundsbild provtas igen. Temafiler ändras inte, så namnet är allt som jämförs. Listan över de inbyggda temana läses från DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` på en konsol) bara när temaväljaren vill ha den. Ett bildtema som gjorts i Xbox Dashboard sparar sin bakgrundsbild som råa pixlar i stället för en JPEG: ` RGB`, bredden och höjden som big-endian-ord, sedan röda, gröna och blå byte en rad i taget; `WallpaperImage` gör om dem till pixlarna i en `WriteableBitmap` i bakgrunden. Temat som valts är också varje profils, och det för ingen inloggad, i `Data\ThemeChoice\<offline XUID or Nobody>.txt`; en utan val följer Xbox Dashboards tema, som för ingen inloggad är Silverdashs eget utseende. Teman från redigeraren sparas per profil i `Data\CustomTheme` och, när de sparas för alla, i `Data\SavedThemes`.

**Media**: plattformens spelare spelar bara upp från en URI, så dashboarden serverar en fil på en enhet till den över HTTP på själva konsolen (port 4602, med en nyckel som slumpas fram vid varje start i varje URL). En mediaservers filer går genom samma server, eftersom spelaren inte spelar upp från en annan maskin. Mediaservrar hittas med en SSDP-sökning och bläddras genom sin ContentDirectory; `tests/dlna_server.py` är en liten en att prova med.

**Bilder** (`Services/MarketplaceArt.cs`): omslagsbild, bakgrund, banner och ruta kommer i första hand från [x360db](https://github.com/xenia-manager/x360db), dess egna kopior på GitHub Pages (`titles/<title ID>/artwork/`; ett spel till original-Xbox under sin Xbox Originals-utgåva, som Marketplace har den), sparade som `Data\Art\<title ID>\x360db-<file>`, för det som inte redan är sparat från Marketplace (bilder som sparats därifrån blir kvar). Omslagsbilden för ett spel till original-Xbox som x360db inte har kommer från [xdb](https://github.com/xemu-project/xdb), omslagets miniatyr på 256 gånger 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, så 4D530002 är `MS/002`), under spelets eget ID, sparad som `xdb-boxartlg.jpg`; utan dem, och för skärmbilder, från Xbox Marketplace (`download.xbox.com` och katalogen, över HTTP). En titels information (dess namn, beskrivning, genre, utvecklare, utgivare och utgivningsdatum) kommer också från x360db:s `info.json`, sparad som `x360db-info.json`, och från katalogen bara för en titel som x360db inte har. GitHub serverar bara HTTPS. Plattformens `HttpWebRequest` klarar HTTPS, men bara med konsolens gamla certifikatutfärdare (den når `api.github.com` och GitHub Pages i dag, inte `github.com` eller `example.com`) och på UI-tråden, så det går genom [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl på Mbed TLS med TLS 1.2 och 1.3, som `https360.dll` bredvid `default.xex` med `cacert.pem`, Mozillas rotcertifikat, anropad genom `HttpsClient` i `Silverlight360.Https.dll`, som projektet refererar till. Appen startar den med en heap på 16 MB (`App.xaml.cs`), inte bibliotekets 96 MB. `tools\Configure.ps1` laddar ned dem från dess version på GitHub, kontrollerade mot dess SHA-256, till `lib/Silverlight360.Https` (git ignorerar den); en nyare version är en ändring av `$httpsVersion` och `$httpsSha256` där. Den läses in på 0x8D000000, en basadress som är ledig i en Silverlight-apps process på konsolen. En fil som en källa inte har lämnar en `.missing`-markering, som frågas efter igen efter 7 dagar, och en källa som inte kan nås lämnas i 2 minuter utan att hålla upp den andra. Felsökningsserverns `net.https <url>` gör en förfrågan genom Silverlight360.Https. `net.dropin` registrerar Silverlight360.Https drop-in (`HttpsRequestCreator`) för `https://` tills dashboarden startar om, så att `net.fetch` (en `HttpWebRequest`) och `net.webclient` (en `WebClient` GET, eller med en kropp en POST) går genom den; dashboarden själv registrerar den inte.

**Systeminställningar** (`Services/ConsoleSettings.cs`): Xbox Dashboards konsolinställningar (dash 2.0.17559) lästa och skrivna som den gör: XConfig-inställningar genom `ExGetXConfigSetting`/`ExSetXConfigSetting` (användarkategori 3, Xbox-kategori 7), videodrivrutinens alternativ (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` och systemstyrenheten för fjärrkontrollen. Nätverksinställningar (`Services/NetworkSettings.cs`, `Native/XNet.cs`) går genom xams nätverkskonfiguration (`XnpLoadConfigParams`/`XnpSaveConfigParams`, sedan `XnpConfig`; xam sparar den krypterad i XConfig-kategori 5) och den trådlösa adapterns alternativ (`XNetGetOpt`/`XNetSetOpt`); Nätverksstatistik mäter med konsolens sockets, ett UDP-eko till `x1ds.xboxlive.com:3074`, en uppladdning till `networktest.xboxlive.com` och en HTTP-nedladdning från `speedtest.xboxlive.com`, som Xbox Dashboard gör. Systeminformation (`Services/SystemInfo.cs`) läser serienumret och konsol-ID:t med `XeKeysGetKey`/`XeKeysGetConsoleID`, kärnans versioner från dess exporter, och supportkoderna som Xbox Dashboard bygger dem, utom E och P: `XamPackageManagerGetAuthoritativeManifestVersion` får konsolen att krascha när en app anropar den, så de två utelämnas. För en HDMI- eller DVI-skärm lägger upplösningslistan till lägena som `VdEnumerateVideoModes` ger, men den anropar tillbaka till hanterad kod, vilket konsolens runtime vägrar (xenias skärm kommer aldrig så långt); HDTV-listan visas i stället. En upplösning registreras med `VdSetDisplayModeOverride` till skärmens nästa start. Dess listor, de 83 tidszonerna, 42 språkversionerna och språklistorna, finns i `ConsoleSettingsTables.cs`. Xbox Dashboard tar en videoinställning i bruk genom att återställa sin egen skärm; Silverdash360 startar om i stället, och för en upplösning sparar den den gamla i `Data\display-trial.txt` för att sätta tillbaka om inte starten i den nya bekräftas inom 10 sekunder. När den startas om från en inställningssida går den tillbaka till den sidan genom avsnittet Inställningar och Systeminställningar (`Data\settings-return.txt`), så att B går tillbaka samma väg. Systemstyrenhetens set-kommandon (Fjärrkontrolls 0x95) skickas utan svarsbuffert: `HalSendSMCMessage` väntar på ett svar medan kärnan hålls, och de skickar inget. Felsökningsserverns `xconfig.get <category> <setting> <size>` och `xconfig.av` läser dem.

**Uppdateringar**: den senaste versionen kommer från GitHubs API över HTTPS genom Silverlight360.Https (se **Bilder**), i en bakgrundstråd, och zip-filen från versionens nedladdning, som följer dess omdirigering till GitHubs fillagring. 0.1.4 och tidigare hämtar genom plattformens `HttpWebRequest`, som når GitHubs API med konsolens egna certifikatutfärdare; Silverlight360.Https håller uppdateringarna igång om GitHubs certifikat flyttar till en utfärdare som konsolen inte känner till. Zip-filen kontrolleras mot versionens storlek och SHA-256, dess filer skrivs bredvid dashboardens som `.new`, varje fil som körs byter namn till `.old` (systemet tillåter det för en fil som används) och den nya läggs på dess plats; ett fel sätter tillbaka de gamla. En versions native image läggs bara in över den runtime som dess `NativeImage.txt` anger; utan den byter uppdateringen också namn på en installerad `Silverdash360.ni.dll` till `.old`, och dashboarden körs tolkat. Dashboarden startar om, och nästa start tar bort `.old`-filerna. Debug-byggen letar inte av sig själva; felsökningsserverns `update.check`, `update.verify` och `update.install` testar det.

## Bygga ut den { #extending-it }

- **Ett nytt avsnitt i navet**: implementera `IDashboardModule` (eller ärv från `DashboardModule`) och lägg till det i `ModuleRegistry`, eller anropa `ModuleRegistry.Register` innan navet visas. Ett avsnitt ger en vy, en rubrik, en ordning och en knappförklaring, och lämnar styrknappens vänstra och högra kanter till navet med `ForwardEdges`.
- **En ny grundläggande inställning**: lägg till en `BasicSetting` i `BasicSettings.All` med `Since` ett högre än den nyaste. Inställningarna listar den, och välkomstskärmen öppnas en gång efter uppdateringen som tar med den, med den märkt ny.
- **Skilja fler appar från spel**: lägg till en `ITitleClassifier` i `Library.Classifiers`. Klassificerarna tillfrågas i ordning och det första svaret vinner.
- **En annan innehållskälla**: implementera `IContentSource`, till exempel för att lista paket från en nätverksresurs, och skicka den till `Library`.
- **En ny vy av titlar**: `TileGrid` tar vilken `ITileTemplate` som helst. `RowTemplate` gör rader från en `RowData`-beskrivning, och `CoverTileTemplate` gör omslag.
