# Riešenie problémov { #troubleshooting }

## Nespustí sa alebo sa vráti do dashboardu konzoly { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Skontrolujte, či má priečinok všetko zo základného balíka (`default.xex`, `xcoreclr.dll`, `agcore.dll` a ostatné) a cez ne súbory aktualizácie (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Pozrite si [Inštalácia](install.md).
- Runtime, ktorý ste si vytvorili sami, musí pochádzať z Plex v0.0.0.7: pozrite si [Runtime](development.md#the-runtime).
- Konzola musí spúšťať homebrew.

## Chýba hra alebo aplikácia { #a-game-or-app-is-missing }

- Police zobrazujú len nainštalované tituly. BACK na polici, **Zobraziť**, **Všetko** zobrazí aj ostatné.
- **Obnoviť knižnicu** v nastaveniach znova načíta všetky balíky.
- Homebrew sa hľadá v priečinkoch `Apps` a `Games` na `Hdd1` a `Usb0` až `Usb2`, každý v priečinku so súborom `default.xex`. Priečinok aplikácie v `Apps` bez neho potrebuje súbor `.xex` pomenovaný podľa priečinka (`Aurora\Aurora.xex`) alebo len jeden súbor `.xex`.

## Chýba doplnok, uložená hra alebo stiahnuté video { #an-add-on-save-or-downloaded-video-is-missing }

Pri spustení sa hľadajú len nové hry, aplikácie a motívy. Doplnky, aktualizácie a uložené hry titulu sa znova načítajú, keď otvoríte jeho stránku; **Obnoviť knižnicu** v nastaveniach načíta všetko, aj stiahnuté videá.

## Chýba obal alebo motív { #the-box-art-or-the-theme-is-missing }

- Obal pochádza z x360db, alebo inak z Xbox Marketplace, pri prvom zobrazení titulu, takže konzola musí byť raz pripojená na internet. Titul, ktorý nemá ani jeden, dostane obal podľa svojho druhu.
- Používaný motív sa ukladá, takže pri spustení sa zobrazí hneď. Prvýkrát, alebo po výbere iného, sa zobrazí, keď sa nájde jeho balík.
- Každý profil má vlastný motív a rovnako aj stav bez prihlásenia: pozrite si [Motívy](settings.md#themes).

## Video sa neprehrá { #a-video-doesnt-play }

Formáty, ktoré konzola prehrá, nájdete v časti [Médiá](media.md#formats). Súbory MKV a AVI sa zobrazujú, ale nedajú sa prehrať.

## Mediálny server sa nezobrazuje { #a-media-server-isnt-listed }

Pozrite si [Mediálne servery](media.md#media-servers).

## Začať odznova { #starting-afresh }

Silverdash360 ukladá svoje nastavenia, načítanú knižnicu, obaly a svoje záznamy do priečinka `Data` vedľa svojho súboru `default.xex`. Odstráňte priečinok alebo súbor v ňom, aby sa spustil bez neho:

| V `Data` | |
|---|---|
| `settings.txt` | Možnosti políc a ostatné nastavenia |
| `library.bin` | Hry, aplikácie a ďalšie balíky konzoly, ktoré načítal, rovnaké pre každý profil, aby sa spúšťal rýchlo |
| `Profiles` | Vlastné balíky každého profilu, napríklad jeho uložené hry a motívy, jeden súbor na profil |
| `ThemeChoice` | Motív, ktorý si vybral každý profil, a motív pre stav bez prihlásenia |
| `CurrentTheme` | Používaný motív pre každý profil, aby sa zobrazil hneď |
| `CustomTheme` | Motívy vytvorené v editore motívov, každého profilu aj stavu bez prihlásenia |
| `SavedThemes` | Motívy uložené cez **Uložiť ako...**, pre všetkých |
| `Art` | Stiahnuté obaly a údaje z obchodu |
| `Logs` | Čo robil: `silverdash.log` pre tento beh, `silverdash.log.last` pre predchádzajúci |

Keď nič z tohto nepomôže, [nahláste problém](issues.md#reporting-a-problem) na GitHube; pomôže `Logs\silverdash.log.last` z behu, pri ktorom sa niečo pokazilo.
