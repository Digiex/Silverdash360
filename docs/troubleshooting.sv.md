# Felsökning { #troubleshooting }

## Den startar inte, eller går tillbaka till konsolens dashboard { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Kontrollera att mappen har allt från baspaketet (`default.xex`, `xcoreclr.dll`, `agcore.dll` och resten) och uppdateringens filer ovanpå dem (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Se [Installation](install.md).
- En runtime du har gjort själv måste komma från Plex v0.0.0.7: se [Runtime](development.md#the-runtime).
- Konsolen måste köra homebrew.

## Ett spel eller en app saknas { #a-game-or-app-is-missing }

- Hyllorna visar bara installerade titlar. BACK på hyllan, **Visa**, **Allt** visar resten också.
- **Uppdatera biblioteket** i inställningarna läser alla paket igen.
- Homebrew letas efter i mapparna `Apps` och `Games` på `Hdd1` och `Usb0` till `Usb2`, en mapp var med en `default.xex` i. En apps mapp i `Apps` utan en sådan behöver en `.xex` som har mappens namn (`Aurora\Aurora.xex`), eller bara en `.xex`.

## Ett speltillägg, ett sparat spel eller en nedladdad video saknas { #an-add-on-save-or-downloaded-video-is-missing }

En start letar bara efter nya spel, appar och teman. En titels speltillägg, uppdateringar och sparade spel läses igen när du öppnar dess sida; **Uppdatera biblioteket** i inställningarna läser allt, även nedladdade videor.

## Omslagsbilden eller temat saknas { #the-box-art-or-the-theme-is-missing }

- Omslagsbilder kommer från x360db, annars från Xbox Marketplace, första gången en titel visas, så konsolen behöver internet en gång. En titel som ingen av dem har får ett omslag för sin sort.
- Temat som används sparas, så det visas direkt vid en start. Första gången, eller efter att du har valt ett annat, visas det när dess paket har hittats.
- Varje profil har sitt eget tema, och det har även läget där ingen är inloggad: se [Teman](settings.md#themes).

## En video spelas inte upp { #a-video-doesnt-play }

Se [Media](media.md#formats) för formaten som konsolen spelar upp. MKV- och AVI-filer listas men kan inte spelas upp.

## En mediaserver listas inte { #a-media-server-isnt-listed }

Se [Mediaservrar](media.md#media-servers).

## Börja om från början { #starting-afresh }

Silverdash360 sparar sina inställningar, biblioteket den har läst, omslagsbilderna och sina loggar i mappen `Data` bredvid sin `default.xex`. Ta bort mappen, eller en fil i den, för att starta utan den:

| I `Data` | |
|---|---|
| `settings.txt` | Dina hyllalternativ och andra inställningar |
| `library.bin` | Konsolens spel, appar och andra paket som den har läst, samma för alla profiler, så att den startar snabbt |
| `Profiles` | Varje profils egna paket, till exempel dess sparade spel och teman, en fil per profil |
| `ThemeChoice` | Temat som varje profil valde, och det för ingen inloggad |
| `CurrentTheme` | Temat som används för varje profil, så att det visas direkt |
| `CustomTheme` | Temana som gjorts i temaredigeraren, varje profils och det för ingen inloggad |
| `SavedThemes` | Temana som sparats med **Spara som...**, för alla |
| `Art` | Omslagsbilderna och butiksinformationen som den har laddat ned |
| `Logs` | Vad den har gjort: `silverdash.log` för den här körningen, `silverdash.log.last` för den förra |

Om inget här hjälper, [rapportera problemet](issues.md#reporting-a-problem) på GitHub; `Logs\silverdash.log.last` från körningen som gick fel hjälper.
