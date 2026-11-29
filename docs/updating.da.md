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

På en pc lægger basispakkens `install_updates.cmd` (Windows) eller `install_updates.command` (macOS) den nyeste udgivelse i dens mappe `Silverdash360`, klar til at kopiere til konsollen: se [Tilføj den nyeste opdatering](install.md#2-add-the-latest-update). I hånden downloader du zip-filen til den [nyeste udgivelse](https://github.com/Digiex/Silverdash360/releases/latest) og kopierer indholdet over filerne i Silverdash360's mappe på konsollen, så de erstattes. Runtime-filerne forbliver, som de er. Hvis du installerede Silverdash360 over en runtime, du selv har lavet, i stedet for basispakken, og den ikke er den samme som den, `NativeImage.txt` angiver, så udelad `Silverdash360.ni.dll`: Silverdash360 starter ikke med den over en anden runtime.

Version 0.1.0 søger ikke efter opdateringer, så opdateringen fra den til 0.1.1 eller nyere sker i hånden én gang.

## Hvilken version du har

**Version** i indstillingerne viser den, for eksempel `0.1.1, build 50 (commit 80c3ccc)`.
