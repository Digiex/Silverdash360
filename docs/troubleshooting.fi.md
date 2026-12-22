# Vianmääritys { #troubleshooting }

## Se ei käynnisty tai palaa konsolin dashboardiin { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Tarkista, että kansiossa on kaikki tiedoston `Silverdash360-Xbox360-<version>.zip` tiedostot, kuten `default.xex`, `Silverdash360.dll`, `.ni.dll`-päätteiset tiedostot sekä kansiot `Fonts` ja `ssl`. Puuttuva tiedosto korjaantuu, kun kopioit zipin koko sisällön uudelleen kansion päälle. Katso [Asentaminen](install.md).
- Konsolin on ajettava homebrew'ta.
- Jos se käynnistyi ennen kuin lisäsit liitännäisen tai vaihdoit dashboardin tyyliä, katso seuraava kohta. Jos kuvaa ei vain näy, katso [Ei kuvaa](#no-picture-after-changing-the-display-mode).
- `default.log` `default.xex`:n vieressä kertoo, kuinka pitkälle se pääsi: katso [Lokit](#logs).

## Se lakkasi käynnistymästä liitännäisen tai dashboardin tyylin jälkeen { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Laita `default.xex`:n viereen tyhjä tiedosto, jolla on jokin näistä nimistä, FTP:n kautta tai PC:llä, ja käynnistä se uudelleen:

| Tiedosto | |
|---|---|
| `plugins-off` | Käynnistyy ilman liitännäisiä |
| `shell-hub` | Käynnistyy Silverdash360:n omaan hubiin riippumatta siitä, mitä **Dashboardin tyyli** sanoo |

Poista sitten liitännäinen käytöstä tai valitse toinen tyyli asetuksissa, tai poista liitännäinen kaupassa, ja poista tiedosto. Jokainen käynnistys tapahtuu ilman niitä, kunnes tiedosto on poistettu.

Nimissä ei ole päätettä: Windows saattaa lisätä uuteen tiedostoon päätteen `.txt`, joten ota Resurssienhallinnassa käyttöön **Tiedostotunnisteet**, jotta näet sen.

## Se käynnistyy kahdesti liitännäisen lisäämisen jälkeen { #it-starts-twice-after-adding-a-plugin }

Uudet ja päivitetyt liitännäiset ja dashboardin tyylit käännetään konsolille, kun niitä käytetään ensimmäisen kerran. Silverdash360 kertoo, mitä se kääntää, kääntää ne kaikki ja käynnistyy uudelleen itsestään. Pidä konsoli päällä siihen asti. Näin käy kerran liitännäisen jokaista versiota kohden ja kerran kaikille, kun itse Silverdash360 on päivitetty.

Kutakin yritetään enintään kahdesti. Jos liitännäistä ei voi kääntää, se toimii silti, mutta hitaammin.

## Ei kuvaa näyttötilan vaihtamisen jälkeen { #no-picture-after-changing-the-display-mode }

Uusi tarkkuus palaa vanhaan 10 sekunnin kuluttua, ellet vahvista näkeväsi kuvan, joten odota ensin.

Säilyttämääsi tilaa käytetään joka kerta, kun Silverdash360 käynnistyy, myös kun konsoli on siirretty toiseen televisioon. Jos televisio ei pysty näyttämään sitä, kuva katoaa Silverdash360:n käynnistyessä ja palaa muissa sovelluksissa. Poista `display-mode.txt` sen `Data`-kansiosta, niin konsolin oma asetus palaa käyttöön. Kun [virheenkorjauspalvelin](settings.md#debug-server) on päällä, `display.clear` tekee saman PC:ltä.

## Peli tai sovellus puuttuu { #a-game-or-app-is-missing }

- Hyllyt näyttävät vain asennetut nimikkeet. BACK hyllyllä, **Näytä**, **Kaikki** näyttää myös loput.
- **Päivitä kirjasto** asetuksissa lukee jokaisen paketin uudelleen.
- Homebrew'ta etsitään `Hdd1`:n ja `Usb0`–`Usb2`:n `Apps`- ja `Games`-kansioista, kukin omassa kansiossaan, jossa on `default.xex`. Sovelluksen kansio kansiossa `Apps` ilman sitä tarvitsee kansion mukaan nimetyn `.xex`:n (`Aurora\Aurora.xex`) tai vain yhden `.xex`:n.

## Lisäosa, tallennus tai ladattu video puuttuu { #an-add-on-save-or-downloaded-video-is-missing }

Käynnistyessään se etsii vain uusia pelejä, sovelluksia ja teemoja. Nimikkeen lisäosat, päivitykset ja tallennukset luetaan uudelleen, kun avaat sen sivun; **Päivitä kirjasto** asetuksissa lukee kaiken, myös ladatut videot.

## Kuvat, kauppa tai päivitykset eivät lataudu { #art-the-store-or-updates-dont-load }

- Tarkista konsolin päivämäärä ja kellonaika. Suojatut yhteydet torjutaan, kun kello on vuosia väärässä, mitä tapahtuu, kun konsoli on ollut ilman virtaa. **Aseta kello internetistä** asetuksissa, oletuksena päällä, asettaa sen, kun se on vanhempi kuin Silverdash360-versiosi; sitä myöhempää väärää aikaa ei huomata, joten aseta kello silloin konsolin asetuksissa.
- Konsolin on oltava yhteydessä internetiin. Xbox LIVEä se ei tarvitse, ja Xbox LIVE voi pysyä estettynä.

## Kansikuva tai teema puuttuu { #the-box-art-or-the-theme-is-missing }

- Kansikuva tulee x360db:stä tai muuten Xbox Marketplacesta, kun nimike näytetään ensimmäisen kerran, joten konsoli tarvitsee internetin kerran. Nimike, jota kummassakaan ei ole, saa lajinsa kannen.
- Käytössä oleva teema säilytetään, joten se näkyy heti käynnistyessä. Ensimmäisellä kerralla tai toisen valitsemisen jälkeen se näkyy, kun sen paketti on löytynyt.
- Jokaisella profiililla on oma teemansa, ja niin on myös silloin, kun kukaan ei ole kirjautunut: katso [Teemat](settings.md#themes).

## Video ei toistu { #a-video-doesnt-play }

- **Video on kopiosuojattu**: jotkin Xbox LIVEstä ostetut videot on salattu, ja vain konsolin oma dashboard voi toistaa ne.
- Katso muodot sivulta [Media](media.md#formats). Himmennettynä näkyvä tiedosto on muodossa, jota Silverdash360 ei voi toistaa, esimerkiksi RealMedia.
- Konsoli purkaa videon ilman grafiikkapiirinsä apua, joten suuren bittinopeuden 1080p-tiedostot voivat nykiä. Tiedoston 720p-versio toistuu sujuvammin.

## Mediapalvelinta ei näy { #a-media-server-isnt-listed }

Katso [Mediapalvelimet](media.md#media-servers).

## Aloittaminen alusta { #starting-afresh }

Silverdash360 säilyttää asetuksensa, lukemansa kirjaston, kansikuvat ja lokinsa `Data`-kansiossa `default.xex`:nsä vieressä. Poista kansio tai sen tiedosto, niin se käynnistyy ilman sitä:

| Kansiossa `Data` | |
|---|---|
| `settings.txt` | Hyllyjen asetukset ja muut asetukset |
| `library.bin` | Konsolin pelit, sovellukset ja muut paketit, jotka se luki, samat jokaiselle profiilille, jotta se käynnistyy nopeasti |
| `Profiles` | Jokaisen profiilin omat paketit, kuten sen tallennukset ja teemat, tiedosto profiilia kohden |
| `recent.txt` | Mitä olet viime aikoina pelannut Silverdash360:sta |
| `Plugins` | Mitä kukin liitännäinen säilyttää, kansio liitännäistä kohden |
| `store-index.json` | Kaupan sovellusluettelo sellaisena kuin se viimeksi ladattiin |
| `display-mode.txt` | Säilyttämäsi näyttötila, jota konsolin omat asetukset eivät voi tallentaa |
| `ThemeChoice` | Jokaisen profiilin valitsema teema ja se, joka on valittu, kun kukaan ei ole kirjautunut |
| `CurrentTheme` | Kunkin profiilin käytössä oleva teema, jotta se näkyy heti |
| `CustomTheme` | Teemaeditorissa tehdyt teemat, jokaisen profiilin ja kenenkään kirjautumattoman |
| `SavedThemes` | **Tallenna nimellä...** -toiminnolla tallennetut teemat kaikille |
| `Art` | Sen lataamat kansikuvat ja kauppatiedot |
| `Screenshots` | Virheenkorjauspalvelimen kautta otetut kuvakaappaukset |
| `Logs` | Mitä se teki: katso [Lokit](#logs) |

## Lokit { #logs }

- `Data\Logs\silverdash.log` kertoo, mitä Silverdash360 teki tällä ajokerralla, ja `silverdash.log.last` edellisellä. Ne kirjoitetaan sitä mukaa, joten kaatumisen jälkeen ne ovat ehjiä siihen kohtaan asti.
- `default.log` `default.xex`:n vieressä sisältää samat rivit ja runtimen omat rivit jo ajalta ennen kuin itse Silverdash360 on käynnissä. Katso sitä, kun se ei käynnisty. Edellisen ajokerran loki on `default.log.last`.
- Kun Silverdash360 sulkeutuu itsestään virheen vuoksi, konsoli näyttää viestin, jossa kerrotaan, mikä meni vikaan, poistumiskoodi ja mistä lokista katsoa: heti tai kun Silverdash360 seuraavan kerran käynnistetään. Valokuva siitä auttaa ongelmailmoituksessa. Jotkin kaatumiset eivät jätä viestiä, vain lokin.

## Mitä kansiossa on { #whats-in-the-folder }

Kansiossa on Silverdash360 ja kaikki, minkä päällä se toimii. Zipin tiedostojen lisäksi siinä voi olla:

| Kansiossa | | Voiko poistaa |
|---|---|---|
| `Data` | Asetuksesi, kirjastosi ja kuvat: katso [Aloittaminen alusta](#starting-afresh) | Kyllä, mutta se aloittaa alusta |
| `bak` | Viimeisintä päivitystä edeltänyt versio: katso [Palaaminen](#going-back-to-the-version-before) | Kyllä |
| `last-exit.txt` | Miksi edellinen ajokerta päättyi itsestään, seuraavan käynnistyksen viestiä varten; käynnistys poistaa sen | Kyllä |
| `default.log.last` | Edellisen ajokerran `default.log` | Kyllä |
| `_release` | Purettavana oleva päivitys | Kyllä, kun päivitys ei ole käynnissä. Jokainen käynnistys poistaa sen |
| `_update` | Kehittäjien työkalujen lähettämä koontiversio | Kyllä |
| `aot` | Tälle konsolille käännetyt liitännäiset | Kyllä. Ne käännetään uudelleen, kun niitä seuraavan kerran käytetään |
| `Plugins`, `Shells` | Liitännäiset ja dashboardin tyylit | Vain, jos haluat poistaa ne. Kauppa poistaa itse asentamansa |

Säilytä loput: `.dll`-tiedostot, myös `.ni.dll`-tiedostot, `Assets`, `Fonts`, `ssl` (varmenteet, joilla suojatut yhteydet tarkistetaan) sekä `files.txt` ja `ni.txt`, luettelot, joiden mukaan päivitys toimii.

## Palaaminen edelliseen versioon { #going-back-to-the-version-before }

Päivitys siirtää korvaamansa version `bak`-kansioon `default.xex`:n viereen. Voit palata siihen FTP:n kautta PC:ltä tai konsolin tiedostonhallinnalla, kun Silverdash360 ei ole käynnissä:

1. Poista `Silverdash360`-kansiosta `default.xex` ja jokainen sen vieressä oleva `.dll`-tiedosto.
2. Kopioi kaikki `bak`-kansiosta `Silverdash360`-kansioon ja korvaa siellä olevat tiedostot.
3. Käynnistä `default.xex`.

Asetuksesi `Data`-kansiossa säilyvät. `bak` säilyttää vain edellisen version, seuraavaan päivitykseen asti. Kun päivität kopioimalla tiedostot PC:ltä, sinne siirtyvät vain tarpeettomiksi jääneet kirjastot, joten kopioi kansio ensin talteen konsolilta, jos saatat haluta palata.

### Versioon 0.5.0, Silverlight-versioon { #going-back-to-050 }

Kun olet siirtynyt versiosta 0.5.0 tai vanhemmasta, `bak` sisältää kokonaisena version 0.5.2, viimeisen Silverlight-version: yllä olevat vaiheet käynnistävät sen taas. Se tarjoaa uutta versiota päivitysnäytöllään, jossa **Ohita tämä versio** estää sitä kysymästä. Se katoaa `bak`-kansiosta uuden version oman ensimmäisen päivityksen myötä. Kopioi sen jälkeen vanha peruspaketti ja `Silverdash360-0.5.0.zip` [julkaisuista](https://github.com/Digiex/Silverdash360/releases) omaan kansioonsa, ei uuden version päälle.

## Xeniassa { #in-xenia }

Silverdash360:een voi tutustua xenia-emulaattorissa, mutta kaikki ei toimi siinä: kukaan ei ole kirjautunut, kaupalla ei ole asemaa, jolle asentaa, konsolin näppäimistö ei avaudu, ja Näyttö-sivu kohdassa **Järjestelmäasetukset** voi päättää ajokerran.

## Eikö mikään auttanut? { #still-stuck }

Kun mikään tästä ei auta, [ilmoita ongelmasta](issues.md#reporting-a-problem) GitHubissa; `Logs\silverdash.log.last` epäonnistuneelta ajokerralta auttaa.
