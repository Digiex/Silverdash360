# Inställningar { #settings }

![Inställningar](images/settings.webp)

| Inställning | |
|---|---|
| **Tema** | Bakgrundsbilderna och färgerna: se [Teman](#themes) |
| **Dashboardstil** | Silverdash360:s egen hubb eller en annan stil som är installerad, visas när det finns någon: se [Dashboardstil](#dashboard-style) |
| Pluginernas egna inställningar | Till exempel Weather-pluginens, för de pluginer som har några |
| **Pluginer** | De installerade pluginerna, visas när det finns några: vad var och en lägger till och dess inställningar, och ett reglage för att stänga av den. Se [Butiken](store.md) för hur du skaffar dem |
| **Språk** | Språket Silverdash360 visas på: konsolens, så som dess egna appar väljer det, eller ett annat som det finns en översättning till. Silverdash360 startar om på det valda: se [Översätta](translating.md#which-language-is-shown) |
| **Ställ klockan från internet** | Ställer konsolens klocka när den går tydligt fel: se [Klockan](#the-clock) |
| **Systeminställningar** | Konsolens egna inställningar, så som Xbox Dashboard har dem: se [Systeminställningar](#system-settings) |
| **Lagring** | Allt som är lagrat, störst först |
| **Sök** | Hitta ett spel eller en app |
| **Filbläddrare** | Alla filer på konsolens enheter |
| **FTP-server** | Konsolens enheter över nätverket, på eller av nu: se [FTP-server](#ftp-server) |
| **Starta FTP-servern med Silverdash** | Startar den varje gång Silverdash360 startar |
| **FTP-användarnamn**, **FTP-lösenord** | Det som FTP-klienter loggar in med |
| **Välkomstskärm** | De grundläggande inställningarna, som vid första starten: se [Välkomstskärm](#welcome-screen) |
| **Sökmappar** | Fler mappar att leta efter spel och appar i, utöver varje enhets `Games` och `Apps`: se [Sökmappar](#scan-folders) |
| **Uppdatera biblioteket** | Läser alla paket igen, även speltillägg, sparade spel och videor, när något saknas eller är inaktuellt |
| **Logga in** | Loggar in en profil |
| **Systemversion**, **Konsolens tid** | Konsolens |
| **Körs som titel**, **Körs från** | Titel-ID:t som Silverdash360 körs som, och dess mapp |
| **Version** | Silverdash360:s version, bygge och commit. Den säger också till när några av Silverdash360:s filer saknas: installera den då igen |
| **Sök efter uppdateringar** | Letar efter en ny version: se [Uppdatering](updating.md) |
| **Om Silverdash360**, **Digiex**, **Byggt med Xbox360ADK** | Var Silverdash360, dess skapare och utvecklingspaketet den är gjord med finns på webben |
| **Tillbaka till Xbox Dashboard** | Lämnar Silverdash360 för konsolens egen dashboard, som **Xbox Dashboard** i appar gör, även där Silverdash360 är standarddashboard |
| **Felsökningsserver** | För testning och utveckling, av om du inte slår på den: se [Felsökningsserver](#debug-server). När den är på kan vem som helst i ditt nätverk styra Silverdash360 |

## Systeminställningar { #system-settings }

**Systeminställningar** har Xbox Dashboards konsolinställningar och nätverksinställningar, sida för sida i dess ordning, med dess val, och ändrar dem som den gör:

| Sida | Inställningar |
|---|---|
| **Display** | HDTV-inställningar (eller Skärmupplösning), Bildformat, Referensnivåer (eller Svärtningsnivå), PAL-inställningar, HDMI-färgrymd, Displayidentifiering, Skärmsläckare, 3D-TV, TV-storlek |
| **Ljud** | Digital utgång, Ljudeffekter, Rankingsamlingsljud |
| **Språk och språkversion** | Språk, Språkversion |
| **Tid** | Tid och datum, Tidsformat, Tidszon, Sommartid |
| **Start och avstängning** | Start, Automatisk avstängning, Nedladdningar i bakgrunden |
| **Automatisk uppspelning**, **Automatisk nedladdning**, **Fjärrkontroll** | På eller av, och vilka fjärrkontroller |
| **Systeminformation** | Konsolens serienummer och ID, versionerna och koderna som supporten frågar efter |
| **Konsolnamn** | Xbox 360, Living Room, Family Room, Game Room, Bedroom eller ett eget namn (Eget namn...) |
| **Nätverksinställningar** | Konfigurera nätverk (IP-inställningar, DNS-inställningar, Trådlöst, PPPoE-inställningar, Avancerade inställningar, Återställ fabriksinställningar), Testa anslutning till Xbox Live, Nätverksstatistik, och adressen, nätmasken, gatewayen och DNS-servrarna som används |

Bara det som din kabel, din TV och din region har visas, som i Xbox Dashboard: PAL-inställningar, till exempel, bara på en PAL-konsol. TV-storlek visas för en TV som anger sin storlek; Xbox Dashboard visar den bara för en 3D-TV, eftersom 3D-spel använder den. De flesta ändringar gäller direkt.

- **HDTV-inställningar** listar det som din skärm tar emot, som Xbox Dashboard gör: dess bästa upplösning först som **Optimal upplösning**, 480p, 720p, 1080i och 1080p (nedtonade när en HDMI-TV inte tar emot dem), sedan de andra den tar emot. Silverdash360 startar om i den valda och frågar om den ska behållas. Om du inte svarar ja inom 10 sekunder, som när TV:n inte visar något, provar den konsolens nästa timing för den upplösningen (HDMI, DVI och VGA), och när det inte finns någon går den tillbaka till den gamla upplösningen.
- **PAL-inställningar**: behålls också bara om du svarar ja inom 10 sekunder.
- **Bildformat**, **Referensnivåer** och **HDMI-färgrymd**: Silverdash360 startar om för att använda dem.
- **Displayidentifiering** och **3D-TV**: konsolen startar om när du har svarat ja till att starta om nu. Om du stänger av Displayidentifiering går den till 640 x 480, normalt bildformat och digital stereo, som Xbox Dashboard gör.
- **Tidszon** och **Sommartid** håller klockan på samma lokala tid, om inte Xbox Live ställer klockan; då kan inte heller **Tid och datum** ändras.
- **Start**: från nästa start. En dashboard som är konfigurerad med DashLaunch startar i stället för Xbox Dashboard.

- **Nätverksinställningar**: varje sidas **Klart** sparar dess inställningar, och nätverket använder dem direkt. **Trådlöst** listar nätverken som hittas, starkast först; när du väljer ett frågar den efter dess nyckel och säger sedan inom 20 sekunder om konsolen anslöt till det. Konsolen använder en ansluten nätverkskabel i stället, så med en sådan isatt sparas nätverket bara. **Testa anslutning till Xbox Live** kontrollerar nätverket, internet och Xbox Live. **Nätverksstatistik** gör det också, och mäter sedan latens och paketförlust, uppladdnings- och nedladdningshastighet mot Xbox Lives testservrar, och vid trådlöst signalstyrkan och Wi-Fi-hastigheten. Varje test tar ungefär 10 sekunder.

- **Systeminformation**: Xbox Dashboards dolda **Återställ systeminställningar** finns här också. På sidan Systeminformation trycker du Xbox Dashboards knappsekvens (LT, RT, X, Y, LB, RB); när du har svarat ja går konsolens inställningar tillbaka till fabriksinställningarna och den startar om. Dina spel, profiler och sparade spel finns kvar.

Anslutna enheter finns inte här än, inte heller Nätverksinställningars tester för PC och Windows Media Center, ad hoc-nätverk och trådlösa bryggor.

## Klockan { #the-clock }

En konsol som har varit utan ström kan komma tillbaka med en klocka som går flera år fel, och då fungerar ingen säker anslutning: inga bilder, ingen butik, inga uppdateringar. Med **Ställ klockan från internet** på, som det är om du inte stänger av det, frågar Silverdash360 en tidsserver på internet när klockan är äldre än din version av Silverdash360, och ställer den. Annars låter den klockan vara. Tidszonen och sommartiden är konsolens egna inställningar.

Tider och datum skrivs så som ditt språk och land gör, och hubbens klocka följer konsolens **Tidsformat**.

## Dashboardstil { #dashboard-style }

En dashboardstil byter ut hela utseendet, med samma spel, appar, media och inställningar i. **Dashboardstil** listar de som finns i Silverdash360:s mapp, och A på en startar om Silverdash360 i den. En ny stil kompileras först för konsolen, vilket tar en stund en gång. Om en stil inte startar visar Silverdash360 sin egen hubb, säger varför och provar inte den stilen igen förrän du väljer den på nytt eller den uppdateras.

## Välkomstskärm { #welcome-screen }

![Välkommen](images/welcome.webp)

Välkomstskärmen, **Välkommen till Silverdash360**, öppnas vid första starten med de grundläggande inställningarna: språket, att ställa klockan från internet och om FTP-servern startar med Silverdash360, med dess användarnamn och lösenord när den gör det. Den öppnas igen efter en uppdatering som lägger till grundläggande inställningar, med dem märkta **ny**: så även efter övergången från 0.5.0 eller äldre. Fortsätt eller B går vidare till Silverdash360. **Välkomstskärm** i inställningarna öppnar den när som helst.

## Teman { #themes }

![Tema](images/theme.webp)

Temat följer som standard konsoldashboardens eget (**Samma som Xbox Dashboard**), så att dina bakgrundsbilder följer med. **Tema** listar temana som är inbyggda i konsolens dashboard och de som är installerade på konsolen; A använder ett. Varje profil behåller temat den valde, och det gör även läget där ingen är inloggad: när du loggar ut visas det som valdes när ingen var inloggad, eller Silverdash360:s egna färger om inget valdes. De inbyggda temana (Spectrum, Day och Night) läses från konsoldashboardens egna filer, så de är de som din dashboardversion har; dashboardens tema Xbox 360 finns inte bland de filerna, så Silverdash360 visar sina egna färger för det. Ett temas fyra bakgrundsbilder går till avsnitten som de gick till den första dashboardens blad: den första (Xbox Lives) till start, appar och jag, den andra till spel, den tredje till media och den fjärde (Systems) till inställningar. Dess färger blir Silverdash360:s. **Silverdash** är Silverdash360:s egna färger och ingen bakgrundsbild. **Blades (standard)** och **Blades (Carbon)** är färger efter de två stilarna i den första Xbox 360-dashboarden, utan bakgrundsbild; som dess blad gjorde har varje avsnitt en egen färg: jag är Xbox Lives orange, spel grönt, media blått, appar Marketplace-bladets och inställningar System-bladets. Bildteman som har gjorts i Xbox Dashboard av dina egna bilder fungerar också. Om dashboardens tema för din profil är ett temapaket som inte längre är installerat, till exempel ett från en äldre dashboard, visar Silverdash360 sina egna färger och inställningarna anger det saknade temat.

## Temaredigerare { #theme-editor }

**Redigera aktuellt tema**, den första raden i **Tema**, gör ett eget tema, med utgångspunkt i det som visas:

![Temaredigerare](images/theme-editor.webp)


- **Färger**: accenten, sekundär text, paneler, den valda panelen och bakgrundens tre färger. A på en öppnar ett rutnät med färger; dashboarden tar på sig var och en medan du flyttar, A behåller den och B sätter tillbaka den gamla.
- **Bakgrundsbild 1 till 4**: för start, appar och jag, för spel, för media och för inställningar, som ett temas. En bakgrundsbild kan vara ingen, en JPEG- eller PNG-bild på konsolens enheter (upp till 4 MB), eller vilken bakgrundsbild som helst från de inbyggda och installerade temana, som visas bakom listan medan du väljer.
- **Spara** gör det till det egna temat för profilen som är inloggad (eller för ingen inloggad, när ingen är det) och använder det. **Spara även för ingen inloggad** behåller det också för när ingen är inloggad.
- **Spara som...** frågar efter ett namn och sparar det i Silverdash360 för alla på konsolen; det listas i **Tema** under det namnet. X två gånger på ett sparat tema där tar bort det.

B lämnar utan att spara och sätter tillbaka färgerna. När det är sparat väljer **Eget tema** i temalistan det igen; det listas för en profil som har ett, eller för ingen inloggad när det finns ett för ingen.

## Lagring { #storage }

![Lagring](images/storage.webp)

Allt som är lagrat på konsolen, störst först, efter sort: spel, appar, speltillägg, titeluppdateringar, sparade spel och media. LB och RB filtrerar det. A öppnar titeln som ett paket hör till. Speltillägg och sparade spel är som Silverdash360 senast läste dem: när du öppnade deras titels sida, eller vid senaste **Uppdatera biblioteket**.

## Filbläddrare { #file-browser }

Alla mappar och filer på konsolens enheter. A öppnar en mapp, spelar upp en låt, en video eller en bild, eller startar en `.xex`, eller en `.xbe` för original-Xbox i konsolens emulator. Ett innehållspaket visar sitt namn och sin bild. En `.xex` eller `.xbe` visar ikonen för sitt spel eller sin app: sin egen när filen kan läsas, annars bibliotekets eller, när konsolen är ansluten till internet, den från x360db. De flesta spels filer är krypterade, så deras ikoner kommer från de två sistnämnda.

Y på en `.xex` eller `.xbe` lägger till den i biblioteket, var den än ligger: välj **Spel** eller **Appar** för hyllan den listas på. Y på en som lagts till tidigare flyttar den till den andra hyllan, eller så tar **Ta bort från biblioteket** bort den igen; själva filen ligger kvar där den är. Se [Det här listas](games-and-apps.md#whats-listed).

Y på en mapp gör att biblioteket söker i den: se [Sökmappar](#scan-folders).

## Sökmappar { #scan-folders }

Silverdash360 letar efter spel och appar i varje enhets mappar `Games` och `Apps`. Om du har dem någon annanstans, eller sorterade i egna mappar som `Games\360`, lägger du till de mapparna att söka i:

1. I [filbläddraren](#file-browser) går du till mappen som innehåller spelens mappar, till exempel `Hdd1\Games\360`.
2. Markera den (öppna den inte) och tryck på Y.
3. Välj **Sök efter spel** eller **Sök efter appar**.

Varje mapp i den genomsöks sedan som de i `Games`: dess `default.xex`, eller för appar även den `.xex` som har mappens namn (`Aurora\Aurora.xex`), och listas med spelen eller apparna. Bara mapparna direkt i den genomsöks, inte mappar i dem. Biblioteket läses igen direkt, och ett spel som redan har hittats någon annanstans listas en gång.

**Sökmappar** i inställningarna listar mapparna som genomsöks, med **Lägg till en mapp** för att gå till enheterna. Y på en i listan söker i den efter den andra hyllan, eller så tar **Sluta söka** bort dess spel från biblioteket; filerna ligger kvar där de är. En mapp på en USB-enhet som inte är ansluten visas som inte ansluten och genomsöks igen när den är tillbaka.

Spel till original-Xbox som ligger som mappar, med en `default.xbe` i stället för en `default.xex`, hittas på samma sätt, så `Games\OG` kan också genomsökas efter spel.

## FTP-server { #ftp-server }

FTP-servern delar konsolens enheter medan Silverdash360 körs. **FTP-server** slår på och av den med A, och visar adressen, användarnamnet och lösenordet medan den är på. Med **Starta FTP-servern med Silverdash** på startar den av sig själv varje gång.

Användarnamnet är `xbox` och lösenordet sex siffror som slumpas fram vid första starten; båda förblir desamma tills du ändrar dem. A på **FTP-användarnamn** eller **FTP-lösenord** öppnar konsolens tangentbord för att ändra det.

- Anslut med vanlig FTP, till exempel FileZilla med **Only use plain FTP**; det finns ingen TLS.
- Varje enhet är en mapp: `Hdd1`, `Usb0` till `Usb2`, `Mu0`, `Mu1` och `Dvd` (skrivskyddad).
- Du kan ladda ned, ladda upp, byta namn och ta bort, och skapa och ta bort mappar.
- FTP skickar lösenordet okrypterat, så använd det i ett nätverk du litar på.

## Felsökningsserver { #debug-server }

**Felsökningsserver**, den sista inställningen, slår på en TCP-port (4601) som tar emot kommandon från en dator: det som tester, `tools\deploy.py` och de andra verktygen i [kodförrådet](https://github.com/Digiex/Silverdash360) använder (se [Felsökningsserver och tester](development.md#debug-server-and-tests)). A slår på och av den direkt, och den förblir som du lämnade den nästa gång Silverdash360 startar. Den är av om du inte slår på den; byggen som görs för testning har den på.

**Den har inget lösenord.** Medan den är på kan vem som helst i ditt nätverk styra Silverdash360, läsa filerna på konsolens enheter och starta program. Låt den vara av om du inte testar eller utvecklar, och använd den då i ett nätverk du litar på.
