# Installeren { #installing }

Silverdash360 is één download van [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): een map met alles wat het nodig heeft, die je naar de console kopieert.

## Wat je nodig hebt { #what-you-need }

- **Een Xbox 360 die homebrew draait** (RGH of JTAG). Silverdash360 is niet ondertekend voor een retailconsole, dus het start daar niet op.
- **Een manier om bestanden naar de console te kopiëren**, zoals een FTP-client of een USB-station.

## 1. Downloaden { #1-download-it }

Download bij de [nieuwste release](https://github.com/Digiex/Silverdash360/releases/latest) **`Silverdash360-Xbox360-<version>.zip`**, zoals `Silverdash360-Xbox360-1.0.0.zip`, en pak het uit in een nieuwe map met de naam `Silverdash360`.

!!! note "Welk bestand?"
    Een release heeft meerdere zips. Voor een nieuwe installatie op de console, of om met de hand bij te werken, heb je alleen `Silverdash360-Xbox360-<version>.zip` nodig.

    - `AutoUpdate.zip` is voor consoles waarop nog Silverdash360 0.5.0 of ouder draait: de updatefunctie daarvan haalt het zelf op en stapt over op de nieuwe versie (zie [Bijwerken](updating.md#from-050-or-older)). Installeer het niet met de hand.
    - `Silverdash360-<version>.zip` bevat dezelfde bestanden, voor de `install_updates`-scripts van het oude basispakket. Je hebt het niet nodig.
    - `Silverdash360-Windows-<version>.zip` is Silverdash360 voor een pc: zie [Op een pc](pc.md).

    Het basispakket van Digiex is niet meer nodig: de zip bevat alles, met de eigen licentie in `LICENSE.md` en die van de software erin in `THIRD-PARTY-NOTICES.md` en de map `licenses`.

## 2. Naar de console kopiëren { #2-copy-it-to-the-console }

Kopieer de map `Silverdash360` via FTP of vanaf een USB-station naar de harde schijf van de console, bijvoorbeeld naar `Hdd1:\Apps\Silverdash360`.

## 3. Starten { #3-start-it }

Start `default.xex` in die map met je bestandsbeheerder of launcher. De eerste start verwelkomt je met een paar basisinstellingen, zoals de FTP-server met Silverdash360 laten starten (zie [Welkomstscherm](settings.md#welcome-screen)), en leest elk pakket op de console, wat bij een grote verzameling een minuut of twee duurt; de games en apps verschijnen gaandeweg, en latere starts zijn snel.

Silverdash360 bewaart zijn instellingen, de ingelezen bibliotheek en de gedownloade hoesjes in een map `Data` naast `default.xex`. Als je `Data` verwijdert, begint het opnieuw.

## Verder { #next }

- Nieuwe versies installeren zichzelf wanneer je dat zegt: zie [Bijwerken](updating.md).
- Om wegwijs te worden, zie [Rondkijken](getting-around.md).
- Als er iets niet klopt, zie [Problemen oplossen](troubleshooting.md).
- Om Silverdash360 zelf te bouwen, zie [Ontwikkeling](development.md).
