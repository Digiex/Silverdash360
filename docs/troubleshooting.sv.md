# Felsökning { #troubleshooting }

## Den startar inte, eller går tillbaka till konsolens dashboard { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Kontrollera att mappen har alla filer från `Silverdash360-Xbox360-<version>.zip`, till exempel `default.xex`, `Silverdash360.dll`, filerna som slutar på `.ni.dll` och mapparna `Fonts` och `ssl`. Om en fil har försvunnit räcker det att kopiera hela zip-filens innehåll över mappen igen. Se [Installation](install.md).
- Konsolen måste köra homebrew.
- Om den startade innan du lade till en plugin eller bytte dashboardstil, se nästa avsnitt. Om den bara inte visar något, se [Ingen bild](#no-picture-after-changing-the-display-mode).
- `default.log` bredvid `default.xex` visar hur långt den kom: se [Loggar](#logs).

## Den slutade starta efter en plugin eller en dashboardstil { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Lägg en tom fil med ett av de här namnen bredvid `default.xex`, via FTP eller på en dator, och starta den igen:

| Fil | |
|---|---|
| `plugins-off` | Startar utan några pluginer |
| `shell-hub` | Startar med Silverdash360:s egen hubb, vad **Dashboardstil** än säger |

Stäng sedan av pluginen eller välj en annan stil i inställningarna, eller ta bort pluginen i butiken, och ta bort filen. Tills den är borttagen sker varje start utan dem.

Namnen har inget tillägg: Windows kan lägga till `.txt` på en ny fil, så slå på **Filnamnstillägg** i Utforskaren för att se det.

## Den startar två gånger efter att en plugin har lagts till { #it-starts-twice-after-adding-a-plugin }

Nya och uppdaterade pluginer och dashboardstilar kompileras för konsolen första gången de används. Silverdash360 säger vilka, kompilerar alla och startar om av sig själv. Låt konsolen vara på tills den har gjort det. Det händer en gång för varje version av en plugin, och en gång för alla efter att Silverdash360 själv har uppdaterats.

Var och en provas högst två gånger. En som inte kan kompileras körs ändå, men långsammare.

## Ingen bild efter byte av visningsläge { #no-picture-after-changing-the-display-mode }

En ny upplösning går tillbaka till den gamla efter 10 sekunder om du inte svarar att du kan se den, så vänta först.

Ett läge du har behållit används varje gång Silverdash360 startar, även när konsolen har flyttats till en annan tv. Om den tv:n inte kan visa det försvinner bilden när Silverdash360 startar och kommer tillbaka i andra appar. Ta bort `display-mode.txt` i dess mapp `Data` för att gå tillbaka till konsolens egen inställning. Med [felsökningsservern](settings.md#debug-server) på gör `display.clear` samma sak från en dator.

## Ett spel eller en app saknas { #a-game-or-app-is-missing }

- Hyllorna visar bara installerade titlar. BACK på hyllan, **Visa**, **Allt** visar resten också.
- **Uppdatera biblioteket** i inställningarna läser alla paket igen.
- Homebrew letas efter i mapparna `Apps` och `Games` på `Hdd1` och `Usb0` till `Usb2`, en mapp var med en `default.xex` i. En apps mapp i `Apps` utan en sådan behöver en `.xex` som har mappens namn (`Aurora\Aurora.xex`), eller bara en `.xex`.

## Ett speltillägg, ett sparat spel eller en nedladdad video saknas { #an-add-on-save-or-downloaded-video-is-missing }

En start letar bara efter nya spel, appar och teman. En titels speltillägg, uppdateringar och sparade spel läses igen när du öppnar dess sida; **Uppdatera biblioteket** i inställningarna läser allt, även nedladdade videor.

## Bilder, butiken eller uppdateringar laddas inte { #art-the-store-or-updates-dont-load }

- Kontrollera konsolens datum och tid. Säkra anslutningar nekas när klockan går flera år fel, vilket händer när en konsol har varit utan ström. **Ställ klockan från internet** i inställningarna, på som standard, ställer den när den är äldre än din version av Silverdash360; en klocka som går fel men är senare än så upptäcks inte, så ställ den i konsolens inställningar.
- Konsolen måste vara ansluten till internet. Xbox LIVE behövs inte, och Xbox LIVE kan förbli blockerat.

## Omslagsbilden eller temat saknas { #the-box-art-or-the-theme-is-missing }

- Omslagsbilder kommer från x360db, annars från Xbox Marketplace, första gången en titel visas, så konsolen behöver internet en gång. En titel som ingen av dem har får ett omslag för sin sort.
- Temat som används sparas, så det visas direkt vid en start. Första gången, eller efter att du har valt ett annat, visas det när dess paket har hittats.
- Varje profil har sitt eget tema, och det har även läget där ingen är inloggad: se [Teman](settings.md#themes).

## En video spelas inte upp { #a-video-doesnt-play }

- **Videon är kopieringsskyddad**: vissa videor som köpts på Xbox LIVE är krypterade, och bara konsolens egen dashboard kan spela upp dem.
- Se [Media](media.md#formats) för formaten. En fil som listas nedtonad är i ett format som Silverdash360 inte kan spela upp, till exempel RealMedia.
- Konsolen avkodar video utan hjälp av sin grafikkrets, så 1080p-filer med hög bithastighet kan hacka. En 720p-version av filen spelas upp jämnare.

## En mediaserver listas inte { #a-media-server-isnt-listed }

Se [Mediaservrar](media.md#media-servers).

## Börja om från början { #starting-afresh }

Silverdash360 sparar sina inställningar, biblioteket den har läst, omslagsbilderna och sina loggar i mappen `Data` bredvid sin `default.xex`. Ta bort mappen, eller en fil i den, för att starta utan den:

| I `Data` | |
|---|---|
| `settings.txt` | Dina hyllalternativ och andra inställningar |
| `library.bin` | Konsolens spel, appar och andra paket som den har läst, samma för alla profiler, så att den startar snabbt |
| `Profiles` | Varje profils egna paket, till exempel dess sparade spel och teman, en fil per profil |
| `recent.txt` | Vad du har spelat på sistone från Silverdash360 |
| `Plugins` | Vad varje plugin sparar, en mapp per plugin |
| `store-index.json` | Butikens lista över appar, som den senast laddades ned |
| `display-mode.txt` | Ett visningsläge du har behållit som konsolens egna inställningar inte kan lagra |
| `ThemeChoice` | Temat som varje profil valde, och det för ingen inloggad |
| `CurrentTheme` | Temat som används för varje profil, så att det visas direkt |
| `CustomTheme` | Temana som gjorts i temaredigeraren, varje profils och det för ingen inloggad |
| `SavedThemes` | Temana som sparats med **Spara som...**, för alla |
| `Art` | Omslagsbilderna och butiksinformationen som den har laddat ned |
| `Screenshots` | Skärmbilder tagna via felsökningsservern |
| `Logs` | Vad den har gjort: se [Loggar](#logs) |

## Loggar { #logs }

- `Data\Logs\silverdash.log` är vad Silverdash360 har gjort i den här körningen, och `silverdash.log.last` i den förra. De skrivs löpande, så efter en krasch är de hela fram till den punkten.
- `default.log` bredvid `default.xex` har samma rader och runtimens egna, från innan Silverdash360 själv körs. Det är den du ska titta i när den inte startar. Den förra körningens är `default.log.last`.
- När Silverdash360 avslutas av sig själv på grund av ett fel visar konsolen ett meddelande med vad som gick fel, avslutningskoden och vilken logg du ska titta i: genast, eller nästa gång Silverdash360 startas. Ett foto av det hjälper i en problemrapport. Vissa krascher lämnar inget meddelande, bara loggen.

## Vad som finns i mappen { #whats-in-the-folder }

Mappen har Silverdash360 och allt den körs på. Utöver filerna från zip-filen kan den ha:

| I mappen | | Går att ta bort |
|---|---|---|
| `Data` | Dina inställningar, ditt bibliotek och bilderna: se [Börja om från början](#starting-afresh) | Ja, men den börjar om från början |
| `bak` | Versionen före den senaste uppdateringen: se [Gå tillbaka](#going-back-to-the-version-before) | Ja |
| `last-exit.txt` | Varför den förra körningen avslutades av sig själv, för meddelandet vid nästa start, som tar bort den | Ja |
| `default.log.last` | `default.log` från den förra körningen | Ja |
| `_release` | En uppdatering som packas upp | Ja, när ingen uppdatering pågår. Varje start tar bort den |
| `_update` | Ett bygge som skickats av utvecklarnas verktyg | Ja |
| `aot` | Pluginer kompilerade för den här konsolen | Ja. De kompileras igen nästa gång de används |
| `Plugins`, `Shells` | Pluginer och dashboardstilar | Bara för att bli av med dem. Butiken gör det för dem den har installerat |

Behåll resten: `.dll`-filerna, även `.ni.dll`-filerna, `Assets`, `Fonts`, `ssl` (certifikaten som säkra anslutningar kontrolleras med) samt `files.txt` och `ni.txt`, listorna som en uppdatering går efter.

## Gå tillbaka till den förra versionen { #going-back-to-the-version-before }

En uppdatering lägger versionen den ersätter i mappen `bak` bredvid `default.xex`. Gå tillbaka till den så här, via FTP från en dator eller med en filhanterare på konsolen, medan Silverdash360 inte körs:

1. Ta bort `default.xex` och alla `.dll`-filer bredvid den i mappen `Silverdash360`.
2. Kopiera allt i `bak` till mappen `Silverdash360` och ersätt filerna som finns där.
3. Starta `default.xex`.

Dina inställningar i `Data` blir kvar. `bak` har bara den förra versionen, fram till nästa uppdatering. När du uppdaterar genom att kopiera filer från en dator hamnar bara överblivna bibliotek där, så kopiera först mappen från konsolen om du kanske vill gå tillbaka.

### Till 0.5.0, Silverlight-versionen { #going-back-to-050 }

Efter övergången från 0.5.0 eller äldre innehåller `bak` hela 0.5.1, den sista Silverlight-versionen: stegen ovan startar den igen. Den erbjuder den nya versionen på sin uppdateringsskärm, där **Hoppa över den här versionen** gör att den slutar fråga. Den försvinner från `bak` efter den nya versionens egen första uppdatering. Kopiera därefter det gamla baspaketet med `Silverdash360-0.5.0.zip` från [versionerna på GitHub](https://github.com/Digiex/Silverdash360/releases) till en egen mapp, inte över den nya versionen.

## I xenia { #in-xenia }

Emulatorn xenia kör Silverdash360 för den som vill se sig omkring, men allt fungerar inte där: ingen är inloggad, butiken har ingen enhet att installera på, konsolens tangentbord öppnas inte, och sidan Display i **Systeminställningar** kan avsluta körningen.

## Fortfarande problem? { #still-stuck }

Om inget här hjälper, [rapportera problemet](issues.md#reporting-a-problem) på GitHub; `Logs\silverdash.log.last` från körningen som gick fel hjälper.
