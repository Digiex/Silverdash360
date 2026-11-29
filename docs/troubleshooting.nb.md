# Feilsøking { #troubleshooting }

## Det starter ikke, eller går tilbake til konsollens dashbord { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Kontroller at mappen har alt fra grunnpakken (`default.xex`, `xcoreclr.dll`, `agcore.dll` og resten) og oppdateringens filer over dem (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Se [Installering](install.md).
- En runtime du har laget selv, må komme fra Plex v0.0.0.7: se [Runtimen](development.md#the-runtime).
- Konsollen må kjøre homebrew.

## Et spill eller en app mangler { #a-game-or-app-is-missing }

- Hyllene viser bare installerte titler. BACK på hyllen, **Vis**, **Alt** viser resten også.
- **Oppdater biblioteket** i innstillingene leser alle pakker på nytt.
- Det letes etter homebrew i mappene `Apps` og `Games` på `Hdd1` og `Usb0` til `Usb2`, en mappe for hver med en `default.xex` i. En apps mappe i `Apps` uten en slik trenger en `.xex` med mappens navn (`Aurora\Aurora.xex`), eller bare én `.xex`.

## Et spilltillegg, et lagret spill eller en nedlastet video mangler { #an-add-on-save-or-downloaded-video-is-missing }

En oppstart ser bare etter nye spill, apper og temaer. En tittels spilltillegg, oppdateringer og lagrede spill leses på nytt når du åpner siden for den; **Oppdater biblioteket** i innstillingene leser alt, også nedlastede videoer.

## Omslagsbildet eller temaet mangler { #the-box-art-or-the-theme-is-missing }

- Omslagsbilder kommer fra x360db, ellers fra Xbox Marketplace, første gang en tittel vises, så konsollen trenger internett én gang. En tittel ingen av dem har, får et omslag for sin type.
- Temaet som er i bruk, lagres, så det vises med en gang ved oppstart. Første gang, eller etter at du har valgt et annet, vises det når pakken for det er funnet.
- Hver profil har sitt eget tema, og det har også ingen pålogget: se [Temaer](settings.md#themes).

## En video spilles ikke av { #a-video-doesnt-play }

Se [Medier](media.md#formats) for formatene konsollen spiller av. MKV- og AVI-filer vises, men kan ikke spilles av.

## En medieserver vises ikke { #a-media-server-isnt-listed }

Se [Medieservere](media.md#media-servers).

## Starte helt på nytt { #starting-afresh }

Silverdash360 lagrer innstillingene sine, biblioteket det har lest, omslagsbildene og loggene sine i mappen `Data` ved siden av sin `default.xex`. Slett mappen, eller en fil i den, for å starte uten den:

| I `Data` | |
|---|---|
| `settings.txt` | Hyllealternativene dine og andre innstillinger |
| `library.bin` | Konsollens spill, apper og andre pakker det har lest, det samme for alle profiler, så det starter raskt |
| `Profiles` | Hver profils egne pakker, for eksempel lagrede spill og temaer, én fil per profil |
| `ThemeChoice` | Temaet hver profil valgte, og det for ingen pålogget |
| `CurrentTheme` | Temaet som er i bruk for hver profil, så det vises med en gang |
| `CustomTheme` | Temaene laget i temaredigeringen, hver profils og det for ingen pålogget |
| `SavedThemes` | Temaene lagret med **Lagre som...**, for alle |
| `Art` | Omslagsbildene og butikkinformasjonen det har lastet ned |
| `Logs` | Hva det har gjort: `silverdash.log` for denne kjøringen, `silverdash.log.last` for den forrige |

Hvis ingenting her hjelper, [rapporter problemet](issues.md#reporting-a-problem) på GitHub; `Logs\silverdash.log.last` fra kjøringen som gikk galt, hjelper.
