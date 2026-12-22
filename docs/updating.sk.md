# Aktualizácia { #updating }

Silverdash360 hľadá novú verziu na GitHube niekoľko sekúnd po spustení, keď chvíľu nebudete používať ovládač. Potrebuje, aby bola konzola pripojená na internet; Xbox LIVE nepotrebuje.

Keď je k dispozícii nová verzia, ukáže, čo je v nej nové, a opýta sa:

| Voľba | |
|---|---|
| **Aktualizovať teraz** | Stiahne novú verziu, nainštaluje ju a spustí. |
| **Neskôr** (alebo B) | Opýta sa znova pri ďalšom spustení Silverdash360. |
| **Preskočiť túto verziu** | Na túto verziu sa už nebude pýtať. Novšia verzia sa ponúkne ako zvyčajne. |

**Vyhľadať aktualizácie** v nastaveniach hľadá kedykoľvek a ponúkne aj verziu, ktorú ste preskočili.

## Ako sa aktualizácia inštaluje { #how-an-update-installs }

Silverdash360 stiahne z vydania `Silverdash360-Xbox360-<version>.zip`, a skôr než sa čokoľvek zmení, skontroluje ho podľa vydania na GitHube: jeho veľkosť a SHA-256 sa musia zhodovať. Potom každý nový súbor uloží vedľa toho, ktorý nahrádza, vymení ich a znova sa spustí. Zip je celý Silverdash360 vrátane runtimu, na ktorom beží, a skompilovaného kódu, takže sa všetky časti nahradia spolu. Ak niektorý krok zlyhá, vrátia sa pôvodné súbory a všetko pokračuje ako predtým. Vaše nastavenia a knižnica v priečinku `Data` zostanú, ako sú.

Súbory, ktoré nahradí, a knižnice, ktoré nová verzia už nepoužíva, sa presunú do priečinka `bak` vedľa `default.xex`. Verzia, ktorú ste mali, v ňom zostane do ďalšej aktualizácie, takže sa [k nej môžete vrátiť](troubleshooting.md#going-back-to-the-version-before). Priečinok môžete odstrániť.

## Z verzie 0.5.0 alebo staršej { #from-050-or-older }

Verzie do 0.5.0 bežia na platforme Silverlight. Ich aktualizátor nedokáže nainštalovať novú verziu priamo, takže to prebieha v dvoch krokoch, oba prebehnú samy:

1. Stará verzia ponúkne aktualizáciu ako zvyčajne. **Aktualizovať teraz** nainštaluje z vydania `AutoUpdate.zip`, poslednú verziu pre Silverlight (0.5.2), ktorej jedinou úlohou je prejsť ďalej, a spustí ju.
2. Niekoľko sekúnd po zobrazení hubu stiahne verzia 0.5.2 `Silverdash360-Xbox360-<version>.zip`, bez pýtania ho nainštaluje a spustí novú verziu. Trvá to minútu alebo dve, z jednotky USB dlhšie.

Ak už máte verziu 0.5.1, novú verziu stiahnuť nevie: [aktualizujte namiesto toho ručne](#updating-by-hand). Nastavenia zostanú.

Kým sa nová verzia nespustí, nechajte konzolu tak. Ak sa niečo pokazí, napríklad vypadne sieť, verzia 0.5.2 to oznámi a beží ďalej. Pri ďalšom spustení zobrazí obrazovku aktualizácie a **Aktualizovať teraz** na nej to skúsi znova. Ak sa Silverdash360 počas prechodu zavrie namiesto toho, aby sa znova spustil, spustite ho sami: pokračuje tam, kde skončil.

Ak obrazovka zostane dlhšie než dve minúty čierna alebo zamrznutá, keď jedna verzia spúšťa ďalšiu, konzolu vypnite a znova zapnite; prechod bude pokračovať sám. Stávalo sa to na konzolách, ktoré spúšťajú Silverdash360 cez DashLaunch a načítavajú stealth plugin (Proto).

Vaše nastavenia, knižnica a motívy zostanú zachované. Stará verzia vrátane svojho runtimu je v priečinku `bak`. Uvítacia obrazovka sa zobrazí ešte raz, s nastaveniami, ktoré sú nové.

## Ručná aktualizácia { #updating-by-hand }

Ak konzola nie je pripojená na internet, aktualizujte pomocou PC a súbory skopírujte:

1. Stiahnite `Silverdash360-Xbox360-<version>.zip` z [najnovšieho vydania](https://github.com/Digiex/Silverdash360/releases/latest) na GitHube.
2. Rozbaľte ho a skopírujte jeho súbory do priečinka `Silverdash360` v konzole a nahraďte súbory, ktoré tam sú.

Vaše nastavenia a knižnica v jeho priečinku `Data` zostanú, ako sú. Funguje to z ktorejkoľvek staršej verzie, aj z verzií pre Silverlight.

Skripty `install_updates.cmd` a `install_updates.command` starého základného balíka tiež stále fungujú: vezmú si z vydania `Silverdash360-<version>.zip`, ktorý obsahuje tie isté súbory.

## Akú verziu máte { #which-version-you-have }

Ukazuje ju **Verzia** v nastaveniach, napríklad `1.0.0, zostava 120 (commit 7e1b3a3)`.
