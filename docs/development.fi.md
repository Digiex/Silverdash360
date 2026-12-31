# Kehitys { #development }

Silverdash360 on C#:ta ja XAMLia .NET 10:n ja Avalonian päällä, ja se kootaan Xbox 360:lle [Xbox360ADK:lla](https://github.com/Digiex/Xbox360ADK).

## Kokoaminen { #building }

Tarvitset Windowsin, [.NET 10 SDK:n](https://dotnet.microsoft.com/download/dotnet/10.0) ja Xbox360ADK:n kansiossa `Xbox360ADK` tämän repositorion vieressä tai missä tahansa, kun ympäristömuuttuja `ADK360` kertoo sen kansion. ADK:n [julkaisujen](https://github.com/Digiex/Xbox360ADK/releases) zipissä konsolin runtime on valmiiksi koottuna; sen repositorion klooni tarvitsee [lähdekoodista kootun](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Ennakkoon kääntäminen tarvitsee myös [xenia-edgen](https://github.com/has207/xenia-edge), jonka sijainti kerrotaan ADK:lle kerran, ADK:n kansiosta PowerShellissä:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Sitten samasta kansiosta:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Paketti on kansiossa `src\Silverdash360\bin\Release\xbox\`: siinä on kaikki, minkä päällä Silverdash360 toimii, joten kopioi kansio konsolille ja käynnistä sen `default.xex`.

- `-Aot` kääntää koodin ennakkoon native imageiksi eli `.ni.dll`-tiedostoiksi. Kääntäjä on konsolin oma, joten se ajetaan xeniassa tai kehityskonsolilla valitsimella `-CompileOn Devkit`. `aot-assemblies.txt` luettelee käännettävät assemblyt ja `app.aotprofile` metodit. Katso ADK:n sivu [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md).
- Ilman sitä koonti on nopeampi eikä tarvitse xeniaa, mutta konsoli kääntää koodin ajon aikana: Silverdash360:n käynnistyminen kesti niin 18 sekuntia, muuten noin 5.
- Virheenkorjauspalvelin on pois päältä, kunnes Asetukset > **Virheenkorjauspalvelin** laittaa sen päälle. Tiedosto nimeltä `debug-server` `default.xex`:n vieressä laittaa sen päälle jokaisella ajokerralla niin kauan kuin tiedosto on siellä, testausta varten. Palvelimessa ei ole salasanaa, joten jätä tiedosto pois muille tehdyistä koontiversioista.

PC-versio on oma projektinsa: katso [PC:llä](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) sisältää muistiinpanoja siitä, miten konsoliversio syntyi ja mitä mitattiin, ja [PLUGINS.md](../PLUGINS.md) kertoo lisäosien ja dashboardin tyylien tekemisestä.

## Julkaiseminen { #releasing }

1. Testit menevät läpi konsolilla, myös tavallisilla retail-konsoleilla (`tests/run_tests.py`), sillä koontiversiolla, joka julkaistaan.
2. `docs` ja sen kuvat kertovat, mitä uusi versio tekee, ja projektitiedoston `Silverdash360Version` on uusi versio. Tee commit.
3. `AutoUpdate.zip` tulee haarasta `silverlight-autoupdate` (sen `AUTOUPDATE.md`); se on viimeinen Silverlight-versio, joka siirtää konsolit versiosta 0.5.0 tai vanhemmasta tähän, ja se on sama jokaisessa julkaisussa.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` kokoaa zipit kansioon `dist` ja tarkistaa ne: kaikki on commitoitu, versio on suurempi kuin edellisen julkaisun, paketti on tästä commitista, sen native imaget ja lisenssit ovat mukana eikä siinä ole mitään testistä jäänyttä. `-Trial` muuttaa löydökset varoituksiksi zipeille, jotka pysyvät omalla PC:lläsi. `.\tools\Release-Windows.ps1` kokoaa PC-version zipin, `Silverdash360-Windows-<version>.zip` (64-bittinen Windows omalla .NETillä, ja `files.txt`, joka nimeää jokaisen tiedoston), samoin tarkistuksin; PC-version päivitys ottaa vain sen.
5. Täytä `dist\release-notes.md`. Version 0.5.0 päivitysnäyttö näyttää ensimmäiset 12 riviä pelkkänä tekstinä, joten päivityksen kulku kerrotaan ensin.
6. Aja päivitystesti, joka jokaisen julkaisun on läpäistävä: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Kansion `dist` Xbox 360 -zipille ja Windows-zipille se antaa edellisen julkaisun päivittää itsensä uuteen versioon ja uuden version päivittää itsensä myöhempään (sama commit koottuna uudelleen versiona 999.0.0), kummankin omalla päivityksellään PC:llä olevalta palvelimelta, joka vastaa kuten GitHub. Windows-zip kokeillaan PC:llä ilman ikkunaa; Xbox 360 -zip konsolilla, jolla on dashboard käynnissä ja sen virheenkorjauspalvelin päällä, testin omassa kansiossa (`-Folder`). Läpi mennyt kirjataan tiedostoon `dist\Silverdash360-<version>-update-test.json` kunkin zipin SHA-256:n kanssa, joten uudelleen koottu zip tarvitsee testinsä uudelleen. Yksityiskohdat ovat tiedostossa `tests/README.md`.
7. Merkitse commit tagilla `v<version>`, pushaa tagi ja julkaise komennolla `.\tools\Publish-Release.ps1`: esijulkaisu (pre-release), jossa on neljä zipiä ja niiden `.sha256`-tiedostot. Se ei julkaise mitään, elleivät molemmat zipit ole läpäisseet päivitystestiä sellaisina kuin ne nyt ovat (`-Check` vain tarkistaa). Tarkista, että `AutoUpdate.zip` on nimen mukaan ensimmäinen: 0.5.0 ottaa ensimmäisen zipin, jonka löytää.
8. Kokeile sitä GitHubin omista tiedostoista ennen kuin sitä tarjotaan jokaiselle dashboardille: konsolilla `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` (0.5.2:ssä `update.url`, katso `AUTOUPDATE.md`). Tee siitä sitten uusin julkaisu: `gh release edit v<version> --prerelease=false --latest`. Säilytä `Silverdash360-<version>-build.txt`: siinä ovat commitit ja runtime, joista julkaisu koottiin.

## Dokumentaatio { #the-documentation }

Tämä sivusto on `docs`-kansio, koottuna [MkDocsilla](https://www.mkdocs.org/) (`mkdocs.yml`). Push `master`iin, joka muuttaa sitä, julkaisee sen GitHub Pagesiin (`.github/workflows/docs.yml`). Esikatsellaksesi sitä:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Virheenkorjauspalvelin ja testit { #debug-server-and-tests }

Kun virheenkorjauspalvelin on päällä (kun Asetukset > **Virheenkorjauspalvelin** laittaa sen päälle, tai käynnistyksestä lähtien, kun `default.xex`:n vieressä on tiedosto `debug-server`), se ottaa vastaan komentoja TCP-portissa 4601, rivi kerrallaan, ja vastaa JSON-rivillä: mitä kirjastossa on, suoraan kutsutut konsolin funktiot, muisti, loki, mitä näytöllä on, painikkeiden painallukset, ruudunpäivitysnopeudet ja suorituskykytestit dashboardin omasta työstä. Asetukset näyttää sen osoitteen. Asetus säilytetään, joten koontiversio, joka viedään sellaisen päälle, jossa se on päällä, käynnistyy se päällä; siinä ei ole salasanaa, joten kuka tahansa verkossa voi ohjata dashboardia, kun se on päällä.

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

Kun koontiversio on tehty, ADK:n kansiosta:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Se tulostaa dashboardin lokia sitä mukaa kuin sitä kirjoitetaan ja pysäyttää xenian annettujen sekuntien jälkeen. Dashboard lukee pakettinsa konsolin funktioilla, joita xenia-edgen vanhemmissa versioissa ei ole, joten käytä ajantasaista versiota. Järjestelmäasetukset ei voi lukea konsolin asetuksia siellä.

Xenia antaa käynnistämälleen nimikkeelle oman aseman, joten dashboard ei voi tietää, mistä se toimii, ja xenian kiintolevyllä on vain sen `Content`-kansio. Jotta dashboard säilyttäisi asetuksensa, kirjastonsa ja kuvansa, kopioi paketti kansioon `Content\Silverdash360` xenian sisältökansiossa ja aja se sieltä: dashboard löytää itsensä polusta `/Hdd1/Content/Silverdash360` ja säilyttää tietonsa vieressään olevassa kansiossa `Data`. Poista `Data`, kun haluat aloittaa kuin uudessa asennuksessa.

### Kuvakaappaukset ohjeisiin { #screenshots-for-the-docs }

`tools/docs_screenshots.py` ottaa ohjeiden kuvakaappaukset käynnissä olevasta dashboardista, jonka virheenkorjauspalvelin on päällä, konsolilla tai xeniassa, kieli kerrallaan. `--test-library` täyttää hyllyt niitä varten testikirjaston nimikkeillä:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Englanninkieliset ovat `docs/images/<name>.webp`, muut `<name>.<language>.webp`, ja ohjeiden sillä kielellä olevat sivut näyttävät ne ([Ohjeiden kääntäminen](translating.md#translating-the-docs)).

### Testikirjasto { #the-test-library }

Jotta käyttöliittymää voi kokeilla minkä kokoisella kirjastolla tahansa siellä, missä on asennettuna vähän, kuten xeniassa, on olemassa testikirjasto: keksittyjä paketteja oikeille nimikkeille, näytettyinä konsolin omien rinnalla. Hyllyt, suodattimet, haku, tallennustila ja nimikesivut kohtelevat niitä oikeina paketteina, ja niiden kansikuvat ja tiedot tulevat x360db:stä ja xdb:stä title ID:n mukaan, kuten minkä tahansa nimikkeen. Mitään niistä ei ole asemalla, joten yhden käynnistäminen vain kertoo sen olevan testikirjastossa, eikä niitä säilytetä kirjaston välimuistissa.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Se tarvitsee tiedoston `tests/library/TestLibrary.tsv` kopioituna `default.xex`:n viereen, koska paketeissa sitä ei ole. Virheenkorjauspalvelimen `library.test` ottaa, montako nimikettä kutakin lajia: Xbox 360 -pelit, Arcade, Indie ja XNA, alkuperäisen Xboxin pelit ja sovellukset, tässä enintään 50 kutakin, tai `all` kaikille, noin 7 000, tai `off`. `library.test` lukee kirjaston heti uudelleen. Xeniassa pidä se noin 300:ssa kutakin lajia: suuremmalla määrällä xenia pysähtyy virheeseen "Overflowed stackpoints" kirjastoa luettaessa, mitä konsoli ei tee (se näyttää 1 000 kutakin lajia, noin 3 800 nimikettä, omiensa rinnalla). Ensimmäisillä 12 pelillä on kullakin lisäosa, pelin päivitys ja tallennus nimikesivun sisältöä varten. Ne ovat omalla tallennuslaitteellaan, **Testikirjasto** hyllyjen asetuksissa.

Nimikkeet ovat tiedostossa `tests/library/TestLibrary.tsv`, jonka `tools/test_library.py` tekee: Xbox 360 -pelit x360db:n tiedostosta `games.json`, alkuperäisen Xboxin pelit xdb:stä ja sovellukset puretusta sovellusvedoksesta (`--apps <folder>`, jokaisen sovelluksen kansio `default.xex`:ineen, luettuna xextoolilla). Suorita se uudelleen saattaaksesi nimikkeet ajan tasalle.

Kirjataksesi profiilin sisään heti alussa käynnistä xenia valitsimella `--logged_profile_slot_0_xuid=<offline XUID>`; xenia säilyttää sille annetut liput asetuksissaan, joten tyhjennä se rivi sieltä käynnistääksesi taas kenenkään olematta kirjautuneena. Sisään- ja uloskirjautuminen dashboardin ollessa käynnissä tapahtuu xenian Profile-valikosta.

Virheenkorjauspalvelinta ja FTP-palvelinta varten käynnistä xenia valitsimella `--systemlink_transport=off`, jos siinä on se: muuten xenian System Link -emulointi kuljettaa dashboardin socketit, eikä mikään kuuntele PC:llä. Xenia siirtää portin 21 porttiin 10021, ja kiintolevyllä on siellä vain sen `Content`-kansio.

## Miten se toimii { #how-it-works }

Kaikki on C#:ta. Konsolin omia funktioita kutsutaan `DllImport`illa ordinaalin mukaan, ja rakenteet välitetään kiinnitettyinä big-endian-puskureina: `NativeBuffer` ja `BigEndian` kansiossa `Common/`. Se, mikä konsolissa on yhteistä mille tahansa sovellukselle, eli näyttö, ohjaimet, opas, ruuturuudukot, näyttönäppäimistö ja mediasoitin, on Xbox360ADK:sta.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

Kirjasto luetaan samalla tavalla kuin konsolin dashboard sen lukee:

1. **Sisältö**: `XamContentAggregateCreateEnumerator` jokaisen nimikkeen yli, yhteiselle sisällölle ja kirjautuneelle profiilille, ja se palauttaa 0x200-tavuisia `XCONTENT_DATA_INTERNAL`-tietueita: kaikista tyypeistä ensimmäisellä käynnistyksellä tai täydessä päivityksessä, muuten pelejä ja sovelluksia käynnistävistä tyypeistä (katso alla).
2. **Metatiedot**: `XamContentGetMetaDataInternal` paketeittain nimille, kuvaukselle, julkaisijalle, versiolle, koolle ja pikkukuville.
3. **Profiili**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pelaajakortille, `XamUserCreateTitlesPlayedEnumerator` ja `XamUserCreateAchievementEnumerator` sekä `XamReadTile` pelien ruuduille ja pelaajakuville.
4. **Käynnistäminen**: `XamContentLaunchImageInternalEx` paketin tietueella sen jälkeen, kun on tarkistettu, ettei se ole osittain ladattu tai vioittunut. Apps- tai Games-kansion suoritettava tiedosto käynnistyy funktiolla `XamLoaderLaunchTitleEx` liput 0, ja sen kansio on D:-asema.
5. **FTP**: .NETin estävät `Socket`it (`Services/NetSockets.cs`, xsdk:n sockettien kautta konsolin Winsockin päällä) omissa säikeissään, jokainen odotus enintään 250 ms:n `Poll`, jotta socketin sulkeminen pysäyttää sen, ja kernelin tiedostokutsut asemien laitepoluissa.

`LibraryCache` säilyttää tietueet ja otsakkeiden metatiedot `Data`-kansiossa siinä kansiossa, johon dashboard on asennettu: konsolin paketit sekä Apps- ja Games-kansioiden suoritettavat tiedostot, samat kenen tahansa ollessa kirjautuneena, tiedostossa `library.bin`, ja kunkin profiilin omat paketit (sen tallennukset ja teemat) tiedostossa `Profiles\<offline XUID>.bin`. Paketti kuuluu profiilille, kun profiilin luettelointi löysi sen, sanoipa sen tietueen XUID mitä tahansa. Käynnistyksessä tallennettu kirjasto näytetään ensin, konsolin paketit kirjautuneen profiilin pakettien kanssa. Sitten vain pelejä ja sovelluksia käynnistävät tyypit, levyasennukset ja teemat mukaan lukien, luetellaan uudelleen: konsolilla jokainen lueteltu tyyppi maksaa yli 2 s, vaikka paketteja olisi vähän, sekä noin 16 ms pakettia kohden, ja niitä on muutama sata tuhansista. Yhdeksän tyyppiä luetellaan yhtä aikaa, kukin omassa säikeessään, koska konsolin luetteloinnit limittyvät: 25 s peräkkäin, 13 s yhtä aikaa (virheenkorjauspalvelimen `library.types` ajastaa molemmat). Lisäosat, tallennukset, avatar-esineet, videot ja muut pysyvät tallennettuina; nimikkeen sivu luettelee uudelleen kyseisen nimikkeen paketit (sovellusta sisältävä lisäosa, kuten Air Band, säilyttää siitä löydetyn), ja **Päivitä kirjasto** asetuksissa luettelee kaiken. Vain niiden pakettien otsakkeet luetaan, joita tiedostot eivät tunne. Kun kukaan ei ole kirjautunut, näytetään vain konsolin paketit. Kun profiili kirjautuu sisään tai ulos oppaasta, vain profiilin osa muuttuu: uuden profiilin tiedosto ja luettelointi luetaan, nimikkeet, joihin se ja vanha profiili koskevat, rakennetaan uudelleen (tai kopioidaan, kun vain niiden pelitilastot ja tallennukset muuttuvat), ja konsolin paketit pysyvät ennallaan. Päivityksen aikana tapahtuva sisäänkirjautuminen keskeyttää päivityksen, kunnes profiili näytetään. Virheenkorjauspalvelimen `library.profile` ajastaa sen vaihe vaiheelta ja tarkistaa sen koko rakentamista vasten. Kirjaston, kuvien ja Marketplacen lukeminen keskeytyy, kun käyttäjä liikkuu (`UiIdle`), ja tallennus kirjoitetaan uuteen tiedostoon ennen kuin vanha korvataan, joten pelin käynnistäminen kesken ei hukkaa sitä.

**Teemat**: käytössä oleva teema säilytetään profiileittain kansiossa `Data\CurrentTheme\<offline XUID>`: sen taustakuvat ja ensimmäisestä lasketut värit, ja `theme.txt` nimeää teeman (`package:<title>/<file>` tai `builtin:<n>`). Käynnistys lukee vain profiilin teemavalinnan; kun se nimeää säilytetyn teeman, taustakuvat ja värit tulevat sieltä liittämättä pakettia tai ottamatta näytettä taustakuvasta uudelleen. Teematiedostot eivät muutu, joten vain nimeä verrataan. Sisäänrakennettujen teemojen luettelo luetaan DashPackista (konsolilla `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) vain, kun teemavalitsin tarvitsee sitä. Xbox Dashboardissa tehty kuvateema säilyttää taustakuvansa raakapikseleinä JPEGin sijaan: ` RGB`, leveys ja korkeus big-endian-sanoina, sitten punaiset, vihreät ja siniset tavut rivi kerrallaan; `WallpaperImage` muuntaa ne taustalla `WriteableBitmap`in pikseleiksi. Valittu teema on myös profiilikohtainen, ja kenenkään kirjautumattoman oma, tiedostossa `Data\ThemeChoice\<offline XUID or Nobody>.txt`; profiili ilman valintaa seuraa Xbox Dashboardin teemaa, joka kenenkään kirjautumattoman tilassa on Silverdashin oma ulkoasu. Editorin teemat säilytetään profiileittain kansiossa `Data\CustomTheme` ja kaikille tallennettuina kansiossa `Data\SavedThemes`.

