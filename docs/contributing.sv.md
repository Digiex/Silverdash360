# Bidra { #contributing }

Bidrag är välkomna: rättningar, funktioner, dokumentation, testning på din konsol och bra felrapporter. Pull requests skickas till [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Sätt att hjälpa till { #ways-to-help }

- **Rapportera problem och idéer** på [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): se [Problem och idéer](issues.md).
- **Testa på din konsol**, särskilt med en stor samling, USB-enheter, mediaservrar eller teman som andra kanske inte har, och berätta vad som fungerar och vad som inte gör det.
- **Översätt den** till ditt språk: se [Översätta](translating.md).
- **Förbättra dokumentationen**: varje sida här har en redigeringslänk till sin fil i mappen `docs`.
- **Rätta något eller lägg till en funktion** med en pull request.

## Innan du börjar { #before-you-start }

För en liten rättning räcker en pull request ensam. För en ny funktion eller en större ändring, öppna först ett [ärende](https://github.com/Digiex/Silverdash360/issues), eller kommentera ett som redan finns, så att vi kan komma överens om hur det ska fungera innan du lägger tid på det. Ärenden märkta [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) och [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) är ett bra ställe att börja.

## Göra en ändring { #making-a-change }

1. Forka kodförrådet och skapa en gren från `master`.
2. Konfigurera bygget: kör `.\tools\Configure.ps1`, som hittar eller klonar [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK:n och konfigurerar den, och gör en runtime själv (se [Utveckling](development.md#building) och [Runtime](development.md#the-runtime)).
3. Gör ändringen, i samma stil som koden runt omkring.
4. Prova den på en konsol som kör homebrew, eller i [xenia-edge](development.md#running-in-xenia-edge): ett Debug-bygge, `tools\deploy.py` för att lägga det på konsolen, och testerna i `tests` (se [Felsökningsserver och tester](development.md#debug-server-and-tests)).
5. Uppdatera dokumentationen i `docs` när du ändrar vad användarna ser eller gör.
6. Öppna en pull request mot `master`.

## Pull requests { #pull-requests }

- Håll var och en till en ändring, så att den är lätt att granska; en rättning och en orelaterad funktion är två pull requests.
- Beskriv vad den ändrar och varför, vilket ärende den åtgärdar (`Fixes #12`), och hur du testade den: på vilken konsol eller i xenia, och vilka testsviter som gick igenom.
- Skärmbilder hjälper för allt som syns på skärmen: `tools\screenshot.py` tar dem från ett Debug-bygge som körs (se [testernas README](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Commit-meddelanden säger vad ändringen gör, på en kort första rad, till exempel "Keep a theme pick for each profile".
- Den måste byggas med `tools\Build.ps1 -Release` utan nya varningar.

## Det här får inte vara med { #what-cant-go-in }

- **Runtime och donatorappens filer**: `default.xex`, `xcoreclr.dll`, ramverkets assemblyer och allt annat från Plex-appen eller Microsoft. De är inte Digiex att dela ut, så de hamnar aldrig i kodförrådet eller i en version på GitHub.
- **Kod eller filer från Xbox 360 SDK** eller från andras projekt vars licenser inte tillåter det.
- **Något som tagits från en konsols firmware**, till exempel dess dashboards filer: Silverdash360 läser dem på konsolen i stället.

## Licens { #license }

Silverdash360 är licensierad under [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) med ett tilläggsvillkor. Genom att öppna en pull request godkänner du att ditt bidrag licensieras under samma villkor.

## Frågor { #questions }

Fråga i [Silverdash360-tråden på Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), eller i ärendet du arbetar med.
