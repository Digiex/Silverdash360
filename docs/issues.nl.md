# Problemen en ideeën { #problems-and-ideas }

Problemen en verzoeken om functies gaan naar [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), waar ze worden bijgehouden tot ze zijn opgelost of gedaan. Je hebt een GitHub-account nodig, dat gratis is. Voor vragen en gesprekken over Silverdash360 is er de [Silverdash360-thread op Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Kijk voordat je er een opent door de [open issues](https://github.com/Digiex/Silverdash360/issues), voor het geval het er al staat. Een 👍 op een issue zegt dat jij het ook wilt, en een reactie kan toevoegen wat bij jou anders is.

## Een probleem melden { #reporting-a-problem }

Kijk eerst bij [Problemen oplossen](troubleshooting.md). Als het daar niet staat, [meld het probleem](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Het formulier vraagt om:

- **Wat er gebeurde**, en wat je in plaats daarvan verwachtte.
- **Hoe je het laat gebeuren**: de sectie, pagina of titel, en de knoppen die je indrukte.
- **De versie**: **Versie** in de instellingen, zoals `1.0.0, build 700 (commit 3c4fe74)`, en of het begon na een update vanaf 0.5.0 of ouder. Eerst bijwerken naar de [nieuwste versie](updating.md) is de moeite waard, voor het geval het al is opgelost.
- **De console**: **Systeemversie** in de instellingen, en of het een retailconsole (RGH, JTAG), een developmentkit of de emulator xenia is.
- **De dashboardstijl en de plug-ins** die je hebt, als je die hebt: beide staan in de instellingen. Of het zonder die ook nog gebeurt, helpt veel: zie [Problemen oplossen](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Het logboek**, als het kan: `Data\Logs\silverdash.log.last` in de map van Silverdash360, van de keer dat het misging, of `silverdash.log` terwijl het nog draait. Als Silverdash360 vanzelf sloot of niet start, voeg dan `default.log` (of `default.log.last`, van de keer daarvoor) naast `default.xex` toe, en een foto van de melding die de console toonde, als die er was. Kopieer ze eraf met de [FTP-server](settings.md#ftp-server) en sleep ze in het formulier. Je gamertag en de namen van je games en apps staan erin.

Een schermafbeelding of een foto van het scherm helpt ook.

## Een functie vragen { #asking-for-a-feature }

[Vraag een functie aan](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): wat je zou willen dat Silverdash360 doet, en waarmee het je zou helpen. Hoe het Xbox Dashboard of een ander dashboard het doet, is nuttig om te weten.

Om het zelf op te lossen of te maken, zie [Bijdragen](contributing.md): pull requests zijn welkom.
