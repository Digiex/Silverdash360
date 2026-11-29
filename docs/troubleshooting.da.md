# Fejlfinding { #troubleshooting }

## Det starter ikke, eller går tilbage til konsollens dashboard { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Tjek, at mappen har alt fra basispakken (`default.xex`, `xcoreclr.dll`, `agcore.dll` og resten) og opdateringens filer oven i dem (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Se [Installation](install.md).
- En runtime, du selv har lavet, skal komme fra Plex v0.0.0.7: se [Runtimen](development.md#the-runtime).
- Konsollen skal køre homebrew.

## Et spil eller en app mangler { #a-game-or-app-is-missing }

- Hylderne viser kun installerede titler. BACK på hylden, **Vis**, **Alt** viser også resten.
- **Opdater bibliotek** i indstillingerne læser alle pakker igen.
- Der søges efter homebrew i mapperne `Apps` og `Games` på `Hdd1` og `Usb0` til `Usb2`, en mappe for hver med en `default.xex` i. En apps mappe i `Apps` uden en sådan skal have en `.xex` med mappens navn (`Aurora\Aurora.xex`) eller kun én `.xex`.

## En tilføjelse, et gemt spil eller en downloadet video mangler { #an-add-on-save-or-downloaded-video-is-missing }

En start søger kun efter nye spil, apps og temaer. En titels tilføjelser, opdateringer og gemte spil læses igen, når du åbner dens side; **Opdater bibliotek** i indstillingerne læser alt, også downloadede videoer.

## Omslaget eller temaet mangler { #the-box-art-or-the-theme-is-missing }

- Omslagsbilleder kommer fra x360db, eller ellers Xbox Marketplace, første gang en titel vises, så konsollen skal være på internettet én gang. En titel, som ingen af dem har, får et omslag for sin slags.
- Det tema, der er i brug, gemmes, så det vises med det samme ved en start. Første gang, eller efter at du har valgt et andet, vises det, når dets pakke er fundet.
- Hver profil har sit eget tema, og det har ingen logget på også: se [Temaer](settings.md#themes).

## En video afspilles ikke { #a-video-doesnt-play }

Se [Medier](media.md#formats) for de formater, konsollen afspiller. MKV- og AVI-filer vises, men kan ikke afspilles.

## En medieserver vises ikke { #a-media-server-isnt-listed }

Se [Medieservere](media.md#media-servers).

## Start forfra { #starting-afresh }

Silverdash360 gemmer sine indstillinger, det bibliotek, det har læst, omslagsbillederne og sine logfiler i mappen `Data` ved siden af sin `default.xex`. Slet mappen, eller en fil i den, for at starte uden den:

| I `Data` | |
|---|---|
| `settings.txt` | Dine hyldeindstillinger og andre indstillinger |
| `library.bin` | Konsollens spil, apps og andre pakker, som det har læst, de samme for alle profiler, så det starter hurtigt |
| `Profiles` | Hver profils egne pakker, for eksempel dens gemte spil og temaer, en fil pr. profil |
| `ThemeChoice` | Det tema, hver profil valgte, og det til ingen logget på |
| `CurrentTheme` | Det tema, der er i brug for hver profil, så det vises med det samme |
| `CustomTheme` | De temaer, der er lavet i temaeditoren, hver profils og ingen logget på's |
| `SavedThemes` | De temaer, der er gemt med **Gem som...**, til alle |
| `Art` | De omslagsbilleder og butiksoplysninger, det har downloadet |
| `Logs` | Hvad det har gjort: `silverdash.log` for denne kørsel, `silverdash.log.last` for den forrige |

Når intet her hjælper, så [rapporter problemet](issues.md#reporting-a-problem) på GitHub; `Logs\silverdash.log.last` fra den kørsel, der gik galt, hjælper.
