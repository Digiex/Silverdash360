# Preklad { #translating }

Silverdash360 sa dá zobraziť v ktoromkoľvek jazyku, pre ktorý existuje preklad. Svoje texty uchováva tak ako vlastné aplikácie konzoly (napríklad Viaplay): angličtina je zabudovaná v `Silverdash360.dll` a každý preklad je súbor `Strings.<language>.resources` vedľa `default.xex`. Reťazec, ktorý preklad ešte nemá, sa zobrazí po anglicky.

Má preklady do všetkých jazykov, v ktorých je vlastný dashboard Xbox 360, a do siedmich ďalších:

| | |
|---|---|
| Jazyky dashboardu | Čínština (zjednodušená a tradičná), holandčina, francúzština, nemčina, taliančina, japončina, kórejčina, nórčina, poľština, portugalčina (Brazília a Portugalsko), ruština, španielčina (Latinská Amerika a Španielsko), švédčina, turečtina |
| Ďalšie | Čeština, dánčina, fínčina, gréčtina, maďarčina, slovenčina, ukrajinčina |

Vznikli strojovým prekladom, takže by ich mal skontrolovať rodený hovoriaci: opravy sú veľmi vítané (pozrite si [Vytvorenie prekladu](#making-a-translation)).

## Ktorý jazyk sa zobrazí { #which-language-is-shown }

Vyberá ho **Jazyk** v nastaveniach a na uvítacej obrazovke. **Rovnaký ako konzola**, predvolená voľba, ho vyberá tak ako vlastné aplikácie konzoly:

1. Jazyk miestneho nastavenia konzoly pre Švédsko a Nórsko a pre krajiny, v ktorých jazyku konzola nemá ponuky: švédčina, nórčina, dánčina, fínčina, gréčtina, maďarčina, slovenčina alebo čeština, keď je konzola nastavená na Švédsko, Nórsko, Dánsko, Fínsko, Grécko, Maďarsko, Slovensko alebo Českú republiku, bez ohľadu na jej jazyk. Konzola nemá Ukrajinu, takže ukrajinčina sa vyberá v časti Jazyk v nastaveniach.
2. Jazyk konzoly s jej krajinou, napríklad `pt-br` pre portugalčinu v Brazílii, potom samotný jazyk (`pt`).
3. Angličtina, keď nie je preklad pre žiadny z nich.

Výber iného jazyka znova spustí Silverdash360 v ňom. Vybraný jazyk sa ukladá s ostatnými nastaveniami; preklad, ktorý už neexistuje, sa vráti k jazyku konzoly.

## Vytvorenie prekladu { #making-a-translation }

Reťazce sú v [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` je angličtina. Preklad je jeho kópia pomenovaná podľa jazyka:

1. Skopírujte `Strings.resx` do `Strings.<code>.resx`, napríklad `Strings.fi.resx`. Kód je kód jazyka, malými písmenami: `fi`, `de`, `pt-br`. Silverdash360 hľadá tieto:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Iný treba pridať do `Known` v `src/Silverdash360/Core/Languages.cs`.

2. Preložte každú `<value>` a hodnoty `name` nechajte, ako sú. `<comment>` každého reťazca hovorí, kde sa zobrazuje, keď to nie je zrejmé. Vynechané reťazce sa zobrazia po anglicky, takže preklad sa dá robiť po častiach.
3. `Language.Name` je vlastný názov jazyka, ako ho zobrazuje zoznam jazykov: `suomi`, `Deutsch` (s veľkým písmenom len tam, kde ho jazyk píše).

### Regionálne varianty { #regional-variants }

Kde sa jazyk v jednotlivých krajinách líši, jeden súbor obsahuje celý jazyk a ďalší, pomenovaný podľa krajiny, len to, čo daná krajina hovorí inak. Každý reťazec zo súboru krajiny má prednosť pred reťazcom jazyka a reťazec jazyka pred angličtinou:

| Súbor | |
|---|---|
| `Strings.es.resx` | Španielčina, ako ju píše Latinská Amerika |
| `Strings.es-es.resx` | Čo Španielsko hovorí inak: `vídeo` namiesto `video` |
| `Strings.pt.resx` | Portugalčina, ako ju píše Brazília |
| `Strings.pt-pt.resx` | Čo Portugalsko hovorí inak: `ecrã` namiesto `tela`, `ficheiro` namiesto `arquivo` |

Konzola nastavená na krajinu vyberie jej súbor, takže španielska konzola v Španielsku zobrazí `es-es` nad `es` a konzola v Mexiku alebo Argentíne `es`. `Language.Name` každého súboru pomenúva jeho variant, ako ich zobrazuje zoznam jazykov: `español (España)`, `español (Latinoamérica)`. Do súboru krajiny dajte len reťazce, ktoré sa líšia, a jeho `Language.Name`; `tools/strings.py check` povie, koľko vlastných reťazcov má.

Čo treba nechať, ako je:

- `{0}`, `{1}` a tak ďalej, vkladané hodnoty: názov, veľkosť, počet. V rámci vety sa môžu presúvať.
- V legendách tlačidiel v dolnej časti stránky (`A select   B back`) názvy tlačidiel: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` a `BACK` a tiež `LEFT`, `RIGHT`, `UP` a `DOWN`, ktoré sa kreslia ako šípky. Po stlačení klávesu alebo tlačidla diaľkového ovládača sa zobrazujú ako tlačidlá daného zariadenia. Každá položka začína svojimi tlačidlami a položky oddeľujú tri medzery: `A valitse   B takaisin`. Veta, ktorá uvádza tlačidlo (`Press A to ...`), z rovnakého dôvodu ponechá jeho názov raz, ako samostatné slovo.
- `Controls.Keyboard.Letters` sú klávesy klávesnice hľadania, v poradí, desať v riadku: písmená vášho jazyka a potom číslice, napríklad `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` pre fínčinu alebo švédčinu. Hľadanie ignoruje diakritiku, takže písmená bez diakritiky nájdu aj názvy s diakritikou, a Y na stránke hľadania otvorí vlastnú klávesnicu konzoly na všetko ostatné.
- `Format.Date` a `Format.DateTime` určujú, ako sa píše dátum, vo vlastnom formáte .NET: `dd.MM.yyyy` a `dd.MM.yyyy HH:mm` pre fínčinu. Písmená pre časti (`dd`, `MM`, `yyyy`, `HH`, `mm`) nechajte a meňte ich poradie a to, čo je medzi nimi.

Reťazec s počtom má kľúč pre každý tvar, ktorý počet nadobúda: v angličtine `.One` a `.Other` (`{0} title`, `{0} titles`). Jazyk môže mať aj iné:

| Jazyk | Tvary |
|---|---|
| Väčšina, napríklad nemčina, fínčina, švédčina, španielčina, európska portugalčina | `.One` (1), `.Other` |
| Francúzština, brazílska portugalčina | `.One` (0 a 1), `.Other` |
| Japončina, kórejčina, čínština, turečtina | Len `.Other` |
| Poľština | `.One` (1), `.Few` (2 až 4, 22 až 24...), `.Many` (ostatné) |
| Ruština, ukrajinčina | `.One` (1, 21, 31...), `.Few` (2 až 4, 22 až 24...), `.Many` (ostatné) |
| Čeština, slovenčina | `.One` (1), `.Few` (2 až 4), `.Other` |

Pridajte tvary, ktoré váš jazyk potrebuje, napríklad `Shelf.Titles.Few`; tvar, ktorý nemá, použije `.Other`.

## Vyskúšanie { #trying-it }

Bez zostavovania vytvorí `tools/strings.py` súbor, ktorý Silverdash360 číta:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Skopírujte `Strings.fi.resources`, ktorý zapíše, do priečinka Silverdash360 v konzole, vedľa `default.xex` (napríklad cez FTP), znova spustite Silverdash360 a vyberte jazyk v časti Nastavenia > **Jazyk**.

Zostava vloží každý preklad do balíka sama a vydania ich obsahujú, takže ich prinesie aj aktualizácia.

Pred odoslaním preklad skontrolujte:

```
python tools/strings.py check
```

Povie, keď má preklad kľúč, ktorý angličtina nemá, alebo reťazec s inými `{0}` než v angličtine, a koľko reťazcov je ešte po anglicky. Pre vývojárov tiež kontroluje, či je každý kľúč, ktorý kód používa, v `Strings.resx` a či sa každý, ktorý tam je, používa.

Preklad pošlite ako pull request (pozrite si [Prispievanie](contributing.md)) alebo ho priložte k issue.

## Kontrola, či je všetko preložené { #testing-that-everything-is-translated }

`tools/strings.py pseudo` zapíše testovací jazyk `qps`: každý reťazec po anglicky, v zátvorkách, s diakritikou. Text, ktorý sa na stránke zobrazí bez nich, nebol presunutý do reťazcov. Po zostavení:

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

ho zapíše do balíka, takže ho `tools\deploy.py` vezme so sebou; vyberte **Pseudo [qps]** v časti Nastavenia > **Jazyk**. `lang.state` ladiaceho servera povie, ktorý jazyk sa zobrazuje a koľko má reťazcov, a `lang.pick <code>` vyberie jeden pre ďalšie spustenie.

## Kontrola prekladu { #reviewing-a-translation }

Prejdite stránky v danom jazyku, na konzole alebo v xenii, a hľadajte text, ktorý sa nezmestí: je širší ako miesto, ktoré má, takže je na okraji orezaný. Najmenej miesta majú nastavenia, legendy tlačidiel a tlačidlá. Takýto reťazec skráťte. `tools/screenshot.py` uloží to, čo je na obrazovke, ako PNG, z dashboardu so zapnutým ladiacim serverom:

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Čínština, japončina a kórejčina { #chinese-japanese-and-korean }

Silverdash360 má vlastné písma, všetky pod licenciou SIL Open Font License, v `src/Silverdash360/Assets/Fonts/Avalonia`: Noto Sans pre latinku, gréčtinu a cyriliku a Noto Sans SC, TC, JP a KR pre zjednodušenú a tradičnú čínštinu, japončinu a kórejčinu. Sú zúžené na znaky, ktoré používajú ich reťazce, a na najbežnejšie znaky každého jazyka, kvôli názvom hier. Keď v reťazcoch pribudnú znaky, vytvorte ich znova z písem v [Google Fonts](https://github.com/google/fonts), ktoré uvádza `tools/avalonia_fonts.py`, uložených vo vlastnom priečinku:

```
python tools/avalonia_fonts.py <folder>
```

`tools/strings.py check` povie, keď má reťazec znak, ktorý písma nemajú.

## Preklad dokumentácie { #translating-the-docs }

Tieto stránky môžu byť aj v iných jazykoch: preklad stránky je vedľa nej, pomenovaný podľa jazyka, tak ako `docs/install.es.md` je `docs/install.md` po španielsky, zverejnený na `/es/install/`. Všetky stránky okrem stránok Obchod a Na PC sú v každom jazyku, v ktorom je aplikácia, so španielčinou a portugalčinou po jednej (čínština je tu `zh_TW` a `zh_CN`: motív webu prijíma v názve jazyka len písmená a `_`). Odkazy preloženej stránky nechajte rovnaké ako na anglickej stránke (`install.md`, `images/home.webp`): vedú na stránku v rovnakom jazyku, kde existuje, a na anglickú stránku, kde nie. To, čo je na obrazovke, pomenujte tak, ako to robí preklad aplikácie. Jazyk, ktorý web ešte nemá, sa pridá do `languages` pluginu `i18n` v `mkdocs.yml` s názvami jeho navigácie a slová motívu (Search docs, Previous, Next...) do `tools/docs_theme_words.json` pre jazyk, v ktorom ich motív nemá všetky.

Snímky obrazovky na preloženej stránke sú v jej jazyku: `images/home.es.webp` namiesto `images/home.webp`. `tools/docs_screenshots.py` ich zhotoví zo spusteného dashboardu so zapnutým ladiacim serverom, s [testovacou knižnicou](development.md#the-test-library) na policiach:

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
