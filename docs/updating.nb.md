# Oppdatering { #updating }

Silverdash360 ser etter en ny versjon på GitHub noen sekunder etter at det har startet, når du har latt kontrolleren være i fred en liten stund. Konsollen må være koblet til internett; Xbox LIVE trengs ikke.

Når det finnes en ny versjon, viser det hva som er nytt, og spør:

| Valg | |
|---|---|
| **Oppdater nå** | Laster ned den nye versjonen, installerer den og starter den. |
| **Senere** (eller B) | Spør igjen neste gang Silverdash360 starter. |
| **Hopp over denne versjonen** | Spør ikke om denne versjonen igjen. En nyere tilbys som vanlig. |

**Se etter oppdateringer** i innstillingene ser etter når som helst, og tilbyr også en versjon du har hoppet over.

## Slik installeres en oppdatering { #how-an-update-installs }

Silverdash360 laster ned utgivelsens `Silverdash360-Xbox360-<version>.zip` og kontrollerer den mot utgivelsen på GitHub før noe endres: størrelsen og SHA-256 må stemme. Deretter legger det hver nye fil ved siden av den den erstatter, bytter dem om og starter på nytt. Zip-filen er hele Silverdash360, også runtimen det kjører på og den kompilerte koden, så alle delene byttes ut sammen. Hvis et steg mislykkes, legges de gamle filene tilbake, og det fortsetter som før. Innstillingene og biblioteket ditt i mappen `Data` forblir som de er.

Filene det erstatter, og biblioteker den nye versjonen ikke lenger bruker, legges i en mappe `bak` ved siden av `default.xex`. Der ligger versjonen du hadde, frem til neste oppdatering, så du kan [gå tilbake til den](troubleshooting.md#going-back-to-the-version-before). Du kan slette mappen.

## Fra 0.5.0 eller eldre { #from-050-or-older }

Versjoner til og med 0.5.0 kjører på Silverlight. Oppdateringsfunksjonen i dem kan ikke installere den nye versjonen direkte, så det skjer i to steg, og begge går av seg selv:

1. Den gamle versjonen tilbyr oppdateringen som vanlig. **Oppdater nå** installerer `AutoUpdate.zip` fra utgivelsen, en siste Silverlight-versjon (0.5.2) som bare har som oppgave å gå videre, og starter den.
2. Noen sekunder etter at huben vises, laster 0.5.2 ned `Silverdash360-Xbox360-<version>.zip`, installerer den uten å spørre og starter den nye versjonen. Det tar et minutt eller to, lenger fra en USB-stasjon.

Hvis du allerede har 0.5.1, kan den ikke laste ned den nye versjonen: [oppdater for hånd](#updating-by-hand) i stedet. Innstillingene dine blir værende.

La konsollen være i fred til den nye versjonen starter. Hvis noe går galt, for eksempel at nettverket faller ut, sier 0.5.2 fra og fortsetter å kjøre. Neste gang den starter, viser den oppdateringsskjermen, og **Oppdater nå** der prøver igjen. Hvis Silverdash360 lukkes under overgangen i stedet for å starte på nytt, starter du det selv: det fortsetter der det var.

Hvis skjermen forblir svart eller frosset i mer enn to minutter når en versjon starter den neste, slår du konsollen av og på igjen; overgangen fortsetter av seg selv. Dette har skjedd på konsoller som starter Silverdash360 med DashLaunch og laster et stealth-programtillegg (Proto).

Innstillingene, biblioteket og temaene dine følger med. Den gamle versjonen, med runtimen sin, ligger i mappen `bak`. Velkomstskjermen vises én gang til, med innstillingene som er nye.

## Oppdatere for hånd { #updating-by-hand }

Uten internett på konsollen henter du oppdateringen på en PC og kopierer filene over:

1. Last ned `Silverdash360-Xbox360-<version>.zip` fra den [nyeste utgivelsen](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub.
2. Pakk den ut, kopier filene i den til mappen `Silverdash360` på konsollen, og erstatt filene som ligger der.

Innstillingene og biblioteket ditt i mappen `Data` i den forblir som de er. Dette fungerer fra alle eldre versjoner, også Silverlight-versjonene.

`install_updates.cmd` og `install_updates.command` i den gamle grunnpakken fungerer også fortsatt: de henter utgivelsens `Silverdash360-<version>.zip`, som har de samme filene.

## Hvilken versjon du har { #which-version-you-have }

**Versjon** i innstillingene viser den, for eksempel `1.0.0, bygg 120 (commit 7e1b3a3)`.
