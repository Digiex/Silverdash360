# Spill og apper { #games-and-apps }

Delene **spill** og **apper** er hyller med alt som er installert på konsollens harddisk og USB-stasjoner. Hver tittel har omslagsbildet sitt fra [x360db](https://github.com/xenia-manager/x360db), et arkiv over bildene fra Xbox Marketplace, ellers fra Xbox Marketplace selv, der konsollens eget dashbord henter det, eller pakkens eget bilde.

**Xbox Dashboard** er alltid blant appene: det starter konsollens eget dashbord fra flashminnet. Det starter det dashbordet også der Silverdash360 er satt opp som standarddashbord, som med DashLaunch, noe det ikke ville gjort å gå ut til standarddashbordet.

| | |
|---|---|
| ![Spill som omslag](images/games-covers.webp) | ![Spill som liste](images/games-list.webp) |
| ![Apper som omslag](images/apps-covers.webp) | ![Apper som liste](images/apps-list.webp) |

## Dette vises { #whats-listed }

- **Xbox 360-spill**: installerte plater, Games on Demand og Arcade, Indie- og XNA-spill og demoer.
- **Spill for original Xbox**, hvert sin egen tittel: installerte, og de som ligger som en mappe med en `default.xbe` i `Games` eller en [søkemappe](settings.md#scan-folders), for eksempel `Games\OG\Halo`. Et mappespill får navnet fra sin `default.xbe`, og starter i konsollens egen emulator for original Xbox, slik Xbox-dashbordet starter en plate: emulatoren må være installert, og den kjører spillene emulatoren støtter.
- **Apper**, for eksempel medieapper, som skilles fra spill på tittel-ID-en.
- **Homebrew**: en `default.xex` i hver mappe i en stasjons mapper `Apps` og `Games` (`Hdd1`, `Usb0` til `Usb2`), og `.xex`-filer rett i `Apps`. En mappe i `Apps` uten `default.xex` starter fra den `.xex` som har mappens navn, for eksempel `Aurora\Aurora.xex`, eller ellers fra sin eneste `.xex`; en med flere og ingen med mappens navn vises ikke. Hver får navn etter mappen sin, med mindre en pakke eller profilen din gir den navn, eller du gir den navn med [egne bilder](#your-own-art-and-details).
- **Mapper du har valgt å søke i** under [Søkemapper](settings.md#scan-folders), for eksempel `Games\360`, gjennomsøkes slik `Games` og `Apps` gjøres.
- **Kjørbare filer du har lagt til** i [filutforskeren](settings.md#file-browser) med Y, uansett hvor de ligger, på hyllen du valgte: **Spill** eller **Apper**. En som allerede ligger i `Apps` eller `Games`, flyttes til hyllen du valgte. En `default.xex` får navn etter mappen sin, en annen `.xex` etter seg selv, og begge kan ha [egne bilder](#your-own-art-and-details) ved siden av seg.
- **QuickBoot-snarveier** vises som appen eller spillet de starter; en snarvei og mappen den starter, vises én gang.
- **Titler uten noe å starte**, for eksempel et spill der bare lagrede spill eller spilltillegg er igjen, er skjult til du viser dem med hyllens alternativer.

Silverdash360 tar vare på det det har lest, så det starter raskt. Ved oppstart viser det biblioteket det lagret, og ser bare etter det som starter spill og apper, og etter temaer, etter hvert som de kommer og går; en tittels spilltillegg, oppdateringer og lagrede spill vises på nytt når du åpner siden for den. **Oppdater biblioteket** i innstillingene leser alt på nytt.

Omslagsbilder og butikkinformasjon lastes ned i bakgrunnen og lagres i mappen `Data\Art`, så de er der uten internett etterpå. Omslagsbildet, bakgrunnen, banneret og flisen kommer først fra x360db, med mindre de allerede er lagret fra Marketplace, og omslagsbildet til et spill for original Xbox som x360db ikke har, fra [xdb](https://github.com/xemu-project/xdb). Butikkinformasjonen, beskrivelsen, sjangeren, utvikleren, utgiveren og utgivelsesdatoen, kommer også fra x360db, eller fra Marketplace for en tittel x360db ikke har; skjermbilder kommer fra Marketplace. En tittel ingen av dem kjenner, får et omslag for sin type med ikonet eller initialene sine.

## Egne bilder og egen informasjon { #your-own-art-and-details }

Et spill eller en app som ligger som en mappe, en `default.xex` (eller en apps egen `.xex`, for eksempel `Aurora.xex`) i en mappe i `Apps` eller `Games`, kan ha egne bilder, eget navn og egen beskrivelse. Lag en mappe som heter `Silverdash360Art` ved siden av `.xex`-filen, ordnet slik en tittels mappe i [x360db](https://github.com/xenia-manager/x360db/tree/main/titles) er:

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

| Fil | Hva den er | Størrelse |
|---|---|---|
| `artwork\boxart.jpg` | Forsiden av omslaget på tittelens side | 219 ganger 300 (eller den formen) |
| `artwork\background.jpg` | Bakgrunnen bak tittelens side | 1280 ganger 720 |
| `artwork\icon.png` | Flisen på hyllene | 64 ganger 64 eller større, kvadratisk |
| `info.json` | Navnet, beskrivelsen, utgiveren, utvikleren, sjangeren og utgivelsesdatoen | |

Alle filene er valgfrie, og bildene kan ligge rett i `Silverdash360Art` i stedet for i `artwork`. Bildene er JPEG eller PNG, opptil 8 MB hver. En tittels mappe fra x360db kan kopieres inn som den er: `info.json` og mappen `artwork` i den er det Silverdash360 leser.

`info.json` er x360dbs format: bare `title` trengs, og alt annet kan utelates.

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

Det som ligger i `Silverdash360Art`, går foran alt som er lastet ned, og foran navnet og beskrivelsen som spillets filer gir. Silverdash360 bare leser mappen, og spillet ser aldri i den, så den er ikke i veien for spillets egne filer. Et nytt navn vises når biblioteket leses på nytt, ved neste oppstart eller med **Oppdater biblioteket**; bilder vises neste gang tittelen vises.

## Omslag og lister { #covers-and-lists }

Y bytter en hylle mellom omslag, to rader som ruller sidelengs, og en liste med størrelser og fremdrift i prestasjoner. LT og RT flytter en skjerm om gangen.

En hylle som er sortert etter navn og er lang nok, har en bokstavflis foran titlene for hver bokstav. A på en bokstav viser bare bokstavene, så du kan hoppe gjennom hyllen; A på en bokstav igjen viser alt, med den bokstaven der den var.

## Hyllens alternativer { #the-shelfs-options }

BACK på en hylle åpner alternativene for den. A endrer en innstilling, X tar den et steg tilbake, og B er ferdig; hyllen følger med en gang og tar vare på dem:

| Alternativ | |
|---|---|
| **Vis** | Installerte titler (standard), en type (Xbox 360-spill, Arkade, Uavhengige og XNA, Demoer, Original Xbox, Homebrew), titlene som ikke er installert, eller alt |
| **Lagret på** | En stasjon, eller alle |
| **Sorter etter** | Navn, størrelse eller sist spilt |
| **Visning** | Omslag eller liste |
| **A-knappen** | Om A spiller en tittel eller viser informasjonen om den; START gjør det andre |

## Informasjon om en tittel { #a-titles-details }

En tittels side har bakgrunnen, butikkens beskrivelse, utvikler, sjanger og utgivelsesdato, og to lister som LB og RB bytter mellom: **prestasjoner**, fremdriften din i den, når du er logget på og har spilt den, og **innhold**, det som er lagret for den (spillet, titteloppdateringer, spilltillegg, lagrede spill) med størrelser. **Spill** starter den, med **Spill fra plate** når platen ligger i stasjonen, og en **Spill plate** for hver plate i et spill med flere, og en **Spill versjon** for hver eldre versjon av et spill som ligger ved siden av den nyeste, slik arkadespill kan ha; **Prestasjoner** og **Lagret innhold** går til listene. En tittel uten prestasjoner, for eksempel et spill for original Xbox eller en app, har ingen liste over prestasjoner.

**Gi nytt navn** gir tittelen et eget navn med konsollens tastatur, som hyllene, søket og siden for den viser fra da av, i stedet for alle andre. **Bruk eget navn** setter tilbake navnet den hadde. Navnene lagres i `Data\names.txt`.

| | |
|---|---|
| ![Prestasjoner](images/title-details.webp) | ![Lagret innhold](images/title-content.webp) |

## Plater { #discs }

En plate i stasjonen kommer først i fortsett å spille, med en liten plate på omslaget. En spillplate starter; en plate med filer åpnes i medier; en DVD-film, en lyd-CD eller en plate for original Xbox spilles av i konsollens egen spiller. For et spill med flere plater har siden for det en **Spill plate** for hver. Y på startsiden åpner og lukker skuffen.
