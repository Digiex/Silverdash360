# Installation { #installing }

Silverdash360 er én download fra [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): en mappe med alt, hvad det skal bruge, som du kopierer til konsollen.

## Det skal du bruge { #what-you-need }

- **En Xbox 360, der kører homebrew** (RGH eller JTAG). Silverdash360 er ikke signeret til en almindelig konsol, så det starter ikke på en sådan.
- **En måde at kopiere filer til konsollen på**, for eksempel en FTP-klient eller et USB-drev.

## 1. Download det { #1-download-it }

Download **`Silverdash360-Xbox360-<version>.zip`** fra den [nyeste udgivelse](https://github.com/Digiex/Silverdash360/releases/latest), for eksempel `Silverdash360-Xbox360-1.0.0.zip`, og pak den ud i en ny mappe med navnet `Silverdash360`.

!!! note "Hvilken fil?"
    En udgivelse har flere zip-filer. Til en ny installation på konsollen, eller for at opdatere i hånden, skal du kun bruge `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` er til konsoller, der stadig kører Silverdash360 0.5.0 eller ældre: deres opdateringsfunktion henter den selv og går videre til den nye version (se [Opdatering](updating.md#from-050-or-older)). Installer den ikke i hånden.
    - `Silverdash360-<version>.zip` er de samme filer til den gamle basispakkes `install_updates`-scripts. Du har ikke brug for den.
    - `Silverdash360-Windows-<version>.zip` er Silverdash360 til en pc: se [På en pc](pc.md).

    Basispakken fra Digiex er ikke længere nødvendig: zip-filen har det hele, med sin egen licens i `LICENSE.md` og licenserne for den software, den indeholder, i `THIRD-PARTY-NOTICES.md` og mappen `licenses`.

## 2. Kopier det til konsollen { #2-copy-it-to-the-console }

Kopier mappen `Silverdash360` til konsollens harddisk, for eksempel til `Hdd1:\Apps\Silverdash360`, over FTP eller fra et USB-drev.

## 3. Start det { #3-start-it }

Start `default.xex` i den mappe med din filhåndtering eller launcher. Første gang bliver du budt velkommen med nogle grundlæggende indstillinger, for eksempel at starte FTP-serveren med Silverdash360 (se [Velkomstskærm](settings.md#welcome-screen)), og det læser hver pakke på konsollen, hvilket tager et minut eller to med en stor samling; spillene og apps fyldes ind undervejs, og senere starter går hurtigt.

Silverdash360 gemmer sine indstillinger, det bibliotek, det har læst, og de omslagsbilleder, det har downloadet, i en mappe `Data` ved siden af `default.xex`. Sletter du `Data`, starter det helt forfra.

## Næste skridt { #next }

- Nye versioner installerer sig selv, når du siger til: se [Opdatering](updating.md).
- For at finde rundt, se [Find rundt](getting-around.md).
- Hvis noget ikke er, som det skal være, se [Fejlfinding](troubleshooting.md).
- For at bygge Silverdash360 selv, se [Udvikling](development.md).
