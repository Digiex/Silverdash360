# Games en apps { #games-and-apps }

De secties **games** en **apps** zijn planken met alles wat op de harde schijf en de USB-stations van de console is geïnstalleerd. Elke titel heeft zijn hoesje uit [x360db](https://github.com/xenia-manager/x360db), een archief van de afbeeldingen uit de Xbox Marketplace, of anders uit de Xbox Marketplace zelf, waar het eigen dashboard van de console het vandaan haalt, of de eigen afbeelding van het pakket.

**Xbox Dashboard** staat altijd tussen de apps: het start het eigen dashboard van de console uit het flashgeheugen. Het start dat dashboard ook als Silverdash360 is ingesteld als standaarddashboard, zoals met DashLaunch, wat vertrekken naar het standaarddashboard niet zou doen.

| | |
|---|---|
| ![Games als hoesjes](images/games-covers.webp) | ![Games als lijst](images/games-list.webp) |
| ![Apps als hoesjes](images/apps-covers.webp) | ![Apps als lijst](images/apps-list.webp) |

## Wat er staat { #whats-listed }

- **Xbox 360-games**: geïnstalleerde discs, Games on Demand en Arcade, Indie- en XNA-games, en demo's.
- **Games van de originele Xbox**, elk als eigen titel: geïnstalleerde, en games die als map met een `default.xbe` in `Games` of een [gescande map](settings.md#scan-folders) staan, zoals `Games\OG\Halo`. Een game in een map krijgt de naam uit zijn `default.xbe` en start in de eigen emulator van de originele Xbox op de console, zoals het Xbox Dashboard een disc start: de emulator moet geïnstalleerd zijn, en hij draait de games die de emulator ondersteunt.
- **Apps**, zoals media-apps, die aan hun titel-ID van games worden onderscheiden.
- **Homebrew**: een `default.xex` in elke map van de mappen `Apps` en `Games` van een station (`Hdd1`, `Usb0` tot `Usb2`), en `.xex`-bestanden direct in `Apps`. Een map van `Apps` zonder `default.xex` start vanaf de `.xex` met de naam van de map, zoals `Aurora\Aurora.xex`, of anders vanaf zijn enige `.xex`; een map met meerdere en geen met de naam van de map staat er niet bij. Elk krijgt de naam van zijn map, tenzij een pakket of je profiel het een naam geeft, of je het een naam geeft met [je eigen afbeeldingen](#your-own-art-and-details).
- **Mappen die je hebt gekozen om te scannen** in [Gescande mappen](settings.md#scan-folders), zoals `Games\360`, waarin wordt gezocht zoals in `Games` en `Apps`.
- **Uitvoerbare bestanden die je hebt toegevoegd** in de [bestandsbrowser](settings.md#file-browser) met Y, waar ze ook staan, op de plank die je hebt gekozen: **Games** of **Apps**. Een bestand dat al in `Apps` of `Games` staat, gaat naar de plank die je hebt gekozen. Een `default.xex` krijgt de naam van zijn map, een andere `.xex` zijn eigen naam, en beide kunnen [je eigen afbeeldingen](#your-own-art-and-details) ernaast hebben.
- **QuickBoot-snelkoppelingen** verschijnen als de app of game die ze starten; een snelkoppeling en de map die ze start, staan er één keer.
- **Titels zonder iets om te starten**, zoals een game waarvan alleen opgeslagen games of uitbreidingen over zijn, zijn verborgen tot je ze toont met de opties van de plank.

Silverdash360 bewaart wat het heeft gelezen, zodat het snel start. Bij het starten toont het de bibliotheek die het heeft opgeslagen en zoekt het alleen naar wat games en apps start, en naar thema's, als die komen en gaan; de uitbreidingen, updates en opgeslagen games van een titel worden opnieuw weergegeven als je de pagina ervan opent. **Bibliotheek vernieuwen** in de instellingen leest alles opnieuw.

Hoesjes en winkelgegevens worden op de achtergrond gedownload en bewaard in de map `Data\Art`, zodat ze daarna ook zonder internet beschikbaar zijn. Het hoesje, de achtergrond, de banner en de tegel komen eerst uit x360db, tenzij ze al uit de Marketplace zijn bewaard, en het hoesje van een game van de originele Xbox dat x360db niet heeft uit [xdb](https://github.com/xemu-project/xdb). De winkelgegevens, de beschrijving, het genre, de ontwikkelaar, de uitgever en de releasedatum, komen ook uit x360db, of uit de Marketplace voor een titel die x360db niet heeft; schermafbeeldingen komen uit de Marketplace. Een titel die geen van beide kent, krijgt een hoesje van zijn soort met zijn pictogram of zijn initialen.

## Je eigen afbeeldingen en gegevens { #your-own-art-and-details }

Een game of app die als map staat, een `default.xex` (of de eigen `.xex` van een app, zoals `Aurora.xex`) in een map van `Apps` of `Games`, kan eigen afbeeldingen, een eigen naam en een eigen beschrijving hebben. Maak een map met de naam `Silverdash360Art` naast de `.xex`, ingedeeld zoals de map van een titel in [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Bestand | Wat het is | Grootte |
|---|---|---|
| `artwork\boxart.jpg` | De voorkant van het hoesje op de pagina van de titel | 219 bij 300 (of die verhouding) |
| `artwork\background.jpg` | De achtergrond achter de pagina van de titel | 1280 bij 720 |
| `artwork\icon.png` | De tegel op de planken | 64 bij 64 of groter, vierkant |
| `info.json` | De naam, beschrijving, uitgever, ontwikkelaar, genre en releasedatum | |

Elk bestand is optioneel, en de afbeeldingen kunnen ook direct in `Silverdash360Art` staan in plaats van in `artwork`. Afbeeldingen zijn JPEG of PNG, tot 8 MB per stuk. De map van een titel uit x360db kan er zo in worden gekopieerd: het `info.json` en de map `artwork` ervan zijn wat Silverdash360 leest.

`info.json` is dat van x360db: alleen `title` is nodig, en al het andere kan worden weggelaten.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Wat in `Silverdash360Art` staat, gaat voor alles wat is gedownload en voor de naam en beschrijving die de bestanden van de game geven. Silverdash360 leest de map alleen, en de game kijkt er nooit in, dus hij zit de eigen bestanden van de game niet in de weg. Een nieuwe naam verschijnt zodra de bibliotheek opnieuw is gelezen, bij de volgende start of met **Bibliotheek vernieuwen**; afbeeldingen verschijnen de volgende keer dat de titel wordt getoond.

## Hoesjes en lijsten { #covers-and-lists }

Y wisselt een plank tussen hoesjes, twee rijen die zijwaarts schuiven, en een lijst met groottes en de voortgang in prestaties. LT en RT gaan een scherm tegelijk verder.

Een plank die op naam is gesorteerd en lang genoeg is, heeft een lettertegel boven de titels van elke letter. A op een letter toont alleen de letters, om door de plank te springen; nog eens A op een letter toont alles weer, met die letter op de plek waar hij stond.

## De opties van de plank { #the-shelfs-options }

BACK op een plank opent de opties ervan. A wijzigt een instelling, X zet die een stap terug en B is klaar; de plank volgt meteen en onthoudt ze:

| Optie | |
|---|---|
| **Tonen** | Geïnstalleerde titels (de standaard), een soort (Xbox 360-games, Arcade, Indie en XNA, Demo's, Originele Xbox, Homebrew), de niet-geïnstalleerde titels, of alles |
| **Opgeslagen op** | Een station, of alle |
| **Sorteren op** | Naam, grootte of laatst gespeeld |
| **Weergave** | Covers of een lijst |
| **A-knop** | Of A een titel speelt of de details ervan toont; START doet het andere |

## De details van een titel { #a-titles-details }

De pagina van een titel heeft zijn achtergrond, de beschrijving uit de winkel, de ontwikkelaar, het genre en de releasedatum, en twee lijsten waartussen LB en RB wisselen: **prestaties**, je voortgang erin, als je bent aangemeld en het hebt gespeeld, en **inhoud**, wat ervoor is opgeslagen (de game, titelupdates, uitbreidingen, opgeslagen games) met de groottes. **Spelen** start het, met **Spelen vanaf disc** als de disc in het station zit, een **Disc spelen** voor elke disc van een game met meerdere discs, en een **Versie spelen** voor elke oudere versie van een game die naast de nieuwste staat, zoals arcadegames kunnen hebben; **Prestaties** en **Opgeslagen inhoud** gaan naar de lijsten. Een titel zonder prestaties, zoals een game van de originele Xbox of een app, heeft geen lijst met prestaties.

**Naam wijzigen** geeft de titel een eigen naam met het toetsenbord van de console, die de planken, zoeken en de pagina ervan vanaf dan tonen, in plaats van elke andere. **Eigen naam gebruiken** zet de naam terug die hij had. De namen worden bewaard in `Data\names.txt`.

| | |
|---|---|
| ![Prestaties](images/title-details.webp) | ![Opgeslagen inhoud](images/title-content.webp) |

## Discs { #discs }

Een disc in het station staat voorop in verder spelen, met een schijfje op het hoesje. Een gamedisc start; een disc met bestanden opent in media; een dvd-film, audio-cd of disc van de originele Xbox speelt af in de eigen speler van de console. Voor een game met meerdere discs heeft de pagina ervan een **Disc spelen** voor elke disc. Y op home opent en sluit de lade.
