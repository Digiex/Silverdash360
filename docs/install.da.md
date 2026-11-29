# Installation

Silverdash360 består af to dele: en basispakke med alt, hvad det skal bruge for at køre, fra [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), og filerne fra den nyeste opdatering på [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), som lægges oven i.

## Det skal du bruge

- **En Xbox 360, der kører homebrew** (RGH eller JTAG). Silverdash360 er ikke signeret til en almindelig konsol, så det starter ikke på en sådan.
- **En måde at kopiere filer til konsollen på**, for eksempel en FTP-klient eller et USB-drev.

## 1. Download basispakken

Download basispakken, for eksempel `Silverdash360-0.5.0-console.zip`, fra det første indlæg i [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), og pak den ud. Den har en mappe `Silverdash360` med alt, hvad Silverdash360 skal bruge.

<a id="2-add-the-latest-update"></a>
## 2. Tilføj den nyeste opdatering

Basispakken opdateres ikke med hver version, så tilføj filerne fra den nyeste. Ved siden af mappen `Silverdash360` ligger to scripts, der gør det: de downloader den nyeste udgivelse fra GitHub, kontrollerer den og lægger dens filer i mappen:

- **Windows 10 eller nyere**: dobbeltklik på `install_updates.cmd`.
- **macOS 12 eller nyere**: dobbeltklik på `install_updates.command`. Hvis macOS siger, at det ikke kan tjekke den for skadelig software, så højreklik på den, vælg **Åbn** og derefter **Åbn** igen; eller kør `bash install_updates.command` i Terminal.

De udelader native images, ligesom konsollens egen opdatering gør, når pakkens runtime ikke er den, de blev lavet til. Kør et af dem igen, når der er en nyere udgivelse, før du kopierer mappen til konsollen.

Eller i hånden:

1. Download zip-filen til den [nyeste udgivelse](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub, for eksempel `Silverdash360-0.5.0.zip`.
2. Pak alt i den ud i basispakkens mappe `Silverdash360`, og erstat de filer, der ligger der. `LICENSE.md`, `INSTALL.txt` og `NativeImage.txt` kan udelades.

Hvis den nyeste udgivelse har samme version som basispakken, er der intet at tilføje.

## 3. Kopier det til konsollen

Kopier mappen `Silverdash360` til konsollens harddisk, for eksempel til `Hdd1:\Apps\Silverdash360`, over FTP eller fra et USB-drev.

## 4. Start det

Start `default.xex` i den mappe med din filhåndtering eller launcher. Første gang bliver du budt velkommen med nogle grundlæggende indstillinger, for eksempel at starte FTP-serveren med Silverdash360 (se [Velkomstskærm](settings.md#welcome-screen)), og det læser hver pakke på konsollen, hvilket tager et minut eller to med en stor samling; spillene og apps fyldes ind undervejs, og senere starter går hurtigt.

Silverdash360 gemmer sine indstillinger, det bibliotek, det har læst, og de omslagsbilleder, det har downloadet, i en mappe `Data` ved siden af `default.xex`. Sletter du `Data`, starter det helt forfra.

## Næste skridt

- Nye versioner installerer sig selv, når du siger til: se [Opdatering](updating.md).
- For at finde rundt, se [Find rundt](getting-around.md).
- For at bygge Silverdash360 selv, eller lave basispakken ud fra den app, det kører på, se [Udvikling](development.md).
