# Inštalácia

Silverdash360 sa skladá z dvoch častí: zo základného balíka so všetkým, čo potrebuje na spustenie, z [vlákna Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), a zo súborov najnovšej aktualizácie z [GitHubu](https://github.com/Digiex/Silverdash360/releases/latest), ktoré sa nakopírujú cezeň.

## Čo potrebujete

- **Xbox 360, na ktorom beží homebrew** (RGH alebo JTAG). Silverdash360 nie je podpísaný pre retailovú konzolu, takže sa na nej nespustí.
- **Spôsob, ako kopírovať súbory do konzoly**, napríklad klienta FTP alebo jednotku USB.

## 1. Stiahnutie základného balíka

Stiahnite základný balík, napríklad `Silverdash360-0.5.0-console.zip`, z prvého príspevku [vlákna Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) a rozbaľte ho. Obsahuje priečinok `Silverdash360` so všetkým, čo Silverdash360 potrebuje.

## 2. Pridanie najnovšej aktualizácie

Základný balík sa neaktualizuje s každou verziou, preto doň pridajte súbory tej najnovšej. Vedľa jeho priečinka `Silverdash360` sú dva skripty, ktoré to urobia: stiahnu najnovšie vydanie z GitHubu, skontrolujú ho a vložia jeho súbory do priečinka:

- **Windows 10 alebo novší**: dvakrát kliknite na `install_updates.cmd`.
- **macOS 12 alebo novší**: dvakrát kliknite na `install_updates.command`. Ak macOS hlási, že ho nemôže skontrolovať na škodlivý softvér, kliknite naň pravým tlačidlom, vyberte **Otvoriť** a potom znova **Otvoriť**; alebo spustite `bash install_updates.command` v Termináli.

Natívne obrazy vynechajú, rovnako ako aktualizácia v konzole, keď runtime balíka nie je ten, pre ktorý boli vytvorené. Spustite jeden z nich znova vždy, keď vyjde novšie vydanie, skôr než priečinok skopírujete do konzoly.

Alebo ručne:

1. Stiahnite zip [najnovšieho vydania](https://github.com/Digiex/Silverdash360/releases/latest) na GitHube, napríklad `Silverdash360-0.5.0.zip`.
2. Rozbaľte všetko, čo obsahuje, do priečinka `Silverdash360` základného balíka a nahraďte súbory, ktoré tam sú. `LICENSE.md`, `INSTALL.txt` a `NativeImage.txt` môžete vynechať.

Ak má najnovšie vydanie rovnakú verziu ako základný balík, nie je čo pridávať.

## 3. Skopírovanie do konzoly

Skopírujte priečinok `Silverdash360` na pevný disk konzoly, napríklad do `Hdd1:\Apps\Silverdash360`, cez FTP alebo z jednotky USB.

## 4. Spustenie

Spustite `default.xex` v tomto priečinku svojím správcom súborov alebo spúšťačom. Pri prvom spustení vás privíta niekoľkými základnými nastaveniami, napríklad spúšťaním servera FTP spolu so Silverdash360 (pozrite si [Uvítacia obrazovka](settings.md#welcome-screen)), a načíta všetky balíky v konzole, čo pri veľkej zbierke trvá minútu alebo dve; hry a aplikácie pribúdajú postupne a ďalšie spustenia sú rýchle.

Silverdash360 ukladá svoje nastavenia, načítanú knižnicu a stiahnuté obaly do priečinka `Data` vedľa `default.xex`. Odstránením priečinka `Data` začne odznova.

## Ďalej

- Nové verzie sa nainštalujú samy, keď to potvrdíte: pozrite si [Aktualizácia](updating.md).
- Ako sa v aplikácii zorientovať, nájdete v časti [Ovládanie](getting-around.md).
- Ak chcete Silverdash360 zostaviť sami alebo vytvoriť základný balík z aplikácie, na ktorej beží, pozrite si [Vývoj](development.md).
