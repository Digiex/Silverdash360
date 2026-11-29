# Instalace

Silverdash360 se skládá ze dvou částí: ze základního balíčku se vším, co potřebuje ke spuštění, z [vlákna Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), a ze souborů nejnovější aktualizace z [GitHubu](https://github.com/Digiex/Silverdash360/releases/latest), které se nakopírují přes něj.

## Co potřebujete

- **Xbox 360, na kterém běží homebrew** (RGH nebo JTAG). Silverdash360 není podepsaný pro retailovou konzoli, takže se na ní nespustí.
- **Způsob, jak kopírovat soubory do konzole**, například klienta FTP nebo jednotku USB.

## 1. Stažení základního balíčku

Stáhněte základní balíček, například `Silverdash360-0.1.2-console.zip`, z prvního příspěvku [vlákna Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) a rozbalte ho. Obsahuje složku `Silverdash360` se vším, co Silverdash360 potřebuje.

## 2. Přidání nejnovější aktualizace

Základní balíček se neaktualizuje s každou verzí, proto do něj přidejte soubory té nejnovější. Vedle jeho složky `Silverdash360` jsou dva skripty, které to udělají: stáhnou nejnovější vydání z GitHubu, zkontrolují ho a vloží jeho soubory do složky:

- **Windows 10 nebo novější**: poklepejte na `install_updates.cmd`.
- **macOS 12 nebo novější**: poklepejte na `install_updates.command`. Pokud macOS hlásí, že ho nemůže zkontrolovat na škodlivý software, klikněte na něj pravým tlačítkem, zvolte **Otevřít** a pak znovu **Otevřít**; nebo spusťte `bash install_updates.command` v Terminálu.

Nativní obrazy vynechají, stejně jako aktualizace v konzoli, když runtime balíčku není ten, pro který byly vytvořeny. Spusťte jeden z nich znovu pokaždé, když vyjde novější vydání, než složku zkopírujete do konzole.

Nebo ručně:

1. Stáhněte zip [nejnovějšího vydání](https://github.com/Digiex/Silverdash360/releases/latest) na GitHubu, například `Silverdash360-0.1.2.zip`.
2. Rozbalte vše, co obsahuje, do složky `Silverdash360` základního balíčku a nahraďte soubory, které tam jsou. `LICENSE.md`, `INSTALL.txt` a `NativeImage.txt` můžete vynechat.

Pokud má nejnovější vydání stejnou verzi jako základní balíček, není co přidávat.

## 3. Zkopírování do konzole

Zkopírujte složku `Silverdash360` na pevný disk konzole, například do `Hdd1:\Apps\Silverdash360`, přes FTP nebo z jednotky USB.

## 4. Spuštění

Spusťte `default.xex` v této složce svým správcem souborů nebo spouštěčem. Při prvním spuštění vás přivítá několika základními nastaveními, například spouštěním serveru FTP spolu se Silverdash360 (viz [Uvítací obrazovka](settings.md#welcome-screen)), a načte všechny balíčky v konzoli, což u velké sbírky trvá minutu nebo dvě; hry a aplikace přibývají postupně a další spuštění jsou rychlá.

Silverdash360 ukládá svá nastavení, načtenou knihovnu a stažené obaly do složky `Data` vedle `default.xex`. Smazáním složky `Data` začne od začátku.

## Dále

- Nové verze se nainstalují samy, když to potvrdíte: viz [Aktualizace](updating.md).
- Jak se v aplikaci zorientovat, najdete v části [Ovládání](getting-around.md).
- Pokud chcete Silverdash360 sestavit sami nebo vytvořit základní balíček z aplikace, na které běží, viz [Vývoj](development.md).
