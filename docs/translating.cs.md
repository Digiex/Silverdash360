# Překlady { #translating }

Silverdash360 se může zobrazovat v jakémkoli jazyce, pro který existuje překlad. Svůj text uchovává stejně jako vlastní aplikace konzole (například aplikace Viaplay): angličtina je zabudovaná v `Silverdash360.dll` a každý překlad je soubor `Strings.<language>.resources` vedle `default.xex`. Řetězec, který překlad ještě nemá, se zobrazí anglicky.

Má překlady do všech jazyků, které má vlastní dashboard Xboxu 360, a do sedmi dalších:

| | |
|---|---|
| Jazyky dashboardu | čínština (zjednodušená a tradiční), nizozemština, francouzština, němčina, italština, japonština, korejština, norština, polština, portugalština (Brazílie a Portugalsko), ruština, španělština (Latinská Amerika a Španělsko), švédština, turečtina |
| Další | čeština, dánština, finština, řečtina, maďarština, slovenština, ukrajinština |

Vznikly strojovým překladem, takže potřebují oko rodilého mluvčího: opravy jsou velmi vítány (viz [Vytvoření překladu](#making-a-translation)).

## Jaký jazyk se zobrazí { #which-language-is-shown }

Vybírá ho **Jazyk** v nastavení a na uvítací obrazovce. **Stejný jako konzole**, výchozí volba, ho vybírá stejně jako vlastní aplikace konzole:

1. Jazyk místního nastavení konzole, pro Švédsko a Norsko a pro země, v jejichž jazyce konzole nemá nabídky: švédština, norština, dánština, finština, řečtina, maďarština, slovenština nebo čeština, když je konzole nastavená na Švédsko, Norsko, Dánsko, Finsko, Řecko, Maďarsko, Slovensko nebo Českou republiku, ať je její jazyk jakýkoli. Konzole nemá Ukrajinu, takže ukrajinštinu vyberete v nastavení v části Jazyk.
2. Jazyk konzole s její zemí, například `pt-br` pro portugalštinu v Brazílii, pak samotný jazyk (`pt`).
3. Angličtina, když pro žádný z nich neexistuje překlad.

Výběr jiného jazyka znovu spustí Silverdash360 v něm. Vybraný jazyk se ukládá s ostatními nastaveními; když překlad už není k dispozici, použije se jazyk konzole.

Ovládací prvky, které přicházejí s platformou Silverlight, například lišta přehrávače videa, se řídí stejným jazykem, z `Microsoft.Xbox.Strings.<culture>.resources` runtimu. Runtime je má v 18 jazycích: dánština, nizozemština, angličtina, finština, francouzština (Francie a Kanada), němčina, italština, japonština, korejština, norština, polština, portugalština (Brazílie), ruština, španělština (Španělsko a Mexiko), švédština a čínština (Hongkong). Pro ostatní viz [Řetězce platformy](#the-platforms-strings).

## Vytvoření překladu { #making-a-translation }

Řetězce jsou v [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` je angličtina. Překlad je jeho kopie pojmenovaná podle jazyka:

1. Zkopírujte `Strings.resx` do `Strings.<code>.resx`, například `Strings.fi.resx`. Kód je kód jazyka, malými písmeny: `fi`, `de`, `pt-br`. Silverdash360 hledá tyto:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Jiný je potřeba přidat do `Known` v `src/Silverdash360/Core/Languages.cs`.

2. Přeložte každou `<value>` a hodnoty `name` nechte, jak jsou. `<comment>` každého řetězce říká, kde se zobrazuje, když to není zřejmé. Řetězce, které vynecháte, se zobrazí anglicky, takže překlad můžete dělat po částech.
3. `Language.Name` je název jazyka v něm samém, jak ho ukazuje seznam jazyků: `suomi`, `Deutsch` (s velkým písmenem jen tam, kde ho jazyk píše).

### Regionální varianty { #regional-variants }

Kde se jazyk mezi zeměmi liší, jeden soubor obsahuje celý jazyk a druhý, pojmenovaný podle země, jen to, co se v dané zemi říká jinak. Každý řetězec souboru země má přednost před souborem jazyka a soubor jazyka před angličtinou:

| Soubor | |
|---|---|
| `Strings.es.resx` | Španělština, jak ji píše Latinská Amerika |
| `Strings.es-es.resx` | Co se ve Španělsku říká jinak: `vídeo` místo `video` |
| `Strings.pt.resx` | Portugalština, jak ji píše Brazílie |
| `Strings.pt-pt.resx` | Co se v Portugalsku říká jinak: `ecrã` místo `tela`, `ficheiro` místo `arquivo` |

Konzole nastavená na zemi vybere její soubor, takže španělská konzole ve Španělsku zobrazí `es-es` přednostně před `es` a konzole v Mexiku nebo Argentině `es`. `Language.Name` každého souboru pojmenovává jeho variantu, jak je ukazuje seznam jazyků: `español (España)`, `español (Latinoamérica)`. Do souboru země dejte jen řetězce, které se liší, a jeho `Language.Name`; `tools/strings.py check` řekne, kolik jich má vlastních.

Co nechat, jak je:

- `{0}`, `{1}` a tak dále, vkládané hodnoty: název, velikost, počet. V rámci věty se mohou přesouvat.
- V legendách tlačítek dole na stránce (`A select   B back`) názvy tlačítek: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` a `BACK` a také `LEFT`, `RIGHT`, `UP` a `DOWN`, které se kreslí jako šipky. Po stisku klávesy nebo tlačítka dálkového ovladače se zobrazují jako tlačítka daného zařízení. Každá položka začíná svými tlačítky a položky oddělují tři mezery: `A valitse   B takaisin`. Věta, která uvádí tlačítko (`Press A to ...`), ze stejného důvodu ponechá jeho název jednou, jako samostatné slovo.
- `Controls.Keyboard.Letters` jsou klávesy klávesnice pro hledání, v pořadí, deset na řádek: písmena vašeho jazyka, pak číslice, například `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` pro finštinu nebo švédštinu. Hledání ignoruje diakritiku, takže obyčejná písmena najdou i názvy s diakritikou, a Y na stránce hledání otevře vlastní klávesnici konzole pro cokoli dalšího.
- `Format.Date` a `Format.DateTime` určují, jak se píše datum, ve vlastním formátu .NET: `dd.MM.yyyy` a `dd.MM.yyyy HH:mm` pro finštinu. Písmena pro části (`dd`, `MM`, `yyyy`, `HH`, `mm`) nechte a měňte pořadí a to, co je mezi nimi.

Řetězec pro počet má klíč pro každý tvar, který počet nabývá: v angličtině `.One` a `.Other` (`{0} title`, `{0} titles`). Jazyk může mít další:

| Jazyk | Tvary |
|---|---|
| Většina, například němčina, finština, švédština, španělština, evropská portugalština | `.One` (1), `.Other` |
| Francouzština, brazilská portugalština | `.One` (0 a 1), `.Other` |
| Japonština, korejština, čínština, turečtina | jen `.Other` |
| Polština | `.One` (1), `.Few` (2 až 4, 22 až 24...), `.Many` (ostatní) |
| Ruština, ukrajinština | `.One` (1, 21, 31...), `.Few` (2 až 4, 22 až 24...), `.Many` (ostatní) |
| Čeština, slovenština | `.One` (1), `.Few` (2 až 4), `.Other` |

Přidejte tvary, které váš jazyk potřebuje, například `Shelf.Titles.Few`; tvar, který jazyk nemá, použije `.Other`.

## Vyzkoušení { #trying-it }

Bez sestavování vytvoří `tools/strings.py` soubor, který Silverdash360 čte:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Zkopírujte `Strings.fi.resources`, který zapíše, do složky Silverdash360 v konzoli, vedle `default.xex` (například přes FTP), znovu spusťte Silverdash360 a vyberte jazyk v Nastavení > **Jazyk**.

Sestavení dá každý překlad do balíčku samo (`.\tools\Build.ps1`) a vydání je obsahují, takže je přinese i aktualizace.

Než překlad pošlete, zkontrolujte ho:

```
python tools/strings.py check
```

Řekne, když má překlad klíč, který angličtina nemá, nebo řetězec s jinými `{0}` než v angličtině, a kolik řetězců je ještě anglicky. Pro vývojáře také kontroluje, že každý klíč, který kód používá, je v `Strings.resx` a že každý klíč tam se používá.

Překlad pošlete jako pull request (viz [Přispívání](contributing.md)), nebo ho přiložte k issue.

## Řetězce platformy { #the-platforms-strings }

Ovládací prvky platformy mají vlastní řetězce, `Microsoft.Xbox.Strings.<culture>.resources` runtimu. Patří Microsoftu, pocházejí z dárcovské aplikace, takže v repozitáři nejsou, ale jejich překlady tam být mohou: dejte je do `src/Silverdash360/Strings/Microsoft.Xbox` jako `Microsoft.Xbox.Strings.<culture>.resx`, s jazykem a zemí, například `cs-cz` nebo `pt-pt`. Sestavení je dá do balíčku vedle těch z runtimu a překlad pro kulturu, kterou runtime má, má přednost před tím z runtimu.

Chcete-li začít z angličtiny runtimu, se sestaveným profilem runtimu:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Zapíše `Microsoft.Xbox.Strings.en-us.resx` do `src/Silverdash360/Strings/Microsoft.Xbox/base`, který git ignoruje. Zkopírujte ho z `base`, přejmenujte podle kultury a přeložte. Klíče končící na `Runes`, písmena, která nabízí vlastní ovládací prvek klávesnice platformy, nechte jako písmena: přidejte k nim písmena svého jazyka (`abcdefghijklmnopqrstuvwxyzåäö`).

Ovládací prvky vybírají kulturu zobrazeného jazyka nejdřív se zemí konzole (`pt-br` na brazilské konzoli), pak obvyklou kulturu jazyka (`fi-fi`), pak `en-us`.

Ladicí řetězce platformy, zprávy výjimek, které vyhazují její ovládací prvky, zůstávají anglicky. Runtime je čte jen z `Microsoft.Xbox.DebugStrings.resources` a nedovolí aplikaci vybrat pro ně jiný jazyk. Zobrazují se jen v protokolech. `tools/strings.py sdk` je také zapíše do `base`, jako `Microsoft.Xbox.DebugStrings.resx`, ke čtení.

## Test, že je vše přeloženo { #testing-that-everything-is-translated }

`tools/strings.py pseudo` zapíše testovací jazyk `qps`: každý řetězec anglicky, v závorkách, s diakritikou. Text, který se na stránce zobrazí bez nich, nebyl přesunut do řetězců. Po sestavení Debug:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

ho zapíše do balíčku, i s ovládacími prvky platformy, takže ho `.\tools\Run.ps1 -Install` a `tools\deploy.py` vezmou s sebou; vyberte **Pseudo [qps]** v Nastavení > **Jazyk**. `lang.state` ladicího serveru řekne, který jazyk se zobrazuje a kolik má řetězců, a `lang.pick <code>` jeden vybere pro příští spuštění.

## Kontrola překladu { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` pořídí obrazovky překladu v xenii, s testovací knihovnou na policích, a u každé zkontroluje text, který se nevejde: je širší než místo, které má, takže je na okraji oříznutý. Po sestavení Debug:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Obrazovky umístí vedle sebe, angličtinu první, do `index.html` ve své složce (`%TEMP%\silverdash-screenshots\review`), s každým textem, který se nevejde, uvedeným pod jeho obrazovkou a s klíčem jeho řetězce, například `Settings.FileBrowser.Detail`, a se všemi nahoře. Takový řetězec zkraťte. `ui.clipped` ladicího serveru provede stejnou kontrolu na tom, co je právě na obrazovce, i na konzoli, pro obrazovky, které xenia zobrazit nedokáže, například Nastavení systému.

## Čínština, japonština a korejština { #chinese-japanese-and-korean }

Runtime Silverlight konzole má písma pro japonštinu a korejštinu (Xbox JK) a tradiční čínštinu (Xbox TC), ale ne pro zjednodušenou čínštinu. Silverdash360 zobrazuje zjednodušenou čínštinu v písmu Noto Sans SC (SIL Open Font License), zmenšeném na znaky, které jeho řetězce používají, v `src/Silverdash360/Assets/Fonts`. Když se řetězce zjednodušené čínštiny změní, vytvořte ho znovu z Noto Sans SC (`ofl/notosanssc` v [Google Fonts](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` řekne, když má řetězec znak, který písmo nemá.

## Překlad dokumentace { #translating-the-docs }

Tyto stránky mohou být i v jiných jazycích: překlad stránky leží vedle ní, pojmenovaný podle jazyka, tak jako `docs/install.es.md` je `docs/install.md` ve španělštině, publikovaný na `/es/install/`. Domů, Instalace a Aktualizace jsou ve všech jazycích, ve kterých je aplikace, se španělštinou a portugalštinou po jedné (čínština je tu `zh_TW` a `zh_CN`: motiv webu přijímá v názvu jazyka jen písmena a `_`). Odkazy přeložené stránky nechte stejné jako na anglické stránce (`install.md`, `images/home.webp`): vedou na stránku ve stejném jazyce, kde existuje, a na anglickou stránku, kde ne. Co je na obrazovce, pojmenujte tak, jak to dělá překlad aplikace. Jazyk, který web ještě nemá, se přidá do `languages` pluginu `i18n` v `mkdocs.yml`, s názvy jeho navigace, a slova motivu (Search docs, Previous, Next...) do `tools/docs_theme_words.json` pro jazyk, pro který je motiv nemá všechna.

Snímky obrazovky na přeložené stránce jsou v jejím jazyce: `images/home.es.webp` místo `images/home.webp`. `tools/Screenshots.ps1` je pořídí v xenii, s testovací knihovnou na policích, po sestavení Debug:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
