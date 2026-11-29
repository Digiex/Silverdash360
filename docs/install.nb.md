# Installering

Silverdash360 består av to deler: en grunnpakke med alt det trenger for å kjøre, fra [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), og filene fra den nyeste oppdateringen på [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), som legges oppå.

## Dette trenger du

- **En Xbox 360 som kjører homebrew** (RGH eller JTAG). Silverdash360 er ikke signert for en vanlig konsoll, så det starter ikke på en slik.
- **En måte å kopiere filer til konsollen på**, for eksempel en FTP-klient eller en USB-stasjon.

## 1. Last ned grunnpakken

Last ned grunnpakken, for eksempel `Silverdash360-0.5.0-console.zip`, fra det første innlegget i [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), og pakk den ut. Den har en mappe `Silverdash360` med alt Silverdash360 trenger.

## 2. Legg til den nyeste oppdateringen

Grunnpakken oppdateres ikke med hver versjon, så legg til filene fra den nyeste. Ved siden av mappen `Silverdash360` ligger to skript som gjør det: de laster ned den nyeste utgivelsen fra GitHub, kontrollerer den og legger filene i mappen:

- **Windows 10 eller nyere**: dobbeltklikk på `install_updates.cmd`.
- **macOS 12 eller nyere**: dobbeltklikk på `install_updates.command`. Hvis macOS sier at det ikke kan se etter skadelig programvare i den, høyreklikker du på den, velger **Åpne** og deretter **Åpne** igjen; eller kjør `bash install_updates.command` i Terminal.

De utelater native images, slik konsollens egen oppdatering gjør, når pakkens runtime ikke er den de ble laget for. Kjør ett av dem igjen når det kommer en nyere utgivelse, før du kopierer mappen til konsollen.

Eller for hånd:

1. Last ned zip-filen for den [nyeste utgivelsen](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub, for eksempel `Silverdash360-0.5.0.zip`.
2. Pakk ut alt i den til grunnpakkens mappe `Silverdash360`, og erstatt filene som ligger der. `LICENSE.md`, `INSTALL.txt` og `NativeImage.txt` kan utelates.

Hvis den nyeste utgivelsen har samme versjon som grunnpakken, er det ingenting å legge til.

## 3. Kopier det til konsollen

Kopier mappen `Silverdash360` til konsollens harddisk, for eksempel til `Hdd1:\Apps\Silverdash360`, over FTP eller fra en USB-stasjon.

## 4. Start det

Start `default.xex` i den mappen med filbehandleren eller launcheren din. Ved første oppstart blir du ønsket velkommen med noen grunnleggende innstillinger, for eksempel å starte FTP-serveren med Silverdash360 (se [Velkomstskjerm](settings.md#welcome-screen)), og det leser hver pakke på konsollen, noe som tar et minutt eller to med en stor samling; spillene og appene fylles inn underveis, og senere oppstarter går raskt.

Silverdash360 lagrer innstillingene sine, biblioteket det har lest og omslagsbildene det har lastet ned i en mappe `Data` ved siden av `default.xex`. Sletter du `Data`, starter det helt på nytt.

## Neste steg

- Nye versjoner installerer seg selv når du sier ja: se [Oppdatering](updating.md).
- For å finne frem, se [Finne frem](getting-around.md).
- For å bygge Silverdash360 selv, eller lage grunnpakken fra appen det kjører på, se [Utvikling](development.md).
