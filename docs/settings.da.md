# Indstillinger { #settings }

![Indstillinger](images/settings.webp)

| Indstilling | |
|---|---|
| **Tema** | Baggrundene og farverne: se [Temaer](#themes) |
| **Sprog** | Det sprog, Silverdash360 er på: konsollens, som dens egne apps vælger det, eller et andet, der findes en oversættelse til. Silverdash360 starter igen på det valgte: se [Oversættelse](translating.md#which-language-is-shown) |
| **Systemindstillinger** | Konsollens egne indstillinger, som Xbox Dashboard har dem: se [Systemindstillinger](#system-settings) |
| **Lager** | Alt, der er gemt, det største først |
| **Søg** | Find et spil eller en app |
| **Filbrowser** | Alle filer på konsollens drev |
| **FTP-server** | Konsollens drev over netværket, til eller fra nu: se [FTP-server](#ftp-server) |
| **Start FTP-serveren med Silverdash** | Starter den, hver gang Silverdash360 starter |
| **FTP-brugernavn**, **FTP-adgangskode** | Det, FTP-klienter logger på med |
| **Velkomstskærm** | De grundlæggende indstillinger, som ved første start: se [Velkomstskærm](#welcome-screen) |
| **Scannede mapper** | Flere mapper at søge efter spil og apps i, ud over hvert drevs `Games` og `Apps`: se [Scannede mapper](#scan-folders) |
| **Opdater bibliotek** | Læser alle pakker igen, også tilføjelser, gemte spil og videoer, til når noget mangler eller er forældet |
| **Log på** | Logger en profil på |
| **Systemversion**, **Konsollens tid** | Konsollens |
| **Kører som titel**, **Kører fra** | Det titel-id, Silverdash360 kører som, og dets mappe |
| **Version** | Silverdash360's version, build og commit |
| **Søg efter opdateringer** | Søger efter en ny version: se [Opdatering](updating.md) |
| **XboxNGen** | Vises, når Silverdash360's kode kører kompileret, som native kode lavet af [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) |
| **Tilbage til Xbox Dashboard** | Forlader Silverdash360 til konsollens eget dashboard, ligesom **Xbox Dashboard** under apps gør, også hvor Silverdash360 er standarddashboardet |
| **Fejlfindingsserver** | Til test og udvikling, slået fra, medmindre du slår den til: se [Fejlfindingsserver](#debug-server). Når den er slået til, kan alle på dit netværk styre Silverdash360 |

## Systemindstillinger { #system-settings }

**Systemindstillinger** har Xbox Dashboards konsolindstillinger og netværksindstillinger, side for side i dens rækkefølge, med dens valg, og ændrer dem, som den gør:

| Side | Indstillinger |
|---|---|
| **Skærm** | HDTV-indstillinger (eller Skærmopløsning), Skærmformat, Referenceniveauer (eller Sortniveau), PAL-indstillinger, HDMI-farverum, Skærmregistrering, Pauseskærm, 3D-tv, Tv-størrelse |
| **Lyd** | Digitalt output, Lydeffekter, Lyd til seermåling |
| **Sprog og landestandard** | Sprog, Landestandard |
| **Ur** | Dato og klokkeslæt, Tidsformat, Tidszone, Sommertid |
| **Opstart og nedlukning** | Opstart, Automatisk slukning, Downloads i baggrunden |
| **Autoafspilning**, **Automatiske downloads**, **Fjernbetjening** | Til eller fra, og hvilke fjernbetjeninger |
| **Systeminfo** | Konsollens serienummer og id, versionerne og de koder, support beder om |
| **Konsolnavn** | Xbox 360, Living Room, Family Room, Game Room, Bedroom eller et navn, du selv vælger (Brugerdefineret...) |
| **Netværksindstillinger** | Konfigurer netværk (IP-indstillinger, DNS-indstillinger, Trådløs, PPPoE-indstillinger, Avancerede indstillinger, Gendan fabriksindstillinger), Test Xbox Live-forbindelse, Netværksstatistik, og den adresse, maske, gateway og de DNS-servere, der er i brug |

Kun det, dit kabel, dit tv og din region har, vises, som i Xbox Dashboard: PAL-indstillinger, for eksempel, kun på en PAL-konsol. Tv-størrelse vises for et tv, der oplyser sin størrelse; Xbox Dashboard viser den kun for et 3D-tv, da 3D-spil bruger den. De fleste ændringer træder i kraft med det samme.

- **HDTV-indstillinger** viser det, din skærm kan tage, som Xbox Dashboard gør: dens bedste opløsning først som **Optimal opløsning**, 480p, 720p, 1080i og 1080p (nedtonet, når et HDMI-tv ikke tager dem), derefter de andre, den tager. Silverdash360 starter igen i den valgte og spørger, om den skal beholdes. Siger du ikke ja inden for 10 sekunder, for eksempel når tv'et ikke viser noget, prøver den konsollens næste timing for den opløsning (HDMI, DVI og VGA), og når der ikke er flere, går den tilbage til den gamle opløsning.
- **PAL-indstillinger**: beholdes også kun, hvis du siger ja inden for 10 sekunder.
- **Skærmformat**, **Referenceniveauer** og **HDMI-farverum**: Silverdash360 starter igen for at bruge dem.
- **Skærmregistrering** og **3D-tv**: konsollen genstarter, når du siger ja til at genstarte nu. Slår du Skærmregistrering fra, skiftes til 640 x 480, normalt skærmformat og digital stereo, som Xbox Dashboard gør.
- **Tidszone** og **Sommertid** holder uret på den samme lokale tid, medmindre Xbox Live indstiller uret; **Dato og klokkeslæt** kan heller ikke ændres da.
- **Opstart**: fra næste start. Et dashboard, der er sat op med DashLaunch, starter i stedet for Xbox Dashboard.

- **Netværksindstillinger**: hver sides **Færdig** gemmer dens indstillinger, og netværket bruger dem med det samme. **Trådløs** viser de fundne netværk, det stærkeste først; vælger du et, bliver du bedt om dets nøgle, og derefter siger den inden for 20 sekunder, om konsollen kom på det. Konsollen bruger i stedet et tilsluttet netværkskabel, så med et kabel i bliver netværket kun gemt. **Test Xbox Live-forbindelse** tjekker netværket, internettet og Xbox Live. **Netværksstatistik** gør det også og måler derefter latens og pakketab, upload- og downloadhastighed mod Xbox Lives testservere, og på trådløst signalstyrken og Wi-Fi-hastigheden. Hver test tager omkring 10 sekunder.

- **Systeminfo**: Xbox Dashboards skjulte **Nulstil systemindstillinger** er her også. På siden Systeminfo trykker du Xbox Dashboards knapsekvens (LT, RT, X, Y, LB, RB); når du har sagt ja, går konsollens indstillinger tilbage til fabriksindstillingerne, og den genstarter. Dine spil, profiler og gemte spil bliver.

Tilsluttede enheder er her ikke endnu, og heller ikke netværksindstillingernes test af pc og Windows Media Center, ad hoc-netværk og trådløse broer.

## Velkomstskærm { #welcome-screen }

![Velkommen](images/welcome.webp)

Velkomstskærmen, **Velkommen til Silverdash360**, åbner ved første start med de grundlæggende indstillinger: om FTP-serveren starter med Silverdash360, og når den gør, dens brugernavn og adgangskode. Den åbner igen efter en opdatering, der tilføjer grundlæggende indstillinger, med dem markeret **ny**. Fortsæt eller B går videre til Silverdash360. **Velkomstskærm** i indstillingerne åbner den når som helst.

## Temaer { #themes }

![Tema](images/theme.webp)

Temaet følger som standard konsoldashboardets eget (**Samme som Xbox Dashboard**), så dine baggrunde følger med. **Tema** viser de temaer, der er indbygget i konsollens dashboard, og dem, der er installeret på konsollen; A bruger et. Hver profil husker det tema, den valgte, og det samme gælder, når ingen er logget på: logger du af, vises det, der blev valgt, da ingen var logget på, eller Silverdash360's egne farver, hvis der ikke blev valgt noget. De indbyggede temaer (Spectrum, Day og Night) læses fra konsollens egne dashboardfiler, så det er dem, din dashboardversion har; dashboardets tema Xbox 360 er ikke blandt de filer, så Silverdash360 viser sine egne farver for det. Et temas fire baggrunde går til sektionerne, som de gik til det første dashboards blade: den første (Xbox Lives) til hjem, apps og mig, den anden til spil, den tredje til medier og den fjerde (Systems) til indstillinger. Dets farver går til Silverdash360's. **Silverdash** er Silverdash360's egne farver og ingen baggrund. **Blades (Standard)** og **Blades (Carbon)** er farver efter de to stilarter i det første Xbox 360-dashboard, uden baggrund; som dets blade havde, har hver sektion sin egen farve: mig er Xbox Lives orange, spil grøn, medier blå, apps Marketplace-bladets og indstillinger System-bladets. Billedtemaer, der er lavet i Xbox Dashboard ud fra dine egne billeder, virker også. Hvis dashboardets tema for din profil er en temapakke, der ikke længere er installeret, for eksempel en fra et ældre dashboard, viser Silverdash360 sine egne farver, og indstillingerne nævner det manglende tema.

## Temaeditor { #theme-editor }

**Rediger aktuelt tema**, den første række i **Tema**, laver et tema, du selv bestemmer, ud fra det viste:

![Temaeditor](images/theme-editor.webp)


- **Farver**: accenten, sekundær tekst, paneler, det valgte panel og baggrundens tre farver. A på en af dem åbner et gitter af farver; dashboardet tager hver i brug, mens du bevæger dig, A beholder den, og B sætter den gamle tilbage.
- **Baggrund 1 til 4**: til hjem, apps og mig, til spil, til medier og til indstillinger, som et temas er. En baggrund kan være ingen, et JPEG- eller PNG-billede på konsollens drev (op til 4 MB) eller en hvilken som helst baggrund fra de indbyggede og installerede temaer, vist bag listen, mens du vælger.
- **Gem** gør det til det brugerdefinerede tema for den profil, der er logget på (eller for ingen logget på, når ingen er det), og bruger det. **Gem også til, når ingen er logget på** gemmer det desuden til, når ingen er logget på.
- **Gem som...** beder om et navn og gemmer det i Silverdash360 for alle på konsollen; det vises i **Tema** under det navn. X på et gemt tema der, to gange, sletter det.

B går ud uden at gemme og sætter farverne tilbage. Når det er gemt, vælger **Brugerdefineret tema** i temalisten det igen; det vises for en profil, der har et, eller for ingen logget på, når der er et til ingen.

## Lager { #storage }

![Lager](images/storage.webp)

Alt, der er gemt på konsollen, det største først, efter slags: spil, apps, tilføjelser, titelopdateringer, gemte spil og medier. LB og RB filtrerer det. A åbner den titel, en pakke hører til. Tilføjelser og gemte spil er, som Silverdash360 sidst læste dem: da du åbnede deres titels side, eller ved sidste **Opdater bibliotek**.

## Filbrowser { #file-browser }

Alle mapper og filer på konsollens drev. A åbner en mappe, afspiller en sang, video eller et billede, eller starter en `.xex`, eller en `.xbe` til original Xbox i konsollens emulator. En indholdspakke viser sit navn og billede.

Y på en `.xex` eller `.xbe` føjer den til biblioteket, hvor den end ligger: vælg **Spil** eller **Apps** for den hylde, den vises på. Y på en, der er tilføjet før, flytter den til den anden hylde, eller **Fjern fra biblioteket** tager den ud igen; selve filen bliver, hvor den er. Se [Hvad der vises](games-and-apps.md#whats-listed).

Y på en mappe får biblioteket til at scanne den: se [Scannede mapper](#scan-folders).

## Scannede mapper { #scan-folders }

Silverdash360 søger efter spil og apps i hvert drevs mapper `Games` og `Apps`. Hvis du har dem andre steder, eller sorteret i deres egne mapper som `Games\360`, så tilføj de mapper til scanning:

1. I [filbrowseren](#file-browser) går du til den mappe, der indeholder spillenes mapper, for eksempel `Hdd1\Games\360`.
2. Vælg den (åbn den ikke), og tryk på Y.
3. Vælg **Scan efter spil** eller **Scan efter apps**.

Hver mappe i den gennemsøges derefter, som mapperne i `Games` gør: dens `default.xex`, eller for apps også den `.xex`, der har mappens navn (`Aurora\Aurora.xex`), og vises sammen med spillene eller apps. Kun mapperne direkte i den gennemsøges, ikke mapper inde i dem. Biblioteket læses igen med det samme, og et spil, der allerede er fundet et andet sted, vises én gang.

**Scannede mapper** i indstillingerne viser de mapper, der scannes, med **Tilføj en mappe** til at gå til drevene. Y på en i listen scanner den til den anden hylde, eller **Stop scanning** tager dens spil ud af biblioteket; filerne bliver, hvor de er. En mappe på et USB-drev, der ikke er sat i, vises som ikke tilsluttet og gennemsøges igen, når det er tilbage.

Spil til original Xbox, der ligger som mapper, med en `default.xbe` i stedet for en `default.xex`, findes på samme måde, så `Games\OG` også kan scannes efter spil.

## FTP-server { #ftp-server }

FTP-serveren deler konsollens drev, mens Silverdash360 kører. **FTP-server** slår den til og fra med A og viser adressen, brugernavnet og adgangskoden, mens den er slået til. Med **Start FTP-serveren med Silverdash** slået til starter den af sig selv hver gang.

Brugernavnet er `xbox`, og adgangskoden er seks cifre, der blev fundet på ved første start; begge forbliver de samme, indtil du ændrer dem. A på **FTP-brugernavn** eller **FTP-adgangskode** åbner konsollens tastatur, så du kan ændre det.

- Opret forbindelse med almindelig FTP, for eksempel FileZilla med **Only use plain FTP**; der er ingen TLS.
- Hvert drev er en mappe: `Hdd1`, `Usb0` til `Usb2`, `Mu0`, `Mu1` og `Dvd` (skrivebeskyttet).
- Du kan downloade, uploade, omdøbe og slette, og oprette og fjerne mapper.
- FTP sender adgangskoden ukrypteret, så brug den på et netværk, du stoler på.

## Fejlfindingsserver { #debug-server }

**Fejlfindingsserver**, den sidste indstilling, slår en TCP-port (4601) til, der tager imod kommandoer fra en pc: det, som test, `tools\deploy.py` og de andre værktøjer i [repositoriet](https://github.com/Digiex/Silverdash360) bruger (se [Fejlfindingsserver og test](development.md#debug-server-and-tests)). A slår den til og fra med det samme, og den forbliver, som du efterlod den, næste gang Silverdash360 starter. Den er slået fra, medmindre du slår den til; builds, der er lavet til test, har den slået til.

**Den har ingen adgangskode.** Mens den er slået til, kan alle på dit netværk styre Silverdash360, læse filerne på konsollens drev og starte programmer. Lad den være slået fra, medmindre du tester eller udvikler, og brug den så på et netværk, du stoler på.
