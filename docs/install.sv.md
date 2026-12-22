# Installation { #installing }

Silverdash360 är en enda nedladdning från [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): en mapp med allt den behöver, som du kopierar till konsolen.

## Det här behöver du { #what-you-need }

- **En Xbox 360 som kör homebrew** (RGH eller JTAG). Silverdash360 är inte signerad för en vanlig konsol, så den startar inte på en sådan.
- **Ett sätt att kopiera filer till konsolen**, till exempel en FTP-klient eller en USB-enhet.

## 1. Ladda ned den { #1-download-it }

Ladda ned **`Silverdash360-Xbox360-<version>.zip`** från den [senaste versionen](https://github.com/Digiex/Silverdash360/releases/latest), till exempel `Silverdash360-Xbox360-1.0.0.zip`, och packa upp den i en ny mapp som heter `Silverdash360`.

!!! note "Vilken fil?"
    En version har flera zip-filer. För en ny installation på konsolen, eller för att uppdatera den för hand, behöver du bara `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` är för konsoler som fortfarande kör Silverdash360 0.5.0 eller äldre: deras uppdaterare hämtar den själv och går vidare till den nya versionen (se [Uppdatering](updating.md#from-050-or-older)). Installera den inte för hand.
    - `Silverdash360-<version>.zip` är samma filer för det gamla baspaketets `install_updates`-skript. Du behöver den inte.
    - `Silverdash360-Windows-<version>.zip` är Silverdash360 för en dator: se [På en dator](pc.md).

    Baspaketet från Digiex behövs inte längre: zip-filen har allt, med sin licens i `LICENSE.md` och licenserna för programvaran i den i `THIRD-PARTY-NOTICES.md` och mappen `licenses`.

## 2. Kopiera den till konsolen { #2-copy-it-to-the-console }

Kopiera mappen `Silverdash360` till konsolens hårddisk, till exempel till `Hdd1:\Apps\Silverdash360`, via FTP eller från en USB-enhet.

## 3. Starta den { #3-start-it }

Starta `default.xex` i den mappen med din filhanterare eller launcher. Första gången välkomnas du med några grundläggande inställningar, till exempel att starta FTP-servern med Silverdash360 (se [Välkomstskärm](settings.md#welcome-screen)), och den läser alla paket på konsolen, vilket tar en minut eller två med en stor samling; spelen och apparna fylls i medan den läser, och senare starter går snabbt.

Silverdash360 sparar sina inställningar, biblioteket den har läst och omslagsbilderna den har laddat ned i en mapp `Data` bredvid `default.xex`. Om du tar bort `Data` börjar den om från början.

## Nästa steg { #next }

- Nya versioner installerar sig själva när du säger till: se [Uppdatering](updating.md).
- För att hitta runt, se [Hitta runt](getting-around.md).
- Om något inte stämmer, se [Felsökning](troubleshooting.md).
- För att bygga Silverdash360 själv, se [Utveckling](development.md).
