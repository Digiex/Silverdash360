# Bidrag { #contributing }

Bidrag er velkomne: rettelser, funktioner, dokumentation, test på din konsol og gode fejlrapporter. Pull requests sendes til [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Måder at hjælpe på { #ways-to-help }

- **Rapporter problemer og idéer** på [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): se [Problemer og idéer](issues.md).
- **Test på din konsol**, især med en stor samling, USB-drev, medieservere eller temaer, som andre måske ikke har, og fortæl, hvad der virker, og hvad der ikke gør.
- **Oversæt det** til dit sprog: se [Oversættelse](translating.md).
- **Forbedr dokumentationen**: hver side her har et redigeringslink til sin fil i mappen `docs`.
- **Ret noget, eller tilføj en funktion** med en pull request.

## Før du går i gang { #before-you-start }

Til en lille rettelse er en pull request alene fint. Til en ny funktion eller en større ændring skal du først oprette en [issue](https://github.com/Digiex/Silverdash360/issues) eller kommentere på en, der findes, så vi kan blive enige om, hvordan det skal virke, før du bruger tid på det. Issues med mærkaterne [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) og [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) er et godt sted at starte.

## Sådan laver du en ændring { #making-a-change }

1. Fork repositoriet, og lav en branch fra `master`.
2. Sæt buildet op: kør `.\tools\Configure.ps1`, som finder eller kloner [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK'et og sætter det op, og lav selv en runtime (se [Udvikling](development.md#building) og [Runtimen](development.md#the-runtime)).
3. Lav ændringen i samme stil som koden omkring den.
4. Prøv den på en konsol, der kører homebrew, eller i [xenia-edge](development.md#running-in-xenia-edge): et Debug-build, `tools\deploy.py` til at lægge det på konsollen, og testene i `tests` (se [Fejlfindingsserver og test](development.md#debug-server-and-tests)).
5. Opdater dokumentationen i `docs`, når du ændrer, hvad brugerne ser eller gør.
6. Opret en pull request mod `master`.

## Pull requests { #pull-requests }

- Hold hver til én ændring, så den er nem at gennemgå; en rettelse og en funktion, der ikke har noget med den at gøre, er to pull requests.
- Fortæl, hvad den ændrer og hvorfor, hvilken issue den retter (`Fixes #12`), og hvordan du har testet den: på hvilken konsol eller i xenia, og hvilke testsuiter der bestod.
- Skærmbilleder hjælper ved alt på skærmen: `tools\screenshot.py` tager dem fra et kørende Debug-build (se [README til testene](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Commitbeskeder siger, hvad ændringen gør, i en kort første linje, for eksempel "Keep a theme pick for each profile".
- Den skal kunne bygges med `tools\Build.ps1 -Release` uden nye advarsler.

## Hvad der ikke må komme med { #what-cant-go-in }

- **Runtimen og donorappens filer**: `default.xex`, `xcoreclr.dll`, framework-assemblies og alt andet fra Plex-appen eller Microsoft. Det er ikke Digiex's at dele ud af, så det kommer aldrig i repositoriet eller i en udgivelse på GitHub.
- **Kode eller filer fra Xbox 360 SDK'et** eller fra andres projekter, hvis licenser ikke tillader det.
- **Alt, der er taget fra en konsols firmware**, for eksempel dens dashboards filer: Silverdash360 læser dem på konsollen i stedet.

## Licens { #license }

Silverdash360 er udgivet under [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) med en ekstra betingelse. Ved at oprette en pull request accepterer du, at dit bidrag er udgivet under de samme vilkår.

## Spørgsmål { #questions }

Spørg i [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), eller i den issue, du arbejder på.
