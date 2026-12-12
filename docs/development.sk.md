# Vývoj { #development }

Silverdash360 je napísaný v C# a XAML pre platformu Silverlight konzoly Xbox 360 a zostavuje sa pomocou SDK [Silverlight360](https://github.com/Digiex/Silverlight360).

## Zostavovanie { #building }

Potrebujete to, čo potrebuje Silverlight360 (pozrite si jeho [príručku Začíname](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), vrátane profilu runtimu (pozrite si [Runtime](#the-runtime)). Najprv, raz po naklonovaní, v PowerShelli:

```powershell
.\tools\Configure.ps1
```

Nájde Silverlight360: `-Sdk <folder>`, premenná prostredia `SILVERLIGHT360`, posledná konfigurácia alebo klon `Silverlight360` vedľa tohto repozitára; ak nič z toho nie je, ponúkne, že ho tam naklonuje (`-CloneSdk` bez pýtania). Potom spustí vlastný `tools\Configure.ps1` zo Silverlight360, ktorý skontroluje MSBuild, Silverlight 3 SDK a profil runtimu, získa XboxNGen a nájde xenia-edge (alebo ponúkne jeho stiahnutie); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` a `-NonInteractive` sa odovzdajú jemu. Potom stiahne vydanie [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), ktoré balík potrebuje na HTTPS, skontroluje ho podľa jeho SHA-256 a rozbalí ho do `lib\Silverlight360.Https` (git ho ignoruje). Nakoniec skontroluje, čo potrebujú ostatné nástroje tohto repozitára, všetko nepovinné, keďže zostavovanie nič z toho nepotrebuje: Python 3.7 alebo novší pre `tools\deploy.py`, `tools\screenshot.py` a testy, GitHub CLI pre `tools\Release.ps1` a MkDocs pre dokumentáciu. Čo našiel, sa zapíše do `config.json` (git ho ignoruje), takže ostatné nástroje nepotrebujú `-Sdk`; `.\tools\Configure.ps1 -Show` to vypíše. Spustite ho znova po inštalácii niečoho, čo hlási ako chýbajúce, alebo na aktualizáciu XboxNGen.

Potom:

```powershell
.\tools\Build.ps1 -Debug
```

Každá zostava je jedna z dvoch:

- `-Debug` sa spúšťa so zapnutým ladiacim serverom (pozrite si nižšie) a ukladá sa do `src\Silverdash360\bin\Debug\xbox\`. Používajú ju `tools\deploy.py`, `tools\Run.ps1` a testy.
- `-Release` sa spúšťa s vypnutým ladiacim serverom, kým ho nezapne Nastavenia > **Ladiaci server**, a ukladá sa do `src\Silverdash360\bin\Release\xbox\`. Zostavy pre iných sú tieto. `tools\Run.ps1 -Release` ju spustí.

Obe skompilujú `Silverdash360.dll` do natívneho obrazu, `Silverdash360.ni.dll`, pomocou [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (ako to predvolene robí `Build-XboxApp.ps1` zo SDK; pozrite si jeho stránku o [natívnych obrazoch](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), takže kód dashboardu beží skompilovaný namiesto cez interpret IL runtimu: na konzole bežia jeho benchmarky desiatky až stovky ráz rýchlejšie. Pritom asi minútu beží [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b alebo novší), ten, ktorý nastavil `tools\Configure.ps1`, a nedá sa to, kým beží iný xenia-edge. `-NoNGen` zostavuje bez obrazu, rýchlejšie; taký balík beží interpretovane. Obraz nie je podpísaný, čo konzoly, na ktorých Silverdash360 beží, dovoľujú.

Obraz je viazaný na presne ten `Silverdash360.dll`, z ktorého bol vytvorený: obraz ponechaný vedľa novšieho `Silverdash360.dll` zastaví runtime pri spustení. Zostava má vždy zodpovedajúci obraz alebo žiadny a `tools\deploy.py`, `tools\Run.ps1 -Install` a aktualizácia v aplikácii nainštalovaný obraz premenujú alebo odstránia, keď to, čo nahrávajú, žiadny nemá. Kým je obraz načítaný, nastavenia zobrazujú **XboxNGen**, ako to žiada licencia XboxNGen.

`-AppOnly` zapíše len vlastné súbory Silverdash360, bez runtimu, ale s natívnym obrazom, do `bin\<Debug|Release>\app\`. Obraz sa najprv vytvorí v celom balíku, ktorý zostane v `bin\<Debug|Release>\xbox\`, a hodí sa len k runtimu vytvorenému z rovnakej darcovskej aplikácie ako profil SDK (z Plexu, ako runtime základného balíka); `-NoNGen` ho vynechá. `-Sdk` vyberie iné SDK, než aké našiel `Configure.ps1`, rovnako ako premenná prostredia `SILVERLIGHT360`.

Balík beží ako titul, z ktorého pochádza profil runtimu SDK (predvolene Plex), takže sa spúšťa ako táto aplikácia. Ladiaci server počúva na porte 4601 bez hesla, a preto ho zostavy Release nechávajú vypnutý: jeho zapnutie umožní komukoľvek v sieti ovládať dashboard.

## Runtime { #the-runtime }

Silverdash360 beží na platforme Silverlight, s ktorou boli vydané vlastné aplikácie konzoly: na runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` a ostatné) a jeho zostaveniach frameworku. Patria Microsoftu a darcovskej aplikácii, takže vydania na GitHube obsahujú len vlastné súbory Silverdash360 a používatelia dostanú runtime so základným balíkom z [vlákna na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (pozrite si [Inštalácia](install.md)). Ak chcete zostaviť Silverdash360 alebo vytvoriť základný balík, vytvorte si runtime sami z rozbalenej aplikácie Plex pre Xbox 360, verzie 0.0.0.7; [príručka Začíname zo Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) uvádza, kde ju získať a ako ju rozbaliť. V PowerShelli v priečinku Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Runtime je priečinok `runtime\plex-2015\package`, ktorý vytvorí, raz pre všetky verzie Silverdash360. Zostava spojí ho so súbormi Silverdash360; to isté urobí skopírovanie súborov zo zipu vydania cez kópiu tohto priečinka. `default.xex` balíka je súbor platformy, upravený tak, aby nebežal ako titul darcovskej aplikácie, takže sa spustí len na konzole, ktorá spúšťa homebrew.

## Vydania { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` vytvorí zostavu Release vlastných súborov Silverdash360 (`Build.ps1 -Release -AppOnly`, tých, ktoré uvádza `XboxAppOnly` zo SDK), zabalí ich do zipu s `INSTALL.txt` a zverejní zip v GitHub Releases s commitmi od posledného vydania ako poznámkami. Zip neobsahuje `default.xex`, runtime ani zostavenia frameworku, ani ich obrazy: patria Microsoftu a darcovskej aplikácii a skript sa zastaví, ak je niektorý z nich v ňom, takže ten, kto ho inštaluje, ho nakopíruje cez základný balík alebo cez vlastný profil runtimu.

Zip vždy obsahuje aj natívny obraz svojho `Silverdash360.dll`, ktorý zostava vytvorí v celom balíku Release, a `NativeImage.txt`, runtime, pre ktorý bol obraz vytvorený: každý natívny obraz runtimu a `xcoreclr.dll` s ich veľkosťou. Runtime základného balíka je práve tento (z Plexu). Aktualizácia v aplikácii nainštaluje obraz, len keď súbory v priečinku dashboardu zodpovedajú záznamu; inak obraz vynechá a dashboard beží interpretovane. `INSTALL.txt` hovorí, že pri inom runtime ho treba vynechať ručne.

Každé vydanie má vyššiu verziu ako predchádzajúce, so značkou `v<version>`. Je to `Silverdash360Version` v `Silverdash360.csproj`, keď je vyššia ako verzia posledného vydania, takže vedľajšiu alebo hlavnú verziu možno nastaviť ručne; inak skript zvýši číslo opravy posledného vydania (alebo časť, ktorú určí `-Bump Minor` alebo `-Bump Major`). Nová verzia sa zapíše commitom do súboru projektu a tento commit sa pushne, takže vydanie sa z neho zostaví a označí; všetko pred ním už musí byť commitnuté a pushnuté. Názov vydania obsahuje číslo zostavy, ktoré zobrazujú nastavenia. Skript potrebuje prihlásené GitHub CLI (`gh`). `-DryRun` zobrazí verziu, zostaví zip a zobrazí poznámky, bez commitu, pushu a zverejnenia. `-Highlight 'Huge performance improvements'` pridá riadky na začiatok poznámok, nad commity; obrazovka aktualizácie zobrazuje prvé riadky poznámok. `-NotesFile <file>` použije namiesto commitov súbor Markdown s poznámkami napísanými pre používateľov dashboardu; obrazovka aktualizácie zobrazí jeho prvých 12 riadkov ako obyčajný text, takže to najdôležitejšie dajte na začiatok, každé na jeden riadok.

`.\tools\Release.ps1 -Console` vytvorí základný balík, ktorý ponúka [vlákno na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), a nič nevydá: celý balík Release vrátane runtimu v priečinku `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) na skopírovanie do konzoly. Obsahuje súbory darcovskej aplikácie a Microsoftu, takže sa zverejňuje na Digiex, a nie na GitHube. Vedľa priečinka obsahuje `install_updates.cmd` a `install_updates.command` (`tools\package`), ktoré stiahnu najnovšie vydanie z GitHubu a vložia jeho súbory do priečinka tak ako vlastná aktualizácia dashboardu: skontrolované podľa SHA-256 z GitHubu, bez `INSTALL.txt` a bez natívnych obrazov pri inom runtime, než uvádza `NativeImage.txt`.

## Dokumentácia { #the-documentation }

Tento web je priečinok `docs`, zostavený pomocou [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Push do `master`, ktorý ho mení, ho zverejní na GitHub Pages (`.github/workflows/docs.yml`). Na ukážku:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Ladiaci server a testy { #debug-server-and-tests }

Kým je ladiaci server zapnutý (v zostave Debug od spustenia; v zostave Release od chvíle, keď ho zapne Nastavenia > **Ladiaci server**), prijíma príkazy na porte TCP 4601, každý na jednom riadku, a odpovedá riadkom JSON: čo obsahuje knižnica, priamo volané funkcie konzoly, pamäť, záznam, čo je na obrazovke, stlačenia tlačidiel, snímkové frekvencie a benchmarky vlastnej práce dashboardu. Nastavenia zobrazujú jeho adresu. Nastavenie sa ukladá, takže zostava nasadená cez inú, ktorá ho má zapnuté, sa spustí so zapnutým; nemá heslo, takže kým je zapnutý, ktokoľvek v sieti môže ovládať dashboard.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Prvý spustí testy API, funkčné a výkonnostné testy proti konzole a môže porovnať výkon s predchádzajúcim behom; druhý je shell na písanie príkazov. Príkazy, protokol a pridávanie testov nájdete v [tests/README.md](../tests/README.md).

Na nahratie novej zostavy do konzoly a jej spustenie, cez vlastný server FTP dashboardu a ladiaci server:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Zistí, odkiaľ dashboard beží (inak `/Hdd1/Apps/Silverdash360`), nahrá len zmenené súbory, spustí novú zostavu cez prípravný priečinok, aby sa neprepísal žiadny spustený súbor, skontroluje, či sa spustila, a spustí testy uvedené za `--`. Pozrite si [Deploying a build](../tests/README.md#deploying-a-build).

## Spustenie v xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` dá xenii vlastný priečinok obsahu, takže dashboard sa dá vyskúšať na známej sade balíkov bez zásahu do obsahu xenie (pozrite si [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Dashboard potrebuje nižšie uvedené funkcie XAM, ktoré xenia-edge zatiaľ nemá; sú vo vetve `pr-dashboard-content` a majú sa navrhnúť do xenia-edge.

| Funkcia | Na čo ju dashboard používa |
|---|---|
| `XamContentAggregateCreateEnumerator` | Všetky balíky všetkých titulov, ako ich zobrazuje dashboard konzoly |
| `XamContentGetMetaDataInternal` | Názvy, popis a obrázky z hlavičky balíka |
| `XamContentLaunchImageInternalEx` | Spustenie balíka |

Pevný disk xenie má len priečinok `Content`, takže zostava spustená z `bin\Debug\xbox` nemôže ukladať svoju knižnicu, obrázky ani záznamy. Ak ich má ukladať, nainštalujte ju do priečinka obsahu: `-Install` skopíruje zostavu do `<ContentRoot>\Silverdash360` a spustí ju odtiaľ, kde dashboard nájde sám seba ako `/Hdd1/Content/Silverdash360` a svoje údaje ukladá do `Data` vedľa seba. `-Fresh` najprv tento `Data` odstráni, ako pri novej inštalácii.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Snímky obrazovky pre dokumentáciu { #screenshots-for-the-docs }

`tools/docs_screenshots.py` zhotoví snímky obrazovky pre dokumentáciu zo spusteného dashboardu; `tools/Screenshots.ps1` to robí v xenii, jeden jazyk naraz, ako konzola nastavená na daný jazyk a krajinu, ktorá ním hovorí, s titulmi testovacej knižnice:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Anglické sú `docs/images/<name>.webp`, ostatné `<name>.<language>.webp`, ktoré zobrazujú stránky dokumentácie v danom jazyku ([Preklad dokumentácie](translating.md#translating-the-docs)).

### Testovacia knižnica { #the-test-library }

Aby sa dalo používateľské rozhranie vyskúšať s knižnicou ľubovoľnej veľkosti tam, kde je nainštalované málo, ako v xenii, majú zostavy Debug testovaciu knižnicu: vymyslené balíky pre skutočné tituly, zobrazené spolu s vlastnými balíkmi konzoly. Police, filtre, hľadanie, úložisko a stránky titulov s nimi zaobchádzajú ako so skutočnými balíkmi a ich obaly a údaje pochádzajú z x360db a xdb podľa ID titulu, ako pri každom titule. Nič z nich nie je na jednotke, takže spustenie niektorého len oznámi, že je v testovacej knižnici, a neukladajú sa do vyrovnávacej pamäte knižnice.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (alebo `library.test` ladiaceho servera, aj na konzole) určuje, koľko titulov každého druhu: hry pre Xbox 360, Arcade, Indie a XNA, hry pre pôvodný Xbox a aplikácie, tu najviac 50 z každého, alebo `all` pre všetky, asi 7 000, alebo `off`. `library.test` hneď znova načíta knižnicu. V xenii zostaňte pri približne 300 z každého druhu: pri väčšom počte sa xenia počas načítania knižnice zastaví s „Overflowed stackpoints“, čo konzola nerobí (zobrazí 1 000 z každého druhu, asi 3 800 titulov, vedľa vlastných). Prvých 12 hier má každá doplnok, aktualizáciu titulu a uloženú hru pre obsah stránky titulu. Sú na vlastnom úložnom zariadení, **Testovacia knižnica** v možnostiach políc.

Tituly sú v `tests/library/TestLibrary.tsv`, ktorý vytvára `tools/test_library.py`: hry pre Xbox 360 z `games.json` z x360db, hry pre pôvodný Xbox z xdb a aplikácie z rozbaleného výpisu aplikácií (`--apps <folder>`, priečinok každej aplikácie s jej `default.xex`, načítaný pomocou xextool). Spustite ho znova na aktualizáciu titulov.

Ak chcete pri spustení prihlásiť profil, odovzdajte `--logged_profile_slot_0_xuid=<offline XUID>` v `-ExtraArgs`; xenia si prijaté prepínače ukladá do konfigurácie, takže ak chcete znova začínať bez prihlásenia, odstráňte tam tento riadok. Prihlasovanie a odhlasovanie počas behu dashboardu je v ponuke Profile v xenii.

Dashboard zapisuje, čo robí, do záznamu xenie ako `(DbgPrint) [Silverdash] ...`. Pre server FTP spúšťajte s `--systemlink_transport=off` (napríklad `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): inak sokety dashboardu prenáša emulácia System Link v xenii a na PC nič nepočúva. Xenia presúva port 21 na 10021 a pevný disk tam má len priečinok `Content`.

## Ako to funguje { #how-it-works }

Všetko je v C#. Vlastné funkcie konzoly sa volajú cez `DllImport` podľa ordinálu, so štruktúrami odovzdávanými ako pripnuté buffery big-endian: `NativeBuffer` a `BigEndian` zo spoločnej knižnice Silverlight360, Silverlight360.Common ([jej dokumentácia](https://digiex.github.io/Silverlight360/common-library/)), na ktorú odkazuje zostava SDK a ktorú balí vedľa `Silverdash360.dll`, s vlastným natívnym obrazom.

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

Knižnica sa načítava tak, ako ju načítava dashboard konzoly:

1. **Obsah**: `XamContentAggregateCreateEnumerator` cez všetky tituly, pre spoločný obsah a pre prihlásený profil, ktorý vracia 0x200-bajtové záznamy `XCONTENT_DATA_INTERNAL`: všetkých typov pri prvom spustení alebo úplnom obnovení, inak typov, ktoré spúšťajú hry a aplikácie (pozrite si nižšie).
2. **Metaúdaje**: `XamContentGetMetaDataInternal` pre každý balík, pre názvy, popis, vydavateľa, verziu, veľkosť a miniatúry.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pre kartu hráča, `XamUserCreateTitlesPlayedEnumerator` a `XamUserCreateAchievementEnumerator` a `XamReadTile` pre dlaždice hier a obrázky hráčov.
4. **Spúšťanie**: `XamContentLaunchImageInternalEx` so záznamom balíka, po kontrole, že nie je čiastočne stiahnutý ani poškodený. Spustiteľný súbor z priečinka Apps alebo Games sa spúšťa cez `XamLoaderLaunchTitleEx` s príznakmi 0 a so svojím priečinkom ako jednotkou D:.
5. **FTP**: Winsock konzoly (`Socket`: `Services/NetSockets.cs`) na vlastných vláknach a súborové volania jadra na cestách zariadení jednotiek.

`LibraryCache` ukladá záznamy a metaúdaje hlavičiek do priečinka `Data` v priečinku, kam je dashboard nainštalovaný: balíky konzoly a spustiteľné súbory z Apps a Games, rovnaké bez ohľadu na to, kto je prihlásený, do `library.bin`, a vlastné balíky každého profilu (jeho uložené hry a motívy) do `Profiles\<offline XUID>.bin`. Balík patrí profilu, keď ho našla enumerácia profilu, bez ohľadu na XUID v jeho zázname. Pri spustení sa najprv zobrazí uložená knižnica, balíky konzoly s balíkmi prihláseného profilu. Potom sa znova zobrazia len typy, ktoré spúšťajú hry a aplikácie, s inštaláciami diskov a motívmi: na konzole stojí každý zobrazený typ viac ako 2 s bez ohľadu na to, koľko má balíkov, plus asi 16 ms na balík, a týchto je len niekoľko stoviek z tisícov. Deväť typov sa zobrazuje naraz, každý vo vlastnom vlákne, keďže výpisy konzoly sa prekrývajú: postupne 25 s, naraz 13 s (`library.types` ladiaceho servera meria oboje). Doplnky, uložené hry, predmety avatara, videá a ostatné zostanú, ako boli uložené; stránka titulu znova zobrazí balíky tohto titulu (doplnok obsahujúci aplikáciu, ako Air Band, si ponechá, čo sa v ňom našlo) a **Obnoviť knižnicu** v nastaveniach zobrazí všetko. Hlavičky sa čítajú len pri balíkoch, ktoré súbory nepoznajú. Keď nie je nikto prihlásený, zobrazia sa len balíky konzoly. Prihlásenie alebo odhlásenie profilu v sprievodcovi (Guide) zmení len časť profilu: načíta sa súbor a enumerácia nového profilu, tituly, ktorých sa týka nový a starý profil, sa znova zostavia (alebo skopírujú, keď sa menia len ich štatistiky hrania a uložené hry) a balíky konzoly zostanú, ako sú. Prihlásenie počas obnovenia pozastaví obnovenie, kým sa profil nezobrazí. `library.profile` ladiaceho servera meria tento krok po krokoch a porovnáva ho s úplným zostavením. Čítanie knižnice, obrázkov a Marketplace sa pozastaví, kým sa používateľ pohybuje (`UiIdle`), a uloženie sa zapíše do nového súboru predtým, ako sa nahradí starý, takže ak sa medzitým spustí hra, nestratí sa.

**Motívy**: používaný motív sa ukladá pre každý profil v `Data\CurrentTheme\<offline XUID>`: jeho tapety a farby vypočítané z prvej, s `theme.txt`, ktorý motív pomenúva (`package:<title>/<file>` alebo `builtin:<n>`). Pri spustení sa načíta len voľba motívu profilu; keď pomenúva uložený motív, tapety a farby pochádzajú odtiaľ, bez pripájania balíka a bez opätovného vzorkovania tapety. Súbory motívov sa nemenia, takže sa porovnáva len názov. Zoznam vstavaných motívov sa číta z DashPacku (na konzole `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) len vtedy, keď ho potrebuje výber motívu. Obrázkový motív vytvorený v Paneli Xbox ukladá svoju tapetu ako surové pixely, nie ako JPEG: ` RGB`, šírka a výška ako slová big-endian, potom bajty červenej, zelenej a modrej po riadkoch; `WallpaperImage` ich na pozadí prevedie na pixely `WriteableBitmap`. Vybraný motív patrí tiež každému profilu, aj stavu bez prihlásenia, v `Data\ThemeChoice\<offline XUID or Nobody>.txt`; bez voľby sa sleduje motív Panela Xbox, čo je pre stav bez prihlásenia vlastný vzhľad Silverdash. Motívy z editora sa ukladajú pre každý profil do `Data\CustomTheme` a uložené pre všetkých do `Data\SavedThemes`.

**Médiá**: prehrávač platformy prehráva len z URI, takže dashboard mu súbor na jednotke poskytuje cez HTTP priamo na konzole (port 4602, s kľúčom vymysleným pri každom spustení v každej URL). Súbory mediálneho servera idú cez ten istý server, keďže prehrávač neprehrá z iného počítača. Mediálne servery sa hľadajú vyhľadávaním SSDP a prechádzajú cez ich ContentDirectory; `tests/dlna_server.py` je malý server na vyskúšanie.

**Obrázky** (`Services/MarketplaceArt.cs`): obal, pozadie, banner a dlaždica pochádzajú najprv z [x360db](https://github.com/xenia-manager/x360db), z jeho vlastných kópií na GitHub Pages (`titles/<title ID>/artwork/`; pri hre pre pôvodný Xbox pod jej vydaním Xbox Originals, ako ho má Marketplace), uložené ako `Data\Art\<title ID>\x360db-<file>`, pre to, čo ešte nie je uložené z Marketplace (obrázky uložené odtiaľ zostanú). Obal hry pre pôvodný Xbox, ktorý x360db nemá, pochádza z [xdb](https://github.com/xemu-project/xdb), miniatúra jej obalu 256 × 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, takže 4D530002 je `MS/002`), pod vlastným ID hry, uložená ako `xdb-boxartlg.jpg`; bez nich a pre snímky obrazovky z Xbox Marketplace (`download.xbox.com` a katalóg, cez HTTP). Údaje titulu (jeho názov, popis, žáner, vývojár, vydavateľ a dátum vydania) pochádzajú tiež z `info.json` z x360db, uložené ako `x360db-info.json`, a z katalógu len pre titul, ktorý x360db nemá. GitHub poskytuje len HTTPS. `HttpWebRequest` platformy HTTPS zvláda, ale len so starými certifikačnými autoritami konzoly (dnes dosiahne `api.github.com` a GitHub Pages, nie `github.com` ani `example.com`) a len vo vlákne UI, takže ide cez [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl na Mbed TLS s TLS 1.2 a 1.3, ako `https360.dll` vedľa `default.xex` s `cacert.pem`, koreňovými certifikátmi Mozilly, volané cez `HttpsClient` v `Silverlight360.Https.dll`, na ktorý projekt odkazuje. Aplikácia ho spúšťa s 16 MB haldou (`App.xaml.cs`), nie s 96 MB knižnice. `tools\Configure.ps1` ich sťahuje z jeho vydania na GitHube, skontrolované podľa jeho SHA-256, do `lib/Silverlight360.Https` (git ho ignoruje); novšie vydanie znamená zmenu `$httpsVersion` a `$httpsSha256` tam. Načíta sa na 0x8D000000, adresu, ktorá je v procese aplikácie Silverlight na konzole voľná. Súbor, ktorý zdroj nemá, zanechá značku `.missing`, na ktorú sa znova opýta po 7 dňoch, a zdroj, ktorý sa nedá dosiahnuť, sa nechá na 2 minúty bez zdržiavania toho druhého. `net.https <url>` ladiaceho servera pošle požiadavku cez Silverlight360.Https. `net.dropin` zaregistruje náhradu zo Silverlight360.Https (`HttpsRequestCreator`) pre `https://` do ďalšieho spustenia dashboardu, takže `net.fetch` (`HttpWebRequest`) a `net.webclient` (`WebClient` GET, alebo s telom POST) idú cez ňu; samotný dashboard ju neregistruje.

**Nastavenia systému** (`Services/ConsoleSettings.cs`): Nastavenia konzoly z Panela Xbox (dash 2.0.17559), čítané a zapisované tak ako on: nastavenia XConfig cez `ExGetXConfigSetting`/`ExSetXConfigSetting` (používateľská kategória 3, kategória Xbox 7), možnosti ovládača videa (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` a systémový radič pre diaľkové ovládanie. Nastavenia siete (`Services/NetworkSettings.cs`, `Native/XNet.cs`) idú cez sieťovú konfiguráciu xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, potom `XnpConfig`; xam ju uchováva zašifrovanú v kategórii XConfig 5) a možnosti bezdrôtového adaptéra (`XNetGetOpt`/`XNetSetOpt`); Štatistiky siete merajú pomocou soketov konzoly, echo UDP na `x1ds.xboxlive.com:3074`, odosielanie na `networktest.xboxlive.com` a sťahovanie HTTP zo `speedtest.xboxlive.com`, ako to robí Panel Xbox. Informácie o systéme (`Services/SystemInfo.cs`) čítajú sériové číslo a ID konzoly cez `XeKeysGetKey`/`XeKeysGetConsoleID`, verzie jadra z jeho exportov a kódy podpory tak, ako ich skladá Panel Xbox, okrem E a P: `XamPackageManagerGetAuthoritativeManifestVersion` konzolu zhodí, keď ho zavolá aplikácia, takže tieto dva sú vynechané. Pri displeji HDMI alebo DVI pridá zoznam rozlíšení režimy, ktoré vráti `VdEnumerateVideoModes`, ale to volá späť do spravovaného kódu, čo runtime konzoly odmieta (displej xenie sa tak ďaleko nikdy nedostane); namiesto toho sa zobrazí zoznam HDTV. Rozlíšenie sa zaznamená cez `VdSetDisplayModeOverride` pre ďalšie spustenie displeja. Jeho zoznamy, 83 časových pásiem, 42 miestnych nastavení a zoznamy jazykov, sú v `ConsoleSettingsTables.cs`. Panel Xbox začne používať nastavenie videa tak, že resetuje svoj displej; Silverdash360 sa namiesto toho znova spustí a pri rozlíšení si staré uloží do `Data\display-trial.txt`, aby ho vrátil, ak sa spustenie v novom nepotvrdí do 10 sekúnd. Keď sa znova spustí zo stránky nastavení, vráti sa na túto stránku cez sekciu Nastavenia a Nastavenia systému (`Data\settings-return.txt`), takže B vedie späť rovnakou cestou. Nastavovacie príkazy systémového radiča (0x95 pre Diaľkové ovládanie) sa posielajú bez buffera na odpoveď: `HalSendSMCMessage` čaká na odpoveď s blokovaným jadrom a tieto žiadnu neposielajú. `xconfig.get <category> <setting> <size>` a `xconfig.av` ladiaceho servera ich čítajú.

**Aktualizácie**: najnovšie vydanie pochádza z API GitHubu cez HTTPS pomocou Silverlight360.Https (pozrite si **Obrázky**), vo vlákne na pozadí, a zip zo sťahovania vydania, podľa jeho presmerovania na úložisko súborov GitHubu. Verzie 0.1.4 a staršie sťahujú cez `HttpWebRequest` platformy, ktorý dosiahne API GitHubu s vlastnými certifikačnými autoritami konzoly; Silverlight360.Https udrží aktualizácie funkčné, aj keď sa certifikáty GitHubu presunú k autorite, ktorú konzola nepozná. Zip sa skontroluje podľa veľkosti a SHA-256 vydania, jeho súbory sa zapíšu vedľa súborov dashboardu ako `.new`, každý spustený súbor sa premenuje na `.old` (systém to pri používanom súbore dovoľuje) a nový sa dá na jeho miesto; pri zlyhaní sa vrátia staré. Natívny obraz vydania sa nainštaluje len pri runtime, ktorý zaznamenáva jeho `NativeImage.txt`; bez neho aktualizácia premenuje aj nainštalovaný `Silverdash360.ni.dll` na `.old` a dashboard beží interpretovane. Dashboard sa znova spustí a ďalšie spustenie odstráni súbory `.old`. Zostavy Debug aktualizácie samy nehľadajú; testujú to `update.check`, `update.verify` a `update.install` ladiaceho servera.

## Rozšírenie { #extending-it }

- **Nová sekcia hubu**: implementujte `IDashboardModule` (alebo odvoďte od `DashboardModule`) a pridajte ju do `ModuleRegistry`, alebo zavolajte `ModuleRegistry.Register` pred zobrazením hubu. Sekcia poskytuje zobrazenie, hlavičku, poradie a legendu a pomocou `ForwardEdges` odovzdáva hubu ľavý a pravý okraj smerového ovládača.
- **Nové základné nastavenie**: pridajte `BasicSetting` do `BasicSettings.All` so `Since` o jedna vyšším ako najnovšie. Nastavenia ho zobrazia a uvítacia obrazovka sa raz otvorí po aktualizácii, ktorá ho prináša, s jeho označením ako nové.
- **Rozlíšenie ďalších aplikácií od hier**: pridajte `ITitleClassifier` do `Library.Classifiers`. Klasifikátory sa pýtajú v poradí a vyhráva prvá odpoveď.
- **Ďalší zdroj obsahu**: implementujte `IContentSource`, napríklad na zobrazenie balíkov zo sieťového zdieľania, a odovzdajte ho do `Library`.
- **Nové zobrazenie titulov**: `TileGrid` prijme ľubovoľnú `ITileTemplate`. `RowTemplate` vytvára riadky z popisu `RowData` a `CoverTileTemplate` vytvára obaly.
