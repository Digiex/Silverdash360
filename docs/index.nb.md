# Silverdash360

Silverdash360 er et dashbord for Xbox 360: det viser spillene og appene på konsollen din, med omslagsbildene deres, og starter dem. Det spiller også av musikken, videoene og bildene dine, fra konsollens stasjoner og fra medieservere på nettverket ditt, og deler konsollens stasjoner over FTP. Det er skrevet i C# på konsollens egen Silverlight-plattform med [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Startside](images/home.webp) | ![Spill som omslag](images/games-covers.webp) |
| Startside: sist spilt og appene | En hylle med omslag, med en overskrift for hver bokstav |
| ![Spill som liste](images/games-list.webp) | ![Tittelinformasjon](images/title-details.webp) |
| Den samme hyllen som liste | En tittels informasjon og prestasjoner |
| ![Medier](images/media.webp) | ![Profil](images/profile.webp) |
| Stasjonene, medieserverne og nedlastede videoer | Profilen din og titlene du har spilt |
| ![Søk](images/search.webp) | ![Innstillinger](images/settings.webp) |
| Søk mens du skriver | Innstillinger |
| ![Tema](images/theme.webp) | ![Temaredigering](images/theme-editor.webp) |
| Temaer | Temaredigeringen |

## Hva det gjør

- **Spill og apper**: alt som er installert på harddisken og USB-stasjoner, Games on Demand, Arcade, Indie og demoer, spill for original Xbox og homebrew i mappene `Apps` og `Games`, med omslagsbilder og butikkinformasjon fra Xbox Marketplace. [Spill og apper](games-and-apps.md)
- **Fortsett å spille**: titlene du spilte sist, og platen i stasjonen, på startsiden.
- **Medier**: musikk, videoer og bilder fra stasjonene, dataplater og DLNA-medieservere som Plex, og videoene du lastet ned fra Xbox LIVE. [Medier](media.md)
- **Profilen din**: gamertag, gamerscore og prestasjoner. Hver profil har sine egne lagrede spill, sitt eget tema og sine spilte titler, og Silverdash360 følger med når du logger på og av fra guiden. Det fungerer også når ingen er logget på. [Finne frem](getting-around.md#me)
- **Temaer**: konsolldashbordets temaer med bakgrunnsbildene sine, de innebygde Spectrum, Day og Night, Blades-fargene fra det første dashbordet og en temaredigering for å blande dine egne, hver profil med sitt eget. [Innstillinger](settings.md#themes)
- **FTP-server, filutforsker og lagring**: konsollens stasjoner over nettverket, hver fil på dem og hva som tar plassen. [Innstillinger](settings.md)
- **Oppdateringer**: det sier fra når det finnes en ny versjon, og installerer den. [Oppdatering](updating.md)
- **Velkomstskjerm**: de grunnleggende innstillingene ved første oppstart, og de nye etter en oppdatering. [Innstillinger](settings.md#welcome-screen)

## Kom i gang

1. [Installer det](install.md): det trenger en Xbox 360 som kjører homebrew, grunnpakken fra Digiex og den nyeste oppdateringen fra GitHub.
2. Finn frem: [Finne frem](getting-around.md) viser kontrollene.
3. Hvis noe ikke er som det skal, se [Feilsøking](troubleshooting.md), og [rapporter det](issues.md) på GitHub hvis det ikke står der. Ideer til funksjoner hører også hjemme der.

Silverdash360 er laget av [Digiex](https://digiex.net). Kildekoden ligger på [GitHub](https://github.com/Digiex/Silverdash360); se [Utvikling](development.md) for å bygge det selv. Bidrag og pull requests er velkomne: se [Bidra](contributing.md).
