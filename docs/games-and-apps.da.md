# Spil og apps { #games-and-apps }

Sektionerne **spil** og **apps** er hylder med alt, hvad der er installeret på konsollens harddisk og USB-drev. Hver titel har sit omslagsbillede fra [x360db](https://github.com/xenia-manager/x360db), et arkiv over Xbox Marketplaces billeder, eller ellers fra Xbox Marketplace selv, hvor konsollens eget dashboard henter det, eller pakkens eget billede.

**Xbox Dashboard** er altid blandt apps: den starter konsollens eget dashboard fra dens flashhukommelse. Den starter det dashboard, også hvor Silverdash360 er sat op som standarddashboard, som med DashLaunch; at gå til standarddashboardet ville ikke gøre det.

| | |
|---|---|
| ![Spil som omslag](images/games-covers.webp) | ![Spil som liste](images/games-list.webp) |
| ![Apps som omslag](images/apps-covers.webp) | ![Apps som liste](images/apps-list.webp) |

## Hvad der vises { #whats-listed }

- **Xbox 360-spil**: installerede diske, Games on Demand og Arcade, Indie- og XNA-spil og demoer.
- **Spil til original Xbox**, hvert som sin egen titel: installerede, og dem, der ligger som en mappe med en `default.xbe` i `Games` eller en [scannet mappe](settings.md#scan-folders), for eksempel `Games\OG\Halo`. Et mappespil får navn efter sin `default.xbe` og starter i konsollens egen emulator til original Xbox, ligesom Xbox Dashboard starter en disk: emulatoren skal være installeret, og den kører de spil, emulatoren understøtter.
- **Apps**, for eksempel medieapps, skelnet fra spil på deres titel-id.
- **Homebrew**: en `default.xex` i hver mappe i et drevs mapper `Apps` og `Games` (`Hdd1`, `Usb0` til `Usb2`), og `.xex`-filer direkte i `Apps`. En mappe i `Apps` uden en `default.xex` starter fra den `.xex`, der har mappens navn, for eksempel `Aurora\Aurora.xex`, eller ellers fra dens eneste `.xex`; en med flere og ingen med dens navn vises ikke. Hver får navn efter sin mappe, medmindre en pakke eller din profil navngiver den, eller du navngiver den med [dine egne billeder](#your-own-art-and-details).
- **Mapper, du har valgt at scanne**, under [Scannede mapper](settings.md#scan-folders), for eksempel `Games\360`, der gennemsøges, som `Games` og `Apps` gør.
- **Eksekverbare filer, du har tilføjet** i [filbrowseren](settings.md#file-browser) med Y, hvor de end ligger, på den hylde, du valgte: **Spil** eller **Apps**. En, der allerede ligger i `Apps` eller `Games`, flytter til den hylde, du valgte. En `default.xex` får navn efter sin mappe, en anden `.xex` efter sig selv, og begge kan have [dine egne billeder](#your-own-art-and-details) ved siden af.
- **QuickBoot-genveje** vises som den app eller det spil, de starter; en genvej og den mappe, den starter, vises én gang.
- **Titler uden noget at starte**, for eksempel et spil, hvor kun gemte spil eller tilføjelser er tilbage, er skjult, indtil du viser dem med hyldens indstillinger.

Silverdash360 gemmer det, det har læst, så det starter hurtigt. Ved en start viser det det bibliotek, det har gemt, og søger kun efter det, der starter spil og apps, og efter temaer, efterhånden som de kommer og går; en titels tilføjelser, opdateringer og gemte spil vises igen, når du åbner dens side. **Opdater bibliotek** i indstillingerne læser alt igen.

Omslagsbilleder og butiksoplysninger downloades i baggrunden og gemmes i mappen `Data\Art`, så de er der uden internet bagefter. Omslaget, baggrunden, banneret og feltet kommer først fra x360db, medmindre de allerede er gemt fra Marketplace, og et omslag til et spil til original Xbox, som x360db ikke har, fra [xdb](https://github.com/xemu-project/xdb). Butiksoplysningerne, beskrivelsen, genren, udvikleren, udgiveren og udgivelsesdatoen, kommer også fra x360db, eller fra Marketplace for en titel, x360db ikke har; skærmbilleder kommer fra Marketplace. En titel, som ingen af dem kender, får et omslag for sin slags med sit ikon eller sine initialer.

## Dine egne billeder og oplysninger { #your-own-art-and-details }

Et spil eller en app, der ligger som en mappe, en `default.xex` (eller en apps egen `.xex`, for eksempel `Aurora.xex`) i en mappe i `Apps` eller `Games`, kan have billeder, et navn og en beskrivelse, du selv har lavet. Lav en mappe med navnet `Silverdash360Art` ved siden af dens `.xex`, opbygget som en titels mappe i [x360db](https://github.com/xenia-manager/x360db/tree/main/titles) er:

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

| Fil | Hvad det er | Størrelse |
|---|---|---|
| `artwork\boxart.jpg` | Omslagets forside på titlens side | 219 gange 300 (eller den form) |
| `artwork\background.jpg` | Baggrunden bag titlens side | 1280 gange 720 |
| `artwork\icon.png` | Feltet på hylderne | 64 gange 64 eller større, kvadratisk |
| `info.json` | Navnet, beskrivelsen, udgiveren, udvikleren, genren og udgivelsesdatoen | |

Alle filer er valgfrie, og billederne kan ligge direkte i `Silverdash360Art` i stedet for i `artwork`. Billeder er JPEG eller PNG, op til 8 MB hver. En titels mappe fra x360db kan kopieres ind, som den er: dens `info.json` og mappe `artwork` er det, Silverdash360 læser.

`info.json` er x360db's: kun `title` er nødvendig, og alt andet kan udelades.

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

Det, der ligger i `Silverdash360Art`, går forud for alt downloadet og for det navn og den beskrivelse, spillets filer giver. Silverdash360 læser kun mappen, og spillet kigger aldrig i den, så den kommer ikke i vejen for spillets egne filer. Et nyt navn vises, når biblioteket læses igen, ved næste start eller med **Opdater bibliotek**; billeder vises, næste gang titlen vises.

## Omslag og lister { #covers-and-lists }

Y skifter en hylde mellem omslag, to rækker, der ruller sidelæns, og en liste med størrelser og fremskridt i præstationer. LT og RT flytter en skærm ad gangen.

En hylde, der er sorteret efter navn og lang nok, har et bogstavfelt foran hvert bogstavs titler. A på et bogstav viser kun bogstaverne, så du kan springe gennem hylden; A på et bogstav igen viser alt, med det bogstav, hvor det var.

## Hyldens indstillinger { #the-shelfs-options }

BACK på en hylde åbner dens indstillinger. A skifter en indstilling, X sætter den et trin tilbage, og B er færdig; hylden følger med det samme og husker dem:

| Indstilling | |
|---|---|
| **Vis** | Installerede titler (standard), en slags (Xbox 360-spil, Arcade, Indie og XNA, Demoer, Original Xbox, Homebrew), de titler, der ikke er installeret, eller alt |
| **Gemt på** | Et drev, eller dem alle |
| **Sorter efter** | Navn, størrelse eller sidst spillet |
| **Visning** | Omslag eller liste |
| **A-knap** | Om A spiller en titel eller viser dens detaljer; START gør det andet |

## En titels detaljer { #a-titles-details }

En titels side har dens baggrund, butikkens beskrivelse, udvikler, genre og udgivelsesdato, og to lister, som LB og RB skifter mellem: **præstationer**, dine fremskridt i den, når du er logget på og har spillet den, og **indhold**, det, der er gemt til den (spillet, titelopdateringer, tilføjelser, gemte spil), med størrelser. **Spil** starter den, med **Spil fra disk**, når dens disk er i drevet, og et **Spil disk** for hver disk i et spil med flere, og et **Spil version** for hver ældre version af et spil, der ligger ved siden af den nyeste, som arcadespil kan have; **Præstationer** og **Gemt indhold** går til listerne. En titel uden præstationer, for eksempel et spil til original Xbox eller en app, har ingen præstationsliste.

**Omdøb** giver titlen et navn, du selv vælger, med konsollens tastatur, som hylderne, søgning og dens side viser fra da af i stedet for alle andre. **Brug dets eget navn** sætter det navn, den havde, tilbage. Navnene gemmes i `Data\names.txt`.

| | |
|---|---|
| ![Præstationer](images/title-details.webp) | ![Gemt indhold](images/title-content.webp) |

## Diske { #discs }

En disk i drevet kommer først i fortsæt, med en lille disk på omslaget. En spildisk starter; en disk med filer åbner i medier; en DVD-film, en lyd-cd eller en disk til original Xbox afspilles i konsollens egen afspiller. For et spil med flere diske har dets side et **Spil disk** for hver. Y på hjem åbner og lukker skuffen.
