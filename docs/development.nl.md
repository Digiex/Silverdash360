# Ontwikkeling { #development }

Silverdash360 is C# en XAML op .NET 10 en Avalonia, gebouwd voor de Xbox 360 met de [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Bouwen { #building }

Je hebt Windows nodig, de [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) en de Xbox360ADK in een map met de naam `Xbox360ADK` naast deze repository, of ergens anders als de omgevingsvariabele `ADK360` de map ervan noemt. De zip van de kit uit de [releases](https://github.com/Digiex/Xbox360ADK/releases) ervan heeft de runtime van de console al gebouwd; een kloon van de repository ervan heeft er een nodig die [uit de broncode is gebouwd](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Vooraf compileren heeft ook [xenia-edge](https://github.com/has207/xenia-edge) nodig, dat je eenmalig aan de kit opgeeft, vanuit de map ervan in PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Daarna, vanuit dezelfde map:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Het pakket staat in `src\Silverdash360\bin\Release\xbox\`: alles waar Silverdash360 op draait zit erin, dus kopieer de map naar de console en start de `default.xex` ervan.

- `-Aot` compileert de code vooraf naar native images, de `.ni.dll`-bestanden. De compiler is die van de console zelf, dus hij draait in xenia, of op een development kit met `-CompileOn Devkit`. `aot-assemblies.txt` noemt de assembly's die hij compileert en `app.aotprofile` de methoden. Zie de pagina [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) van de kit.
- Zonder die optie gaat de build sneller en heeft hij geen xenia nodig, maar compileert de console de code terwijl die draait: Silverdash360 had zo 18 seconden nodig om te starten, tegen ongeveer 5.
- De debugserver staat uit tot Instellingen > **Debugserver** hem aanzet. Een bestand met de naam `debug-server` naast `default.xex` zet hem bij elke start aan zolang het er staat, om te testen. Hij heeft geen wachtwoord, dus laat het bestand weg uit builds voor anderen.

De versie voor een pc is een eigen project: zie [Op een pc](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) heeft aantekeningen over hoe de versie voor de console tot stand is gekomen en wat er is gemeten, en [PLUGINS.md](../PLUGINS.md) gaat over het maken van plugins en dashboardstijlen.

## Een release maken { #releasing }

1. De tests slagen op een console, ook op retailconsoles (`tests/run_tests.py`), met de build die uitgaat.
2. `docs` en de afbeeldingen daarin zeggen wat de nieuwe versie doet, en `Silverdash360Version` in het projectbestand is de nieuwe versie. Commit.
3. `AutoUpdate.zip` is die van de branch `silverlight-autoupdate` (de `AUTOUPDATE.md` daar), de laatste versie voor Silverlight, die consoles met 0.5.0 of ouder naar deze overzet; hij is in elke release dezelfde.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` bouwt de zips in `dist` en controleert ze: alles gecommit, de versie hoger dan die van de laatste release, het pakket van deze commit, de native images en licenties ervan aanwezig, niets van een test erin achtergebleven. `-Trial` maakt van wat het vindt waarschuwingen, voor zips die op je pc blijven. `.\tools\Release-Windows.ps1` bouwt die voor de pc, `Silverdash360-Windows-<version>.zip` (64-bits Windows met een eigen .NET, en `files.txt` dat elk bestand noemt), met dezelfde controles; de updater van de pc-build neemt alleen die.
5. Vul `dist\release-notes.md` in. Het updatescherm van 0.5.0 toont de eerste 12 regels als platte tekst, dus hoe de update verloopt komt eerst.
6. Voer de updatetest uit, waarvoor elke release moet slagen: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Voor de Xbox 360-zip en de Windows-zip in `dist` laat hij de laatste release zichzelf bijwerken naar de nieuwe versie, en de nieuwe versie zichzelf naar een latere (dezelfde commit opnieuw gebouwd als 999.0.0), elk via de eigen updater vanaf een server op de pc die antwoordt zoals GitHub. De Windows-zip wordt op de pc uitgeprobeerd, zonder venster; de Xbox 360-zip op een console met een draaiend dashboard en de debugserver aan, in een eigen map van de test (`-Folder`). Wat geslaagd is komt in `dist\Silverdash360-<version>-update-test.json` met de SHA-256 van elke zip, dus een opnieuw gebouwde zip heeft zijn test opnieuw nodig. De details staan in `tests/README.md`.
7. Tag de commit met `v<version>`, push de tag en publiceer met `.\tools\Publish-Release.ps1`: een pre-release met de vier zips en hun `.sha256`-bestanden. Het publiceert niets tenzij beide zips, zoals ze nu zijn, voor de updatetest zijn geslaagd (`-Check` controleert alleen). Controleer of `AutoUpdate.zip` op naam de eerste is: 0.5.0 neemt de eerste zip die er is.
8. Probeer hem uit met de eigen bestanden van GitHub voordat hij elk dashboard wordt aangeboden: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` op een console (`update.url` op 0.5.2, zie `AUTOUPDATE.md`). Maak hem daarna de nieuwste: `gh release edit v<version> --prerelease=false --latest`. Bewaar `Silverdash360-<version>-build.txt`: daarin staan de commits en de runtime waaruit de release is gebouwd.

## De documentatie { #the-documentation }

Deze site is de map `docs`, gebouwd met [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Een push naar `master` die hem wijzigt, publiceert hem op GitHub Pages (`.github/workflows/docs.yml`). Om hem te bekijken:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Debugserver en tests { #debug-server-and-tests }

Zolang de debugserver aan staat (zodra Instellingen > **Debugserver** hem aanzet, of vanaf de start met een bestand `debug-server` naast `default.xex`), neemt hij opdrachten aan op TCP-poort 4601, een regel per opdracht, en antwoordt hij met een regel JSON: wat de bibliotheek bevat, direct aangeroepen functies van de console, geheugen, het logboek, wat er op het scherm staat, knopdrukken, framerates en benchmarks van het eigen werk van het dashboard. De instellingen tonen het adres ervan. De instelling wordt bewaard, dus een build die wordt geplaatst over een build waarin hij aan staat, start met hem aan; hij heeft geen wachtwoord, dus iedereen op het netwerk kan het dashboard bedienen zolang hij aan staat.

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

Met een gemaakte build, vanuit de map van de kit:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Het toont het logboek van het dashboard terwijl het wordt geschreven en stopt xenia na het opgegeven aantal seconden. Het dashboard leest zijn pakketten met functies van de console die oudere versies van xenia-edge niet hebben, dus gebruik een actuele. Systeeminstellingen kan de instellingen van de console daar niet lezen.

xenia geeft een titel die het start een eigen station, dus het dashboard kan niet zien waar het vandaan draait, en de harde schijf van xenia heeft alleen zijn map `Content`. Om het zijn instellingen, bibliotheek en afbeeldingen te laten bewaren, kopieer je het pakket naar `Content\Silverdash360` in de contentmap van xenia en draai je het van daaruit: het dashboard vindt zichzelf als `/Hdd1/Content/Silverdash360` en bewaart zijn gegevens in `Data` ernaast. Verwijder `Data` om te starten als een nieuwe installatie.

### Schermafbeeldingen voor de documentatie { #screenshots-for-the-docs }

`tools/docs_screenshots.py` maakt de schermafbeeldingen voor de documentatie van een draaiend dashboard met de debugserver aan, op een console of in xenia, een taal tegelijk. `--test-library` vult de planken daarvoor met de titels van de testbibliotheek:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Engelse zijn `docs/images/<name>.webp`, andere `<name>.<language>.webp`, die de pagina's van de documentatie in die taal tonen ([De documentatie vertalen](translating.md#translating-the-docs)).

### De testbibliotheek { #the-test-library }

Om de UI uit te proberen met een bibliotheek van elke grootte waar weinig is geïnstalleerd, zoals in xenia, is er een testbibliotheek: verzonnen pakketten voor echte titels, weergegeven naast die van de console. De planken, filters, zoeken, opslag en titelpagina's behandelen ze als echte pakketten, en hun hoesjes en gegevens komen uit x360db en xdb op titel-ID, zoals die van elke titel. Niets ervan staat op een station, dus er een starten zegt alleen dat hij in de testbibliotheek staat, en ze worden niet in de cache van de bibliotheek bewaard.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Hiervoor moet `tests/library/TestLibrary.tsv` naast `default.xex` zijn gekopieerd, want pakketten hebben het niet. `library.test` van de debugserver neemt hoeveel titels van elke soort: Xbox 360-games, Arcade, Indie en XNA, games van de originele Xbox en apps, hier tot 50 elk, of `all` voor allemaal, ongeveer 7.000, of `off`. `library.test` leest de bibliotheek meteen opnieuw. Houd het in xenia bij 300 of zo van elke soort: met meer stopt xenia met "Overflowed stackpoints" terwijl de bibliotheek wordt gelezen, wat een console niet doet (die toont 1.000 van elke soort, ongeveer 3.800 titels, naast zijn eigen). De eerste 12 games hebben elk een uitbreiding, een titelupdate en een opgeslagen game, voor de inhoud van de titelpagina. Ze staan op een eigen opslagapparaat, **Testbibliotheek** in de opties van de planken.

De titels zijn `tests/library/TestLibrary.tsv`, dat `tools/test_library.py` maakt: de Xbox 360-games uit `games.json` van x360db, de games van de originele Xbox uit xdb, en de apps uit een uitgepakte dump van apps (`--apps <folder>`, de map van elke app met zijn `default.xex`, gelezen met xextool). Voer het opnieuw uit om de titels bij te werken.

Om bij de start een profiel aan te melden, start je xenia met `--logged_profile_slot_0_xuid=<offline XUID>`; xenia bewaart de vlaggen die het krijgt in zijn configuratie, dus wis die regel daar om weer te starten zonder dat er iemand is aangemeld. Aan- en afmelden terwijl het dashboard draait, gaat via het menu Profile van xenia.

Start xenia voor de debugserver en de FTP-server met `--systemlink_transport=off`, als het die optie heeft: anders draagt de System Link-emulatie van xenia de sockets van het dashboard en luistert er niets op de pc. xenia verplaatst poort 21 naar 10021, en de harde schijf heeft daar alleen zijn map `Content`.

## Hoe het werkt { #how-it-works }

Alles is C#. De eigen functies van de console worden aangeroepen met `DllImport` op ordinaal, met structuren die worden doorgegeven als vastgezette big-endian buffers: `NativeBuffer` en `BigEndian`, in `Common/`. Wat de console voor elke app gemeen heeft, het scherm, de controllers, de Guide, rasters van tegels, het schermtoetsenbord en de mediaspeler, komt van de Xbox360ADK.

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

De bibliotheek wordt gelezen zoals het dashboard van de console hem leest:

1. **Content**: `XamContentAggregateCreateEnumerator` over elke titel, voor gemeenschappelijke content en voor het aangemelde profiel, die records `XCONTENT_DATA_INTERNAL` van 0x200 bytes teruggeeft: van elk type bij een eerste start of een volledige vernieuwing, anders van de typen die games en apps starten (zie hieronder).
2. **Metadata**: `XamContentGetMetaDataInternal` per pakket, voor namen, beschrijving, uitgever, versie, grootte en miniaturen.
3. **Profiel**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` voor de gamercard, `XamUserCreateTitlesPlayedEnumerator` en `XamUserCreateAchievementEnumerator`, en `XamReadTile` voor gametegels en gamerafbeeldingen.
4. **Starten**: `XamContentLaunchImageInternalEx` met het record van het pakket, na controle dat het niet deels gedownload of beschadigd is. Een uitvoerbaar bestand uit een map Apps of Games start met `XamLoaderLaunchTitleEx` en vlaggen 0, met zijn map als station D:.
5. **FTP**: de blokkerende `Socket`s van .NET (`Services/NetSockets.cs`, via de sockets van xsdk op de Winsock van de console) op eigen threads, waarbij elke wachttijd een `Poll` van hoogstens 250 ms is, zodat het sluiten van een socket hem stopt, en de bestandsaanroepen van de kernel op de apparaatpaden van de stations.

`LibraryCache` bewaart de records en de metadata uit de headers in de map `Data` van de map waarin het dashboard is geïnstalleerd: de pakketten van de console en de uitvoerbare bestanden in Apps en Games, hetzelfde wie er ook is aangemeld, in `library.bin`, en de eigen pakketten van elk profiel (de opgeslagen games en thema's ervan) in `Profiles\<offline XUID>.bin`. Een pakket is van het profiel als de enumeratie van het profiel het heeft gevonden, wat de XUID in het record ook zegt. Bij een start wordt eerst de opgeslagen bibliotheek getoond, de pakketten van de console met die van het aangemelde profiel. Daarna worden alleen de typen die games en apps starten, met discinstallaties en thema's, opnieuw opgesomd: op een console kost elk opgesomd type meer dan 2 s hoe weinig pakketten het ook heeft, plus ongeveer 16 ms per pakket, en dat zijn er een paar honderd van de duizenden. De negen typen worden tegelijk opgesomd, elk op een thread, omdat de opsommingen van de console overlappen: 25 s na elkaar, 13 s tegelijk (`library.types` van de debugserver meet beide). Uitbreidingen, opgeslagen games, avataritems, video's en de rest blijven zoals ze zijn opgeslagen; de pagina van een titel somt de pakketten van die titel opnieuw op (een uitbreiding met een app erin, zoals Air Band, houdt wat erin is gevonden), en **Bibliotheek vernieuwen** in de instellingen somt alles op. Alleen van pakketten die de bestanden niet kennen, worden de headers gelezen. Als er niemand is aangemeld, worden alleen die van de console getoond. Een profiel dat zich via de Guide aan- of afmeldt, wijzigt alleen het deel van het profiel: het bestand en de enumeratie van het nieuwe profiel worden gelezen, de titels die het en het oude profiel raken, worden opnieuw opgebouwd (of gekopieerd, als alleen hun speelstatistieken en opgeslagen games veranderen), en de pakketten van de console blijven zoals ze zijn. Een aanmelding tijdens een vernieuwing pauzeert de vernieuwing tot het profiel wordt getoond. `library.profile` van de debugserver meet die stap voor stap en vergelijkt hem met een volledige opbouw. Het lezen van de bibliotheek, de afbeeldingen en de Marketplace pauzeren terwijl de gebruiker beweegt (`UiIdle`), en een opslag wordt naar een nieuw bestand geschreven voordat het oude wordt vervangen, zodat een game die halverwege wordt gestart hem niet laat verloren gaan.

**Thema's**: het thema dat in gebruik is, wordt per profiel bewaard in `Data\CurrentTheme\<offline XUID>`: de achtergronden ervan en de kleuren die uit de eerste zijn afgeleid, met `theme.txt` dat het thema noemt (`package:<title>/<file>` of `builtin:<n>`). Een start leest alleen de themakeuze van het profiel; als die het bewaarde thema noemt, komen de achtergronden en kleuren daarvandaan, zonder het pakket te koppelen of opnieuw een achtergrond te bemonsteren. Themabestanden veranderen niet, dus alleen de naam wordt vergeleken. De lijst met ingebouwde thema's wordt alleen uit het DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` op een console) gelezen als de themakiezer hem wil. Een afbeeldingsthema dat in het Xbox Dashboard is gemaakt, bewaart zijn achtergrond als ruwe pixels in plaats van als JPEG: ` RGB`, de breedte en hoogte als big-endian woorden, en daarna rode, groene en blauwe bytes, een rij tegelijk; `WallpaperImage` zet die op de achtergrond om in de pixels van een `WriteableBitmap`. Het gekozen thema is ook per profiel, en voor als niemand is aangemeld, in `Data\ThemeChoice\<offline XUID or Nobody>.txt`; zonder keuze volgt het thema van het Xbox Dashboard, wat voor niemand aangemeld de eigen look van Silverdash is. Thema's uit de editor worden per profiel bewaard in `Data\CustomTheme` en, opgeslagen voor iedereen, in `Data\SavedThemes`.

**Media**: muziek en video's worden afgespeeld met de `MediaPlayer` van de kit (FFmpeg, in `adkmedia.dll`, geladen als er voor het eerst iets wordt afgespeeld), die een bestand op een station opent via het apparaatpad en dat van een mediaserver via de URL. `LocalMediaServer`, een HTTP-server op de console zelf (poort 4602, met een sleutel die bij elke start wordt bedacht in elke URL), levert afbeeldingen, en de streams die plugins doorgeven. Mediaservers worden gevonden met een SSDP-zoekopdracht en doorzocht via hun ContentDirectory; `tests/dlna_server.py` is een kleine om het mee uit te proberen.

**Afbeeldingen** (`Services/MarketplaceArt.cs`): het hoesje, de achtergrond, de banner en de tegel komen eerst uit [x360db](https://github.com/xenia-manager/x360db), de eigen kopieën ervan op GitHub Pages (`titles/<title ID>/artwork/`; die van een game van de originele Xbox onder zijn Xbox Originals-release, zoals de Marketplace hem heeft), bewaard als `Data\Art\<title ID>\x360db-<file>`, voor wat nog niet uit de Marketplace is bewaard (afbeeldingen die daaruit zijn bewaard, blijven). Het hoesje van een game van de originele Xbox dat x360db niet heeft, komt uit [xdb](https://github.com/xemu-project/xdb), de miniatuur van 256 bij 365 van de voorkant (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, dus 4D530002 is `MS/002`), onder de eigen ID van de game, bewaard als `xdb-boxartlg.jpg`; zonder die, en voor schermafbeeldingen, uit de Xbox Marketplace (`download.xbox.com` en de catalogus, via HTTP). De gegevens van een titel (de naam, beschrijving, het genre, de ontwikkelaar, uitgever en releasedatum) komen ook uit `info.json` van x360db, bewaard als `x360db-info.json`, en alleen uit de catalogus voor een titel die x360db niet heeft. HTTPS gaat via `HttpClient` van .NET (`Compat/Https.cs`), met TLS uit de OpenSSL in `default.xex` en de basiscertificaten van Mozilla in `ssl\cert.pem`. Een bestand dat een bron niet heeft, laat een markering `.missing` achter, die na 7 dagen opnieuw wordt gevraagd, en een bron die niet bereikbaar is, wordt 2 minuten met rust gelaten zonder de andere op te houden. `net.https <url>` van de debugserver doet een verzoek op dezelfde manier.

**Systeeminstellingen** (`Services/ConsoleSettings.cs`): de Console Settings van het Xbox Dashboard (dash 2.0.17559), gelezen en geschreven zoals het dashboard dat doet: XConfig-instellingen via `ExGetXConfigSetting`/`ExSetXConfigSetting` (gebruikerscategorie 3, Xbox-categorie 7), de opties van het videostuurprogramma (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` en de systeemcontroller voor de afstandsbediening. Netwerkinstellingen (`Services/NetworkSettings.cs`, `Native/XNet.cs`) gaat via de netwerkconfiguratie van xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, daarna `XnpConfig`; xam bewaart die versleuteld in XConfig-categorie 5) en de opties van de draadloze adapter (`XNetGetOpt`/`XNetSetOpt`); Netwerkstatistieken meet met de sockets van de console, een UDP-echo naar `x1ds.xboxlive.com:3074`, een upload naar `networktest.xboxlive.com` en een HTTP-download van `speedtest.xboxlive.com`, zoals het Xbox Dashboard doet. Systeeminformatie (`Services/SystemInfo.cs`) leest het serienummer en de console-ID met `XeKeysGetKey`/`XeKeysGetConsoleID`, de versies van de kernel uit zijn exports, en de ondersteuningscodes zoals het Xbox Dashboard ze opbouwt, behalve E en P: `XamPackageManagerGetAuthoritativeManifestVersion` laat de console vastlopen als een app hem aanroept, dus die twee zijn weggelaten. Voor een HDMI- of DVI-display voegt de lijst met resoluties de modi toe die `VdEnumerateVideoModes` geeft, en als die niet kunnen worden opgesomd, wordt in plaats daarvan de HDTV-lijst getoond. Een resolutie wordt vastgelegd met `VdSetDisplayModeOverride`, waarna `VdSetDisplayMode` de uitvoer in de modus zet die de instellingen en de override opleveren. De kernel vergeet de override als een titel eindigt en bepaalt de modus dan alleen uit de instellingen, en via HDMI leveren die alleen modi van 60 Hz op; daarom wordt een modus die ze niet opleveren (576p, 720p of 1080p op 50 Hz, of een timing op proef) bewaard in `Data\display-mode.txt` en bij elke start opnieuw ingesteld voordat het display opent (`Services/DisplayModes.cs`), en losgelaten als de kabel verandert. De lijsten ervan, de 83 tijdzones, 42 landinstellingen en de lijsten met talen, staan in `ConsoleSettingsTables.cs`. Silverdash360 start daarna opnieuw, om zijn display op de nieuwe grootte te openen, en bewaart voor een resolutie de oude in `Data\display-trial.txt` om die terug te zetten tenzij de start in de nieuwe binnen 10 seconden wordt bevestigd. Opnieuw gestart vanaf een pagina met instellingen gaat het terug naar die pagina via de sectie Instellingen en Systeeminstellingen (`Data\settings-return.txt`), zodat B langs dezelfde weg terugkomt. De set-opdrachten van de systeemcontroller (0x95 van Afstandsbediening) gaan zonder antwoordbuffer: `HalSendSMCMessage` wacht op een antwoord terwijl de kernel vastgehouden wordt, en ze sturen er geen. `xconfig.get <category> <setting> <size>` en `xconfig.av` van de debugserver lezen ze. `display.state` geeft de modus van de uitvoer, de kabel, de videovlaggen en de modi die het display aanneemt; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` stelt elke modus in waarvoor de kernel bij die verversingssnelheid een timing heeft, zoals de weergave-instellingen doen (de resolutie-instelling en de timing van de kabel, 0x2B), zegt of de instellingen alleen hem opleveren, neemt hem in gebruik en start opnieuw (met `test` wordt het alleen gevraagd); `display.state` toont de override die van kracht is; `display.regs <index> [count]` leest de registers van de displaycontroller; `display.clear` wist de override en de bewaarde modus.

**Updates**: de nieuwste release komt van de API van GitHub via HTTPS, op een achtergrondthread, en de `Silverdash360-Xbox360-<version>.zip` ervan wordt gedownload naar `_release` in de map van het dashboard, gecontroleerd tegen de grootte en de SHA-256 van de release, en daar uitgepakt. Daarna krijgt elk bestand door hernoemen zijn plaats en gaat het bestand dat het vervangt naar `bak` (het systeem staat dat toe voor een bestand dat in gebruik is), samen met de DLL's die `files.txt` van de nieuwe versie niet noemt, omdat de runtime van de console elke DLL in de map laadt; een fout zet de oude terug. Daarna start het dashboard opnieuw. `update.check`, `update.verify` en `update.install` van de debugserver testen het.

## Uitbreiden { #extending-it }

- **Een ander uiterlijk**: implementeer `IDashboardShell` en voeg het met `ShellRegistry.Register` toe onder een ID; de instelling `Shell` kiest het bij de volgende start (is het geen ID die ze kent, dan start de hub). Een shell heeft een startpagina en eventuele eigen pagina's, en noemt zijn secties op ID voor de debugserver en `ShellFlows`; hij tekent de lijsten in `Lists/` op zijn eigen manier en opent de gedeelde pagina's via `DashboardContext`. Maak een `ShellFlows` en geef door wanneer de startpagina wordt getoond en verlaten, zodat het welkomstscherm, de displayproef en updates worden aangeboden zoals in de hub. Een shell kan ook apart worden gebouwd, als plugin: één assembly in `Shells\` naast `default.xex` met `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, die naar de build van Silverdash verwijst zonder hem te kopiëren (de repository Silverdash360-Blades is een voorbeeld). De instellingen bieden dan "Dashboardstijl" aan; een bestand met de naam `shell-hub` naast `default.xex` start de hub, wat de instelling ook zegt.
- **Een nieuwe sectie van de hub**: implementeer `IDashboardModule` (of leid af van `DashboardModule`) en voeg hem toe aan `ModuleRegistry`, of roep `ModuleRegistry.Register` aan voordat de hub wordt getoond. Een sectie geeft een weergave, een kop, een volgorde en een legenda, en geeft de linker- en rechterrand van de D-pad door aan de hub met `ForwardEdges`.
- **Een nieuwe basisinstelling**: voeg een `BasicSetting` toe aan `BasicSettings.All` met `Since` één hoger dan de nieuwste. De instellingen tonen hem, en het welkomstscherm opent eenmalig na de update die hem brengt, met hem gemarkeerd als nieuw.
- **Meer apps van games onderscheiden**: voeg een `ITitleClassifier` toe aan `Library.Classifiers`. Classifiers worden op volgorde gevraagd en het eerste antwoord wint.
- **Een andere contentbron**: implementeer `IContentSource`, bijvoorbeeld om pakketten van een netwerkshare weer te geven, en geef hem door aan `Library`.
- **Een nieuwe weergave van titels**: `TileGrid` van de kit neemt elke `ITileTemplate`. De `RowTemplate` ervan maakt rijen uit een beschrijving `RowData`, en de eigen `CoverTileTemplate` maakt hoesjes.
