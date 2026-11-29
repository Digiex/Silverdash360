# Aktualizácia

Silverdash360 hľadá novú verziu na GitHube niekoľko sekúnd po spustení, keď chvíľu nebudete používať ovládač. Potrebuje, aby bola konzola pripojená na internet; Xbox LIVE nepotrebuje.

Keď je k dispozícii nová verzia, ukáže, čo je v nej nové, a opýta sa:

| Voľba | |
|---|---|
| **Aktualizovať teraz** | Stiahne novú verziu, nainštaluje ju a spustí. Trvá to niekoľko sekúnd. |
| **Neskôr** (alebo B) | Opýta sa znova pri ďalšom spustení Silverdash360. |
| **Preskočiť túto verziu** | Na túto verziu sa už nebude pýtať. Novšia verzia sa ponúkne ako zvyčajne. |

**Vyhľadať aktualizácie** v nastaveniach hľadá kedykoľvek a ponúkne aj verziu, ktorú ste preskočili.

## Ako sa aktualizácia inštaluje

Skôr než sa čokoľvek zmení, aktualizácia sa skontroluje podľa vydania na GitHube: jej veľkosť a SHA-256 sa musia zhodovať. Silverdash360 potom každý nový súbor uloží vedľa toho, ktorý nahrádza, vymení ich a znova sa spustí. Natívny obraz vydania, `Silverdash360.ni.dll` (kód Silverdash360 skompilovaný pomocou [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), ktorý beží oveľa rýchlejšie), sa nainštaluje len vtedy, keď má konzola runtime, pre ktorý bol skompilovaný, teda ten zo základného balíka; inak ho Silverdash360 vynechá a beží bez neho, pomalšie. Ak niektorý krok zlyhá, vrátia sa pôvodné súbory a všetko pokračuje ako predtým. Vaše nastavenia a knižnica v priečinku `Data` zostanú, ako sú.

## Ručná aktualizácia

Ak konzola nie je pripojená na internet alebo ak chcete mať kópiu Silverdash360 na PC aktuálnu, aktualizujte základný balík na PC a skopírujte ho do konzoly. Nie každé vydanie má nový základný balík, takže aj práve stiahnutý základný balík treba aktualizovať.

Automaticky, skriptmi základného balíka: vedľa jeho priečinka `Silverdash360` sú `install_updates.cmd` a `install_updates.command`, ktoré stiahnu najnovšie vydanie z GitHubu, skontrolujú ho a vložia jeho súbory do priečinka.

- **Windows 10 alebo novší**: dvakrát kliknite na `install_updates.cmd`.
- **macOS 12 alebo novší**: dvakrát kliknite na `install_updates.command`. Ak macOS hlási, že ho nemôže skontrolovať na škodlivý softvér, kliknite naň pravým tlačidlom, vyberte **Otvoriť** a potom znova **Otvoriť**; alebo spustite `bash install_updates.command` v Termináli.

Alebo ručne:

1. Stiahnite zip [najnovšieho vydania](https://github.com/Digiex/Silverdash360/releases/latest) na GitHube, napríklad `Silverdash360-0.5.0.zip`.
2. Rozbaľte všetko, čo obsahuje, do priečinka `Silverdash360` a nahraďte súbory, ktoré tam sú. `LICENSE.md`, `INSTALL.txt` a `NativeImage.txt` môžete vynechať.

Potom skopírujte priečinok `Silverdash360` do konzoly cez starý a nahraďte jeho súbory. Vaše nastavenia a knižnica v jeho priečinku `Data` zostanú, ako sú. Súbory runtimu sú v každom základnom balíku rovnaké, takže starší základný balík aktualizovaný týmto spôsobom je rovnako dobrý ako nový.

Ak ste Silverdash360 nainštalovali na runtime, ktorý ste si vytvorili sami, a nie na základný balík, a nie je rovnaký ako ten, ktorý uvádza `NativeImage.txt`, vynechajte `Silverdash360.ni.dll`: s ním sa Silverdash360 na inom runtime nespustí. Skripty ho vynechajú za vás.

Verzia 0.1.0 aktualizácie nehľadá, takže aktualizácia z nej na 0.1.1 alebo novšiu sa raz robí ručne.

## Akú verziu máte

Ukazuje ju **Verzia** v nastaveniach, napríklad `0.1.1, zostava 50 (commit 80c3ccc)`.
