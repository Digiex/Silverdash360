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

Utan internet på konsolen, eller för att hålla en kopia av Silverdash360 på en dator uppdaterad, uppdaterar du baspaketet på en dator och kopierar det till konsolen. Alla versioner har inte ett nytt baspaket, så även ett nyss nedladdat baspaket behöver uppdateras.

Automatiskt, med baspaketets skript: bredvid mappen `Silverdash360` finns `install_updates.cmd` och `install_updates.command`, som laddar ned den senaste versionen från GitHub, kontrollerar den och lägger dess filer i mappen.

- **Windows 10 eller senare**: dubbelklicka på `install_updates.cmd`.
- **macOS 12 eller senare**: dubbelklicka på `install_updates.command`. Om macOS säger att den inte kan söka efter skadlig programvara i den, högerklicka på den, välj **Öppna** och sedan **Öppna** igen; eller kör `bash install_updates.command` i Terminal.

Eller för hand:

1. Ladda ned zip-filen för den [senaste versionen](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub, till exempel `Silverdash360-0.5.0.zip`.
2. Packa upp allt i den till mappen `Silverdash360` och ersätt filerna som finns där. `LICENSE.md`, `INSTALL.txt` och `NativeImage.txt` kan utelämnas.

Kopiera sedan mappen `Silverdash360` till konsolen över den gamla och ersätt dess filer. Dina inställningar och ditt bibliotek i dess mapp `Data` förblir som de är. Runtime-filerna är desamma i alla baspaket, så ett äldre baspaket som uppdaterats på det här sättet är lika bra som ett nytt.

Om du installerade Silverdash360 över en runtime du har gjort själv i stället för baspaketet, och den inte är samma som den `NativeImage.txt` anger, utelämna `Silverdash360.ni.dll`: Silverdash360 startar inte med den över en annan runtime. Skripten utelämnar den åt dig.

Version 0.1.0 letar inte efter uppdateringar, så uppdateringen från den till 0.1.1 eller senare görs för hand en gång.

## Vilken version du har

**Version** i inställningarna visar den, till exempel `0.1.1, bygge 50 (commit 80c3ccc)`.
