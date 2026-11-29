# Silverdash360

Silverdash360 är en dashboard för Xbox 360: den listar spelen och apparna på din konsol, med deras omslagsbilder, och startar dem. Den spelar också upp din musik, dina videor och bilder, från konsolens enheter och från mediaservrar i ditt nätverk, och delar konsolens enheter via FTP. Den är skriven i C# på konsolens egen Silverlight-plattform med [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Start](images/home.webp) | ![Spel som omslag](images/games-covers.webp) |
| Start: senast spelat och apparna | En hylla med omslag, med en rubrik för varje bokstav |
| ![Spel som lista](images/games-list.webp) | ![Titelinformation](images/title-details.webp) |
| Samma hylla som lista | En titels information och achievements |
| ![Media](images/media.webp) | ![Profil](images/profile.webp) |
| Enheterna, mediaservrarna och nedladdade videor | Din profil och titlarna du har spelat |
| ![Sök](images/search.webp) | ![Inställningar](images/settings.webp) |
| Sök medan du skriver | Inställningar |
| ![Tema](images/theme.webp) | ![Temaredigerare](images/theme-editor.webp) |
| Teman | Temaredigeraren |

## Vad den gör

- **Spel och appar**: allt som är installerat på hårddisken och USB-enheter, Games on Demand, Arcade, Indie och demos, spel till original-Xbox och homebrew i mapparna `Apps` och `Games`, med omslagsbilder och butiksinformation från Xbox Marketplace. [Spel och appar](games-and-apps.md)
- **Fortsätt spela**: titlarna du spelade senast, och skivan i enheten, på startsidan.
- **Media**: musik, videor och bilder från enheterna, dataskivor och DLNA-mediaservrar som Plex, och videorna du laddade ned från Xbox LIVE. [Media](media.md)
- **Din profil**: gamertag, gamerscore och achievements. Varje profil har sina egna sparade spel, sitt eget tema och sina spelade titlar, och Silverdash360 följer med när du loggar in och ut från guiden. Den fungerar också när ingen är inloggad. [Hitta runt](getting-around.md#me)
- **Teman**: konsoldashboardens teman med sina bakgrundsbilder, dess inbyggda Spectrum, Day och Night, den första dashboardens Blades-färger och en temaredigerare där du blandar dina egna, varje profil med sitt eget. [Inställningar](settings.md#themes)
- **FTP-server, filbläddrare och lagring**: konsolens enheter över nätverket, alla filer på dem och vad som tar upp platsen. [Inställningar](settings.md)
- **Uppdateringar**: den säger till när det finns en ny version och installerar den. [Uppdatering](updating.md)
- **Välkomstskärm**: de grundläggande inställningarna vid första starten, och de nya efter en uppdatering. [Inställningar](settings.md#welcome-screen)

## Komma igång

1. [Installera den](install.md): den behöver en Xbox 360 som kör homebrew, baspaketet från Digiex och den senaste uppdateringen från GitHub.
2. Hitta runt: [Hitta runt](getting-around.md) visar kontrollerna.
3. Om något inte stämmer, se [Felsökning](troubleshooting.md), och [rapportera det](issues.md) på GitHub om det inte finns där. Idéer till funktioner hör också hemma där.

Silverdash360 är gjord av [Digiex](https://digiex.net). Källkoden finns på [GitHub](https://github.com/Digiex/Silverdash360); se [Utveckling](development.md) om du vill bygga den själv. Bidrag och pull requests är välkomna: se [Bidra](contributing.md).
