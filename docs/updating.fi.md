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

PC:llä peruspaketin `install_updates.cmd` (Windows) tai `install_updates.command` (macOS) kopioi uusimman julkaisun sen `Silverdash360`-kansioon konsolille kopioitavaksi: katso [Lisää uusin päivitys](install.md#2-lisaa-uusin-paivitys). Käsin lataat [uusimman julkaisun](https://github.com/Digiex/Silverdash360/releases/latest) zipin ja kopioit sen sisällön konsolilla olevan Silverdash360-kansion tiedostojen päälle korvaten ne. Runtimen tiedostot pysyvät ennallaan. Jos asensit Silverdash360:n itse tekemäsi runtimen päälle peruspaketin sijaan, eikä se ole sama kuin `NativeImage.txt`:n mainitsema, jätä `Silverdash360.ni.dll` pois: Silverdash360 ei käynnisty sen kanssa toisen runtimen päällä.

Versio 0.1.0 ei etsi päivityksiä, joten päivitys siitä versioon 0.1.1 tai uudempaan tehdään kerran käsin.

## Mikä versio sinulla on

**Versio** asetuksissa näyttää sen, esimerkiksi `0.1.1, koontiversio 50 (commit 80c3ccc)`.
