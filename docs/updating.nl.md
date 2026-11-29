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

Op een pc zet `install_updates.cmd` (Windows) of `install_updates.command` (macOS) van het basispakket de nieuwste release in de map `Silverdash360` ervan, om naar de console te kopiëren: zie [De nieuwste update toevoegen](install.md#2-de-nieuwste-update-toevoegen). Met de hand download je de zip van de [nieuwste release](https://github.com/Digiex/Silverdash360/releases/latest) en kopieer je de inhoud over de bestanden in de map van Silverdash360 op de console, zodat ze worden vervangen. De bestanden van de runtime blijven zoals ze zijn. Als je Silverdash360 hebt geïnstalleerd over een runtime die je zelf hebt gemaakt in plaats van over het basispakket, en die niet dezelfde is als de runtime die `NativeImage.txt` noemt, laat `Silverdash360.ni.dll` dan weg: Silverdash360 start er niet mee over een andere runtime.

Versie 0.1.0 zoekt niet naar updates, dus bijwerken van die versie naar 0.1.1 of later gebeurt eenmalig met de hand.

## Welke versie je hebt

**Versie** in de instellingen toont het, zoals `0.1.1, build 50 (commit 80c3ccc)`.
