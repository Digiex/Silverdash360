# Ontwikkeling { #development }

Silverdash360 is C# en XAML voor het Silverlight-platform van de Xbox 360, gebouwd met de SDK van [Silverlight360](https://github.com/Digiex/Silverlight360).

## Bouwen { #building }

Je hebt nodig wat Silverlight360 nodig heeft (zie de [handleiding om te beginnen](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) ervan), waaronder een runtimeprofiel (zie [De runtime](#the-runtime)). Eerst, eenmalig na het klonen, in PowerShell:

```powershell
.\tools\Configure.ps1
```

Het vindt Silverlight360: `-Sdk <folder>`, de omgevingsvariabele `SILVERLIGHT360`, de laatste configuratie, of een kloon `Silverlight360` naast deze repository; als er geen is, biedt het aan om die daar te klonen (`-CloneSdk` zonder te vragen). Daarna voert het de eigen `tools\Configure.ps1` van Silverlight360 uit, die MSBuild, de Silverlight 3 SDK en het runtimeprofiel controleert, XboxNGen ophaalt en xenia-edge vindt (of aanbiedt het te downloaden); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` en `-NonInteractive` gaan daarnaartoe. Daarna downloadt het de release van [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), die het pakket nodig heeft voor HTTPS, controleert die tegen de SHA-256 ervan en pakt die uit in `lib\Silverlight360.Https` (git negeert het). Als laatste controleert het wat de andere tools van deze repository nodig hebben, allemaal optioneel, want bouwen heeft er niets van nodig: Python 3.7 of later voor `tools\deploy.py`, `tools\screenshot.py` en de tests, de GitHub CLI voor `tools\Release.ps1` en MkDocs voor de documentatie. Wat het heeft gevonden, gaat naar `config.json` (git negeert het), zodat de andere tools geen `-Sdk` nodig hebben; `.\tools\Configure.ps1 -Show` drukt het af. Voer het opnieuw uit nadat je iets hebt geïnstalleerd dat het als ontbrekend meldt, of om XboxNGen bij te werken.

Daarna:

```powershell
.\tools\Build.ps1 -Debug
```

Elke build is een van twee:

- `-Debug` start met de debugserver aan (zie hieronder) en komt in `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` en de tests gebruiken die.
- `-Release` start met de debugserver uit, tot Instellingen > **Debugserver** hem aanzet, en komt in `src\Silverdash360\bin\Release\xbox\`. Builds voor anderen zijn deze. `tools\Run.ps1 -Release` draait die.

Beide compileren `Silverdash360.dll` tot een native image, `Silverdash360.ni.dll`, met [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (zoals `Build-XboxApp.ps1` van de SDK standaard doet; zie de pagina [native images](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) ervan), zodat de code van het dashboard gecompileerd draait in plaats van via de IL-interpreter van de runtime: op een console draaien de benchmarks ervan tientallen tot honderden keren sneller. Daarvoor draait [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b of later), het exemplaar dat `tools\Configure.ps1` heeft ingericht, een minuut of zo, en dat kan niet terwijl er een andere xenia-edge draait. `-NoNGen` bouwt zonder de image, sneller; dat pakket draait geïnterpreteerd. De image is niet ondertekend, wat de consoles waarop Silverdash360 draait toestaan.

Een image is gebonden aan precies de `Silverdash360.dll` waaruit hij is gemaakt: een image die naast een nieuwere `Silverdash360.dll` is blijven staan, stopt de runtime bij het starten. Een build heeft altijd een passende image of geen, en `tools\deploy.py`, `tools\Run.ps1 -Install` en de update in de app wijzigen de naam van een geïnstalleerde image of verwijderen hem als wat ze plaatsen er geen heeft. Instellingen toont **XboxNGen** zolang de image is geladen, zoals de licentie van XboxNGen vraagt.

`-AppOnly` schrijft alleen de eigen bestanden van Silverdash360, zonder de runtime maar met de native image, naar `bin\<Debug|Release>\app\`. De image wordt eerst in het hele pakket gemaakt, dat in `bin\<Debug|Release>\xbox\` blijft, en past alleen bij een runtime die is gemaakt uit dezelfde donor-app als het profiel van de SDK (die van Plex, zoals die van het basispakket); `-NoNGen` laat hem weg. `-Sdk` kiest een andere SDK dan die `Configure.ps1` heeft gevonden, zoals de omgevingsvariabele `SILVERLIGHT360` doet.

Het pakket draait als de titel waar het runtimeprofiel van de SDK vandaan komt (standaard Plex), dus het wordt gestart zoals die app. De debugserver luistert op poort 4601 zonder wachtwoord, en daarom laten Release-builds hem uit: hem aanzetten laat iedereen op het netwerk het dashboard bedienen.

## De runtime { #the-runtime }

Silverdash360 draait op het Silverlight-platform waarmee de eigen apps van de console werden geleverd: de runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` en de rest) en de framework-assembly's ervan. Ze zijn van Microsoft en van de donor-app, dus GitHub-releases hebben alleen de eigen bestanden van Silverdash360, en gebruikers krijgen de runtime met het basispakket uit de [Digiex-thread](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (zie [Installeren](install.md)). Om Silverdash360 te bouwen, of om het basispakket te maken, maak je de runtime zelf uit de uitgepakte Plex-app voor de Xbox 360, versie 0.0.0.7; de [handleiding om te beginnen van Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) zegt waar je die vandaan haalt en hoe je die uitpakt. In PowerShell in de map van Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

De runtime is de map `runtime\plex-2015\package` die het maakt, eenmalig voor elke versie van Silverdash360. Een build zet die en de bestanden van Silverdash360 samen; dat doet ook het kopiëren van de bestanden uit een release-zip over een kopie van die map. De `default.xex` van het pakket is die van het platform, gewijzigd om de titel van de donor-app te laten vallen, dus hij start alleen op een console die homebrew draait.

## Releases { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` maakt een Release-build van de eigen bestanden van Silverdash360 (`Build.ps1 -Release -AppOnly`, de bestanden die `XboxAppOnly` van de SDK noemt), zet ze in een zip met een `INSTALL.txt`, en publiceert de zip op GitHub Releases met de commits sinds de laatste release als notities. De zip heeft geen `default.xex`, runtime of framework-assembly's, en ook geen images daarvan: die zijn van Microsoft en van de donor-app, en het script stopt als er een in zit, dus wie hem installeert, legt hem over het basispakket of een eigen runtimeprofiel.

De zip heeft altijd ook de native image van zijn `Silverdash360.dll`, die de build in het hele Release-pakket maakt, en `NativeImage.txt`, de runtime waartegen de image is gemaakt: elk van de native images van de runtime en `xcoreclr.dll`, met de grootte. De runtime van het basispakket is die runtime (die van Plex). De update in de app installeert de image alleen als de bestanden in de map van het dashboard overeenkomen met de vastlegging; anders laat hij de image weg en draait het dashboard geïnterpreteerd. `INSTALL.txt` zegt dat je hem met de hand weglaat over een andere runtime.

Elke release heeft een hogere versie dan de vorige, getagd `v<version>`. Dat is `Silverdash360Version` in `Silverdash360.csproj` als die hoger is dan die van de vorige release, zodat een minor- of majorversie met de hand kan worden ingesteld; anders verhoogt het script het patchnummer van de vorige release (of het deel dat `-Bump Minor` of `-Bump Major` noemt). Een nieuwe versie wordt in het projectbestand gecommit en die commit gepusht, zodat de release daarvan wordt gebouwd en getagd; alles daarvoor moet al gecommit en gepusht zijn. De titel van de release heeft het buildnummer dat de instellingen tonen. Het script heeft de GitHub CLI (`gh`) nodig, aangemeld. `-DryRun` toont de versie, bouwt de zip en toont de notities, zonder te committen, pushen of publiceren. `-Highlight 'Huge performance improvements'` zet regels bovenaan de notities, boven de commits; het updatescherm toont de eerste regels van de notities. `-NotesFile <file>` gebruikt een Markdown-bestand met notities die voor de gebruikers van het dashboard zijn geschreven in plaats van de commits; het updatescherm toont de eerste 12 regels ervan als platte tekst, dus zet wat het belangrijkst is eerst, een regel per punt.

`.\tools\Release.ps1 -Console` maakt het basispakket dat de [Digiex-thread](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) aanbiedt, en brengt niets uit: het hele Release-pakket, runtime inbegrepen, in een map `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) om naar de console te kopiëren. Het bevat de bestanden van de donor-app en van Microsoft, dus het wordt op Digiex geplaatst in plaats van op GitHub. Naast de map heeft het `install_updates.cmd` en `install_updates.command` (`tools\package`), die de nieuwste GitHub-release downloaden en de bestanden ervan in de map zetten zoals de eigen update van het dashboard doet: gecontroleerd tegen de SHA-256 van GitHub, zonder `INSTALL.txt`, en zonder de native images over een andere runtime dan `NativeImage.txt` noemt.

## De documentatie { #the-documentation }

Deze site is de map `docs`, gebouwd met [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Een push naar `master` die hem wijzigt, publiceert hem op GitHub Pages (`.github/workflows/docs.yml`). Om hem te bekijken:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Debugserver en tests { #debug-server-and-tests }

Zolang de debugserver aan staat (vanaf de start in een Debug-build; in een Release-build zodra Instellingen > **Debugserver** hem aanzet), neemt hij opdrachten aan op TCP-poort 4601, een regel per opdracht, en antwoordt hij met een regel JSON: wat de bibliotheek bevat, direct aangeroepen functies van de console, geheugen, het logboek, wat er op het scherm staat, knopdrukken, framerates en benchmarks van het eigen werk van het dashboard. De instellingen tonen het adres ervan. De instelling wordt bewaard, dus een build die wordt geplaatst over een build waarin hij aan staat, start met hem aan; hij heeft geen wachtwoord, dus iedereen op het netwerk kan het dashboard bedienen zolang hij aan staat.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

De eerste voert de API-, functionele en prestatietests uit tegen de console en kan de prestaties vergelijken met een eerdere keer; de tweede is een shell om opdrachten te typen. Zie [tests/README.md](../tests/README.md) voor de opdrachten, het protocol en het toevoegen van tests.

Om een nieuwe build op de console te zetten en te starten, via de eigen FTP-server van het dashboard en de debugserver:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Het vindt waar het dashboard vandaan draait (anders `/Hdd1/Apps/Silverdash360`), uploadt alleen de gewijzigde bestanden, start de nieuwe build via een tussenmap zodat er geen draaiend bestand wordt overschreven, controleert of hij is opgekomen, en voert de tests uit die na `--` zijn opgegeven. Zie [Een build plaatsen](../tests/README.md#deploying-a-build).

## Draaien in xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` geeft xenia een eigen contentmap, zodat het dashboard kan worden uitgeprobeerd met een bekende set pakketten zonder die van xenia aan te raken (zie [Testen in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Het dashboard heeft de XAM-functies hieronder nodig, die xenia-edge nog niet heeft; ze staan op de branch `pr-dashboard-content`, om aan xenia-edge voor te stellen.

| Functie | Waarvoor het dashboard hem gebruikt |
|---|---|
| `XamContentAggregateCreateEnumerator` | Elk pakket van elke titel, zoals het dashboard van de console ze weergeeft |
| `XamContentGetMetaDataInternal` | De namen, beschrijving en afbeeldingen uit de header van een pakket |
| `XamContentLaunchImageInternalEx` | Een pakket starten |

De harde schijf van xenia heeft alleen zijn map `Content`, dus een build die vanuit `bin\Debug\xbox` draait, kan zijn bibliotheek, afbeeldingen en logboeken niet opslaan. Om die wel te laten opslaan, installeer je hem onder de contentmap: `-Install` kopieert de build naar `<ContentRoot>\Silverdash360` en draait hem van daaruit, waar het dashboard zichzelf vindt als `/Hdd1/Content/Silverdash360` en zijn gegevens in `Data` ernaast bewaart. `-Fresh` verwijdert eerst die `Data`, als bij een nieuwe installatie.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Schermafbeeldingen voor de documentatie { #screenshots-for-the-docs }

`tools/docs_screenshots.py` maakt de schermafbeeldingen voor de documentatie van een draaiend dashboard; `tools/Screenshots.ps1` doet het in xenia, een taal tegelijk, als een console die is ingesteld op die taal en een land waar die wordt gesproken, met de titels van de testbibliotheek:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Engelse zijn `docs/images/<name>.webp`, andere `<name>.<language>.webp`, die de pagina's van de documentatie in die taal tonen ([De documentatie vertalen](translating.md#translating-the-docs)).

### De testbibliotheek { #the-test-library }

Om de UI uit te proberen met een bibliotheek van elke grootte waar weinig is geïnstalleerd, zoals in xenia, hebben Debug-builds een testbibliotheek: verzonnen pakketten voor echte titels, weergegeven naast die van de console. De planken, filters, zoeken, opslag en titelpagina's behandelen ze als echte pakketten, en hun hoesjes en gegevens komen uit x360db en xdb op titel-ID, zoals die van elke titel. Niets ervan staat op een station, dus er een starten zegt alleen dat hij in de testbibliotheek staat, en ze worden niet in de cache van de bibliotheek bewaard.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (of `library.test` van de debugserver, ook op een console) neemt hoeveel titels van elke soort: Xbox 360-games, Arcade, Indie en XNA, games van de originele Xbox en apps, hier tot 50 elk, of `all` voor allemaal, ongeveer 7.000, of `off`. `library.test` leest de bibliotheek meteen opnieuw. Houd het in xenia bij 300 of zo van elke soort: met meer stopt xenia met "Overflowed stackpoints" terwijl de bibliotheek wordt gelezen, wat een console niet doet (die toont 1.000 van elke soort, ongeveer 3.800 titels, naast zijn eigen). De eerste 12 games hebben elk een uitbreiding, een titelupdate en een opgeslagen game, voor de inhoud van de titelpagina. Ze staan op een eigen opslagapparaat, **Testbibliotheek** in de opties van de planken.

De titels zijn `tests/library/TestLibrary.tsv`, dat `tools/test_library.py` maakt: de Xbox 360-games uit `games.json` van x360db, de games van de originele Xbox uit xdb, en de apps uit een uitgepakte dump van apps (`--apps <folder>`, de map van elke app met zijn `default.xex`, gelezen met xextool). Voer het opnieuw uit om de titels bij te werken.

Om bij de start een profiel aan te melden, geef je `--logged_profile_slot_0_xuid=<offline XUID>` mee in `-ExtraArgs`; xenia bewaart de vlaggen die het krijgt in zijn configuratie, dus wis die regel daar om weer te starten zonder dat er iemand is aangemeld. Aan- en afmelden terwijl het dashboard draait, gaat via het menu Profile van xenia.

Het dashboard schrijft wat het doet naar het logboek van xenia als `(DbgPrint) [Silverdash] ...`. Draai voor de FTP-server met `--systemlink_transport=off` (bijvoorbeeld `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): anders draagt de System Link-emulatie van xenia de sockets van het dashboard en luistert er niets op de pc. xenia verplaatst poort 21 naar 10021, en de harde schijf heeft daar alleen zijn map `Content`.

## Hoe het werkt { #how-it-works }

Alles is C#. De eigen functies van de console worden aangeroepen met `DllImport` op ordinaal, met structuren die worden doorgegeven als vastgezette big-endian buffers: `NativeBuffer` en `BigEndian`, uit de gemeenschappelijke bibliotheek van Silverlight360, Silverlight360.Common ([de documentatie ervan](https://digiex.github.io/Silverlight360/common-library/)), waarnaar de build van de SDK verwijst en die hij naast `Silverdash360.dll` verpakt, met een eigen native image.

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

De bibliotheek wordt gelezen zoals het dashboard van de console hem leest:

1. **Content**: `XamContentAggregateCreateEnumerator` over elke titel, voor gemeenschappelijke content en voor het aangemelde profiel, die records `XCONTENT_DATA_INTERNAL` van 0x200 bytes teruggeeft: van elk type bij een eerste start of een volledige vernieuwing, anders van de typen die games en apps starten (zie hieronder).
2. **Metadata**: `XamContentGetMetaDataInternal` per pakket, voor namen, beschrijving, uitgever, versie, grootte en miniaturen.
3. **Profiel**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` voor de gamercard, `XamUserCreateTitlesPlayedEnumerator` en `XamUserCreateAchievementEnumerator`, en `XamReadTile` voor gametegels en gamerafbeeldingen.
4. **Starten**: `XamContentLaunchImageInternalEx` met het record van het pakket, na controle dat het niet deels gedownload of beschadigd is. Een uitvoerbaar bestand uit een map Apps of Games start met `XamLoaderLaunchTitleEx` en vlaggen 0, met zijn map als station D:.
5. **FTP**: de Winsock van de console (`Socket`: `Services/NetSockets.cs`) op eigen threads, en de bestandsaanroepen van de kernel op de apparaatpaden van de stations.

`LibraryCache` bewaart de records en de metadata uit de headers in de map `Data` van de map waarin het dashboard is geïnstalleerd: de pakketten van de console en de uitvoerbare bestanden in Apps en Games, hetzelfde wie er ook is aangemeld, in `library.bin`, en de eigen pakketten van elk profiel (de opgeslagen games en thema's ervan) in `Profiles\<offline XUID>.bin`. Een pakket is van het profiel als de enumeratie van het profiel het heeft gevonden, wat de XUID in het record ook zegt. Bij een start wordt eerst de opgeslagen bibliotheek getoond, de pakketten van de console met die van het aangemelde profiel. Daarna worden alleen de typen die games en apps starten, met discinstallaties en thema's, opnieuw opgesomd: op een console kost elk opgesomd type meer dan 2 s hoe weinig pakketten het ook heeft, plus ongeveer 16 ms per pakket, en dat zijn er een paar honderd van de duizenden. De negen typen worden tegelijk opgesomd, elk op een thread, omdat de opsommingen van de console overlappen: 25 s na elkaar, 13 s tegelijk (`library.types` van de debugserver meet beide). Uitbreidingen, opgeslagen games, avataritems, video's en de rest blijven zoals ze zijn opgeslagen; de pagina van een titel somt de pakketten van die titel opnieuw op (een uitbreiding met een app erin, zoals Air Band, houdt wat erin is gevonden), en **Bibliotheek vernieuwen** in de instellingen somt alles op. Alleen van pakketten die de bestanden niet kennen, worden de headers gelezen. Als er niemand is aangemeld, worden alleen die van de console getoond. Een profiel dat zich via de Guide aan- of afmeldt, wijzigt alleen het deel van het profiel: het bestand en de enumeratie van het nieuwe profiel worden gelezen, de titels die het en het oude profiel raken, worden opnieuw opgebouwd (of gekopieerd, als alleen hun speelstatistieken en opgeslagen games veranderen), en de pakketten van de console blijven zoals ze zijn. Een aanmelding tijdens een vernieuwing pauzeert de vernieuwing tot het profiel wordt getoond. `library.profile` van de debugserver meet die stap voor stap en vergelijkt hem met een volledige opbouw. Het lezen van de bibliotheek, de afbeeldingen en de Marketplace pauzeren terwijl de gebruiker beweegt (`UiIdle`), en een opslag wordt naar een nieuw bestand geschreven voordat het oude wordt vervangen, zodat een game die halverwege wordt gestart hem niet laat verloren gaan.

**Thema's**: het thema dat in gebruik is, wordt per profiel bewaard in `Data\CurrentTheme\<offline XUID>`: de achtergronden ervan en de kleuren die uit de eerste zijn afgeleid, met `theme.txt` dat het thema noemt (`package:<title>/<file>` of `builtin:<n>`). Een start leest alleen de themakeuze van het profiel; als die het bewaarde thema noemt, komen de achtergronden en kleuren daarvandaan, zonder het pakket te koppelen of opnieuw een achtergrond te bemonsteren. Themabestanden veranderen niet, dus alleen de naam wordt vergeleken. De lijst met ingebouwde thema's wordt alleen uit het DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` op een console) gelezen als de themakiezer hem wil. Een afbeeldingsthema dat in het Xbox Dashboard is gemaakt, bewaart zijn achtergrond als ruwe pixels in plaats van als JPEG: ` RGB`, de breedte en hoogte als big-endian woorden, en daarna rode, groene en blauwe bytes, een rij tegelijk; `WallpaperImage` zet die op de achtergrond om in de pixels van een `WriteableBitmap`. Het gekozen thema is ook per profiel, en voor als niemand is aangemeld, in `Data\ThemeChoice\<offline XUID or Nobody>.txt`; zonder keuze volgt het thema van het Xbox Dashboard, wat voor niemand aangemeld de eigen look van Silverdash is. Thema's uit de editor worden per profiel bewaard in `Data\CustomTheme` en, opgeslagen voor iedereen, in `Data\SavedThemes`.

**Media**: de speler van het platform speelt alleen af vanaf een URI, dus het dashboard levert een bestand op een station via HTTP op de console zelf aan de speler (poort 4602, met een sleutel die bij elke start wordt bedacht in elke URL). De bestanden van een mediaserver gaan via dezelfde server, omdat de speler niet afspeelt vanaf een andere machine. Mediaservers worden gevonden met een SSDP-zoekopdracht en doorzocht via hun ContentDirectory; `tests/dlna_server.py` is een kleine om het mee uit te proberen.

**Afbeeldingen** (`Services/MarketplaceArt.cs`): het hoesje, de achtergrond, de banner en de tegel komen eerst uit [x360db](https://github.com/xenia-manager/x360db), de eigen kopieën ervan op GitHub Pages (`titles/<title ID>/artwork/`; die van een game van de originele Xbox onder zijn Xbox Originals-release, zoals de Marketplace hem heeft), bewaard als `Data\Art\<title ID>\x360db-<file>`, voor wat nog niet uit de Marketplace is bewaard (afbeeldingen die daaruit zijn bewaard, blijven). Het hoesje van een game van de originele Xbox dat x360db niet heeft, komt uit [xdb](https://github.com/xemu-project/xdb), de miniatuur van 256 bij 365 van de voorkant (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, dus 4D530002 is `MS/002`), onder de eigen ID van de game, bewaard als `xdb-boxartlg.jpg`; zonder die, en voor schermafbeeldingen, uit de Xbox Marketplace (`download.xbox.com` en de catalogus, via HTTP). De gegevens van een titel (de naam, beschrijving, het genre, de ontwikkelaar, uitgever en releasedatum) komen ook uit `info.json` van x360db, bewaard als `x360db-info.json`, en alleen uit de catalogus voor een titel die x360db niet heeft. GitHub levert alleen HTTPS. `HttpWebRequest` van het platform doet HTTPS, maar alleen met de oude certificeringsinstanties van de console (het bereikt vandaag `api.github.com` en GitHub Pages, niet `github.com` of `example.com`) en op de UI-thread, dus het gaat via [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl op Mbed TLS met TLS 1.2 en 1.3, als `https360.dll` naast `default.xex` met `cacert.pem`, de basiscertificaten van Mozilla, aangeroepen via `HttpsClient` in `Silverlight360.Https.dll`, waarnaar het project verwijst. De app start het met een heap van 16 MB (`App.xaml.cs`), niet de 96 MB van de bibliotheek. `tools\Configure.ps1` downloadt ze uit de GitHub-release ervan, gecontroleerd tegen de SHA-256 ervan, naar `lib/Silverlight360.Https` (git negeert het); een nieuwere release is een wijziging van `$httpsVersion` en `$httpsSha256` daar. Het laadt op 0x8D000000, een basisadres dat vrij is in het proces van een Silverlight-app op de console. Een bestand dat een bron niet heeft, laat een markering `.missing` achter, die na 7 dagen opnieuw wordt gevraagd, en een bron die niet bereikbaar is, wordt 2 minuten met rust gelaten zonder de andere op te houden. `net.https <url>` van de debugserver doet een verzoek via Silverlight360.Https. `net.dropin` registreert de drop-in van Silverlight360.Https (`HttpsRequestCreator`) voor `https://` tot het dashboard opnieuw start, zodat `net.fetch` (een `HttpWebRequest`) en `net.webclient` (een `WebClient`-GET, of met een body een POST) erdoorheen gaan; het dashboard zelf registreert hem niet.

**Systeeminstellingen** (`Services/ConsoleSettings.cs`): de Console Settings van het Xbox Dashboard (dash 2.0.17559), gelezen en geschreven zoals het dashboard dat doet: XConfig-instellingen via `ExGetXConfigSetting`/`ExSetXConfigSetting` (gebruikerscategorie 3, Xbox-categorie 7), de opties van het videostuurprogramma (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` en de systeemcontroller voor de afstandsbediening. Netwerkinstellingen (`Services/NetworkSettings.cs`, `Native/XNet.cs`) gaat via de netwerkconfiguratie van xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, daarna `XnpConfig`; xam bewaart die versleuteld in XConfig-categorie 5) en de opties van de draadloze adapter (`XNetGetOpt`/`XNetSetOpt`); Netwerkstatistieken meet met de sockets van de console, een UDP-echo naar `x1ds.xboxlive.com:3074`, een upload naar `networktest.xboxlive.com` en een HTTP-download van `speedtest.xboxlive.com`, zoals het Xbox Dashboard doet. Systeeminformatie (`Services/SystemInfo.cs`) leest het serienummer en de console-ID met `XeKeysGetKey`/`XeKeysGetConsoleID`, de versies van de kernel uit zijn exports, en de ondersteuningscodes zoals het Xbox Dashboard ze opbouwt, behalve E en P: `XamPackageManagerGetAuthoritativeManifestVersion` laat de console vastlopen als een app hem aanroept, dus die twee zijn weggelaten. Voor een HDMI- of DVI-display voegt de lijst met resoluties de modi toe die `VdEnumerateVideoModes` geeft, maar dat roept terug naar managed code, wat de runtime van de console weigert (het display van xenia komt nooit zo ver); in plaats daarvan wordt de HDTV-lijst getoond. Een resolutie wordt vastgelegd met `VdSetDisplayModeOverride` voor de volgende start van het display. De lijsten ervan, de 83 tijdzones, 42 landinstellingen en de lijsten met talen, staan in `ConsoleSettingsTables.cs`. Het Xbox Dashboard neemt een video-instelling in gebruik door zijn eigen display te resetten; Silverdash360 start in plaats daarvan opnieuw, en bewaart voor een resolutie de oude in `Data\display-trial.txt` om die terug te zetten tenzij de start in de nieuwe binnen 10 seconden wordt bevestigd. Opnieuw gestart vanaf een pagina met instellingen gaat het terug naar die pagina via de sectie Instellingen en Systeeminstellingen (`Data\settings-return.txt`), zodat B langs dezelfde weg terugkomt. De set-opdrachten van de systeemcontroller (0x95 van Afstandsbediening) gaan zonder antwoordbuffer: `HalSendSMCMessage` wacht op een antwoord terwijl de kernel vastgehouden wordt, en ze sturen er geen. `xconfig.get <category> <setting> <size>` en `xconfig.av` van de debugserver lezen ze.

**Updates**: de nieuwste release komt van de API van GitHub via HTTPS met Silverlight360.Https (zie **Afbeeldingen**), op een achtergrondthread, en de zip van de download van de release, met het volgen van de doorverwijzing naar de bestandsopslag van GitHub. 0.1.4 en eerder halen op via `HttpWebRequest` van het platform, dat de API van GitHub bereikt met de eigen certificeringsinstanties van de console; Silverlight360.Https houdt updates werkend als de certificaten van GitHub naar een instantie gaan die de console niet kent. De zip wordt gecontroleerd tegen de grootte en de SHA-256 van de release, de bestanden ervan worden naast die van het dashboard geschreven als `.new`, de naam van elk draaiend bestand wordt gewijzigd in `.old` (het systeem staat dat toe voor een bestand dat in gebruik is) en het nieuwe komt op zijn plaats; een fout zet de oude terug. De native image van een release gaat er alleen in over de runtime die zijn `NativeImage.txt` vastlegt; anders wijzigt de update ook de naam van een geïnstalleerde `Silverdash360.ni.dll` in `.old`, en draait het dashboard geïnterpreteerd. Het dashboard start opnieuw, en de volgende start verwijdert de `.old`-bestanden. Debug-builds zoeken niet vanzelf; `update.check`, `update.verify` en `update.install` van de debugserver testen het.

## Uitbreiden { #extending-it }

- **Een nieuwe sectie van de hub**: implementeer `IDashboardModule` (of leid af van `DashboardModule`) en voeg hem toe aan `ModuleRegistry`, of roep `ModuleRegistry.Register` aan voordat de hub wordt getoond. Een sectie geeft een weergave, een kop, een volgorde en een legenda, en geeft de linker- en rechterrand van de D-pad door aan de hub met `ForwardEdges`.
- **Een nieuwe basisinstelling**: voeg een `BasicSetting` toe aan `BasicSettings.All` met `Since` één hoger dan de nieuwste. De instellingen tonen hem, en het welkomstscherm opent eenmalig na de update die hem brengt, met hem gemarkeerd als nieuw.
- **Meer apps van games onderscheiden**: voeg een `ITitleClassifier` toe aan `Library.Classifiers`. Classifiers worden op volgorde gevraagd en het eerste antwoord wint.
- **Een andere contentbron**: implementeer `IContentSource`, bijvoorbeeld om pakketten van een netwerkshare weer te geven, en geef hem door aan `Library`.
- **Een nieuwe weergave van titels**: `TileGrid` neemt elke `ITileTemplate`. `RowTemplate` maakt rijen uit een beschrijving `RowData`, en `CoverTileTemplate` maakt hoesjes.
