# Bijwerken { #updating }

Silverdash360 zoekt een paar seconden na het starten op GitHub naar een nieuwe versie, zodra je de controller even met rust hebt gelaten. De console moet daarvoor met internet verbonden zijn; Xbox LIVE is niet nodig.

Als er een nieuwe versie is, toont het wat er nieuw in is en vraagt het:

| Keuze | |
|---|---|
| **Nu bijwerken** | Downloadt de nieuwe versie, installeert die en start die. |
| **Later** (of B) | Vraagt het opnieuw de volgende keer dat Silverdash360 start. |
| **Deze versie overslaan** | Vraagt niet meer naar deze versie. Een nieuwere wordt gewoon aangeboden. |

**Zoeken naar updates** in de instellingen zoekt op elk moment, en biedt ook een overgeslagen versie aan.

## Hoe een update wordt geïnstalleerd { #how-an-update-installs }

Silverdash360 downloadt `Silverdash360-Xbox360-<version>.zip` van de release en controleert dat bestand tegen de release op GitHub voordat er iets wordt gewijzigd: de grootte en de SHA-256 moeten overeenkomen. Daarna zet het elk nieuw bestand naast het bestand dat het vervangt, verwisselt ze en start opnieuw. De zip is heel Silverdash360, inclusief de runtime waarop het draait en de gecompileerde code, dus alle onderdelen worden samen vervangen. Als een stap mislukt, worden de oude bestanden teruggezet en gaat het verder zoals het was. Je instellingen en bibliotheek in de map `Data` blijven zoals ze zijn.

De bestanden die het vervangt, en bibliotheken die de nieuwe versie niet meer gebruikt, gaan naar een map `bak` naast `default.xex`. Die bevat tot de volgende update de versie die je had, zodat je [ernaar terug kunt gaan](troubleshooting.md#going-back-to-the-version-before). Je kunt de map verwijderen.

## Vanaf 0.5.0 of ouder { #from-050-or-older }

Versies tot en met 0.5.0 draaien op Silverlight. Hun updatefunctie kan de nieuwe versie niet rechtstreeks installeren, dus het gaat in twee stappen, die allebei vanzelf gaan:

1. De oude versie biedt de update aan zoals gewoonlijk. **Nu bijwerken** installeert `AutoUpdate.zip` van de release, een laatste Silverlight-versie (0.5.2) die alleen dient om over te stappen, en start die.
2. Een paar seconden nadat de hub verschijnt, downloadt 0.5.2 `Silverdash360-Xbox360-<version>.zip`, installeert dat zonder iets te vragen en start de nieuwe versie. Dat duurt een minuut of twee, en langer vanaf een USB-station.

Als je al 0.5.1 hebt, kan die de nieuwe versie niet downloaden: [werk in plaats daarvan met de hand bij](#updating-by-hand). Je instellingen blijven behouden.

Laat de console met rust tot de nieuwe versie start. Als er iets misgaat, zoals een netwerkverbinding die wegvalt, meldt 0.5.2 dat en blijft het draaien. De volgende keer dat het start, toont het het updatescherm, en **Nu bijwerken** daar probeert het opnieuw. Als Silverdash360 tijdens de overstap sluit in plaats van opnieuw te starten, start het dan zelf: het gaat verder waar het was.

Als het scherm langer dan twee minuten zwart of bevroren blijft wanneer de ene versie de volgende start, zet de console dan uit en weer aan; de overstap gaat vanzelf verder. Dit is gezien op consoles die Silverdash360 met DashLaunch starten en een stealth-plug-in (Proto) laden.

Je instellingen, bibliotheek en thema's gaan mee. De oude versie, inclusief de runtime ervan, staat in de map `bak`. Het welkomstscherm verschijnt nog één keer, met de instellingen die nieuw zijn.

## Met de hand bijwerken { #updating-by-hand }

Zonder internet op de console download je de update op een pc en kopieer je de bestanden naar de console:

1. Download `Silverdash360-Xbox360-<version>.zip` van de [nieuwste release](https://github.com/Digiex/Silverdash360/releases/latest) op GitHub.
2. Pak het uit, kopieer de bestanden over de map `Silverdash360` op de console heen en vervang de bestanden die er al staan.

Je instellingen en bibliotheek in de map `Data` ervan blijven zoals ze zijn. Dit werkt vanaf elke oudere versie, ook die voor Silverlight.

De scripts `install_updates.cmd` en `install_updates.command` van het oude basispakket werken ook nog: ze gebruiken `Silverdash360-<version>.zip` van de release, dat dezelfde bestanden bevat.

## Welke versie je hebt { #which-version-you-have }

**Versie** in de instellingen toont het, zoals `1.0.0, build 120 (commit 7e1b3a3)`.
