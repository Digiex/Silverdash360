# Installeren

Silverdash360 bestaat uit twee delen: een basispakket met alles wat het nodig heeft om te draaien, uit de [Silverdash360-thread op Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), en de bestanden van de nieuwste update van [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), die eroverheen gaan.

## Wat je nodig hebt

- **Een Xbox 360 die homebrew draait** (RGH of JTAG). Silverdash360 is niet ondertekend voor een retailconsole, dus het start daar niet op.
- **Een manier om bestanden naar de console te kopiëren**, zoals een FTP-client of een USB-station.

## 1. Het basispakket downloaden

Download het basispakket, zoals `Silverdash360-0.5.0-console.zip`, uit het eerste bericht van de [Silverdash360-thread op Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), en pak het uit. Het bevat een map `Silverdash360` met alles wat Silverdash360 nodig heeft.

## 2. De nieuwste update toevoegen

Het basispakket wordt niet bij elke versie bijgewerkt, dus voeg de bestanden van de nieuwste eraan toe. Naast de map `Silverdash360` staan twee scripts die dat doen: ze downloaden de nieuwste release van GitHub, controleren die en zetten de bestanden in de map:

- **Windows 10 of later**: dubbelklik op `install_updates.cmd`.
- **macOS 12 of later**: dubbelklik op `install_updates.command`. Als macOS zegt dat het niet kan controleren op schadelijke software, klik er dan met de rechtermuisknop op, kies **Open** en daarna nogmaals **Open**; of voer `bash install_updates.command` uit in Terminal.

Net als de update op de console zelf laten ze de native images weg wanneer de runtime van het pakket niet de runtime is waarvoor ze zijn gemaakt. Voer er opnieuw een uit wanneer er een nieuwere release is, voordat je de map naar de console kopieert.

Of met de hand:

1. Download de zip van de [nieuwste release](https://github.com/Digiex/Silverdash360/releases/latest) op GitHub, zoals `Silverdash360-0.5.0.zip`.
2. Pak alles daarin uit in de map `Silverdash360` van het basispakket en vervang de bestanden die er al staan. `LICENSE.md`, `INSTALL.txt` en `NativeImage.txt` kun je weglaten.

Als de nieuwste release dezelfde versie heeft als het basispakket, is er niets toe te voegen.

## 3. Naar de console kopiëren

Kopieer de map `Silverdash360` via FTP of vanaf een USB-station naar de harde schijf van de console, bijvoorbeeld naar `Hdd1:\Apps\Silverdash360`.

## 4. Starten

Start `default.xex` in die map met je bestandsbeheerder of launcher. De eerste start verwelkomt je met een paar basisinstellingen, zoals de FTP-server met Silverdash360 laten starten (zie [Welkomstscherm](settings.md#welcome-screen)), en leest elk pakket op de console, wat bij een grote verzameling een minuut of twee duurt; de games en apps verschijnen gaandeweg, en latere starts zijn snel.

Silverdash360 bewaart zijn instellingen, de ingelezen bibliotheek en de gedownloade hoesjes in een map `Data` naast `default.xex`. Als je `Data` verwijdert, begint het opnieuw.

## Verder

- Nieuwe versies installeren zichzelf wanneer je dat zegt: zie [Bijwerken](updating.md).
- Om wegwijs te worden, zie [Rondkijken](getting-around.md).
- Om Silverdash360 zelf te bouwen, of het basispakket te maken uit de app waarop het draait, zie [Ontwikkeling](development.md).
