# Vertalen { #translating }

Silverdash360 kan worden weergegeven in elke taal waarvoor een vertaling is. Het bewaart zijn tekst zoals de eigen apps van de console dat doen (die van Viaplay bijvoorbeeld): Engels is ingebouwd in `Silverdash360.dll`, en elke vertaling is een bestand `Strings.<language>.resources` naast `default.xex`. Een tekst die een vertaling nog niet heeft, wordt in het Engels weergegeven.

Het heeft vertalingen in elke taal die het eigen dashboard van de Xbox 360 heeft, en nog zeven:

| | |
|---|---|
| Die van het dashboard | Chinees (vereenvoudigd en traditioneel), Nederlands, Frans, Duits, Italiaans, Japans, Koreaans, Noors, Pools, Portugees (Brazilië en Portugal), Russisch, Spaans (Latijns-Amerika en Spanje), Zweeds, Turks |
| Meer | Tsjechisch, Deens, Fins, Grieks, Hongaars, Slowaaks, Oekraïens |

Ze zijn gemaakt met machinevertaling, dus ze hebben het oog van een moedertaalspreker nodig: correcties zijn van harte welkom (zie [Een vertaling maken](#making-a-translation)).

## Welke taal wordt weergegeven { #which-language-is-shown }

**Taal** in de instellingen, en op het welkomstscherm, kiest de taal. **Zelfde als de console**, de standaard, kiest hem zoals de eigen apps van de console dat doen:

1. De taal van de landinstelling van de console, voor Zweden en Noorwegen, en voor de landen in wier taal de console geen menu's heeft: Zweeds, Noors, Deens, Fins, Grieks, Hongaars, Slowaaks of Tsjechisch als de console is ingesteld op Zweden, Noorwegen, Denemarken, Finland, Griekenland, Hongarije, Slowakije of Tsjechië, wat de taal ervan ook is. De console kent geen Oekraïne, dus Oekraïens kies je bij Taal, in de instellingen.
2. De taal van de console met het land ervan, zoals `pt-br` voor Portugees in Brazilië, en daarna alleen de taal (`pt`).
3. Engels, als er voor geen van beide een vertaling is.

Een andere taal kiezen start Silverdash360 opnieuw in die taal. De gekozen taal wordt bewaard bij de andere instellingen; een vertaling die er niet meer is, valt terug op die van de console.

De bedieningselementen die bij het Silverlight-platform horen, zoals de balk van de videospeler, volgen dezelfde taal, uit `Microsoft.Xbox.Strings.<culture>.resources` van de runtime. De runtime heeft ze in 18 talen: Deens, Nederlands, Engels, Fins, Frans (Frankrijk en Canada), Duits, Italiaans, Japans, Koreaans, Noors, Pools, Portugees (Brazilië), Russisch, Spaans (Spanje en Mexico), Zweeds en Chinees (Hongkong). Zie [De teksten van het platform](#the-platforms-strings) voor andere.

## Een vertaling maken { #making-a-translation }

De teksten staan in [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` is Engels. Een vertaling is een kopie daarvan met de naam van de taal:

1. Kopieer `Strings.resx` naar `Strings.<code>.resx`, zoals `Strings.fi.resx`. De code is die van de taal, in kleine letters: `fi`, `de`, `pt-br`. Silverdash360 zoekt naar deze:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Een andere moet worden toegevoegd aan `Known` in `src/Silverdash360/Core/Languages.cs`.

2. Vertaal elke `<value>`, en laat de `name`s zoals ze zijn. De `<comment>` van elke tekst zegt waar die verschijnt, als dat niet vanzelf spreekt. Teksten die je weglaat, worden in het Engels weergegeven, dus een vertaling kan deel voor deel worden gemaakt.
3. `Language.Name` is de naam van de taal in die taal zelf, zoals de lijst met talen hem toont: `suomi`, `Deutsch` (met een hoofdletter alleen waar de taal er een schrijft).

### Regionale varianten { #regional-variants }

Waar een taal verschilt tussen landen, is het ene bestand de volledige taal en heeft een ander, met de naam van het land, alleen wat dat land anders zegt. Elke tekst uit het bestand van het land gaat voor die van de taal, en die van de taal voor het Engels:

| Bestand | |
|---|---|
| `Strings.es.resx` | Spaans, zoals Latijns-Amerika het schrijft |
| `Strings.es-es.resx` | Wat Spanje anders zegt: `vídeo` voor `video` |
| `Strings.pt.resx` | Portugees, zoals Brazilië het schrijft |
| `Strings.pt-pt.resx` | Wat Portugal anders zegt: `ecrã` voor `tela`, `ficheiro` voor `arquivo` |

Een console die op een land is ingesteld, kiest het bestand daarvan, dus een Spaanse console in Spanje toont `es-es` boven `es`, en een in Mexico of Argentinië `es`. De `Language.Name` van elk bestand noemt de variant, zoals de lijst met talen ze toont: `español (España)`, `español (Latinoamérica)`. Zet in het bestand van een land alleen de teksten die verschillen, en de `Language.Name` ervan; `tools/strings.py check` zegt hoeveel eigen teksten het heeft.

Wat je laat zoals het is:

- `{0}`, `{1}` enzovoort, de waarden die worden ingevuld: een naam, een grootte, een aantal. Ze mogen binnen de zin verschuiven.
- In de knoppenlegenda's onderaan een pagina (`A select   B back`) de namen van de knoppen: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` en `BACK`, en `LEFT`, `RIGHT`, `UP` en `DOWN`, die als pijlen worden getekend. Na een toets of een knop van een afstandsbediening worden ze getoond als die van dat apparaat. Elk item begint met zijn knoppen, en drie spaties scheiden de items: `A valitse   B takaisin`. Een zin die een knop noemt (`Press A to ...`), behoudt om dezelfde reden de naam één keer, als los woord.
- `Controls.Keyboard.Letters` zijn de toetsen van het zoektoetsenbord, op volgorde, tien per rij: de letters van je taal, en daarna de cijfers, zoals `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` voor Fins of Zweeds. Zoeken negeert accenten, dus gewone letters vinden ook namen met accenten, en Y op de zoekpagina opent het eigen toetsenbord van de console voor al het andere.
- `Format.Date` en `Format.DateTime` zijn hoe een datum wordt geschreven, in de aangepaste notatie van .NET: `dd.MM.yyyy` en `dd.MM.yyyy HH:mm` voor Fins. Laat de letters voor de delen (`dd`, `MM`, `yyyy`, `HH`, `mm`) staan en wijzig de volgorde en wat ertussen staat.

Een tekst voor een aantal heeft een sleutel voor elke vorm die het aantal aanneemt: `.One` en `.Other` in het Engels (`{0} title`, `{0} titles`). Een taal kan andere hebben:

| Taal | Vormen |
|---|---|
| De meeste, zoals Duits, Fins, Zweeds, Spaans, Europees Portugees | `.One` (1), `.Other` |
| Frans, Braziliaans Portugees | `.One` (0 en 1), `.Other` |
| Japans, Koreaans, Chinees, Turks | Alleen `.Other` |
| Pools | `.One` (1), `.Few` (2 tot 4, 22 tot 24...), `.Many` (de rest) |
| Russisch, Oekraïens | `.One` (1, 21, 31...), `.Few` (2 tot 4, 22 tot 24...), `.Many` (de rest) |
| Tsjechisch, Slowaaks | `.One` (1), `.Few` (2 tot 4), `.Other` |

Voeg de vormen toe die je taal nodig heeft, zoals `Shelf.Titles.Few`; een vorm die er niet is, gebruikt `.Other`.

## Uitproberen { #trying-it }

Zonder te bouwen maakt `tools/strings.py` het bestand dat Silverdash360 leest:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Kopieer het `Strings.fi.resources` dat het schrijft naar de map van Silverdash360 op de console, naast `default.xex` (via FTP bijvoorbeeld), start Silverdash360 opnieuw en kies de taal onder Instellingen > **Taal**.

Een build zet elke vertaling vanzelf in het pakket (`.\tools\Build.ps1`), en releases hebben ze, dus een update brengt ze ook mee.

Controleer een vertaling voordat je die instuurt:

```
python tools/strings.py check
```

Het zegt wanneer een vertaling een sleutel heeft die het Engels niet heeft, of een tekst met andere `{0}`'s dan het Engels, en hoeveel teksten nog in het Engels zijn. Voor ontwikkelaars controleert het ook of elke sleutel die de code gebruikt in `Strings.resx` staat, en of elke sleutel daar wordt gebruikt.

Stuur een vertaling in als pull request (zie [Bijdragen](contributing.md)), of voeg hem toe aan een issue.

## De teksten van het platform { #the-platforms-strings }

De bedieningselementen van het platform hebben hun eigen teksten, `Microsoft.Xbox.Strings.<culture>.resources` van de runtime. Ze zijn van Microsoft, uit de donor-app, dus ze staan niet in de repository, maar vertalingen ervan mogen er wel in: zet ze in `src/Silverdash360/Strings/Microsoft.Xbox` als `Microsoft.Xbox.Strings.<culture>.resx`, met een taal en een land, zoals `cs-cz` of `pt-pt`. De build zet ze in het pakket naast die van de runtime, en een vertaling voor een cultuur die de runtime heeft, gaat voor die van de runtime.

Om er een te beginnen vanuit het Engels van de runtime, met je runtimeprofiel gebouwd:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Het schrijft `Microsoft.Xbox.Strings.en-us.resx` naar `src/Silverdash360/Strings/Microsoft.Xbox/base`, dat git negeert. Kopieer het uit `base`, geef het de naam van de cultuur en vertaal het. Laat de sleutels die eindigen op `Runes`, de letters die het eigen toetsenbord van het platform aanbiedt, als letters staan: voeg die van je taal eraan toe (`abcdefghijklmnopqrstuvwxyzåäö`).

De bedieningselementen kiezen de cultuur van de weergegeven taal met eerst het land van de console (`pt-br` op een Braziliaanse console), daarna de gebruikelijke cultuur van de taal (`fi-fi`), en daarna `en-us`.

De debugteksten van het platform, de meldingen van de uitzonderingen die de bedieningselementen opwerpen, blijven in het Engels. De runtime leest ze alleen uit `Microsoft.Xbox.DebugStrings.resources`, en laat een app er geen andere taal voor kiezen. Ze verschijnen alleen in logboeken. `tools/strings.py sdk` schrijft ze ook naar `base`, als `Microsoft.Xbox.DebugStrings.resx`, om te lezen.

## Testen of alles is vertaald { #testing-that-everything-is-translated }

`tools/strings.py pseudo` schrijft een testtaal, `qps`: elke tekst in het Engels, tussen haken, met accenten. Tekst die zonder die tekens op een pagina verschijnt, is niet naar de teksten verplaatst. Na een Debug-build:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

schrijft het die naar het pakket, met de bedieningselementen van het platform erin, zodat `.\tools\Run.ps1 -Install` en `tools\deploy.py` hem meenemen; kies **Pseudo [qps]** onder Instellingen > **Taal**. `lang.state` van de debugserver zegt welke taal wordt weergegeven en hoeveel teksten die heeft, en `lang.pick <code>` kiest er een voor de volgende start.

## Een vertaling nakijken { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` maakt de schermen van een vertaling in xenia, met de testbibliotheek op de planken, en controleert op elk scherm of er tekst is die niet past: breder dan de ruimte die hij heeft, zodat hij aan de rand wordt afgekapt. Na een Debug-build:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Het zet de schermen naast elkaar, Engels eerst, in `index.html` in zijn map (`%TEMP%\silverdash-screenshots\review`), met elke tekst die niet past onder zijn scherm en de sleutel van de tekst, zoals `Settings.FileBrowser.Detail`, en ze allemaal bovenaan. Maak zo'n tekst korter. `ui.clipped` van de debugserver doet dezelfde controle op wat er op het scherm staat, ook op een console, voor de schermen die xenia niet kan tonen, zoals Systeeminstellingen.

## Chinees, Japans en Koreaans { #chinese-japanese-and-korean }

De Silverlight-runtime van de console heeft lettertypen voor Japans en Koreaans (Xbox JK) en traditioneel Chinees (Xbox TC), maar niet voor vereenvoudigd Chinees. Silverdash360 toont vereenvoudigd Chinees in Noto Sans SC (SIL Open Font License), ingekort tot de tekens die de teksten gebruiken, in `src/Silverdash360/Assets/Fonts`. Maak het opnieuw van Noto Sans SC (`ofl/notosanssc` in [Google Fonts](https://github.com/google/fonts)) nadat de teksten in vereenvoudigd Chinees zijn gewijzigd:

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` zegt wanneer een tekst een teken heeft dat het lettertype niet heeft.

## De documentatie vertalen { #translating-the-docs }

Deze pagina's kunnen ook in andere talen zijn: een vertaling van een pagina staat ernaast, met de naam van de taal, zoals `docs/install.es.md` `docs/install.md` in het Spaans is, gepubliceerd op `/es/install/`. Home, Installeren en Bijwerken zijn er in elke taal van de app, met Spaans en Portugees elk als één taal (Chinees is hier `zh_TW` en `zh_CN`: het thema van de site neemt alleen letters en `_` in de naam van een taal). Houd de links van een vertaalde pagina zoals die van de Engelse pagina (`install.md`, `images/home.webp`): ze gaan naar de pagina in dezelfde taal waar die er is, en naar de Engelse pagina waar die er niet is. Noem wat op het scherm staat zoals de vertaling van de app het noemt. Een taal die de site nog niet heeft, wordt toegevoegd aan de `languages` van de plugin `i18n` in `mkdocs.yml`, met de namen voor de navigatie, en de woorden van het thema (Search docs, Previous, Next...) aan `tools/docs_theme_words.json` voor een taal waarin het thema ze niet allemaal heeft.

De schermafbeeldingen op een vertaalde pagina zijn in de taal ervan: `images/home.es.webp` in plaats van `images/home.webp`. `tools/Screenshots.ps1` maakt ze in xenia, met de testbibliotheek op de planken, na een Debug-build:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
