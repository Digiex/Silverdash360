# Řešení problémů { #troubleshooting }

## Nespustí se nebo se vrátí do dashboardu konzole { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Zkontrolujte, že složka obsahuje vše ze základního balíčku (`default.xex`, `xcoreclr.dll`, `agcore.dll` a další) a přes to soubory aktualizace (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Viz [Instalace](install.md).
- Runtime, který jste si vytvořili sami, musí pocházet z Plex v0.0.0.7: viz [Runtime](development.md#the-runtime).
- Na konzoli musí běžet homebrew.

## Chybí hra nebo aplikace { #a-game-or-app-is-missing }

- Police zobrazují jen nainstalované tituly. BACK na polici, **Zobrazit**, **Vše** zobrazí i ostatní.
- **Obnovit knihovnu** v nastavení znovu přečte všechny balíčky.
- Homebrew se hledá ve složkách `Apps` a `Games` na `Hdd1` a `Usb0` až `Usb2`, každý ve vlastní složce s `default.xex`. Složka aplikace v `Apps` bez něj potřebuje `.xex` pojmenovaný podle složky (`Aurora\Aurora.xex`), nebo jen jeden `.xex`.

## Chybí doplněk, uložená hra nebo stažené video { #an-add-on-save-or-downloaded-video-is-missing }

Při spuštění se hledají jen nové hry, aplikace a motivy. Doplňky, aktualizace a uložené hry titulu se znovu načtou, když otevřete jeho stránku; **Obnovit knihovnu** v nastavení přečte vše, i stažená videa.

## Chybí obal nebo motiv { #the-box-art-or-the-theme-is-missing }

- Obal pochází z x360db, jinak z Xbox Marketplace, když se titul zobrazí poprvé, takže konzole jednou potřebuje internet. Titul, který nemá ani jeden, dostane obal podle svého druhu.
- Používaný motiv se ukládá, takže se při spuštění zobrazí hned. Poprvé, nebo po výběru jiného, se zobrazí, jakmile se najde jeho balíček.
- Každý profil má vlastní motiv, stejně jako stav bez přihlášení: viz [Motivy](settings.md#themes).

## Video se nepřehraje { #a-video-doesnt-play }

Formáty, které konzole přehrává, najdete v části [Média](media.md#formats). Soubory MKV a AVI se zobrazují, ale přehrát je nelze.

## Mediální server není v seznamu { #a-media-server-isnt-listed }

Viz [Mediální servery](media.md#media-servers).

## Začít od začátku { #starting-afresh }

Silverdash360 ukládá svá nastavení, načtenou knihovnu, obaly a své protokoly do složky `Data` vedle svého `default.xex`. Smažte složku nebo soubor v ní, aby začal bez nich:

| V `Data` | |
|---|---|
| `settings.txt` | Vaše volby polic a další nastavení |
| `library.bin` | Hry, aplikace a další balíčky konzole, které přečetl, stejné pro každý profil, aby se spouštěl rychle |
| `Profiles` | Vlastní balíčky každého profilu, například jeho uložené hry a motivy, jeden soubor na profil |
| `ThemeChoice` | Motiv, který si vybral každý profil, a ten pro stav bez přihlášení |
| `CurrentTheme` | Používaný motiv každého profilu, aby se zobrazil hned |
| `CustomTheme` | Motivy vytvořené v editoru motivů, každého profilu i stavu bez přihlášení |
| `SavedThemes` | Motivy uložené přes **Uložit jako...**, pro všechny |
| `Art` | Obaly a údaje z obchodu, které stáhl |
| `Logs` | Co dělal: `silverdash.log` pro toto spuštění, `silverdash.log.last` pro předchozí |

Když nic z toho nepomůže, [nahlaste problém](issues.md#reporting-a-problem) na GitHubu; pomůže `Logs\silverdash.log.last` ze spuštění, které se nepovedlo.
