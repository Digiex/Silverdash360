# Problemer og ideer { #problems-and-ideas }

Problemer og ønsker om funksjoner går til [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), der de følges opp til de er rettet eller gjort. Du trenger en GitHub-konto, som er gratis. For spørsmål og prat om Silverdash360 finnes [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Før du åpner en sak, se gjennom de [åpne sakene](https://github.com/Digiex/Silverdash360/issues) i tilfelle den finnes allerede. En 👍 på en sak sier at du også vil ha det, og en kommentar kan legge til det som er annerledes for deg.

## Rapportere et problem { #reporting-a-problem }

Se [Feilsøking](troubleshooting.md) først. Hvis det ikke står der, [rapporter problemet](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Skjemaet spør etter:

- **Hva som skjedde**, og hva du ventet i stedet.
- **Hvordan få det til å skje**: delen, siden eller tittelen, og knappene du trykket på.
- **Versjonen**: **Versjon** i innstillingene, for eksempel `1.0.0, bygg 700 (commit 3c4fe74)`, og om det begynte etter en oppdatering fra 0.5.0 eller eldre. Det lønner seg å oppdatere til den [nyeste versjonen](updating.md) først, i tilfelle det allerede er rettet.
- **Konsollen**: **Systemversjon** i innstillingene, og om det er en vanlig konsoll (RGH, JTAG), en utviklingskonsoll eller emulatoren xenia.
- **Dashbordstilen og programtilleggene** du har, hvis noen: begge står i innstillingene. Det hjelper mye å vite om det skjer uten dem også: se [Feilsøking](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Loggen**, hvis du kan: `Data\Logs\silverdash.log.last` i mappen til Silverdash360, fra kjøringen som gikk galt, eller `silverdash.log` mens det fortsatt kjører. Hvis Silverdash360 lukket seg selv eller ikke starter, legg ved `default.log` (eller `default.log.last`, fra forrige kjøring) ved siden av `default.xex`, og et bilde av meldingen konsollen viste, hvis den gjorde det. Kopier dem av med [FTP-serveren](settings.md#ftp-server), og dra dem inn i skjemaet. De inneholder gamertaggen din og navnene på spillene og appene dine.

Et skjermbilde eller et bilde av skjermen hjelper også.

## Be om en funksjon { #asking-for-a-feature }

[Be om en funksjon](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): hva du vil at Silverdash360 skal gjøre, og hva det ville hjelpe deg med. Hvordan Xbox-dashbordet eller et annet dashbord gjør det, er nyttig å vite.

For å rette eller lage det selv, se [Bidra](contributing.md): pull requests er velkomne.
