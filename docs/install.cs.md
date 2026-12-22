# Instalace { #installing }

Silverdash360 se stahuje jako jeden soubor z [GitHubu](https://github.com/Digiex/Silverdash360/releases/latest): je to složka se vším, co potřebuje, kterou zkopírujete do konzole.

## Co potřebujete { #what-you-need }

- **Xbox 360, na kterém běží homebrew** (RGH nebo JTAG). Silverdash360 není podepsaný pro retailovou konzoli, takže se na ní nespustí.
- **Způsob, jak kopírovat soubory do konzole**, například klienta FTP nebo jednotku USB.

## 1. Stažení { #1-download-it }

Na stránce [nejnovějšího vydání](https://github.com/Digiex/Silverdash360/releases/latest) stáhněte **`Silverdash360-Xbox360-<version>.zip`**, například `Silverdash360-Xbox360-1.0.0.zip`, a rozbalte ho do nové složky s názvem `Silverdash360`.

!!! note "Který soubor?"
    Vydání má několik souborů zip. Pro novou instalaci do konzole nebo ruční aktualizaci potřebujete jen `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` je pro konzole, na kterých ještě běží Silverdash360 0.5.0 nebo starší: jejich aktualizátor si ho vezme sám a přejde na novou verzi (viz [Aktualizace](updating.md#from-050-or-older)). Neinstalujte ho ručně.
    - `Silverdash360-<version>.zip` obsahuje tytéž soubory pro skripty `install_updates` starého základního balíčku. Nepotřebujete ho.
    - `Silverdash360-Windows-<version>.zip` je Silverdash360 pro PC: viz [Na PC](pc.md).

    Základní balíček z Digiex už není potřeba: zip obsahuje vše, svou licenci v souboru `LICENSE.md` a licence softwaru, který je v něm, v souboru `THIRD-PARTY-NOTICES.md` a ve složce `licenses`.

## 2. Zkopírování do konzole { #2-copy-it-to-the-console }

Zkopírujte složku `Silverdash360` na pevný disk konzole, například do `Hdd1:\Apps\Silverdash360`, přes FTP nebo z jednotky USB.

## 3. Spuštění { #3-start-it }

Spusťte `default.xex` v této složce svým správcem souborů nebo spouštěčem. Při prvním spuštění vás přivítá několika základními nastaveními, například spouštěním serveru FTP spolu se Silverdash360 (viz [Uvítací obrazovka](settings.md#welcome-screen)), a načte všechny balíčky v konzoli, což u velké sbírky trvá minutu nebo dvě; hry a aplikace přibývají postupně a další spuštění jsou rychlá.

Silverdash360 ukládá svá nastavení, načtenou knihovnu a stažené obaly do složky `Data` vedle `default.xex`. Smazáním složky `Data` začne od začátku.

## Dále { #next }

- Nové verze se nainstalují samy, když to potvrdíte: viz [Aktualizace](updating.md).
- Jak se v aplikaci zorientovat, najdete v části [Ovládání](getting-around.md).
- Pokud něco nefunguje, jak má, viz [Řešení problémů](troubleshooting.md).
- Pokud chcete Silverdash360 sestavit sami, viz [Vývoj](development.md).
