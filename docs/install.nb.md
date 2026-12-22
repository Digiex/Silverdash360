# Installering { #installing }

Silverdash360 er én nedlasting fra [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): en mappe med alt det trenger, som du kopierer til konsollen.

## Dette trenger du { #what-you-need }

- **En Xbox 360 som kjører homebrew** (RGH eller JTAG). Silverdash360 er ikke signert for en vanlig konsoll, så det starter ikke på en slik.
- **En måte å kopiere filer til konsollen på**, for eksempel en FTP-klient eller en USB-stasjon.

## 1. Last det ned { #1-download-it }

Last ned **`Silverdash360-Xbox360-<version>.zip`** fra den [nyeste utgivelsen](https://github.com/Digiex/Silverdash360/releases/latest), for eksempel `Silverdash360-Xbox360-1.0.0.zip`, og pakk den ut i en ny mappe som heter `Silverdash360`.

!!! note "Hvilken fil?"
    En utgivelse har flere zip-filer. For en ny installasjon på konsollen, eller for å oppdatere det for hånd, trenger du bare `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` er for konsoller som fortsatt kjører Silverdash360 0.5.0 eller eldre: oppdateringsfunksjonen der henter den selv og går videre til den nye versjonen (se [Oppdatering](updating.md#from-050-or-older)). Ikke installer den for hånd.
    - `Silverdash360-<version>.zip` er de samme filene for `install_updates`-skriptene i den gamle grunnpakken. Du trenger den ikke.
    - `Silverdash360-Windows-<version>.zip` er Silverdash360 for PC: se [På en PC](pc.md).

    Grunnpakken fra Digiex trengs ikke lenger: zip-filen har alt, med lisensen sin i `LICENSE.md` og lisensene for programvaren i den i `THIRD-PARTY-NOTICES.md` og mappen `licenses`.

## 2. Kopier det til konsollen { #2-copy-it-to-the-console }

Kopier mappen `Silverdash360` til konsollens harddisk, for eksempel til `Hdd1:\Apps\Silverdash360`, over FTP eller fra en USB-stasjon.

## 3. Start det { #3-start-it }

Start `default.xex` i den mappen med filbehandleren eller launcheren din. Ved første oppstart blir du ønsket velkommen med noen grunnleggende innstillinger, for eksempel å starte FTP-serveren med Silverdash360 (se [Velkomstskjerm](settings.md#welcome-screen)), og det leser hver pakke på konsollen, noe som tar et minutt eller to med en stor samling; spillene og appene fylles inn underveis, og senere oppstarter går raskt.

Silverdash360 lagrer innstillingene sine, biblioteket det har lest og omslagsbildene det har lastet ned i en mappe `Data` ved siden av `default.xex`. Sletter du `Data`, starter det helt på nytt.

## Neste steg { #next }

- Nye versjoner installerer seg selv når du sier ja: se [Oppdatering](updating.md).
- For å finne frem, se [Finne frem](getting-around.md).
- Hvis noe ikke er som det skal, se [Feilsøking](troubleshooting.md).
- For å bygge Silverdash360 selv, se [Utvikling](development.md).
