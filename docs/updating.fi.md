# Päivittäminen { #updating }

Silverdash360 etsii uutta versiota GitHubista muutama sekunti käynnistymisensä jälkeen, kun olet jättänyt ohjaimen hetkeksi rauhaan. Konsolin on oltava yhteydessä internetiin; Xbox LIVEä se ei tarvitse.

Kun uusi versio on saatavilla, se näyttää, mitä siinä on uutta, ja kysyy:

| Valinta | |
|---|---|
| **Päivitä nyt** | Lataa uuden version, asentaa sen ja käynnistää sen. |
| **Myöhemmin** (tai B) | Kysyy uudelleen, kun Silverdash360 käynnistyy seuraavan kerran. |
| **Ohita tämä versio** | Ei kysy tästä versiosta enää. Uudempaa tarjotaan tavalliseen tapaan. |

**Etsi päivityksiä** asetuksissa etsii milloin tahansa ja tarjoaa myös ohittamasi version.

## Miten päivitys asentuu { #how-an-update-installs }

Silverdash360 lataa julkaisun tiedoston `Silverdash360-Xbox360-<version>.zip` ja tarkistaa sen GitHubin julkaisua vasten ennen kuin mitään muutetaan: sen koon ja SHA-256:n on täsmättävä. Sitten se sijoittaa jokaisen uuden tiedoston korvattavan tiedoston viereen, vaihtaa ne keskenään ja käynnistyy uudelleen. Zipissä on koko Silverdash360, myös sen käyttämä runtime ja sen käännetty koodi, joten kaikki osat vaihtuvat yhdessä. Jos jokin vaihe epäonnistuu, vanhat tiedostot palautetaan ja se jatkaa kuten ennenkin. Asetuksesi ja kirjastosi `Data`-kansiossa pysyvät ennallaan.

Korvatut tiedostot ja kirjastot, joita uusi versio ei enää käytä, siirtyvät `bak`-kansioon `default.xex`:n viereen. Siinä on edellinen versiosi seuraavaan päivitykseen asti, joten voit [palata siihen](troubleshooting.md#going-back-to-the-version-before). Voit poistaa kansion.

## Versiosta 0.5.0 tai vanhemmasta { #from-050-or-older }

Versiot 0.5.0:aan asti toimivat Silverlightilla. Niiden päivitystoiminto ei osaa asentaa uutta versiota suoraan, joten päivitys tehdään kahdessa vaiheessa, jotka molemmat sujuvat itsestään:

1. Vanha versio tarjoaa päivitystä tavalliseen tapaan. **Päivitä nyt** asentaa julkaisusta tiedoston `AutoUpdate.zip`, viimeisen Silverlight-version (0.5.1), jonka ainoa tehtävä on siirtyä eteenpäin, ja käynnistää sen.
2. Muutama sekunti hubin ilmestymisen jälkeen 0.5.1 lataa tiedoston `Silverdash360-Xbox360-<version>.zip`, asentaa sen kysymättä ja käynnistää uuden version. Se vie minuutin tai kaksi, USB-asemalta kauemmin.

Jos siirryit versioon 0.5.1 ennen uuden version ilmestymistä, se tarjoaa sitä kuten mitä tahansa päivitystä, yllä olevin valinnoin.

Jätä konsoli rauhaan, kunnes uusi versio käynnistyy. Jos jokin menee vikaan, esimerkiksi verkkoyhteys katkeaa, 0.5.1 kertoo siitä ja jatkaa toimintaansa. Seuraavalla käynnistyskerralla se näyttää päivitysnäytön, ja siellä **Päivitä nyt** yrittää uudelleen. Jos Silverdash360 sulkeutuu siirtymisen aikana eikä käynnisty uudelleen, käynnistä se itse: se jatkaa siitä, mihin jäi.

Jos näyttö pysyy mustana tai jumissa yli kaksi minuuttia, kun versio käynnistää seuraavan, sammuta konsoli ja käynnistä se uudelleen; siirtyminen jatkuu itsestään. Näin on käynyt konsoleissa, jotka käynnistävät Silverdash360:n DashLaunchilla ja lataavat stealth-liitännäisen (Proto).

Asetuksesi, kirjastosi ja teemasi siirtyvät mukana. Vanha versio runtimeineen on `bak`-kansiossa. Tervetulonäyttö näkyy vielä kerran, ja siinä ovat uudet asetukset.

## Päivittäminen käsin { #updating-by-hand }

Jos konsoli ei ole internetissä, lataa päivitys PC:llä ja kopioi tiedostot konsolille:

1. Lataa `Silverdash360-Xbox360-<version>.zip` [uusimmasta julkaisusta](https://github.com/Digiex/Silverdash360/releases/latest) GitHubista.
2. Pura se ja kopioi sen tiedostot konsolin `Silverdash360`-kansioon siellä olevien tiedostojen päälle.

Asetuksesi ja kirjastosi sen `Data`-kansiossa pysyvät ennallaan. Tämä toimii mistä tahansa vanhemmasta versiosta, myös Silverlight-versioista.

Myös vanhan peruspaketin `install_updates.cmd` ja `install_updates.command` toimivat yhä: ne käyttävät julkaisun tiedostoa `Silverdash360-<version>.zip`, jossa on samat tiedostot.

## Mikä versio sinulla on { #which-version-you-have }

**Versio** asetuksissa näyttää sen, esimerkiksi `1.0.0, koontiversio 120 (commit 7e1b3a3)`.
