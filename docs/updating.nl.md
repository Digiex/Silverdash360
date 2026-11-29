# Bijwerken

Silverdash360 zoekt een paar seconden na het starten op GitHub naar een nieuwe versie, zodra je de controller even met rust hebt gelaten. De console moet daarvoor met internet verbonden zijn; Xbox LIVE is niet nodig.

Als er een nieuwe versie is, toont het wat er nieuw in is en vraagt het:

| Keuze | |
|---|---|
| **Nu bijwerken** | Downloadt de nieuwe versie, installeert die en start die. Dat duurt een paar seconden. |
| **Later** (of B) | Vraagt het opnieuw de volgende keer dat Silverdash360 start. |
| **Deze versie overslaan** | Vraagt niet meer naar deze versie. Een nieuwere wordt gewoon aangeboden. |

**Zoeken naar updates** in de instellingen zoekt op elk moment, en biedt ook een overgeslagen versie aan.

## Hoe een update wordt geïnstalleerd

Voordat er iets wordt gewijzigd, wordt de update gecontroleerd tegen de release op GitHub: de grootte en de SHA-256 moeten overeenkomen. Daarna zet Silverdash360 elk nieuw bestand naast het bestand dat het vervangt, verwisselt ze en start opnieuw. De native image van de release, `Silverdash360.ni.dll` (de code van Silverdash360 gecompileerd met [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), die veel sneller draait), wordt alleen geïnstalleerd als de console de runtime heeft waarvoor die is gecompileerd, die van het basispakket; anders laat Silverdash360 hem weg en draait het zonder, langzamer. Als een stap mislukt, worden de oude bestanden teruggezet en gaat het verder zoals het was. Je instellingen en bibliotheek in de map `Data` blijven zoals ze zijn.

## Met de hand bijwerken

Zonder internet op de console, of om een kopie van Silverdash360 op een pc up-to-date te houden, werk je het basispakket bij op een pc en kopieer je het naar de console. Niet elke release heeft een nieuw basispakket, dus ook een net gedownload basispakket moet worden bijgewerkt.

Automatisch, met de scripts van het basispakket: naast de map `Silverdash360` staan `install_updates.cmd` en `install_updates.command`, die de nieuwste release van GitHub downloaden, die controleren en de bestanden in de map zetten.

- **Windows 10 of later**: dubbelklik op `install_updates.cmd`.
- **macOS 12 of later**: dubbelklik op `install_updates.command`. Als macOS zegt dat het niet kan controleren op schadelijke software, klik er dan met de rechtermuisknop op, kies **Open** en daarna nogmaals **Open**; of voer `bash install_updates.command` uit in Terminal.

Of met de hand:

1. Download de zip van de [nieuwste release](https://github.com/Digiex/Silverdash360/releases/latest) op GitHub, zoals `Silverdash360-0.5.0.zip`.
2. Pak alles daarin uit in de map `Silverdash360` en vervang de bestanden die er al staan. `LICENSE.md`, `INSTALL.txt` en `NativeImage.txt` kun je weglaten.

Kopieer daarna de map `Silverdash360` naar de console over de oude heen en vervang de bestanden ervan. Je instellingen en bibliotheek in de map `Data` ervan blijven zoals ze zijn. De bestanden van de runtime zijn in elk basispakket hetzelfde, dus een ouder basispakket dat zo is bijgewerkt, is net zo goed als een nieuw.

Als je Silverdash360 hebt geïnstalleerd over een runtime die je zelf hebt gemaakt in plaats van over het basispakket, en die niet dezelfde is als de runtime die `NativeImage.txt` noemt, laat `Silverdash360.ni.dll` dan weg: Silverdash360 start er niet mee over een andere runtime. De scripts laten het vanzelf weg.

Versie 0.1.0 zoekt niet naar updates, dus bijwerken van die versie naar 0.1.1 of later gebeurt eenmalig met de hand.

## Welke versie je hebt

**Versie** in de instellingen toont het, zoals `0.1.1, build 50 (commit 80c3ccc)`.
