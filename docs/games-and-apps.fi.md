# Pelit ja sovellukset { #games-and-apps }

**Pelit**- ja **sovellukset**-osiot ovat hyllyjä, joilla on kaikki konsolin kiintolevylle ja USB-asemille asennettu. Jokaisella nimikkeellä on kansikuvansa [x360db:stä](https://github.com/xenia-manager/x360db), Xbox Marketplacen kuvien arkistosta, tai muuten itse Xbox Marketplacesta, josta konsolin oma dashboard sen hakee, tai paketin omasta kuvasta.

**Xbox Dashboard** on aina sovellusten joukossa: se käynnistää konsolin oman dashboardin sen flash-muistista. Se käynnistää sen dashboardin silloinkin, kun Silverdash360 on asetettu oletusdashboardiksi, kuten DashLaunchilla, mitä oletusdashboardiin poistuminen ei tekisi.

| | |
|---|---|
| ![Pelit kansikuvina](images/games-covers.webp) | ![Pelit luettelona](images/games-list.webp) |
| ![Sovellukset kansikuvina](images/apps-covers.webp) | ![Sovellukset luettelona](images/apps-list.webp) |

## Mitä hyllyillä on { #whats-listed }

- **Xbox 360 -pelit**: asennetut levyt, Games on Demand ja Arcade-, Indie- ja XNA-pelit sekä demot.
- **Alkuperäisen Xboxin pelit**, kukin omana nimikkeenään: asennetut sekä kansiona säilytetyt, joissa on `default.xbe` kansiossa `Games` tai [etsintäkansiossa](settings.md#scan-folders), kuten `Games\OG\Halo`. Kansiopeli nimetään sen `default.xbe`:n mukaan, ja se käynnistyy konsolin omassa alkuperäisen Xboxin emulaattorissa, kuten Xbox Dashboard käynnistää levyn: emulaattorin on oltava asennettuna, ja se ajaa pelit, joita emulaattori tukee.
- **Sovellukset**, kuten mediasovellukset, jotka erotetaan peleistä title ID:n perusteella.
- **Homebrew**: `default.xex` aseman `Apps`- ja `Games`-kansioiden jokaisessa kansiossa (`Hdd1`, `Usb0`–`Usb2`) sekä `.xex`-tiedostot suoraan kansiossa `Apps`. `Apps`-kansion alikansio, jossa ei ole `default.xex`:ää, käynnistyy kansion mukaan nimetystä `.xex`:stä, kuten `Aurora\Aurora.xex`, tai muuten ainoasta `.xex`:stään; kansiota, jossa on useita eikä yksikään ole nimetty sen mukaan, ei näytetä. Kukin nimetään kansionsa mukaan, ellei paketti tai profiilisi nimeä sitä tai ellet nimeä sitä [omilla kuvillasi](#your-own-art-and-details).
- **Kansiot, jotka valitsit etsittäviksi** kohdassa [Etsintäkansiot](settings.md#scan-folders), kuten `Games\360`, joista etsitään samoin kuin kansioista `Games` ja `Apps`.
- **Suoritettavat tiedostot, jotka lisäsit** [tiedostoselaimessa](settings.md#file-browser) Y:llä, missä tahansa ne ovat, valitsemallesi hyllylle: **Pelit** tai **Sovellukset**. Jo valmiiksi kansiossa `Apps` tai `Games` oleva siirtyy valitsemallesi hyllylle. `default.xex` nimetään kansionsa mukaan, muu `.xex` itsensä mukaan, ja kummankin viereen voi laittaa [omat kuvasi](#your-own-art-and-details).
- **QuickBoot-pikakuvakkeet** näkyvät sovelluksena tai pelinä, jonka ne käynnistävät; pikakuvake ja sen käynnistämä kansio näytetään kerran.
- **Nimikkeet, joissa ei ole mitään käynnistettävää**, kuten peli, josta on jäljellä vain tallennuksia tai lisäosia, ovat piilossa, kunnes näytät ne hyllyn asetuksista.

Silverdash360 säilyttää lukemansa, joten se käynnistyy nopeasti. Käynnistyessään se näyttää tallentamansa kirjaston ja etsii vain sitä, mikä käynnistää pelejä ja sovelluksia, sekä teemoja, sitä mukaa kuin niitä tulee ja menee; nimikkeen lisäosat, päivitykset ja tallennukset luetaan uudelleen, kun avaat sen sivun. **Päivitä kirjasto** asetuksissa lukee kaiken uudelleen.

Kansikuvat ja kauppatiedot ladataan taustalla ja säilytetään `Data\Art`-kansiossa, joten ne ovat saatavilla jälkeenpäin ilman internetiä. Kansikuva, tausta, banneri ja ruutu tulevat ensin x360db:stä, elleivät ne ole jo tallessa Marketplacesta, ja alkuperäisen Xboxin pelin kansikuva, jota x360db:ssä ei ole, [xdb:stä](https://github.com/xemu-project/xdb). Kauppatiedot, eli kuvaus, lajityyppi, kehittäjä, julkaisija ja julkaisupäivä, tulevat myös x360db:stä, tai Marketplacesta nimikkeelle, jota x360db:ssä ei ole; kuvakaappaukset tulevat Marketplacesta. Nimike, jota kumpikaan ei tunne, saa lajinsa kannen kuvakkeellaan tai nimikirjaimillaan.

## Omat kuvat ja tiedot { #your-own-art-and-details }

Kansiona säilytetyllä pelillä tai sovelluksella, eli `default.xex`:llä (tai sovelluksen omalla `.xex`:llä, kuten `Aurora.xex`) `Apps`- tai `Games`-kansion alikansiossa, voi olla omat kuvat, nimi ja kuvaus. Tee sen `.xex`:n viereen kansio nimeltä `Silverdash360Art`, samaan tapaan järjestettynä kuin nimikkeen kansio [x360db:ssä](https://github.com/xenia-manager/x360db/tree/main/titles):

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Tiedosto | Mikä se on | Koko |
|---|---|---|
| `artwork\boxart.jpg` | Kansikuva nimikkeen sivulla | 219 × 300 (tai sen muotoinen) |
| `artwork\background.jpg` | Tausta nimikkeen sivun takana | 1280 × 720 |
| `artwork\icon.png` | Ruutu hyllyillä | 64 × 64 tai suurempi, neliö |
| `info.json` | Nimi, kuvaus, julkaisija, kehittäjä, lajityyppi ja julkaisupäivä | |

Jokainen tiedosto on vapaaehtoinen, ja kuvat voivat olla suoraan kansiossa `Silverdash360Art` kansion `artwork` sijaan. Kuvat ovat JPEG- tai PNG-muotoisia, enintään 8 Mt kukin. Nimikkeen kansion x360db:stä voi kopioida sellaisenaan: sen `info.json` ja `artwork`-kansio ovat se, mitä Silverdash360 lukee.

`info.json` on x360db:n muotoa: vain `title` tarvitaan, ja kaiken muun voi jättää pois.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Kansion `Silverdash360Art` sisältö menee kaiken ladatun edelle ja pelin tiedostojen antaman nimen ja kuvauksen edelle. Silverdash360 vain lukee kansiota, eikä peli koskaan katso sinne, joten se ei häiritse pelin omia tiedostoja. Uusi nimi näkyy, kun kirjasto luetaan uudelleen, seuraavalla käynnistyskerralla tai **Päivitä kirjasto** -toiminnolla; kuvat näkyvät seuraavan kerran, kun nimike näytetään.

## Kannet ja luettelot { #covers-and-lists }

Y vaihtaa hyllyn kansien, eli kahden sivuttain vierivän rivin, ja luettelon välillä, jossa näkyvät koot ja saavutusten edistyminen. LT ja RT liikkuvat näytöllisen kerrallaan.

Nimen mukaan lajitellulla, riittävän pitkällä hyllyllä on kirjainruutu kunkin kirjaimen nimikkeiden alussa. A kirjaimen kohdalla näyttää pelkät kirjaimet, joiden avulla voit hypätä hyllyn läpi; A kirjaimen kohdalla uudelleen näyttää kaiken, ja se kirjain on siellä, missä se oli.

## Hyllyn asetukset { #the-shelfs-options }

BACK hyllyllä avaa sen asetukset. A muuttaa asetusta, X vie sen askeleen taaksepäin, ja B lopettaa; hylly muuttuu heti ja muistaa ne:

| Asetus | |
|---|---|
| **Näytä** | Asennetut nimikkeet (oletus), laji (Xbox 360 -pelit, Arcade, Indie ja XNA, Demot, Alkuperäinen Xbox, Homebrew), asentamattomat nimikkeet tai kaikki |
| **Tallennettu** | Yksi asema tai kaikki |
| **Lajittele** | Nimi, koko tai viimeksi pelattu |
| **Näkymä** | Kannet tai luettelo |
| **A-painike** | Pelaako A nimikettä vai näyttääkö se sen tiedot; START tekee toisen |

## Nimikkeen tiedot { #a-titles-details }

Nimikkeen sivulla on sen tausta, kaupan kuvaus, kehittäjä, lajityyppi ja julkaisupäivä sekä kaksi luetteloa, joiden välillä LB ja RB vaihtavat: **saavutukset**, eli edistymisesi siinä, kun olet kirjautunut ja pelannut sitä, ja **sisältö**, eli mitä sille on tallennettu (peli, pelin päivitykset, lisäosat, tallennukset) kokoineen. **Pelaa** käynnistää sen, ja **Pelaa levyltä** on mukana, kun sen levy on asemassa, sekä **Pelaa levyä** jokaiselle usean levyn pelin levylle ja **Pelaa versiota** jokaiselle pelin vanhemmalle versiolle, joka on säilytetty uusimman vieressä, kuten arcade-peleillä voi olla; **Saavutukset** ja **Tallennettu sisältö** vievät luetteloihin. Nimikkeellä, jolla ei ole saavutuksia, kuten alkuperäisen Xboxin pelillä tai sovelluksella, ei ole saavutusluetteloa.

**Nimeä uudelleen** antaa nimikkeelle oman nimen konsolin näppäimistöllä, ja hyllyt, haku ja sen sivu näyttävät sen siitä lähtien minkä tahansa muun sijaan. **Käytä sen omaa nimeä** palauttaa nimen, joka sillä oli. Nimet säilytetään tiedostossa `Data\names.txt`.

| | |
|---|---|
| ![Saavutukset](images/title-details.webp) | ![Tallennettu sisältö](images/title-content.webp) |

## Levyt { #discs }

Asemassa oleva levy on ensimmäisenä jatka pelaamista -rivillä, ja sen kannessa on pieni levy. Pelilevy käynnistyy; tiedostoja sisältävä levy avautuu mediaan; DVD-elokuva, ääni-CD tai alkuperäisen Xboxin levy toistetaan konsolin omassa soittimessa. Usean levyn pelin sivulla on **Pelaa levyä** jokaiselle levylle. Y kotisivulla avaa ja sulkee kelkan.
