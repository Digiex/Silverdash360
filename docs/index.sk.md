# Silverdash360

Silverdash360 je dashboard pre Xbox 360: zobrazuje hry a aplikácie v konzole s ich obalmi a spúšťa ich. Prehráva aj vašu hudbu, videá a obrázky z jednotiek konzoly a z mediálnych serverov vo vašej sieti a zdieľa jednotky konzoly cez FTP. Je napísaný v C# na vlastnej platforme Silverlight konzoly pomocou [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Domov](images/home.webp) | ![Hry ako obaly](images/games-covers.webp) |
| Domov: naposledy hrané a aplikácie | Polica s obalmi, s nadpisom pre každé písmeno |
| ![Hry ako zoznam](images/games-list.webp) | ![Podrobnosti titulu](images/title-details.webp) |
| Tá istá polica ako zoznam | Podrobnosti a úspechy titulu |
| ![Médiá](images/media.webp) | ![Profil](images/profile.webp) |
| Jednotky, mediálne servery a stiahnuté videá | Váš profil a tituly, ktoré ste hrali |
| ![Hľadať](images/search.webp) | ![Nastavenia](images/settings.webp) |
| Hľadanie počas písania | Nastavenia |
| ![Motív](images/theme.webp) | ![Editor motívov](images/theme-editor.webp) |
| Motívy | Editor motívov |

## Čo robí

- **Hry a aplikácie**: všetko, čo je nainštalované na pevnom disku a na jednotkách USB, Games on Demand, Arcade, Indie a demá, hry pre pôvodný Xbox a homebrew v priečinkoch `Apps` a `Games`, s obalmi a údajmi z obchodu Xbox Marketplace. [Hry a aplikácie](games-and-apps.md)
- **Späť do hry**: tituly, ktoré ste hrali naposledy, a disk v mechanike, na domovskej stránke.
- **Médiá**: hudba, videá a obrázky z jednotiek, dátových diskov a mediálnych serverov DLNA, ako je Plex, a videá, ktoré ste stiahli zo služby Xbox LIVE. [Médiá](media.md)
- **Váš profil**: menovka hráča, gamerscore a úspechy. Každý profil má vlastné uložené hry, motív a hrané tituly a Silverdash360 sleduje vaše prihlásenie a odhlásenie v sprievodcovi (Guide). Funguje aj vtedy, keď nie je nikto prihlásený. [Ovládanie](getting-around.md#me)
- **Motívy**: motívy dashboardu konzoly s ich tapetami, jeho vstavané motívy Spectrum, Day a Night, farby Blades z prvého dashboardu a editor motívov, v ktorom si namiešate vlastný, každý profil má svoj. [Nastavenia](settings.md#themes)
- **Server FTP, prehliadač súborov a úložisko**: jednotky konzoly cez sieť, všetky súbory na nich a čo zaberá miesto. [Nastavenia](settings.md)
- **Aktualizácie**: oznámi, keď je k dispozícii nová verzia, a nainštaluje ju. [Aktualizácia](updating.md)
- **Uvítacia obrazovka**: základné nastavenia pri prvom spustení a nové nastavenia po aktualizácii. [Nastavenia](settings.md#welcome-screen)

## Začíname

1. [Nainštalujte ho](install.md): potrebuje Xbox 360, na ktorom beží homebrew, základný balík z Digiex a najnovšiu aktualizáciu z GitHubu.
2. Zorientujte sa: stránka [Ovládanie](getting-around.md) opisuje ovládanie.
3. Ak niečo nefunguje, ako má, pozrite si [Riešenie problémov](troubleshooting.md), a ak to tam nie je, [nahláste to](issues.md) na GitHube. Patria tam aj nápady na nové funkcie.

Silverdash360 vytvára [Digiex](https://digiex.net). Jeho zdrojový kód je na [GitHube](https://github.com/Digiex/Silverdash360); ak si ho chcete zostaviť sami, pozrite si [Vývoj](development.md). Príspevky a pull requesty sú vítané: pozrite si [Prispievanie](contributing.md).
