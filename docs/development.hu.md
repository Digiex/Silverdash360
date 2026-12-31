# Fejlesztés { #development }

A Silverdash360 C# és XAML, .NET 10-en és Avalonián, az Xbox 360-ra az [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) segítségével fordítva.

## Fordítás { #building }

Windows, a [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) és az Xbox360ADK kell hozzá, ez utóbbi egy `Xbox360ADK` nevű mappában a tárház mellett, vagy bárhol máshol, ha a mappáját az `ADK360` környezeti változó megadja. Az ADK [kiadásaiban](https://github.com/Digiex/Xbox360ADK/releases) lévő zipben a konzol runtime-ja már lefordítva benne van; a tárháza klónjához [forrásból kell lefordítani](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md) egyet. Az előre fordításhoz (ahead of time) a [xenia-edge](https://github.com/has207/xenia-edge) is kell, amelynek a helyét egyszer kell megadni az ADK-nak, a mappájából, PowerShellben:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Ezután ugyanabból a mappából:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

A csomag a `src\Silverdash360\bin\Release\xbox\` mappában van: minden benne van, amin a Silverdash360 fut, ezért másold a mappát a konzolra, és indítsd el a benne lévő `default.xex` fájlt.

- Az `-Aot` előre lefordítja a kódot natív képekké (native image), ezek a `.ni.dll` fájlok. A fordító a konzol sajátja, ezért a xeniában fut, vagy a `-CompileOn Devkit` kapcsolóval egy fejlesztői készleten. Az `aot-assemblies.txt` a lefordítandó szerelvényeket sorolja fel, az `app.aotprofile` pedig a metódusokat. Lásd az ADK [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) oldalát.
- Nélküle a build gyorsabb, és nem kell hozzá xenia, de a konzol futás közben fordítja a kódot: a Silverdash360 így 18 másodperc alatt indult el, a körülbelül 5 helyett.
- A hibakereső kiszolgáló ki van kapcsolva, amíg a Beállítások > **Hibakereső kiszolgáló** be nem kapcsolja. Egy `debug-server` nevű fájl a `default.xex` mellett minden indításkor bekapcsolja, amíg ott van; ez teszteléshez való. Nincs jelszava, ezért a másoknak szánt buildekből hagyd ki a fájlt.

A PC-s verzió külön projekt (lásd: [PC-n](pc.md#building-it)). Az [AVALONIA.md](../AVALONIA.md) jegyzeteket tartalmaz arról, hogyan született a konzolos verzió, és milyen mérések készültek, a [PLUGINS.md](../PLUGINS.md) pedig a bővítmények és az irányítópult-stílusok készítéséről szól.

## Kiadás készítése { #releasing }

1. A tesztek sikeresen lefutnak egy konzolon, bolti konzolokon is (`tests/run_tests.py`), azzal a builddel, amely kiadásra kerül.
2. A `docs` és a képei azt írják le, amit az új verzió csinál, és a projektfájlban a `Silverdash360Version` az új verzió. Commitold.
3. Az `AutoUpdate.zip` a `silverlight-autoupdate` ágból való (lásd ott: `AUTOUPDATE.md`): ez az utolsó, Silverlightra készült verzió, amely a 0.5.0-s vagy régebbi verziójú konzolokat erre állítja át; minden kiadásban ugyanaz.
4. A `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` a `dist` mappába készíti el a zipeket, és ellenőrzi őket: minden commitolva van, a verzió magasabb az előző kiadásénál, a csomag ebből a commitból való, a natív képei és a licencei megvannak, és nem maradt benne semmi egy tesztből. A `-Trial` figyelmeztetéssé alakítja, amit talál, olyan zipekhez, amelyek a PC-den maradnak. A `.\tools\Release-Windows.ps1` a PC-s zipet készíti el, a `Silverdash360-Windows-<version>.zip` fájlt (64 bites Windowsra, saját .NET-tel és az összes fájlt megnevező `files.txt` fájllal), ugyanezekkel az ellenőrzésekkel; a PC-s build frissítője csak ezt fogadja el.
5. Töltsd ki a `dist\release-notes.md` fájlt. A 0.5.0 frissítési képernyője az első 12 sort mutatja egyszerű szövegként, ezért az jöjjön először, hogyan zajlik a frissítés.
6. Futtasd le a frissítési tesztet, amelyen minden kiadásnak át kell mennie: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. A `dist` mappában lévő, Xbox 360-ra és Windowsra készült zipnél az utolsó kiadást saját magával frissítteti az új verzióra, az új verziót pedig egy későbbire (ugyanaz a commit, újra buildelve 999.0.0-ként), mindegyiket a saját frissítőjével, egy olyan kiszolgálóról a PC-n, amely úgy válaszol, mint a GitHub. A Windowsra készült zipet a PC-n próbálja ki, ablak nélkül; az Xbox 360-ra készültet egy konzolon, amelyen fut egy irányítópult bekapcsolt hibakereső kiszolgálóval, a teszt saját mappájában (`-Folder`). Ami átment, az a `dist\Silverdash360-<version>-update-test.json` fájlba kerül az egyes zipek SHA-256-ával együtt, így az újra elkészített zipnek újra kell a tesztje. A részletek a `tests/README.md` fájlban vannak.
7. Lásd el a commitot a `v<version>` címkével, pushold a címkét, és tedd közzé a `.\tools\Publish-Release.ps1` szkripttel: előzetes kiadásként (pre-release) a négy zippel és a hozzájuk tartozó `.sha256` fájlokkal. Semmit sem tesz közzé, ha a két zip a mostani állapotában nem ment át a frissítési teszten (a `-Check` csak ellenőriz). Ellenőrizd, hogy név szerint az `AutoUpdate.zip` az első: a 0.5.0 az első zipet veszi, amelyet talál.
8. Próbáld ki a GitHub saját fájljaiból, mielőtt minden irányítópult megkapná ajánlatként: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` egy konzolon (a 0.5.2-en `update.url`, lásd: `AUTOUPDATE.md`). Utána tedd a legújabb kiadássá: `gh release edit v<version> --prerelease=false --latest`. Őrizd meg a `Silverdash360-<version>-build.txt` fájlt: benne vannak a commitok és az a runtime, amelyekből a kiadás készült.

## A dokumentáció { #the-documentation }

Ez a webhely a `docs` mappa, az [MkDocs](https://www.mkdocs.org/) segítségével készítve (`mkdocs.yml`). Egy `master` ágra történő push, amely megváltoztatja, közzéteszi a GitHub Pages oldalon (`.github/workflows/docs.yml`). Az előnézethez:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Hibakereső kiszolgáló és tesztek { #debug-server-and-tests }

Amíg a hibakereső kiszolgáló be van kapcsolva (attól kezdve, hogy a Beállítások > **Hibakereső kiszolgáló** bekapcsolja, vagy már az indítástól, ha a `default.xex` mellett van egy `debug-server` fájl), parancsokat fogad a 4601-es TCP-porton, soronként egyet, és egy JSON-sorral válaszol: mi van a könyvtárban, a konzol közvetlenül hívott függvényei, a memória, a napló, mi van a képernyőn, gombnyomások, képkockasebesség és az irányítópult saját munkájának teljesítménytesztjei. A beállítások mutatják a címét. A beállítás megmarad, így egy bekapcsolt példány fölé telepített build bekapcsolva indul; nincs jelszava, ezért amíg be van kapcsolva, a hálózaton bárki irányíthatja az irányítópultot.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Az első lefuttatja az API-, funkcionális és teljesítményteszteket a konzolon, és össze tudja hasonlítani a teljesítményt egy korábbi futással; a második egy parancsértelmező parancsok begépeléséhez. A parancsokról, a protokollról és a tesztek hozzáadásáról lásd: [tests/README.md](../tests/README.md).

Egy új build konzolra telepítéséhez és elindításához, az irányítópult saját FTP-kiszolgálóján és a hibakereső kiszolgálón keresztül:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Megkeresi, honnan fut az irányítópult (különben `/Hdd1/Apps/Silverdash360`), csak a megváltozott fájlokat tölti fel, egy átmeneti mappán keresztül indítja el az új buildet, hogy egyetlen futó fájlt se írjon felül, ellenőrzi, hogy elindult-e, és lefuttatja a `--` után megadott teszteket. Lásd: [Deploying a build](../tests/README.md#deploying-a-build).

## Futtatás a xenia-edge-ben { #running-in-xenia-edge }

Ha elkészült egy build, az ADK mappájából:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Íródás közben kiírja az irányítópult naplóját, és a megadott számú másodperc után leállítja a xeniát. Az irányítópult a konzol olyan függvényeivel olvassa be a csomagjait, amelyek a xenia-edge régebbi verzióiban nincsenek meg, ezért egy friss verziót használj. A Rendszerbeállítások ott nem tudják beolvasni a konzol beállításait.

A xenia saját meghajtót ad az elindított címnek, ezért az irányítópult nem tudja megállapítani, honnan fut, a xenia merevlemezén pedig csak a `Content` mappa van. Ha azt szeretnéd, hogy megőrizze a beállításait, a könyvtárát és a képeit, másold a csomagot a xenia tartalommappájában a `Content\Silverdash360` mappába, és onnan futtasd: az irányítópult `/Hdd1/Content/Silverdash360` helyként találja meg magát, és a mellette lévő `Data` mappában tárolja az adatait. Töröld a `Data` mappát, ha új telepítésként szeretnéd indítani.

### Képernyőképek a dokumentációhoz { #screenshots-for-the-docs }

A `tools/docs_screenshots.py` egy futó, bekapcsolt hibakereső kiszolgálójú irányítópultról készíti el a dokumentáció képernyőképeit, konzolon vagy a xeniában, egyszerre egy nyelven. A `--test-library` a tesztkönyvtár címeivel tölti meg hozzájuk a polcokat:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Az angolok a `docs/images/<name>.webp`, a többiek a `<name>.<language>.webp` fájlok, amelyeket a dokumentáció adott nyelvű oldalai mutatnak ([A dokumentáció fordítása](translating.md#translating-the-docs)).

### A tesztkönyvtár { #the-test-library }

Hogy a felhasználói felület bármekkora könyvtárral kipróbálható legyen ott is, ahol kevés minden van telepítve, például a xeniában, van egy tesztkönyvtár: kitalált csomagok valódi címekhez, a konzol sajátjaival együtt listázva. A polcok, a szűrők, a keresés, a tárhely és a címek oldalai valódi csomagként kezelik őket, a borítóik és adataik pedig címazonosító alapján az x360db-ből és az xdb-ből jönnek, mint bármelyik címé. Egyikük sincs egy meghajtón sem, ezért egy elindítása csak annyit mond, hogy a tesztkönyvtárban van, és nem kerülnek a könyvtár gyorsítótárába.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Ehhez a `tests/library/TestLibrary.tsv` fájlt a `default.xex` mellé kell másolni, mivel a csomagokban nincs benne. A hibakereső kiszolgáló `library.test` parancsának azt kell megadni, hány cím legyen az egyes fajtákból: Xbox 360-játékok, Arcade, Indie és XNA, eredeti Xbox-játékok és alkalmazások, itt fajtánként legfeljebb 50, vagy `all` mindegyikből, körülbelül 7000, vagy `off`. A `library.test` azonnal újra beolvassa a könyvtárat. A xeniában maradj fajtánként 300 körül: többel a xenia az „Overflowed stackpoints” üzenettel leáll a könyvtár beolvasása közben, egy konzol viszont nem (fajtánként 1000-et, körülbelül 3800 címet mutat a sajátjai mellett). Az első 12 játéknak van egy-egy kiegészítője, címfrissítése és mentése a cím oldalának tartalmához. Saját tárolóeszközön vannak, ez a **Tesztkönyvtár** a polcok beállításaiban.

A címek a `tests/library/TestLibrary.tsv` fájlban vannak, amelyet a `tools/test_library.py` készít: az Xbox 360-játékok az x360db `games.json` fájljából, az eredeti Xbox-játékok az xdb-ből, az alkalmazások pedig egy kicsomagolt alkalmazásgyűjteményből (`--apps <folder>`, minden alkalmazás mappája a `default.xex` fájljával, xextoollal beolvasva). Futtasd újra a címek frissítéséhez.

Ha induláskor be szeretnél jelentkeztetni egy profilt, indítsd a xeniát a `--logged_profile_slot_0_xuid=<offline XUID>` kapcsolóval; a xenia a kapott kapcsolókat megtartja a konfigurációjában, ezért töröld ott ezt a sort, ha újra bejelentkezés nélkül szeretnél indulni. Az irányítópult futása közbeni be- és kijelentkezés a xenia Profile menüjében történik.

A hibakereső kiszolgálóhoz és az FTP-kiszolgálóhoz a `--systemlink_transport=off` kapcsolóval indítsd a xeniát, ha van ilyen kapcsolója: különben a xenia System Link-emulációja viszi az irányítópult socketjeit, és a PC-n semmi sem figyel. A xenia a 21-es portot a 10021-esre helyezi át, és a merevlemezen ott is csak a `Content` mappa van.

## Hogyan működik { #how-it-works }

Minden C#. A konzol saját függvényeit `DllImport` hívja sorszám (ordinal) alapján, a struktúrákat rögzített big-endian pufferekként adja át: ezt a `NativeBuffer` és a `BigEndian` végzi a `Common/` mappában. Ami a konzolon minden alkalmazásban közös, vagyis a képernyő, a kontrollerek, az Útmutató, a csemperácsok, a képernyő-billentyűzet és a médialejátszó, az az Xbox360ADK-ból jön.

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

A könyvtárat úgy olvassa be, ahogy a konzol irányítópultja:

1. **Tartalom**: `XamContentAggregateCreateEnumerator` minden címre, a közös tartalomra és a bejelentkezett profilra, amely 0x200 bájtos `XCONTENT_DATA_INTERNAL` rekordokat ad vissza: első indításkor vagy teljes frissítéskor minden típusból, egyébként azokból a típusokból, amelyek játékokat és alkalmazásokat indítanak (lásd lent).
2. **Metaadatok**: `XamContentGetMetaDataInternal` csomagonként, a nevekhez, a leíráshoz, a kiadóhoz, a verzióhoz, a mérethez és a bélyegképekhez.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` a játékoskártyához, `XamUserCreateTitlesPlayedEnumerator` és `XamUserCreateAchievementEnumerator`, valamint `XamReadTile` a játékcsempékhez és a játékosképekhez.
4. **Indítás**: `XamContentLaunchImageInternalEx` a csomag rekordjával, miután ellenőrizte, hogy nem részlegesen letöltött vagy sérült. Egy Apps vagy Games mappabeli futtatható fájl `XamLoaderLaunchTitleEx` hívással, 0 jelzőkkel indul, a mappájával mint D: meghajtóval.
5. **FTP**: a .NET blokkoló `Socket` objektumai (`Services/NetSockets.cs`, az xsdk socketjein keresztül a konzol Winsockján) saját szálakon, ahol minden várakozás egy legfeljebb 250 ms-os `Poll`, hogy egy socket lezárása leállítsa, valamint a kernel fájlhívásai a meghajtók eszközútvonalain.

A `LibraryCache` a rekordokat és a fejlécek metaadatait annak a mappának a `Data` mappájában tárolja, amelybe az irányítópult telepítve van: a konzol csomagjait és az Apps és Games mappák futtatható fájljait, amelyek ugyanazok, bárki is van bejelentkezve, a `library.bin` fájlban, az egyes profilok saját csomagjait (a mentéseiket és témáikat) pedig a `Profiles\<offline XUID>.bin` fájlban. Egy csomag akkor a profilé, ha a profil enumerációja találta meg, bármit mond is a rekordjában lévő XUID. Induláskor előbb a mentett könyvtár jelenik meg, a konzol csomagjai a bejelentkezett profiléval együtt. Utána csak a játékokat és alkalmazásokat indító típusokat listázza újra, a lemeztelepítésekkel és a témákkal együtt: konzolon minden listázott típus 2 másodpercnél többe kerül, akármilyen kevés csomag is van benne, plusz csomagonként körülbelül 16 ms-ba, és a több ezer csomagból csak néhány száz ilyen típusú. A kilenc típust egyszerre listázza, mindegyiket külön szálon, mivel a konzol listázásai átfedik egymást: egymás után 25 s, egyszerre 13 s (a hibakereső kiszolgáló `library.types` parancsa mindkettőt méri). A kiegészítők, a mentések, az avatártárgyak, a videók és a többi úgy marad, ahogy mentve volt; egy cím oldala újra listázza a cím csomagjait (egy alkalmazást tartalmazó kiegészítő, mint az Air Band, megtartja, amit benne találtak), a beállításokban a **Könyvtár frissítése** pedig mindent listáz. Csak azoknak a csomagoknak a fejlécét olvassa be, amelyeket a fájlok nem ismernek. Ha senki sincs bejelentkezve, csak a konzol csomagjai látszanak. Ha egy profil az Útmutatóból be- vagy kijelentkezik, csak a profil része változik: beolvassa az új profil fájlját és enumerációját, újraépíti azokat a címeket, amelyeket az új és a régi profil érint (vagy átmásolja őket, ha csak a játékstatisztikájuk és a mentéseik változnak), a konzol csomagjai pedig maradnak, ahogy vannak. Egy frissítés közbeni bejelentkezés szünetelteti a frissítést, amíg a profil meg nem jelenik. A hibakereső kiszolgáló `library.profile` parancsa lépésenként méri ezt, és összeveti egy teljes újraépítéssel. A könyvtár, a képek és a Marketplace beolvasása szünetel, amíg a felhasználó mozog (`UiIdle`), és egy mentés előbb egy új fájlba íródik, mielőtt a régit lecserélné, így ha közben elindítanak egy játékot, a mentés nem vész el.

**Témák**: a használatban lévő témát profilonként a `Data\CurrentTheme\<offline XUID>` mappában tárolja: a háttérképeit és az elsőből kiszámított színeket, a témát megnevező `theme.txt` fájllal (`package:<title>/<file>` vagy `builtin:<n>`). Induláskor csak a profil témaválasztását olvassa be; ha az a tárolt témát nevezi meg, a háttérképek és a színek onnan jönnek, a csomag csatolása és egy háttérkép újbóli mintavételezése nélkül. A témafájlok nem változnak, ezért csak a nevet hasonlítja össze. A beépített témák listáját csak akkor olvassa be a DashPackből (konzolon `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`), amikor a témaválasztónak szüksége van rá. Egy Xbox irányítópultban készített képtéma a háttérképét nyers képpontokként tárolja, nem JPEG-ként: ` RGB`, a szélesség és a magasság big-endian szavakként, majd a vörös, zöld és kék bájtok soronként; a `WallpaperImage` ezeket a háttérben egy `WriteableBitmap` képpontjaivá alakítja. A választott téma is profilonként van tárolva, és a bejelentkezés nélküli állapoté is, a `Data\ThemeChoice\<offline XUID or Nobody>.txt` fájlban; ahol nincs választás, ott az Xbox irányítópult témáját követi, ami bejelentkezés nélkül a Silverdash saját megjelenése. A szerkesztőben készített témák profilonként a `Data\CustomTheme` mappában vannak, a mindenkinek mentettek pedig a `Data\SavedThemes` mappában.

**Média**: a zenét és a videókat az ADK `MediaPlayer` osztálya játssza le (FFmpeg, az `adkmedia.dll` fájlban, amely az első lejátszáskor töltődik be): egy meghajtón lévő fájlt az eszközútvonalával nyit meg, egy médiakiszolgálóét pedig az URL-jével. A `LocalMediaServer`, egy HTTP-kiszolgáló magán a konzolon (4602-es port, minden URL-ben egy minden indításkor kitalált kulccsal), a képeket szolgálja ki, valamint azokat az adatfolyamokat, amelyeket a bővítmények továbbítanak. A médiakiszolgálókat SSDP-kereséssel találja meg, és a ContentDirectory szolgáltatásukon keresztül böngészi; a `tests/dlna_server.py` egy kis kiszolgáló a kipróbálásához.

**Képek** (`Services/MarketplaceArt.cs`): a borító, a háttér, a szalagkép és a csempe elsősorban az [x360db](https://github.com/xenia-manager/x360db)-ből jön, annak saját GitHub Pages-másolataiból (`titles/<title ID>/artwork/`; egy eredeti Xbox-játéké az Xbox Originals kiadása alatt, ahogy a Marketplace-en szerepel), `Data\Art\<title ID>\x360db-<file>` néven tárolva, ahhoz, ami még nincs meg a Marketplace-ről (a Marketplace-ről tárolt képek maradnak). Egy eredeti Xbox-játék borítója, ha az x360db-ben nincs meg, az [xdb](https://github.com/xemu-project/xdb)-ből jön, a borítója 256 × 365-ös bélyegképeként (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, így a 4D530002 az `MS/002`), a játék saját azonosítója alatt, `xdb-boxartlg.jpg` néven tárolva; ezek nélkül, és a képernyőképekhez, az Xbox Marketplace-ről (`download.xbox.com` és a katalógus, HTTP-n). Egy cím adatai (a neve, a leírása, a műfaja, a fejlesztője, a kiadója és a megjelenés dátuma) szintén az x360db `info.json` fájljából jönnek, `x360db-info.json` néven tárolva, a katalógusból pedig csak egy olyan címhez, amely nincs meg az x360db-ben. A HTTPS a .NET `HttpClient` osztályán keresztül megy (`Compat/Https.cs`), a TLS-t a `default.xex` fájlban lévő OpenSSL adja, a Mozilla főtanúsítványai pedig az `ssl\cert.pem` fájlban vannak. Egy fájl, amely egy forrásban nincs meg, egy `.missing` jelölőt hagy, amelyet 7 nap után újra lekérdez, egy elérhetetlen forrást pedig 2 percre félretesz anélkül, hogy a másikat feltartaná. A hibakereső kiszolgáló `net.https <url>` parancsa ugyanígy küld egy kérést.

**Rendszerbeállítások** (`Services/ConsoleSettings.cs`): az Xbox irányítópult Konzolbeállításai (dash 2.0.17559), úgy olvasva és írva, ahogy ő teszi: XConfig-beállítások az `ExGetXConfigSetting`/`ExSetXConfigSetting` függvényekkel (3-as felhasználói kategória, 7-es Xbox kategória), a videóillesztő beállításai (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName`, valamint a rendszervezérlő a távirányítóhoz. A Hálózati beállítások (`Services/NetworkSettings.cs`, `Native/XNet.cs`) a xam hálózati konfigurációján keresztül mennek (`XnpLoadConfigParams`/`XnpSaveConfigParams`, majd `XnpConfig`; a xam titkosítva tárolja az 5-ös XConfig-kategóriában), valamint a vezeték nélküli adapter beállításain keresztül (`XNetGetOpt`/`XNetSetOpt`); a Hálózati statisztika a konzol socketjeivel mér, egy UDP-visszhanggal az `x1ds.xboxlive.com:3074` címre, egy feltöltéssel a `networktest.xboxlive.com` címre és egy HTTP-letöltéssel a `speedtest.xboxlive.com` címről, ahogy az Xbox irányítópult is. A Rendszerinformáció (`Services/SystemInfo.cs`) a sorozatszámot és a konzolazonosítót az `XeKeysGetKey`/`XeKeysGetConsoleID` függvényekkel olvassa be, a kernel verzióit az exportjaiból, a támogatási kódokat pedig úgy, ahogy az Xbox irányítópult összeállítja őket, kivéve az E és a P kódot: az `XamPackageManagerGetAuthoritativeManifestVersion` lefagyasztja a konzolt, ha egy alkalmazás hívja, ezért ez a kettő kimarad. Egy HDMI- vagy DVI-kijelzőnél a felbontáslista hozzáadja a `VdEnumerateVideoModes` által adott módokat, ha pedig ezek nem kérdezhetők le, helyettük a HDTV-lista jelenik meg. Egy felbontás a `VdSetDisplayModeOverride` függvénnyel kerül feljegyzésre, majd a `VdSetDisplayMode` abba a módba állítja a kimenetet, amelyet a beállítások és ez a felülbírálás adnak. A kernel elfelejti a felülbírálást, amikor egy cím futása véget ér, és csak a beállításokból határozza meg a módot, HDMI-n pedig ezek csak 60 Hz-es módokat adnak; ezért azt a módot, amelyet nem adnak meg (576p, 720p vagy 1080p 50 Hz-en, vagy egy próba alatt álló időzítés), a `Data\display-mode.txt` fájlban tárolja, minden indításkor újra beállítja, mielőtt a kijelző megnyílna (`Services/DisplayModes.cs`), és elveti, ha a kábel megváltozik. A listái, a 83 időzóna, a 42 területi beállítás és a nyelvlisták a `ConsoleSettingsTables.cs` fájlban vannak. A Silverdash360 ezután újraindul, hogy az új méretben nyissa meg a kijelzőjét, és egy felbontásnál a régit a `Data\display-trial.txt` fájlban tartja meg, hogy visszaállítsa, hacsak az új felbontásban történő indítást 10 másodpercen belül meg nem erősítik. Ha egy beállítási oldalról indul újra, a Beállítások részen és a Rendszerbeállításokon keresztül visszatér arra az oldalra (`Data\settings-return.txt`), így a B ugyanazon az úton visz vissza. A rendszervezérlő beállító parancsai (a Távirányító 0x95-ös parancsa) válaszpuffer nélkül mennek: a `HalSendSMCMessage` a kernelt lefoglalva vár egy válaszra, ezek pedig nem küldenek választ. A hibakereső kiszolgáló `xconfig.get <category> <setting> <size>` és `xconfig.av` parancsai beolvassák őket. A `display.state` megadja a kimenet módját, a kábelt, a videójelzőket és a kijelző által elfogadott módokat; a `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` bármelyik olyan módot beállítja, amelyhez a kernelnek van időzítése az adott frekvencián, ugyanúgy, ahogy a kijelzőbeállítások (a felbontás beállítása és a kábel időzítése, 0x2B), megmondja, hogy a beállítások önmagukban megadják-e, használatba veszi, és újraindul (a `test` szóval csak lekérdez); a `display.state` mutatja az érvényben lévő felülbírálást; a `display.regs <index> [count]` a kijelzővezérlő regisztereit olvassa be; a `display.clear` törli a felülbírálást és a mentett módot.

**Frissítések**: a legújabb kiadás a GitHub API-jából jön HTTPS-en, egy háttérszálon, a `Silverdash360-Xbox360-<version>.zip` fájlját pedig az irányítópult mappájában lévő `_release` mappába tölti le, a kiadás méretével és SHA-256 értékével ellenőrzi, és ott csomagolja ki. Ezután minden fájlt átnevezéssel a helyére tesz, azt pedig, amelyet lecserél, a `bak` mappába helyezi át (a rendszer ezt egy használatban lévő fájlnál is megengedi), azokkal a DLL-ekkel együtt, amelyeket az új verzió `files.txt` fájlja nem nevez meg, mivel a konzol runtime-ja a mappában lévő összes DLL-t betölti; hiba esetén visszateszi a régieket. Az irányítópult ezután újraindul. A hibakereső kiszolgáló `update.check`, `update.verify` és `update.install` parancsai tesztelik.

## Bővítés { #extending-it }

- **Másik megjelenés**: implementáld az `IDashboardShell` interfészt, és add hozzá a `ShellRegistry.Register` metódussal egy azonosító alatt; a következő indításkor a `Shell` beállítás választja ki (ha az azonosítót nem ismeri, a hub indul el). Egy ilyen felületnek van kezdőoldala, és lehetnek saját oldalai, a részeit pedig azonosítóval nevezi meg a hibakereső kiszolgálónak és a `ShellFlows` osztálynak; a `Lists/` listáit a maga módján rajzolja ki, a közös oldalakat pedig a `DashboardContext` segítségével nyitja meg. Hozz létre egy `ShellFlows` példányt, és jelezd neki, amikor a kezdőoldal megjelenik, és amikor a felhasználó elhagyja, hogy az üdvözlőképernyőt, a kijelző próbáját és a frissítéseket ugyanúgy felkínálja, mint a hubban. Egy felület külön is lefordítható, bővítményként: egyetlen szerelvény a `default.xex` melletti `Shells\` mappában, `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]` attribútummal, amely a Silverdash buildjére hivatkozik anélkül, hogy bemásolná (ilyen a Silverdash360-Blades tárház). A beállítások ekkor felkínálják az „Irányítópult stílusa” lehetőséget; egy `shell-hub` nevű fájl a `default.xex` mellett a hubot indítja el, bármit mond is a beállítás.
- **Új rész a hubon**: implementáld az `IDashboardModule` interfészt (vagy származtass a `DashboardModule` osztályból), és add hozzá a `ModuleRegistry` regisztrációhoz, vagy hívd meg a `ModuleRegistry.Register` metódust, mielőtt a hub megjelenik. Egy rész egy nézetet, egy fejlécet, egy sorrendet és egy gombfeliratot ad, és a `ForwardEdges` segítségével átadja a hubnak a D-pad bal és jobb szélét.
- **Új alapbeállítás**: adj hozzá egy `BasicSetting` elemet a `BasicSettings.All` listához, a `Since` értékét eggyel nagyobbra állítva a legújabbnál. A beállítások listázzák, az üdvözlőképernyő pedig az őt hozó frissítés után egyszer megnyílik, újként jelölve.
- **Több alkalmazás megkülönböztetése a játékoktól**: adj hozzá egy `ITitleClassifier` elemet a `Library.Classifiers` listához. Az osztályozókat sorrendben kérdezi meg, és az első válasz nyer.
- **Másik tartalomforrás**: implementáld az `IContentSource` interfészt, például egy hálózati megosztás csomagjainak listázásához, és add át a `Library` osztálynak.
- **A címek új nézete**: az ADK `TileGrid` osztálya bármilyen `ITileTemplate` sablont elfogad. A `RowTemplate` sablonja egy `RowData` leírásból készít sorokat, az itteni `CoverTileTemplate` pedig borítókat.
