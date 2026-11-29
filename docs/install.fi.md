# Asentaminen

Silverdash360 koostuu kahdesta osasta: peruspaketista, jossa on kaikki sen ajamiseen tarvittava, [Digiexin Silverdash360-ketjusta](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), ja uusimman päivityksen tiedostoista [GitHubista](https://github.com/Digiex/Silverdash360/releases/latest), jotka kopioidaan sen päälle.

## Mitä tarvitset

- **Xbox 360:n, joka ajaa homebrew'ta** (RGH tai JTAG). Silverdash360:tä ei ole allekirjoitettu tavalliselle konsolille, joten se ei käynnisty sellaisessa.
- **Tavan kopioida tiedostoja konsolille**, esimerkiksi FTP-asiakasohjelman tai USB-aseman.

## 1. Lataa peruspaketti

Lataa peruspaketti, esimerkiksi `Silverdash360-0.1.2-console.zip`, [Digiexin Silverdash360-ketjun](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) ensimmäisestä viestistä ja pura se. Siinä on `Silverdash360`-kansio, jossa on kaikki, mitä Silverdash360 tarvitsee.

## 2. Lisää uusin päivitys

Peruspakettia ei päivitetä jokaisen version myötä, joten lisää siihen uusimman version tiedostot. Sen `Silverdash360`-kansion vieressä on kaksi skriptiä, jotka tekevät sen: ne lataavat uusimman julkaisun GitHubista, tarkistavat sen ja kopioivat sen tiedostot kansioon:

- **Windows 10 tai uudempi**: kaksoisnapsauta `install_updates.cmd`.
- **macOS 12 tai uudempi**: kaksoisnapsauta `install_updates.command`. Jos macOS sanoo, ettei se voi tarkistaa sitä haittaohjelmien varalta, napsauta sitä hiiren oikealla painikkeella, valitse **Avaa** ja sitten uudelleen **Avaa**; tai suorita `bash install_updates.command` Päätteessä.

Ne jättävät native imaget pois, kuten konsolin oma päivitys tekee, kun paketin runtime ei ole se, jolle ne on tehty. Suorita jompikumpi uudelleen aina, kun uudempi julkaisu ilmestyy, ennen kuin kopioit kansion konsolille.

Tai käsin:

1. Lataa [uusimman julkaisun](https://github.com/Digiex/Silverdash360/releases/latest) zip GitHubista, esimerkiksi `Silverdash360-0.1.2.zip`.
2. Pura kaikki sen sisältö peruspaketin `Silverdash360`-kansioon ja korvaa siellä olevat tiedostot. `LICENSE.md`, `INSTALL.txt` ja `NativeImage.txt` voi jättää pois.

Jos uusimmalla julkaisulla on sama versio kuin peruspaketilla, lisättävää ei ole.

## 3. Kopioi se konsolille

Kopioi `Silverdash360`-kansio konsolin kiintolevylle, esimerkiksi kohteeseen `Hdd1:\Apps\Silverdash360`, FTP:n kautta tai USB-asemalta.

## 4. Käynnistä se

Käynnistä kansion `default.xex` tiedostonhallinnallasi tai launcherillasi. Ensimmäisellä käynnistyskerralla saat vastaasi muutaman perusasetuksen, kuten FTP-palvelimen käynnistämisen Silverdash360:n kanssa (katso [Tervetulonäyttö](settings.md#welcome-screen)), ja se lukee konsolin jokaisen paketin, mikä vie suurella kokoelmalla minuutin tai kaksi; pelit ja sovellukset tulevat näkyviin sitä mukaa, ja myöhemmät käynnistykset ovat nopeita.

Silverdash360 säilyttää asetuksensa, lukemansa kirjaston ja lataamansa kansikuvat `Data`-kansiossa `default.xex`:n vieressä. Kun poistat `Data`-kansion, se aloittaa alusta.

## Seuraavaksi

- Uudet versiot asentuvat itsestään, kun annat luvan: katso [Päivittäminen](updating.md).
- Liikkumisesta kerrotaan sivulla [Liikkuminen](getting-around.md).
- Jos haluat koota Silverdash360:n itse tai tehdä peruspaketin sovelluksesta, jonka päällä se toimii, katso [Kehitys](development.md).
