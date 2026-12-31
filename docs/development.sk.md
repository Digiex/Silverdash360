# Vývoj { #development }

Silverdash360 je napísaný v C# a XAML na .NET 10 a Avalonii a pre Xbox 360 sa zostavuje pomocou [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Zostavovanie { #building }

Potrebujete Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) a Xbox360ADK v priečinku s názvom `Xbox360ADK` vedľa tohto repozitára alebo kdekoľvek inde, keď jeho priečinok uvádza premenná prostredia `ADK360`. Zip z [vydaní](https://github.com/Digiex/Xbox360ADK/releases) ADK už obsahuje zostavený runtime konzoly; pre klon jeho repozitára ho treba [zostaviť zo zdrojového kódu](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Kompilácia vopred potrebuje aj [xenia-edge](https://github.com/has207/xenia-edge), ktorého umiestnenie ADK raz zadáte z jeho priečinka v PowerShelli:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Potom z toho istého priečinka:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Balík je v `src\Silverdash360\bin\Release\xbox\`: je v ňom všetko, na čom Silverdash360 beží, takže priečinok skopírujte do konzoly a spustite jeho `default.xex`.

- `-Aot` skompiluje kód vopred do natívnych obrazov, súborov `.ni.dll`. Kompilátor je vlastný kompilátor konzoly, takže beží v xenii alebo s `-CompileOn Devkit` na vývojárskej konzole. `aot-assemblies.txt` uvádza zostavenia, ktoré kompiluje, a `app.aotprofile` metódy. Pozrite si stránku [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) v dokumentácii ADK.
- Bez neho je zostavenie rýchlejšie a nepotrebuje xeniu, ale konzola kompiluje kód za behu: Silverdash360 sa tak spúšťal 18 sekúnd, oproti asi 5.
- Ladiaci server je vypnutý, kým ho nezapne Nastavenia > **Ladiaci server**. Súbor s názvom `debug-server` vedľa `default.xex` ho na testovanie zapne pri každom spustení, kým tam je. Server nemá heslo, takže tento súbor do zostáv pre iných nedávajte.

Verzia pre PC je samostatný projekt: pozrite si [Na PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) obsahuje poznámky o tom, ako verzia pre konzolu vznikla a čo sa meralo, a [PLUGINS.md](../PLUGINS.md) je o vytváraní pluginov a štýlov panela.

## Vydávanie { #releasing }

1. Testy prejdú na konzole, aj na bežnej, nielen vývojárskej (`tests/run_tests.py`), so zostavou, ktorá sa bude vydávať.
2. `docs` a obrázky v nej opisujú, čo nová verzia robí, a `Silverdash360Version` v súbore projektu je nová verzia. Urobte commit.
3. `AutoUpdate.zip` je z vetvy `silverlight-autoupdate` (jej `AUTOUPDATE.md`), posledná verzia pre Silverlight, ktorá prevedie konzoly s verziou 0.5.0 alebo staršou na túto; v každom vydaní je rovnaký.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` zostaví zipy do `dist` a skontroluje ich: všetko je commitnuté, verzia je vyššia ako pri poslednom vydaní, balík je z tohto commitu, sú v ňom jeho natívne obrazy a licencie a nič v ňom nezostalo po testovaní. `-Trial` zmení nálezy na upozornenia, pre zipy, ktoré zostanú na vašom PC. `.\tools\Release-Windows.ps1` zostaví zip pre PC, `Silverdash360-Windows-<version>.zip` (64-bitový Windows, s vlastným .NET a s `files.txt`, ktorý uvádza každý súbor), s rovnakými kontrolami; aktualizácia verzie pre PC prijíma len tento.
5. Vyplňte `dist\release-notes.md`. Obrazovka aktualizácie vo verzii 0.5.0 zobrazuje prvých 12 riadkov ako obyčajný text, takže na začiatok patrí, ako aktualizácia prebieha.
6. Spustite test aktualizácie, ktorým musí prejsť každé vydanie: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Pre zip pre Xbox 360 a zip pre Windows v `dist` nechá posledné vydanie, aby sa samo aktualizovalo na novú verziu, a novú verziu, aby sa sama aktualizovala na neskoršiu (ten istý commit zostavený znova ako 999.0.0), zakaždým vlastnou aktualizáciou zo servera na PC, ktorý odpovedá tak ako GitHub. Zip pre Windows sa skúša na PC, bez okna; zip pre Xbox 360 na konzole so spusteným dashboardom a zapnutým ladiacim serverom, vo vlastnom priečinku testu (`-Folder`). Čo prešlo, sa zapíše do `dist\Silverdash360-<version>-update-test.json` spolu s SHA-256 každého zipu, takže znova zostavený zip potrebuje test znova. Podrobnosti sú v `tests/README.md`.
7. Označte commit značkou `v<version>`, pushnite ju a zverejnite pomocou `.\tools\Publish-Release.ps1`: predbežné vydanie so štyrmi zipmi a ich súbormi `.sha256`. Nezverejní nič, ak oba zipy v podobe, v akej sú teraz, neprešli testom aktualizácie (`-Check` iba kontroluje). Skontrolujte, či je `AutoUpdate.zip` podľa názvu prvý: 0.5.0 vezme prvý zip, ktorý tam je.
8. Vyskúšajte ho z vlastných súborov GitHubu, skôr než bude ponúknuté každému dashboardu: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` na konzole (`update.url` vo verzii 0.5.2, pozrite si `AUTOUPDATE.md`). Potom z neho urobte najnovšie vydanie: `gh release edit v<version> --prerelease=false --latest`. Uschovajte `Silverdash360-<version>-build.txt`: obsahuje commity a runtime, z ktorých bolo vydanie zostavené.

## Dokumentácia { #the-documentation }

Tento web je priečinok `docs`, zostavený pomocou [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Push do `master`, ktorý ho mení, ho zverejní na GitHub Pages (`.github/workflows/docs.yml`). Na ukážku:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Ladiaci server a testy { #debug-server-and-tests }

Kým je ladiaci server zapnutý (od chvíle, keď ho zapne Nastavenia > **Ladiaci server**, alebo od spustenia so súborom `debug-server` vedľa `default.xex`), prijíma príkazy na porte TCP 4601, každý na jednom riadku, a odpovedá riadkom JSON: čo obsahuje knižnica, priamo volané funkcie konzoly, pamäť, záznam, čo je na obrazovke, stlačenia tlačidiel, snímkové frekvencie a benchmarky vlastnej práce dashboardu. Nastavenia zobrazujú jeho adresu. Nastavenie sa ukladá, takže zostava nasadená cez inú, ktorá ho má zapnuté, sa spustí so zapnutým; nemá heslo, takže kým je zapnutý, ktokoľvek v sieti môže ovládať dashboard.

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

S hotovou zostavou, z priečinka ADK:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Priebežne vypisuje záznam dashboardu a po zadanom počte sekúnd xeniu zastaví. Dashboard číta svoje balíky funkciami konzoly, ktoré staršie verzie xenia-edge nemajú, takže použite aktuálnu. Nastavenia systému tam nemôžu čítať nastavenia konzoly.

Xenia dáva spúšťanému titulu vlastnú jednotku, takže dashboard nezistí, odkiaľ beží, a pevný disk xenie má len priečinok `Content`. Aby si ukladal nastavenia, knižnicu a obrázky, skopírujte balík do `Content\Silverdash360` v priečinku obsahu xenie a spustite ho odtiaľ: dashboard nájde sám seba ako `/Hdd1/Content/Silverdash360` a svoje údaje ukladá do `Data` vedľa seba. Ak chcete začať ako pri novej inštalácii, `Data` odstráňte.

### Snímky obrazovky pre dokumentáciu { #screenshots-for-the-docs }

`tools/docs_screenshots.py` zhotoví snímky obrazovky pre dokumentáciu zo spusteného dashboardu so zapnutým ladiacim serverom, na konzole alebo v xenii, jeden jazyk naraz. `--test-library` pre ne naplní police titulmi testovacej knižnice:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Anglické sú `docs/images/<name>.webp`, ostatné `<name>.<language>.webp`, ktoré zobrazujú stránky dokumentácie v danom jazyku ([Preklad dokumentácie](translating.md#translating-the-docs)).

### Testovacia knižnica { #the-test-library }

Aby sa dalo používateľské rozhranie vyskúšať s knižnicou ľubovoľnej veľkosti tam, kde je nainštalované málo, ako v xenii, je tu testovacia knižnica: vymyslené balíky pre skutočné tituly, zobrazené spolu s vlastnými balíkmi konzoly. Police, filtre, hľadanie, úložisko a stránky titulov s nimi zaobchádzajú ako so skutočnými balíkmi a ich obaly a údaje pochádzajú z x360db a xdb podľa ID titulu, ako pri každom titule. Nič z nich nie je na jednotke, takže spustenie niektorého len oznámi, že je v testovacej knižnici, a neukladajú sa do vyrovnávacej pamäte knižnice.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Potrebuje `tests/library/TestLibrary.tsv` skopírovaný vedľa `default.xex`, keďže balíky ho neobsahujú. `library.test` ladiaceho servera určuje, koľko titulov každého druhu: hry pre Xbox 360, Arcade, Indie a XNA, hry pre pôvodný Xbox a aplikácie, tu najviac 50 z každého, alebo `all` pre všetky, asi 7 000, alebo `off`. `library.test` hneď znova načíta knižnicu. V xenii zostaňte pri približne 300 z každého druhu: pri väčšom počte sa xenia počas načítania knižnice zastaví s „Overflowed stackpoints“, čo konzola nerobí (zobrazí 1 000 z každého druhu, asi 3 800 titulov, vedľa vlastných). Prvých 12 hier má každá doplnok, aktualizáciu titulu a uloženú hru pre obsah stránky titulu. Sú na vlastnom úložnom zariadení, **Testovacia knižnica** v možnostiach políc.

Tituly sú v `tests/library/TestLibrary.tsv`, ktorý vytvára `tools/test_library.py`: hry pre Xbox 360 z `games.json` z x360db, hry pre pôvodný Xbox z xdb a aplikácie z rozbaleného výpisu aplikácií (`--apps <folder>`, priečinok každej aplikácie s jej `default.xex`, načítaný pomocou xextool). Spustite ho znova na aktualizáciu titulov.

Ak chcete pri spustení prihlásiť profil, spustite xeniu s `--logged_profile_slot_0_xuid=<offline XUID>`; xenia si prijaté prepínače ukladá do konfigurácie, takže ak chcete znova začínať bez prihlásenia, odstráňte tam tento riadok. Prihlasovanie a odhlasovanie počas behu dashboardu je v ponuke Profile v xenii.

Pre ladiaci server a server FTP spustite xeniu s `--systemlink_transport=off`, ak túto možnosť má: inak sokety dashboardu prenáša emulácia System Link v xenii a na PC nič nepočúva. Xenia presúva port 21 na 10021 a pevný disk tam má len priečinok `Content`.

## Ako to funguje { #how-it-works }

Všetko je v C#. Vlastné funkcie konzoly sa volajú cez `DllImport` podľa ordinálu, so štruktúrami odovzdávanými ako pripnuté buffery big-endian: `NativeBuffer` a `BigEndian`, v `Common/`. To, čo má konzola spoločné pre každú aplikáciu, teda obrazovka, ovládače, sprievodca (Guide), mriežky dlaždíc, klávesnica na obrazovke a prehrávač médií, je z Xbox360ADK.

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

Knižnica sa načítava tak, ako ju načítava dashboard konzoly:

1. **Obsah**: `XamContentAggregateCreateEnumerator` cez všetky tituly, pre spoločný obsah a pre prihlásený profil, ktorý vracia 0x200-bajtové záznamy `XCONTENT_DATA_INTERNAL`: všetkých typov pri prvom spustení alebo úplnom obnovení, inak typov, ktoré spúšťajú hry a aplikácie (pozrite si nižšie).
2. **Metaúdaje**: `XamContentGetMetaDataInternal` pre každý balík, pre názvy, popis, vydavateľa, verziu, veľkosť a miniatúry.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pre kartu hráča, `XamUserCreateTitlesPlayedEnumerator` a `XamUserCreateAchievementEnumerator` a `XamReadTile` pre dlaždice hier a obrázky hráčov.
4. **Spúšťanie**: `XamContentLaunchImageInternalEx` so záznamom balíka, po kontrole, že nie je čiastočne stiahnutý ani poškodený. Spustiteľný súbor z priečinka Apps alebo Games sa spúšťa cez `XamLoaderLaunchTitleEx` s príznakmi 0 a so svojím priečinkom ako jednotkou D:.
5. **FTP**: blokujúce sokety `Socket` z .NET (`Services/NetSockets.cs`, cez sokety xsdk na Winsocku konzoly) na vlastných vláknach, kde každé čakanie je `Poll` dlhý najviac 250 ms, aby ho zatvorenie soketu ukončilo, a súborové volania jadra na cestách zariadení jednotiek.

`LibraryCache` ukladá záznamy a metaúdaje hlavičiek do priečinka `Data` v priečinku, kam je dashboard nainštalovaný: balíky konzoly a spustiteľné súbory z Apps a Games, rovnaké bez ohľadu na to, kto je prihlásený, do `library.bin`, a vlastné balíky každého profilu (jeho uložené hry a motívy) do `Profiles\<offline XUID>.bin`. Balík patrí profilu, keď ho našla enumerácia profilu, bez ohľadu na XUID v jeho zázname. Pri spustení sa najprv zobrazí uložená knižnica, balíky konzoly s balíkmi prihláseného profilu. Potom sa znova zobrazia len typy, ktoré spúšťajú hry a aplikácie, s inštaláciami diskov a motívmi: na konzole stojí každý zobrazený typ viac ako 2 s bez ohľadu na to, koľko má balíkov, plus asi 16 ms na balík, a týchto je len niekoľko stoviek z tisícov. Deväť typov sa zobrazuje naraz, každý vo vlastnom vlákne, keďže výpisy konzoly sa prekrývajú: postupne 25 s, naraz 13 s (`library.types` ladiaceho servera meria oboje). Doplnky, uložené hry, predmety avatara, videá a ostatné zostanú, ako boli uložené; stránka titulu znova zobrazí balíky tohto titulu (doplnok obsahujúci aplikáciu, ako Air Band, si ponechá, čo sa v ňom našlo) a **Obnoviť knižnicu** v nastaveniach zobrazí všetko. Hlavičky sa čítajú len pri balíkoch, ktoré súbory nepoznajú. Keď nie je nikto prihlásený, zobrazia sa len balíky konzoly. Prihlásenie alebo odhlásenie profilu v sprievodcovi (Guide) zmení len časť profilu: načíta sa súbor a enumerácia nového profilu, tituly, ktorých sa týka nový a starý profil, sa znova zostavia (alebo skopírujú, keď sa menia len ich štatistiky hrania a uložené hry) a balíky konzoly zostanú, ako sú. Prihlásenie počas obnovenia pozastaví obnovenie, kým sa profil nezobrazí. `library.profile` ladiaceho servera meria tento krok po krokoch a porovnáva ho s úplným zostavením. Čítanie knižnice, obrázkov a Marketplace sa pozastaví, kým sa používateľ pohybuje (`UiIdle`), a uloženie sa zapíše do nového súboru predtým, ako sa nahradí starý, takže ak sa medzitým spustí hra, nestratí sa.

**Motívy**: používaný motív sa ukladá pre každý profil v `Data\CurrentTheme\<offline XUID>`: jeho tapety a farby vypočítané z prvej, s `theme.txt`, ktorý motív pomenúva (`package:<title>/<file>` alebo `builtin:<n>`). Pri spustení sa načíta len voľba motívu profilu; keď pomenúva uložený motív, tapety a farby pochádzajú odtiaľ, bez pripájania balíka a bez opätovného vzorkovania tapety. Súbory motívov sa nemenia, takže sa porovnáva len názov. Zoznam vstavaných motívov sa číta z DashPacku (na konzole `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) len vtedy, keď ho potrebuje výber motívu. Obrázkový motív vytvorený v Paneli Xbox ukladá svoju tapetu ako surové pixely, nie ako JPEG: ` RGB`, šírka a výška ako slová big-endian, potom bajty červenej, zelenej a modrej po riadkoch; `WallpaperImage` ich na pozadí prevedie na pixely `WriteableBitmap`. Vybraný motív patrí tiež každému profilu, aj stavu bez prihlásenia, v `Data\ThemeChoice\<offline XUID or Nobody>.txt`; bez voľby sa sleduje motív Panela Xbox, čo je pre stav bez prihlásenia vlastný vzhľad Silverdash. Motívy z editora sa ukladajú pre každý profil do `Data\CustomTheme` a uložené pre všetkých do `Data\SavedThemes`.

**Médiá**: hudba a videá sa prehrávajú cez `MediaPlayer` z ADK (FFmpeg, v `adkmedia.dll`, ktorý sa načíta, keď sa prvý raz niečo prehráva), ktorý súbor na jednotke otvára podľa cesty zariadenia a súbor mediálneho servera podľa jeho URL. `LocalMediaServer`, server HTTP priamo na konzole (port 4602, s kľúčom vymysleným pri každom spustení v každej URL), poskytuje obrázky a streamy, ktoré odovzdávajú pluginy. Mediálne servery sa hľadajú vyhľadávaním SSDP a prechádzajú cez ich ContentDirectory; `tests/dlna_server.py` je malý server na vyskúšanie.

**Obrázky** (`Services/MarketplaceArt.cs`): obal, pozadie, banner a dlaždica pochádzajú najprv z [x360db](https://github.com/xenia-manager/x360db), z jeho vlastných kópií na GitHub Pages (`titles/<title ID>/artwork/`; pri hre pre pôvodný Xbox pod jej vydaním Xbox Originals, ako ho má Marketplace), uložené ako `Data\Art\<title ID>\x360db-<file>`, pre to, čo ešte nie je uložené z Marketplace (obrázky uložené odtiaľ zostanú). Obal hry pre pôvodný Xbox, ktorý x360db nemá, pochádza z [xdb](https://github.com/xemu-project/xdb), miniatúra jej obalu 256 × 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, takže 4D530002 je `MS/002`), pod vlastným ID hry, uložená ako `xdb-boxartlg.jpg`; bez nich a pre snímky obrazovky z Xbox Marketplace (`download.xbox.com` a katalóg, cez HTTP). Údaje titulu (jeho názov, popis, žáner, vývojár, vydavateľ a dátum vydania) pochádzajú tiež z `info.json` z x360db, uložené ako `x360db-info.json`, a z katalógu len pre titul, ktorý x360db nemá. HTTPS ide cez `HttpClient` z .NET (`Compat/Https.cs`), s TLS z OpenSSL v `default.xex` a koreňovými certifikátmi Mozilly v `ssl\cert.pem`. Súbor, ktorý zdroj nemá, zanechá značku `.missing`, na ktorú sa znova opýta po 7 dňoch, a zdroj, ktorý sa nedá dosiahnuť, sa nechá na 2 minúty bez zdržiavania toho druhého. `net.https <url>` ladiaceho servera pošle požiadavku rovnakým spôsobom.

**Nastavenia systému** (`Services/ConsoleSettings.cs`): Nastavenia konzoly z Panela Xbox (dash 2.0.17559), čítané a zapisované tak ako on: nastavenia XConfig cez `ExGetXConfigSetting`/`ExSetXConfigSetting` (používateľská kategória 3, kategória Xbox 7), možnosti ovládača videa (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` a systémový radič pre diaľkové ovládanie. Nastavenia siete (`Services/NetworkSettings.cs`, `Native/XNet.cs`) idú cez sieťovú konfiguráciu xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, potom `XnpConfig`; xam ju uchováva zašifrovanú v kategórii XConfig 5) a možnosti bezdrôtového adaptéra (`XNetGetOpt`/`XNetSetOpt`); Štatistiky siete merajú pomocou soketov konzoly, echo UDP na `x1ds.xboxlive.com:3074`, odosielanie na `networktest.xboxlive.com` a sťahovanie HTTP zo `speedtest.xboxlive.com`, ako to robí Panel Xbox. Informácie o systéme (`Services/SystemInfo.cs`) čítajú sériové číslo a ID konzoly cez `XeKeysGetKey`/`XeKeysGetConsoleID`, verzie jadra z jeho exportov a kódy podpory tak, ako ich skladá Panel Xbox, okrem E a P: `XamPackageManagerGetAuthoritativeManifestVersion` konzolu zhodí, keď ho zavolá aplikácia, takže tieto dva sú vynechané. Pri displeji HDMI alebo DVI pridá zoznam rozlíšení režimy, ktoré vráti `VdEnumerateVideoModes`, a keď sa nedajú vypísať, namiesto toho sa zobrazí zoznam HDTV. Rozlíšenie sa zaznamená cez `VdSetDisplayModeOverride` a `VdSetDisplayMode` potom prepne výstup do režimu, ktorý vyplýva z nastavení a tohto prepísania. Jadro prepísanie zabudne, keď sa titul skončí, a režim určí len z nastavení, a tie na HDMI dávajú len režimy 60 Hz; preto sa režim, ktorý nedávajú (576p, 720p alebo 1080p pri 50 Hz, alebo skúšané časovanie), uchováva v `Data\display-mode.txt` a nastaví sa znova pri každom spustení, skôr než sa otvorí displej (`Services/DisplayModes.cs`), a zahodí sa, keď sa zmení kábel. Jeho zoznamy, 83 časových pásiem, 42 miestnych nastavení a zoznamy jazykov, sú v `ConsoleSettingsTables.cs`. Silverdash360 sa potom znova spustí, aby otvoril displej v novej veľkosti, a pri rozlíšení si staré uloží do `Data\display-trial.txt`, aby ho vrátil, ak sa spustenie v novom nepotvrdí do 10 sekúnd. Keď sa znova spustí zo stránky nastavení, vráti sa na túto stránku cez sekciu Nastavenia a Nastavenia systému (`Data\settings-return.txt`), takže B vedie späť rovnakou cestou. Nastavovacie príkazy systémového radiča (0x95 pre Diaľkové ovládanie) sa posielajú bez buffera na odpoveď: `HalSendSMCMessage` čaká na odpoveď s blokovaným jadrom a tieto žiadnu neposielajú. `xconfig.get <category> <setting> <size>` a `xconfig.av` ladiaceho servera ich čítajú. `display.state` vracia režim výstupu, kábel, príznaky videa a režimy, ktoré displej prijíma; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` nastaví ľubovoľný režim, pre ktorý má jadro pri danej frekvencii časovanie, tak ako nastavenia displeja (nastavenie rozlíšenia a časovanie kábla, 0x2B), povie, či ho dávajú samotné nastavenia, začne ho používať a dashboard znova spustí (s `test` sa len opýta); `display.state` zobrazuje platné prepísanie; `display.regs <index> [count]` číta registre radiča displeja; `display.clear` zruší prepísanie aj uložený režim.

**Aktualizácie**: najnovšie vydanie pochádza z API GitHubu cez HTTPS, vo vlákne na pozadí, a jeho `Silverdash360-Xbox360-<version>.zip` sa stiahne do `_release` v priečinku dashboardu, skontroluje podľa veľkosti a SHA-256 vydania a rozbalí tamtiež. Každý súbor sa potom premenovaním dostane na svoje miesto a ten, ktorý nahrádza, sa presunie do `bak` (systém to pri používanom súbore dovoľuje), spolu s knižnicami DLL, ktoré `files.txt` novej verzie neuvádza, keďže runtime konzoly načíta každú DLL v priečinku; pri zlyhaní sa vrátia staré. Dashboard sa potom znova spustí. Testujú to `update.check`, `update.verify` a `update.install` ladiaceho servera.

## Rozšírenie { #extending-it }

- **Iný vzhľad**: implementujte `IDashboardShell` a pridajte ho cez `ShellRegistry.Register` pod nejakým id; nastavenie `Shell` ho vyberie pri ďalšom spustení (keď id nepozná, spustí sa hub). Štýl má svoju domovskú stránku a ľubovoľné vlastné stránky a svoje sekcie pomenúva podľa id pre ladiaci server a `ShellFlows`; zoznamy v `Lists/` kreslí po svojom a spoločné stránky otvára cez `DashboardContext`. Vytvorte `ShellFlows` a oznamujte, kedy sa domovská stránka zobrazí a opustí, aby sa uvítacia obrazovka, skúška displeja a aktualizácie ponúkali tak ako v hube. Štýl sa dá zostaviť aj samostatne, ako plugin: jedno zostavenie v `Shells\` vedľa `default.xex` s `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, ktoré odkazuje na zostavu Silverdash bez toho, aby ju kopírovalo (príkladom je repozitár Silverdash360-Blades). Nastavenia potom ponúknu „Štýl panela“; súbor s názvom `shell-hub` vedľa `default.xex` spustí hub bez ohľadu na toto nastavenie.
- **Nová sekcia hubu**: implementujte `IDashboardModule` (alebo odvoďte od `DashboardModule`) a pridajte ju do `ModuleRegistry`, alebo zavolajte `ModuleRegistry.Register` pred zobrazením hubu. Sekcia poskytuje zobrazenie, hlavičku, poradie a legendu a pomocou `ForwardEdges` odovzdáva hubu ľavý a pravý okraj smerového ovládača.
- **Nové základné nastavenie**: pridajte `BasicSetting` do `BasicSettings.All` so `Since` o jedna vyšším ako najnovšie. Nastavenia ho zobrazia a uvítacia obrazovka sa raz otvorí po aktualizácii, ktorá ho prináša, s jeho označením ako nové.
- **Rozlíšenie ďalších aplikácií od hier**: pridajte `ITitleClassifier` do `Library.Classifiers`. Klasifikátory sa pýtajú v poradí a vyhráva prvá odpoveď.
- **Ďalší zdroj obsahu**: implementujte `IContentSource`, napríklad na zobrazenie balíkov zo sieťového zdieľania, a odovzdajte ho do `Library`.
- **Nové zobrazenie titulov**: `TileGrid` z ADK prijme ľubovoľnú `ITileTemplate`. Jeho `RowTemplate` vytvára riadky z popisu `RowData` a tunajšia `CoverTileTemplate` vytvára obaly.
