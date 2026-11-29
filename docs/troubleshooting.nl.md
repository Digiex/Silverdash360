# Problemen oplossen { #troubleshooting }

## Het start niet, of gaat terug naar het dashboard van de console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Controleer of de map alles uit het basispakket bevat (`default.xex`, `xcoreclr.dll`, `agcore.dll` en de rest) en de bestanden van de update daaroverheen (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Zie [Installeren](install.md).
- Een runtime die je zelf hebt gemaakt, moet uit Plex v0.0.0.7 komen: zie [De runtime](development.md#the-runtime).
- De console moet homebrew draaien.

## Een game of app ontbreekt { #a-game-or-app-is-missing }

- De planken tonen alleen geïnstalleerde titels. BACK op de plank, **Tonen**, **Alles** toont ook de rest.
- **Bibliotheek vernieuwen** in de instellingen leest alle pakketten opnieuw.
- Er wordt naar homebrew gezocht in de mappen `Apps` en `Games` van `Hdd1` en `Usb0` tot `Usb2`, elk een map met een `default.xex` erin. De map van een app in `Apps` zonder zo'n bestand heeft een `.xex` met de naam van de map nodig (`Aurora\Aurora.xex`), of maar één `.xex`.

## Een uitbreiding, opgeslagen game of gedownloade video ontbreekt { #an-add-on-save-or-downloaded-video-is-missing }

Bij het starten wordt alleen gezocht naar nieuwe games, apps en thema's. De uitbreidingen, updates en opgeslagen games van een titel worden opnieuw gelezen als je de pagina ervan opent; **Bibliotheek vernieuwen** in de instellingen leest alles, ook gedownloade video's.

## Het hoesje of het thema ontbreekt { #the-box-art-or-the-theme-is-missing }

- Hoesjes komen uit x360db, of anders uit de Xbox Marketplace, de eerste keer dat een titel wordt getoond, dus de console heeft één keer internet nodig. Een titel die geen van beide heeft, krijgt een hoesje van zijn soort.
- Het thema dat in gebruik is, wordt bewaard, zodat het bij het starten meteen verschijnt. De eerste keer, of nadat je een ander hebt gekozen, verschijnt het zodra het pakket ervan is gevonden.
- Elk profiel heeft zijn eigen thema, en er is er ook een voor als niemand is aangemeld: zie [Thema's](settings.md#themes).

## Een video speelt niet af { #a-video-doesnt-play }

Zie [Media](media.md#formats) voor de indelingen die de console afspeelt. MKV- en AVI-bestanden worden weergegeven, maar kunnen niet worden afgespeeld.

## Een mediaserver staat er niet bij { #a-media-server-isnt-listed }

Zie [Mediaservers](media.md#media-servers).

## Opnieuw beginnen { #starting-afresh }

Silverdash360 bewaart zijn instellingen, de ingelezen bibliotheek, de hoesjes en zijn logboeken in de map `Data` naast zijn `default.xex`. Verwijder de map, of een bestand erin, om zonder te beginnen:

| In `Data` | |
|---|---|
| `settings.txt` | Je opties voor de planken en andere instellingen |
| `library.bin` | De games, apps en andere pakketten van de console die het heeft gelezen, hetzelfde voor elk profiel, zodat het snel start |
| `Profiles` | De eigen pakketten van elk profiel, zoals de opgeslagen games en thema's, een bestand per profiel |
| `ThemeChoice` | Het thema dat elk profiel heeft gekozen, en dat voor als niemand is aangemeld |
| `CurrentTheme` | Het thema dat voor elk profiel in gebruik is, zodat het meteen verschijnt |
| `CustomTheme` | De thema's die in de thema-editor zijn gemaakt, van elk profiel en van niemand aangemeld |
| `SavedThemes` | De thema's die met **Opslaan als...** zijn opgeslagen, voor iedereen |
| `Art` | De hoesjes en winkelgegevens die het heeft gedownload |
| `Logs` | Wat het heeft gedaan: `silverdash.log` voor deze keer, `silverdash.log.last` voor de keer daarvoor |

Als niets hiervan helpt, [meld het probleem](issues.md#reporting-a-problem) dan op GitHub; `Logs\silverdash.log.last` van de keer dat het misging, helpt.
