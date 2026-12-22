# Översätta { #translating }

Silverdash360 kan visas på alla språk som det finns en översättning till. Den sparar sin text som konsolens egna appar gör (Viaplays, till exempel): engelska är inbyggt i `Silverdash360.dll`, och varje översättning är en fil `Strings.<language>.resources` bredvid `default.xex`. En sträng som en översättning inte har än visas på engelska.

Den har översättningar till alla språk som Xbox 360:s egen dashboard har, och sju till:

| | |
|---|---|
| Dashboardens | Kinesiska (förenklad och traditionell), nederländska, franska, tyska, italienska, japanska, koreanska, norska, polska, portugisiska (Brasilien och Portugal), ryska, spanska (Latinamerika och Spanien), svenska, turkiska |
| Fler | Tjeckiska, danska, finska, grekiska, ungerska, slovakiska, ukrainska |

De gjordes med maskinöversättning, så de behöver granskas av någon som har språket som modersmål: rättningar är mycket välkomna (se [Göra en översättning](#making-a-translation)).

## Vilket språk som visas { #which-language-is-shown }

**Språk** i inställningarna, och på välkomstskärmen, väljer det. **Samma som konsolen**, standardvalet, väljer det som konsolens egna appar gör:

1. Språket för konsolens språkversion, för Sverige och Norge, och för länderna vars språk konsolen inte har menyer på: svenska, norska, danska, finska, grekiska, ungerska, slovakiska eller tjeckiska när konsolen är inställd på Sverige, Norge, Danmark, Finland, Grekland, Ungern, Slovakien eller Tjeckien, oavsett dess språk. Konsolen har inget Ukraina, så ukrainska väljs under Språk i inställningarna.
2. Konsolens språk med dess land, till exempel `pt-br` för portugisiska i Brasilien, sedan bara språket (`pt`).
3. Engelska, när det inte finns någon översättning till något av dem.

Om du väljer ett annat språk startar Silverdash360 om på det. Det valda språket sparas med de andra inställningarna; en översättning som inte längre finns faller tillbaka på konsolens.

Kontrollerna som följer med Silverlight-plattformen, till exempel videospelarens fält, följer samma språk, från runtimens `Microsoft.Xbox.Strings.<culture>.resources`. Runtimen har dem på 18 språk: danska, nederländska, engelska, finska, franska (Frankrike och Kanada), tyska, italienska, japanska, koreanska, norska, polska, portugisiska (Brasilien), ryska, spanska (Spanien och Mexiko), svenska och kinesiska (Hongkong). Se [Plattformens strängar](#the-platforms-strings) för andra.

## Göra en översättning { #making-a-translation }

Strängarna finns i [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` är engelska. En översättning är en kopia av den, namngiven efter sitt språk:

1. Kopiera `Strings.resx` till `Strings.<code>.resx`, till exempel `Strings.fi.resx`. Koden är språkets, med gemener: `fi`, `de`, `pt-br`. Silverdash360 letar efter de här:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Ett annat behöver läggas till i `Known` i `src/Silverdash360/Core/Languages.cs`.

2. Översätt varje `<value>`, och låt `name`-attributen vara som de är. Varje strängs `<comment>` säger var den visas, när det inte är uppenbart. Strängar du utelämnar visas på engelska, så en översättning kan göras en del i taget.
3. `Language.Name` är språkets namn på sig själv, som språklistan visar det: `suomi`, `Deutsch` (med stor bokstav bara där språket skriver en).

### Regionala varianter { #regional-variants }

Där ett språk skiljer sig mellan länder är en fil språket i sin helhet och en annan, namngiven efter sitt land, har bara det som det landet säger annorlunda. Varje sträng i landets fil går före språkets, och språkets före engelska:

| Fil | |
|---|---|
| `Strings.es.resx` | Spanska, som Latinamerika skriver det |
| `Strings.es-es.resx` | Det som Spanien säger annorlunda: `vídeo` för `video` |
| `Strings.pt.resx` | Portugisiska, som Brasilien skriver det |
| `Strings.pt-pt.resx` | Det som Portugal säger annorlunda: `ecrã` för `tela`, `ficheiro` för `arquivo` |

En konsol som är inställd på ett land väljer dess fil, så en spansk konsol i Spanien visar `es-es` över `es`, och en i Mexiko eller Argentina `es`. Varje fils `Language.Name` namnger dess variant, som språklistan visar dem: `español (España)`, `español (Latinoamérica)`. Lägg bara in de strängar som skiljer sig i ett lands fil, och dess `Language.Name`; `tools/strings.py check` säger hur många egna den har.

Det här ska vara som det är:

- `{0}`, `{1}` och så vidare, värdena som sätts in: ett namn, en storlek, ett antal. De kan flyttas inom meningen.
- I knappförklaringarna längst ned på en sida (`A select   B back`), knapparnas namn: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` och `BACK`, samt `LEFT`, `RIGHT`, `UP` och `DOWN`, som ritas som pilar. Efter en tangent eller en knapp på en fjärrkontroll visas de som den enhetens. Varje del börjar med sina knappar, och tre mellanslag skiljer delarna åt: `A valitse   B takaisin`. En mening som nämner en knapp (`Press A to ...`) behåller namnet en gång, som ett eget ord, av samma skäl.
- `Controls.Keyboard.Letters` är sökningens tangentbordstangenter, i ordning, tio per rad: ditt språks bokstäver, sedan siffrorna, till exempel `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` för finska eller svenska. Sökningen bortser från accenter, så vanliga bokstäver hittar också namn med accenter, och Y på söksidan öppnar konsolens eget tangentbord för allt annat.
- `Format.Date` och `Format.DateTime` är hur ett datum skrivs, i .NET:s anpassade format: `dd.MM.yyyy` och `dd.MM.yyyy HH:mm` för finska. Låt bokstäverna för delarna (`dd`, `MM`, `yyyy`, `HH`, `mm`) vara och ändra ordningen och det som står mellan dem.

En sträng för ett antal har en nyckel för varje form som antalet tar: `.One` och `.Other` på engelska (`{0} title`, `{0} titles`). Ett språk kan ha andra:

| Språk | Former |
|---|---|
| De flesta, till exempel tyska, finska, svenska, spanska, europeisk portugisiska | `.One` (1), `.Other` |
| Franska, brasiliansk portugisiska | `.One` (0 och 1), `.Other` |
| Japanska, koreanska, kinesiska, turkiska | Bara `.Other` |
| Polska | `.One` (1), `.Few` (2 till 4, 22 till 24...), `.Many` (resten) |
| Ryska, ukrainska | `.One` (1, 21, 31...), `.Few` (2 till 4, 22 till 24...), `.Many` (resten) |
| Tjeckiska, slovakiska | `.One` (1), `.Few` (2 till 4), `.Other` |

Lägg till de former ditt språk behöver, till exempel `Shelf.Titles.Few`; en som det inte har använder `.Other`.

## Prova den { #trying-it }

Utan att bygga gör `tools/strings.py` filen som Silverdash360 läser:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Kopiera `Strings.fi.resources` som den skriver till Silverdash360:s mapp på konsolen, bredvid `default.xex` (via FTP, till exempel), starta om Silverdash360 och välj språket under Inställningar > **Språk**.

Ett bygge lägger alla översättningar i paketet av sig självt (`.\tools\Build.ps1`), och versionerna har dem, så en uppdatering tar med dem också.

Kontrollera en översättning innan du skickar in den:

```
python tools/strings.py check
```

Den säger när en översättning har en nyckel som engelska inte har, eller en sträng med andra `{0}` än engelskans, och hur många strängar som fortfarande är på engelska. För utvecklare kontrollerar den också att varje nyckel som koden använder finns i `Strings.resx`, och att varje nyckel där används.

Skicka en översättning som en pull request (se [Bidra](contributing.md)), eller bifoga den till ett ärende.

## Plattformens strängar { #the-platforms-strings }

Plattformens kontroller har sina egna strängar, runtimens `Microsoft.Xbox.Strings.<culture>.resources`. De är Microsofts, från donatorappen, så de finns inte i kodförrådet, men översättningar av dem kan finnas där: lägg dem i `src/Silverdash360/Strings/Microsoft.Xbox` som `Microsoft.Xbox.Strings.<culture>.resx`, med ett språk och ett land, till exempel `cs-cz` eller `pt-pt`. Bygget lägger dem i paketet bredvid runtimens, och en för en kultur som runtimen har går före runtimens.

För att börja en från runtimens engelska, med din runtimeprofil byggd:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Den skriver `Microsoft.Xbox.Strings.en-us.resx` till `src/Silverdash360/Strings/Microsoft.Xbox/base`, som git ignorerar. Kopiera ut den från `base`, byt namn på den efter kulturen och översätt den. Låt nycklarna som slutar på `Runes`, bokstäverna som plattformens egen tangentbordskontroll erbjuder, vara bokstäver: lägg till ditt språks (`abcdefghijklmnopqrstuvwxyzåäö`).

Kontrollerna väljer först kulturen för språket som visas med konsolens land (`pt-br` på en brasiliansk konsol), sedan språkets vanliga (`fi-fi`), sedan `en-us`.

Plattformens felsökningssträngar, meddelandena i undantagen som dess kontroller kastar, förblir på engelska. Runtimen läser dem bara från `Microsoft.Xbox.DebugStrings.resources`, och låter inte en app välja ett annat språk för dem. De visas bara i loggar. `tools/strings.py sdk` skriver dem också till `base`, som `Microsoft.Xbox.DebugStrings.resx`, att läsa.

## Testa att allt är översatt { #testing-that-everything-is-translated }

`tools/strings.py pseudo` skriver ett testspråk, `qps`: varje sträng på engelska, inom hakparenteser, med accenter. Text som visas utan dem på en sida har inte flyttats in bland strängarna. Efter ett Debug-bygge:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

skriver den till paketet, med plattformens kontroller i det också, så att `.\tools\Run.ps1 -Install` och `tools\deploy.py` tar med den; välj **Pseudo [qps]** under Inställningar > **Språk**. Felsökningsserverns `lang.state` säger vilket språk som visas och hur många strängar det har, och `lang.pick <code>` väljer ett till nästa start.

## Granska en översättning { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` tar en översättnings skärmar i xenia, med testbiblioteket på hyllorna, och kontrollerar var och en efter text som inte får plats: bredare än utrymmet den har, så att den klipps av vid kanten. Efter ett Debug-bygge:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Den lägger skärmarna sida vid sida, engelska först, i `index.html` i sin mapp (`%TEMP%\silverdash-screenshots\review`), med varje text som inte får plats listad under sin skärm och sin strängs nyckel, till exempel `Settings.FileBrowser.Detail`, och alla överst. Gör en sådan sträng kortare. Felsökningsserverns `ui.clipped` gör samma kontroll på det som finns på skärmen, även på en konsol, för de skärmar som xenia inte kan visa, till exempel Systeminställningar.

## Kinesiska, japanska och koreanska { #chinese-japanese-and-korean }

Konsolens Silverlight-runtime har teckensnitt för japanska och koreanska (Xbox JK) och traditionell kinesiska (Xbox TC), men inte för förenklad kinesiska. Silverdash360 visar förenklad kinesiska i Noto Sans SC (SIL Open Font License), nedskuret till de tecken som dess strängar använder, i `src/Silverdash360/Assets/Fonts`. När de förenklade kinesiska strängarna har ändrats, gör det igen från Noto Sans SC (`ofl/notosanssc` i [Google Fonts](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` säger när en sträng har ett tecken som teckensnittet inte har.

## Översätta dokumentationen { #translating-the-docs }

De här sidorna kan också finnas på andra språk: en översättning av en sida ligger bredvid den, namngiven efter sitt språk, som `docs/install.es.md` är `docs/install.md` på spanska, publicerad på `/es/install/`. Start, Installation och Uppdatering finns på alla språk som appen har, med spanska och portugisiska som ett var (kinesiska är `zh_TW` och `zh_CN` här: webbplatsens tema tar bara bokstäver och `_` i ett språks namn). Behåll en översatt sidas länkar som den engelska sidans (`install.md`, `images/home.webp`): de går till sidan på samma språk där det finns en, och till den engelska sidan där det inte gör det. Namnge det som syns på skärmen som appens översättning gör. Ett språk som webbplatsen inte har än läggs till i `languages` för pluginen `i18n` i `mkdocs.yml`, med navigeringens namn, och temats ord (Search docs, Previous, Next...) i `tools/docs_theme_words.json` för ett språk som temat inte har alla på.

Skärmbilderna på en översatt sida är på dess språk: `images/home.es.webp` i stället för `images/home.webp`. `tools/Screenshots.ps1` tar dem i xenia, med testbiblioteket på hyllorna, efter ett Debug-bygge:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
