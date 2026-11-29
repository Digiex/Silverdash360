# Silverdash360

Silverdash360 is een dashboard voor de Xbox 360: het toont de games en apps op je console, met hun hoesjes, en start ze. Het speelt ook je muziek, video's en afbeeldingen af, van de stations van de console en van mediaservers in je netwerk, en deelt de stations van de console via FTP. Het is geschreven in C# op het eigen Silverlight-platform van de console, met [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Home](images/home.webp) | ![Games als hoesjes](images/games-covers.webp) |
| Home: onlangs gespeeld en de apps | Een plank vol hoesjes, met een kop voor elke letter |
| ![Games als lijst](images/games-list.webp) | ![Titeldetails](images/title-details.webp) |
| Dezelfde plank als lijst | De details en prestaties van een titel |
| ![Media](images/media.webp) | ![Profiel](images/profile.webp) |
| De stations, mediaservers en gedownloade video's | Je profiel en de titels die je hebt gespeeld |
| ![Zoeken](images/search.webp) | ![Instellingen](images/settings.webp) |
| Zoeken terwijl je typt | Instellingen |
| ![Thema](images/theme.webp) | ![Thema-editor](images/theme-editor.webp) |
| Thema's | De thema-editor |

## Wat het doet

- **Games en apps**: alles wat op de harde schijf en USB-stations is geïnstalleerd, Games on Demand, Arcade, Indie en demo's, games van de eerste Xbox, en homebrew in de mappen `Apps` en `Games`, met hoesjes en winkelgegevens uit de Xbox Marketplace. [Games en apps](games-and-apps.md)
- **Verder spelen**: de titels die je het laatst hebt gespeeld, en de disc in het station, op de homepagina.
- **Media**: muziek, video's en afbeeldingen van de stations, datadiscs en DLNA-mediaservers zoals Plex, en de video's die je van Xbox LIVE hebt gedownload. [Media](media.md)
- **Je profiel**: gamertag, gamerscore en prestaties. Elk profiel heeft zijn eigen opgeslagen games, thema en gespeelde titels, en Silverdash360 volgt het wanneer je je via de Guide aan- en afmeldt. Het werkt ook als er niemand is aangemeld. [Rondkijken](getting-around.md#me)
- **Thema's**: de thema's van het consoledashboard met hun achtergronden, de ingebouwde thema's Spectrum, Day en Night, de Blades-kleuren van het eerste dashboard, en een thema-editor om je eigen thema samen te stellen, elk profiel met zijn eigen. [Instellingen](settings.md#themes)
- **FTP-server, bestandsbrowser en opslag**: de stations van de console via het netwerk, elk bestand erop, en wat de ruimte inneemt. [Instellingen](settings.md)
- **Updates**: het laat weten wanneer er een nieuwe versie is en installeert die. [Bijwerken](updating.md)
- **Welkomstscherm**: de basisinstellingen bij de eerste start, en de nieuwe na een update. [Instellingen](settings.md#welcome-screen)

## Aan de slag

1. [Installeer het](install.md): je hebt een Xbox 360 nodig die homebrew draait, het basispakket van Digiex en de nieuwste update van GitHub.
2. Wegwijs worden: [Rondkijken](getting-around.md) legt de bediening uit.
3. Als er iets niet klopt, kijk dan bij [Problemen oplossen](troubleshooting.md), en [meld het](issues.md) op GitHub als het daar niet staat. Ideeën voor functies horen daar ook.

Silverdash360 is gemaakt door [Digiex](https://digiex.net). De broncode staat op [GitHub](https://github.com/Digiex/Silverdash360); zie [Ontwikkeling](development.md) om het zelf te bouwen. Bijdragen en pull requests zijn welkom: zie [Bijdragen](contributing.md).
