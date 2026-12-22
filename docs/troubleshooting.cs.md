# Řešení problémů { #troubleshooting }

## Nespustí se nebo se vrátí do dashboardu konzole { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Zkontrolujte, že složka obsahuje všechny soubory ze `Silverdash360-Xbox360-<version>.zip`, například `default.xex`, `Silverdash360.dll`, soubory končící na `.ni.dll` a složky `Fonts` a `ssl`. Když se některý soubor ztratil, pomůže znovu zkopírovat celý obsah zipu přes složku. Viz [Instalace](install.md).
- Na konzoli musí běžet homebrew.
- Pokud se spouštěl, než jste přidali plugin nebo změnili styl panelu, viz další část. Pokud jen nic nezobrazuje, viz [Žádný obraz](#no-picture-after-changing-the-display-mode).
- `default.log` vedle `default.xex` říká, jak daleko se dostal: viz [Protokoly](#logs).

## Přestal se spouštět po přidání pluginu nebo změně stylu panelu { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Vložte vedle `default.xex` prázdný soubor s jedním z těchto názvů, přes FTP nebo na PC, a spusťte ho znovu:

| Soubor | |
|---|---|
| `plugins-off` | Spustí se bez všech pluginů |
| `shell-hub` | Spustí se s vlastním hubem Silverdash360, ať **Styl panelu** říká cokoli |

Pak v nastavení plugin vypněte nebo vyberte jiný styl, případně plugin odeberte v obchodě, a soubor smažte. Dokud ho nesmažete, každé spuštění proběhne bez nich.

Názvy nemají žádnou příponu: Windows může k novému souboru přidat `.txt`, proto v Průzkumníku zapněte **Přípony názvů souborů**, abyste ji viděli.

## Po přidání pluginu se spustí dvakrát { #it-starts-twice-after-adding-a-plugin }

Nové a aktualizované pluginy a styly panelu se při prvním použití zkompilují pro konzoli. Silverdash360 oznámí které, všechny je zkompiluje a sám se znovu spustí. Do té doby nechte konzoli zapnutou. Stane se to jednou pro každou verzi pluginu a jednou pro všechny po aktualizaci samotného Silverdash360.

Každý se zkouší nejvýše dvakrát. Ten, který nelze zkompilovat, běží i tak, jen pomaleji.

## Žádný obraz po změně režimu zobrazení { #no-picture-after-changing-the-display-mode }

Nové rozlišení se po 10 sekundách vrátí k původnímu, pokud nepotvrdíte, že ho vidíte, takže nejdřív počkejte.

Režim, který jste si ponechali, se používá při každém spuštění Silverdash360, i po přenesení konzole k jinému televizoru. Pokud ho ten televizor neumí zobrazit, obraz při spuštění Silverdash360 zmizí a v jiných aplikacích se vrátí. Smazáním souboru `display-mode.txt` v jeho složce `Data` se vrátíte k vlastnímu nastavení konzole. Se zapnutým [ladicím serverem](settings.md#debug-server) udělá totéž z PC příkaz `display.clear`.

## Chybí hra nebo aplikace { #a-game-or-app-is-missing }

- Police zobrazují jen nainstalované tituly. BACK na polici, **Zobrazit**, **Vše** zobrazí i ostatní.
- **Obnovit knihovnu** v nastavení znovu přečte všechny balíčky.
- Homebrew se hledá ve složkách `Apps` a `Games` na `Hdd1` a `Usb0` až `Usb2`, každý ve vlastní složce s `default.xex`. Složka aplikace v `Apps` bez něj potřebuje `.xex` pojmenovaný podle složky (`Aurora\Aurora.xex`), nebo jen jeden `.xex`.

## Chybí doplněk, uložená hra nebo stažené video { #an-add-on-save-or-downloaded-video-is-missing }

Při spuštění se hledají jen nové hry, aplikace a motivy. Doplňky, aktualizace a uložené hry titulu se znovu načtou, když otevřete jeho stránku; **Obnovit knihovnu** v nastavení přečte vše, i stažená videa.

## Obaly, obchod nebo aktualizace se nenačítají { #art-the-store-or-updates-dont-load }

- Zkontrolujte datum a čas konzole. Zabezpečená připojení se odmítají, když jsou hodiny o celé roky mimo, což se stává, když byla konzole bez napájení. **Nastavit hodiny z internetu** v nastavení, ve výchozím stavu zapnuté, je nastaví, když jsou starší než vaše verze Silverdash360; špatně jdoucích hodin s pozdějším datem si nevšimne, takže ty nastavte v nastavení konzole.
- Konzole musí být připojená k internetu. Xbox LIVE nepotřebuje a může zůstat blokovaný.

## Chybí obal nebo motiv { #the-box-art-or-the-theme-is-missing }

- Obal pochází z x360db, jinak z Xbox Marketplace, když se titul zobrazí poprvé, takže konzole jednou potřebuje internet. Titul, který nemá ani jeden, dostane obal podle svého druhu.
- Používaný motiv se ukládá, takže se při spuštění zobrazí hned. Poprvé, nebo po výběru jiného, se zobrazí, jakmile se najde jeho balíček.
- Každý profil má vlastní motiv, stejně jako stav bez přihlášení: viz [Motivy](settings.md#themes).

## Video se nepřehraje { #a-video-doesnt-play }

- **Toto video je chráněné proti kopírování**: některá videa zakoupená na Xbox LIVE jsou zašifrovaná a přehraje je jen vlastní dashboard konzole.
- Formáty najdete v části [Média](media.md#formats). Soubor, který je v seznamu ztlumený, je ve formátu, který Silverdash360 přehrát neumí, například RealMedia.
- Konzole dekóduje video bez pomoci grafického čipu, takže soubory 1080p s vysokým datovým tokem se mohou trhat. Verze souboru v 720p se přehrává plynuleji.

## Mediální server není v seznamu { #a-media-server-isnt-listed }

Viz [Mediální servery](media.md#media-servers).

## Začít od začátku { #starting-afresh }

Silverdash360 ukládá svá nastavení, načtenou knihovnu, obaly a své protokoly do složky `Data` vedle svého `default.xex`. Smažte složku nebo soubor v ní, aby začal bez nich:

| V `Data` | |
|---|---|
| `settings.txt` | Vaše volby polic a další nastavení |
| `library.bin` | Hry, aplikace a další balíčky konzole, které přečetl, stejné pro každý profil, aby se spouštěl rychle |
| `Profiles` | Vlastní balíčky každého profilu, například jeho uložené hry a motivy, jeden soubor na profil |
| `recent.txt` | Co jste naposledy hráli ze Silverdash360 |
| `Plugins` | Co si ukládá každý plugin, jedna složka na plugin |
| `store-index.json` | Seznam aplikací obchodu, jak byl naposledy stažen |
| `display-mode.txt` | Režim zobrazení, který jste si ponechali a který vlastní nastavení konzole neumí uložit |
| `ThemeChoice` | Motiv, který si vybral každý profil, a ten pro stav bez přihlášení |
| `CurrentTheme` | Používaný motiv každého profilu, aby se zobrazil hned |
| `CustomTheme` | Motivy vytvořené v editoru motivů, každého profilu i stavu bez přihlášení |
| `SavedThemes` | Motivy uložené přes **Uložit jako...**, pro všechny |
| `Art` | Obaly a údaje z obchodu, které stáhl |
| `Screenshots` | Snímky obrazovky pořízené přes ladicí server |
| `Logs` | Co dělal: viz [Protokoly](#logs) |

## Protokoly { #logs }

- `Data\Logs\silverdash.log` zaznamenává, co Silverdash360 dělal v tomto spuštění, a `silverdash.log.last` v předchozím. Zapisují se průběžně, takže po pádu jsou až do té chvíle úplné.
- `default.log` vedle `default.xex` obsahuje tytéž řádky a k nim řádky samotného runtimu, ještě z doby, než běží sám Silverdash360. Do něj se podívejte, když se nespustí. Ten z předchozího spuštění je `default.log.last`.
- Když se Silverdash360 sám ukončí kvůli chybě, konzole zobrazí zprávu s tím, co se pokazilo, s kódem ukončení a s tím, do kterého protokolu se podívat: hned, nebo při příštím spuštění Silverdash360. Její fotka pomůže při hlášení problému. Některé pády žádnou zprávu nezanechají, jen protokol.

## Co je ve složce { #whats-in-the-folder }

Složka obsahuje Silverdash360 a vše, na čem běží. Kromě souborů ze zipu v ní může být:

| Ve složce | | Lze smazat |
|---|---|---|
| `Data` | Vaše nastavení, knihovna a obaly: viz [Začít od začátku](#starting-afresh) | Ano, ale začne od začátku |
| `bak` | Verze před poslední aktualizací: viz [Návrat](#going-back-to-the-version-before) | Ano |
| `last-exit.txt` | Proč se minule sám ukončil, pro zprávu při příštím spuštění, které ho smaže | Ano |
| `default.log.last` | `default.log` z předchozího spuštění | Ano |
| `_release` | Rozbalovaná aktualizace | Ano, pokud neprobíhá aktualizace. Každé spuštění ji smaže |
| `_update` | Sestavení odeslané vývojářskými nástroji | Ano |
| `aot` | Pluginy zkompilované pro tuto konzoli | Ano. Při příštím použití se zkompilují znovu |
| `Plugins`, `Shells` | Pluginy a styly panelu | Jen pokud je chcete odebrat. Ty, které nainstaloval obchod, se odebírají v obchodě |

Ostatní ponechte: soubory `.dll` včetně `.ni.dll`, `Assets`, `Fonts`, `ssl` (certifikáty, kterými se ověřují zabezpečená připojení) a `files.txt` a `ni.txt`, seznamy, podle kterých se řídí aktualizace.

## Návrat k předchozí verzi { #going-back-to-the-version-before }

Aktualizace ukládá verzi, kterou nahrazuje, do složky `bak` vedle `default.xex`. Chcete-li se k ní vrátit, přes FTP z PC nebo správcem souborů v konzoli, zatímco Silverdash360 neběží:

1. Ve složce `Silverdash360` smažte `default.xex` a všechny soubory `.dll` vedle něj.
2. Zkopírujte vše ze složky `bak` do složky `Silverdash360` a nahraďte soubory, které tam jsou.
3. Spusťte `default.xex`.

Vaše nastavení v `Data` zůstanou. `bak` uchovává jen poslední verzi, a to do příští aktualizace. Aktualizace zkopírováním souborů z PC tam uloží jen přebytečné knihovny, takže pokud se možná budete chtít vrátit, nejdřív si složku z konzole zkopírujte.

### Na 0.5.0, verzi pro Silverlight { #going-back-to-050 }

Po přechodu z verze 0.5.0 nebo starší obsahuje `bak` celou verzi 0.5.1, poslední pro Silverlight: kroky výše ji znovu spustí. Na své obrazovce aktualizace nabízí novou verzi a **Přeskočit tuto verzi** tam zajistí, že se přestane ptát. Ze složky `bak` zmizí po první aktualizaci samotné nové verze. Potom zkopírujte starý základní balíček se `Silverdash360-0.5.0.zip` z [vydání](https://github.com/Digiex/Silverdash360/releases) do vlastní složky, ne přes novou verzi.

## V emulátoru xenia { #in-xenia }

V emulátoru xenia se Silverdash360 dá spustit na prohlédnutí, ale nefunguje tam všechno: nikdo není přihlášený, obchod nemá jednotku, na kterou by instaloval, klávesnice konzole se neotevře a stránka Displej v **Nastavení systému** může běh ukončit.

## Stále to nefunguje { #still-stuck }

Když nic z toho nepomůže, [nahlaste problém](issues.md#reporting-a-problem) na GitHubu; pomůže `Logs\silverdash.log.last` ze spuštění, které se nepovedlo.
