# Aktualizace

Silverdash360 hledá novou verzi na GitHubu několik sekund po spuštění, jakmile chvíli nebudete používat ovladač. Potřebuje, aby konzole byla připojená k internetu; Xbox LIVE nepotřebuje.

Když je k dispozici nová verze, ukáže, co je v ní nového, a zeptá se:

| Volba | |
|---|---|
| **Aktualizovat nyní** | Stáhne novou verzi, nainstaluje ji a spustí. Trvá to několik sekund. |
| **Později** (nebo B) | Zeptá se znovu při příštím spuštění Silverdash360. |
| **Přeskočit tuto verzi** | Na tuto verzi se už nezeptá. Novější verze se nabídne jako obvykle. |

**Vyhledat aktualizace** v nastavení hledá kdykoli a nabídne i verzi, kterou jste přeskočili.

## Jak se aktualizace instaluje

Než se cokoli změní, aktualizace se zkontroluje podle vydání na GitHubu: její velikost a SHA-256 se musí shodovat. Silverdash360 pak každý nový soubor uloží vedle toho, který nahrazuje, prohodí je a znovu se spustí. Nativní obraz vydání, `Silverdash360.ni.dll` (kód Silverdash360 zkompilovaný pomocí [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), který běží mnohem rychleji), se nainstaluje jen tehdy, když má konzole runtime, pro který byl zkompilován, tedy ten ze základního balíčku; jinak ho Silverdash360 vynechá a běží bez něj, pomaleji. Pokud některý krok selže, vrátí se původní soubory a vše pokračuje jako předtím. Vaše nastavení a knihovna ve složce `Data` zůstanou, jak jsou.

## Ruční aktualizace

Pokud konzole není připojená k internetu nebo chcete mít kopii Silverdash360 na PC aktuální, aktualizujte základní balíček na PC a zkopírujte ho do konzole. Ne každé vydání má nový základní balíček, takže i právě stažený základní balíček je potřeba aktualizovat.

Automaticky, skripty základního balíčku: vedle jeho složky `Silverdash360` jsou `install_updates.cmd` a `install_updates.command`, které stáhnou nejnovější vydání z GitHubu, zkontrolují ho a vloží jeho soubory do složky.

- **Windows 10 nebo novější**: poklepejte na `install_updates.cmd`.
- **macOS 12 nebo novější**: poklepejte na `install_updates.command`. Pokud macOS hlásí, že ho nemůže zkontrolovat na škodlivý software, klikněte na něj pravým tlačítkem, zvolte **Otevřít** a pak znovu **Otevřít**; nebo spusťte `bash install_updates.command` v Terminálu.

Nebo ručně:

1. Stáhněte zip [nejnovějšího vydání](https://github.com/Digiex/Silverdash360/releases/latest) na GitHubu, například `Silverdash360-0.5.0.zip`.
2. Rozbalte vše, co obsahuje, do složky `Silverdash360` a nahraďte soubory, které tam jsou. `LICENSE.md`, `INSTALL.txt` a `NativeImage.txt` můžete vynechat.

Pak zkopírujte složku `Silverdash360` do konzole přes tu starou a nahraďte její soubory. Vaše nastavení a knihovna v její složce `Data` zůstanou, jak jsou. Soubory runtimu jsou v každém základním balíčku stejné, takže starší základní balíček aktualizovaný tímto způsobem je stejně dobrý jako nový.

Pokud jste Silverdash360 nainstalovali na runtime, který jste si vytvořili sami, a ne na základní balíček, a není stejný jako ten, který uvádí `NativeImage.txt`, vynechte `Silverdash360.ni.dll`: s ním se Silverdash360 na jiném runtimu nespustí. Skripty ho vynechají za vás.

Verze 0.1.0 aktualizace nehledá, takže aktualizace z ní na 0.1.1 nebo novější se jednou provádí ručně.

## Jakou verzi máte

Ukazuje ji **Verze** v nastavení, například `0.1.1, sestavení 50 (commit 80c3ccc)`.
