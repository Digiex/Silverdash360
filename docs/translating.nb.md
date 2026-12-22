# Oversette { #translating }

Silverdash360 kan vises på alle språk det finnes en oversettelse til. Det lagrer teksten sin slik konsollens egne apper gjør (Viaplay, for eksempel): engelsk er bygget inn i `Silverdash360.dll`, og hver oversettelse er en fil `Strings.<language>.resources` ved siden av `default.xex`. En streng som en oversettelse ikke har ennå, vises på engelsk.

Det har oversettelser til alle språkene Xbox 360s eget dashbord har, og sju til:

| | |
|---|---|
| Dashbordets | Kinesisk (forenklet og tradisjonell), nederlandsk, fransk, tysk, italiensk, japansk, koreansk, norsk, polsk, portugisisk (Brasil og Portugal), russisk, spansk (Latin-Amerika og Spania), svensk, tyrkisk |
| Flere | Tsjekkisk, dansk, finsk, gresk, ungarsk, slovakisk, ukrainsk |

De ble laget med maskinoversettelse, så de trenger et blikk fra noen som har språket som morsmål: rettelser er svært velkomne (se [Lage en oversettelse](#making-a-translation)).

## Hvilket språk som vises { #which-language-is-shown }

**Språk** i innstillingene, og på velkomstskjermen, velger det. **Samme som konsollen**, standardvalget, velger det slik konsollens egne apper gjør:

1. Språket for konsollens nasjonale innstilling, for Sverige og Norge, og for landene der konsollen ikke har menyer på språket: svensk, norsk, dansk, finsk, gresk, ungarsk, slovakisk eller tsjekkisk når konsollen er satt til Sverige, Norge, Danmark, Finland, Hellas, Ungarn, Slovakia eller Tsjekkia, uansett språket. Konsollen har ikke Ukraina, så ukrainsk velges under Språk i innstillingene.
2. Konsollens språk med landet, for eksempel `pt-br` for portugisisk i Brasil, deretter språket alene (`pt`).
3. Engelsk, når det ikke finnes noen oversettelse til noen av dem.

Velger du et annet språk, starter Silverdash360 på nytt på det. Språket som er valgt, lagres sammen med de andre innstillingene; en oversettelse som ikke lenger finnes, faller tilbake til konsollens.

Kontrollene som følger med Silverlight-plattformen, for eksempel linjen i videospilleren, følger det samme språket, fra runtimens `Microsoft.Xbox.Strings.<culture>.resources`. Runtimen har dem på 18 språk: dansk, nederlandsk, engelsk, finsk, fransk (Frankrike og Canada), tysk, italiensk, japansk, koreansk, norsk, polsk, portugisisk (Brasil), russisk, spansk (Spania og Mexico), svensk og kinesisk (Hongkong). Se [Plattformens strenger](#the-platforms-strings) for andre.

## Lage en oversettelse { #making-a-translation }

Strengene ligger i [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` er engelsk. En oversettelse er en kopi av den, med navn etter språket:

1. Kopier `Strings.resx` til `Strings.<code>.resx`, for eksempel `Strings.fi.resx`. Koden er språkets, med små bokstaver: `fi`, `de`, `pt-br`. Silverdash360 ser etter disse:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    En annen må legges til i `Known` i `src/Silverdash360/Core/Languages.cs`.

2. Oversett hver `<value>`, og la `name`-ene være som de er. Hver strengs `<comment>` sier hvor den vises, når det ikke er opplagt. Strenger du utelater, vises på engelsk, så en oversettelse kan gjøres litt om gangen.
3. `Language.Name` er språkets navn på seg selv, slik språklisten viser det: `suomi`, `Deutsch` (med stor forbokstav bare der språket skriver det slik).

### Regionale varianter { #regional-variants }

Der et språk er forskjellig fra land til land, er én fil språket i sin helhet, og en annen, med navn etter landet, har bare det som landet sier annerledes. Hver streng i landets fil går foran språkets, og språkets foran engelsk:

| Fil | |
|---|---|
| `Strings.es.resx` | Spansk, slik Latin-Amerika skriver det |
| `Strings.es-es.resx` | Det Spania sier annerledes: `vídeo` for `video` |
| `Strings.pt.resx` | Portugisisk, slik Brasil skriver det |
| `Strings.pt-pt.resx` | Det Portugal sier annerledes: `ecrã` for `tela`, `ficheiro` for `arquivo` |

En konsoll som er satt til et land, velger filen for det, så en spansk konsoll i Spania viser `es-es` over `es`, og en i Mexico eller Argentina `es`. `Language.Name` i hver fil gir navn til varianten, slik språklisten viser dem: `español (España)`, `español (Latinoamérica)`. Legg bare inn strengene som er forskjellige i et lands fil, og `Language.Name`; `tools/strings.py check` sier hvor mange egne den har.

Dette skal være som det er:

- `{0}`, `{1}` og så videre, verdiene som settes inn: et navn, en størrelse, et antall. De kan flyttes innenfor setningen.
- I knappeforklaringene nederst på en side (`A select   B back`), navnene på knappene: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` og `BACK`, og `LEFT`, `RIGHT`, `UP` og `DOWN`, som tegnes som piler. Etter en tast eller en knapp på en fjernkontroll vises de som den enhetens. Hvert punkt begynner med knappene sine, og tre mellomrom skiller punktene: `A valitse   B takaisin`. En setning som nevner en knapp (`Press A to ...`), beholder navnet én gang, som et eget ord, av samme grunn.
- `Controls.Keyboard.Letters` er tastene på søketastaturet, i rekkefølge, ti per rad: språkets bokstaver, deretter sifrene, for eksempel `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` for finsk eller svensk. Søket ser bort fra aksenter, så vanlige bokstaver finner også navn med aksenter, og Y på søkesiden åpner konsollens eget tastatur for alt annet.
- `Format.Date` og `Format.DateTime` er hvordan en dato skrives, i .NETs egendefinerte format: `dd.MM.yyyy` og `dd.MM.yyyy HH:mm` for finsk. La bokstavene for delene (`dd`, `MM`, `yyyy`, `HH`, `mm`) være, og endre rekkefølgen og det som står mellom dem.

En streng for et antall har en nøkkel for hver form antallet tar: `.One` og `.Other` på engelsk (`{0} title`, `{0} titles`). Et språk kan ha andre:

| Språk | Former |
|---|---|
| De fleste, for eksempel tysk, finsk, svensk, spansk, europeisk portugisisk | `.One` (1), `.Other` |
| Fransk, brasiliansk portugisisk | `.One` (0 og 1), `.Other` |
| Japansk, koreansk, kinesisk, tyrkisk | Bare `.Other` |
| Polsk | `.One` (1), `.Few` (2 til 4, 22 til 24...), `.Many` (resten) |
| Russisk, ukrainsk | `.One` (1, 21, 31...), `.Few` (2 til 4, 22 til 24...), `.Many` (resten) |
| Tsjekkisk, slovakisk | `.One` (1), `.Few` (2 til 4), `.Other` |

Legg til formene språket ditt trenger, for eksempel `Shelf.Titles.Few`; en form det ikke har, bruker `.Other`.

## Prøve den { #trying-it }

Uten å bygge lager `tools/strings.py` filen Silverdash360 leser:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Kopier `Strings.fi.resources` som den skriver, til mappen til Silverdash360 på konsollen, ved siden av `default.xex` (over FTP, for eksempel), start Silverdash360 på nytt, og velg språket under Innstillinger > **Språk**.

Et bygg legger alle oversettelsene i pakken av seg selv (`.\tools\Build.ps1`), og utgivelsene har dem, så en oppdatering tar dem med også.

Kontroller en oversettelse før du sender den inn:

```
python tools/strings.py check
```

Den sier fra når en oversettelse har en nøkkel engelsk ikke har, eller en streng med andre `{0}` enn den engelske, og hvor mange strenger som fortsatt er på engelsk. For utviklere kontrollerer den også at hver nøkkel koden bruker, finnes i `Strings.resx`, og at hver nøkkel der brukes.

Send en oversettelse som en pull request (se [Bidra](contributing.md)), eller legg den ved en sak.

## Plattformens strenger { #the-platforms-strings }

Plattformens kontroller har sine egne strenger, runtimens `Microsoft.Xbox.Strings.<culture>.resources`. De er Microsofts, fra donorappen, så de er ikke i kodelageret, men oversettelser av dem kan være det: legg dem i `src/Silverdash360/Strings/Microsoft.Xbox` som `Microsoft.Xbox.Strings.<culture>.resx`, med et språk og et land, for eksempel `cs-cz` eller `pt-pt`. Bygget legger dem i pakken ved siden av runtimens, og en for en kultur runtimen har, går foran runtimens.

For å begynne på en fra runtimens engelske, med runtimeprofilen din bygget:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Den skriver `Microsoft.Xbox.Strings.en-us.resx` til `src/Silverdash360/Strings/Microsoft.Xbox/base`, som git ignorerer. Kopier den ut av `base`, gi den nytt navn etter kulturen, og oversett den. La nøklene som slutter på `Runes`, bokstavene plattformens egen tastaturkontroll tilbyr, være bokstaver: legg til språkets bokstaver (`abcdefghijklmnopqrstuvwxyzåäö`).

Kontrollene velger først kulturen for språket som vises med konsollens land (`pt-br` på en brasiliansk konsoll), deretter språkets vanlige (`fi-fi`), deretter `en-us`.

Plattformens feilsøkingsstrenger, meldingene i unntakene kontrollene kaster, forblir på engelsk. Runtimen leser dem bare fra `Microsoft.Xbox.DebugStrings.resources`, og lar ikke en app velge et annet språk for dem. De vises bare i logger. `tools/strings.py sdk` skriver dem også til `base`, som `Microsoft.Xbox.DebugStrings.resx`, til å lese.

## Teste at alt er oversatt { #testing-that-everything-is-translated }

`tools/strings.py pseudo` skriver et testspråk, `qps`: hver streng på engelsk, i hakeparenteser, med aksenter. Tekst som vises uten dem på en side, er ikke flyttet inn i strengene. Etter et Debug-bygg:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

skriver den det til pakken, med plattformens kontroller i det også, så `.\tools\Run.ps1 -Install` og `tools\deploy.py` tar det med; velg **Pseudo [qps]** under Innstillinger > **Språk**. Feilsøkingsserverens `lang.state` sier hvilket språk som vises og hvor mange strenger det har, og `lang.pick <code>` velger ett til neste oppstart.

## Gjennomgå en oversettelse { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` tar en oversettelses skjermer i xenia, med testbiblioteket på hyllene, og kontrollerer hver av dem for tekst som ikke får plass: bredere enn plassen den har, så den kuttes av ved kanten. Etter et Debug-bygg:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Den legger skjermene side om side, engelsk først, i `index.html` i mappen sin (`%TEMP%\silverdash-screenshots\review`), med hver tekst som ikke får plass, oppført under skjermen sin og nøkkelen til strengen, for eksempel `Settings.FileBrowser.Detail`, og alle sammen øverst. Gjør en slik streng kortere. Feilsøkingsserverens `ui.clipped` gjør den samme kontrollen på det som er på skjermen, også på en konsoll, for skjermene xenia ikke kan vise, for eksempel Systeminnstillinger.

## Kinesisk, japansk og koreansk { #chinese-japanese-and-korean }

Konsollens Silverlight-runtime har skrifter for japansk og koreansk (Xbox JK) og tradisjonell kinesisk (Xbox TC), men ikke for forenklet kinesisk. Silverdash360 viser forenklet kinesisk i Noto Sans SC (SIL Open Font License), skåret ned til tegnene strengene bruker, i `src/Silverdash360/Assets/Fonts`. Når de forenklede kinesiske strengene endres, lager du den på nytt fra Noto Sans SC (`ofl/notosanssc` i [Google Fonts](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` sier fra når en streng har et tegn skriften ikke har.

## Oversette dokumentasjonen { #translating-the-docs }

Disse sidene kan også være på andre språk: en oversettelse av en side ligger ved siden av den, med navn etter språket, slik `docs/install.es.md` er `docs/install.md` på spansk, publisert på `/es/install/`. Hjem, Installering og Oppdatering finnes på alle språkene appen har, med spansk og portugisisk som ett hver (kinesisk er `zh_TW` og `zh_CN` her: nettstedets tema tar bare bokstaver og `_` i navnet på et språk). Behold lenkene på en oversatt side som på den engelske siden (`install.md`, `images/home.webp`): de går til siden på samme språk der det finnes en, og til den engelske siden der det ikke gjør det. Gi det som vises på skjermen, navn slik appens oversettelse gjør. Et språk nettstedet ikke har ennå, legges til i `languages` for pluginen `i18n` i `mkdocs.yml`, med navnene i navigasjonen, og temaets ord (Search docs, Previous, Next...) i `tools/docs_theme_words.json` for et språk temaet ikke har alle på.

Skjermbildene på en oversatt side er på språket for siden: `images/home.es.webp` i stedet for `images/home.webp`. `tools/Screenshots.ps1` tar dem i xenia, med testbiblioteket på hyllene, etter et Debug-bygg:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
