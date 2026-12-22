# Uppdatering { #updating }

Silverdash360 letar efter en ny version på GitHub några sekunder efter att den har startat, när du har låtit handkontrollen vara en stund. Konsolen måste vara ansluten till internet; Xbox LIVE behövs inte.

När det finns en ny version visar den vad som är nytt och frågar:

| Val | |
|---|---|
| **Uppdatera nu** | Laddar ned den nya versionen, installerar den och startar den. |
| **Senare** (eller B) | Frågar igen nästa gång Silverdash360 startar. |
| **Hoppa över den här versionen** | Frågar inte om den här versionen igen. En nyare erbjuds som vanligt. |

**Sök efter uppdateringar** i inställningarna letar när som helst, och erbjuder även en version du har hoppat över.

## Så installeras en uppdatering { #how-an-update-installs }

Silverdash360 laddar ned versionens `Silverdash360-Xbox360-<version>.zip` och kontrollerar den mot versionen på GitHub innan något ändras: dess storlek och SHA-256 måste stämma. Sedan lägger den varje ny fil bredvid den den ersätter, byter plats på dem och startar om. Zip-filen är hela Silverdash360, även den runtime den körs på och dess kompilerade kod, så alla delar byts ut tillsammans. Om ett steg misslyckas läggs de gamla filerna tillbaka och den fortsätter som förut. Dina inställningar och ditt bibliotek i mappen `Data` förblir som de är.

Filerna den ersätter, och bibliotek som den nya versionen inte längre använder, läggs i en mapp `bak` bredvid `default.xex`. Där ligger versionen du hade fram till nästa uppdatering, så att du kan [gå tillbaka till den](troubleshooting.md#going-back-to-the-version-before). Du kan ta bort mappen.

## Från 0.5.0 eller äldre { #from-050-or-older }

Versioner till och med 0.5.0 körs på Silverlight. Deras uppdaterare kan inte installera den nya versionen direkt, så det sker i två steg, som båda går av sig själva:

1. Den gamla versionen erbjuder uppdateringen som vanligt. **Uppdatera nu** installerar `AutoUpdate.zip` från versionen på GitHub, en sista Silverlight-version (0.5.2) vars enda uppgift är att gå vidare, och startar den.
2. Några sekunder efter att hubben visas laddar 0.5.2 ned `Silverdash360-Xbox360-<version>.zip`, installerar den utan att fråga och startar den nya versionen. Det tar en minut eller två, längre från en USB-enhet.

Om du redan har 0.5.1 kan den inte ladda ned den nya versionen: [uppdatera för hand](#updating-by-hand) i stället. Dina inställningar finns kvar.

Låt konsolen vara tills den nya versionen startar. Om något går fel, till exempel att nätverket bryts, säger 0.5.2 till och fortsätter att köras. Nästa gång den startar visar den uppdateringsskärmen, och **Uppdatera nu** där försöker igen. Om Silverdash360 stängs under övergången i stället för att starta om, starta den själv: den fortsätter där den var.

Om skärmen förblir svart eller frusen i mer än två minuter när en version startar nästa, stäng av konsolen och slå på den igen; övergången fortsätter av sig själv. Det har hänt på konsoler som startar Silverdash360 med DashLaunch och laddar en stealth-plugin (Proto).

Dina inställningar, ditt bibliotek och dina teman följer med. Den gamla versionen, med sin runtime, finns i mappen `bak`. Välkomstskärmen visas en gång till, med de inställningar som är nya.

## Uppdatera för hand { #updating-by-hand }

Utan internet på konsolen hämtar du uppdateringen på en dator och kopierar över filerna:

1. Ladda ned `Silverdash360-Xbox360-<version>.zip` från den [senaste versionen](https://github.com/Digiex/Silverdash360/releases/latest) på GitHub.
2. Packa upp den, kopiera dess filer till mappen `Silverdash360` på konsolen och ersätt filerna som finns där.

Dina inställningar och ditt bibliotek i dess mapp `Data` förblir som de är. Det här fungerar från alla äldre versioner, även Silverlight-versionerna.

Det gamla baspaketets `install_updates.cmd` och `install_updates.command` fungerar också fortfarande: de hämtar versionens `Silverdash360-<version>.zip`, som har samma filer.

## Vilken version du har { #which-version-you-have }

**Version** i inställningarna visar den, till exempel `1.0.0, bygge 120 (commit 7e1b3a3)`.
