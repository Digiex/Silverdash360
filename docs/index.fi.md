# Silverdash360 { #silverdash360 }

Silverdash360 on Xbox 360:n dashboard: se näyttää konsolisi pelit ja sovellukset kansikuvineen ja käynnistää ne. Se toistaa myös musiikkisi, videosi ja kuvasi konsolin asemilta ja verkkosi mediapalvelimilta, ja jakaa konsolin asemat FTP:n kautta. Se on kirjoitettu C#:lla .NET 10:lle ja Avalonialle käyttäen [Xbox360ADK](https://github.com/Digiex/Xbox360ADK):ta.

| | |
|---|---|
| ![Koti](images/home.webp) | ![Pelit kansikuvina](images/games-covers.webp) |
| Koti: viimeksi pelatut ja sovellukset | Kansikuvahylly, jossa jokaisella kirjaimella on oma otsikkonsa |
| ![Pelit luettelona](images/games-list.webp) | ![Nimikkeen tiedot](images/title-details.webp) |
| Sama hylly luettelona | Nimikkeen tiedot ja saavutukset |
| ![Media](images/media.webp) | ![Profiili](images/profile.webp) |
| Asemat, mediapalvelimet ja ladatut videot | Profiilisi ja pelaamasi nimikkeet |
| ![Haku](images/search.webp) | ![Asetukset](images/settings.webp) |
| Haku kirjoittaessasi | Asetukset |
| ![Teema](images/theme.webp) | ![Teemaeditori](images/theme-editor.webp) |
| Teemat | Teemaeditori |

## Mitä se tekee { #what-it-does }

- **Pelit ja sovellukset**: kaikki kiintolevylle ja USB-asemille asennettu, Games on Demand, Arcade, Indie ja demot, alkuperäisen Xboxin pelit sekä homebrew `Apps`- ja `Games`-kansioissa, kansikuvineen ja Xbox Marketplacen kauppatietoineen. [Pelit ja sovellukset](games-and-apps.md)
- **Jatka pelaamista**: viimeksi pelaamasi nimikkeet ja asemassa oleva levy kotisivulla.
- **Media**: musiikki, videot ja kuvat asemilta, datalevyiltä ja DLNA-mediapalvelimilta, kuten Plexistä, sekä Xbox LIVEstä lataamasi videot. [Media](media.md)
- **Profiilisi**: gamertag, gamerscore ja saavutukset. Jokaisella profiililla on omat tallennuksensa, oma teemansa ja omat pelatut nimikkeensä, ja Silverdash360 seuraa, kun kirjaudut sisään ja ulos oppaasta. Se toimii myös, kun kukaan ei ole kirjautunut. [Liikkuminen](getting-around.md#me)
- **Teemat**: konsolin dashboardin teemat taustakuvineen, sen sisäänrakennetut Spectrum, Day ja Night, ensimmäisen dashboardin Blades-värit sekä teemaeditori omien yhdistelemiseen, jokaisella profiililla omansa. [Asetukset](settings.md#themes)
- **FTP-palvelin, tiedostoselain ja tallennustila**: konsolin asemat verkon kautta, jokainen niiden tiedosto ja se, mikä vie tilaa. [Asetukset](settings.md)
- **Päivitykset**: se kertoo, kun uusi versio on saatavilla, ja asentaa sen. [Päivittäminen](updating.md)
- **Tervetulonäyttö**: perusasetukset ensimmäisellä käynnistyskerralla ja uudet asetukset päivityksen jälkeen. [Asetukset](settings.md#welcome-screen)

## Aloittaminen { #getting-started }

1. [Asenna se](install.md): tarvitset Xbox 360:n, joka ajaa homebrew'ta, ja yhden latauksen GitHubista.
2. Opettele liikkumaan: [Liikkuminen](getting-around.md) kertoo ohjaimen käytön.
3. Jos jokin ei toimi oikein, katso [Vianmääritys](troubleshooting.md), ja [ilmoita siitä](issues.md) GitHubissa, jos sitä ei löydy sieltä. Myös ominaisuusideat kuuluvat sinne.

Silverdash360:n on tehnyt [Digiex](https://digiex.net). Sen lähdekoodi on [GitHubissa](https://github.com/Digiex/Silverdash360); katso [Kehitys](development.md), jos haluat koota sen itse. Osallistuminen ja pull requestit ovat tervetulleita: katso [Osallistuminen](contributing.md).
