# Oppdatering

Silverdash360 ser etter en ny versjon på GitHub noen sekunder etter at det har startet, når du har latt kontrolleren være i fred en liten stund. Konsollen må være koblet til internett; Xbox LIVE trengs ikke.

Når det finnes en ny versjon, viser det hva som er nytt, og spør:

| Valg | |
|---|---|
| **Oppdater nå** | Laster ned den nye versjonen, installerer den og starter den. Det tar noen sekunder. |
| **Senere** (eller B) | Spør igjen neste gang Silverdash360 starter. |
| **Hopp over denne versjonen** | Spør ikke om denne versjonen igjen. En nyere tilbys som vanlig. |

**Se etter oppdateringer** i innstillingene ser etter når som helst, og tilbyr også en versjon du har hoppet over.

## Slik installeres en oppdatering

Oppdateringen kontrolleres mot utgivelsen på GitHub før noe endres: størrelsen og SHA-256 må stemme. Deretter legger Silverdash360 hver nye fil ved siden av den den erstatter, bytter dem om og starter på nytt. Utgivelsens native image, `Silverdash360.ni.dll` (koden til Silverdash360 kompilert med [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), som kjører mye raskere), legges bare inn når konsollen har den runtimen den ble kompilert for, grunnpakkens; ellers utelater Silverdash360 den og kjører uten, saktere. Hvis et steg mislykkes, legges de gamle filene tilbake, og det fortsetter som før. Innstillingene og biblioteket ditt i mappen `Data` forblir som de er.

## Oppdatere for hånd

På en PC legger grunnpakkens `install_updates.cmd` (Windows) eller `install_updates.command` (macOS) den nyeste utgivelsen i mappen `Silverdash360`, klar til å kopieres til konsollen: se [Legg til den nyeste oppdateringen](install.md#2-legg-til-den-nyeste-oppdateringen). For hånd laster du ned zip-filen for den [nyeste utgivelsen](https://github.com/Digiex/Silverdash360/releases/latest) og kopierer innholdet over filene i mappen til Silverdash360 på konsollen, slik at de erstattes. Runtime-filene forblir som de er. Hvis du installerte Silverdash360 over en runtime du har laget selv i stedet for grunnpakken, og den ikke er den samme som den `NativeImage.txt` oppgir, utelater du `Silverdash360.ni.dll`: Silverdash360 starter ikke med den over en annen runtime.

Versjon 0.1.0 ser ikke etter oppdateringer, så oppdateringen fra den til 0.1.1 eller nyere gjøres for hånd én gang.

## Hvilken versjon du har

**Versjon** i innstillingene viser den, for eksempel `0.1.1, bygg 50 (commit 80c3ccc)`.
