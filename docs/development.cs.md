# Vývoj { #development }

Silverdash360 je napsaný v C# a XAML na .NET 10 a Avalonii a pro Xbox 360 se sestavuje pomocí [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Sestavení { #building }

Potřebujete Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) a Xbox360ADK ve složce s názvem `Xbox360ADK` vedle tohoto repozitáře, nebo kdekoli jinde, když jeho složku uvádí proměnná prostředí `ADK360`. Zip z [vydání](https://github.com/Digiex/Xbox360ADK/releases) ADK už obsahuje sestavený runtime konzole; pro klon jeho repozitáře je potřeba ho [sestavit ze zdrojového kódu](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Kompilace předem potřebuje také [xenia-edge](https://github.com/has207/xenia-edge), jehož umístění ADK jednou zadáte z jeho složky v PowerShellu:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Potom ze stejné složky:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Balíček je v `src\Silverdash360\bin\Release\xbox\`: je v něm vše, na čem Silverdash360 běží, takže složku zkopírujte do konzole a spusťte její `default.xex`.

- `-Aot` zkompiluje kód předem do nativních obrazů, souborů `.ni.dll`. Kompilátor je vlastní kompilátor konzole, takže běží v xenii, nebo s `-CompileOn Devkit` na vývojářské konzoli. `aot-assemblies.txt` uvádí sestavení, která kompiluje, a `app.aotprofile` metody. Viz stránka [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) v dokumentaci ADK.
- Bez něj je sestavení rychlejší a nepotřebuje xenii, ale konzole kompiluje kód za běhu: Silverdash360 se tak spouštěl 18 sekund, oproti asi 5.
- Ladicí server je vypnutý, dokud ho Nastavení > **Ladicí server** nezapne. Soubor s názvem `debug-server` vedle `default.xex` ho pro testování zapne při každém spuštění, dokud tam je. Server nemá heslo, takže tento soubor do sestavení pro ostatní nedávejte.

Verze pro PC je samostatný projekt: viz [Na PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) obsahuje poznámky o tom, jak verze pro konzoli vznikla a co se měřilo, a [PLUGINS.md](../PLUGINS.md) je o vytváření pluginů a stylů panelu.

## Vydávání { #releasing }

1. Testy projdou na konzoli, i na běžné, nejen vývojářské (`tests/run_tests.py`), se sestavením, které se bude vydávat.
2. `docs` a obrázky v ní popisují, co nová verze dělá, a `Silverdash360Version` v souboru projektu je nová verze. Udělejte commit.
3. `AutoUpdate.zip` je z větve `silverlight-autoupdate` (její `AUTOUPDATE.md`), poslední verze pro Silverlight, která převede konzole s verzí 0.5.0 nebo starší na tuto; v každém vydání je stejný.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` sestaví zipy do `dist` a zkontroluje je: vše je commitnuté, verze je vyšší než u posledního vydání, balíček je z tohoto commitu, jsou v něm jeho nativní obrazy a licence a nic v něm nezůstalo po testování. `-Trial` změní nálezy ve varování, pro zipy, které zůstanou na vašem PC. `.\tools\Release-Windows.ps1` sestaví zip pro PC, `Silverdash360-Windows-<version>.zip` (64bitové Windows, s vlastním .NET a s `files.txt`, který uvádí každý soubor), se stejnými kontrolami; aktualizace verze pro PC přijímá jen tento.
5. Vyplňte `dist\release-notes.md`. Obrazovka aktualizace ve verzi 0.5.0 ukazuje prvních 12 řádků jako prostý text, takže na začátek patří, jak aktualizace probíhá.
6. Spusťte test aktualizace, kterým musí projít každé vydání: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Pro zip pro Xbox 360 a zip pro Windows v `dist` nechá poslední vydání, aby se samo aktualizovalo na novou verzi, a novou verzi, aby se sama aktualizovala na pozdější (stejný commit sestavený znovu jako 999.0.0), pokaždé vlastní aktualizací ze serveru na PC, který odpovídá stejně jako GitHub. Zip pro Windows se zkouší na PC, bez okna; zip pro Xbox 360 na konzoli se spuštěným dashboardem a zapnutým ladicím serverem, ve vlastní složce testu (`-Folder`). Co prošlo, se zapíše do `dist\Silverdash360-<version>-update-test.json` spolu s SHA-256 každého zipu, takže znovu sestavený zip potřebuje test znovu. Podrobnosti jsou v `tests/README.md`.
7. Označte commit značkou `v<version>`, pushněte ji a zveřejněte pomocí `.\tools\Publish-Release.ps1`: předběžné vydání se čtyřmi zipy a jejich soubory `.sha256`. Nezveřejní nic, pokud oba zipy v podobě, v jaké teď jsou, neprošly testem aktualizace (`-Check` jen kontroluje). Zkontrolujte, že `AutoUpdate.zip` je podle názvu první: 0.5.0 vezme první zip, který tam je.
8. Vyzkoušejte ho z vlastních souborů GitHubu, než bude nabídnuto každému dashboardu: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` na konzoli (`update.url` ve verzi 0.5.2, viz `AUTOUPDATE.md`). Potom z něj udělejte nejnovější vydání: `gh release edit v<version> --prerelease=false --latest`. Uschovejte `Silverdash360-<version>-build.txt`: obsahuje commity a runtime, ze kterých bylo vydání sestaveno.

## Dokumentace { #the-documentation }

Tento web je složka `docs`, sestavená pomocí [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Push do `master`, který ji mění, ji zveřejní na GitHub Pages (`.github/workflows/docs.yml`). Náhled:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Ladicí server a testy { #debug-server-and-tests }

Když je ladicí server zapnutý (jakmile ho Nastavení > **Ladicí server** zapne, nebo od spuštění se souborem `debug-server` vedle `default.xex`), přijímá příkazy na portu TCP 4601, každý na jednom řádku, a odpovídá řádkem JSON: co obsahuje knihovna, přímo volané funkce konzole, paměť, protokol, co je na obrazovce, stisky tlačítek, snímkové frekvence a benchmarky vlastní práce dashboardu. Nastavení ukazuje jeho adresu. Nastavení se ukládá, takže sestavení nasazené přes takové, které ho má zapnuté, se spustí se zapnutým; nemá heslo, takže dokud je zapnutý, může dashboard ovládat kdokoli v síti.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

První spustí testy API, funkční a výkonnostní testy proti konzoli a může porovnat výkon s dřívějším během; druhý je shell pro psaní příkazů. Příkazy, protokol a přidávání testů popisuje [tests/README.md](../tests/README.md).

Nahrání nového sestavení do konzole a jeho spuštění, přes vlastní server FTP dashboardu a ladicí server:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Zjistí, odkud dashboard běží (jinak `/Hdd1/Apps/Silverdash360`), nahraje jen změněné soubory, spustí nové sestavení přes přípravnou složku, aby se nepřepsal žádný běžící soubor, zkontroluje, že naběhlo, a spustí testy zadané za `--`. Viz [Deploying a build](../tests/README.md#deploying-a-build).

## Spuštění v xenia-edge { #running-in-xenia-edge }

S hotovým sestavením, ze složky ADK:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Průběžně vypisuje protokol dashboardu a po zadaném počtu sekund xenii zastaví. Dashboard čte své balíčky funkcemi konzole, které starší verze xenia-edge nemají, takže použijte aktuální. Nastavení systému tam nemůže číst nastavení konzole.

xenia dává spouštěnému titulu vlastní jednotku, takže dashboard nepozná, odkud běží, a pevný disk xenie má jen svou složku `Content`. Aby si ukládal nastavení, knihovnu a grafiku, zkopírujte balíček do `Content\Silverdash360` ve složce obsahu xenie a spusťte ho odtud: dashboard se najde jako `/Hdd1/Content/Silverdash360` a ukládá svá data do `Data` vedle sebe. Chcete-li začít jako při nové instalaci, `Data` smažte.

### Snímky obrazovky pro dokumentaci { #screenshots-for-the-docs }

`tools/docs_screenshots.py` pořizuje snímky obrazovky pro dokumentaci ze spuštěného dashboardu se zapnutým ladicím serverem, na konzoli nebo v xenii, jeden jazyk po druhém. `--test-library` pro ně naplní police tituly testovací knihovny:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Anglické jsou `docs/images/<name>.webp`, ostatní `<name>.<language>.webp`, které zobrazují stránky dokumentace v daném jazyce ([Překlad dokumentace](translating.md#translating-the-docs)).

### Testovací knihovna { #the-test-library }

Abyste mohli vyzkoušet rozhraní s knihovnou libovolné velikosti tam, kde je nainstalováno málo, například v xenii, je tu testovací knihovna: vymyšlené balíčky pro skutečné tituly, zobrazené spolu s vlastními balíčky konzole. Police, filtry, hledání, úložiště a stránky titulů s nimi zacházejí jako se skutečnými balíčky a jejich obaly a údaje pocházejí z x360db a xdb podle ID titulu, stejně jako u každého titulu. Nic z nich není na jednotce, takže spuštění jednoho z nich jen oznámí, že je v testovací knihovně, a neukládají se do mezipaměti knihovny.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Potřebuje `tests/library/TestLibrary.tsv` zkopírovaný vedle `default.xex`, protože balíčky ho neobsahují. `library.test` ladicího serveru přijímá, kolik titulů každého druhu: hry pro Xbox 360, Arcade, Indie a XNA, hry pro původní Xbox a aplikace, tady až 50 od každého, nebo `all` pro všechny, asi 7 000, nebo `off`. `library.test` hned znovu načte knihovnu. V xenii se držte zhruba 300 od každého druhu: s více se xenia při načítání knihovny zastaví s „Overflowed stackpoints“, což konzole nedělá (ukáže 1 000 od každého druhu, asi 3 800 titulů, vedle svých vlastních). Prvních 12 her má každá doplněk, aktualizaci titulu a uloženou hru, pro obsah stránky titulu. Jsou na vlastním úložném zařízení, **Testovací knihovna** ve volbách polic.

Tituly jsou `tests/library/TestLibrary.tsv`, který vytváří `tools/test_library.py`: hry pro Xbox 360 z `games.json` z x360db, hry pro původní Xbox z xdb a aplikace z rozbaleného výpisu aplikací (`--apps <folder>`, složka každé aplikace s jejím `default.xex`, čtená pomocí xextool). Spusťte ho znovu, abyste tituly aktualizovali.

Chcete-li při spuštění přihlásit profil, spusťte xenii s `--logged_profile_slot_0_xuid=<offline XUID>`; xenia si zadané příznaky ukládá do své konfigurace, takže tento řádek tam smažte, chcete-li zase začínat bez přihlášení. Přihlášení a odhlášení za běhu dashboardu je v nabídce Profile xenie.

Pro ladicí server a server FTP spusťte xenii s `--systemlink_transport=off`, pokud tuto volbu má: jinak sokety dashboardu přenáší emulace System Link xenie a na PC nic nenaslouchá. xenia přesune port 21 na 10021 a pevný disk tam má jen svou složku `Content`.

## Jak to funguje { #how-it-works }

Vše je v C#. Vlastní funkce konzole se volají přes `DllImport` podle ordinálu, se strukturami předávanými jako připnuté buffery big-endian: `NativeBuffer` a `BigEndian`, v `Common/`. To, co má konzole společné pro každou aplikaci, tedy obrazovka, ovladače, průvodce, mřížky dlaždic, klávesnice na obrazovce a přehrávač médií, je z Xbox360ADK.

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

Knihovna se čte stejně, jako ji čte dashboard konzole:

1. **Obsah**: `XamContentAggregateCreateEnumerator` přes všechny tituly, pro společný obsah a pro přihlášený profil, vracející záznamy `XCONTENT_DATA_INTERNAL` o velikosti 0x200 bajtů: všech typů při prvním spuštění nebo úplném obnovení, jinak typů, které spouštějí hry a aplikace (viz níže).
2. **Metadata**: `XamContentGetMetaDataInternal` pro každý balíček, pro názvy, popis, vydavatele, verzi, velikost a miniatury.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pro kartu hráče, `XamUserCreateTitlesPlayedEnumerator` a `XamUserCreateAchievementEnumerator` a `XamReadTile` pro dlaždice her a obrázky hráčů.
4. **Spouštění**: `XamContentLaunchImageInternalEx` se záznamem balíčku, po kontrole, že není částečně stažený ani poškozený. Spustitelný soubor ze složky Apps nebo Games se spouští přes `XamLoaderLaunchTitleEx` s příznaky 0 a se svou složkou jako jednotkou D:.
5. **FTP**: blokující sokety `Socket` z .NET (`Services/NetSockets.cs`, přes sokety xsdk na Winsocku konzole) ve vlastních vláknech, kde každé čekání je `Poll` dlouhý nejvýše 250 ms, aby ho zavření soketu ukončilo, a souborová volání jádra na cestách zařízení jednotek.

`LibraryCache` ukládá záznamy a metadata hlaviček do složky `Data` ve složce, kde je dashboard nainstalovaný: balíčky konzole a spustitelné soubory z Apps a Games, stejné bez ohledu na to, kdo je přihlášený, do `library.bin` a vlastní balíčky každého profilu (jeho uložené hry a motivy) do `Profiles\<offline XUID>.bin`. Balíček patří profilu, když ho našel výčet profilu, ať jeho záznam uvádí jakýkoli XUID. Při spuštění se nejdřív ukáže uložená knihovna, balíčky konzole s balíčky přihlášeného profilu. Pak se znovu vypíšou jen typy, které spouštějí hry a aplikace, s instalacemi disků a motivy: na konzoli stojí každý vypsaný typ přes 2 s, ať má balíčků jakkoli málo, plus asi 16 ms na balíček, a těchto je několik set z tisíců. Devět typů se vypisuje najednou, každý ve vlastním vlákně, protože se výpisy konzole překrývají: 25 s jeden po druhém, 13 s najednou (`library.types` ladicího serveru měří obojí). Doplňky, uložené hry, předměty avatara, videa a ostatní zůstávají tak, jak byly uloženy; stránka titulu znovu vypíše balíčky tohoto titulu (doplněk obsahující aplikaci, jako je Air Band, si ponechá, co se v něm našlo) a **Obnovit knihovnu** v nastavení vypíše vše. Hlavičky se čtou jen u balíčků, které soubory neznají. Když není nikdo přihlášený, zobrazí se jen balíčky konzole. Přihlášení nebo odhlášení profilu z průvodce změní jen část profilu: přečte se soubor a výčet nového profilu, tituly, kterých se dotýká nový i starý profil, se sestaví znovu (nebo zkopírují, když se mění jen jejich statistiky hraní a uložené hry), a balíčky konzole zůstanou, jak jsou. Přihlášení během obnovování obnovování pozastaví, dokud se profil nezobrazí. `library.profile` ladicího serveru měří tento krok po krocích a porovnává ho s úplným sestavením. Čtení knihovny, grafiky a Marketplace se pozastaví, když se uživatel pohybuje (`UiIdle`), a uložení se zapíše do nového souboru dřív, než se nahradí starý, takže spuštění hry uprostřed ho neztratí.

**Motivy**: používaný motiv se ukládá pro každý profil do `Data\CurrentTheme\<offline XUID>`: jeho tapety a barvy odvozené z první z nich, s `theme.txt`, který motiv pojmenovává (`package:<title>/<file>` nebo `builtin:<n>`). Spuštění přečte jen volbu motivu profilu; když pojmenovává uložený motiv, tapety a barvy pocházejí odtud, bez připojení balíčku nebo opětovného vzorkování tapety. Soubory motivů se nemění, takže se porovnává jen název. Seznam vestavěných motivů se čte z DashPacku (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` na konzoli) jen tehdy, když ho výběr motivu potřebuje. Obrázkový motiv vytvořený v Panelu Xbox uchovává tapetu jako surové pixely, ne jako JPEG: ` RGB`, šířka a výška jako slova big-endian, pak bajty červené, zelené a modré po řádcích; `WallpaperImage` je na pozadí převede na pixely `WriteableBitmap`. Vybraný motiv patří také každému profilu i stavu bez přihlášení, v `Data\ThemeChoice\<offline XUID or Nobody>.txt`; bez výběru se sleduje motiv Panelu Xbox, což je pro stav bez přihlášení vlastní vzhled Silverdash. Motivy z editoru se ukládají pro každý profil do `Data\CustomTheme` a, uložené pro všechny, do `Data\SavedThemes`.

**Média**: hudba a videa se přehrávají přes `MediaPlayer` z ADK (FFmpeg, v `adkmedia.dll`, který se načte, když se poprvé něco přehrává), který soubor na jednotce otevírá podle cesty zařízení a soubor mediálního serveru podle jeho URL. `LocalMediaServer`, server HTTP přímo na konzoli (port 4602, s klíčem vymyšleným při každém spuštění v každé URL), poskytuje obrázky a streamy, které předávají pluginy. Mediální servery se hledají vyhledáváním SSDP a procházejí přes jejich ContentDirectory; `tests/dlna_server.py` je malý server na vyzkoušení.

**Grafika** (`Services/MarketplaceArt.cs`): obal, pozadí, banner a dlaždice pocházejí nejdřív z [x360db](https://github.com/xenia-manager/x360db), z jeho vlastních kopií na GitHub Pages (`titles/<title ID>/artwork/`; u hry pro původní Xbox pod jejím vydáním Xbox Originals, jak ho má Marketplace), uložené jako `Data\Art\<title ID>\x360db-<file>`, pro to, co už není uložené z Marketplace (grafika uložená odtud zůstává). Obal hry pro původní Xbox, který x360db nemá, pochází z [xdb](https://github.com/xemu-project/xdb), miniatura jejího obalu 256 × 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, takže 4D530002 je `MS/002`), pod vlastním ID hry, uložená jako `xdb-boxartlg.jpg`; bez nich, a pro snímky obrazovky, z Xbox Marketplace (`download.xbox.com` a katalog, přes HTTP). Údaje titulu (název, popis, žánr, vývojář, vydavatel a datum vydání) pocházejí také z `info.json` z x360db, uložené jako `x360db-info.json`, a z katalogu jen u titulu, který x360db nemá. HTTPS jde přes `HttpClient` z .NET (`Compat/Https.cs`), s TLS z OpenSSL v `default.xex` a kořenovými certifikáty Mozilly v `ssl\cert.pem`. Soubor, který zdroj nemá, zanechá značku `.missing`, na kterou se znovu ptá po 7 dnech, a zdroj, který není dosažitelný, se na 2 minuty vynechá, aniž by zdržoval ten druhý. `net.https <url>` ladicího serveru provede požadavek stejným způsobem.

**Nastavení systému** (`Services/ConsoleSettings.cs`): Nastavení konzole z Panelu Xbox (dash 2.0.17559), čtená a zapisovaná stejně jako v něm: nastavení XConfig přes `ExGetXConfigSetting`/`ExSetXConfigSetting` (uživatelská kategorie 3, kategorie Xbox 7), volby ovladače videa (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` a systémový řadič pro dálkové ovládání. Nastavení sítě (`Services/NetworkSettings.cs`, `Native/XNet.cs`) jde přes síťovou konfiguraci xamu (`XnpLoadConfigParams`/`XnpSaveConfigParams`, pak `XnpConfig`; xam ji uchovává šifrovanou v kategorii XConfig 5) a volby bezdrátového adaptéru (`XNetGetOpt`/`XNetSetOpt`); Statistiky sítě měří sokety konzole, ozvěnou UDP na `x1ds.xboxlive.com:3074`, odesláním na `networktest.xboxlive.com` a stažením přes HTTP z `speedtest.xboxlive.com`, stejně jako Panel Xbox. Informace o systému (`Services/SystemInfo.cs`) čtou sériové číslo a ID konzole přes `XeKeysGetKey`/`XeKeysGetConsoleID`, verze jádra z jeho exportů a kódy podpory tak, jak je sestavuje Panel Xbox, kromě E a P: `XamPackageManagerGetAuthoritativeManifestVersion` shodí konzoli, když ho aplikace zavolá, takže tyto dva jsou vynechané. U displeje HDMI nebo DVI přidá seznam rozlišení režimy, které dává `VdEnumerateVideoModes`, a když je nelze vypsat, zobrazí se místo toho seznam HDTV. Rozlišení se zaznamená přes `VdSetDisplayModeOverride` a `VdSetDisplayMode` pak přepne výstup do režimu, který vyplývá z nastavení a tohoto přepsání. Jádro přepsání zapomene, když titul skončí, a režim určí jen z nastavení, a ta na HDMI dávají jen režimy 60 Hz; proto se režim, který nedávají (576p, 720p nebo 1080p při 50 Hz, nebo zkoušené časování), uchovává v `Data\display-mode.txt` a nastaví se znovu při každém spuštění, než se otevře displej (`Services/DisplayModes.cs`), a zahodí se, když se změní kabel. Jeho seznamy, 83 časových pásem, 42 místních nastavení a seznamy jazyků, jsou v `ConsoleSettingsTables.cs`. Silverdash360 se pak znovu spustí, aby otevřel displej v nové velikosti, a u rozlišení si uchová původní v `Data\display-trial.txt`, aby ho vrátil, pokud spuštění v novém není do 10 sekund potvrzeno. Když se znovu spustí ze stránky nastavení, vrátí se na tu stránku přes sekci Nastavení a Nastavení systému (`Data\settings-return.txt`), takže B vede zpět stejnou cestou. Příkazy nastavení systémového řadiče (0x95 pro Dálkové ovládání) se posílají bez bufferu pro odpověď: `HalSendSMCMessage` čeká na odpověď s drženým jádrem a ony žádnou neposílají. `xconfig.get <category> <setting> <size>` a `xconfig.av` ladicího serveru je čtou. `display.state` vrací režim výstupu, kabel, příznaky videa a režimy, které displej podporuje; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` nastaví jakýkoli režim, pro který má jádro při dané frekvenci časování, stejně jako nastavení displeje (nastavení rozlišení a časování kabelu, 0x2B), řekne, jestli ho dávají samotná nastavení, začne ho používat a dashboard znovu spustí (s `test` se jen zeptá); `display.state` ukazuje platné přepsání; `display.regs <index> [count]` čte registry řadiče displeje; `display.clear` zruší přepsání i uložený režim.

**Aktualizace**: nejnovější vydání pochází z API GitHubu přes HTTPS, na vlákně na pozadí, a jeho `Silverdash360-Xbox360-<version>.zip` se stáhne do `_release` ve složce dashboardu, zkontroluje podle velikosti a SHA-256 vydání a rozbalí tamtéž. Každý soubor se pak přejmenováním dostane na své místo a ten, který nahrazuje, se přesune do `bak` (systém to u používaného souboru dovolí), spolu s knihovnami DLL, které `files.txt` nové verze neuvádí, protože runtime konzole načítá každou DLL ve složce; selhání vrátí staré. Dashboard se pak znovu spustí. `update.check`, `update.verify` a `update.install` ladicího serveru to testují.

## Rozšíření { #extending-it }

- **Jiný vzhled**: implementujte `IDashboardShell` a přidejte ho přes `ShellRegistry.Register` pod nějakým id; nastavení `Shell` ho vybere při příštím spuštění (když id nezná, spustí se hub). Styl má svou domovskou stránku a libovolné vlastní stránky a své sekce pojmenovává podle id pro ladicí server a `ShellFlows`; seznamy v `Lists/` kreslí po svém a společné stránky otevírá přes `DashboardContext`. Vytvořte `ShellFlows` a oznamujte, kdy se domovská stránka zobrazí a opustí, aby se uvítací obrazovka, zkouška displeje a aktualizace nabízely stejně jako v hubu. Styl lze také sestavit zvlášť, jako plugin: jedno sestavení v `Shells\` vedle `default.xex` s `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, které odkazuje na sestavení Silverdash, aniž by ho kopírovalo (příkladem je repozitář Silverdash360-Blades). Nastavení pak nabídne „Styl panelu“; soubor s názvem `shell-hub` vedle `default.xex` spustí hub, ať nastavení říká cokoli.
- **Nová sekce hubu**: implementujte `IDashboardModule` (nebo odvoďte od `DashboardModule`) a přidejte ji do `ModuleRegistry`, nebo zavolejte `ModuleRegistry.Register` před zobrazením hubu. Sekce poskytuje zobrazení, záhlaví, pořadí a legendu a levý a pravý okraj směrového ovladače předává hubu přes `ForwardEdges`.
- **Nové základní nastavení**: přidejte `BasicSetting` do `BasicSettings.All` se `Since` o jedna vyšším než nejnovější. Nastavení ho zobrazí a uvítací obrazovka se jednou otevře po aktualizaci, která ho přinese, s ním označeným jako nové.
- **Rozlišení dalších aplikací od her**: přidejte `ITitleClassifier` do `Library.Classifiers`. Klasifikátory se ptají v pořadí a vyhrává první odpověď.
- **Další zdroj obsahu**: implementujte `IContentSource`, například pro výpis balíčků ze síťové sdílené složky, a předejte ho `Library`.
- **Nové zobrazení titulů**: `TileGrid` z ADK přijímá jakýkoli `ITileTemplate`. Jeho `RowTemplate` vytváří řádky z popisu `RowData` a zdejší `CoverTileTemplate` vytváří obaly.
