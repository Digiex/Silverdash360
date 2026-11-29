# Silverdash360

Silverdash360 je dashboard pro Xbox 360: zobrazuje hry a aplikace na konzoli s jejich obaly a spouští je. Také přehrává vaši hudbu, videa a obrázky z jednotek konzole a z mediálních serverů ve vaší síti a sdílí jednotky konzole přes FTP. Je napsaný v C# na vlastní platformě Silverlight konzole pomocí [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Domů](images/home.webp) | ![Hry jako obaly](images/games-covers.webp) |
| Domů: naposledy hrané a aplikace | Police s obaly, s nadpisem pro každé písmeno |
| ![Hry jako seznam](images/games-list.webp) | ![Podrobnosti titulu](images/title-details.webp) |
| Stejná police jako seznam | Podrobnosti a úspěchy titulu |
| ![Média](images/media.webp) | ![Profil](images/profile.webp) |
| Jednotky, mediální servery a stažená videa | Váš profil a tituly, které jste hráli |
| ![Hledat](images/search.webp) | ![Nastavení](images/settings.webp) |
| Hledání během psaní | Nastavení |
| ![Motiv](images/theme.webp) | ![Editor motivů](images/theme-editor.webp) |
| Motivy | Editor motivů |

## Co umí

- **Hry a aplikace**: vše, co je nainstalované na pevném disku a na jednotkách USB, Games on Demand, Arcade, Indie a dema, hry pro původní Xbox a homebrew ve složkách `Apps` a `Games`, s obaly a údaji z obchodu Xbox Marketplace. [Hry a aplikace](games-and-apps.md)
- **Zpět do hry**: tituly, které jste hráli naposledy, a disk v mechanice, na domovské stránce.
- **Média**: hudba, videa a obrázky z jednotek, datových disků a mediálních serverů DLNA, jako je Plex, a videa, která jste stáhli ze služby Xbox LIVE. [Média](media.md)
- **Váš profil**: jmenovka hráče, gamerscore a úspěchy. Každý profil má své vlastní uložené hry, motiv a hrané tituly a Silverdash360 sleduje vaše přihlášení a odhlášení v průvodci (Guide). Funguje i tehdy, když není nikdo přihlášený. [Ovládání](getting-around.md#me)
- **Motivy**: motivy dashboardu konzole s jejich tapetami, jeho vestavěné motivy Spectrum, Day a Night, barvy Blades z prvního dashboardu a editor motivů, ve kterém si namícháte vlastní, každý profil má svůj. [Nastavení](settings.md#themes)
- **Server FTP, prohlížeč souborů a úložiště**: jednotky konzole přes síť, všechny soubory na nich a co zabírá místo. [Nastavení](settings.md)
- **Aktualizace**: oznámí, když je k dispozici nová verze, a nainstaluje ji. [Aktualizace](updating.md)
- **Uvítací obrazovka**: základní nastavení při prvním spuštění a nová nastavení po aktualizaci. [Nastavení](settings.md#welcome-screen)

## Začínáme

1. [Nainstalujte ho](install.md): potřebuje Xbox 360, na kterém běží homebrew, základní balíček z Digiex a nejnovější aktualizaci z GitHubu.
2. Zorientujte se: stránka [Ovládání](getting-around.md) popisuje ovládání.
3. Pokud něco nefunguje, jak má, podívejte se do [Řešení problémů](troubleshooting.md), a pokud to tam není, [nahlaste to](issues.md) na GitHubu. Patří tam i nápady na nové funkce.

Silverdash360 vytváří [Digiex](https://digiex.net). Jeho zdrojový kód je na [GitHubu](https://github.com/Digiex/Silverdash360); pokud si ho chcete sestavit sami, podívejte se na [Vývoj](development.md). Příspěvky a pull requesty jsou vítány: viz [Přispívání](contributing.md).
