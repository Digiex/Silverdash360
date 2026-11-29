# Installation

Silverdash360 består av två delar: ett baspaket med allt som behövs för att köra den, från [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), och filerna från den senaste uppdateringen på [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), som läggs ovanpå.

## Det här behöver du

- **En Xbox 360 som kör homebrew** (RGH eller JTAG). Silverdash360 är inte signerad för en vanlig konsol, så den startar inte på en sådan.
- **Ett sätt att kopiera filer till konsolen**, till exempel en FTP-klient eller en USB-enhet.

## 1. Ladda ned baspaketet

Ladda ned baspaketet, till exempel `Silverdash360-0.1.2-console.zip`, från första inlägget i [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) och packa upp det. Det innehåller en mapp `Silverdash360` med allt som Silverdash360 behöver.

## 2. Lägg till den senaste uppdateringen

Baspaketet uppdateras inte med varje version, så lägg till den nyaste versionens filer. Bredvid mappen `Silverdash360` finns två skript som gör det: de laddar ned den senaste versionen från GitHub, kontrollerar den och lägger dess filer i mappen:

- **Windows 10 eller senare**: dubbelklicka på `install_updates.cmd`.
- **macOS 12 eller senare**: dubbelklicka på `install_updates.command`. Om macOS säger att den inte kan söka efter skadlig programvara i den, högerklicka på den, välj **Öppna** och sedan **Öppna** igen; eller kör `bash install_updates.command` i Terminal.

De utelämnar native images, precis som konsolens egen uppdatering gör, när paketets runtime inte är den de gjordes för. Kör ett av dem igen när det finns en nyare version, innan du kopierar mappen till konsolen.

Eller för hand:

1. Ladda ned zip-filen för den [senaste versionen](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub, till exempel `Silverdash360-0.1.2.zip`.
2. Packa upp allt i den till baspaketets mapp `Silverdash360` och ersätt filerna som finns där. `LICENSE.md`, `INSTALL.txt` och `NativeImage.txt` kan utelämnas.

Om den senaste versionen har samma versionsnummer som baspaketet finns det inget att lägga till.

## 3. Kopiera den till konsolen

Kopiera mappen `Silverdash360` till konsolens hårddisk, till exempel till `Hdd1:\Apps\Silverdash360`, via FTP eller från en USB-enhet.

## 4. Starta den

Starta `default.xex` i den mappen med din filhanterare eller launcher. Första gången välkomnas du med några grundläggande inställningar, till exempel att starta FTP-servern med Silverdash360 (se [Välkomstskärm](settings.md#welcome-screen)), och den läser alla paket på konsolen, vilket tar en minut eller två med en stor samling; spelen och apparna fylls i medan den läser, och senare starter går snabbt.

Silverdash360 sparar sina inställningar, biblioteket den har läst och omslagsbilderna den har laddat ned i en mapp `Data` bredvid `default.xex`. Om du tar bort `Data` börjar den om från början.

## Nästa steg

- Nya versioner installerar sig själva när du säger till: se [Uppdatering](updating.md).
- För att hitta runt, se [Hitta runt](getting-around.md).
- För att bygga Silverdash360 själv, eller göra baspaketet från appen den körs på, se [Utveckling](development.md).
