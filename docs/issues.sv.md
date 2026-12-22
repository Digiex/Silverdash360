# Problem och idéer { #problems-and-ideas }

Problem och önskemål om funktioner går till [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), där de följs upp tills de är åtgärdade eller gjorda. Du behöver ett GitHub-konto, som är gratis. För frågor och diskussion om Silverdash360 finns [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Innan du öppnar ett, titta igenom de [öppna ärendena](https://github.com/Digiex/Silverdash360/issues) ifall det redan finns där. En 👍 på ett ärende säger att du också vill ha det, och en kommentar kan lägga till vad som är annorlunda för dig.

## Rapportera ett problem { #reporting-a-problem }

Se [Felsökning](troubleshooting.md) först. Om det inte finns där, [rapportera problemet](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Formuläret frågar efter:

- **Vad som hände**, och vad du väntade dig i stället.
- **Hur man får det att hända**: avsnittet, sidan eller titeln, och knapparna du tryckte på.
- **Versionen**: **Version** i inställningarna, till exempel `1.0.0, bygge 700 (commit 3c4fe74)`, och om det började efter en uppdatering från 0.5.0 eller äldre. Det lönar sig att uppdatera till den [senaste versionen](updating.md) först, ifall det redan är åtgärdat.
- **Konsolen**: **Systemversion** i inställningarna, och om det är en vanlig konsol (RGH, JTAG), en utvecklingskonsol eller emulatorn xenia.
- **Dashboardstilen och pluginerna** du har, om några: båda finns i inställningarna. Det hjälper mycket att veta om det händer även utan dem: se [Felsökning](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Loggen**, om du kan: `Data\Logs\silverdash.log.last` i Silverdash360:s mapp, från körningen som gick fel, eller `silverdash.log` medan den fortfarande körs. Om Silverdash360 stängdes av sig själv eller inte startar, lägg till `default.log` (eller `default.log.last`, från den förra körningen) bredvid `default.xex`, och ett foto av meddelandet konsolen visade, om den gjorde det. Kopiera dem med [FTP-servern](settings.md#ftp-server) och dra in dem i formuläret. De innehåller din gamertag och namnen på dina spel och appar.

En skärmbild eller ett foto av skärmen hjälper också.

## Be om en funktion { #asking-for-a-feature }

[Be om en funktion](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): vad du vill att Silverdash360 ska göra, och vad det skulle hjälpa dig med. Hur Xbox Dashboard eller en annan dashboard gör det är bra att veta.

För att åtgärda eller göra det själv, se [Bidra](contributing.md): pull requests är välkomna.
