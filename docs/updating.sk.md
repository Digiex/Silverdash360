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

Na PC vloží `install_updates.cmd` (Windows) alebo `install_updates.command` (macOS) zo základného balíka najnovšie vydanie do jeho priečinka `Silverdash360`, ktorý potom skopírujete do konzoly: pozrite si [Pridanie najnovšej aktualizácie](install.md#2-pridanie-najnovsej-aktualizacie). Ručne stiahnite zip [najnovšieho vydania](https://github.com/Digiex/Silverdash360/releases/latest) a skopírujte jeho obsah cez súbory v priečinku Silverdash360 v konzole, aby ich nahradil. Súbory runtimu zostanú, ako sú. Ak ste Silverdash360 nainštalovali na runtime, ktorý ste si vytvorili sami, a nie na základný balík, a nie je rovnaký ako ten, ktorý uvádza `NativeImage.txt`, vynechajte `Silverdash360.ni.dll`: s ním sa Silverdash360 na inom runtime nespustí.

Verzia 0.1.0 aktualizácie nehľadá, takže aktualizácia z nej na 0.1.1 alebo novšiu sa raz robí ručne.

## Akú verziu máte

Ukazuje ju **Verzia** v nastaveniach, napríklad `0.1.1, zostava 50 (commit 80c3ccc)`.
