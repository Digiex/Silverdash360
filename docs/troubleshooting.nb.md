# Feilsøking { #troubleshooting }

## Det starter ikke, eller går tilbake til konsollens dashbord { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Kontroller at mappen har alle filene fra `Silverdash360-Xbox360-<version>.zip`, for eksempel `default.xex`, `Silverdash360.dll`, filene som slutter på `.ni.dll`, og mappene `Fonts` og `ssl`. Mangler det en fil, holder det å kopiere hele innholdet i zip-filen over mappen på nytt. Se [Installering](install.md).
- Konsollen må kjøre homebrew.
- Hvis det startet før du la til et programtillegg eller byttet dashbordstil, se neste avsnitt. Hvis det bare ikke viser noe, se [Ikke noe bilde](#no-picture-after-changing-the-display-mode).
- `default.log` ved siden av `default.xex` viser hvor langt det kom: se [Logger](#logs).

## Det sluttet å starte etter et programtillegg eller en dashbordstil { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Legg en tom fil med et av disse navnene ved siden av `default.xex`, over FTP eller på en PC, og start det igjen:

| Fil | |
|---|---|
| `plugins-off` | Starter uten noen programtillegg |
| `shell-hub` | Starter med Silverdash360s egen hub, uansett hva **Dashbordstil** sier |

Slå deretter av programtillegget eller velg en annen stil i innstillingene, eller fjern programtillegget i butikken, og slett filen. Til den er slettet, skjer hver oppstart uten dem.

Navnene har ikke noe filetternavn: Windows kan legge til `.txt` på en ny fil, så slå på **Filetternavn** i Filutforsker for å se det.

## Det starter to ganger etter at et programtillegg er lagt til { #it-starts-twice-after-adding-a-plugin }

Nye og oppdaterte programtillegg og dashbordstiler kompileres for konsollen første gang de brukes. Silverdash360 sier hvilke, kompilerer alle og starter på nytt av seg selv. La konsollen stå på til det er gjort. Det skjer én gang for hver versjon av et programtillegg, og én gang for alle etter at selve Silverdash360 er oppdatert.

Hvert av dem prøves høyst to ganger. Et som ikke kan kompileres, kjører likevel, men saktere.

## Ikke noe bilde etter bytte av skjermmodus { #no-picture-after-changing-the-display-mode }

En ny oppløsning går tilbake til den gamle etter 10 sekunder hvis du ikke svarer at du kan se den, så vent først.

En modus du har beholdt, brukes hver gang Silverdash360 starter, også etter at konsollen er flyttet til en annen TV. Hvis den TV-en ikke kan vise den, forsvinner bildet når Silverdash360 starter, og kommer tilbake i andre apper. Slett `display-mode.txt` i mappen `Data` for å gå tilbake til konsollens egen innstilling. Med [feilsøkingsserveren](settings.md#debug-server) på gjør `display.clear` det samme fra en PC.

## Et spill eller en app mangler { #a-game-or-app-is-missing }

- Hyllene viser bare installerte titler. BACK på hyllen, **Vis**, **Alt** viser resten også.
- **Oppdater biblioteket** i innstillingene leser alle pakker på nytt.
- Det letes etter homebrew i mappene `Apps` og `Games` på `Hdd1` og `Usb0` til `Usb2`, en mappe for hver med en `default.xex` i. En apps mappe i `Apps` uten en slik trenger en `.xex` med mappens navn (`Aurora\Aurora.xex`), eller bare én `.xex`.

## Et spilltillegg, et lagret spill eller en nedlastet video mangler { #an-add-on-save-or-downloaded-video-is-missing }

En oppstart ser bare etter nye spill, apper og temaer. En tittels spilltillegg, oppdateringer og lagrede spill leses på nytt når du åpner siden for den; **Oppdater biblioteket** i innstillingene leser alt, også nedlastede videoer.

## Bilder, butikken eller oppdateringer lastes ikke inn { #art-the-store-or-updates-dont-load }

- Kontroller konsollens dato og klokkeslett. Sikre tilkoblinger avvises når klokken går flere år feil, noe som skjer når en konsoll har vært uten strøm. **Still klokken fra Internett** i innstillingene, på som standard, stiller den når den er eldre enn din versjon av Silverdash360; en klokke som går feil, men er senere enn det, blir ikke oppdaget, så still den i konsollens innstillinger.
- Konsollen må være koblet til internett. Xbox LIVE trengs ikke, og Xbox LIVE kan forbli blokkert.

## Omslagsbildet eller temaet mangler { #the-box-art-or-the-theme-is-missing }

- Omslagsbilder kommer fra x360db, ellers fra Xbox Marketplace, første gang en tittel vises, så konsollen trenger internett én gang. En tittel ingen av dem har, får et omslag for sin type.
- Temaet som er i bruk, lagres, så det vises med en gang ved oppstart. Første gang, eller etter at du har valgt et annet, vises det når pakken for det er funnet.
- Hver profil har sitt eget tema, og det har også ingen pålogget: se [Temaer](settings.md#themes).

## En video spilles ikke av { #a-video-doesnt-play }

- **Videoen er kopibeskyttet**: noen videoer kjøpt på Xbox LIVE er kryptert, og bare konsollens eget dashbord kan spille av dem.
- Se [Medier](media.md#formats) for formatene. En fil som vises nedtonet, er i et format Silverdash360 ikke kan spille av, for eksempel RealMedia.
- Konsollen dekoder video uten hjelp fra grafikkbrikken, så 1080p-filer med høy bithastighet kan hakke. En 720p-versjon av filen spilles jevnere av.

## En medieserver vises ikke { #a-media-server-isnt-listed }

Se [Medieservere](media.md#media-servers).

## Starte helt på nytt { #starting-afresh }

Silverdash360 lagrer innstillingene sine, biblioteket det har lest, omslagsbildene og loggene sine i mappen `Data` ved siden av sin `default.xex`. Slett mappen, eller en fil i den, for å starte uten den:

| I `Data` | |
|---|---|
| `settings.txt` | Hyllealternativene dine og andre innstillinger |
| `library.bin` | Konsollens spill, apper og andre pakker det har lest, det samme for alle profiler, så det starter raskt |
| `Profiles` | Hver profils egne pakker, for eksempel lagrede spill og temaer, én fil per profil |
| `recent.txt` | Hva du har spilt i det siste fra Silverdash360 |
| `Plugins` | Hva hvert programtillegg lagrer, én mappe per programtillegg |
| `store-index.json` | Butikkens liste over apper, slik den sist ble lastet ned |
| `display-mode.txt` | En skjermmodus du har beholdt, som konsollens egne innstillinger ikke kan lagre |
| `ThemeChoice` | Temaet hver profil valgte, og det for ingen pålogget |
| `CurrentTheme` | Temaet som er i bruk for hver profil, så det vises med en gang |
| `CustomTheme` | Temaene laget i temaredigeringen, hver profils og det for ingen pålogget |
| `SavedThemes` | Temaene lagret med **Lagre som...**, for alle |
| `Art` | Omslagsbildene og butikkinformasjonen det har lastet ned |
| `Screenshots` | Skjermbilder tatt over feilsøkingsserveren |
| `Logs` | Hva det har gjort: se [Logger](#logs) |

## Logger { #logs }

- `Data\Logs\silverdash.log` er hva Silverdash360 har gjort i denne kjøringen, og `silverdash.log.last` i den forrige. De skrives underveis, så etter et krasj er de hele frem til det punktet.
- `default.log` ved siden av `default.xex` har de samme linjene og runtimens egne, fra før selve Silverdash360 kjører. Det er den du skal se i når det ikke starter. Den fra forrige kjøring er `default.log.last`.
- Når Silverdash360 avsluttes av seg selv på grunn av en feil, viser konsollen en melding med hva som gikk galt, avslutningskoden og hvilken logg du skal se i: med en gang, eller neste gang Silverdash360 startes. Et bilde av den hjelper i en problemrapport. Noen krasj etterlater ingen melding, bare loggen.

## Hva som er i mappen { #whats-in-the-folder }

Mappen har Silverdash360 og alt det kjører på. I tillegg til filene fra zip-filen kan den ha:

| I mappen | | Trygt å slette |
|---|---|---|
| `Data` | Innstillingene, biblioteket og bildene dine: se [Starte helt på nytt](#starting-afresh) | Ja, men det starter helt på nytt |
| `bak` | Versjonen før den siste oppdateringen: se [Gå tilbake](#going-back-to-the-version-before) | Ja |
| `last-exit.txt` | Hvorfor forrige kjøring ble avsluttet av seg selv, for meldingen ved neste oppstart, som sletter den | Ja |
| `default.log.last` | `default.log` fra forrige kjøring | Ja |
| `_release` | En oppdatering som pakkes ut | Ja, når ingen oppdatering pågår. Hver oppstart sletter den |
| `_update` | Et bygg sendt av utviklernes verktøy | Ja |
| `aot` | Programtillegg kompilert for denne konsollen | Ja. De kompileres på nytt neste gang de brukes |
| `Plugins`, `Shells` | Programtillegg og dashbordstiler | Bare for å fjerne dem. Butikken gjør det for dem den har installert |

Behold resten: `.dll`-filene, også `.ni.dll`-filene, `Assets`, `Fonts`, `ssl` (sertifikatene sikre tilkoblinger kontrolleres med) og `files.txt` og `ni.txt`, listene en oppdatering går etter.

## Gå tilbake til forrige versjon { #going-back-to-the-version-before }

En oppdatering legger versjonen den erstatter, i mappen `bak` ved siden av `default.xex`. Slik går du tilbake til den, over FTP fra en PC eller med en filbehandler på konsollen, mens Silverdash360 ikke kjører:

1. Slett `default.xex` og alle `.dll`-filene ved siden av den i mappen `Silverdash360`.
2. Kopier alt i `bak` til mappen `Silverdash360`, og erstatt filene som ligger der.
3. Start `default.xex`.

Innstillingene dine i `Data` blir værende. `bak` har bare den forrige versjonen, frem til neste oppdatering. Når du oppdaterer ved å kopiere filer fra en PC, havner bare biblioteker som er til overs, der, så kopier mappen fra konsollen først hvis du kanskje vil gå tilbake.

### Til 0.5.0, Silverlight-versjonen { #going-back-to-050 }

Etter overgangen fra 0.5.0 eller eldre inneholder `bak` hele 0.5.2, den siste Silverlight-versjonen: stegene ovenfor starter den igjen. Den tilbyr den nye versjonen på oppdateringsskjermen sin, der **Hopp over denne versjonen** gjør at den slutter å spørre. Den er borte fra `bak` etter den nye versjonens egen første oppdatering. Etter det kopierer du den gamle grunnpakken med `Silverdash360-0.5.0.zip` fra [utgivelsene](https://github.com/Digiex/Silverdash360/releases) til en egen mappe, ikke over den nye versjonen.

## I xenia { #in-xenia }

Emulatoren xenia kjører Silverdash360 for den som vil se seg rundt, men ikke alt fungerer der: ingen er logget på, butikken har ingen stasjon å installere på, konsollens tastatur åpnes ikke, og siden Skjerm i **Systeminnstillinger** kan avslutte kjøringen.

## Står du fortsatt fast? { #still-stuck }

Hvis ingenting her hjelper, [rapporter problemet](issues.md#reporting-a-problem) på GitHub; `Logs\silverdash.log.last` fra kjøringen som gikk galt, hjelper.
