# Päivittäminen

Silverdash360 etsii uutta versiota GitHubista muutama sekunti käynnistymisensä jälkeen, kun olet jättänyt ohjaimen hetkeksi rauhaan. Konsolin on oltava yhteydessä internetiin; Xbox LIVEä se ei tarvitse.

Kun uusi versio on saatavilla, se näyttää, mitä siinä on uutta, ja kysyy:

| Valinta | |
|---|---|
| **Päivitä nyt** | Lataa uuden version, asentaa sen ja käynnistää sen. Se vie muutaman sekunnin. |
| **Myöhemmin** (tai B) | Kysyy uudelleen, kun Silverdash360 käynnistyy seuraavan kerran. |
| **Ohita tämä versio** | Ei kysy tästä versiosta enää. Uudempaa tarjotaan tavalliseen tapaan. |

**Etsi päivityksiä** asetuksissa etsii milloin tahansa ja tarjoaa myös ohittamasi version.

## Miten päivitys asentuu

Päivitys tarkistetaan GitHubin julkaisua vasten ennen kuin mitään muutetaan: sen koon ja SHA-256:n on täsmättävä. Sitten Silverdash360 sijoittaa jokaisen uuden tiedoston korvattavan tiedoston viereen, vaihtaa ne keskenään ja käynnistyy uudelleen. Julkaisun native image, `Silverdash360.ni.dll` (Silverdash360:n koodi käännettynä [XboxNGenillä](https://github.com/Digiex/Silverlight360-XboxNGen), joka toimii paljon nopeammin), asennetaan vain, kun konsolissa on se runtime, jolle se käännettiin, eli peruspaketin; muuten Silverdash360 jättää sen pois ja toimii ilman sitä, hitaammin. Jos jokin vaihe epäonnistuu, vanhat tiedostot palautetaan ja se jatkaa kuten ennenkin. Asetuksesi ja kirjastosi `Data`-kansiossa pysyvät ennallaan.

## Päivittäminen käsin

Jos konsoli ei ole internetissä tai haluat pitää PC:llä olevan Silverdash360-kopion ajan tasalla, päivitä peruspaketti PC:llä ja kopioi se konsolille. Kaikilla julkaisuilla ei ole uutta peruspakettia, joten juuri ladattukin peruspaketti pitää päivittää.

Automaattisesti peruspaketin skripteillä: sen `Silverdash360`-kansion vieressä ovat `install_updates.cmd` ja `install_updates.command`, jotka lataavat uusimman julkaisun GitHubista, tarkistavat sen ja kopioivat sen tiedostot kansioon.

- **Windows 10 tai uudempi**: kaksoisnapsauta `install_updates.cmd`.
- **macOS 12 tai uudempi**: kaksoisnapsauta `install_updates.command`. Jos macOS sanoo, ettei se voi tarkistaa sitä haittaohjelmien varalta, napsauta sitä hiiren oikealla painikkeella, valitse **Avaa** ja sitten uudelleen **Avaa**; tai suorita `bash install_updates.command` Päätteessä.

Tai käsin:

1. Lataa [uusimman julkaisun](https://github.com/Digiex/Silverdash360/releases/latest) zip GitHubista, esimerkiksi `Silverdash360-0.5.0.zip`.
2. Pura kaikki sen sisältö `Silverdash360`-kansioon ja korvaa siellä olevat tiedostot. `LICENSE.md`, `INSTALL.txt` ja `NativeImage.txt` voi jättää pois.

Kopioi sitten `Silverdash360`-kansio konsolille vanhan päälle ja korvaa sen tiedostot. Asetuksesi ja kirjastosi sen `Data`-kansiossa pysyvät ennallaan. Runtimen tiedostot ovat samat jokaisessa peruspaketissa, joten näin päivitetty vanhempi peruspaketti on yhtä hyvä kuin uusi.

Jos asensit Silverdash360:n itse tekemäsi runtimen päälle peruspaketin sijaan, eikä se ole sama kuin `NativeImage.txt`:n mainitsema, jätä `Silverdash360.ni.dll` pois: Silverdash360 ei käynnisty sen kanssa toisen runtimen päällä. Skriptit jättävät sen pois puolestasi.

Versio 0.1.0 ei etsi päivityksiä, joten päivitys siitä versioon 0.1.1 tai uudempaan tehdään kerran käsin.

## Mikä versio sinulla on

**Versio** asetuksissa näyttää sen, esimerkiksi `0.1.1, koontiversio 50 (commit 80c3ccc)`.
