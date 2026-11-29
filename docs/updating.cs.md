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

Na PC vloží `install_updates.cmd` (Windows) nebo `install_updates.command` (macOS) ze základního balíčku nejnovější vydání do jeho složky `Silverdash360`, kterou pak zkopírujete do konzole: viz [Přidání nejnovější aktualizace](install.md#2-pridani-nejnovejsi-aktualizace). Ručně stáhněte zip [nejnovějšího vydání](https://github.com/Digiex/Silverdash360/releases/latest) a zkopírujte jeho obsah přes soubory ve složce Silverdash360 v konzoli, aby je nahradil. Soubory runtimu zůstanou, jak jsou. Pokud jste Silverdash360 nainstalovali na runtime, který jste si vytvořili sami, a ne na základní balíček, a není stejný jako ten, který uvádí `NativeImage.txt`, vynechte `Silverdash360.ni.dll`: s ním se Silverdash360 na jiném runtimu nespustí.

Verze 0.1.0 aktualizace nehledá, takže aktualizace z ní na 0.1.1 nebo novější se jednou provádí ručně.

## Jakou verzi máte

Ukazuje ji **Verze** v nastavení, například `0.1.1, sestavení 50 (commit 80c3ccc)`.
