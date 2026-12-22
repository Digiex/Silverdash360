# Media { #media }

**Media**-osio näyttää, missä musiikkisi, videosi ja kuvasi ovat:

![Media](images/media.webp)


- **Asemat**: kiintolevy, USB-asemat ja datalevy.
- **Mediapalvelimet** verkossasi, jotka jakavat DLNA:n kautta, kuten Windows Media Player, Plex ja Kodi. Niitä etsitään, kun pysyt media-osiossa.
- **Ladatut videot**: Xbox LIVEstä lataamasi elokuvat, TV-ohjelmat ja trailerit kuvineen. Asetusten edellisen **Päivitä kirjasto** -kerran jälkeen ladattu video näkyy seuraavan jälkeen.
- **Toista levy**, kun asemassa on DVD-elokuva tai peli.

Lähde avautuu kansioina. LB ja RB suodattavat niitä: kaikki, musiikki, videot tai kuvat.

## Toistaminen { #playing }

A kappaleen tai videon kohdalla toistaa sen ja sitten kansion muut samanlaiset. Toiston aikana:

| Painike | |
|---|---|
| A | Toistaa ja keskeyttää |
| LB ja RB | 10 sekuntia taaksepäin ja eteenpäin |
| X ja Y | Kansion edellinen ja seuraava |
| Vasen ja oikea, vasen sauva tai LT ja RT | Siirtyy palkilla, sitä nopeammin, mitä pidemmälle työnnät tai painat; toisto jatkuu siitä, kun päästät irti |
| Alas, sitten vasen ja oikea | Siirtyy palkin alla oleviin painikkeisiin; A painaa painiketta, ylös palaa palkkiin |
| Oikea sauva painettuna | Näyttää ja piilottaa tiedot: muodot, bittinopeudet ja kuvanopeudet |
| B | Palaa takaisin |

Säätimet tulevat näkyviin, kun painat jotain painiketta, ja katoavat, kun videota on toistettu neljä sekuntia. Kun video on käynnissä, konsolin näytönsäästäjä pysyy poissa. Video keskeytyy, kun opas on auki, ja jatkuu, kun suljet sen; musiikki soi edelleen.

Myös **kaukosäädin** toimii, Xboxin oma tai Windows Media Centerin: sen toisto-, tauko-, pysäytys-, ohitus- ja pikakelauspainikkeet tekevät soittimessa ja diaesityksessä sen, mitä niissä lukee. Muualla Silverdash360:ssa toisto avaa valitun kohteen, ohituspainikkeet siirtyvät seuraavaan tai edelliseen osioon, ja pikakelaus eteen- ja taaksepäin liikkuu hyllyllä näytöllisen kerrallaan: katso [Ohjaimet](getting-around.md#controls).

### Ääniraidat ja tekstitykset { #audio-tracks-and-subtitles }

Kun videossa on useampi kuin yksi ääniraita tai siinä on tekstityksiä, niiden painikkeet ovat palkin alla muiden jälkeen. A painikkeen kohdalla näyttää raitojen luettelon. Silverdash360 muistaa valitsemasi kielen ja käyttää sitä seuraavissa videoissa, joissa se on; ennen kuin valitset kielen, ääni on konsolin kielellä, jos sellainen on, ja tekstitys näkyy vain kohdissa, jotka on merkitty pakotetuiksi.

Tekstitykset voivat olla itse tiedostossa (SRT, ASS, SSA, WebVTT ja MP4-teksti) tai omassa tiedostossaan videon vieressä samalla nimellä, esimerkiksi `Film.srt` tai `Film.en.srt` tiedostolle `Film.mkv`. Ne näytetään pelkkänä tekstinä. Kuvina tallennettuja tekstityksiä, kuten DVD- ja Blu-ray-levyillä, ei näytetä.

Kuvat vaihtuvat vasemmalle ja oikealle, ja A aloittaa diaesityksen.

## Muodot { #formats }

- **Video**: MP4-, M4V-, MOV-, MKV-, WebM-, AVI-, WMV-, MPEG-, TS-, VOB-, FLV- ja OGV-tiedostot, joissa on H.264-, HEVC-, MPEG-4-, MPEG-2-, VC-1-, VP8-, VP9- tai muuta yleistä videota.
- **Musiikki**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 ja DTS.
- **Kuvat**: JPEG ja PNG.

Konsolille ei tarvitse asentaa mitään niitä varten. RealMedia-tiedostot näytetään himmennettyinä, eikä niitä toisteta.

720p toistuu hyvin, myös HEVC; 1080p riippuu tiedostosta, ja suuren bittinopeuden tiedosto voi jättää kuvia väliin tai nykiä. Windows Media -muotoja on toistaiseksi testattu konsolilla vain vähän.

## Mediapalvelimet { #media-servers }

Mediapalvelimen tiedostot toistetaan suoraan palvelimelta. Kun palvelin tarjoaa tiedoston useammassa muodossa, Silverdash360 ottaa ensimmäisen, jonka toistossa konsoli pysyy mukana. Jos palvelin lakkaa vastaamasta 15 sekunniksi, siitä luovutaan, ja jos se katkaisee yhteyden, siltä pyydetään uudelleen. Jos omaasi ei näy:

- Tarkista, että sen DLNA-jako on päällä. Plexissä se on **Settings, DLNA, Enable the DLNA server**.
- Konsolin ja palvelimen on oltava samassa verkossa, ja verkon on päästettävä läpi multicast-liikenne, jonka jotkin Wi-Fi-asetukset estävät.
