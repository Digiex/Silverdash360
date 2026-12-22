# Nastavení { #settings }

![Nastavení](images/settings.webp)

| Nastavení | |
|---|---|
| **Motiv** | Tapety a barvy: viz [Motivy](#themes) |
| **Styl panelu** | Vlastní hub Silverdash360, nebo jiný nainstalovaný styl; zobrazí se, když nějaký je: viz [Styl panelu](#dashboard-style) |
| Vlastní nastavení pluginů | Například pluginu Weather, u pluginů, které nějaká mají |
| **Pluginy** | Nainstalované pluginy, zobrazí se, když nějaké jsou: co každý přidává, jeho nastavení a přepínač, kterým ho vypnete. Jak je získat, viz [Obchod](store.md) |
| **Jazyk** | Jazyk, ve kterém je Silverdash360: jazyk konzole, jak ho volí její vlastní aplikace, nebo jiný, pro který existuje překlad. Silverdash360 se znovu spustí ve vybraném jazyce: viz [Překlady](translating.md#which-language-is-shown) |
| **Nastavit hodiny z internetu** | Nastaví hodiny konzole, když jdou zjevně špatně: viz [Hodiny](#the-clock) |
| **Nastavení systému** | Vlastní nastavení konzole, jak je má Panel Xbox: viz [Nastavení systému](#system-settings) |
| **Úložiště** | Vše, co je uloženo, od největšího |
| **Hledat** | Najít hru nebo aplikaci |
| **Prohlížeč souborů** | Všechny soubory na jednotkách konzole |
| **Server FTP** | Jednotky konzole přes síť, zapnout nebo vypnout hned: viz [Server FTP](#ftp-server) |
| **Spouštět server FTP se Silverdash** | Spustí ho vždy, když se spustí Silverdash360 |
| **Uživatelské jméno FTP**, **Heslo FTP** | Čím se přihlašují klienti FTP |
| **Uvítací obrazovka** | Základní nastavení jako při prvním spuštění: viz [Uvítací obrazovka](#welcome-screen) |
| **Prohledávané složky** | Další složky, ve kterých se hledají hry a aplikace, kromě `Games` a `Apps` každé jednotky: viz [Prohledávané složky](#scan-folders) |
| **Obnovit knihovnu** | Znovu přečte všechny balíčky, i doplňky, uložené hry a videa, když něco chybí nebo je zastaralé |
| **Přihlásit se** | Přihlásí profil |
| **Verze systému**, **Čas konzole** | Údaje konzole |
| **Běží jako titul**, **Běží z** | ID titulu, jako který Silverdash360 běží, a jeho složka |
| **Verze** | Verze, sestavení a commit Silverdash360. Oznámí také, když některé soubory Silverdash360 chybí: pak ho nainstalujte znovu |
| **Vyhledat aktualizace** | Hledá novou verzi: viz [Aktualizace](updating.md) |
| **O aplikaci Silverdash360**, **Digiex**, **Vytvořeno pomocí Xbox360ADK** | Kde najdete na webu Silverdash360, jeho tvůrce a sadu, se kterou je vytvořený |
| **Návrat do Panelu Xbox** | Opustí Silverdash360 a přejde do vlastního dashboardu konzole, stejně jako **Xbox Dashboard** v aplikacích, i tam, kde je Silverdash360 výchozím dashboardem |
| **Ladicí server** | Pro testování a vývoj, vypnutý, dokud ho nezapnete: viz [Ladicí server](#debug-server). Když je zapnutý, může Silverdash360 ovládat kdokoli ve vaší síti |

## Nastavení systému { #system-settings }

**Nastavení systému** obsahuje Nastavení konzole a Nastavení sítě z Panelu Xbox, stránku po stránce v jeho pořadí, s jeho volbami, a mění je stejně jako on:

| Stránka | Nastavení |
|---|---|
| **Displej** | Nastavení HDTV (nebo Rozlišení obrazovky), Formát obrazovky, Referenční úrovně (nebo Úroveň černé), Nastavení PAL, Barevný prostor HDMI, Zjišťování displeje, Spořič obrazovky, 3D TV, Velikost TV |
| **Zvuk** | Digitální výstup, Zvukové efekty, Zvuk měření sledovanosti |
| **Jazyk a místní nastavení** | Jazyk, Místní nastavení |
| **Hodiny** | Datum a čas, Formát času, Časové pásmo, Letní čas |
| **Spuštění a vypnutí** | Spuštění, Automatické vypnutí, Stahování na pozadí |
| **Automatické přehrávání**, **Automatické stahování**, **Dálkové ovládání** | Zapnuto nebo vypnuto a které ovladače |
| **Informace o systému** | Sériové číslo a ID konzole, verze a kódy, které požaduje podpora |
| **Název konzole** | Xbox 360, Living Room, Family Room, Game Room, Bedroom nebo vlastní název (Vlastní...) |
| **Nastavení sítě** | Konfigurovat síť (Nastavení IP, Nastavení DNS, Bezdrátová síť, Nastavení PPPoE, Upřesnit nastavení, Obnovit výchozí nastavení), Test připojení k Xbox Live, Statistiky sítě a používaná adresa, maska, brána a servery DNS |

Zobrazí se jen to, co váš kabel, televizor a oblast mají, stejně jako v Panelu Xbox: například Nastavení PAL jen na konzoli PAL. Velikost TV se zobrazí u televizoru, který svou velikost sdělí; Panel Xbox ji zobrazuje jen u 3D televizoru, protože ji používají 3D hry. Většina změn se projeví hned.

- **Nastavení HDTV** ukazuje, co váš displej podporuje, stejně jako Panel Xbox: nejlepší rozlišení na prvním místě jako **Optimální rozlišení**, 480p, 720p, 1080i a 1080p (šedě, když je televizor HDMI nepodporuje), pak ostatní, které podporuje. Silverdash360 se ve zvoleném rozlišení znovu spustí a zeptá se, zda ho ponechat. Pokud do 10 sekund nepotvrdíte, například když televizor nic nezobrazuje, zkusí další časování konzole pro toto rozlišení (HDMI, DVI a VGA), a když už žádné není, vrátí se k původnímu rozlišení.
- **Nastavení PAL**: ponechá se také jen tehdy, když do 10 sekund potvrdíte.
- **Formát obrazovky**, **Referenční úrovně** a **Barevný prostor HDMI**: Silverdash360 se znovu spustí, aby je použil.
- **Zjišťování displeje** a **3D TV**: konzole se restartuje, jakmile potvrdíte restart. Vypnutí Zjišťování displeje přepne na 640 × 480, normální formát obrazovky a digitální stereo, stejně jako Panel Xbox.
- **Časové pásmo** a **Letní čas** zachovají na hodinách stejný místní čas, pokud hodiny nenastavuje Xbox Live; **Datum a čas** pak také nelze změnit.
- **Spuštění**: od příštího spuštění. Dashboard nastavený přes DashLaunch se spustí místo Panelu Xbox.

- **Nastavení sítě**: **Hotovo** na každé stránce uloží její nastavení a síť je hned použije. **Bezdrátová síť** ukazuje nalezené sítě, od nejsilnější; po výběru jedné se zeptá na její klíč a do 20 sekund řekne, zda se k ní konzole připojila. Konzole místo toho používá připojený síťový kabel, takže když je zapojený, síť se jen uloží. **Test připojení k Xbox Live** zkontroluje síť, internet a Xbox Live. **Statistiky sítě** také, a pak změří latenci a ztrátu paketů, rychlost odesílání a stahování vůči testovacím serverům Xbox Live a u bezdrátového připojení sílu signálu a rychlost Wi-Fi. Každý test trvá asi 10 sekund.

- **Informace o systému**: je tu i skryté **Obnovit nastavení systému** z Panelu Xbox. Na stránce Informace o systému stiskněte sekvenci tlačítek z Panelu Xbox (LT, RT, X, Y, LB, RB); po potvrzení se nastavení konzole vrátí do továrního stavu a konzole se restartuje. Vaše hry, profily a uložené hry zůstanou.

Připojená zařízení tu zatím nejsou, stejně jako testy PC a Windows Media Center z Nastavení sítě, sítě ad hoc a bezdrátové mosty.

## Hodiny { #the-clock }

Konzole, která byla bez napájení, se může zapnout s hodinami o celé roky mimo, a pak nefunguje žádné zabezpečené připojení: žádné obaly, žádný obchod, žádné aktualizace. Když je **Nastavit hodiny z internetu** zapnuté, což je, dokud ho nevypnete, Silverdash360 se zeptá internetového časového serveru, když jsou hodiny starší než vaše verze Silverdash360, a nastaví je. Jinak nechá hodiny být. Časové pásmo a letní čas jsou vlastní nastavení konzole.

Časy a data se píšou tak, jak je zvykem ve vašem jazyce a zemi, a hodiny hubu se řídí nastavením konzole **Formát času**.

## Styl panelu { #dashboard-style }

Styl panelu nahradí celý vzhled, se stejnými hrami, aplikacemi, médii a nastaveními. **Styl panelu** ukazuje ty, které jsou ve složce Silverdash360, a A na jednom z nich v něm Silverdash360 znovu spustí. Nový styl se nejdřív zkompiluje pro konzoli, což jednou chvíli trvá. Pokud se styl nespustí, Silverdash360 zobrazí vlastní hub, řekne proč a daný styl už nezkouší, dokud ho znovu nevyberete nebo se neaktualizuje.

## Uvítací obrazovka { #welcome-screen }

![Vítejte](images/welcome.webp)

Uvítací obrazovka, **Vítejte v Silverdash360**, se otevře při prvním spuštění se základními nastaveními: jazyk, nastavení hodin z internetu a to, zda se server FTP spouští se Silverdash360, a když ano, jeho uživatelské jméno a heslo. Znovu se otevře po aktualizaci, která přidá základní nastavení, a ta jsou označená jako **nové**: tedy i po přechodu z verze 0.5.0 nebo starší. Pokračovat nebo B přejde do Silverdash360. **Uvítací obrazovka** v nastavení ji otevře kdykoli.

## Motivy { #themes }

![Motiv](images/theme.webp)

Motiv ve výchozím stavu sleduje motiv dashboardu konzole (**Stejný jako Panel Xbox**), takže vaše tapety jdou s vámi. **Motiv** ukazuje motivy vestavěné v dashboardu konzole a ty, které jsou v konzoli nainstalované; A jeden použije. Každý profil si pamatuje motiv, který vybral, stejně jako stav bez přihlášení: po odhlášení se zobrazí motiv vybraný pro stav bez přihlášení, nebo vlastní barvy Silverdash360, pokud žádný vybrán nebyl. Vestavěné motivy (Spectrum, Day a Night) se čtou z vlastních souborů dashboardu konzole, takže jsou to ty, které má vaše verze dashboardu; motiv Xbox 360 mezi těmi soubory není, takže pro něj Silverdash360 zobrazí vlastní barvy. Čtyři tapety motivu připadnou sekcím tak, jak připadaly čepelím prvního dashboardu: první (Xbox Live) sekcím domů, aplikace a já, druhá sekci hry, třetí sekci média a čtvrtá (Systém) sekci nastavení. Jeho barvy se stanou barvami Silverdash360. **Silverdash** jsou vlastní barvy Silverdash360 bez tapety. **Blades (výchozí)** a **Blades (Carbon)** jsou barvy podle dvou stylů prvního dashboardu Xbox 360, bez tapety; stejně jako jeho čepele má každá sekce vlastní barvu: já je oranžová Xbox Live, hry zelené, média modrá, aplikace mají barvu čepele Marketplace a nastavení čepele Systém. Fungují i obrázkové motivy vytvořené v Panelu Xbox z vašich obrázků. Pokud je motiv dashboardu pro váš profil balíček motivu, který už není nainstalovaný, například ze staršího dashboardu, Silverdash360 zobrazí vlastní barvy a nastavení uvede chybějící motiv.

## Editor motivů { #theme-editor }

**Upravit aktuální motiv**, první řádek v **Motiv**, vytvoří vlastní motiv, počínaje tím, který je zobrazený:

![Editor motivů](images/theme-editor.webp)


- **Barvy**: zvýraznění, vedlejší text, panely, vybraný panel a tři barvy pozadí. A na jedné z nich otevře mřížku barev; dashboard každou barvu převezme, jak se pohybujete, A ji ponechá a B vrátí původní.
- **Tapety 1 až 4**: pro domů, aplikace a já, pro hry, pro média a pro nastavení, stejně jako u motivu. Tapeta může být žádná, obrázek JPEG nebo PNG na jednotkách konzole (nejvýše 4 MB), nebo kterákoli tapeta vestavěných a nainstalovaných motivů, zobrazená za seznamem, jak vybíráte.
- **Uložit** z něj udělá vlastní motiv přihlášeného profilu (nebo stavu bez přihlášení, když není nikdo přihlášený) a použije ho. **Uložit i pro stav bez přihlášení** ho navíc uloží pro chvíle, kdy není nikdo přihlášený.
- **Uložit jako...** se zeptá na název a uloží ho v Silverdash360 pro všechny na konzoli; v **Motiv** se zobrazí pod tímto názvem. Dvojí stisk X na uloženém motivu tam ho odstraní.

B odejde bez uložení a vrátí barvy. Po uložení ho **Vlastní motiv** v seznamu motivů znovu vybere; zobrazí se u profilu, který ho má, nebo u stavu bez přihlášení, když existuje motiv pro stav bez přihlášení.

## Úložiště { #storage }

![Úložiště](images/storage.webp)

Vše, co je v konzoli uloženo, od největšího, podle druhu: hry, aplikace, doplňky, aktualizace titulů, uložené hry a média. LB a RB to filtrují. A otevře titul, ke kterému balíček patří. Doplňky a uložené hry jsou takové, jak je Silverdash360 naposledy přečetl: když jste otevřeli stránku jejich titulu, nebo při posledním **Obnovit knihovnu**.

## Prohlížeč souborů { #file-browser }

Všechny složky a soubory na jednotkách konzole. A otevře složku, přehraje skladbu, video nebo obrázek, nebo spustí `.xex` či `.xbe` původního Xboxu v emulátoru konzole. Balíček obsahu ukazuje svůj název a obrázek. `.xex` nebo `.xbe` ukazuje ikonu své hry nebo aplikace: vlastní, když se soubor dá přečíst, jinak ikonu z knihovny, nebo když je konzole online, z x360db. Soubory většiny her jsou zašifrované, takže jejich ikony pocházejí z těch dvou posledních.

Y na `.xex` nebo `.xbe` ho přidá do knihovny, ať je kdekoli: zvolte **Hry** nebo **Aplikace** podle police, na které se má zobrazit. Y na dříve přidaném ho přesune na druhou polici, nebo ho **Odebrat z knihovny** zase odebere; samotný soubor zůstane, kde je. Viz [Co se zobrazuje](games-and-apps.md#whats-listed).

Y na složce nechá knihovnu, aby ji prohledávala: viz [Prohledávané složky](#scan-folders).

## Prohledávané složky { #scan-folders }

Silverdash360 hledá hry a aplikace ve složkách `Games` a `Apps` každé jednotky. Pokud je máte jinde nebo roztříděné do vlastních složek, například `Games\360`, přidejte tyto složky k prohledávání:

1. V [prohlížeči souborů](#file-browser) přejděte na složku, která obsahuje složky her, například `Hdd1\Games\360`.
2. Vyberte ji (neotevírejte ji) a stiskněte Y.
3. Zvolte **Hledat hry** nebo **Hledat aplikace**.

Každá složka v ní se pak prohledává stejně jako ty v `Games`: její `default.xex`, u aplikací i `.xex` pojmenovaný podle složky (`Aurora\Aurora.xex`), a zobrazí se mezi hrami nebo aplikacemi. Prohledávají se jen složky přímo v ní, ne složky v nich. Knihovna se hned znovu načte a hra, která už byla nalezena jinde, se zobrazí jednou.

**Prohledávané složky** v nastavení ukazují prohledávané složky, s **Přidat složku** pro přechod na jednotky. Y na složce v seznamu ji začne prohledávat pro druhou polici, nebo **Přestat prohledávat** odebere její hry z knihovny; soubory zůstanou, kde jsou. Složka na jednotce USB, která není připojená, se zobrazí jako nepřipojená a znovu se prohledá, až bude zpět.

Hry pro původní Xbox uložené jako složky, s `default.xbe` místo `default.xex`, se najdou stejně, takže i `Games\OG` můžete prohledávat pro hry.

## Server FTP { #ftp-server }

Server FTP sdílí jednotky konzole, dokud běží Silverdash360. **Server FTP** ho tlačítkem A zapíná a vypíná a když je zapnutý, ukazuje adresu, uživatelské jméno a heslo. Se zapnutým **Spouštět server FTP se Silverdash** se pokaždé spustí sám.

Uživatelské jméno je `xbox` a heslo šest číslic vymyšlených při prvním spuštění; obojí zůstává stejné, dokud ho nezměníte. A na **Uživatelské jméno FTP** nebo **Heslo FTP** otevře klávesnici konzole, abyste ho změnili.

- Připojte se přes obyčejné FTP, například ve FileZille s **Only use plain FTP**; TLS není k dispozici.
- Každá jednotka je složka: `Hdd1`, `Usb0` až `Usb2`, `Mu0`, `Mu1` a `Dvd` (jen pro čtení).
- Můžete stahovat, nahrávat, přejmenovávat a mazat a vytvářet a odstraňovat složky.
- FTP posílá heslo nešifrované, proto ho používejte v síti, které důvěřujete.

## Ladicí server { #debug-server }

**Ladicí server**, poslední nastavení, zapne port TCP (4601), který přijímá příkazy z PC: ty, které používají testy, `tools\deploy.py` a další nástroje v [repozitáři](https://github.com/Digiex/Silverdash360) (viz [Ladicí server a testy](development.md#debug-server-and-tests)). A ho hned zapne a vypne a při příštím spuštění Silverdash360 zůstane tak, jak jste ho nechali. Je vypnutý, dokud ho nezapnete; sestavení pro testování ho mají zapnutý.

**Nemá žádné heslo.** Když je zapnutý, může kdokoli ve vaší síti ovládat Silverdash360, číst soubory na jednotkách konzole a spouštět programy. Nechte ho vypnutý, pokud netestujete nebo nevyvíjíte, a pak ho používejte v síti, které důvěřujete.
