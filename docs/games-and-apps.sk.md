# Hry a aplikácie { #games-and-apps }

Sekcie **hry** a **aplikácie** sú police so všetkým, čo je nainštalované na pevnom disku konzoly a na jednotkách USB. Každý titul má obal z [x360db](https://github.com/xenia-manager/x360db), archívu obrázkov z Xbox Marketplace, alebo inak priamo z Xbox Marketplace, odkiaľ ho berie aj vlastný dashboard konzoly, alebo vlastný obrázok balíka.

**Xbox Dashboard** je vždy medzi aplikáciami: spúšťa vlastný dashboard konzoly z jej pamäte flash. Spustí tento dashboard aj vtedy, keď je Silverdash360 nastavený ako predvolený dashboard, napríklad cez DashLaunch, čo by odchod do predvoleného dashboardu neurobil.

| | |
|---|---|
| ![Hry ako obaly](images/games-covers.webp) | ![Hry ako zoznam](images/games-list.webp) |
| ![Aplikácie ako obaly](images/apps-covers.webp) | ![Aplikácie ako zoznam](images/apps-list.webp) |

## Čo sa zobrazuje { #whats-listed }

- **Hry pre Xbox 360**: nainštalované disky, Games on Demand a Arcade, hry Indie a XNA a demá.
- **Hry pre pôvodný Xbox**, každá ako samostatný titul: nainštalované a tie, ktoré sú uložené ako priečinok so súborom `default.xbe` v priečinku `Games` alebo v [prehľadávanom priečinku](settings.md#scan-folders), napríklad `Games\OG\Halo`. Hra v priečinku dostane názov podľa svojho súboru `default.xbe` a spúšťa sa vo vlastnom emulátore pôvodného Xboxu v konzole, rovnako ako Panel Xbox spúšťa disk: emulátor musí byť nainštalovaný a beží v ňom hry, ktoré emulátor podporuje.
- **Aplikácie**, napríklad mediálne aplikácie, ktoré sa od hier rozlišujú podľa ID titulu.
- **Homebrew**: `default.xex` v každom priečinku v priečinkoch `Apps` a `Games` na jednotke (`Hdd1`, `Usb0` až `Usb2`) a súbory `.xex` priamo v `Apps`. Priečinok v `Apps` bez súboru `default.xex` sa spúšťa zo súboru `.xex` pomenovaného podľa priečinka, napríklad `Aurora\Aurora.xex`, alebo inak z jeho jediného súboru `.xex`; priečinok s viacerými, z ktorých žiadny nie je pomenovaný podľa neho, sa nezobrazí. Každý dostane názov podľa svojho priečinka, ak ho nepomenuje balík alebo váš profil, alebo ho nepomenujete vy pomocou [vlastných obrázkov](#your-own-art-and-details).
- **Priečinky, ktoré ste vybrali na prehľadávanie** v časti [Prehľadávané priečinky](settings.md#scan-folders), napríklad `Games\360`, v ktorých sa hľadá rovnako ako v `Games` a `Apps`.
- **Spustiteľné súbory, ktoré ste pridali** v [prehliadači súborov](settings.md#file-browser) tlačidlom Y, nech sú kdekoľvek, na polici, ktorú ste vybrali: **Hry** alebo **Aplikácie**. Súbor, ktorý už je v `Apps` alebo `Games`, sa presunie na vybranú policu. `default.xex` dostane názov podľa svojho priečinka, iný súbor `.xex` podľa seba a vedľa každého môžu byť [vlastné obrázky](#your-own-art-and-details).
- **Odkazy QuickBoot** sa zobrazia ako aplikácia alebo hra, ktorú spúšťajú; odkaz a priečinok, ktorý spúšťa, sa zobrazia raz.
- **Tituly, ktoré nemajú čo spustiť**, napríklad hra, z ktorej zostali len uložené hry alebo doplnky, sú skryté, kým ich nezobrazíte v možnostiach police.

Silverdash360 si pamätá, čo načítal, takže sa spúšťa rýchlo. Pri spustení zobrazí uloženú knižnicu a hľadá len to, čo spúšťa hry a aplikácie, a motívy, ako pribúdajú a ubúdajú; doplnky, aktualizácie a uložené hry titulu sa znova načítajú, keď otvoríte jeho stránku. **Obnoviť knižnicu** v nastaveniach znova načíta všetko.

Obaly a údaje z obchodu sa sťahujú na pozadí a ukladajú sa do priečinka `Data\Art`, takže potom sú k dispozícii aj bez internetu. Obal, pozadie, banner a dlaždica pochádzajú najprv z x360db, pokiaľ už nie sú uložené z Marketplace, a obal hry pre pôvodný Xbox, ktorý x360db nemá, z [xdb](https://github.com/xemu-project/xdb). Údaje z obchodu, teda popis, žáner, vývojár, vydavateľ a dátum vydania, pochádzajú tiež z x360db, alebo z Marketplace pre titul, ktorý x360db nemá; snímky obrazovky pochádzajú z Marketplace. Titul, ktorý nepozná ani jeden, dostane obal podľa svojho druhu so svojou ikonou alebo iniciálami.

## Vlastné obrázky a údaje { #your-own-art-and-details }

Hra alebo aplikácia uložená ako priečinok, teda `default.xex` (alebo vlastný súbor `.xex` aplikácie, napríklad `Aurora.xex`) v priečinku v `Apps` alebo `Games`, môže mať vlastné obrázky, názov a popis. Vedľa jej súboru `.xex` vytvorte priečinok s názvom `Silverdash360Art` s rovnakou štruktúrou, akú má priečinok titulu v [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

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

| Súbor | Čo to je | Veľkosť |
|---|---|---|
| `artwork\boxart.jpg` | Predná strana obalu na stránke titulu | 219 × 300 (alebo v tomto pomere) |
| `artwork\background.jpg` | Pozadie za stránkou titulu | 1280 × 720 |
| `artwork\icon.png` | Dlaždica na policiach | 64 × 64 alebo väčšia, štvorcová |
| `info.json` | Názov, popis, vydavateľ, vývojár, žáner a dátum vydania | |

Každý súbor je nepovinný a obrázky môžu byť priamo v `Silverdash360Art` namiesto v `artwork`. Obrázky sú vo formáte JPEG alebo PNG, každý najviac 8 MB. Priečinok titulu z x360db sa dá skopírovať tak, ako je: Silverdash360 číta jeho `info.json` a priečinok `artwork`.

`info.json` je vo formáte x360db: povinný je len `title` a všetko ostatné sa dá vynechať.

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

To, čo je v `Silverdash360Art`, má prednosť pred všetkým stiahnutým aj pred názvom a popisom zo súborov hry. Silverdash360 priečinok len číta a hra sa doň nikdy nepozerá, takže neprekáža vlastným súborom hry. Nový názov sa zobrazí, keď sa knižnica znova načíta, pri ďalšom spustení alebo cez **Obnoviť knižnicu**; obrázky sa zobrazia pri ďalšom zobrazení titulu.

## Obaly a zoznamy { #covers-and-lists }

Y prepína policu medzi obalmi, dvoma riadkami, ktoré sa posúvajú do strán, a zoznamom s veľkosťami a postupom v úspechoch. LT a RT sa posúvajú o obrazovku naraz.

Polica zoradená podľa názvu a dostatočne dlhá má pred titulmi každého písmena dlaždicu s písmenom. A na písmene zobrazí len písmená, aby sa dalo policou preskakovať; A na písmene znova zobrazí všetko, s týmto písmenom tam, kde bolo.

## Možnosti police { #the-shelfs-options }

BACK na polici otvorí jej možnosti. A zmení nastavenie, X ho vráti o krok späť a B je hotovo; polica sa hneď prispôsobí a možnosti si zapamätá:

| Možnosť | |
|---|---|
| **Zobraziť** | Nainštalované tituly (predvolené), jeden druh (Hry pre Xbox 360, Arcade, Indie a XNA, Demá, Pôvodný Xbox, Homebrew), nenainštalované tituly alebo všetko |
| **Uložené na** | Jedna jednotka alebo všetky |
| **Zoradiť podľa** | Názov, veľkosť alebo naposledy hrané |
| **Zobrazenie** | Obaly alebo zoznam |
| **Tlačidlo A** | Či A titul spustí, alebo zobrazí jeho podrobnosti; START urobí to druhé |

## Podrobnosti titulu { #a-titles-details }

Stránka titulu má jeho pozadie, popis z obchodu, vývojára, žáner a dátum vydania a dva zoznamy, medzi ktorými prepínajú LB a RB: **úspechy**, váš postup v ňom, keď ste prihlásení a hrali ste ho, a **obsah**, čo je preň uložené (hra, aktualizácie titulu, doplnky, uložené hry), s veľkosťami. **Hrať** ho spustí, s **Hrať z disku**, keď je jeho disk v mechanike, s **Hrať disk N** pre každý disk hry s viacerými diskami a s **Hrať verziu N** pre každú staršiu verziu hry uloženú vedľa najnovšej, ako to môže byť pri hrách Arcade; **Úspechy** a **Uložený obsah** prejdú na zoznamy. Titul bez úspechov, napríklad hra pre pôvodný Xbox alebo aplikácia, zoznam úspechov nemá.

**Premenovať** dá titulu vlastný názov pomocou klávesnice konzoly, ktorý odvtedy zobrazujú police, hľadanie a jeho stránka namiesto akéhokoľvek iného. **Použiť vlastný názov** vráti názov, ktorý mal. Názvy sa ukladajú do `Data\names.txt`.

| | |
|---|---|
| ![Úspechy](images/title-details.webp) | ![Uložený obsah](images/title-content.webp) |

## Disky { #discs }

Disk v mechanike je v riadku späť do hry na prvom mieste, s malým diskom na obale. Herný disk sa spustí; disk so súbormi sa otvorí v médiách; film na DVD, zvukové CD alebo disk pôvodného Xboxu sa prehrá vo vlastnom prehrávači konzoly. Hra s viacerými diskami má na svojej stránke **Hrať disk N** pre každý z nich. Y na domovskej stránke otvára a zatvára zásuvku.
