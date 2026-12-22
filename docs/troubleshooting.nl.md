# Problemen oplossen { #troubleshooting }

## Het start niet, of gaat terug naar het dashboard van de console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Controleer of de map alle bestanden uit `Silverdash360-Xbox360-<version>.zip` bevat, zoals `default.xex`, `Silverdash360.dll`, de bestanden die op `.ni.dll` eindigen, en de mappen `Fonts` en `ssl`. Als er een bestand ontbreekt, helpt het om de hele inhoud van de zip opnieuw over de map heen te kopiëren. Zie [Installeren](install.md).
- De console moet homebrew draaien.
- Als het nog startte voordat je een plug-in toevoegde of de dashboardstijl wijzigde, zie de volgende sectie. Als er alleen niets te zien is, zie [Geen beeld](#no-picture-after-changing-the-display-mode).
- `default.log` naast `default.xex` zegt hoe ver het kwam: zie [Logboeken](#logs).

## Het start niet meer na een plug-in of een dashboardstijl { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Zet via FTP of op een pc een leeg bestand met een van deze namen naast `default.xex`, en start het opnieuw:

| Bestand | |
|---|---|
| `plugins-off` | Start zonder plug-ins |
| `shell-hub` | Start met de eigen hub van Silverdash360, wat **Dashboardstijl** ook zegt |

Zet daarna de plug-in uit of kies een andere stijl in de instellingen, of verwijder de plug-in in de winkel, en verwijder het bestand. Tot het is verwijderd, gaat elke start zonder.

De namen hebben geen extensie: Windows kan `.txt` aan een nieuw bestand toevoegen, dus zet in Verkenner **Bestandsnaamextensies** aan om dat te zien.

## Het start twee keer na het toevoegen van een plug-in { #it-starts-twice-after-adding-a-plugin }

Nieuwe en bijgewerkte plug-ins en dashboardstijlen worden voor de console gecompileerd de eerste keer dat ze worden gebruikt. Silverdash360 zegt welke, compileert ze allemaal en start vanzelf opnieuw. Laat de console aan tot dat is gebeurd. Het gebeurt één keer voor elke versie van een plug-in, en één keer voor allemaal nadat Silverdash360 zelf is bijgewerkt.

Elk wordt hooguit twee keer geprobeerd. Een die niet kan worden gecompileerd, draait toch, maar langzamer.

## Geen beeld na het wijzigen van de weergavemodus { #no-picture-after-changing-the-display-mode }

Een nieuwe resolutie gaat na 10 seconden terug naar de oude, tenzij je zegt dat je het beeld ziet, dus wacht eerst.

Een modus die je hebt behouden, wordt bij elke start van Silverdash360 gebruikt, ook nadat de console op een andere tv is aangesloten. Als die tv hem niet kan tonen, verdwijnt het beeld wanneer Silverdash360 start en komt het in andere apps terug. Verwijder `display-mode.txt` in de map `Data` om terug te gaan naar de eigen instelling van de console. Als de [debugserver](settings.md#debug-server) aan staat, doet `display.clear` hetzelfde vanaf een pc.

## Een game of app ontbreekt { #a-game-or-app-is-missing }

- De planken tonen alleen geïnstalleerde titels. BACK op de plank, **Tonen**, **Alles** toont ook de rest.
- **Bibliotheek vernieuwen** in de instellingen leest alle pakketten opnieuw.
- Er wordt naar homebrew gezocht in de mappen `Apps` en `Games` van `Hdd1` en `Usb0` tot `Usb2`, elk een map met een `default.xex` erin. De map van een app in `Apps` zonder zo'n bestand heeft een `.xex` met de naam van de map nodig (`Aurora\Aurora.xex`), of maar één `.xex`.

## Een uitbreiding, opgeslagen game of gedownloade video ontbreekt { #an-add-on-save-or-downloaded-video-is-missing }

Bij het starten wordt alleen gezocht naar nieuwe games, apps en thema's. De uitbreidingen, updates en opgeslagen games van een titel worden opnieuw gelezen als je de pagina ervan opent; **Bibliotheek vernieuwen** in de instellingen leest alles, ook gedownloade video's.

## Hoesjes, de winkel of updates laden niet { #art-the-store-or-updates-dont-load }

- Controleer de datum en tijd van de console. Beveiligde verbindingen worden geweigerd als de klok jaren verkeerd staat, wat gebeurt als een console zonder stroom heeft gezeten. **De klok via internet instellen** in de instellingen, standaard aan, stelt de klok in als die ouder is dan jouw versie van Silverdash360; een verkeerde klok die later staat dan dat, wordt niet opgemerkt, dus stel die in bij de instellingen van de console.
- De console moet met internet verbonden zijn. Xbox LIVE is niet nodig, en Xbox LIVE mag geblokkeerd blijven.

## Het hoesje of het thema ontbreekt { #the-box-art-or-the-theme-is-missing }

- Hoesjes komen uit x360db, of anders uit de Xbox Marketplace, de eerste keer dat een titel wordt getoond, dus de console heeft één keer internet nodig. Een titel die geen van beide heeft, krijgt een hoesje van zijn soort.
- Het thema dat in gebruik is, wordt bewaard, zodat het bij het starten meteen verschijnt. De eerste keer, of nadat je een ander hebt gekozen, verschijnt het zodra het pakket ervan is gevonden.
- Elk profiel heeft zijn eigen thema, en er is er ook een voor als niemand is aangemeld: zie [Thema's](settings.md#themes).

## Een video speelt niet af { #a-video-doesnt-play }

- **Deze video is beveiligd tegen kopiëren**: sommige video's die op Xbox LIVE zijn gekocht, zijn versleuteld, en alleen het eigen dashboard van de console kan die afspelen.
- Zie [Media](media.md#formats) voor de indelingen. Een bestand dat gedimd wordt weergegeven, heeft een indeling die Silverdash360 niet kan afspelen, zoals RealMedia.
- De console decodeert video zonder hulp van de grafische chip, dus 1080p-bestanden met een hoge bitrate kunnen haperen. Een 720p-versie van het bestand speelt soepeler af.

## Een mediaserver staat er niet bij { #a-media-server-isnt-listed }

Zie [Mediaservers](media.md#media-servers).

## Opnieuw beginnen { #starting-afresh }

Silverdash360 bewaart zijn instellingen, de ingelezen bibliotheek, de hoesjes en zijn logboeken in de map `Data` naast zijn `default.xex`. Verwijder de map, of een bestand erin, om zonder te beginnen:

| In `Data` | |
|---|---|
| `settings.txt` | Je opties voor de planken en andere instellingen |
| `library.bin` | De games, apps en andere pakketten van de console die het heeft gelezen, hetzelfde voor elk profiel, zodat het snel start |
| `Profiles` | De eigen pakketten van elk profiel, zoals de opgeslagen games en thema's, een bestand per profiel |
| `recent.txt` | Wat je het laatst vanuit Silverdash360 hebt gespeeld |
| `Plugins` | Wat elke plug-in bewaart, een map per plug-in |
| `store-index.json` | De lijst met apps van de winkel, zoals het laatst gedownload |
| `display-mode.txt` | Een weergavemodus die je hebt behouden en die de eigen instellingen van de console niet kunnen vasthouden |
| `ThemeChoice` | Het thema dat elk profiel heeft gekozen, en dat voor als niemand is aangemeld |
| `CurrentTheme` | Het thema dat voor elk profiel in gebruik is, zodat het meteen verschijnt |
| `CustomTheme` | De thema's die in de thema-editor zijn gemaakt, van elk profiel en van niemand aangemeld |
| `SavedThemes` | De thema's die met **Opslaan als...** zijn opgeslagen, voor iedereen |
| `Art` | De hoesjes en winkelgegevens die het heeft gedownload |
| `Screenshots` | Schermafbeeldingen die via de debugserver zijn gemaakt |
| `Logs` | Wat het heeft gedaan: zie [Logboeken](#logs) |

## Logboeken { #logs }

- `Data\Logs\silverdash.log` is wat Silverdash360 deze keer heeft gedaan, en `silverdash.log.last` de keer daarvoor. Ze worden gaandeweg geschreven, dus na een crash zijn ze tot dat punt compleet.
- `default.log` naast `default.xex` bevat dezelfde regels en die van de runtime zelf, al van voordat Silverdash360 zelf draait. Kijk hierin als het niet start. Dat van de keer daarvoor is `default.log.last`.
- Als Silverdash360 vanzelf stopt door een fout, toont de console een melding met wat er misging, de afsluitcode en in welk logboek je moet kijken: meteen, of wanneer Silverdash360 de volgende keer wordt gestart. Een foto ervan helpt bij een probleemmelding. Sommige crashes laten geen melding achter, alleen het logboek.

## Wat er in de map staat { #whats-in-the-folder }

De map bevat Silverdash360 en alles waarop het draait. Naast de bestanden uit de zip kan er dit in staan:

| In de map | | Veilig te verwijderen |
|---|---|---|
| `Data` | Je instellingen, bibliotheek en hoesjes: zie [Opnieuw beginnen](#starting-afresh) | Ja, maar dan begint het opnieuw |
| `bak` | De versie van voor de laatste update: zie [Teruggaan](#going-back-to-the-version-before) | Ja |
| `last-exit.txt` | Waarom het de laatste keer vanzelf stopte, voor de melding bij de volgende start, die het verwijdert | Ja |
| `default.log.last` | `default.log` van de keer daarvoor | Ja |
| `_release` | Een update die wordt uitgepakt | Ja, zolang er geen update bezig is. Elke start verwijdert het |
| `_update` | Een build die met de hulpmiddelen van de ontwikkelaars is gestuurd | Ja |
| `aot` | Plug-ins die voor deze console zijn gecompileerd | Ja. Ze worden opnieuw gecompileerd als ze weer worden gebruikt |
| `Plugins`, `Shells` | Plug-ins en dashboardstijlen | Alleen om ze te verwijderen. De winkel doet dat voor wat die heeft geïnstalleerd |

Bewaar de rest: de `.dll`-bestanden, ook die op `.ni.dll`, `Assets`, `Fonts`, `ssl` (de certificaten waarmee beveiligde verbindingen worden gecontroleerd), en `files.txt` en `ni.txt`, de lijsten waar een update op afgaat.

## Teruggaan naar de vorige versie { #going-back-to-the-version-before }

Een update zet de versie die wordt vervangen in de map `bak` naast `default.xex`. Zo ga je ernaar terug, via FTP vanaf een pc of met een bestandsbeheerder op de console, terwijl Silverdash360 niet draait:

1. Verwijder in de map `Silverdash360` het bestand `default.xex` en elk `.dll`-bestand ernaast.
2. Kopieer alles uit `bak` naar de map `Silverdash360` en vervang de bestanden die er al staan.
3. Start `default.xex`.

Je instellingen in `Data` blijven. `bak` bewaart alleen de laatste versie, tot de volgende update. Als je bijwerkt door bestanden vanaf een pc te kopiëren, komen daar alleen overgebleven bibliotheken in, dus kopieer de map eerst van de console af als je misschien terug wilt.

### Naar 0.5.0, de Silverlight-versie { #going-back-to-050 }

Na de overstap vanaf 0.5.0 of ouder bevat `bak` de volledige 0.5.1, de laatste Silverlight-versie: met de stappen hierboven start die weer. Die biedt de nieuwe versie aan op het updatescherm, waar **Deze versie overslaan** ervoor zorgt dat het niet meer wordt gevraagd. Na de eerste eigen update van de nieuwe versie staat 0.5.1 niet meer in `bak`. Kopieer daarna het oude basispakket met `Silverdash360-0.5.0.zip` van de [releases](https://github.com/Digiex/Silverdash360/releases) naar een eigen map, niet over de nieuwe versie heen.

## In xenia { #in-xenia }

De emulator xenia draait Silverdash360 om eens rond te kijken, maar niet alles werkt daar: er is niemand aangemeld, de winkel heeft geen station om op te installeren, het toetsenbord van de console opent niet, en de pagina Display in **Systeeminstellingen** kan Silverdash360 laten stoppen.

## Kom je er nog niet uit? { #still-stuck }

Als niets hiervan helpt, [meld het probleem](issues.md#reporting-a-problem) dan op GitHub; `Logs\silverdash.log.last` van de keer dat het misging, helpt.
