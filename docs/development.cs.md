# Vývoj { #development }

Silverdash360 je napsaný v C# a XAML pro platformu Silverlight Xboxu 360 a sestavuje se pomocí SDK [Silverlight360](https://github.com/Digiex/Silverlight360).

## Sestavení { #building }

Potřebujete to, co potřebuje Silverlight360 (viz jeho [průvodce začátkem](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), včetně profilu runtimu (viz [Runtime](#the-runtime)). Nejdřív, jednou po naklonování, v PowerShellu:

```powershell
.\tools\Configure.ps1
```

Najde Silverlight360: `-Sdk <folder>`, proměnnou prostředí `SILVERLIGHT360`, poslední konfiguraci nebo klon `Silverlight360` vedle tohoto repozitáře; když nenajde žádný, nabídne, že ho tam naklonuje (`-CloneSdk` bez ptaní). Pak spustí vlastní `tools\Configure.ps1` ze Silverlight360, který zkontroluje MSBuild, Silverlight 3 SDK a profil runtimu, získá XboxNGen a najde xenia-edge (nebo nabídne jeho stažení); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` a `-NonInteractive` se předají jemu. Potom stáhne vydání [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), které balíček potřebuje pro HTTPS, zkontroluje ho podle jeho SHA-256 a rozbalí do `lib\Silverlight360.Https` (git ho ignoruje). Nakonec zkontroluje, co potřebují ostatní nástroje tohoto repozitáře, vše nepovinné, protože sestavení nic z toho nepotřebuje: Python 3.7 nebo novější pro `tools\deploy.py`, `tools\screenshot.py` a testy, GitHub CLI pro `tools\Release.ps1` a MkDocs pro dokumentaci. Co našel, zapíše do `config.json` (git ho ignoruje), takže ostatní nástroje nepotřebují `-Sdk`; `.\tools\Configure.ps1 -Show` ho vypíše. Spusťte ho znovu po instalaci něčeho, co hlásí jako chybějící, nebo pro aktualizaci XboxNGen.

Potom:

```powershell
.\tools\Build.ps1 -Debug
```

Každé sestavení je jedno ze dvou:

- `-Debug` se spouští se zapnutým ladicím serverem (viz níže) a skončí v `src\Silverdash360\bin\Debug\xbox\`. Používají ho `tools\deploy.py`, `tools\Run.ps1` a testy.
- `-Release` se spouští s vypnutým ladicím serverem, dokud ho Nastavení > **Ladicí server** nezapne, a skončí v `src\Silverdash360\bin\Release\xbox\`. Sestavení pro ostatní jsou tato. `tools\Run.ps1 -Release` ho spustí.

Obě zkompilují `Silverdash360.dll` do nativního obrazu `Silverdash360.ni.dll` pomocí [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (stejně jako ve výchozím stavu `Build-XboxApp.ps1` ze SDK; viz jeho stránka [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), takže kód dashboardu běží zkompilovaný místo přes interpret IL runtimu: na konzoli běží jeho benchmarky desítkykrát až stovkykrát rychleji. To asi minutu spouští [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b nebo novější), ten, který nastavil `tools\Configure.ps1`, a nejde to, dokud běží jiný xenia-edge. `-NoNGen` sestaví bez obrazu, rychleji; takový balíček běží interpretovaně. Obraz není podepsaný, což konzole, na kterých Silverdash360 běží, dovolují.

Obraz je vázaný na přesně ten `Silverdash360.dll`, ze kterého vznikl: obraz ponechaný vedle novějšího `Silverdash360.dll` zastaví runtime hned při spuštění. Sestavení má vždy odpovídající obraz, nebo žádný, a `tools\deploy.py`, `tools\Run.ps1 -Install` i aktualizace v aplikaci přejmenují nebo smažou nainstalovaný obraz, když to, co nahrávají, žádný nemá. Nastavení ukazuje **XboxNGen**, dokud je obraz načtený, jak žádá licence XboxNGen.

`-AppOnly` zapíše jen vlastní soubory Silverdash360, bez runtimu, ale s nativním obrazem, do `bin\<Debug|Release>\app\`. Obraz se nejdřív vytvoří v celém balíčku, který zůstane v `bin\<Debug|Release>\xbox\`, a hodí se jen k runtimu vytvořenému ze stejné dárcovské aplikace jako profil SDK (z Plexu, stejně jako ten v základním balíčku); `-NoNGen` ho vynechá. `-Sdk` vybere jiné SDK, než které našel `Configure.ps1`, stejně jako proměnná prostředí `SILVERLIGHT360`.

Balíček běží jako titul, ze kterého pochází profil runtimu SDK (ve výchozím stavu Plex), takže se spouští jako tato aplikace. Ladicí server naslouchá na portu 4601 bez hesla, a proto ho sestavení Release nechávají vypnutý: jeho zapnutí umožní komukoli v síti ovládat dashboard.

## Runtime { #the-runtime }

Silverdash360 běží na platformě Silverlight, se kterou byly dodávány vlastní aplikace konzole: na runtimu (`default.xex`, `xcoreclr.dll`, `agcore.dll` a další) a jeho sestaveních frameworku. Patří Microsoftu a dárcovské aplikaci, takže vydání na GitHubu obsahují jen vlastní soubory Silverdash360 a uživatelé dostanou runtime se základním balíčkem z [vlákna na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (viz [Instalace](install.md)). Chcete-li sestavit Silverdash360 nebo vytvořit základní balíček, vytvořte si runtime sami z rozbalené aplikace Plex pro Xbox 360, verze 0.0.0.7; [průvodce začátkem Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) říká, kde ji získat a jak ji rozbalit. V PowerShellu ve složce Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Runtime je složka `runtime\plex-2015\package`, kterou vytvoří, jednou pro všechny verze Silverdash360. Sestavení spojí ji a soubory Silverdash360 dohromady; totéž udělá zkopírování souborů zipu vydání přes kopii této složky. `default.xex` balíčku je ten z platformy, upravený tak, aby neobsahoval titul dárcovské aplikace, takže se spustí jen na konzoli, na které běží homebrew.

## Vydání { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` vytvoří sestavení Release vlastních souborů Silverdash360 (`Build.ps1 -Release -AppOnly`, těch, které uvádí `XboxAppOnly` ze SDK), zabalí je do zipu s `INSTALL.txt` a zveřejní zip ve vydáních na GitHubu s commity od posledního vydání jako poznámkami. Zip neobsahuje `default.xex`, runtime ani sestavení frameworku, ani jejich obrazy: ty patří Microsoftu a dárcovské aplikaci a skript se zastaví, pokud tam některý je, takže ten, kdo ho instaluje, ho nakopíruje přes základní balíček nebo vlastní profil runtimu.

Zip vždy obsahuje i nativní obraz svého `Silverdash360.dll`, který sestavení vytvoří v celém balíčku Release, a `NativeImage.txt`, runtime, vůči kterému byl obraz vytvořen: každý z nativních obrazů runtimu a `xcoreclr.dll`, s jeho velikostí. Runtime základního balíčku je právě ten (z Plexu). Aktualizace v aplikaci nainstaluje obraz jen tehdy, když soubory ve složce dashboardu odpovídají záznamu; jinak obraz vynechá a dashboard běží interpretovaně. `INSTALL.txt` říká, že ho přes jiný runtime máte vynechat ručně.

Každé vydání má vyšší verzi než předchozí, se značkou `v<version>`. Je to `Silverdash360Version` v `Silverdash360.csproj`, když je vyšší než verze posledního vydání, takže vedlejší nebo hlavní verzi lze nastavit ručně; jinak skript zvýší číslo opravy posledního vydání (nebo část, kterou určí `-Bump Minor` nebo `-Bump Major`). Nová verze se zapíše commitem do souboru projektu a ten commit se pushne, takže se vydání sestaví a označí z něj; vše před ním už musí být commitnuté a pushnuté. Název vydání obsahuje číslo sestavení, které ukazuje nastavení. Skript potřebuje přihlášené GitHub CLI (`gh`). `-DryRun` ukáže verzi, sestaví zip a ukáže poznámky, bez commitu, pushe nebo zveřejnění. `-Highlight 'Huge performance improvements'` vloží řádky na začátek poznámek, nad commity; obrazovka aktualizace ukazuje první řádky poznámek. `-NotesFile <file>` použije místo commitů soubor Markdown s poznámkami napsanými pro uživatele dashboardu; obrazovka aktualizace ukazuje jeho prvních 12 řádků jako prostý text, takže to nejdůležitější dejte na začátek, každé na jeden řádek.

`.\tools\Release.ps1 -Console` vytvoří základní balíček, který nabízí [vlákno na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), a nic nevydává: celý balíček Release, včetně runtimu, ve složce `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) ke zkopírování do konzole. Obsahuje soubory dárcovské aplikace a Microsoftu, takže se zveřejňuje na Digiex, a ne na GitHubu. Vedle složky obsahuje `install_updates.cmd` a `install_updates.command` (`tools\package`), které stáhnou nejnovější vydání z GitHubu a vloží jeho soubory do složky stejně jako vlastní aktualizace dashboardu: zkontrolované podle SHA-256 z GitHubu, bez `INSTALL.txt` a bez nativních obrazů přes jiný runtime, než uvádí `NativeImage.txt`.

## Dokumentace { #the-documentation }

Tento web je složka `docs`, sestavená pomocí [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Push do `master`, který ji mění, ji zveřejní na GitHub Pages (`.github/workflows/docs.yml`). Náhled:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Ladicí server a testy { #debug-server-and-tests }

Když je ladicí server zapnutý (v sestavení Debug od spuštění; v sestavení Release, jakmile ho Nastavení > **Ladicí server** zapne), přijímá příkazy na portu TCP 4601, každý na jednom řádku, a odpovídá řádkem JSON: co obsahuje knihovna, přímo volané funkce konzole, paměť, protokol, co je na obrazovce, stisky tlačítek, snímkové frekvence a benchmarky vlastní práce dashboardu. Nastavení ukazuje jeho adresu. Nastavení se ukládá, takže sestavení nasazené přes takové, které ho má zapnuté, se spustí se zapnutým; nemá heslo, takže dokud je zapnutý, může dashboard ovládat kdokoli v síti.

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

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` dá xenii vlastní složku obsahu, takže dashboard lze vyzkoušet na známé sadě balíčků, aniž by se sahalo na obsah xenie (viz [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Dashboard potřebuje níže uvedené funkce XAM, které xenia-edge zatím nemá; jsou ve větvi `pr-dashboard-content`, která má být navržena do xenia-edge.

| Funkce | K čemu ji dashboard používá |
|---|---|
| `XamContentAggregateCreateEnumerator` | Všechny balíčky všech titulů, jak je zobrazuje dashboard konzole |
| `XamContentGetMetaDataInternal` | Názvy, popis a grafika z hlavičky balíčku |
| `XamContentLaunchImageInternalEx` | Spuštění balíčku |

Pevný disk xenie má jen svou složku `Content`, takže sestavení spuštěné z `bin\Debug\xbox` nemůže ukládat svou knihovnu, grafiku ani protokoly. Aby je ukládalo, nainstalujte ho do složky obsahu: `-Install` zkopíruje sestavení do `<ContentRoot>\Silverdash360` a spustí ho odtud, kde se dashboard najde jako `/Hdd1/Content/Silverdash360` a ukládá svá data do `Data` vedle sebe. `-Fresh` nejdřív smaže tuto `Data`, jako při nové instalaci.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Snímky obrazovky pro dokumentaci { #screenshots-for-the-docs }

`tools/docs_screenshots.py` pořizuje snímky obrazovky pro dokumentaci ze spuštěného dashboardu; `tools/Screenshots.ps1` to dělá v xenii, jeden jazyk po druhém, jako konzole nastavená na daný jazyk a zemi, kde se jím mluví, s tituly testovací knihovny:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Anglické jsou `docs/images/<name>.webp`, ostatní `<name>.<language>.webp`, které zobrazují stránky dokumentace v daném jazyce ([Překlad dokumentace](translating.md#translating-the-docs)).

### Testovací knihovna { #the-test-library }

Abyste mohli vyzkoušet rozhraní s knihovnou libovolné velikosti tam, kde je nainstalováno málo, například v xenii, mají sestavení Debug testovací knihovnu: vymyšlené balíčky pro skutečné tituly, zobrazené spolu s vlastními balíčky konzole. Police, filtry, hledání, úložiště a stránky titulů s nimi zacházejí jako se skutečnými balíčky a jejich obaly a údaje pocházejí z x360db a xdb podle ID titulu, stejně jako u každého titulu. Nic z nich není na jednotce, takže spuštění jednoho z nich jen oznámí, že je v testovací knihovně, a neukládají se do mezipaměti knihovny.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (nebo `library.test` ladicího serveru, i na konzoli) přijímá, kolik titulů každého druhu: hry pro Xbox 360, Arcade, Indie a XNA, hry pro původní Xbox a aplikace, tady až 50 od každého, nebo `all` pro všechny, asi 7 000, nebo `off`. `library.test` hned znovu načte knihovnu. V xenii se držte zhruba 300 od každého druhu: s více se xenia při načítání knihovny zastaví s „Overflowed stackpoints“, což konzole nedělá (ukáže 1 000 od každého druhu, asi 3 800 titulů, vedle svých vlastních). Prvních 12 her má každá doplněk, aktualizaci titulu a uloženou hru, pro obsah stránky titulu. Jsou na vlastním úložném zařízení, **Testovací knihovna** ve volbách polic.

Tituly jsou `tests/library/TestLibrary.tsv`, který vytváří `tools/test_library.py`: hry pro Xbox 360 z `games.json` z x360db, hry pro původní Xbox z xdb a aplikace z rozbaleného výpisu aplikací (`--apps <folder>`, složka každé aplikace s jejím `default.xex`, čtená pomocí xextool). Spusťte ho znovu, abyste tituly aktualizovali.

Chcete-li při spuštění přihlásit profil, předejte `--logged_profile_slot_0_xuid=<offline XUID>` v `-ExtraArgs`; xenia si zadané příznaky ukládá do své konfigurace, takže tento řádek tam smažte, chcete-li zase začínat bez přihlášení. Přihlášení a odhlášení za běhu dashboardu je v nabídce Profile xenie.

Dashboard zapisuje, co dělá, do protokolu xenie jako `(DbgPrint) [Silverdash] ...`. Pro server FTP spusťte s `--systemlink_transport=off` (například `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): jinak sokety dashboardu přenáší emulace System Link xenie a na PC nic nenaslouchá. xenia přesune port 21 na 10021 a pevný disk tam má jen svou složku `Content`.

## Jak to funguje { #how-it-works }

Vše je v C#. Vlastní funkce konzole se volají přes `DllImport` podle ordinálu, se strukturami předávanými jako připnuté buffery big-endian: `NativeBuffer` a `BigEndian` ze společné knihovny Silverlight360, Silverlight360.Common ([její dokumentace](https://digiex.github.io/Silverlight360/common-library/)), na kterou odkazuje sestavení SDK a kterou balí vedle `Silverdash360.dll`, s vlastním nativním obrazem.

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

Knihovna se čte stejně, jako ji čte dashboard konzole:

1. **Obsah**: `XamContentAggregateCreateEnumerator` přes všechny tituly, pro společný obsah a pro přihlášený profil, vracející záznamy `XCONTENT_DATA_INTERNAL` o velikosti 0x200 bajtů: všech typů při prvním spuštění nebo úplném obnovení, jinak typů, které spouštějí hry a aplikace (viz níže).
2. **Metadata**: `XamContentGetMetaDataInternal` pro každý balíček, pro názvy, popis, vydavatele, verzi, velikost a miniatury.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pro kartu hráče, `XamUserCreateTitlesPlayedEnumerator` a `XamUserCreateAchievementEnumerator` a `XamReadTile` pro dlaždice her a obrázky hráčů.
4. **Spouštění**: `XamContentLaunchImageInternalEx` se záznamem balíčku, po kontrole, že není částečně stažený ani poškozený. Spustitelný soubor ze složky Apps nebo Games se spouští přes `XamLoaderLaunchTitleEx` s příznaky 0 a se svou složkou jako jednotkou D:.
5. **FTP**: Winsock konzole (.NET `Socket`, `Services/NetSockets.cs`) ve vlastních vláknech a souborová volání jádra na cestách zařízení jednotek.

`LibraryCache` ukládá záznamy a metadata hlaviček do složky `Data` ve složce, kde je dashboard nainstalovaný: balíčky konzole a spustitelné soubory z Apps a Games, stejné bez ohledu na to, kdo je přihlášený, do `library.bin` a vlastní balíčky každého profilu (jeho uložené hry a motivy) do `Profiles\<offline XUID>.bin`. Balíček patří profilu, když ho našel výčet profilu, ať jeho záznam uvádí jakýkoli XUID. Při spuštění se nejdřív ukáže uložená knihovna, balíčky konzole s balíčky přihlášeného profilu. Pak se znovu vypíšou jen typy, které spouštějí hry a aplikace, s instalacemi disků a motivy: na konzoli stojí každý vypsaný typ přes 2 s, ať má balíčků jakkoli málo, plus asi 16 ms na balíček, a těchto je několik set z tisíců. Devět typů se vypisuje najednou, každý ve vlastním vlákně, protože se výpisy konzole překrývají: 25 s jeden po druhém, 13 s najednou (`library.types` ladicího serveru měří obojí). Doplňky, uložené hry, předměty avatara, videa a ostatní zůstávají tak, jak byly uloženy; stránka titulu znovu vypíše balíčky tohoto titulu (doplněk obsahující aplikaci, jako je Air Band, si ponechá, co se v něm našlo) a **Obnovit knihovnu** v nastavení vypíše vše. Hlavičky se čtou jen u balíčků, které soubory neznají. Když není nikdo přihlášený, zobrazí se jen balíčky konzole. Přihlášení nebo odhlášení profilu z průvodce změní jen část profilu: přečte se soubor a výčet nového profilu, tituly, kterých se dotýká nový i starý profil, se sestaví znovu (nebo zkopírují, když se mění jen jejich statistiky hraní a uložené hry), a balíčky konzole zůstanou, jak jsou. Přihlášení během obnovování obnovování pozastaví, dokud se profil nezobrazí. `library.profile` ladicího serveru měří tento krok po krocích a porovnává ho s úplným sestavením. Čtení knihovny, grafiky a Marketplace se pozastaví, když se uživatel pohybuje (`UiIdle`), a uložení se zapíše do nového souboru dřív, než se nahradí starý, takže spuštění hry uprostřed ho neztratí.

**Motivy**: používaný motiv se ukládá pro každý profil do `Data\CurrentTheme\<offline XUID>`: jeho tapety a barvy odvozené z první z nich, s `theme.txt`, který motiv pojmenovává (`package:<title>/<file>` nebo `builtin:<n>`). Spuštění přečte jen volbu motivu profilu; když pojmenovává uložený motiv, tapety a barvy pocházejí odtud, bez připojení balíčku nebo opětovného vzorkování tapety. Soubory motivů se nemění, takže se porovnává jen název. Seznam vestavěných motivů se čte z DashPacku (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` na konzoli) jen tehdy, když ho výběr motivu potřebuje. Obrázkový motiv vytvořený v Panelu Xbox uchovává tapetu jako surové pixely, ne jako JPEG: ` RGB`, šířka a výška jako slova big-endian, pak bajty červené, zelené a modré po řádcích; `WallpaperImage` je na pozadí převede na pixely `WriteableBitmap`. Vybraný motiv patří také každému profilu i stavu bez přihlášení, v `Data\ThemeChoice\<offline XUID or Nobody>.txt`; bez výběru se sleduje motiv Panelu Xbox, což je pro stav bez přihlášení vlastní vzhled Silverdash. Motivy z editoru se ukládají pro každý profil do `Data\CustomTheme` a, uložené pro všechny, do `Data\SavedThemes`.

**Média**: přehrávač platformy přehrává jen z URI, takže dashboard mu soubor na jednotce poskytuje přes HTTP přímo na konzoli (port 4602, s klíčem vymyšleným při každém spuštění v každé URL). Soubory mediálního serveru jdou přes stejný server, protože přehrávač nepřehraje z jiného počítače. Mediální servery se hledají vyhledáváním SSDP a procházejí přes jejich ContentDirectory; `tests/dlna_server.py` je malý server na vyzkoušení.

**Grafika** (`Services/MarketplaceArt.cs`): obal, pozadí, banner a dlaždice pocházejí nejdřív z [x360db](https://github.com/xenia-manager/x360db), z jeho vlastních kopií na GitHub Pages (`titles/<title ID>/artwork/`; u hry pro původní Xbox pod jejím vydáním Xbox Originals, jak ho má Marketplace), uložené jako `Data\Art\<title ID>\x360db-<file>`, pro to, co už není uložené z Marketplace (grafika uložená odtud zůstává). Obal hry pro původní Xbox, který x360db nemá, pochází z [xdb](https://github.com/xemu-project/xdb), miniatura jejího obalu 256 × 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, takže 4D530002 je `MS/002`), pod vlastním ID hry, uložená jako `xdb-boxartlg.jpg`; bez nich, a pro snímky obrazovky, z Xbox Marketplace (`download.xbox.com` a katalog, přes HTTP). Údaje titulu (název, popis, žánr, vývojář, vydavatel a datum vydání) pocházejí také z `info.json` z x360db, uložené jako `x360db-info.json`, a z katalogu jen u titulu, který x360db nemá. GitHub poskytuje jen HTTPS. `HttpWebRequest` platformy umí HTTPS, ale jen se starými certifikačními autoritami konzole (dnes dosáhne na `api.github.com` a GitHub Pages, ne na `github.com` nebo `example.com`) a na vlákně UI, takže jde přes [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl na Mbed TLS s TLS 1.2 a 1.3, jako `https360.dll` vedle `default.xex` s `cacert.pem`, kořenovými certifikáty Mozilly, volaný přes `HttpsClient` v `Silverlight360.Https.dll`, na který projekt odkazuje. Aplikace ho spouští s haldou 16 MB (`App.xaml.cs`), ne s 96 MB knihovny. `tools\Configure.ps1` je stahuje z jeho vydání na GitHubu, zkontrolované podle jeho SHA-256, do `lib/Silverlight360.Https` (git ho ignoruje); novější vydání je změna `$httpsVersion` a `$httpsSha256` tamtéž. Načítá se na 0x8D000000, adrese volné v procesu aplikace Silverlight na konzoli. Soubor, který zdroj nemá, zanechá značku `.missing`, na kterou se znovu ptá po 7 dnech, a zdroj, který není dosažitelný, se na 2 minuty vynechá, aniž by zdržoval ten druhý. `net.https <url>` ladicího serveru provede požadavek přes Silverlight360.Https. `net.dropin` zaregistruje náhradu `HttpsRequestCreator` ze Silverlight360.Https pro `https://` až do příštího spuštění dashboardu, takže `net.fetch` (`HttpWebRequest`) a `net.webclient` (GET přes `WebClient`, nebo s tělem POST) jdou přes ni; samotný dashboard ji neregistruje.

**Nastavení systému** (`Services/ConsoleSettings.cs`): Nastavení konzole z Panelu Xbox (dash 2.0.17559), čtená a zapisovaná stejně jako v něm: nastavení XConfig přes `ExGetXConfigSetting`/`ExSetXConfigSetting` (uživatelská kategorie 3, kategorie Xbox 7), volby ovladače videa (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` a systémový řadič pro dálkové ovládání. Nastavení sítě (`Services/NetworkSettings.cs`, `Native/XNet.cs`) jde přes síťovou konfiguraci xamu (`XnpLoadConfigParams`/`XnpSaveConfigParams`, pak `XnpConfig`; xam ji uchovává šifrovanou v kategorii XConfig 5) a volby bezdrátového adaptéru (`XNetGetOpt`/`XNetSetOpt`); Statistiky sítě měří sokety konzole, ozvěnou UDP na `x1ds.xboxlive.com:3074`, odesláním na `networktest.xboxlive.com` a stažením přes HTTP z `speedtest.xboxlive.com`, stejně jako Panel Xbox. Informace o systému (`Services/SystemInfo.cs`) čtou sériové číslo a ID konzole přes `XeKeysGetKey`/`XeKeysGetConsoleID`, verze jádra z jeho exportů a kódy podpory tak, jak je sestavuje Panel Xbox, kromě E a P: `XamPackageManagerGetAuthoritativeManifestVersion` shodí konzoli, když ho aplikace zavolá, takže tyto dva jsou vynechané. U displeje HDMI nebo DVI přidá seznam rozlišení režimy, které dává `VdEnumerateVideoModes`, ale ten volá zpět do spravovaného kódu, což runtime konzole odmítne (displej xenie se tak daleko nikdy nedostane); místo toho se zobrazí seznam HDTV. Rozlišení se zaznamená přes `VdSetDisplayModeOverride` pro příští spuštění displeje. Jeho seznamy, 83 časových pásem, 42 místních nastavení a seznamy jazyků, jsou v `ConsoleSettingsTables.cs`. Panel Xbox uvádí nastavení videa do provozu resetem vlastního displeje; Silverdash360 se místo toho znovu spustí a u rozlišení si uchová původní v `Data\display-trial.txt`, aby ho vrátil, pokud spuštění v novém není do 10 sekund potvrzeno. Když se znovu spustí ze stránky nastavení, vrátí se na tu stránku přes sekci Nastavení a Nastavení systému (`Data\settings-return.txt`), takže B vede zpět stejnou cestou. Příkazy nastavení systémového řadiče (0x95 pro Dálkové ovládání) se posílají bez bufferu pro odpověď: `HalSendSMCMessage` čeká na odpověď s drženým jádrem a ony žádnou neposílají. `xconfig.get <category> <setting> <size>` a `xconfig.av` ladicího serveru je čtou.

**Aktualizace**: nejnovější vydání pochází z API GitHubu přes HTTPS pomocí Silverlight360.Https (viz **Grafika**), na vlákně na pozadí, a zip ze stažení vydání, po přesměrování do úložiště souborů GitHubu. 0.1.4 a starší stahují přes `HttpWebRequest` platformy, který dosáhne na API GitHubu s vlastními certifikačními autoritami konzole; Silverlight360.Https udrží aktualizace funkční, kdyby se certifikáty GitHubu přesunuly k autoritě, kterou konzole nezná. Zip se zkontroluje podle velikosti a SHA-256 vydání, jeho soubory se zapíšou vedle souborů dashboardu jako `.new`, každý běžící soubor se přejmenuje na `.old` (systém to u používaného souboru dovolí) a nový se dá na jeho místo; selhání vrátí staré. Nativní obraz vydání se nainstaluje jen přes runtime, který zaznamenává jeho `NativeImage.txt`; jinak aktualizace přejmenuje i nainstalovaný `Silverdash360.ni.dll` na `.old` a dashboard běží interpretovaně. Dashboard se znovu spustí a příští spuštění smaže soubory `.old`. Sestavení Debug samy nehledají; `update.check`, `update.verify` a `update.install` ladicího serveru to testují.

## Rozšíření { #extending-it }

- **Nová sekce hubu**: implementujte `IDashboardModule` (nebo odvoďte od `DashboardModule`) a přidejte ji do `ModuleRegistry`, nebo zavolejte `ModuleRegistry.Register` před zobrazením hubu. Sekce poskytuje zobrazení, záhlaví, pořadí a legendu a levý a pravý okraj směrového ovladače předává hubu přes `ForwardEdges`.
- **Nové základní nastavení**: přidejte `BasicSetting` do `BasicSettings.All` se `Since` o jedna vyšším než nejnovější. Nastavení ho zobrazí a uvítací obrazovka se jednou otevře po aktualizaci, která ho přinese, s ním označeným jako nové.
- **Rozlišení dalších aplikací od her**: přidejte `ITitleClassifier` do `Library.Classifiers`. Klasifikátory se ptají v pořadí a vyhrává první odpověď.
- **Další zdroj obsahu**: implementujte `IContentSource`, například pro výpis balíčků ze síťové sdílené složky, a předejte ho `Library`.
- **Nové zobrazení titulů**: `TileGrid` přijímá jakýkoli `ITileTemplate`. `RowTemplate` vytváří řádky z popisu `RowData` a `CoverTileTemplate` vytváří obaly.
