# Oversættelse { #translating }

Silverdash360 kan vises på alle de sprog, der findes en oversættelse til. Det gemmer sin tekst, som konsollens egne apps gør (for eksempel Viaplays): engelsk er bygget ind i `Silverdash360.dll`, og hver oversættelse er en fil `Strings.<language>.resources` ved siden af `default.xex`. En streng, som en oversættelse ikke har endnu, vises på engelsk.

Det har oversættelser til alle de sprog, Xbox 360's eget dashboard har, og syv mere:

| | |
|---|---|
| Dashboardets | Kinesisk (forenklet og traditionelt), nederlandsk, fransk, tysk, italiensk, japansk, koreansk, norsk, polsk, portugisisk (Brasilien og Portugal), russisk, spansk (Latinamerika og Spanien), svensk, tyrkisk |
| Flere | Tjekkisk, dansk, finsk, græsk, ungarsk, slovakisk, ukrainsk |

De er lavet med maskinoversættelse, så de trænger til en indfødt talers øjne: rettelser er meget velkomne (se [Lav en oversættelse](#making-a-translation)).

## Hvilket sprog der vises { #which-language-is-shown }

**Sprog** i indstillingerne, og på velkomstskærmen, vælger det. **Samme som konsollen**, standardvalget, vælger det, som konsollens egne apps gør:

1. Sproget i konsollens landestandard, for Sverige og Norge, og for de lande, hvis sprog konsollen ikke har menuer på: svensk, norsk, dansk, finsk, græsk, ungarsk, slovakisk eller tjekkisk, når konsollen er indstillet til Sverige, Norge, Danmark, Finland, Grækenland, Ungarn, Slovakiet eller Tjekkiet, uanset dens sprog. Konsollen har ikke Ukraine, så ukrainsk vælges under Sprog i indstillingerne.
2. Konsollens sprog med dens land, for eksempel `pt-br` for portugisisk i Brasilien, derefter sproget alene (`pt`).
3. Engelsk, når der ikke er en oversættelse til nogen af dem.

Vælger du et andet sprog, starter Silverdash360 igen på det. Det valgte sprog gemmes sammen med de andre indstillinger; en oversættelse, der ikke er der længere, falder tilbage til konsollens.

## Lav en oversættelse { #making-a-translation }

Strengene ligger i [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` er engelsk. En oversættelse er en kopi af den, navngivet efter sit sprog:

1. Kopiér `Strings.resx` til `Strings.<code>.resx`, for eksempel `Strings.fi.resx`. Koden er sprogets, med små bogstaver: `fi`, `de`, `pt-br`. Silverdash360 søger efter disse:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Et andet skal tilføjes til `Known` i `src/Silverdash360/Core/Languages.cs`.

2. Oversæt hver `<value>`, og lad `name`s være, som de er. Hver strengs `<comment>` siger, hvor den vises, når det ikke er tydeligt. Strenge, du udelader, vises på engelsk, så en oversættelse kan laves en del ad gangen.
3. `Language.Name` er sprogets navn på sig selv, som sproglisten viser det: `suomi`, `Deutsch` (kun med stort begyndelsesbogstav, hvor sproget skriver et).

### Regionale varianter { #regional-variants }

Hvor et sprog er forskelligt fra land til land, er én fil hele sproget, og en anden, navngivet efter sit land, har kun det, landet siger anderledes. Hver streng i landets fil går forud for sprogets, og sprogets forud for engelsk:

| Fil | |
|---|---|
| `Strings.es.resx` | Spansk, som Latinamerika skriver det |
| `Strings.es-es.resx` | Det, Spanien siger anderledes: `vídeo` for `video` |
| `Strings.pt.resx` | Portugisisk, som Brasilien skriver det |
| `Strings.pt-pt.resx` | Det, Portugal siger anderledes: `ecrã` for `tela`, `ficheiro` for `arquivo` |

En konsol, der er indstillet til et land, vælger dets fil, så en spansk konsol i Spanien viser `es-es` frem for `es`, og en i Mexico eller Argentina `es`. Hver fils `Language.Name` navngiver dens variant, som sproglisten viser dem: `español (España)`, `español (Latinoamérica)`. Læg kun de strenge, der er forskellige, i et lands fil, og dens `Language.Name`; `tools/strings.py check` siger, hvor mange egne den har.

Hvad der skal blive, som det er:

- `{0}`, `{1}` og så videre, de værdier, der sættes ind: et navn, en størrelse, et antal. De kan flyttes inden for sætningen.
- I knapforklaringerne nederst på en side (`A select   B back`) knappernes navne: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` og `BACK` samt `LEFT`, `RIGHT`, `UP` og `DOWN`, der tegnes som pile. Efter en tast eller en knap på en fjernbetjening vises de som den enheds. Hvert punkt starter med sine knapper, og tre mellemrum adskiller punkterne: `A valitse   B takaisin`. En sætning, der nævner en knap (`Press A to ...`), beholder af samme grund navnet én gang, som et ord for sig selv.
- `Controls.Keyboard.Letters` er søgetastaturets taster, i rækkefølge, ti pr. række: dit sprogs bogstaver og derefter cifrene, for eksempel `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` for finsk eller svensk. Søgning ser bort fra accenter, så almindelige bogstaver også finder navne med accenter, og Y på søgesiden åbner konsollens eget tastatur til alt andet.
- `Format.Date` og `Format.DateTime` er, hvordan en dato skrives, i .NET's brugerdefinerede format: `dd.MM.yyyy` og `dd.MM.yyyy HH:mm` for finsk. Lad bogstaverne for delene (`dd`, `MM`, `yyyy`, `HH`, `mm`) være, og ændr rækkefølgen og det, der står imellem dem.

En streng til et antal har en nøgle for hver form, antallet tager: `.One` og `.Other` på engelsk (`{0} title`, `{0} titles`). Et sprog kan have andre:

| Sprog | Former |
|---|---|
| De fleste, for eksempel tysk, finsk, svensk, spansk, europæisk portugisisk | `.One` (1), `.Other` |
| Fransk, brasiliansk portugisisk | `.One` (0 og 1), `.Other` |
| Japansk, koreansk, kinesisk, tyrkisk | Kun `.Other` |
| Polsk | `.One` (1), `.Few` (2 til 4, 22 til 24...), `.Many` (resten) |
| Russisk, ukrainsk | `.One` (1, 21, 31...), `.Few` (2 til 4, 22 til 24...), `.Many` (resten) |
| Tjekkisk, slovakisk | `.One` (1), `.Few` (2 til 4), `.Other` |

Tilføj de former, dit sprog har brug for, for eksempel `Shelf.Titles.Few`; en, det ikke har, bruger `.Other`.

## Prøv den { #trying-it }

Uden at bygge laver `tools/strings.py` den fil, Silverdash360 læser:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Kopiér den `Strings.fi.resources`, den skriver, til Silverdash360's mappe på konsollen, ved siden af `default.xex` (for eksempel over FTP), start Silverdash360 igen, og vælg sproget under Indstillinger > **Sprog**.

Et build lægger selv alle oversættelser i pakken, og udgivelser har dem, så en opdatering også bringer dem.

Tjek en oversættelse, før du sender den ind:

```
python tools/strings.py check
```

Den siger, når en oversættelse har en nøgle, som engelsk ikke har, eller en streng med andre `{0}`'er end engelsk, og hvor mange strenge der stadig er på engelsk. For udviklere tjekker den også, at hver nøgle, koden bruger, er i `Strings.resx`, og at hver nøgle der bliver brugt.

Send en oversættelse som en pull request (se [Bidrag](contributing.md)), eller vedhæft den til en issue.

## Test, at alt er oversat { #testing-that-everything-is-translated }

`tools/strings.py pseudo` skriver et testsprog, `qps`: hver streng på engelsk, i klammer, med accenter. Tekst, der vises uden dem på en side, er ikke flyttet ind i strengene. Efter et build:

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

skriver det i pakken, så `tools\deploy.py` tager det med; vælg **Pseudo [qps]** under Indstillinger > **Sprog**. Fejlfindingsserverens `lang.state` siger, hvilket sprog der vises, og hvor mange strenge det har, og `lang.pick <code>` vælger et til næste start.

## Gennemgå en oversættelse { #reviewing-a-translation }

Kig siderne igennem på sproget, på en konsol eller i xenia, efter tekst, der ikke passer: bredere end den plads, den har, så den bliver skåret af ved kanten. Indstillingerne, knapforklaringerne og knapperne har mindst plads. Gør sådan en streng kortere. `tools/screenshot.py` gemmer det, der er på skærmen, som en PNG, fra et dashboard med fejlfindingsserveren slået til:

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Kinesisk, japansk og koreansk { #chinese-japanese-and-korean }

Silverdash360 har sine egne skrifttyper med, alle under SIL Open Font License, i `src/Silverdash360/Assets/Fonts/Avalonia`: Noto Sans til latinsk, græsk og kyrillisk og Noto Sans SC, TC, JP og KR til forenklet og traditionelt kinesisk, japansk og koreansk. De er skåret ned til de tegn, deres strenge bruger, og de mest almindelige på hvert sprog, til navnene på spil. Når strengene får nye tegn, skal de laves igen ud fra de skrifttyper i [Google Fonts](https://github.com/google/fonts), som `tools/avalonia_fonts.py` angiver, i en mappe for sig:

```
python tools/avalonia_fonts.py <folder>
```

`tools/strings.py check` siger, når en streng har et tegn, skrifttyperne ikke har.

## Oversæt dokumentationen { #translating-the-docs }

Disse sider kan også være på andre sprog: en oversættelse af en side ligger ved siden af den, navngivet efter sit sprog, ligesom `docs/install.es.md` er `docs/install.md` på spansk, udgivet på `/es/install/`. Alle sider undtagen "Butikken" og "På en pc" findes på alle de sprog, appen findes på, med spansk og portugisisk som ét hver (kinesisk er `zh_TW` og `zh_CN` her: sidens tema tager kun bogstaver og `_` i et sprogs navn). Hold en oversat sides links som den engelske sides (`install.md`, `images/home.webp`): de går til siden på samme sprog, hvor der er en, og til den engelske side, hvor der ikke er. Navngiv det, der er på skærmen, som appens oversættelse gør. Et sprog, som siden ikke har endnu, tilføjes til `languages` i `i18n`-pluginnet i `mkdocs.yml` med navigationens navne, og temaets ord (Search docs, Previous, Next...) til `tools/docs_theme_words.json` for et sprog, temaet ikke har dem alle på.

Skærmbillederne på en oversat side er på dens sprog: `images/home.es.webp` i stedet for `images/home.webp`. `tools/docs_screenshots.py` tager dem fra et kørende dashboard med fejlfindingsserveren slået til, med [testbiblioteket](development.md#the-test-library) på hylderne:

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
