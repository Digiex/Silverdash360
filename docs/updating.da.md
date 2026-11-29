# Opdatering

Silverdash360 søger efter en ny version på GitHub nogle sekunder efter, at det er startet, når du har ladet controlleren være et øjeblik. Konsollen skal være på internettet; Xbox LIVE er ikke nødvendigt.

Når der er en ny version, viser det, hvad der er nyt i den, og spørger:

| Valg | |
|---|---|
| **Opdater nu** | Downloader den nye version, installerer den og starter den. Det tager nogle sekunder. |
| **Senere** (eller B) | Spørger igen, næste gang Silverdash360 starter. |
| **Spring denne version over** | Spørger ikke om denne version igen. En nyere tilbydes som sædvanlig. |

**Søg efter opdateringer** i indstillingerne søger når som helst, og tilbyder også en version, du har sprunget over.

## Sådan installeres en opdatering

Opdateringen kontrolleres mod udgivelsen på GitHub, før noget ændres: dens størrelse og SHA-256 skal passe. Derefter lægger Silverdash360 hver ny fil ved siden af den, den erstatter, bytter dem om og starter igen. Udgivelsens native image, `Silverdash360.ni.dll` (Silverdash360's kode kompileret med [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), som kører meget hurtigere), lægges kun ind, når konsollen har den runtime, den blev kompileret til, basispakkens; ellers udelader Silverdash360 den og kører uden, langsommere. Hvis et trin mislykkes, lægges de gamle filer tilbage, og det fortsætter som før. Dine indstillinger og dit bibliotek i mappen `Data` forbliver, som de er.

## Opdatering i hånden

Uden internet på konsollen, eller for at holde en kopi af Silverdash360 på en pc opdateret, opdaterer du basispakken på en pc og kopierer den til konsollen. Ikke alle udgivelser har en ny basispakke, så også en netop downloadet basispakke skal opdateres.

Automatisk, med basispakkens scripts: ved siden af dens mappe `Silverdash360` ligger `install_updates.cmd` og `install_updates.command`, der downloader den nyeste udgivelse fra GitHub, kontrollerer den og lægger dens filer i mappen.

- **Windows 10 eller nyere**: dobbeltklik på `install_updates.cmd`.
- **macOS 12 eller nyere**: dobbeltklik på `install_updates.command`. Hvis macOS siger, at det ikke kan tjekke den for skadelig software, så højreklik på den, vælg **Åbn** og derefter **Åbn** igen; eller kør `bash install_updates.command` i Terminal.

Eller i hånden:

1. Download zip-filen til den [nyeste udgivelse](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub, for eksempel `Silverdash360-0.5.0.zip`.
2. Pak alt i den ud i mappen `Silverdash360`, og erstat de filer, der ligger der. `LICENSE.md`, `INSTALL.txt` og `NativeImage.txt` kan udelades.

Kopiér derefter mappen `Silverdash360` til konsollen oven i den gamle, og erstat dens filer. Dine indstillinger og dit bibliotek i dens mappe `Data` forbliver, som de er. Runtime-filerne er de samme i alle basispakker, så en ældre basispakke, der er opdateret på denne måde, er lige så god som en ny.

Hvis du installerede Silverdash360 over en runtime, du selv har lavet, i stedet for basispakken, og den ikke er den samme som den, `NativeImage.txt` angiver, så udelad `Silverdash360.ni.dll`: Silverdash360 starter ikke med den over en anden runtime. Det sørger scriptene selv for.

Version 0.1.0 søger ikke efter opdateringer, så opdateringen fra den til 0.1.1 eller nyere sker i hånden én gang.

## Hvilken version du har

**Version** i indstillingerne viser den, for eksempel `0.1.1, build 50 (commit 80c3ccc)`.
