# Asentaminen { #installing }

Silverdash360 on yksi lataus [GitHubista](https://github.com/Digiex/Silverdash360/releases/latest): kansio, jossa on kaikki sen tarvitsema ja jonka kopioit konsolille.

## Mitä tarvitset { #what-you-need }

- **Xbox 360:n, joka ajaa homebrew'ta** (RGH tai JTAG). Silverdash360:tä ei ole allekirjoitettu tavalliselle konsolille, joten se ei käynnisty sellaisessa.
- **Tavan kopioida tiedostoja konsolille**, esimerkiksi FTP-asiakasohjelman tai USB-aseman.

## 1. Lataa se { #1-download-it }

Lataa [uusimmasta julkaisusta](https://github.com/Digiex/Silverdash360/releases/latest) **`Silverdash360-Xbox360-<version>.zip`**, esimerkiksi `Silverdash360-Xbox360-1.0.0.zip`, ja pura se uuteen kansioon, jonka nimi on `Silverdash360`.

!!! note "Mikä tiedosto?"
    Julkaisussa on useita zip-tiedostoja. Kun asennat konsolille ensimmäistä kertaa tai päivität käsin, tarvitset vain tiedoston `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` on konsoleille, joissa on vielä Silverdash360 0.5.0 tai vanhempi: niiden päivitystoiminto hakee sen itse ja siirtyy uuteen versioon (katso [Päivittäminen](updating.md#from-050-or-older)). Älä asenna sitä käsin.
    - `Silverdash360-<version>.zip` sisältää samat tiedostot vanhan peruspaketin `install_updates`-skriptejä varten. Et tarvitse sitä.
    - `Silverdash360-Windows-<version>.zip` on Silverdash360 PC:lle: katso [PC:llä](pc.md).

    Digiexin peruspakettia ei enää tarvita: zipissä on kaikki, myös sen lisenssi tiedostossa `LICENSE.md` ja sen sisältämien ohjelmistojen lisenssit tiedostossa `THIRD-PARTY-NOTICES.md` ja kansiossa `licenses`.

## 2. Kopioi se konsolille { #2-copy-it-to-the-console }

Kopioi `Silverdash360`-kansio konsolin kiintolevylle, esimerkiksi kohteeseen `Hdd1:\Apps\Silverdash360`, FTP:n kautta tai USB-asemalta.

## 3. Käynnistä se { #3-start-it }

Käynnistä kansion `default.xex` tiedostonhallinnallasi tai launcherillasi. Ensimmäisellä käynnistyskerralla saat vastaasi muutaman perusasetuksen, kuten FTP-palvelimen käynnistämisen Silverdash360:n kanssa (katso [Tervetulonäyttö](settings.md#welcome-screen)), ja se lukee konsolin jokaisen paketin, mikä vie suurella kokoelmalla minuutin tai kaksi; pelit ja sovellukset tulevat näkyviin sitä mukaa, ja myöhemmät käynnistykset ovat nopeita.

Silverdash360 säilyttää asetuksensa, lukemansa kirjaston ja lataamansa kansikuvat `Data`-kansiossa `default.xex`:n vieressä. Kun poistat `Data`-kansion, se aloittaa alusta.

## Seuraavaksi { #next }

- Uudet versiot asentuvat itsestään, kun annat luvan: katso [Päivittäminen](updating.md).
- Liikkumisesta kerrotaan sivulla [Liikkuminen](getting-around.md).
- Jos jokin ei toimi oikein, katso [Vianmääritys](troubleshooting.md).
- Jos haluat koota Silverdash360:n itse, katso [Kehitys](development.md).
