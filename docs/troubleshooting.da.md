# Fejlfinding { #troubleshooting }

## Det starter ikke, eller går tilbage til konsollens dashboard { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Tjek, at mappen har alle filer fra `Silverdash360-Xbox360-<version>.zip`, for eksempel `default.xex`, `Silverdash360.dll`, filerne, der ender på `.ni.dll`, og mapperne `Fonts` og `ssl`. Hvis en fil er forsvundet, hjælper det at kopiere hele zip-filens indhold over i mappen igen. Se [Installation](install.md).
- Konsollen skal køre homebrew.
- Hvis det startede, før du tilføjede et plugin eller ændrede dashboardstilen, så se næste afsnit. Hvis der bare ikke vises noget, så se [Intet billede](#no-picture-after-changing-the-display-mode).
- `default.log` ved siden af `default.xex` siger, hvor langt det kom: se [Logfiler](#logs).

## Det holdt op med at starte efter et plugin eller en dashboardstil { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Læg en tom fil med et af disse navne ved siden af `default.xex`, over FTP eller på en pc, og start det igen:

| Fil | |
|---|---|
| `plugins-off` | Starter uden plugins |
| `shell-hub` | Starter med Silverdash360's egen hub, uanset hvad **Dashboardstil** siger |

Slå derefter pluginnet fra, eller vælg en anden stil i indstillingerne, eller fjern pluginnet i butikken, og slet filen. Indtil den er slettet, sker hver start uden dem.

Navnene har ingen filtype: Windows føjer måske `.txt` til en ny fil, så slå **Filtypenavne** til i Stifinder for at se det.

## Det starter to gange, efter at et plugin er tilføjet { #it-starts-twice-after-adding-a-plugin }

Nye og opdaterede plugins og dashboardstile kompileres til konsollen, første gang de bruges. Silverdash360 siger hvilke, kompilerer dem alle og starter igen af sig selv. Lad konsollen være tændt, indtil det er sket. Det sker én gang for hver version af et plugin, og én gang for dem alle, når Silverdash360 selv er blevet opdateret.

Hvert af dem forsøges højst to gange. Et, der ikke kan kompileres, kører stadig, men langsommere.

## Intet billede efter ændring af skærmtilstanden { #no-picture-after-changing-the-display-mode }

En ny opløsning går tilbage til den gamle efter 10 sekunder, medmindre du siger, at du kan se den, så vent først.

En tilstand, du har beholdt, bruges ved hver start af Silverdash360, også efter at konsollen er flyttet til et andet tv. Hvis det tv ikke kan vise den, forsvinder billedet, når Silverdash360 starter, og kommer tilbage i andre apps. Slet `display-mode.txt` i dets mappe `Data` for at gå tilbage til konsollens egen indstilling. Når [fejlfindingsserveren](settings.md#debug-server) er slået til, gør `display.clear` det samme fra en pc.

## Et spil eller en app mangler { #a-game-or-app-is-missing }

- Hylderne viser kun installerede titler. BACK på hylden, **Vis**, **Alt** viser også resten.
- **Opdater bibliotek** i indstillingerne læser alle pakker igen.
- Der søges efter homebrew i mapperne `Apps` og `Games` på `Hdd1` og `Usb0` til `Usb2`, en mappe for hver med en `default.xex` i. En apps mappe i `Apps` uden en sådan skal have en `.xex` med mappens navn (`Aurora\Aurora.xex`) eller kun én `.xex`.

## En tilføjelse, et gemt spil eller en downloadet video mangler { #an-add-on-save-or-downloaded-video-is-missing }

En start søger kun efter nye spil, apps og temaer. En titels tilføjelser, opdateringer og gemte spil læses igen, når du åbner dens side; **Opdater bibliotek** i indstillingerne læser alt, også downloadede videoer.

## Omslagsbilleder, butikken eller opdateringer indlæses ikke { #art-the-store-or-updates-dont-load }

- Tjek konsollens dato og klokkeslæt. Sikre forbindelser afvises, når uret går flere år forkert, hvilket sker, når en konsol har været uden strøm. **Indstil uret fra internettet** i indstillingerne, som er slået til som standard, indstiller det, når det er ældre end din version af Silverdash360; et forkert ur, der viser en senere tid end det, bliver ikke opdaget, så indstil det i konsollens indstillinger.
- Konsollen skal være på internettet. Den har ikke brug for Xbox LIVE, og Xbox LIVE kan forblive blokeret.

## Omslaget eller temaet mangler { #the-box-art-or-the-theme-is-missing }

- Omslagsbilleder kommer fra x360db, eller ellers Xbox Marketplace, første gang en titel vises, så konsollen skal være på internettet én gang. En titel, som ingen af dem har, får et omslag for sin slags.
- Det tema, der er i brug, gemmes, så det vises med det samme ved en start. Første gang, eller efter at du har valgt et andet, vises det, når dets pakke er fundet.
- Hver profil har sit eget tema, og det har ingen logget på også: se [Temaer](settings.md#themes).

## En video afspilles ikke { #a-video-doesnt-play }

- **Videoen er kopibeskyttet**: nogle videoer, der er købt på Xbox LIVE, er krypterede, og kun konsollens eget dashboard kan afspille dem.
- Se [Medier](media.md#formats) for formaterne. En fil, der vises nedtonet, er i et, som Silverdash360 ikke kan afspille, for eksempel RealMedia.
- Konsollen afkoder video uden hjælp fra sin grafikchip, så 1080p-filer med høj bitrate kan hakke. En 720p-version af filen afspilles mere jævnt.

## En medieserver vises ikke { #a-media-server-isnt-listed }

Se [Medieservere](media.md#media-servers).

## Start forfra { #starting-afresh }

Silverdash360 gemmer sine indstillinger, det bibliotek, det har læst, omslagsbillederne og sine logfiler i mappen `Data` ved siden af sin `default.xex`. Slet mappen, eller en fil i den, for at starte uden den:

| I `Data` | |
|---|---|
| `settings.txt` | Dine hyldeindstillinger og andre indstillinger |
| `library.bin` | Konsollens spil, apps og andre pakker, som det har læst, de samme for alle profiler, så det starter hurtigt |
| `Profiles` | Hver profils egne pakker, for eksempel dens gemte spil og temaer, en fil pr. profil |
| `recent.txt` | Hvad du sidst har spillet fra Silverdash360 |
| `Plugins` | Hvad hvert plugin gemmer, en mappe pr. plugin |
| `store-index.json` | Butikkens liste over apps, som den sidst blev downloadet |
| `display-mode.txt` | En skærmtilstand, du har beholdt, som konsollens egne indstillinger ikke kan rumme |
| `ThemeChoice` | Det tema, hver profil valgte, og det til ingen logget på |
| `CurrentTheme` | Det tema, der er i brug for hver profil, så det vises med det samme |
| `CustomTheme` | De temaer, der er lavet i temaeditoren, hver profils og ingen logget på's |
| `SavedThemes` | De temaer, der er gemt med **Gem som...**, til alle |
| `Art` | De omslagsbilleder og butiksoplysninger, det har downloadet |
| `Screenshots` | Skærmbilleder taget over fejlfindingsserveren |
| `Logs` | Hvad det har gjort: se [Logfiler](#logs) |

## Logfiler { #logs }

- `Data\Logs\silverdash.log` er, hvad Silverdash360 har gjort i denne kørsel, og `silverdash.log.last` i den forrige. De skrives undervejs, så et nedbrud efterlader dem hele frem til det punkt.
- `default.log` ved siden af `default.xex` har de samme linjer og runtimens egne, fra før Silverdash360 selv kører. Det er den, du skal se i, når det ikke starter. Den fra den forrige kørsel er `default.log.last`.
- Når Silverdash360 slutter af sig selv på grund af en fejl, viser konsollen en meddelelse med, hvad der gik galt, afslutningskoden og hvilken logfil du skal se i: med det samme, eller næste gang Silverdash360 startes. Et foto af den hjælper i en problemrapport. Nogle nedbrud efterlader ingen meddelelse, kun logfilen.

## Hvad der er i mappen { #whats-in-the-folder }

Mappen har Silverdash360 og alt, hvad det kører på. Ud over filerne fra zip-filen kan den have:

| I mappen | | Kan slettes |
|---|---|---|
| `Data` | Dine indstillinger, dit bibliotek og omslagsbilleder: se [Start forfra](#starting-afresh) | Ja, men så starter det forfra |
| `bak` | Versionen før den seneste opdatering: se [Gå tilbage](#going-back-to-the-version-before) | Ja |
| `last-exit.txt` | Hvorfor den seneste kørsel sluttede af sig selv, til meddelelsen ved næste start, som sletter filen | Ja |
| `default.log.last` | `default.log` fra den forrige kørsel | Ja |
| `_release` | En opdatering, der er ved at blive pakket ud | Ja, når ingen opdatering er i gang. Hver start sletter den |
| `_update` | Et build sendt af udviklernes værktøjer | Ja |
| `aot` | Plugins kompileret til denne konsol | Ja. De kompileres igen, næste gang de bruges |
| `Plugins`, `Shells` | Plugins og dashboardstile | Kun for at fjerne dem. Butikken gør det for dem, den har installeret |

Behold resten: `.dll`-filerne, også dem med `.ni.dll`, `Assets`, `Fonts`, `ssl` (de certifikater, sikre forbindelser kontrolleres med) samt `files.txt` og `ni.txt`, de lister, en opdatering går efter.

## Gå tilbage til den forrige version { #going-back-to-the-version-before }

En opdatering lægger den version, den erstatter, i mappen `bak` ved siden af `default.xex`. Sådan går du tilbage til den, over FTP fra en pc eller med en filhåndtering på konsollen, mens Silverdash360 ikke kører:

1. Slet `default.xex` og alle `.dll`-filer ved siden af den i mappen `Silverdash360`.
2. Kopier alt i `bak` til mappen `Silverdash360`, og erstat de filer, der ligger der.
3. Start `default.xex`.

Dine indstillinger i `Data` bliver. `bak` beholder kun den seneste version, indtil den næste opdatering. Når du opdaterer ved at kopiere filer fra en pc, lægges der kun overskydende biblioteksfiler dér, så kopier mappen fra konsollen først, hvis du måske vil tilbage.

### Til 0.5.0, Silverlight-versionen { #going-back-to-050 }

Efter skiftet fra 0.5.0 eller ældre har `bak` hele 0.5.2, den sidste Silverlight-version: trinnene ovenfor starter den igen. Den tilbyder den nye version på sin opdateringsskærm, hvor **Spring denne version over** får den til at holde op med at spørge. Den er væk fra `bak` efter den nye versions egen første opdatering. Kopier derefter den gamle basispakke med `Silverdash360-0.5.0.zip` fra [udgivelserne](https://github.com/Digiex/Silverdash360/releases) til en mappe for sig selv, ikke oven i den nye version.

## I xenia { #in-xenia }

Emulatoren xenia kører Silverdash360, så du kan se dig omkring, men ikke alt virker der: ingen er logget på, butikken har intet drev at installere på, konsollens tastatur åbner ikke, og siden Skærm i **Systemindstillinger** kan afslutte kørslen.

## Stadig problemer? { #still-stuck }

Når intet her hjælper, så [rapporter problemet](issues.md#reporting-a-problem) på GitHub; `Logs\silverdash.log.last` fra den kørsel, der gik galt, hjælper.
