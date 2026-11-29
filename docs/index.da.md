# Silverdash360

Silverdash360 er et dashboard til Xbox 360: det viser spillene og apps på din konsol, med deres omslagsbilleder, og starter dem. Det afspiller også din musik, dine videoer og billeder, fra konsollens drev og fra medieservere på dit netværk, og deler konsollens drev over FTP. Det er skrevet i C# på konsollens egen Silverlight-platform med [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Hjem](images/home.webp) | ![Spil som omslag](images/games-covers.webp) |
| Hjem: senest spillet og apps | En hylde med omslag, med en overskrift for hvert bogstav |
| ![Spil som liste](images/games-list.webp) | ![Titeloplysninger](images/title-details.webp) |
| Den samme hylde som liste | En titels oplysninger og præstationer |
| ![Medier](images/media.webp) | ![Profil](images/profile.webp) |
| Drevene, medieserverne og downloadede videoer | Din profil og de titler, du har spillet |
| ![Søg](images/search.webp) | ![Indstillinger](images/settings.webp) |
| Søgning, mens du skriver | Indstillinger |
| ![Tema](images/theme.webp) | ![Temaeditor](images/theme-editor.webp) |
| Temaer | Temaeditoren |

## Hvad det gør

- **Spil og apps**: alt, der er installeret på harddisken og USB-drev, Games on Demand, Arcade, Indie og demoer, spil til original Xbox og homebrew i mapperne `Apps` og `Games`, med omslagsbilleder og butiksoplysninger fra Xbox Marketplace. [Spil og apps](games-and-apps.md)
- **Fortsæt**: de titler, du spillede sidst, og disken i drevet, på startsiden.
- **Medier**: musik, videoer og billeder fra drevene, datadiske og DLNA-medieservere som Plex, og de videoer, du downloadede fra Xbox LIVE. [Medier](media.md)
- **Din profil**: gamertag, gamerscore og præstationer. Hver profil har sine egne gemte spil, sit eget tema og sine spillede titler, og Silverdash360 følger med, når du logger på og af fra guiden. Det virker også, når ingen er logget på. [Find rundt](getting-around.md#me)
- **Temaer**: konsoldashboardets temaer med deres baggrunde, de indbyggede Spectrum, Day og Night, det første dashboards Blades-farver og en temaeditor til at blande dine egne, hver profil med sit eget. [Indstillinger](settings.md#themes)
- **FTP-server, filbrowser og lager**: konsollens drev over netværket, hver fil på dem, og hvad der optager pladsen. [Indstillinger](settings.md)
- **Opdateringer**: det siger til, når der er en ny version, og installerer den. [Opdatering](updating.md)
- **Velkomstskærm**: de grundlæggende indstillinger ved første start, og de nye efter en opdatering. [Indstillinger](settings.md#welcome-screen)

## Kom i gang

1. [Installer det](install.md): det kræver en Xbox 360, der kører homebrew, basispakken fra Digiex og den nyeste opdatering fra GitHub.
2. Find rundt: [Find rundt](getting-around.md) viser betjeningen.
3. Hvis noget ikke er, som det skal være, så se [Fejlfinding](troubleshooting.md), og [rapporter det](issues.md) på GitHub, hvis det ikke står der. Idéer til funktioner hører også til der.

Silverdash360 er lavet af [Digiex](https://digiex.net). Kildekoden ligger på [GitHub](https://github.com/Digiex/Silverdash360); se [Udvikling](development.md) for at bygge det selv. Bidrag og pull requests er velkomne: se [Bidrag](contributing.md).
