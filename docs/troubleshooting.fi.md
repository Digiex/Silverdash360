# Vianmääritys { #troubleshooting }

## Se ei käynnisty tai palaa konsolin dashboardiin { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Tarkista, että kansiossa on kaikki peruspaketin tiedostot (`default.xex`, `xcoreclr.dll`, `agcore.dll` ja muut) ja päivityksen tiedostot niiden päällä (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Katso [Asentaminen](install.md).
- Itse tekemäsi runtimen on oltava peräisin Plex v0.0.0.7:stä: katso [Runtime](development.md#the-runtime).
- Konsolin on ajettava homebrew'ta.

## Peli tai sovellus puuttuu { #a-game-or-app-is-missing }

- Hyllyt näyttävät vain asennetut nimikkeet. BACK hyllyllä, **Näytä**, **Kaikki** näyttää myös loput.
- **Päivitä kirjasto** asetuksissa lukee jokaisen paketin uudelleen.
- Homebrew'ta etsitään `Hdd1`:n ja `Usb0`–`Usb2`:n `Apps`- ja `Games`-kansioista, kukin omassa kansiossaan, jossa on `default.xex`. Sovelluksen kansio kansiossa `Apps` ilman sitä tarvitsee kansion mukaan nimetyn `.xex`:n (`Aurora\Aurora.xex`) tai vain yhden `.xex`:n.

## Lisäosa, tallennus tai ladattu video puuttuu { #an-add-on-save-or-downloaded-video-is-missing }

Käynnistyessään se etsii vain uusia pelejä, sovelluksia ja teemoja. Nimikkeen lisäosat, päivitykset ja tallennukset luetaan uudelleen, kun avaat sen sivun; **Päivitä kirjasto** asetuksissa lukee kaiken, myös ladatut videot.

## Kansikuva tai teema puuttuu { #the-box-art-or-the-theme-is-missing }

- Kansikuva tulee x360db:stä tai muuten Xbox Marketplacesta, kun nimike näytetään ensimmäisen kerran, joten konsoli tarvitsee internetin kerran. Nimike, jota kummassakaan ei ole, saa lajinsa kannen.
- Käytössä oleva teema säilytetään, joten se näkyy heti käynnistyessä. Ensimmäisellä kerralla tai toisen valitsemisen jälkeen se näkyy, kun sen paketti on löytynyt.
- Jokaisella profiililla on oma teemansa, ja niin on myös silloin, kun kukaan ei ole kirjautunut: katso [Teemat](settings.md#themes).

## Video ei toistu { #a-video-doesnt-play }

Katso konsolin toistamat muodot sivulta [Media](media.md#formats). MKV- ja AVI-tiedostot näytetään, mutta niitä ei voi toistaa.

## Mediapalvelinta ei näy { #a-media-server-isnt-listed }

Katso [Mediapalvelimet](media.md#media-servers).

## Aloittaminen alusta { #starting-afresh }

Silverdash360 säilyttää asetuksensa, lukemansa kirjaston, kansikuvat ja lokinsa `Data`-kansiossa `default.xex`:nsä vieressä. Poista kansio tai sen tiedosto, niin se käynnistyy ilman sitä:

| Kansiossa `Data` | |
|---|---|
| `settings.txt` | Hyllyjen asetukset ja muut asetukset |
| `library.bin` | Konsolin pelit, sovellukset ja muut paketit, jotka se luki, samat jokaiselle profiilille, jotta se käynnistyy nopeasti |
| `Profiles` | Jokaisen profiilin omat paketit, kuten sen tallennukset ja teemat, tiedosto profiilia kohden |
| `ThemeChoice` | Jokaisen profiilin valitsema teema ja se, joka on valittu, kun kukaan ei ole kirjautunut |
| `CurrentTheme` | Kunkin profiilin käytössä oleva teema, jotta se näkyy heti |
| `CustomTheme` | Teemaeditorissa tehdyt teemat, jokaisen profiilin ja kenenkään kirjautumattoman |
| `SavedThemes` | **Tallenna nimellä...** -toiminnolla tallennetut teemat kaikille |
| `Art` | Sen lataamat kansikuvat ja kauppatiedot |
| `Logs` | Mitä se teki: `silverdash.log` tältä ajokerralta, `silverdash.log.last` edelliseltä |

Kun mikään tästä ei auta, [ilmoita ongelmasta](issues.md#reporting-a-problem) GitHubissa; `Logs\silverdash.log.last` epäonnistuneelta ajokerralta auttaa.