**Media**: musiikki ja videot toistetaan ADK:n `MediaPlayer`illa (FFmpeg tiedostossa `adkmedia.dll`, joka ladataan, kun jotain toistetaan ensimmäisen kerran), ja se avaa aseman tiedoston sen laitepolulla ja mediapalvelimen tiedoston sen URL:llä. `LocalMediaServer`, itse konsolilla toimiva HTTP-palvelin (portti 4602, jokaisessa URL:ssä avain, joka keksitään jokaisella käynnistyksellä), tarjoaa kuvat ja lisäosien välittämät suoratoistot. Mediapalvelimet löydetään SSDP-haulla ja selataan niiden ContentDirectoryn kautta; `tests/dlna_server.py` on pieni palvelin sen kokeilemiseen.

**Kuvat** (`Services/MarketplaceArt.cs`): kansikuva, tausta, banneri ja ruutu tulevat ensin [x360db:stä](https://github.com/xenia-manager/x360db), sen omista kopioista GitHub Pagesissa (`titles/<title ID>/artwork/`; alkuperäisen Xboxin pelin kuvat sen Xbox Originals -julkaisun alla, kuten Marketplacessa), säilytettyinä nimellä `Data\Art\<title ID>\x360db-<file>`, sille, mitä ei ole jo säilytetty Marketplacesta (sieltä säilytetyt kuvat pysyvät). Alkuperäisen Xboxin pelin kansikuva, jota x360db:ssä ei ole, tulee [xdb:stä](https://github.com/xemu-project/xdb), sen kannen 256 × 365 -pikkukuva (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, joten 4D530002 on `MS/002`), pelin oman ID:n alle, säilytettynä nimellä `xdb-boxartlg.jpg`; ilman niitä, ja kuvakaappauksille, Xbox Marketplacesta (`download.xbox.com` ja katalogi HTTP:n kautta). Nimikkeen tiedot (nimi, kuvaus, lajityyppi, kehittäjä, julkaisija ja julkaisupäivä) tulevat myös x360db:n tiedostosta `info.json`, säilytettynä nimellä `x360db-info.json`, ja katalogista vain nimikkeelle, jota x360db:ssä ei ole. HTTPS kulkee .NETin `HttpClient`in kautta (`Compat/Https.cs`), TLS tulee `default.xex`:ssä olevasta OpenSSL:stä ja Mozillan juurivarmenteet ovat tiedostossa `ssl\cert.pem`. Tiedosto, jota lähteellä ei ole, jättää `.missing`-merkin, ja sitä kysytään uudelleen 7 päivän kuluttua, ja lähde, jota ei tavoiteta, jätetään 2 minuutiksi pitämättä toista lähdettä odottamassa. Virheenkorjauspalvelimen `net.https <url>` tekee pyynnön samalla tavalla.

**Järjestelmäasetukset** (`Services/ConsoleSettings.cs`): Xbox Dashboardin konsoliasetukset (dash 2.0.17559) luettuina ja kirjoitettuina samoin kuin se tekee: XConfig-asetukset funktioilla `ExGetXConfigSetting`/`ExSetXConfigSetting` (käyttäjäluokka 3, Xbox-luokka 7), näytönohjaimen valinnat (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` ja järjestelmäohjain kaukosäätimelle. Verkkoasetukset (`Services/NetworkSettings.cs`, `Native/XNet.cs`) kulkevat xamin verkkomäärityksen kautta (`XnpLoadConfigParams`/`XnpSaveConfigParams`, sitten `XnpConfig`; xam säilyttää sen salattuna XConfigin luokassa 5) ja langattoman sovittimen valintojen kautta (`XNetGetOpt`/`XNetSetOpt`); Verkon tilastot mittaa konsolin socketeilla UDP-kaiun osoitteeseen `x1ds.xboxlive.com:3074`, lähetyksen palvelimeen `networktest.xboxlive.com` ja HTTP-latauksen palvelimelta `speedtest.xboxlive.com`, kuten Xbox Dashboard tekee. Järjestelmätiedot (`Services/SystemInfo.cs`) lukee sarjanumeron ja konsolin tunnuksen funktioilla `XeKeysGetKey`/`XeKeysGetConsoleID`, kernelin versiot sen exporteista ja tukikoodit samoin kuin Xbox Dashboard ne muodostaa, paitsi E ja P: `XamPackageManagerGetAuthoritativeManifestVersion` kaataa konsolin, kun sovellus kutsuu sitä, joten ne kaksi jätetään pois. HDMI- tai DVI-näytölle tarkkuusluettelo lisää tilat, jotka `VdEnumerateVideoModes` antaa, ja kun niitä ei voi luetella, näytetään sen sijaan HDTV-luettelo. Tarkkuus kirjataan funktiolla `VdSetDisplayModeOverride`, ja `VdSetDisplayMode` asettaa sitten ulostulon tilaan, jonka asetukset ja ohitus antavat. Kernel unohtaa ohituksen, kun nimike päättyy, ja päättelee tilan pelkistä asetuksista, ja HDMI:llä ne antavat vain 60 Hz:n tiloja; siksi tila, jota ne eivät anna (576p, 720p tai 1080p 50 Hz:llä tai kokeiltava ajoitus), säilytetään tiedostossa `Data\display-mode.txt` ja asetetaan uudelleen jokaisella käynnistyksellä ennen näytön avaamista (`Services/DisplayModes.cs`), ja se hylätään, kun kaapeli vaihtuu. Sen luettelot, 83 aikavyöhykettä, 42 aluetta ja kieliluettelot, ovat tiedostossa `ConsoleSettingsTables.cs`. Silverdash360 käynnistyy sitten uudelleen avatakseen näyttönsä uudessa koossa, ja tarkkuuden kohdalla se säilyttää vanhan tiedostossa `Data\display-trial.txt` palautettavaksi, ellei käynnistystä uudella tarkkuudella vahvisteta 10 sekunnin kuluessa. Kun se käynnistetään uudelleen asetussivulta, se palaa sille sivulle Asetukset-osion ja Järjestelmäasetusten kautta (`Data\settings-return.txt`), joten B palaa samaa reittiä. Järjestelmäohjaimen asetuskomennot (Kaukosäätimen 0x95) lähetetään ilman vastauspuskuria: `HalSendSMCMessage` odottaa vastausta kernel lukittuna, eivätkä ne lähetä vastausta. Virheenkorjauspalvelimen `xconfig.get <category> <setting> <size>` ja `xconfig.av` lukevat niitä. `display.state` antaa ulostulon tilan, kaapelin, videoliput ja tilat, jotka näyttö ottaa vastaan; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` asettaa minkä tahansa tilan, jolle kernelillä on ajoitus sillä taajuudella, kuten Näyttö-asetukset tekevät (tarkkuusasetus ja kaapelin ajoitus, 0x2B), kertoo, antavatko pelkät asetukset sen, ottaa sen käyttöön ja käynnistyy uudelleen (valitsimella `test` vain kysyy); `display.state` näyttää voimassa olevan ohituksen; `display.regs <index> [count]` lukee näytönohjaimen rekisterejä; `display.clear` poistaa ohituksen ja tallennetun tilan.

**Päivitykset**: uusin julkaisu tulee GitHubin API:sta HTTPS:n kautta taustasäikeessä, ja sen `Silverdash360-Xbox360-<version>.zip` ladataan kansioon `_release` dashboardin kansiossa, tarkistetaan julkaisun kokoa ja SHA-256:ta vasten ja puretaan siellä. Sitten jokainen tiedosto siirretään paikalleen nimeämällä se uudelleen, ja sen korvaama siirretään kansioon `bak` (järjestelmä sallii sen käytössä olevalle tiedostolle) yhdessä niiden DLL-tiedostojen kanssa, joita uuden version `files.txt` ei nimeä, koska konsolin runtime lataa jokaisen kansiossa olevan DLL:n; epäonnistuminen palauttaa vanhat. Sen jälkeen dashboard käynnistyy uudelleen. Virheenkorjauspalvelimen `update.check`, `update.verify` ja `update.install` testaavat sitä.

## Laajentaminen { #extending-it }

- **Toinen ulkoasu**: toteuta `IDashboardShell` ja lisää se kutsulla `ShellRegistry.Register` jollakin tunnuksella; asetus `Shell` valitsee sen seuraavalla käynnistyksellä (jos tunnusta ei tunneta, hub käynnistyy). Ulkoasulla on kotisivunsa ja mahdolliset omat sivunsa, ja se nimeää osionsa tunnuksilla virheenkorjauspalvelinta ja `ShellFlows`ia varten; se piirtää kansion `Lists/` luettelot omalla tavallaan ja avaa yhteiset sivut `DashboardContext`in kautta. Tee `ShellFlows` ja kerro, milloin kotisivu näytetään ja milloin siltä poistutaan, jotta tervetulonäyttö, näyttökokeilu ja päivitykset tarjotaan kuten hubissa. Ulkoasun voi koota myös erikseen lisäosana: yksi assembly kansiossa `Shells\` `default.xex`:n vieressä, siinä `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, ja viittaus Silverdashin koontiversioon kopioimatta sitä (repositorio Silverdash360-Blades on sellainen). Asetukset tarjoaa silloin kohdan "Dashboardin tyyli"; tiedosto nimeltä `shell-hub` `default.xex`:n vieressä käynnistää hubin, sanoipa asetus mitä tahansa.
- **Uusi hubin osio**: toteuta `IDashboardModule` (tai johda luokasta `DashboardModule`) ja lisää se `ModuleRegistry`yn, tai kutsu `ModuleRegistry.Register` ennen kuin hub näytetään. Osio antaa näkymän, otsikon, järjestyksen ja selitteen ja luovuttaa ristiohjaimen vasemman ja oikean reunan hubille `ForwardEdges`illa.
- **Uusi perusasetus**: lisää `BasicSetting` luetteloon `BasicSettings.All`, ja `Since` yhtä suurempi kuin uusimmalla. Asetukset näyttää sen, ja tervetulonäyttö avautuu kerran sen tuovan päivityksen jälkeen, ja se on merkitty uudeksi.
- **Useampien sovellusten erottaminen peleistä**: lisää `ITitleClassifier` luetteloon `Library.Classifiers`. Luokittelijoilta kysytään järjestyksessä, ja ensimmäinen vastaus voittaa.
- **Toinen sisältölähde**: toteuta `IContentSource`, esimerkiksi pakettien luettelemiseksi verkkojaosta, ja välitä se `Library`lle.
- **Uusi näkymä nimikkeisiin**: ADK:n `TileGrid` ottaa minkä tahansa `ITileTemplate`n. Sen `RowTemplate` tekee rivejä `RowData`-kuvauksesta, ja täkäläinen `CoverTileTemplate` tekee kansia.
