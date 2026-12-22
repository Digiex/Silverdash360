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

Ovládacie prvky, ktoré prichádzajú s platformou Silverlight, napríklad lišta prehrávača videa, sa riadia rovnakým jazykom, zo súborov `Microsoft.Xbox.Strings.<culture>.resources` runtimu. Runtime ich má v 18 jazykoch: dánčina, holandčina, angličtina, fínčina, francúzština (Francúzsko a Kanada), nemčina, taliančina, japončina, kórejčina, nórčina, poľština, portugalčina (Brazília), ruština, španielčina (Španielsko a Mexiko), švédčina a čínština (Hongkong). Ostatné nájdete v časti [Reťazce platformy](#the-platforms-strings).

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

Zostava vloží každý preklad do balíka sama (`.\tools\Build.ps1`) a vydania ich obsahujú, takže ich prinesie aj aktualizácia.

Pred odoslaním preklad skontrolujte:

```
python tools/strings.py check
```

Povie, keď má preklad kľúč, ktorý angličtina nemá, alebo reťazec s inými `{0}` než v angličtine, a koľko reťazcov je ešte po anglicky. Pre vývojárov tiež kontroluje, či je každý kľúč, ktorý kód používa, v `Strings.resx` a či sa každý, ktorý tam je, používa.

Preklad pošlite ako pull request (pozrite si [Prispievanie](contributing.md)) alebo ho priložte k issue.

## Reťazce platformy { #the-platforms-strings }

Ovládacie prvky platformy majú vlastné reťazce, súbory `Microsoft.Xbox.Strings.<culture>.resources` runtimu. Patria Microsoftu, sú z darcovskej aplikácie, takže nie sú v repozitári, ale ich preklady tam byť môžu: dajte ich do `src/Silverdash360/Strings/Microsoft.Xbox` ako `Microsoft.Xbox.Strings.<culture>.resx`, s jazykom a krajinou, napríklad `cs-cz` alebo `pt-pt`. Zostava ich vloží do balíka vedľa reťazcov runtimu a súbor pre kultúru, ktorú runtime má, má prednosť pred súborom runtimu.

Ak chcete začať z angličtiny runtimu, so zostaveným profilom runtimu:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Zapíše `Microsoft.Xbox.Strings.en-us.resx` do `src/Silverdash360/Strings/Microsoft.Xbox/base`, ktorý git ignoruje. Skopírujte ho z `base`, premenujte ho podľa kultúry a preložte. Kľúče končiace na `Runes`, písmená, ktoré ponúka vlastný ovládací prvok klávesnice platformy, nechajte ako písmená: pridajte k nim písmená svojho jazyka (`abcdefghijklmnopqrstuvwxyzåäö`).

Ovládacie prvky vyberajú najprv kultúru zobrazeného jazyka s krajinou konzoly (`pt-br` na brazílskej konzole), potom obvyklú kultúru jazyka (`fi-fi`) a potom `en-us`.

Ladiace reťazce platformy, správy výnimiek, ktoré vyvolávajú jej ovládacie prvky, zostávajú po anglicky. Runtime ich číta len z `Microsoft.Xbox.DebugStrings.resources` a nedovolí aplikácii vybrať pre ne iný jazyk. Zobrazujú sa len v záznamoch. `tools/strings.py sdk` ich tiež zapíše do `base`, ako `Microsoft.Xbox.DebugStrings.resx`, na čítanie.

## Kontrola, či je všetko preložené { #testing-that-everything-is-translated }

`tools/strings.py pseudo` zapíše testovací jazyk `qps`: každý reťazec po anglicky, v zátvorkách, s diakritikou. Text, ktorý sa na stránke zobrazí bez nich, nebol presunutý do reťazcov. Po zostave Debug:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

ho zapíše do balíka, aj s ovládacími prvkami platformy, takže ho `.\tools\Run.ps1 -Install` a `tools\deploy.py` vezmú so sebou; vyberte **Pseudo [qps]** v časti Nastavenia > **Jazyk**. `lang.state` ladiaceho servera povie, ktorý jazyk sa zobrazuje a koľko má reťazcov, a `lang.pick <code>` vyberie jeden pre ďalšie spustenie.

## Kontrola prekladu { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` zhotoví obrazovky prekladu v xenii, s testovacou knižnicou na policiach, a na každej skontroluje text, ktorý sa nezmestí: je širší ako miesto, ktoré má, takže je na okraji orezaný. Po zostave Debug:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Obrazovky dá vedľa seba, angličtinu ako prvú, do `index.html` vo svojom priečinku (`%TEMP%\silverdash-screenshots\review`), s každým textom, ktorý sa nezmestí, uvedeným pod jeho obrazovkou s kľúčom jeho reťazca, napríklad `Settings.FileBrowser.Detail`, a so všetkými hore. Takýto reťazec skráťte. `ui.clipped` ladiaceho servera robí rovnakú kontrolu na tom, čo je práve na obrazovke, aj na konzole, pre obrazovky, ktoré xenia nedokáže zobraziť, napríklad Nastavenia systému.

## Čínština, japončina a kórejčina { #chinese-japanese-and-korean }

Runtime Silverlight konzoly má písma pre japončinu a kórejčinu (Xbox JK) a tradičnú čínštinu (Xbox TC), ale nie pre zjednodušenú čínštinu. Silverdash360 zobrazuje zjednodušenú čínštinu písmom Noto Sans SC (SIL Open Font License), zúženým na znaky, ktoré používajú jeho reťazce, v `src/Silverdash360/Assets/Fonts`. Keď sa reťazce zjednodušenej čínštiny zmenia, vytvorte ho znova z Noto Sans SC (`ofl/notosanssc` v [Google Fonts](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` povie, keď má reťazec znak, ktorý písmo nemá.

## Preklad dokumentácie { #translating-the-docs }

Tieto stránky môžu byť aj v iných jazykoch: preklad stránky je vedľa nej, pomenovaný podľa jazyka, tak ako `docs/install.es.md` je `docs/install.md` po španielsky, zverejnený na `/es/install/`. Domov, Inštalácia a Aktualizácia sú v každom jazyku, v ktorom je aplikácia, so španielčinou a portugalčinou po jednej (čínština je tu `zh_TW` a `zh_CN`: motív webu prijíma v názve jazyka len písmená a `_`). Odkazy preloženej stránky nechajte rovnaké ako na anglickej stránke (`install.md`, `images/home.webp`): vedú na stránku v rovnakom jazyku, kde existuje, a na anglickú stránku, kde nie. To, čo je na obrazovke, pomenujte tak, ako to robí preklad aplikácie. Jazyk, ktorý web ešte nemá, sa pridá do `languages` pluginu `i18n` v `mkdocs.yml` s názvami jeho navigácie a slová motívu (Search docs, Previous, Next...) do `tools/docs_theme_words.json` pre jazyk, v ktorom ich motív nemá všetky.

Snímky obrazovky na preloženej stránke sú v jej jazyku: `images/home.es.webp` namiesto `images/home.webp`. `tools/Screenshots.ps1` ich zhotoví v xenii, s testovacou knižnicou na policiach, po zostave Debug:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
