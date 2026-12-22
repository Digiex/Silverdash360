# Opdatering { #updating }

Silverdash360 søger efter en ny version på GitHub nogle sekunder efter, at det er startet, når du har ladet controlleren være et øjeblik. Konsollen skal være på internettet; Xbox LIVE er ikke nødvendigt.

Når der er en ny version, viser det, hvad der er nyt i den, og spørger:

| Valg | |
|---|---|
| **Opdater nu** | Downloader den nye version, installerer den og starter den. |
| **Senere** (eller B) | Spørger igen, næste gang Silverdash360 starter. |
| **Spring denne version over** | Spørger ikke om denne version igen. En nyere tilbydes som sædvanlig. |

**Søg efter opdateringer** i indstillingerne søger når som helst, og tilbyder også en version, du har sprunget over.

## Sådan installeres en opdatering { #how-an-update-installs }

Silverdash360 downloader udgivelsens `Silverdash360-Xbox360-<version>.zip` og kontrollerer den mod udgivelsen på GitHub, før noget ændres: dens størrelse og SHA-256 skal passe. Derefter lægger det hver ny fil ved siden af den, den erstatter, bytter dem om og starter igen. Zip-filen er hele Silverdash360, også den runtime, det kører på, og dets kompilerede kode, så alle dele udskiftes sammen. Hvis et trin mislykkes, lægges de gamle filer tilbage, og det fortsætter som før. Dine indstillinger og dit bibliotek i mappen `Data` forbliver, som de er.

De filer, det erstatter, og biblioteksfiler, som den nye version ikke længere bruger, lægges i en mappe `bak` ved siden af `default.xex`. Den har den version, du havde, indtil den næste opdatering, så du kan [gå tilbage til den](troubleshooting.md#going-back-to-the-version-before). Du kan godt slette mappen.

## Fra 0.5.0 eller ældre { #from-050-or-older }

Versioner til og med 0.5.0 kører på Silverlight. Deres opdateringsfunktion kan ikke installere den nye version direkte, så det sker i to trin, som begge klarer sig selv:

1. Den gamle version tilbyder opdateringen som sædvanlig. **Opdater nu** installerer `AutoUpdate.zip` fra udgivelsen, en sidste Silverlight-version (0.5.2), hvis eneste opgave er at gå videre, og starter den.
2. Nogle sekunder efter at hubben vises, downloader 0.5.2 `Silverdash360-Xbox360-<version>.zip`, installerer den uden at spørge og starter den nye version. Det tager et minut eller to, længere fra et USB-drev.

Hvis du allerede har 0.5.1, kan den ikke downloade den nye version: [opdater i hånden](#updating-by-hand) i stedet. Dine indstillinger bliver.

Lad konsollen være, indtil den nye version starter. Hvis noget går galt, for eksempel at netværket falder ud, siger 0.5.2 det og kører videre. Næste gang den starter, viser den opdateringsskærmen, og **Opdater nu** dér prøver igen. Hvis Silverdash360 lukker under skiftet i stedet for at starte igen, så start det selv: det fortsætter, hvor det var.

Hvis skærmen forbliver sort eller frosset i mere end to minutter, når en version starter den næste, så sluk konsollen og tænd den igen; skiftet fortsætter af sig selv. Det er set på konsoller, der starter Silverdash360 med DashLaunch og indlæser et stealth-plugin (Proto).

Dine indstillinger, dit bibliotek og dine temaer følger med. Den gamle version, også dens runtime, ligger i mappen `bak`. Velkomstskærmen vises en gang til med de indstillinger, der er nye.

## Opdatering i hånden { #updating-by-hand }

Uden internet på konsollen henter du opdateringen på en pc og kopierer filerne over:

1. Download `Silverdash360-Xbox360-<version>.zip` fra den [nyeste udgivelse](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub.
2. Pak den ud, kopier dens filer over i mappen `Silverdash360` på konsollen, og erstat de filer, der ligger der.

Dine indstillinger og dit bibliotek i dens mappe `Data` forbliver, som de er. Det virker fra alle ældre versioner, også dem til Silverlight.

Den gamle basispakkes `install_updates.cmd` og `install_updates.command` virker også stadig: de bruger udgivelsens `Silverdash360-<version>.zip`, som har de samme filer.

## Hvilken version du har { #which-version-you-have }

**Version** i indstillingerne viser den, for eksempel `1.0.0, build 120 (commit 7e1b3a3)`.
