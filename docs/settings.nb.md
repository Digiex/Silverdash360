# Innstillinger { #settings }

![Innstillinger](images/settings.webp)

| Innstilling | |
|---|---|
| **Tema** | Bakgrunnsbildene og fargene: se [Temaer](#themes) |
| **Dashbordstil** | Silverdash360s egen hub eller en annen stil som er installert, vises når det finnes en: se [Dashbordstil](#dashboard-style) |
| Programtilleggenes egne innstillinger | For eksempel innstillingene til Weather-programtillegget, for de programtilleggene som har noen |
| **Programtillegg** | De installerte programtilleggene, vises når det finnes noen: hva hvert av dem legger til og innstillingene for det, og en bryter for å slå det av. Se [Butikken](store.md) for hvordan du skaffer dem |
| **Språk** | Språket Silverdash360 vises på: konsollens, slik konsollens egne apper velger det, eller et annet det finnes en oversettelse til. Silverdash360 starter på nytt på det valgte: se [Oversette](translating.md#which-language-is-shown) |
| **Still klokken fra Internett** | Stiller konsollens klokke når den går tydelig feil: se [Klokken](#the-clock) |
| **Systeminnstillinger** | Konsollens egne innstillinger, slik Xbox-dashbordet har dem: se [Systeminnstillinger](#system-settings) |
| **Lagring** | Alt som er lagret, største først |
| **Søk** | Finn et spill eller en app |
| **Filutforsker** | Alle filer på konsollens stasjoner |
| **FTP-server** | Konsollens stasjoner over nettverket, på eller av nå: se [FTP-server](#ftp-server) |
| **Start FTP-serveren med Silverdash** | Starter den hver gang Silverdash360 starter |
| **FTP-brukernavn**, **FTP-passord** | Det FTP-klienter logger på med |
| **Velkomstskjerm** | De grunnleggende innstillingene, som ved første oppstart: se [Velkomstskjerm](#welcome-screen) |
| **Søkemapper** | Flere mapper å se etter spill og apper i, i tillegg til hver stasjons `Games` og `Apps`: se [Søkemapper](#scan-folders) |
| **Oppdater biblioteket** | Leser alle pakker på nytt, også spilltillegg, lagrede spill og videoer, når noe mangler eller er utdatert |
| **Logg på** | Logger på en profil |
| **Systemversjon**, **Konsollens klokkeslett** | Konsollens |
| **Kjører som tittel**, **Kjører fra** | Tittel-ID-en Silverdash360 kjører som, og mappen det ligger i |
| **Versjon** | Versjonen, bygget og commiten til Silverdash360. Det står også der når noen av filene til Silverdash360 mangler: installer det da på nytt |
| **Se etter oppdateringer** | Ser etter en ny versjon: se [Oppdatering](updating.md) |
| **Om Silverdash360**, **Digiex**, **Laget med Xbox360ADK** | Hvor Silverdash360, de som lager det, og utviklingspakken det er laget med, finnes på nettet |
| **Tilbake til Xbox-dashbordet** | Går ut av Silverdash360 til konsollens eget dashbord, slik **Xbox Dashboard** i apper gjør, også der Silverdash360 er standarddashbordet |
| **Feilsøkingsserver** | For testing og utvikling, av med mindre du slår den på: se [Feilsøkingsserver](#debug-server). Når den er på, kan hvem som helst på nettverket ditt styre Silverdash360 |

## Systeminnstillinger { #system-settings }

**Systeminnstillinger** har konsollinnstillingene og nettverksinnstillingene fra Xbox-dashbordet, side for side i samme rekkefølge, med de samme valgene, og endrer dem slik det gjør:

| Side | Innstillinger |
|---|---|
| **Skjerm** | HDTV-innstillinger (eller Skjermoppløsning), Skjermformat, Referansenivåer (eller Svartnivå), PAL-innstillinger, HDMI-fargerom, Skjermgjenkjenning, Skjermsparer, 3D-TV, TV-ens størrelse |
| **Lyd** | Digital utgang, Lydeffekter, Graderings-samlingslyd |
| **Språk og nasjonale innstillinger** | Språk, Nasjonal innstilling |
| **Klokke** | Dato og klokkeslett, Tidsformat, Tidssone, Sommertid |
| **Oppstart og avslåing** | Oppstart, Automatisk avslåing, Bakgrunnsnedlastinger |
| **Automatisk avspilling**, **Autonedlastinger**, **Fjernkontroll** | På eller av, og hvilke fjernkontroller |
| **Systeminformasjon** | Konsollens serienummer og ID, versjonene og kodene kundestøtten spør etter |
| **Konsollnavn** | Xbox 360, Living Room, Family Room, Game Room, Bedroom eller et eget navn (Egendefinert...) |
| **Nettverksinnstillinger** | Konfigurer nettverk (IP-innstillinger, DNS-innstillinger, Trådløs, PPPoE-innstillinger, Avanserte innstillinger, Gjenopprett standardinnstillingene), Test tilkoblingen til Xbox Live, Nettverksstatistikk, og adressen, nettmasken, gatewayen og DNS-serverne som er i bruk |

Bare det kabelen, TV-en og regionen din har, vises, som i Xbox-dashbordet: PAL-innstillinger, for eksempel, bare på en PAL-konsoll. TV-ens størrelse vises for en TV som oppgir størrelsen sin; Xbox-dashbordet viser den bare for en 3D-TV, siden 3D-spill bruker den. De fleste endringer trer i kraft med en gang.

- **HDTV-innstillinger** viser det skjermen din tar imot, slik Xbox-dashbordet gjør: den beste oppløsningen først som **Optimal oppløsning**, 480p, 720p, 1080i og 1080p (nedtonet når en HDMI-TV ikke tar imot dem), deretter de andre den tar imot. Silverdash360 starter på nytt i den valgte og spør om den skal beholdes. Hvis du ikke svarer ja innen 10 sekunder, som når TV-en ikke viser noe, prøver det konsollens neste timing for den oppløsningen (HDMI, DVI og VGA), og når det ikke finnes flere, går det tilbake til den gamle oppløsningen.
- **PAL-innstillinger**: beholdes også bare hvis du svarer ja innen 10 sekunder.
- **Skjermformat**, **Referansenivåer** og **HDMI-fargerom**: Silverdash360 starter på nytt for å bruke dem.
- **Skjermgjenkjenning** og **3D-TV**: konsollen starter på nytt når du har svart ja til å starte på nytt nå. Slår du av Skjermgjenkjenning, går den til 640 x 480, normalt skjermformat og digital stereo, slik Xbox-dashbordet gjør.
- **Tidssone** og **Sommertid** holder klokken på samme lokale tid, med mindre Xbox Live stiller klokken; da kan heller ikke **Dato og klokkeslett** endres.
- **Oppstart**: fra neste oppstart. Et dashbord som er satt opp med DashLaunch, starter i stedet for Xbox-dashbordet.

- **Nettverksinnstillinger**: **Fullført** på hver side lagrer innstillingene der, og nettverket bruker dem med en gang. **Trådløs** viser nettverkene som blir funnet, sterkeste først; velger du ett, spør det etter nøkkelen og sier så innen 20 sekunder om konsollen koblet seg til det. Konsollen bruker en tilkoblet nettverkskabel i stedet, så med en kabel i blir nettverket bare lagret. **Test tilkoblingen til Xbox Live** kontrollerer nettverket, internett og Xbox Live. **Nettverksstatistikk** gjør det også, og måler så forsinkelse og pakketap, opplastings- og nedlastingshastighet mot testserverne til Xbox Live, og på trådløst signalstyrken og Wi-Fi-hastigheten. Hver test tar omtrent 10 sekunder.

- **Systeminformasjon**: den skjulte **Tilbakestill systeminnstillingene** fra Xbox-dashbordet er her også. Trykk knappesekvensen fra Xbox-dashbordet (LT, RT, X, Y, LB, RB) på siden Systeminformasjon; når du har svart ja, går konsollens innstillinger tilbake til fabrikkinnstillingene, og den starter på nytt. Spillene, profilene og de lagrede spillene dine blir værende.

Tilkoblede enheter er ikke her ennå, heller ikke testene for PC og Windows Media Center i Nettverksinnstillinger, ad hoc-nettverk og trådløse broer.

## Klokken { #the-clock }

En konsoll som har vært uten strøm, kan komme tilbake med en klokke som går flere år feil, og da fungerer ingen sikker tilkobling: ingen bilder, ingen butikk, ingen oppdateringer. Med **Still klokken fra Internett** på, som det er hvis du ikke slår det av, spør Silverdash360 en tidsserver på internett når klokken er eldre enn din versjon av Silverdash360, og stiller den. Ellers lar det klokken være i fred. Tidssonen og sommertiden er konsollens egne innstillinger.

Klokkeslett og datoer skrives slik språket og landet ditt gjør det, og klokken i huben følger konsollens **Tidsformat**.

## Dashbordstil { #dashboard-style }

En dashbordstil bytter ut hele utseendet, med de samme spillene, appene, mediene og innstillingene i. **Dashbordstil** viser dem som ligger i mappen til Silverdash360, og A på en av dem starter Silverdash360 på nytt i den. En ny stil kompileres først for konsollen, noe som tar en stund én gang. Hvis en stil ikke starter, viser Silverdash360 sin egen hub, sier hvorfor og prøver ikke den stilen igjen før du velger den på nytt eller den blir oppdatert.

## Velkomstskjerm { #welcome-screen }

![Velkommen](images/welcome.webp)

Velkomstskjermen, **Velkommen til Silverdash360**, åpnes ved første oppstart med de grunnleggende innstillingene: språket, å stille klokken fra internett og om FTP-serveren starter med Silverdash360, med brukernavnet og passordet når den gjør det. Den åpnes igjen etter en oppdatering som legger til grunnleggende innstillinger, med dem merket **ny**: slik også etter overgangen fra 0.5.0 eller eldre. Fortsett eller B går videre til Silverdash360. **Velkomstskjerm** i innstillingene åpner den når som helst.

## Temaer { #themes }

![Tema](images/theme.webp)

Temaet følger konsolldashbordets eget som standard (**Samme som Xbox-dashbordet**), så bakgrunnsbildene dine blir med. **Tema** viser temaene som er innebygd i konsollens dashbord, og de som er installert på konsollen; A bruker ett. Hver profil tar vare på temaet den valgte, og det gjør også ingen pålogget: logger du av, vises det som ble valgt med ingen pålogget, eller Silverdash360s egne farger hvis ingen ble valgt. De innebygde temaene (Spectrum, Day og Night) leses fra konsolldashbordets egne filer, så de er de som din dashbordversjon har; dashbordets tema Xbox 360 er ikke blant de filene, så Silverdash360 viser sine egne farger for det. De fire bakgrunnsbildene i et tema går til delene slik de gikk til bladene i det første dashbordet: det første (Xbox Lives) til startside, apper og meg, det andre til spill, det tredje til medier og det fjerde (Systems) til innstillinger. Fargene går til Silverdash360s. **Silverdash** er Silverdash360s egne farger og ikke noe bakgrunnsbilde. **Blades (standard)** og **Blades (Carbon)** er farger etter de to stilene i det første Xbox 360-dashbordet, uten bakgrunnsbilde; slik bladene der gjorde, har hver del sin egen farge: meg er Xbox Lives oransje, spill grønn, medier blå, apper Marketplace-bladets og innstillinger System-bladets. Bildetemaer laget i Xbox-dashbordet av dine egne bilder fungerer også. Hvis dashbordets tema for profilen din er en temapakke som ikke lenger er installert, for eksempel en fra et eldre dashbord, viser Silverdash360 sine egne farger, og innstillingene oppgir temaet som mangler.

## Temaredigering { #theme-editor }

**Rediger gjeldende tema**, den første raden i **Tema**, lager et eget tema, med det som vises som utgangspunkt:

![Temaredigering](images/theme-editor.webp)


- **Farger**: aksenten, sekundær tekst, paneler, det valgte panelet og bakgrunnens tre farger. A på en åpner et rutenett med farger; dashbordet tar i bruk hver av dem mens du flytter, A beholder den, og B setter tilbake den gamle.
- **Bakgrunnsbilde 1 til 4**: for startside, apper og meg, for spill, for medier og for innstillinger, slik et temas er. Et bakgrunnsbilde kan være ingen, et JPEG- eller PNG-bilde på konsollens stasjoner (opptil 4 MB), eller et hvilket som helst bakgrunnsbilde fra de innebygde og installerte temaene, som vises bak listen mens du velger.
- **Lagre** gjør det til det egendefinerte temaet for profilen som er logget på (eller for ingen pålogget, når ingen er det), og bruker det. **Lagre også for ingen pålogget** tar også vare på det for når ingen er logget på.
- **Lagre som...** spør etter et navn og lagrer det i Silverdash360 for alle på konsollen; det vises i **Tema** under det navnet. X to ganger på et lagret tema der sletter det.

B går ut uten å lagre og setter tilbake fargene. Når det er lagret, velger **Egendefinert tema** i temalisten det igjen; det vises for en profil som har ett, eller for ingen pålogget når det finnes ett for ingen.

## Lagring { #storage }

![Lagring](images/storage.webp)

Alt som er lagret på konsollen, største først, etter type: spill, apper, spilltillegg, titteloppdateringer, lagrede spill og medier. LB og RB filtrerer det. A åpner tittelen en pakke hører til. Spilltillegg og lagrede spill er slik Silverdash360 sist leste dem: da du åpnet siden for tittelen deres, eller ved siste **Oppdater biblioteket**.

## Filutforsker { #file-browser }

Alle mapper og filer på konsollens stasjoner. A åpner en mappe, spiller av en sang, en video eller et bilde, eller starter en `.xex`, eller en `.xbe` for original Xbox i konsollens emulator. En innholdspakke viser navnet og bildet sitt. En `.xex` eller `.xbe` viser ikonet til spillet eller appen: sitt eget når filen kan leses, ellers bibliotekets eller, når konsollen er på nett, det fra x360db. Filene til de fleste spill er kryptert, så ikonene deres kommer fra de to sistnevnte.

Y på en `.xex` eller `.xbe` legger den til i biblioteket, uansett hvor den ligger: velg **Spill** eller **Apper** for hyllen den skal vises på. Y på en som er lagt til før, flytter den til den andre hyllen, eller **Fjern fra biblioteket** tar den ut igjen; selve filen blir liggende der den er. Se [Dette vises](games-and-apps.md#whats-listed).

Y på en mappe får biblioteket til å søke i den: se [Søkemapper](#scan-folders).

## Søkemapper { #scan-folders }

Silverdash360 ser etter spill og apper i hver stasjons mapper `Games` og `Apps`. Hvis du har dem et annet sted, eller sortert i egne mapper som `Games\360`, legger du til de mappene det skal søkes i:

1. I [filutforskeren](#file-browser) går du til mappen som inneholder spillenes mapper, for eksempel `Hdd1\Games\360`.
2. Merk den (ikke åpne den), og trykk Y.
3. Velg **Søk etter spill** eller **Søk etter apper**.

Hver mappe i den gjennomsøkes da slik de i `Games` gjøres: `default.xex`, eller for apper også den `.xex` som har mappens navn (`Aurora\Aurora.xex`), og vises blant spillene eller appene. Bare mappene rett inni den gjennomsøkes, ikke mapper inni dem. Biblioteket leses på nytt med en gang, og et spill som allerede er funnet et annet sted, vises én gang.

**Søkemapper** i innstillingene viser mappene som gjennomsøkes, med **Legg til en mappe** for å gå til stasjonene. Y på en i listen søker i den etter den andre hyllen, eller **Slutt å søke** tar spillene i den ut av biblioteket; filene blir liggende der de er. En mappe på en USB-stasjon som ikke er koblet til, vises som ikke tilkoblet og gjennomsøkes igjen når den er tilbake.

Spill for original Xbox som ligger som mapper, med en `default.xbe` i stedet for en `default.xex`, blir funnet på samme måte, så `Games\OG` kan også gjennomsøkes etter spill.

## FTP-server { #ftp-server }

FTP-serveren deler konsollens stasjoner mens Silverdash360 kjører. **FTP-server** slår den på og av med A, og viser adressen, brukernavnet og passordet mens den er på. Med **Start FTP-serveren med Silverdash** på starter den av seg selv hver gang.

Brukernavnet er `xbox`, og passordet er seks sifre som lages ved første oppstart; begge forblir de samme til du endrer dem. A på **FTP-brukernavn** eller **FTP-passord** åpner konsollens tastatur for å endre det.

- Koble til med vanlig FTP, for eksempel FileZilla med **Only use plain FTP**; det finnes ingen TLS.
- Hver stasjon er en mappe: `Hdd1`, `Usb0` til `Usb2`, `Mu0`, `Mu1` og `Dvd` (skrivebeskyttet).
- Du kan laste ned, laste opp, gi nytt navn og slette, og lage og fjerne mapper.
- FTP sender passordet ukryptert, så bruk det på et nettverk du stoler på.

## Feilsøkingsserver { #debug-server }

**Feilsøkingsserver**, den siste innstillingen, slår på en TCP-port (4601) som tar imot kommandoer fra en PC: det som tester, `tools\deploy.py` og de andre verktøyene i [kodelageret](https://github.com/Digiex/Silverdash360) bruker (se [Feilsøkingsserver og tester](development.md#debug-server-and-tests)). A slår den på og av med en gang, og den forblir slik du lot den være neste gang Silverdash360 starter. Den er av med mindre du slår den på; bygg laget for testing har den på.

**Den har ikke noe passord.** Mens den er på, kan hvem som helst på nettverket ditt styre Silverdash360, lese filene på konsollens stasjoner og starte programmer. La den være av med mindre du tester eller utvikler, og bruk den da på et nettverk du stoler på.
