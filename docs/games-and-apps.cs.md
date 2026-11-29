# Hry a aplikace { #games-and-apps }

Sekce **hry** a **aplikace** jsou police se vším, co je nainstalované na pevném disku konzole a na jednotkách USB. Každý titul má obal z [x360db](https://github.com/xenia-manager/x360db), archivu grafiky z Xbox Marketplace, jinak přímo z Xbox Marketplace, odkud ho bere i vlastní dashboard konzole, nebo vlastní obrázek balíčku.

**Xbox Dashboard** je vždy mezi aplikacemi: spustí vlastní dashboard konzole z její flash paměti. Spustí ho i tam, kde je Silverdash360 nastavený jako výchozí dashboard, například přes DashLaunch, což by odchod do výchozího dashboardu neudělal.

| | |
|---|---|
| ![Hry jako obaly](images/games-covers.webp) | ![Hry jako seznam](images/games-list.webp) |
| ![Aplikace jako obaly](images/apps-covers.webp) | ![Aplikace jako seznam](images/apps-list.webp) |

## Co se zobrazuje { #whats-listed }

- **Hry pro Xbox 360**: nainstalované disky, Games on Demand a Arcade, hry Indie a XNA a dema.
- **Hry pro původní Xbox**, každá jako samostatný titul: nainstalované a ty uložené jako složka s `default.xbe` v `Games` nebo v [prohledávané složce](settings.md#scan-folders), například `Games\OG\Halo`. Hra ve složce se jmenuje podle svého `default.xbe` a spouští se ve vlastním emulátoru původního Xboxu v konzoli, stejně jako Panel Xbox spouští disk: potřebuje nainstalovaný emulátor a běží v něm hry, které emulátor podporuje.
- **Aplikace**, například mediální aplikace, rozlišené od her podle ID titulu.
- **Homebrew**: `default.xex` v každé složce ve složkách `Apps` a `Games` jednotky (`Hdd1`, `Usb0` až `Usb2`) a soubory `.xex` přímo v `Apps`. Složka v `Apps` bez `default.xex` se spouští ze souboru `.xex` pojmenovaného podle složky, například `Aurora\Aurora.xex`, jinak z jejího jediného `.xex`; složka s několika soubory, z nichž žádný není pojmenovaný podle ní, se nezobrazí. Každá se jmenuje podle své složky, pokud ji nepojmenuje balíček nebo váš profil nebo pokud ji nepojmenujete [vlastní grafikou](#your-own-art-and-details).
- **Složky, které jste vybrali k prohledávání** v části [Prohledávané složky](settings.md#scan-folders), například `Games\360`, prohledávané stejně jako `Games` a `Apps`.
- **Spustitelné soubory, které jste přidali** v [prohlížeči souborů](settings.md#file-browser) tlačítkem Y, ať jsou kdekoli, na polici, kterou jste vybrali: **Hry** nebo **Aplikace**. Soubor, který už je v `Apps` nebo `Games`, se přesune na vybranou polici. `default.xex` se jmenuje podle své složky, jiný `.xex` podle sebe a oba mohou mít vedle sebe [vlastní grafiku](#your-own-art-and-details).
- **Zástupci QuickBoot** se zobrazují jako aplikace nebo hra, kterou spouštějí; zástupce a složka, kterou spouští, se zobrazí jednou.
- **Tituly, které nemají co spustit**, například hra, ze které zbyly jen uložené hry nebo doplňky, jsou skryté, dokud je nezobrazíte ve volbách police.

Silverdash360 si pamatuje, co přečetl, takže se spouští rychle. Při spuštění ukáže uloženou knihovnu a hledá jen to, co spouští hry a aplikace, a motivy, jak přibývají a ubývají; doplňky, aktualizace a uložené hry titulu se znovu načtou, když otevřete jeho stránku. **Obnovit knihovnu** v nastavení znovu přečte vše.

Obaly a údaje z obchodu se stahují na pozadí a ukládají do složky `Data\Art`, takže jsou pak k dispozici i bez internetu. Obal, pozadí, banner a dlaždice pocházejí nejdřív z x360db, pokud už nejsou uložené z Marketplace, a obal hry pro původní Xbox, který x360db nemá, z [xdb](https://github.com/xemu-project/xdb). Údaje z obchodu, tedy popis, žánr, vývojář, vydavatel a datum vydání, pocházejí také z x360db, nebo z Marketplace u titulu, který x360db nemá; snímky obrazovky pocházejí z Marketplace. Titul, který nezná ani jeden, dostane obal podle svého druhu se svou ikonou nebo iniciálami.

## Vlastní grafika a údaje { #your-own-art-and-details }

Hra nebo aplikace uložená jako složka, tedy `default.xex` (nebo vlastní `.xex` aplikace, například `Aurora.xex`) ve složce v `Apps` nebo `Games`, může mít vlastní grafiku, název a popis. Vedle jejího `.xex` vytvořte složku `Silverdash360Art` uspořádanou stejně jako složka titulu v [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Soubor | Co to je | Velikost |
|---|---|---|
| `artwork\boxart.jpg` | Přední strana obalu na stránce titulu | 219 × 300 (nebo tento poměr) |
| `artwork\background.jpg` | Pozadí za stránkou titulu | 1280 × 720 |
| `artwork\icon.png` | Dlaždice na policích | 64 × 64 nebo větší, čtvercová |
| `info.json` | Název, popis, vydavatel, vývojář, žánr a datum vydání | |

Každý soubor je nepovinný a obrázky mohou být místo v `artwork` přímo v `Silverdash360Art`. Obrázky jsou JPEG nebo PNG, každý nejvýše 8 MB. Složku titulu z x360db můžete zkopírovat tak, jak je: Silverdash360 čte její `info.json` a složku `artwork`.

`info.json` je ve formátu x360db: povinný je jen `title` a cokoli jiného můžete vynechat.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Obsah `Silverdash360Art` má přednost před čímkoli staženým a před názvem a popisem ze souborů hry. Silverdash360 složku jen čte a hra se do ní nikdy nedívá, takže nepřekáží vlastním souborům hry. Nový název se ukáže, až se knihovna znovu načte, při příštím spuštění nebo přes **Obnovit knihovnu**; grafika se ukáže, až se titul příště zobrazí.

## Obaly a seznamy { #covers-and-lists }

Y přepíná polici mezi obaly, dvěma řadami, které se posouvají do stran, a seznamem s velikostmi a postupem v úspěších. LT a RT posouvají o obrazovku.

Police seřazená podle názvu, která je dost dlouhá, má před tituly každého písmene dlaždici s písmenem. A na písmenu zobrazí jen písmena, abyste mohli policí přeskakovat; A na písmenu znovu zobrazí vše, s tímto písmenem tam, kde bylo.

## Volby police { #the-shelfs-options }

BACK na polici otevře její volby. A změní nastavení, X ho vrátí o krok zpět a B je hotovo; police se hned přizpůsobí a volby si zapamatuje:

| Volba | |
|---|---|
| **Zobrazit** | Nainstalované tituly (výchozí), jeden druh (Hry pro Xbox 360, Arcade, Indie a XNA, Dema, Původní Xbox, Homebrew), nenainstalované tituly, nebo vše |
| **Uloženo na** | Jedna jednotka, nebo všechny |
| **Seřadit podle** | Název, velikost nebo naposledy hrané |
| **Zobrazení** | Obaly nebo seznam |
| **Tlačítko A** | Zda A titul hraje, nebo zobrazí jeho podrobnosti; START dělá to druhé |

## Podrobnosti titulu { #a-titles-details }

Stránka titulu má jeho pozadí, popis z obchodu, vývojáře, žánr a datum vydání a dva seznamy, mezi kterými přepínají LB a RB: **úspěchy**, váš postup v titulu, když jste přihlášení a hráli jste ho, a **obsah**, co je pro něj uloženo (hra, aktualizace titulu, doplňky, uložené hry), s velikostmi. **Hrát** ho spustí, s **Hrát z disku**, když je jeho disk v mechanice, s **Hrát disk** pro každý disk hry s více disky a s **Hrát verzi** pro každou starší verzi hry uloženou vedle nejnovější, jak to mohou mít hry Arcade; **Úspěchy** a **Uložený obsah** přejdou na seznamy. Titul bez úspěchů, například hra pro původní Xbox nebo aplikace, seznam úspěchů nemá.

**Přejmenovat** dá titulu vlastní název pomocí klávesnice konzole, který pak police, hledání a jeho stránka zobrazují místo jakéhokoli jiného. **Použít vlastní název** vrátí název, který měl. Názvy se ukládají do `Data\names.txt`.

| | |
|---|---|
| ![Úspěchy](images/title-details.webp) | ![Uložený obsah](images/title-content.webp) |

## Disky { #discs }

Disk v mechanice je ve zpět do hry na prvním místě, s malým diskem na obalu. Herní disk se spustí; disk se soubory se otevře v médiích; film na DVD, zvukové CD nebo disk původního Xboxu se přehraje ve vlastním přehrávači konzole. U hry s více disky má její stránka **Hrát disk** pro každý z nich. Y na domovské stránce otevírá a zavírá zásuvku.
