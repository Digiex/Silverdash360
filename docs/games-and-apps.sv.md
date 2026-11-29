# Spel och appar { #games-and-apps }

Avsnitten **spel** och **appar** är hyllor med allt som är installerat på konsolens hårddisk och USB-enheter. Varje titel har sin omslagsbild från [x360db](https://github.com/xenia-manager/x360db), ett arkiv över Xbox Marketplaces bilder, annars från Xbox Marketplace självt, där konsolens egen dashboard hämtar den, eller paketets egen bild.

**Xbox Dashboard** finns alltid bland apparna: den startar konsolens egen dashboard från dess flashminne. Den startar den dashboarden även där Silverdash360 är inställd som standarddashboard, som med DashLaunch, vilket det inte skulle göra att lämna för standarddashboarden.

| | |
|---|---|
| ![Spel som omslag](images/games-covers.webp) | ![Spel som lista](images/games-list.webp) |
| ![Appar som omslag](images/apps-covers.webp) | ![Appar som lista](images/apps-list.webp) |

## Det här listas { #whats-listed }

- **Xbox 360-spel**: installerade skivor, Games on Demand och Arcade, Indie- och XNA-spel och demos.
- **Spel till original-Xbox**, vart och ett sin egen titel: installerade, och sådana som ligger som en mapp med en `default.xbe` i `Games` eller en [sökmapp](settings.md#scan-folders), till exempel `Games\OG\Halo`. Ett mappspel får sitt namn från sin `default.xbe` och startar i konsolens egen emulator för original-Xbox, på samma sätt som Xbox Dashboard startar en skiva: emulatorn måste vara installerad, och den kör de spel som emulatorn stöder.
- **Appar**, till exempel mediaappar, som skiljs från spel genom sitt titel-ID.
- **Homebrew**: en `default.xex` i varje mapp i en enhets mappar `Apps` och `Games` (`Hdd1`, `Usb0` till `Usb2`), och `.xex`-filer direkt i `Apps`. En mapp i `Apps` utan `default.xex` startar från den `.xex` som har mappens namn, till exempel `Aurora\Aurora.xex`, eller annars från sin enda `.xex`; en med flera och ingen med mappens namn listas inte. Var och en får namn efter sin mapp, om inte ett paket eller din profil namnger den, eller du namnger den med [egna bilder](#your-own-art-and-details).
- **Mappar du har valt att söka i** under [Sökmappar](settings.md#scan-folders), till exempel `Games\360`, genomsöks som `Games` och `Apps`.
- **Körbara filer du har lagt till** i [filbläddraren](settings.md#file-browser) med Y, var de än ligger, på hyllan du valde: **Spel** eller **Appar**. En som redan ligger i `Apps` eller `Games` flyttas till hyllan du valde. En `default.xex` får namn efter sin mapp, en annan `.xex` efter sig själv, och båda kan ha [egna bilder](#your-own-art-and-details) bredvid sig.
- **QuickBoot-genvägar** visas som appen eller spelet de startar; en genväg och mappen den startar listas en gång.
- **Titlar utan något att starta**, till exempel ett spel där bara sparade spel eller speltillägg finns kvar, är dolda tills du visar dem med hyllans alternativ.

Silverdash360 sparar det den har läst, så den startar snabbt. Vid start visar den biblioteket den sparade och letar bara efter det som startar spel och appar, och efter teman, när de kommer och går; en titels speltillägg, uppdateringar och sparade spel listas igen när du öppnar dess sida. **Uppdatera biblioteket** i inställningarna läser allt igen.

Omslagsbilder och butiksinformation laddas ned i bakgrunden och sparas i mappen `Data\Art`, så att de finns där utan internet efteråt. Omslagsbilden, bakgrunden, bannern och rutan kommer i första hand från x360db, om de inte redan är sparade från Marketplace, och omslagsbilden för ett spel till original-Xbox som x360db inte har kommer från [xdb](https://github.com/xemu-project/xdb). Butiksinformationen, beskrivningen, genren, utvecklaren, utgivaren och utgivningsdatumet, kommer också från x360db, eller från Marketplace för en titel som x360db inte har; skärmbilder kommer från Marketplace. En titel som ingen av dem känner till får ett omslag för sin sort med sin ikon eller sina initialer.

## Egna bilder och information { #your-own-art-and-details }

Ett spel eller en app som ligger som en mapp, en `default.xex` (eller en apps egen `.xex`, till exempel `Aurora.xex`) i en mapp i `Apps` eller `Games`, kan få egna bilder, ett eget namn och en egen beskrivning. Skapa en mapp som heter `Silverdash360Art` bredvid dess `.xex`, ordnad som en titels mapp i [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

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

| Fil | Vad den är | Storlek |
|---|---|---|
| `artwork\boxart.jpg` | Omslagets framsida på titelns sida | 219 gånger 300 (eller den formen) |
| `artwork\background.jpg` | Bakgrunden bakom titelns sida | 1280 gånger 720 |
| `artwork\icon.png` | Rutan på hyllorna | 64 gånger 64 eller större, kvadratisk |
| `info.json` | Namnet, beskrivningen, utgivaren, utvecklaren, genren och utgivningsdatumet | |

Alla filer är valfria, och bilderna kan ligga direkt i `Silverdash360Art` i stället för i `artwork`. Bilderna är JPEG eller PNG, upp till 8 MB var. En titels mapp från x360db kan kopieras in som den är: dess `info.json` och mapp `artwork` är det Silverdash360 läser.

`info.json` är x360db:s format: bara `title` behövs, och allt annat kan utelämnas.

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

Det som finns i `Silverdash360Art` går före allt som laddats ned och före namnet och beskrivningen som spelets filer ger. Silverdash360 läser bara mappen, och spelet tittar aldrig i den, så den är inte i vägen för spelets egna filer. Ett nytt namn visas när biblioteket läses igen, vid nästa start eller med **Uppdatera biblioteket**; bilder visas nästa gång titeln visas.

## Omslag och listor { #covers-and-lists }

Y växlar en hylla mellan omslag, två rader som rullar i sidled, och en lista med storlekar och hur långt du har kommit med achievements. LT och RT flyttar en skärm i taget.

En hylla som är sorterad efter namn och tillräckligt lång har en bokstavsruta före varje bokstavs titlar. A på en bokstav visar bara bokstäverna, så att du kan hoppa genom hyllan; A på en bokstav igen visar allt, med den bokstaven där den var.

## Hyllans alternativ { #the-shelfs-options }

BACK på en hylla öppnar dess alternativ. A ändrar en inställning, X tar den ett steg tillbaka och B är klar; hyllan följer med direkt och behåller dem:

| Alternativ | |
|---|---|
| **Visa** | Installerade titlar (standard), en sort (Xbox 360-spel, Arcade, Indie och XNA, Demos, Original-Xbox, Homebrew), titlarna som inte är installerade, eller allt |
| **Lagrat på** | En enhet, eller alla |
| **Sortera efter** | Namn, storlek eller senast spelat |
| **Vy** | Omslag eller lista |
| **A-knappen** | Om A spelar en titel eller visar dess information; START gör det andra |

## En titels information { #a-titles-details }

En titels sida har dess bakgrund, butikens beskrivning, utvecklare, genre och utgivningsdatum, och två listor som LB och RB växlar mellan: **achievements**, hur långt du har kommit, när du är inloggad och har spelat den, och **innehåll**, det som är lagrat för den (spelet, titeluppdateringar, speltillägg, sparade spel) med storlekar. **Spela** startar den, med **Spela från skiva** när dess skiva ligger i enheten och en **Spela skiva** för varje skiva i ett spel med flera, och en **Spela version** för varje äldre version av ett spel som ligger bredvid den nyaste, som arkadspel kan ha; **Achievements** och **Lagrat innehåll** går till listorna. En titel utan achievements, till exempel ett spel till original-Xbox eller en app, har ingen achievements-lista.

**Byt namn** ger titeln ett eget namn med konsolens tangentbord, som hyllorna, sökningen och dess sida visar från och med då, i stället för alla andra. **Använd dess eget namn** sätter tillbaka namnet den hade. Namnen sparas i `Data\names.txt`.

| | |
|---|---|
| ![Achievements](images/title-details.webp) | ![Lagrat innehåll](images/title-content.webp) |

## Skivor { #discs }

En skiva i enheten kommer först i fortsätt spela, med en liten skiva på omslaget. En spelskiva startar; en skiva med filer öppnas i media; en DVD-film, en ljud-cd eller en skiva till original-Xbox spelas i konsolens egen spelare. För ett spel med flera skivor har dess sida en **Spela skiva** för varje. Y på start öppnar och stänger facket.
