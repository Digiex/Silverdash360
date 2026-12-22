# Inštalácia { #installing }

Silverdash360 sa sťahuje ako jeden súbor z [GitHubu](https://github.com/Digiex/Silverdash360/releases/latest): je to priečinok so všetkým, čo potrebuje, ktorý skopírujete do konzoly.

## Čo potrebujete { #what-you-need }

- **Xbox 360, na ktorom beží homebrew** (RGH alebo JTAG). Silverdash360 nie je podpísaný pre retailovú konzolu, takže sa na nej nespustí.
- **Spôsob, ako kopírovať súbory do konzoly**, napríklad klienta FTP alebo jednotku USB.

## 1. Stiahnutie { #1-download-it }

Na stránke [najnovšieho vydania](https://github.com/Digiex/Silverdash360/releases/latest) stiahnite **`Silverdash360-Xbox360-<version>.zip`**, napríklad `Silverdash360-Xbox360-1.0.0.zip`, a rozbaľte ho do nového priečinka s názvom `Silverdash360`.

!!! note "Ktorý súbor?"
    Vydanie má niekoľko súborov zip. Na novú inštaláciu do konzoly alebo na ručnú aktualizáciu potrebujete len `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` je pre konzoly, na ktorých ešte beží Silverdash360 0.5.0 alebo starší: ich aktualizátor si ho vezme sám a prejde na novú verziu (pozrite si [Aktualizácia](updating.md#from-050-or-older)). Neinštalujte ho ručne.
    - `Silverdash360-<version>.zip` obsahuje tie isté súbory pre skripty `install_updates` starého základného balíka. Nepotrebujete ho.
    - `Silverdash360-Windows-<version>.zip` je Silverdash360 pre PC: pozrite si [Na PC](pc.md).

    Základný balík z Digiex už nie je potrebný: zip obsahuje všetko, svoju licenciu v súbore `LICENSE.md` a licencie softvéru, ktorý je v ňom, v súbore `THIRD-PARTY-NOTICES.md` a v priečinku `licenses`.

## 2. Skopírovanie do konzoly { #2-copy-it-to-the-console }

Skopírujte priečinok `Silverdash360` na pevný disk konzoly, napríklad do `Hdd1:\Apps\Silverdash360`, cez FTP alebo z jednotky USB.

## 3. Spustenie { #3-start-it }

Spustite `default.xex` v tomto priečinku svojím správcom súborov alebo spúšťačom. Pri prvom spustení vás privíta niekoľkými základnými nastaveniami, napríklad spúšťaním servera FTP spolu so Silverdash360 (pozrite si [Uvítacia obrazovka](settings.md#welcome-screen)), a načíta všetky balíky v konzole, čo pri veľkej zbierke trvá minútu alebo dve; hry a aplikácie pribúdajú postupne a ďalšie spustenia sú rýchle.

Silverdash360 ukladá svoje nastavenia, načítanú knižnicu a stiahnuté obaly do priečinka `Data` vedľa `default.xex`. Odstránením priečinka `Data` začne odznova.

## Ďalej { #next }

- Nové verzie sa nainštalujú samy, keď to potvrdíte: pozrite si [Aktualizácia](updating.md).
- Ako sa v aplikácii zorientovať, nájdete v časti [Ovládanie](getting-around.md).
- Ak niečo nefunguje, ako má, pozrite si [Riešenie problémov](troubleshooting.md).
- Ak chcete Silverdash360 zostaviť sami, pozrite si [Vývoj](development.md).
