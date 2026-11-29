# Uppdatering

Silverdash360 letar efter en ny version på GitHub några sekunder efter att den har startat, när du har låtit handkontrollen vara en stund. Konsolen måste vara ansluten till internet; Xbox LIVE behövs inte.

När det finns en ny version visar den vad som är nytt och frågar:

| Val | |
|---|---|
| **Uppdatera nu** | Laddar ned den nya versionen, installerar den och startar den. Det tar några sekunder. |
| **Senare** (eller B) | Frågar igen nästa gång Silverdash360 startar. |
| **Hoppa över den här versionen** | Frågar inte om den här versionen igen. En nyare erbjuds som vanligt. |

**Sök efter uppdateringar** i inställningarna letar när som helst, och erbjuder även en version du har hoppat över.

## Så installeras en uppdatering

Uppdateringen kontrolleras mot versionen på GitHub innan något ändras: dess storlek och SHA-256 måste stämma. Sedan lägger Silverdash360 varje ny fil bredvid den den ersätter, byter plats på dem och startar om. Versionens native image, `Silverdash360.ni.dll` (Silverdash360:s kod kompilerad med [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), som körs mycket snabbare), läggs bara in när konsolen har den runtime den kompilerades för, baspaketets; annars utelämnar Silverdash360 den och körs utan den, långsammare. Om ett steg misslyckas läggs de gamla filerna tillbaka och den fortsätter som förut. Dina inställningar och ditt bibliotek i mappen `Data` förblir som de är.

## Uppdatera för hand

På en dator lägger baspaketets `install_updates.cmd` (Windows) eller `install_updates.command` (macOS) den senaste versionen i dess mapp `Silverdash360`, för att kopiera till konsolen: se [Lägg till den senaste uppdateringen](install.md#2-lagg-till-den-senaste-uppdateringen). För hand laddar du ned zip-filen för den [senaste versionen](https://github.com/Digiex/Silverdash360/releases/latest) och kopierar innehållet över filerna i Silverdash360:s mapp på konsolen så att de ersätts. Runtime-filerna förblir som de är. Om du installerade Silverdash360 över en runtime du har gjort själv i stället för baspaketet, och den inte är samma som den `NativeImage.txt` anger, utelämna `Silverdash360.ni.dll`: Silverdash360 startar inte med den över en annan runtime.

Version 0.1.0 letar inte efter uppdateringar, så uppdateringen från den till 0.1.1 eller senare görs för hand en gång.

## Vilken version du har

**Version** i inställningarna visar den, till exempel `0.1.1, bygge 50 (commit 80c3ccc)`.
