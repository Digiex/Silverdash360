# Instellingen { #settings }

![Instellingen](images/settings.webp)

| Instelling | |
|---|---|
| **Thema** | De achtergronden en kleuren: zie [Thema's](#themes) |
| **Dashboardstijl** | De eigen hub van Silverdash360 of een andere geïnstalleerde stijl, verschijnt als er een is: zie [Dashboardstijl](#dashboard-style) |
| De eigen instellingen van de plug-ins | Zoals die van de plug-in Weather, voor plug-ins die ze hebben |
| **Plug-ins** | De geïnstalleerde plug-ins, verschijnt als er zijn: wat elk toevoegt, de instellingen ervan en een schakelaar om hem uit te zetten. Zie [De winkel](store.md) om ze te krijgen |
| **Taal** | De taal van Silverdash360: die van de console, zoals de eigen apps van de console die kiezen, of een andere waarvoor een vertaling is. Silverdash360 start opnieuw in de gekozen taal: zie [Vertalen](translating.md#which-language-is-shown) |
| **De klok via internet instellen** | Stelt de klok van de console in als die duidelijk verkeerd staat: zie [De klok](#the-clock) |
| **Systeeminstellingen** | De eigen instellingen van de console, zoals het Xbox Dashboard ze heeft: zie [Systeeminstellingen](#system-settings) |
| **Opslag** | Alles wat is opgeslagen, het grootste eerst |
| **Zoeken** | Een game of app vinden |
| **Bestandsbrowser** | Alle bestanden op de stations van de console |
| **FTP-server** | De stations van de console via het netwerk, nu aan of uit: zie [FTP-server](#ftp-server) |
| **FTP-server starten met Silverdash** | Start de server telkens als Silverdash360 start |
| **FTP-gebruikersnaam**, **FTP-wachtwoord** | Waarmee FTP-clients zich aanmelden |
| **Welkomstscherm** | De basisinstellingen, zoals bij de eerste start: zie [Welkomstscherm](#welcome-screen) |
| **Gescande mappen** | Meer mappen om games en apps in te zoeken, naast `Games` en `Apps` van elk station: zie [Gescande mappen](#scan-folders) |
| **Bibliotheek vernieuwen** | Leest alle pakketten opnieuw, ook uitbreidingen, opgeslagen games en video's, voor als er iets ontbreekt of verouderd is |
| **Aanmelden** | Meldt een profiel aan |
| **Systeemversie**, **Consoletijd** | Die van de console |
| **Draait als titel**, **Draait vanaf** | De titel-ID waarmee Silverdash360 draait, en de map ervan |
| **Versie** | De versie, build en commit van Silverdash360. Het staat er ook bij als er bestanden van Silverdash360 ontbreken: installeer het dan opnieuw |
| **Zoeken naar updates** | Zoekt naar een nieuwe versie: zie [Bijwerken](updating.md) |
| **Over Silverdash360**, **Digiex**, **Gemaakt met Xbox360ADK** | Waar Silverdash360, de makers ervan en de kit waarmee het is gemaakt op het web staan |
| **Terug naar het Xbox Dashboard** | Verlaat Silverdash360 voor het eigen dashboard van de console, zoals **Xbox Dashboard** in apps doet, ook als Silverdash360 het standaarddashboard is |
| **Debugserver** | Voor testen en ontwikkeling, uit tenzij je hem aanzet: zie [Debugserver](#debug-server). Als hij aan staat, kan iedereen op je netwerk Silverdash360 bedienen |

## Systeeminstellingen { #system-settings }

**Systeeminstellingen** bevat de Console Settings en Netwerkinstellingen van het Xbox Dashboard, pagina voor pagina in dezelfde volgorde, met dezelfde keuzes, en wijzigt ze zoals het dashboard dat doet:

| Pagina | Instellingen |
|---|---|
| **Display** | HDTV-instellingen (of Schermresolutie), Schermafmetingen, Referentieniveaus (of Zwartniveau), PAL-instellingen, HDMI-kleurruimte, Displaydetectie, Schermbeveiliging, 3D-televisie, Afmetingen televisie |
| **Audio** | Digitale uitvoer, Geluidseffecten, Gegevenscollectie geluid |
| **Taal en landinstelling** | Taal, Landinstelling |
| **Klok** | Datum en tijd, Tijdnotatie, Tijdzone, Zomertijd |
| **Opstarten en afsluiten** | Opstarten, Automatisch uitschakelen, Downloads op de achtergrond |
| **Automatisch afspelen**, **Automatische downloads**, **Afstandsbediening** | Aan of uit, en welke afstandsbedieningen |
| **Systeeminformatie** | Het serienummer en de ID van de console, de versies, en de codes waar de ondersteuning om vraagt |
| **Consolenaam** | Xbox 360, Living Room, Family Room, Game Room, Bedroom, of een eigen naam (Aangepast...) |
| **Netwerkinstellingen** | Netwerk configureren (IP-instellingen, DNS-instellingen, Draadloos, PPPoE-instellingen, Geavanceerde instellingen, Fabrieksinstellingen herstellen), Xbox Live-verbinding testen, Netwerkstatistieken, en het adres, het masker, de gateway en de DNS-servers die in gebruik zijn |

Alleen wat je kabel, tv en regio hebben, wordt getoond, zoals in het Xbox Dashboard: PAL-instellingen bijvoorbeeld alleen op een PAL-console. Afmetingen televisie verschijnt voor een tv die zijn formaat doorgeeft; het Xbox Dashboard toont het alleen voor een 3D-televisie, omdat 3D-games het gebruiken. De meeste wijzigingen gaan meteen in.

- **HDTV-instellingen** toont wat je display aankan, zoals het Xbox Dashboard dat doet: de beste resolutie eerst als **Optimale resolutie**, 480p, 720p, 1080i en 1080p (grijs als een HDMI-tv ze niet aankan), en daarna de andere die het aankan. Silverdash360 start opnieuw in de gekozen resolutie en vraagt of je die wilt houden. Als je niet binnen 10 seconden ja zegt, bijvoorbeeld omdat de tv niets toont, probeert het de volgende timing van de console voor die resolutie (HDMI, DVI en VGA), en als die er niet is, gaat het terug naar de oude resolutie.
- **PAL-instellingen**: ook alleen behouden als je binnen 10 seconden ja zegt.
- **Schermafmetingen**, **Referentieniveaus** en **HDMI-kleurruimte**: Silverdash360 start opnieuw om ze te gebruiken.
- **Displaydetectie** en **3D-televisie**: de console start opnieuw zodra je ja zegt op nu opnieuw starten. Displaydetectie uitzetten gaat naar 640 x 480, normale schermafmetingen en digitale stereo, zoals het Xbox Dashboard doet.
- **Tijdzone** en **Zomertijd** houden de klok op dezelfde lokale tijd, tenzij Xbox Live de klok instelt; **Datum en tijd** kan dan ook niet worden gewijzigd.
- **Opstarten**: vanaf de volgende start. Een dashboard dat met DashLaunch is ingesteld, start in plaats van het Xbox Dashboard.

- **Netwerkinstellingen**: **Gereed** op elke pagina slaat de instellingen ervan op, en het netwerk gebruikt ze meteen. **Draadloos** toont de gevonden netwerken, het sterkste eerst; als je er een kiest, wordt om de sleutel gevraagd, en daarna zegt het binnen 20 seconden of de console verbinding heeft gemaakt. De console gebruikt in plaats daarvan een aangesloten netwerkkabel, dus met een kabel erin wordt het netwerk alleen opgeslagen. **Xbox Live-verbinding testen** controleert het netwerk, internet en Xbox Live. **Netwerkstatistieken** doet dat ook, en meet daarna de latentie en het pakketverlies, de upload- en downloadsnelheid tegen de testservers van Xbox Live, en bij draadloos de signaalsterkte en de wifi-snelheid. Elke test duurt ongeveer 10 seconden.

- **Systeeminformatie**: de verborgen **Systeeminstellingen opnieuw instellen** van het Xbox Dashboard zit hier ook. Druk op de pagina Systeeminformatie de knopreeks van het Xbox Dashboard in (LT, RT, X, Y, LB, RB); nadat je ja hebt gezegd, gaan de instellingen van de console terug naar de fabrieksinstellingen en start de console opnieuw. Je games, profielen en opgeslagen games blijven.

Connected Devices zit er nog niet in, en ook niet de pc- en Windows Media Center-tests, ad-hocnetwerken en draadloze bridges van Netwerkinstellingen.

## De klok { #the-clock }

Een console die zonder stroom heeft gezeten, kan terugkomen met een klok die jaren verkeerd staat, en dan werkt geen enkele beveiligde verbinding: geen hoesjes, geen winkel, geen updates. Met **De klok via internet instellen** aan, en dat is zo tenzij je het uitzet, vraagt Silverdash360 de tijd aan een tijdserver op internet als de klok ouder is dan jouw versie van Silverdash360, en stelt het de klok in. Anders blijft het van de klok af. De tijdzone en de zomertijd zijn de eigen instellingen van de console.

Tijden en datums worden geschreven zoals in jouw taal en land gebruikelijk is, en de klok van de hub volgt de **Tijdnotatie** van de console.

## Dashboardstijl { #dashboard-style }

Een dashboardstijl vervangt het hele uiterlijk, met dezelfde games, apps, media en instellingen erin. **Dashboardstijl** toont de stijlen in de map van Silverdash360, en A op een ervan start Silverdash360 opnieuw in die stijl. Een nieuwe stijl wordt eerst voor de console gecompileerd, wat eenmalig een tijdje duurt. Als een stijl niet start, toont Silverdash360 zijn eigen hub, zegt het waarom, en probeert het die stijl niet opnieuw tot je hem weer kiest of hij is bijgewerkt.

## Welkomstscherm { #welcome-screen }

![Welkom](images/welcome.webp)

Het welkomstscherm, **Welkom bij Silverdash360**, opent bij de eerste start met de basisinstellingen: de taal, de klok via internet instellen, en of de FTP-server met Silverdash360 start, met de gebruikersnaam en het wachtwoord ervan als dat zo is. Het opent opnieuw na een update die basisinstellingen toevoegt, met die instellingen gemarkeerd als **nieuw**: zo ook na de overstap vanaf 0.5.0 of ouder. Doorgaan of B gaat verder naar Silverdash360. **Welkomstscherm** in de instellingen opent het op elk moment.

## Thema's { #themes }

![Thema](images/theme.webp)

Het thema volgt standaard dat van het consoledashboard (**Zelfde als het Xbox Dashboard**), zodat je achtergronden met je meekomen. **Thema** toont de thema's die in het consoledashboard zijn ingebouwd en de thema's die op de console zijn geïnstalleerd; A gebruikt er een. Elk profiel onthoudt het thema dat het heeft gekozen, en dat geldt ook voor als niemand is aangemeld: afmelden toont het thema dat is gekozen voor als niemand is aangemeld, of de eigen kleuren van Silverdash360 als er geen is gekozen. De ingebouwde thema's (Spectrum, Day en Night) worden gelezen uit de eigen bestanden van het consoledashboard, dus het zijn de thema's die jouw dashboardversie heeft; het Xbox 360-thema van het dashboard staat niet in die bestanden, dus Silverdash360 toont daarvoor zijn eigen kleuren. De vier achtergronden van een thema gaan naar de secties zoals ze naar de blades van het eerste dashboard gingen: de eerste (die van Xbox Live) naar home, apps en ik, de tweede naar games, de derde naar media en de vierde (die van Systeem) naar instellingen. De kleuren ervan worden die van Silverdash360. **Silverdash** is de eigen kleuren van Silverdash360 zonder achtergrond. **Blades (standaard)** en **Blades (Carbon)** zijn kleuren naar de twee stijlen van het eerste Xbox 360-dashboard, zonder achtergrond; zoals bij de blades daarvan heeft elke sectie een eigen kleur: ik is het oranje van Xbox Live, games groen, media blauw, apps die van de Marketplace-blade en instellingen die van de Systeem-blade. Afbeeldingsthema's die in het Xbox Dashboard van je eigen afbeeldingen zijn gemaakt, werken ook. Als het dashboardthema voor je profiel een themapakket is dat niet meer is geïnstalleerd, zoals een thema van een ouder dashboard, toont Silverdash360 zijn eigen kleuren en noemen de instellingen het ontbrekende thema.

## Thema-editor { #theme-editor }

**Huidig thema bewerken**, de eerste rij van **Thema**, maakt een eigen thema, te beginnen met het getoonde thema:

![Thema-editor](images/theme-editor.webp)


- **Kleuren**: het accent, de secundaire tekst, de panelen, het geselecteerde paneel en de drie kleuren van de achtergrond. A op een kleur opent een raster met kleuren; het dashboard neemt elke kleur over terwijl je beweegt, A houdt hem en B zet de oude terug.
- **Achtergrond 1 tot 4**: voor home, apps en ik, voor games, voor media, en voor instellingen, zoals die van een thema. Een achtergrond kan geen zijn, een JPEG- of PNG-afbeelding op de stations van de console (tot 4 MB), of een achtergrond van de ingebouwde en geïnstalleerde thema's, die achter de lijst wordt getoond terwijl je kiest.
- **Opslaan** maakt het het aangepaste thema van het aangemelde profiel (of van niemand aangemeld, als er niemand is aangemeld) en gebruikt het. **Ook opslaan voor als niemand is aangemeld** bewaart het daarnaast voor als er niemand is aangemeld.
- **Opslaan als...** vraagt om een naam en bewaart het in Silverdash360 voor iedereen op de console; het staat in **Thema** onder die naam. Twee keer X op een opgeslagen thema daar verwijdert het.

B vertrekt zonder op te slaan en zet de kleuren terug. Eenmaal opgeslagen kiest **Aangepast thema** in de lijst met thema's het opnieuw; het staat erbij voor een profiel dat er een heeft, of voor als niemand is aangemeld als er een is voor niemand.

## Opslag { #storage }

![Opslag](images/storage.webp)

Alles wat op de console is opgeslagen, het grootste eerst, per soort: games, apps, game-uitbreidingen, titelupdates, opgeslagen games en media. LB en RB filteren het. A opent de titel waar een pakket bij hoort. Uitbreidingen en opgeslagen games zijn zoals Silverdash360 ze het laatst heeft gelezen: toen je de pagina van hun titel opende, of bij de laatste **Bibliotheek vernieuwen**.

## Bestandsbrowser { #file-browser }

Alle mappen en bestanden op de stations van de console. A opent een map, speelt een nummer, video of afbeelding af, of start een `.xex`, of een `.xbe` van de originele Xbox in de emulator van de console. Een contentpakket toont zijn naam en afbeelding. Een `.xex` of `.xbe` toont het pictogram van zijn game of app: het eigen pictogram als het bestand kan worden gelezen, of anders dat uit de bibliotheek of, als de console online is, dat van x360db. De bestanden van de meeste games zijn versleuteld, dus hun pictogrammen komen uit die laatste twee.

Y op een `.xex` of `.xbe` voegt het toe aan de bibliotheek, waar het ook staat: kies **Games** of **Apps** voor de plank waarop het komt. Y op een bestand dat al eerder is toegevoegd, zet het op de andere plank, of **Uit bibliotheek verwijderen** haalt het er weer uit; het bestand zelf blijft waar het is. Zie [Wat er staat](games-and-apps.md#whats-listed).

Y op een map laat de bibliotheek die scannen: zie [Gescande mappen](#scan-folders).

## Gescande mappen { #scan-folders }

Silverdash360 zoekt naar games en apps in de mappen `Games` en `Apps` van elk station. Als je ze ergens anders bewaart, of gesorteerd in eigen mappen zoals `Games\360`, voeg die mappen dan toe om te scannen:

1. Ga in de [bestandsbrowser](#file-browser) naar de map met de mappen van de games, zoals `Hdd1\Games\360`.
2. Selecteer de map (open hem niet) en druk op Y.
3. Kies **Scannen op games** of **Scannen op apps**.

In elke map daarin wordt dan gezocht zoals in die in `Games`: naar de `default.xex`, of bij apps ook naar de `.xex` met de naam van de map (`Aurora\Aurora.xex`), en ze worden bij de games of de apps gezet. Alleen in de mappen direct erin wordt gezocht, niet in mappen daarbinnen. De bibliotheek wordt meteen opnieuw gelezen, en een game die al elders is gevonden, staat er één keer.

**Gescande mappen** in de instellingen toont de gescande mappen, met **Een map toevoegen** om naar de stations te gaan. Y op een map in de lijst scant die voor de andere plank, of **Niet meer scannen** haalt de games ervan uit de bibliotheek; de bestanden blijven waar ze zijn. Een map op een USB-station dat niet is aangesloten, verschijnt als niet verbonden en wordt opnieuw doorzocht als het terug is.

Games van de originele Xbox die als map staan, met een `default.xbe` in plaats van een `default.xex`, worden op dezelfde manier gevonden, dus `Games\OG` kan ook op games worden gescand.

## FTP-server { #ftp-server }

De FTP-server deelt de stations van de console zolang Silverdash360 draait. **FTP-server** zet hem aan en uit met A, en toont het adres, de gebruikersnaam en het wachtwoord zolang hij aan staat. Met **FTP-server starten met Silverdash** aan start hij elke keer vanzelf.

De gebruikersnaam is `xbox` en het wachtwoord zes cijfers die bij de eerste start worden bedacht; beide blijven hetzelfde tot je ze wijzigt. A op **FTP-gebruikersnaam** of **FTP-wachtwoord** opent het toetsenbord van de console om het te wijzigen.

- Maak verbinding met gewone FTP, zoals FileZilla met **Only use plain FTP**; er is geen TLS.
- Elk station is een map: `Hdd1`, `Usb0` tot `Usb2`, `Mu0`, `Mu1` en `Dvd` (alleen-lezen).
- Je kunt downloaden, uploaden, de naam wijzigen en verwijderen, en mappen maken en verwijderen.
- FTP verstuurt het wachtwoord onversleuteld, dus gebruik het op een netwerk dat je vertrouwt.

## Debugserver { #debug-server }

**Debugserver**, de laatste instelling, zet een TCP-poort (4601) aan die opdrachten van een pc aanneemt: wat tests, `tools\deploy.py` en de andere tools in de [repository](https://github.com/Digiex/Silverdash360) gebruiken (zie [Debugserver en tests](development.md#debug-server-and-tests)). A zet hem meteen aan en uit, en hij blijft zoals je hem achterliet de volgende keer dat Silverdash360 start. Hij staat uit tenzij je hem aanzet; builds die voor testen zijn gemaakt, hebben hem aan.

**Hij heeft geen wachtwoord.** Zolang hij aan staat, kan iedereen op je netwerk Silverdash360 bedienen, de bestanden op de stations van de console lezen en programma's starten. Laat hem uit tenzij je test of ontwikkelt, en gebruik hem dan op een netwerk dat je vertrouwt.
