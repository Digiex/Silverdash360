# Kehitys { #development }

Silverdash360 on C#:ta ja XAMLia Xbox 360:n Silverlight-alustalle, ja se kootaan [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK:lla.

## Kokoaminen { #building }

Tarvitset sen, mitä Silverlight360 tarvitsee (katso sen [aloitusopas](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), mukaan lukien runtime-profiilin (katso [Runtime](#the-runtime)). Ensin, kerran kloonaamisen jälkeen, PowerShellissä:

```powershell
.\tools\Configure.ps1
```

Se etsii Silverlight360:n: `-Sdk <folder>`, ympäristömuuttuja `SILVERLIGHT360`, edellinen määritys tai `Silverlight360`-klooni tämän repositorion vieressä; jos mitään ei ole, se tarjoutuu kloonaamaan sen sinne (`-CloneSdk` kysymättä). Sitten se suorittaa Silverlight360:n oman `tools\Configure.ps1`:n, joka tarkistaa MSBuildin, Silverlight 3 SDK:n ja runtime-profiilin, hakee XboxNGenin ja etsii xenia-edgen (tai tarjoutuu lataamaan sen); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` ja `-NonInteractive` välitetään sille. Sitten se lataa [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https)-julkaisun, jota paketti tarvitsee HTTPS:ään, tarkistaa sen SHA-256:ta vasten ja purkaa sen kansioon `lib\Silverlight360.Https` (git ohittaa sen). Lopuksi se tarkistaa, mitä tämän repositorion muut työkalut tarvitsevat, kaikki vapaaehtoisia, koska kokoaminen ei tarvitse niistä mitään: Python 3.7 tai uudempi työkaluille `tools\deploy.py` ja `tools\screenshot.py` sekä testeille, GitHub CLI työkalulle `tools\Release.ps1` ja MkDocs ohjeille. Se, mitä se löysi, menee tiedostoon `config.json` (git ohittaa sen), joten muut työkalut eivät tarvitse `-Sdk`:ta; `.\tools\Configure.ps1 -Show` tulostaa sen. Suorita se uudelleen, kun olet asentanut jotain, minkä se ilmoittaa puuttuvan, tai päivittääksesi XboxNGenin.

Sitten:

```powershell
.\tools\Build.ps1 -Debug
```

Jokainen koontiversio on toinen kahdesta:

- `-Debug` käynnistyy virheenkorjauspalvelin päällä (katso alla) ja päätyy kansioon `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` ja testit käyttävät sitä.
- `-Release` käynnistyy virheenkorjauspalvelin pois päältä, kunnes Asetukset > **Virheenkorjauspalvelin** laittaa sen päälle, ja päätyy kansioon `src\Silverdash360\bin\Release\xbox\`. Muille tehdyt koontiversiot ovat näitä. `tools\Run.ps1 -Release` ajaa sen.

Molemmat kääntävät tiedoston `Silverdash360.dll` native imageksi `Silverdash360.ni.dll` [XboxNGenillä](https://github.com/Digiex/Silverlight360-XboxNGen) (kuten SDK:n `Build-XboxApp.ps1` tekee oletuksena; katso sen [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) -sivu), joten dashboardin koodi toimii käännettynä runtimen IL-tulkin sijaan: konsolilla sen suorituskykytestit toimivat kymmeniä tai satoja kertoja nopeammin. Se ajaa [xenia-edgeä](https://github.com/has207/xenia-edge) (commit 1198c6b tai uudempi), sitä, jonka `tools\Configure.ps1` määritti, minuutin verran, eikä onnistu, kun toinen xenia-edge on käynnissä. `-NoNGen` kokoaa ilman imagea, nopeammin; se paketti toimii tulkattuna. Image on allekirjoittamaton, minkä konsolit, joilla Silverdash360 toimii, sallivat.

Image on sidottu tarkalleen siihen `Silverdash360.dll`:ään, josta se tehtiin: uudemman `Silverdash360.dll`:n viereen jätetty image pysäyttää runtimen sen käynnistyessä. Koontiversiossa on aina vastaava image tai ei mitään, ja `tools\deploy.py`, `tools\Run.ps1 -Install` ja sovelluksen sisäinen päivitys nimeävät uudelleen tai poistavat asennetun imagen, kun niiden tuomassa ei ole sellaista. Asetukset näyttää **XboxNGen**-rivin, kun image on ladattuna, kuten XboxNGenin lisenssi pyytää.

`-AppOnly` kirjoittaa pelkät Silverdash360:n omat tiedostot ilman runtimea mutta native imagen kanssa kansioon `bin\<Debug|Release>\app\`. Image tehdään ensin koko pakettiin, joka jää kansioon `bin\<Debug|Release>\xbox\`, ja se sopii vain runtimeen, joka on tehty samasta luovuttajasovelluksesta kuin SDK:n profiili (Plexin, kuten peruspaketin); `-NoNGen` jättää sen pois. `-Sdk` valitsee toisen SDK:n kuin sen, jonka `Configure.ps1` löysi, kuten ympäristömuuttuja `SILVERLIGHT360` tekee.

Paketti toimii sinä nimikkeenä, josta SDK:n runtime-profiili on peräisin (oletuksena Plex), joten se käynnistetään kuten se sovellus. Virheenkorjauspalvelin kuuntelee porttia 4601 ilman salasanaa, minkä vuoksi Release-koontiversiot pitävät sen pois päältä: sen laittaminen päälle antaa kenen tahansa verkossa ohjata dashboardia.

## Runtime { #the-runtime }

Silverdash360 toimii Silverlight-alustalla, jonka kanssa konsolin omat sovellukset toimitettiin: runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` ja muut) ja sen framework-assemblyt. Ne ovat Microsoftin ja luovuttajasovelluksen, joten GitHubin julkaisuissa on vain Silverdash360:n omat tiedostot, ja käyttäjät saavat runtimen peruspaketin mukana [Digiexin ketjusta](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (katso [Asentaminen](install.md)). Kootaksesi Silverdash360:n tai tehdäksesi peruspaketin tee runtime itse Xbox 360:n Plex-sovelluksesta, versio 0.0.0.7, purettuna; [Silverlight360:n aloitusopas](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) kertoo, mistä sen saa ja miten se puretaan. PowerShellissä Silverlight360-kansiossa:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Runtime on sen tekemä kansio `runtime\plex-2015\package`, kerran Silverdash360:n kaikkia versioita varten. Koonti yhdistää sen ja Silverdash360:n tiedostot; samoin tekee julkaisun zip-tiedostojen kopioiminen sen kansion kopion päälle. Paketin `default.xex` on alustan oma, muutettuna niin, että luovuttajasovelluksen nimike on pudotettu pois, joten se käynnistyy vain konsolilla, joka ajaa homebrew'ta.

## Julkaisut { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` tekee Release-koontiversion Silverdash360:n omista tiedostoista (`Build.ps1 -Release -AppOnly`, ne, jotka SDK:n `XboxAppOnly` luettelee), pakkaa ne zipiksi tiedoston `INSTALL.txt` kanssa ja julkaisee zipin GitHub Releasesissa, ja julkaisutietoina ovat edellisen julkaisun jälkeiset commitit. Zipissä ei ole `default.xex`:ää, runtimea tai framework-assemblyjä eikä niiden imageja: ne ovat Microsoftin ja luovuttajasovelluksen, ja skripti pysähtyy, jos jokin niistä on mukana, joten asentaja laittaa sen peruspaketin tai oman runtime-profiilinsa päälle.

Zipissä on aina myös sen `Silverdash360.dll`:n native image, jonka koonti tekee koko Release-pakettiin, ja `NativeImage.txt`, runtime, jota vasten image tehtiin: jokainen runtimen native image ja `xcoreclr.dll` kokoineen. Peruspaketin runtime on juuri se (Plexin). Sovelluksen sisäinen päivitys asentaa imagen vain, kun dashboardin kansion tiedostot vastaavat tätä kirjausta; muuten se jättää imagen pois ja dashboard toimii tulkattuna. `INSTALL.txt` neuvoo jättämään sen pois käsin toisen runtimen päällä.

Jokaisella julkaisulla on suurempi versio kuin edellisellä, ja sen tagi on `v<version>`. Se on `Silverdash360Version` tiedostossa `Silverdash360.csproj`, kun se on suurempi kuin edellisen julkaisun, joten minor- tai major-version voi asettaa käsin; muuten skripti kasvattaa edellisen julkaisun patch-numeroa (tai osaa, jonka `-Bump Minor` tai `-Bump Major` nimeää). Uusi versio commitoidaan projektitiedostoon ja se commit pushataan, jotta julkaisu kootaan ja tagataan siitä; kaiken sitä edeltävän on oltava jo commitoituna ja pushattuna. Julkaisun otsikossa on koontinumero, jonka asetukset näyttää. Skripti tarvitsee GitHub CLI:n (`gh`) kirjautuneena. `-DryRun` näyttää version, kokoaa zipin ja näyttää julkaisutiedot commitoimatta, pushaamatta tai julkaisematta. `-Highlight 'Huge performance improvements'` laittaa rivejä julkaisutietojen alkuun committien yläpuolelle; päivitysnäkymä näyttää julkaisutietojen ensimmäiset rivit. `-NotesFile <file>` käyttää committien sijaan Markdown-tiedostoa, johon julkaisutiedot on kirjoitettu dashboardin käyttäjille; päivitysnäkymä näyttää sen ensimmäiset 12 riviä pelkkänä tekstinä, joten laita tärkein ensin, rivi kutakin.

`.\tools\Release.ps1 -Console` tekee peruspaketin, jota [Digiexin ketju](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) tarjoaa, eikä julkaise mitään: koko Release-paketti runtime mukaan lukien `Silverdash360`-kansiossa (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) konsolille kopioitavaksi. Siinä on luovuttajasovelluksen ja Microsoftin tiedostoja, joten se julkaistaan Digiexissä eikä GitHubissa. Kansion vieressä on `install_updates.cmd` ja `install_updates.command` (`tools\package`), jotka lataavat uusimman GitHub-julkaisun ja kopioivat sen tiedostot kansioon kuten dashboardin oma päivitys: tarkistettuina GitHubin SHA-256:ta vasten, ilman tiedostoa `INSTALL.txt` ja ilman native imageja muun runtimen päällä kuin sen, jonka `NativeImage.txt` luettelee.

## Dokumentaatio { #the-documentation }

Tämä sivusto on `docs`-kansio, koottuna [MkDocsilla](https://www.mkdocs.org/) (`mkdocs.yml`). Push `master`iin, joka muuttaa sitä, julkaisee sen GitHub Pagesiin (`.github/workflows/docs.yml`). Esikatsellaksesi sitä:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Virheenkorjauspalvelin ja testit { #debug-server-and-tests }

Kun virheenkorjauspalvelin on päällä (Debug-koontiversiossa käynnistyksestä lähtien; Release-koontiversiossa, kun Asetukset > **Virheenkorjauspalvelin** laittaa sen päälle), se ottaa vastaan komentoja TCP-portissa 4601, rivi kerrallaan, ja vastaa JSON-rivillä: mitä kirjastossa on, suoraan kutsutut konsolin funktiot, muisti, loki, mitä näytöllä on, painikkeiden painallukset, ruudunpäivitysnopeudet ja suorituskykytestit dashboardin omasta työstä. Asetukset näyttää sen osoitteen. Asetus säilytetään, joten koontiversio, joka viedään sellaisen päälle, jossa se on päällä, käynnistyy se päällä; siinä ei ole salasanaa, joten kuka tahansa verkossa voi ohjata dashboardia, kun se on päällä.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Ensimmäinen ajaa API-, toiminnalliset ja suorituskykytestit konsolia vasten ja voi verrata suorituskykyä aiempaan ajoon; toinen on komentotulkki komentojen kirjoittamiseen. Katso komennot, protokolla ja testien lisääminen tiedostosta [tests/README.md](../tests/README.md).

Viedäksesi uuden koontiversion konsolille ja käynnistääksesi sen dashboardin oman FTP-palvelimen ja virheenkorjauspalvelimen kautta:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Se selvittää, mistä dashboard toimii (muuten `/Hdd1/Apps/Silverdash360`), lähettää vain muuttuneet tiedostot, käynnistää uuden koontiversion välikansion kautta, jotta yhtään käynnissä olevaa tiedostoa ei korvata, tarkistaa, että se käynnistyi, ja ajaa `--`:n jälkeen annetut testit. Katso [Deploying a build](../tests/README.md#deploying-a-build).

## Ajaminen xenia-edgessä { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` antaa xenialle oman sisältökansion, joten dashboardia voi kokeilla tunnetulla pakettijoukolla koskematta xenian omaan (katso [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Dashboard tarvitsee alla olevat XAM-funktiot, joita xenia-edgessä ei vielä ole; ne ovat haarassa `pr-dashboard-content`, ja ne on tarkoitus ehdottaa xenia-edgeen.

| Funktio | Mihin dashboard sitä käyttää |
|---|---|
| `XamContentAggregateCreateEnumerator` | Jokaisen nimikkeen jokainen paketti, kuten konsolin dashboard ne luettelee |
| `XamContentGetMetaDataInternal` | Paketin otsakkeen nimet, kuvaus ja kuvat |
| `XamContentLaunchImageInternalEx` | Paketin käynnistäminen |

Xenian kiintolevyllä on vain sen `Content`-kansio, joten kansiosta `bin\Debug\xbox` ajettu koontiversio ei voi tallentaa kirjastoaan, kuviaan tai lokejaan. Jotta se tallentaisi ne, asenna se sisältökansion alle: `-Install` kopioi koontiversion kansioon `<ContentRoot>\Silverdash360` ja ajaa sen sieltä, jolloin dashboard löytää itsensä polusta `/Hdd1/Content/Silverdash360` ja säilyttää tietonsa vieressään olevassa kansiossa `Data`. `-Fresh` poistaa ensin sen `Data`-kansion, kuten uudessa asennuksessa.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Kuvakaappaukset ohjeisiin { #screenshots-for-the-docs }

`tools/docs_screenshots.py` ottaa ohjeiden kuvakaappaukset käynnissä olevasta dashboardista; `tools/Screenshots.ps1` tekee sen xeniassa kieli kerrallaan, kuin konsoli olisi asetettu sille kielelle ja maahan, jossa sitä puhutaan, testikirjaston nimikkeillä:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Englanninkieliset ovat `docs/images/<name>.webp`, muut `<name>.<language>.webp`, ja ohjeiden sillä kielellä olevat sivut näyttävät ne ([Ohjeiden kääntäminen](translating.md#translating-the-docs)).

### Testikirjasto { #the-test-library }

Jotta käyttöliittymää voi kokeilla minkä kokoisella kirjastolla tahansa siellä, missä on asennettuna vähän, kuten xeniassa, Debug-koontiversioissa on testikirjasto: keksittyjä paketteja oikeille nimikkeille, näytettyinä konsolin omien rinnalla. Hyllyt, suodattimet, haku, tallennustila ja nimikesivut kohtelevat niitä oikeina paketteina, ja niiden kansikuvat ja tiedot tulevat x360db:stä ja xdb:stä title ID:n mukaan, kuten minkä tahansa nimikkeen. Mitään niistä ei ole asemalla, joten yhden käynnistäminen vain kertoo sen olevan testikirjastossa, eikä niitä säilytetä kirjaston välimuistissa.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (tai virheenkorjauspalvelimen `library.test`, myös konsolilla) ottaa, montako nimikettä kutakin lajia: Xbox 360 -pelit, Arcade, Indie ja XNA, alkuperäisen Xboxin pelit ja sovellukset, tässä enintään 50 kutakin, tai `all` kaikille, noin 7 000, tai `off`. `library.test` lukee kirjaston heti uudelleen. Xeniassa pidä se noin 300:ssa kutakin lajia: suuremmalla määrällä xenia pysähtyy virheeseen "Overflowed stackpoints" kirjastoa luettaessa, mitä konsoli ei tee (se näyttää 1 000 kutakin lajia, noin 3 800 nimikettä, omiensa rinnalla). Ensimmäisillä 12 pelillä on kullakin lisäosa, pelin päivitys ja tallennus nimikesivun sisältöä varten. Ne ovat omalla tallennuslaitteellaan, **Testikirjasto** hyllyjen asetuksissa.

Nimikkeet ovat tiedostossa `tests/library/TestLibrary.tsv`, jonka `tools/test_library.py` tekee: Xbox 360 -pelit x360db:n tiedostosta `games.json`, alkuperäisen Xboxin pelit xdb:stä ja sovellukset puretusta sovellusvedoksesta (`--apps <folder>`, jokaisen sovelluksen kansio `default.xex`:ineen, luettuna xextoolilla). Suorita se uudelleen saattaaksesi nimikkeet ajan tasalle.

Kirjataksesi profiilin sisään käynnistyksessä anna `--logged_profile_slot_0_xuid=<offline XUID>` parametrissa `-ExtraArgs`; xenia säilyttää sille annetut liput asetuksissaan, joten tyhjennä se rivi sieltä käynnistääksesi taas kenenkään olematta kirjautuneena. Sisään- ja uloskirjautuminen dashboardin ollessa käynnissä tapahtuu xenian Profile-valikosta.

Dashboard kirjoittaa tekemisensä xenian lokiin muodossa `(DbgPrint) [Silverdash] ...`. FTP-palvelinta varten aja asetuksella `--systemlink_transport=off` (esimerkiksi `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): muuten xenian System Link -emulointi kuljettaa dashboardin socketit, eikä mikään kuuntele PC:llä. Xenia siirtää portin 21 porttiin 10021, ja kiintolevyllä on siellä vain sen `Content`-kansio.

## Miten se toimii { #how-it-works }

Kaikki on C#:ta. Konsolin omia funktioita kutsutaan `DllImport`illa ordinaalin mukaan, ja rakenteet välitetään kiinnitettyinä big-endian-puskureina: `NativeBuffer` ja `BigEndian` Silverlight360:n yhteisestä kirjastosta Silverlight360.Common ([sen ohjeet](https://digiex.github.io/Silverlight360/common-library/)), johon SDK:n koonti viittaa ja jonka se paketoi `Silverdash360.dll`:n viereen omalla native imagellaan.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

Kirjasto luetaan samalla tavalla kuin konsolin dashboard sen lukee:

1. **Sisältö**: `XamContentAggregateCreateEnumerator` jokaisen nimikkeen yli, yhteiselle sisällölle ja kirjautuneelle profiilille, ja se palauttaa 0x200-tavuisia `XCONTENT_DATA_INTERNAL`-tietueita: kaikista tyypeistä ensimmäisellä käynnistyksellä tai täydessä päivityksessä, muuten pelejä ja sovelluksia käynnistävistä tyypeistä (katso alla).
2. **Metatiedot**: `XamContentGetMetaDataInternal` paketeittain nimille, kuvaukselle, julkaisijalle, versiolle, koolle ja pikkukuville.
3. **Profiili**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pelaajakortille, `XamUserCreateTitlesPlayedEnumerator` ja `XamUserCreateAchievementEnumerator` sekä `XamReadTile` pelien ruuduille ja pelaajakuville.
4. **Käynnistäminen**: `XamContentLaunchImageInternalEx` paketin tietueella sen jälkeen, kun on tarkistettu, ettei se ole osittain ladattu tai vioittunut. Apps- tai Games-kansion suoritettava tiedosto käynnistyy funktiolla `XamLoaderLaunchTitleEx` liput 0, ja sen kansio on D:-asema.
5. **FTP**: konsolin Winsock (.NET `Socket`, `Services/NetSockets.cs`) omissa säikeissään ja kernelin tiedostokutsut asemien laitepoluissa.

`LibraryCache` säilyttää tietueet ja otsakkeiden metatiedot `Data`-kansiossa siinä kansiossa, johon dashboard on asennettu: konsolin paketit sekä Apps- ja Games-kansioiden suoritettavat tiedostot, samat kenen tahansa ollessa kirjautuneena, tiedostossa `library.bin`, ja kunkin profiilin omat paketit (sen tallennukset ja teemat) tiedostossa `Profiles\<offline XUID>.bin`. Paketti kuuluu profiilille, kun profiilin luettelointi löysi sen, sanoipa sen tietueen XUID mitä tahansa. Käynnistyksessä tallennettu kirjasto näytetään ensin, konsolin paketit kirjautuneen profiilin pakettien kanssa. Sitten vain pelejä ja sovelluksia käynnistävät tyypit, levyasennukset ja teemat mukaan lukien, luetellaan uudelleen: konsolilla jokainen lueteltu tyyppi maksaa yli 2 s, vaikka paketteja olisi vähän, sekä noin 16 ms pakettia kohden, ja niitä on muutama sata tuhansista. Yhdeksän tyyppiä luetellaan yhtä aikaa, kukin omassa säikeessään, koska konsolin luetteloinnit limittyvät: 25 s peräkkäin, 13 s yhtä aikaa (virheenkorjauspalvelimen `library.types` ajastaa molemmat). Lisäosat, tallennukset, avatar-esineet, videot ja muut pysyvät tallennettuina; nimikkeen sivu luettelee uudelleen kyseisen nimikkeen paketit (sovellusta sisältävä lisäosa, kuten Air Band, säilyttää siitä löydetyn), ja **Päivitä kirjasto** asetuksissa luettelee kaiken. Vain niiden pakettien otsakkeet luetaan, joita tiedostot eivät tunne. Kun kukaan ei ole kirjautunut, näytetään vain konsolin paketit. Kun profiili kirjautuu sisään tai ulos oppaasta, vain profiilin osa muuttuu: uuden profiilin tiedosto ja luettelointi luetaan, nimikkeet, joihin se ja vanha profiili koskevat, rakennetaan uudelleen (tai kopioidaan, kun vain niiden pelitilastot ja tallennukset muuttuvat), ja konsolin paketit pysyvät ennallaan. Päivityksen aikana tapahtuva sisäänkirjautuminen keskeyttää päivityksen, kunnes profiili näytetään. Virheenkorjauspalvelimen `library.profile` ajastaa sen vaihe vaiheelta ja tarkistaa sen koko rakentamista vasten. Kirjaston, kuvien ja Marketplacen lukeminen keskeytyy, kun käyttäjä liikkuu (`UiIdle`), ja tallennus kirjoitetaan uuteen tiedostoon ennen kuin vanha korvataan, joten pelin käynnistäminen kesken ei hukkaa sitä.

**Teemat**: käytössä oleva teema säilytetään profiileittain kansiossa `Data\CurrentTheme\<offline XUID>`: sen taustakuvat ja ensimmäisestä lasketut värit, ja `theme.txt` nimeää teeman (`package:<title>/<file>` tai `builtin:<n>`). Käynnistys lukee vain profiilin teemavalinnan; kun se nimeää säilytetyn teeman, taustakuvat ja värit tulevat sieltä liittämättä pakettia tai ottamatta näytettä taustakuvasta uudelleen. Teematiedostot eivät muutu, joten vain nimeä verrataan. Sisäänrakennettujen teemojen luettelo luetaan DashPackista (konsolilla `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) vain, kun teemavalitsin tarvitsee sitä. Xbox Dashboardissa tehty kuvateema säilyttää taustakuvansa raakapikseleinä JPEGin sijaan: ` RGB`, leveys ja korkeus big-endian-sanoina, sitten punaiset, vihreät ja siniset tavut rivi kerrallaan; `WallpaperImage` muuntaa ne taustalla `WriteableBitmap`in pikseleiksi. Valittu teema on myös profiilikohtainen, ja kenenkään kirjautumattoman oma, tiedostossa `Data\ThemeChoice\<offline XUID or Nobody>.txt`; profiili ilman valintaa seuraa Xbox Dashboardin teemaa, joka kenenkään kirjautumattoman tilassa on Silverdashin oma ulkoasu. Editorin teemat säilytetään profiileittain kansiossa `Data\CustomTheme` ja kaikille tallennettuina kansiossa `Data\SavedThemes`.

**Media**: alustan soitin toistaa vain URI:sta, joten dashboard tarjoaa aseman tiedoston sille HTTP:n kautta itse konsolilla (portti 4602, jokaisessa URL:ssä avain, joka keksitään jokaisella käynnistyksellä). Mediapalvelimen tiedostot kulkevat saman palvelimen kautta, koska soitin ei toista toiselta koneelta. Mediapalvelimet löydetään SSDP-haulla ja selataan niiden ContentDirectoryn kautta; `tests/dlna_server.py` on pieni palvelin sen kokeilemiseen.

**Kuvat** (`Services/MarketplaceArt.cs`): kansikuva, tausta, banneri ja ruutu tulevat ensin [x360db:stä](https://github.com/xenia-manager/x360db), sen omista kopioista GitHub Pagesissa (`titles/<title ID>/artwork/`; alkuperäisen Xboxin pelin kuvat sen Xbox Originals -julkaisun alla, kuten Marketplacessa), säilytettyinä nimellä `Data\Art\<title ID>\x360db-<file>`, sille, mitä ei ole jo säilytetty Marketplacesta (sieltä säilytetyt kuvat pysyvät). Alkuperäisen Xboxin pelin kansikuva, jota x360db:ssä ei ole, tulee [xdb:stä](https://github.com/xemu-project/xdb), sen kannen 256 × 365 -pikkukuva (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, joten 4D530002 on `MS/002`), pelin oman ID:n alle, säilytettynä nimellä `xdb-boxartlg.jpg`; ilman niitä, ja kuvakaappauksille, Xbox Marketplacesta (`download.xbox.com` ja katalogi HTTP:n kautta). Nimikkeen tiedot (nimi, kuvaus, lajityyppi, kehittäjä, julkaisija ja julkaisupäivä) tulevat myös x360db:n tiedostosta `info.json`, säilytettynä nimellä `x360db-info.json`, ja katalogista vain nimikkeelle, jota x360db:ssä ei ole. GitHub tarjoaa vain HTTPS:ää. Alustan `HttpWebRequest` osaa HTTPS:n, mutta vain konsolin vanhoilla varmenteiden myöntäjillä (se tavoittaa tänään `api.github.com`:n ja GitHub Pagesin, ei `github.com`:ia eikä `example.com`:ia) ja UI-säikeessä, joten se kulkee [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https):n kautta: libcurl Mbed TLS:n päällä TLS 1.2:lla ja 1.3:lla, tiedostona `https360.dll` `default.xex`:n vieressä yhdessä tiedoston `cacert.pem`, Mozillan juurivarmenteiden, kanssa, ja sitä kutsutaan `HttpsClient`in kautta tiedostossa `Silverlight360.Https.dll`, johon projekti viittaa. Sovellus käynnistää sen 16 Mt:n keolla (`App.xaml.cs`), ei kirjaston 96 Mt:n keolla. `tools\Configure.ps1` lataa ne sen GitHub-julkaisusta, SHA-256:ta vasten tarkistettuina, kansioon `lib/Silverlight360.Https` (git ohittaa sen); uudempi julkaisu on muutos arvoihin `$httpsVersion` ja `$httpsSha256` siellä. Se latautuu osoitteeseen 0x8D000000, joka on vapaa Silverlight-sovelluksen prosessissa konsolilla. Tiedosto, jota lähteellä ei ole, jättää `.missing`-merkin, ja sitä kysytään uudelleen 7 päivän kuluttua, ja lähde, jota ei tavoiteta, jätetään 2 minuutiksi pitämättä toista lähdettä odottamassa. Virheenkorjauspalvelimen `net.https <url>` tekee pyynnön Silverlight360.Https:n kautta. `net.dropin` rekisteröi Silverlight360.Https:n drop-inin (`HttpsRequestCreator`) skeemalle `https://`, kunnes dashboard käynnistyy uudelleen, joten `net.fetch` (`HttpWebRequest`) ja `net.webclient` (`WebClient`-GET, tai rungon kanssa POST) kulkevat sen kautta; dashboard itse ei rekisteröi sitä.

**Järjestelmäasetukset** (`Services/ConsoleSettings.cs`): Xbox Dashboardin konsoliasetukset (dash 2.0.17559) luettuina ja kirjoitettuina samoin kuin se tekee: XConfig-asetukset funktioilla `ExGetXConfigSetting`/`ExSetXConfigSetting` (käyttäjäluokka 3, Xbox-luokka 7), näytönohjaimen valinnat (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` ja järjestelmäohjain kaukosäätimelle. Verkkoasetukset (`Services/NetworkSettings.cs`, `Native/XNet.cs`) kulkevat xamin verkkomäärityksen kautta (`XnpLoadConfigParams`/`XnpSaveConfigParams`, sitten `XnpConfig`; xam säilyttää sen salattuna XConfigin luokassa 5) ja langattoman sovittimen valintojen kautta (`XNetGetOpt`/`XNetSetOpt`); Verkon tilastot mittaa konsolin socketeilla UDP-kaiun osoitteeseen `x1ds.xboxlive.com:3074`, lähetyksen palvelimeen `networktest.xboxlive.com` ja HTTP-latauksen palvelimelta `speedtest.xboxlive.com`, kuten Xbox Dashboard tekee. Järjestelmätiedot (`Services/SystemInfo.cs`) lukee sarjanumeron ja konsolin tunnuksen funktioilla `XeKeysGetKey`/`XeKeysGetConsoleID`, kernelin versiot sen exporteista ja tukikoodit samoin kuin Xbox Dashboard ne muodostaa, paitsi E ja P: `XamPackageManagerGetAuthoritativeManifestVersion` kaataa konsolin, kun sovellus kutsuu sitä, joten ne kaksi jätetään pois. HDMI- tai DVI-näytölle tarkkuusluettelo lisää tilat, jotka `VdEnumerateVideoModes` antaa, mutta se kutsuu takaisin hallittuun koodiin, minkä konsolin runtime estää (xenian näyttö ei koskaan pääse niin pitkälle); sen sijaan näytetään HDTV-luettelo. Tarkkuus kirjataan funktiolla `VdSetDisplayModeOverride` näytön seuraavaa käynnistystä varten. Sen luettelot, 83 aikavyöhykettä, 42 aluetta ja kieliluettelot, ovat tiedostossa `ConsoleSettingsTables.cs`. Xbox Dashboard ottaa videoasetuksen käyttöön nollaamalla oman näyttönsä; Silverdash360 käynnistyy sen sijaan uudelleen, ja tarkkuuden kohdalla se säilyttää vanhan tiedostossa `Data\display-trial.txt` palautettavaksi, ellei käynnistystä uudella tarkkuudella vahvisteta 10 sekunnin kuluessa. Kun se käynnistetään uudelleen asetussivulta, se palaa sille sivulle Asetukset-osion ja Järjestelmäasetusten kautta (`Data\settings-return.txt`), joten B palaa samaa reittiä. Järjestelmäohjaimen asetuskomennot (Kaukosäätimen 0x95) lähetetään ilman vastauspuskuria: `HalSendSMCMessage` odottaa vastausta kernel lukittuna, eivätkä ne lähetä vastausta. Virheenkorjauspalvelimen `xconfig.get <category> <setting> <size>` ja `xconfig.av` lukevat niitä.

**Päivitykset**: uusin julkaisu tulee GitHubin API:sta HTTPS:n kautta Silverlight360.Https:llä (katso **Kuvat**) taustasäikeessä, ja zip julkaisun latauksesta sen uudelleenohjausta seuraten GitHubin tiedostovarastoon. 0.1.4 ja aiemmat hakevat alustan `HttpWebRequest`illa, joka tavoittaa GitHubin API:n konsolin omilla varmenteiden myöntäjillä; Silverlight360.Https pitää päivitykset toiminnassa, jos GitHubin varmenteet siirtyvät myöntäjälle, jota konsoli ei tunne. Zip tarkistetaan julkaisun kokoa ja SHA-256:ta vasten, sen tiedostot kirjoitetaan dashboardin tiedostojen viereen `.new`-tiedostoina, jokainen käynnissä oleva tiedosto nimetään uudelleen `.old`-tiedostoksi (järjestelmä sallii sen käytössä olevalle tiedostolle) ja uusi laitetaan sen paikalle; epäonnistuminen palauttaa vanhat. Julkaisun native image asennetaan vain sen runtimen päälle, jonka sen `NativeImage.txt` kirjaa; ilman sitä päivitys nimeää myös asennetun `Silverdash360.ni.dll`:n uudelleen `.old`-tiedostoksi, ja dashboard toimii tulkattuna. Dashboard käynnistyy uudelleen, ja seuraava käynnistys poistaa `.old`-tiedostot. Debug-koontiversiot eivät etsi itsestään; virheenkorjauspalvelimen `update.check`, `update.verify` ja `update.install` testaavat sitä.

## Laajentaminen { #extending-it }

- **Uusi hubin osio**: toteuta `IDashboardModule` (tai johda luokasta `DashboardModule`) ja lisää se `ModuleRegistry`yn, tai kutsu `ModuleRegistry.Register` ennen kuin hub näytetään. Osio antaa näkymän, otsikon, järjestyksen ja selitteen ja luovuttaa ristiohjaimen vasemman ja oikean reunan hubille `ForwardEdges`illa.
- **Uusi perusasetus**: lisää `BasicSetting` luetteloon `BasicSettings.All`, ja `Since` yhtä suurempi kuin uusimmalla. Asetukset näyttää sen, ja tervetulonäyttö avautuu kerran sen tuovan päivityksen jälkeen, ja se on merkitty uudeksi.
- **Useampien sovellusten erottaminen peleistä**: lisää `ITitleClassifier` luetteloon `Library.Classifiers`. Luokittelijoilta kysytään järjestyksessä, ja ensimmäinen vastaus voittaa.
- **Toinen sisältölähde**: toteuta `IContentSource`, esimerkiksi pakettien luettelemiseksi verkkojaosta, ja välitä se `Library`lle.
- **Uusi näkymä nimikkeisiin**: `TileGrid` ottaa minkä tahansa `ITileTemplate`n. `RowTemplate` tekee rivejä `RowData`-kuvauksesta, ja `CoverTileTemplate` tekee kansia.
