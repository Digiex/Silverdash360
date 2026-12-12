# Fejlesztés { #development }

A Silverdash360 C# és XAML az Xbox 360 Silverlight platformjára, a [Silverlight360](https://github.com/Digiex/Silverlight360) SDK-val fordítva.

## Fordítás { #building }

Ugyanaz kell hozzá, mint a Silverlight360-hoz (lásd az [első lépések útmutatóját](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), egy runtime-profillal együtt (lásd: [A runtime](#the-runtime)). Először, a klónozás után egyszer, PowerShellben:

```powershell
.\tools\Configure.ps1
```

Megkeresi a Silverlight360-at: `-Sdk <folder>`, a `SILVERLIGHT360` környezeti változó, a legutóbbi konfiguráció vagy egy `Silverlight360` klón a tárház mellett; ha egyik sincs, felajánlja, hogy oda klónozza (`-CloneSdk` kérdés nélkül). Ezután lefuttatja a Silverlight360 saját `tools\Configure.ps1` szkriptjét, amely ellenőrzi az MSBuildet, a Silverlight 3 SDK-t és a runtime-profilt, beszerzi az XboxNGent, és megkeresi a xenia-edge-et (vagy felajánlja a letöltését); a `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` és `-NonInteractive` kapcsolókat neki adja tovább. Aztán letölti a [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) kiadását, amely a csomagnak a HTTPS-hez kell, ellenőrzi az SHA-256 értékét, és kicsomagolja a `lib\Silverlight360.Https` mappába (a git figyelmen kívül hagyja). Végül ellenőrzi, mire van szükségük a tárház többi eszközének, ami mind elhagyható, mivel a fordításhoz egyik sem kell: Python 3.7 vagy újabb a `tools\deploy.py`, a `tools\screenshot.py` és a tesztek számára, a GitHub CLI a `tools\Release.ps1` számára, és MkDocs a dokumentációhoz. Amit talált, a `config.json` fájlba kerül (a git figyelmen kívül hagyja), így a többi eszköznek nem kell `-Sdk`; a `.\tools\Configure.ps1 -Show` kiírja. Futtasd újra, miután telepítettél valamit, amit hiányzónak jelzett, vagy az XboxNGen frissítéséhez.

Ezután:

```powershell
.\tools\Build.ps1 -Debug
```

Minden build a kettő egyike:

- A `-Debug` bekapcsolt hibakereső kiszolgálóval indul (lásd lent), és a `src\Silverdash360\bin\Debug\xbox\` mappába kerül. Ezt használja a `tools\deploy.py`, a `tools\Run.ps1` és a tesztek.
- A `-Release` kikapcsolt hibakereső kiszolgálóval indul, amíg a Beállítások > **Hibakereső kiszolgáló** be nem kapcsolja, és a `src\Silverdash360\bin\Release\xbox\` mappába kerül. A másoknak szánt buildek ilyenek. A `tools\Run.ps1 -Release` ezt futtatja.

Mindkettő natív képpé (native image), `Silverdash360.ni.dll` fájllá fordítja a `Silverdash360.dll` fájlt az [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) segítségével (ahogy az SDK `Build-XboxApp.ps1` szkriptje alapértelmezés szerint; lásd a [natív képekről](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) szóló oldalát), így az irányítópult kódja lefordítva fut a runtime IL-értelmezője helyett: konzolon a teljesítménytesztjei tízszer-százszor gyorsabban futnak. Ehhez nagyjából egy percig fut a [xenia-edge](https://github.com/has207/xenia-edge) (1198c6b commit vagy újabb), az, amelyet a `tools\Configure.ps1` beállított, és nem megy, amíg egy másik xenia-edge fut. A `-NoNGen` kép nélkül fordít, gyorsabban; az a csomag értelmezve fut. A kép nincs aláírva, amit azok a konzolok, amelyeken a Silverdash360 fut, megengednek.

Egy kép pontosan ahhoz a `Silverdash360.dll` fájlhoz kötődik, amelyből készült: ha egy újabb `Silverdash360.dll` mellett marad, a runtime indításkor leáll. Egy buildben mindig van egy hozzá illő kép, vagy egy sincs, és a `tools\deploy.py`, a `tools\Run.ps1 -Install` és az alkalmazáson belüli frissítés átnevezi vagy törli a telepített képet, ha abban, amit feltelepítenek, nincs kép. A beállítások az **XboxNGen** sort mutatják, amíg a kép be van töltve, ahogy az XboxNGen licence kéri.

Az `-AppOnly` csak a Silverdash360 saját fájljait írja ki, runtime nélkül, de a natív képpel, a `bin\<Debug|Release>\app\` mappába. A kép előbb a teljes csomagban készül el, amely a `bin\<Debug|Release>\xbox\` mappában marad, és csak egy olyan runtime-hoz illik, amely ugyanabból a donoralkalmazásból készült, mint az SDK profilja (a Plexé, ahogy az alapcsomagé is); a `-NoNGen` kihagyja. A `-Sdk` egy másik SDK-t választ, mint amelyet a `Configure.ps1` talált, ahogy a `SILVERLIGHT360` környezeti változó is.

A csomag annak a címnek a nevében fut, amelyből az SDK runtime-profilja származik (alapértelmezés szerint a Plex), így úgy indul, mint az az alkalmazás. A hibakereső kiszolgáló jelszó nélkül figyel a 4601-es porton, ezért hagyják ki a Release buildek: bekapcsolva a hálózaton bárki irányíthatja az irányítópultot.

## A runtime { #the-runtime }

A Silverdash360 azon a Silverlight platformon fut, amellyel a konzol saját alkalmazásai megjelentek: a runtime-on (`default.xex`, `xcoreclr.dll`, `agcore.dll` és a többi) és a keretrendszer-szerelvényein. Ezek a Microsofté és a donoralkalmazásé, ezért a GitHub-kiadásokban csak a Silverdash360 saját fájljai vannak, a felhasználók pedig a runtime-ot a [Digiex témájából](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) letölthető alapcsomaggal kapják meg (lásd: [Telepítés](install.md)). A Silverdash360 fordításához vagy az alapcsomag elkészítéséhez magadnak kell elkészítened a runtime-ot az Xbox 360-as Plex alkalmazás kicsomagolt 0.0.0.7-es verziójából; a [Silverlight360 első lépések útmutatója](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) leírja, honnan szerezd be és hogyan csomagold ki. PowerShellben, a Silverlight360 mappájában:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

A runtime az általa létrehozott `runtime\plex-2015\package` mappa, egyszer a Silverdash360 összes verziójához. Egy build ezt és a Silverdash360 fájljait teszi össze; ugyanezt teszi, ha egy kiadás zip fájljának tartalmát ennek a mappának egy másolatára másolod. A csomag `default.xex` fájlja a platformé, úgy módosítva, hogy ne a donoralkalmazás címeként fusson, ezért csak homebrew futtatására képes konzolon indul el.

## Kiadások { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

A `Release.ps1` Release buildet készít a Silverdash360 saját fájljaiból (`Build.ps1 -Release -AppOnly`, azokból, amelyeket az SDK `XboxAppOnly` listája felsorol), egy `INSTALL.txt` fájllal együtt zipbe csomagolja őket, és a zipet közzéteszi a GitHub Releases oldalon, az előző kiadás óta készült commitokkal mint kiadási megjegyzésekkel. A zipben nincs `default.xex`, runtime vagy keretrendszer-szerelvény, sem ezek képei: ezek a Microsofté és a donoralkalmazásé, és a szkript leáll, ha valamelyik benne van, így aki telepíti, az alapcsomagra vagy egy saját runtime-profilra teszi rá.

A zipben mindig ott van a `Silverdash360.dll` natív képe is, amelyet a build a teljes Release csomagban készít el, és a `NativeImage.txt`, az a runtime, amelyhez a kép készült: a runtime összes natív képe és az `xcoreclr.dll`, a méretükkel. Az alapcsomag runtime-ja ez (a Plexé). Az alkalmazáson belüli frissítés csak akkor telepíti a képet, ha az irányítópult mappájában lévő fájlok egyeznek a feljegyzéssel; különben kihagyja a képet, és az irányítópult értelmezve fut. Az `INSTALL.txt` leírja, hogy egy másik runtime-ra telepítve kézzel kell kihagyni.

Minden kiadásnak magasabb a verziója, mint az előzőé, `v<version>` címkével. Ez a `Silverdash360.csproj` `Silverdash360Version` értéke, ha magasabb az előző kiadásénál, így egy minor vagy major verzió kézzel is beállítható; különben a szkript megnöveli az előző kiadás patch számát (vagy azt a részt, amelyet a `-Bump Minor` vagy a `-Bump Major` megnevez). Az új verziót commitolja a projektfájlba, és ezt a commitot pusholja, így a kiadás abból készül és azt címkézi; minden előtte lévőnek már commitolva és pusholva kell lennie. A kiadás címében az a buildszám áll, amelyet a beállítások mutatnak. A szkripthez bejelentkezett GitHub CLI (`gh`) kell. A `-DryRun` megmutatja a verziót, elkészíti a zipet és megmutatja a megjegyzéseket, commit, push és közzététel nélkül. A `-Highlight 'Huge performance improvements'` sorokat tesz a megjegyzések elejére, a commitok fölé; a frissítési képernyő a megjegyzések első sorait mutatja. A `-NotesFile <file>` a commitok helyett egy, az irányítópult felhasználóinak írt Markdown-megjegyzésfájlt használ; a frissítési képernyő ennek első 12 sorát mutatja egyszerű szövegként, ezért a legfontosabbat írd előre, soronként egyet.

A `.\tools\Release.ps1 -Console` elkészíti azt az alapcsomagot, amelyet a [Digiex témája](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) kínál, és semmit nem ad ki: a teljes Release csomagot, a runtime-mal együtt, egy `Silverdash360` mappában (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`), a konzolra másoláshoz. Benne vannak a donoralkalmazás és a Microsoft fájljai, ezért a Digiexen teszik közzé, nem a GitHubon. A mappa mellett ott van az `install_updates.cmd` és az `install_updates.command` (`tools\package`), amelyek letöltik a legújabb GitHub-kiadást, és a fájljait úgy teszik a mappába, ahogy az irányítópult saját frissítése: a GitHub SHA-256 értékével ellenőrizve, `INSTALL.txt` nélkül, és a natív képek nélkül, ha a runtime nem az, amelyet a `NativeImage.txt` felsorol.

## A dokumentáció { #the-documentation }

Ez a webhely a `docs` mappa, az [MkDocs](https://www.mkdocs.org/) segítségével készítve (`mkdocs.yml`). Egy `master` ágra történő push, amely megváltoztatja, közzéteszi a GitHub Pages oldalon (`.github/workflows/docs.yml`). Az előnézethez:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Hibakereső kiszolgáló és tesztek { #debug-server-and-tests }

Amíg a hibakereső kiszolgáló be van kapcsolva (egy Debug buildben az indítástól; egy Release buildben attól kezdve, hogy a Beállítások > **Hibakereső kiszolgáló** bekapcsolja), parancsokat fogad a 4601-es TCP-porton, soronként egyet, és egy JSON-sorral válaszol: mi van a könyvtárban, a konzol közvetlenül hívott függvényei, a memória, a napló, mi van a képernyőn, gombnyomások, képkockasebesség és az irányítópult saját munkájának teljesítménytesztjei. A beállítások mutatják a címét. A beállítás megmarad, így egy bekapcsolt példány fölé telepített build bekapcsolva indul; nincs jelszava, ezért amíg be van kapcsolva, a hálózaton bárki irányíthatja az irányítópultot.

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

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

A `-ContentRoot` saját tartalommappát ad a xeniának, így az irányítópult egy ismert csomagkészleten próbálható ki anélkül, hogy a xenia saját mappájához nyúlna (lásd: [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Az irányítópultnak szüksége van az alábbi XAM-függvényekre, amelyek a xenia-edge-ben még nincsenek meg; a `pr-dashboard-content` ágon vannak, a xenia-edge-nek való felajánlásra várva.

| Függvény | Mire használja az irányítópult |
|---|---|
| `XamContentAggregateCreateEnumerator` | Minden cím minden csomagja, ahogy a konzol irányítópultja listázza őket |
| `XamContentGetMetaDataInternal` | Egy csomagfejléc nevei, leírása és képei |
| `XamContentLaunchImageInternalEx` | Egy csomag indítása |

A xenia merevlemezén csak a `Content` mappája van, ezért egy `bin\Debug\xbox` mappából futtatott build nem tudja menteni a könyvtárát, a képeit és a naplóit. Ha azt szeretnéd, hogy mentse őket, telepítsd a tartalommappába: a `-Install` a buildet a `<ContentRoot>\Silverdash360` mappába másolja, és onnan futtatja, ahol az irányítópult `/Hdd1/Content/Silverdash360` helyként találja meg magát, és a mellette lévő `Data` mappában tárolja az adatait. A `-Fresh` előbb törli ezt a `Data` mappát, mint egy új telepítésnél.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Képernyőképek a dokumentációhoz { #screenshots-for-the-docs }

A `tools/docs_screenshots.py` egy futó irányítópultról készíti el a dokumentáció képernyőképeit; a `tools/Screenshots.ps1` ugyanezt a xeniában teszi, egyszerre egy nyelven, egy erre a nyelvre és egy ezt a nyelvet beszélő országra állított konzolként, a tesztkönyvtár címeivel:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Az angolok a `docs/images/<name>.webp`, a többiek a `<name>.<language>.webp` fájlok, amelyeket a dokumentáció adott nyelvű oldalai mutatnak ([A dokumentáció fordítása](translating.md#translating-the-docs)).

### A tesztkönyvtár { #the-test-library }

Hogy a felhasználói felület bármekkora könyvtárral kipróbálható legyen ott is, ahol kevés minden van telepítve, például a xeniában, a Debug buildekben van egy tesztkönyvtár: kitalált csomagok valódi címekhez, a konzol sajátjaival együtt listázva. A polcok, a szűrők, a keresés, a tárhely és a címek oldalai valódi csomagként kezelik őket, a borítóik és adataik pedig címazonosító alapján az x360db-ből és az xdb-ből jönnek, mint bármelyik címé. Egyikük sincs egy meghajtón sem, ezért egy elindítása csak annyit mond, hogy a tesztkönyvtárban van, és nem kerülnek a könyvtár gyorsítótárába.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

A `-TestLibrary` (vagy a hibakereső kiszolgáló `library.test` parancsa, konzolon is) azt adja meg, hány cím legyen az egyes fajtákból: Xbox 360-játékok, Arcade, Indie és XNA, eredeti Xbox-játékok és alkalmazások, itt fajtánként legfeljebb 50, vagy `all` mindegyikből, körülbelül 7000, vagy `off`. A `library.test` azonnal újra beolvassa a könyvtárat. A xeniában maradj fajtánként 300 körül: többel a xenia az „Overflowed stackpoints” üzenettel leáll a könyvtár beolvasása közben, egy konzol viszont nem (fajtánként 1000-et, körülbelül 3800 címet mutat a sajátjai mellett). Az első 12 játéknak van egy-egy kiegészítője, címfrissítése és mentése a cím oldalának tartalmához. Saját tárolóeszközön vannak, ez a **Tesztkönyvtár** a polcok beállításaiban.

A címek a `tests/library/TestLibrary.tsv` fájlban vannak, amelyet a `tools/test_library.py` készít: az Xbox 360-játékok az x360db `games.json` fájljából, az eredeti Xbox-játékok az xdb-ből, az alkalmazások pedig egy kicsomagolt alkalmazásgyűjteményből (`--apps <folder>`, minden alkalmazás mappája a `default.xex` fájljával, xextoollal beolvasva). Futtasd újra a címek frissítéséhez.

Ha induláskor be szeretnél jelentkeztetni egy profilt, add meg a `--logged_profile_slot_0_xuid=<offline XUID>` kapcsolót az `-ExtraArgs` paraméterben; a xenia a kapott kapcsolókat megtartja a konfigurációjában, ezért töröld ott ezt a sort, ha újra bejelentkezés nélkül szeretnél indulni. Az irányítópult futása közbeni be- és kijelentkezés a xenia Profile menüjében történik.

Az irányítópult a xenia naplójába írja, mit csinál, `(DbgPrint) [Silverdash] ...` formában. Az FTP-kiszolgálóhoz a `--systemlink_transport=off` kapcsolóval futtasd (például `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): különben a xenia System Link-emulációja viszi az irányítópult socketjeit, és a PC-n semmi sem figyel. A xenia a 21-es portot a 10021-esre helyezi át, és a merevlemezen ott is csak a `Content` mappa van.

## Hogyan működik { #how-it-works }

Minden C#. A konzol saját függvényeit `DllImport` hívja sorszám (ordinal) alapján, a struktúrákat rögzített big-endian pufferekként adja át: ezt a `NativeBuffer` és a `BigEndian` végzi a Silverlight360 közös könyvtárából, a Silverlight360.Commonból ([dokumentációja](https://digiex.github.io/Silverlight360/common-library/)), amelyre az SDK buildje hivatkozik, és amelyet a `Silverdash360.dll` mellé csomagol, saját natív képpel.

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

A könyvtárat úgy olvassa be, ahogy a konzol irányítópultja:

1. **Tartalom**: `XamContentAggregateCreateEnumerator` minden címre, a közös tartalomra és a bejelentkezett profilra, amely 0x200 bájtos `XCONTENT_DATA_INTERNAL` rekordokat ad vissza: első indításkor vagy teljes frissítéskor minden típusból, egyébként azokból a típusokból, amelyek játékokat és alkalmazásokat indítanak (lásd lent).
2. **Metaadatok**: `XamContentGetMetaDataInternal` csomagonként, a nevekhez, a leíráshoz, a kiadóhoz, a verzióhoz, a mérethez és a bélyegképekhez.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` a játékoskártyához, `XamUserCreateTitlesPlayedEnumerator` és `XamUserCreateAchievementEnumerator`, valamint `XamReadTile` a játékcsempékhez és a játékosképekhez.
4. **Indítás**: `XamContentLaunchImageInternalEx` a csomag rekordjával, miután ellenőrizte, hogy nem részlegesen letöltött vagy sérült. Egy Apps vagy Games mappabeli futtatható fájl `XamLoaderLaunchTitleEx` hívással, 0 jelzőkkel indul, a mappájával mint D: meghajtóval.
5. **FTP**: a konzol Winsockja (.NET `Socket`, `Services/NetSockets.cs`) saját szálakon, és a kernel fájlhívásai a meghajtók eszközútvonalain.

A `LibraryCache` a rekordokat és a fejlécek metaadatait annak a mappának a `Data` mappájában tárolja, amelybe az irányítópult telepítve van: a konzol csomagjait és az Apps és Games mappák futtatható fájljait, amelyek ugyanazok, bárki is van bejelentkezve, a `library.bin` fájlban, az egyes profilok saját csomagjait (a mentéseiket és témáikat) pedig a `Profiles\<offline XUID>.bin` fájlban. Egy csomag akkor a profilé, ha a profil enumerációja találta meg, bármit mond is a rekordjában lévő XUID. Induláskor előbb a mentett könyvtár jelenik meg, a konzol csomagjai a bejelentkezett profiléval együtt. Utána csak a játékokat és alkalmazásokat indító típusokat listázza újra, a lemeztelepítésekkel és a témákkal együtt: konzolon minden listázott típus 2 másodpercnél többe kerül, akármilyen kevés csomag is van benne, plusz csomagonként körülbelül 16 ms-ba, és a több ezer csomagból csak néhány száz ilyen típusú. A kilenc típust egyszerre listázza, mindegyiket külön szálon, mivel a konzol listázásai átfedik egymást: egymás után 25 s, egyszerre 13 s (a hibakereső kiszolgáló `library.types` parancsa mindkettőt méri). A kiegészítők, a mentések, az avatártárgyak, a videók és a többi úgy marad, ahogy mentve volt; egy cím oldala újra listázza a cím csomagjait (egy alkalmazást tartalmazó kiegészítő, mint az Air Band, megtartja, amit benne találtak), a beállításokban a **Könyvtár frissítése** pedig mindent listáz. Csak azoknak a csomagoknak a fejlécét olvassa be, amelyeket a fájlok nem ismernek. Ha senki sincs bejelentkezve, csak a konzol csomagjai látszanak. Ha egy profil az Útmutatóból be- vagy kijelentkezik, csak a profil része változik: beolvassa az új profil fájlját és enumerációját, újraépíti azokat a címeket, amelyeket az új és a régi profil érint (vagy átmásolja őket, ha csak a játékstatisztikájuk és a mentéseik változnak), a konzol csomagjai pedig maradnak, ahogy vannak. Egy frissítés közbeni bejelentkezés szünetelteti a frissítést, amíg a profil meg nem jelenik. A hibakereső kiszolgáló `library.profile` parancsa lépésenként méri ezt, és összeveti egy teljes újraépítéssel. A könyvtár, a képek és a Marketplace beolvasása szünetel, amíg a felhasználó mozog (`UiIdle`), és egy mentés előbb egy új fájlba íródik, mielőtt a régit lecserélné, így ha közben elindítanak egy játékot, a mentés nem vész el.

**Témák**: a használatban lévő témát profilonként a `Data\CurrentTheme\<offline XUID>` mappában tárolja: a háttérképeit és az elsőből kiszámított színeket, a témát megnevező `theme.txt` fájllal (`package:<title>/<file>` vagy `builtin:<n>`). Induláskor csak a profil témaválasztását olvassa be; ha az a tárolt témát nevezi meg, a háttérképek és a színek onnan jönnek, a csomag csatolása és egy háttérkép újbóli mintavételezése nélkül. A témafájlok nem változnak, ezért csak a nevet hasonlítja össze. A beépített témák listáját csak akkor olvassa be a DashPackből (konzolon `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`), amikor a témaválasztónak szüksége van rá. Egy Xbox irányítópultban készített képtéma a háttérképét nyers képpontokként tárolja, nem JPEG-ként: ` RGB`, a szélesség és a magasság big-endian szavakként, majd a vörös, zöld és kék bájtok soronként; a `WallpaperImage` ezeket a háttérben egy `WriteableBitmap` képpontjaivá alakítja. A választott téma is profilonként van tárolva, és a bejelentkezés nélküli állapoté is, a `Data\ThemeChoice\<offline XUID or Nobody>.txt` fájlban; ahol nincs választás, ott az Xbox irányítópult témáját követi, ami bejelentkezés nélkül a Silverdash saját megjelenése. A szerkesztőben készített témák profilonként a `Data\CustomTheme` mappában vannak, a mindenkinek mentettek pedig a `Data\SavedThemes` mappában.

**Média**: a platform lejátszója csak URI-ról játszik le, ezért az irányítópult egy meghajtón lévő fájlt HTTP-n keresztül szolgál ki neki magán a konzolon (4602-es port, minden URL-ben egy minden indításkor kitalált kulccsal). Egy médiakiszolgáló fájljai is ugyanezen a kiszolgálón mennek át, mivel a lejátszó nem játszik le egy másik gépről. A médiakiszolgálókat SSDP-kereséssel találja meg, és a ContentDirectory szolgáltatásukon keresztül böngészi; a `tests/dlna_server.py` egy kis kiszolgáló a kipróbálásához.

**Képek** (`Services/MarketplaceArt.cs`): a borító, a háttér, a szalagkép és a csempe elsősorban az [x360db](https://github.com/xenia-manager/x360db)-ből jön, annak saját GitHub Pages-másolataiból (`titles/<title ID>/artwork/`; egy eredeti Xbox-játéké az Xbox Originals kiadása alatt, ahogy a Marketplace-en szerepel), `Data\Art\<title ID>\x360db-<file>` néven tárolva, ahhoz, ami még nincs meg a Marketplace-ről (a Marketplace-ről tárolt képek maradnak). Egy eredeti Xbox-játék borítója, ha az x360db-ben nincs meg, az [xdb](https://github.com/xemu-project/xdb)-ből jön, a borítója 256 × 365-ös bélyegképeként (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, így a 4D530002 az `MS/002`), a játék saját azonosítója alatt, `xdb-boxartlg.jpg` néven tárolva; ezek nélkül, és a képernyőképekhez, az Xbox Marketplace-ről (`download.xbox.com` és a katalógus, HTTP-n). Egy cím adatai (a neve, a leírása, a műfaja, a fejlesztője, a kiadója és a megjelenés dátuma) szintén az x360db `info.json` fájljából jönnek, `x360db-info.json` néven tárolva, a katalógusból pedig csak egy olyan címhez, amely nincs meg az x360db-ben. A GitHub csak HTTPS-t szolgál ki. A platform `HttpWebRequest` osztálya tud HTTPS-t, de csak a konzol régi hitelesítésszolgáltatóival (ma eléri az `api.github.com` címet és a GitHub Pages oldalakat, a `github.com` vagy az `example.com` címet nem), és csak a UI-szálon, ezért a [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) könyvtáron keresztül megy: libcurl Mbed TLS-en, TLS 1.2-vel és 1.3-mal, `https360.dll` néven a `default.xex` mellett a `cacert.pem` fájllal, a Mozilla főtanúsítványaival, a `Silverlight360.Https.dll` `HttpsClient` osztályán keresztül hívva, amelyre a projekt hivatkozik. Az alkalmazás 16 MB-os heappel indítja (`App.xaml.cs`), nem a könyvtár 96 MB-jával. A `tools\Configure.ps1` tölti le őket a GitHub-kiadásából, az SHA-256 értékkel ellenőrizve, a `lib/Silverlight360.Https` mappába (a git figyelmen kívül hagyja); egy újabb kiadáshoz ott a `$httpsVersion` és a `$httpsSha256` értékét kell módosítani. A 0x8D000000 címre töltődik be, amely egy Silverlight-alkalmazás folyamatában szabad a konzolon. Egy fájl, amely egy forrásban nincs meg, egy `.missing` jelölőt hagy, amelyet 7 nap után újra lekérdez, egy elérhetetlen forrást pedig 2 percre félretesz anélkül, hogy a másikat feltartaná. A hibakereső kiszolgáló `net.https <url>` parancsa a Silverlight360.Https könyvtáron keresztül küld egy kérést. A `net.dropin` regisztrálja a Silverlight360.Https helyettesítőjét (`HttpsRequestCreator`) a `https://` címekhez az irányítópult következő indításáig, így a `net.fetch` (egy `HttpWebRequest`) és a `net.webclient` (egy `WebClient` GET, vagy törzzsel POST) rajta keresztül megy; maga az irányítópult nem regisztrálja.

**Rendszerbeállítások** (`Services/ConsoleSettings.cs`): az Xbox irányítópult Konzolbeállításai (dash 2.0.17559), úgy olvasva és írva, ahogy ő teszi: XConfig-beállítások az `ExGetXConfigSetting`/`ExSetXConfigSetting` függvényekkel (3-as felhasználói kategória, 7-es Xbox kategória), a videóillesztő beállításai (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName`, valamint a rendszervezérlő a távirányítóhoz. A Hálózati beállítások (`Services/NetworkSettings.cs`, `Native/XNet.cs`) a xam hálózati konfigurációján keresztül mennek (`XnpLoadConfigParams`/`XnpSaveConfigParams`, majd `XnpConfig`; a xam titkosítva tárolja az 5-ös XConfig-kategóriában), valamint a vezeték nélküli adapter beállításain keresztül (`XNetGetOpt`/`XNetSetOpt`); a Hálózati statisztika a konzol socketjeivel mér, egy UDP-visszhanggal az `x1ds.xboxlive.com:3074` címre, egy feltöltéssel a `networktest.xboxlive.com` címre és egy HTTP-letöltéssel a `speedtest.xboxlive.com` címről, ahogy az Xbox irányítópult is. A Rendszerinformáció (`Services/SystemInfo.cs`) a sorozatszámot és a konzolazonosítót az `XeKeysGetKey`/`XeKeysGetConsoleID` függvényekkel olvassa be, a kernel verzióit az exportjaiból, a támogatási kódokat pedig úgy, ahogy az Xbox irányítópult összeállítja őket, kivéve az E és a P kódot: az `XamPackageManagerGetAuthoritativeManifestVersion` lefagyasztja a konzolt, ha egy alkalmazás hívja, ezért ez a kettő kimarad. Egy HDMI- vagy DVI-kijelzőnél a felbontáslista hozzáadja a `VdEnumerateVideoModes` által adott módokat, de ez visszahív a felügyelt kódba, amit a konzol runtime-ja megtagad (a xenia kijelzője sosem jut el idáig); helyette a HDTV-lista jelenik meg. Egy felbontás a `VdSetDisplayModeOverride` függvénnyel kerül feljegyzésre a kijelző következő indításához. A listái, a 83 időzóna, a 42 területi beállítás és a nyelvlisták a `ConsoleSettingsTables.cs` fájlban vannak. Az Xbox irányítópult egy videóbeállítást a saját kijelzőjének alaphelyzetbe állításával vesz használatba; a Silverdash360 ehelyett újraindul, és egy felbontásnál a régit a `Data\display-trial.txt` fájlban tartja meg, hogy visszaállítsa, hacsak az új felbontásban történő indítást 10 másodpercen belül meg nem erősítik. Ha egy beállítási oldalról indul újra, a Beállítások részen és a Rendszerbeállításokon keresztül visszatér arra az oldalra (`Data\settings-return.txt`), így a B ugyanazon az úton visz vissza. A rendszervezérlő beállító parancsai (a Távirányító 0x95-ös parancsa) válaszpuffer nélkül mennek: a `HalSendSMCMessage` a kernelt lefoglalva vár egy válaszra, ezek pedig nem küldenek választ. A hibakereső kiszolgáló `xconfig.get <category> <setting> <size>` és `xconfig.av` parancsai beolvassák őket.

**Frissítések**: a legújabb kiadás a GitHub API-jából jön HTTPS-en, a Silverlight360.Https könyvtáron keresztül (lásd: **Képek**), egy háttérszálon, a zip pedig a kiadás letöltéséből, követve annak átirányítását a GitHub fájltárolójára. A 0.1.4-es és a korábbi verziók a platform `HttpWebRequest` osztályán keresztül töltenek le, amely a konzol saját hitelesítésszolgáltatóival eléri a GitHub API-ját; a Silverlight360.Https akkor is működőképesen tartja a frissítéseket, ha a GitHub tanúsítványai egy olyan szolgáltatóhoz kerülnek, amelyet a konzol nem ismer. A zipet a kiadás méretével és SHA-256 értékével ellenőrzi, a fájljait `.new` néven az irányítópult fájljai mellé írja, minden futó fájlt `.old` névre nevez át (a rendszer ezt egy használatban lévő fájlnál is megengedi), és az újat a helyére teszi; hiba esetén visszateszi a régieket. Egy kiadás natív képe csak arra a runtime-ra kerül fel, amelyet a `NativeImage.txt` fájlja feljegyez; nélküle a frissítés egy telepített `Silverdash360.ni.dll` fájlt is `.old` névre nevez át, és az irányítópult értelmezve fut. Az irányítópult újraindul, a következő indítás pedig törli az `.old` fájlokat. A Debug buildek maguktól nem keresnek frissítést; a hibakereső kiszolgáló `update.check`, `update.verify` és `update.install` parancsai tesztelik.

## Bővítés { #extending-it }

- **Új rész a hubon**: implementáld az `IDashboardModule` interfészt (vagy származtass a `DashboardModule` osztályból), és add hozzá a `ModuleRegistry` regisztrációhoz, vagy hívd meg a `ModuleRegistry.Register` metódust, mielőtt a hub megjelenik. Egy rész egy nézetet, egy fejlécet, egy sorrendet és egy gombfeliratot ad, és a `ForwardEdges` segítségével átadja a hubnak a D-pad bal és jobb szélét.
- **Új alapbeállítás**: adj hozzá egy `BasicSetting` elemet a `BasicSettings.All` listához, a `Since` értékét eggyel nagyobbra állítva a legújabbnál. A beállítások listázzák, az üdvözlőképernyő pedig az őt hozó frissítés után egyszer megnyílik, újként jelölve.
- **Több alkalmazás megkülönböztetése a játékoktól**: adj hozzá egy `ITitleClassifier` elemet a `Library.Classifiers` listához. Az osztályozókat sorrendben kérdezi meg, és az első válasz nyer.
- **Másik tartalomforrás**: implementáld az `IContentSource` interfészt, például egy hálózati megosztás csomagjainak listázásához, és add át a `Library` osztálynak.
- **A címek új nézete**: a `TileGrid` bármilyen `ITileTemplate` sablont elfogad. A `RowTemplate` egy `RowData` leírásból készít sorokat, a `CoverTileTemplate` pedig borítókat.
