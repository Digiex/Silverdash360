# Problemer og idéer { #problems-and-ideas }

Problemer og ønsker til funktioner hører til i [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), hvor der holdes styr på dem, indtil de er rettet eller lavet. Du skal have en GitHub-konto, som er gratis. Til spørgsmål og snak om Silverdash360 er der [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Før du opretter en, så kig de [åbne issues](https://github.com/Digiex/Silverdash360/issues) igennem, hvis den allerede er der. En 👍 på en issue siger, at du også gerne vil have det, og en kommentar kan tilføje, hvad der er anderledes hos dig.

## Rapporter et problem { #reporting-a-problem }

Se [Fejlfinding](troubleshooting.md) først. Hvis det ikke står der, så [rapporter problemet](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Formularen spørger om:

- **Hvad der skete**, og hvad du forventede i stedet.
- **Hvordan det fremkaldes**: sektionen, siden eller titlen, og de knapper, du trykkede på.
- **Versionen**: **Version** i indstillingerne, for eksempel `1.0.0, build 700 (commit 3c4fe74)`, og om det begyndte efter en opdatering fra 0.5.0 eller ældre. Det er værd at opdatere til den [nyeste version](updating.md) først, hvis det allerede er rettet.
- **Konsollen**: **Systemversion** i indstillingerne, og om det er en almindelig konsol (RGH, JTAG), et udviklingskit eller emulatoren xenia.
- **Dashboardstilen og de plugins**, du har, hvis du har nogen: begge dele står i indstillingerne. Det hjælper meget at vide, om det stadig sker uden dem: se [Fejlfinding](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Loggen**, hvis du kan: `Data\Logs\silverdash.log.last` i Silverdash360's mappe, fra den kørsel, der gik galt, eller `silverdash.log`, mens det stadig kører. Hvis Silverdash360 lukkede af sig selv eller ikke starter, så tilføj `default.log` (eller `default.log.last` fra den forrige kørsel) ved siden af `default.xex` og et foto af den meddelelse, konsollen viste, hvis den gjorde. Kopiér dem over med [FTP-serveren](settings.md#ftp-server), og træk dem ind i formularen. De indeholder dit gamertag og navnene på dine spil og apps.

Et skærmbillede eller et foto af skærmen hjælper også.

## Ønsk en funktion { #asking-for-a-feature }

[Ønsk en funktion](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): hvad du gerne vil have Silverdash360 til at gøre, og hvad det ville hjælpe dig med. Det er nyttigt at vide, hvordan Xbox Dashboard eller et andet dashboard gør det.

For at rette eller lave det selv, se [Bidrag](contributing.md): pull requests er velkomne.
