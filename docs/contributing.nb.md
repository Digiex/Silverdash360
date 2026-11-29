# Bidra { #contributing }

Bidrag er velkomne: rettelser, funksjoner, dokumentasjon, testing på konsollen din og gode feilrapporter. Pull requests sendes til [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Måter å hjelpe på { #ways-to-help }

- **Rapporter problemer og ideer** på [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): se [Problemer og ideer](issues.md).
- **Test på konsollen din**, særlig med en stor samling, USB-stasjoner, medieservere eller temaer som andre kanskje ikke har, og si hva som fungerer og hva som ikke gjør det.
- **Oversett det** til språket ditt: se [Oversette](translating.md).
- **Forbedre dokumentasjonen**: hver side her har en redigeringslenke til filen sin i mappen `docs`.
- **Rett noe eller legg til en funksjon** med en pull request.

## Før du begynner { #before-you-start }

For en liten rettelse holder det med en pull request alene. For en ny funksjon eller en større endring, åpne først en [sak](https://github.com/Digiex/Silverdash360/issues), eller kommenter en som finnes, så vi kan bli enige om hvordan det skal fungere før du bruker tid på det. Saker merket [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) og [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) er et godt sted å begynne.

## Gjøre en endring { #making-a-change }

1. Fork kodelageret og lag en gren fra `master`.
2. Sett opp byggingen: kjør `.\tools\Configure.ps1`, som finner eller kloner [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK-en og setter den opp, og lag en runtime selv (se [Utvikling](development.md#building) og [Runtimen](development.md#the-runtime)).
3. Gjør endringen, i samme stil som koden rundt.
4. Prøv den på en konsoll som kjører homebrew, eller i [xenia-edge](development.md#running-in-xenia-edge): et Debug-bygg, `tools\deploy.py` for å legge det på konsollen, og testene i `tests` (se [Feilsøkingsserver og tester](development.md#debug-server-and-tests)).
5. Oppdater dokumentasjonen i `docs` når du endrer det brukerne ser eller gjør.
6. Åpne en pull request mot `master`.

## Pull requests { #pull-requests }

- Hold hver av dem til én endring, så den er lett å gjennomgå; en rettelse og en funksjon uten sammenheng er to pull requests.
- Si hva den endrer og hvorfor, hvilken sak den løser (`Fixes #12`), og hvordan du testet den: på hvilken konsoll eller i xenia, og hvilke testsuiter som gikk gjennom.
- Skjermbilder hjelper for alt som vises på skjermen: `tools\screenshot.py` tar dem fra et Debug-bygg som kjører (se [README for testene](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Commit-meldinger sier hva endringen gjør, på en kort første linje, for eksempel "Keep a theme pick for each profile".
- Den må bygge med `tools\Build.ps1 -Release` uten nye advarsler.

## Dette kan ikke være med { #what-cant-go-in }

- **Runtimen og donorappens filer**: `default.xex`, `xcoreclr.dll`, rammeverkets assemblyer og alt annet fra Plex-appen eller Microsoft. De er ikke Digiex sine å dele ut, så de kommer aldri inn i kodelageret eller i en utgivelse på GitHub.
- **Kode eller filer fra Xbox 360 SDK** eller fra andres prosjekter med lisenser som ikke tillater det.
- **Noe som er hentet fra en konsolls fastvare**, for eksempel filene til dashbordet: Silverdash360 leser dem på konsollen i stedet.

## Lisens { #license }

Silverdash360 er lisensiert under [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) med et tilleggsvilkår. Ved å åpne en pull request godtar du at bidraget ditt lisensieres under de samme vilkårene.

## Spørsmål { #questions }

Spør i [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), eller i saken du jobber med.
