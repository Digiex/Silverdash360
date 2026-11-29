# Silverdash360

A Silverdash360 egy irányítópult az Xbox 360-hoz: listázza a konzolodon lévő játékokat és alkalmazásokat a borítóikkal együtt, és elindítja őket. Lejátssza a zenéidet, videóidat és képeidet is a konzol meghajtóiról és a hálózatodon lévő médiakiszolgálókról, és FTP-n keresztül megosztja a konzol meghajtóit. C#-ban íródott, a konzol saját Silverlight platformjára, a [Silverlight360](https://github.com/Digiex/Silverlight360) segítségével.

| | |
|---|---|
| ![Kezdőlap](images/home.webp) | ![Játékok borítóként](images/games-covers.webp) |
| Kezdőlap: a legutóbb játszottak és az alkalmazások | Borítók polca, minden betűnél egy betűfejléccel |
| ![Játékok listaként](images/games-list.webp) | ![Cím részletei](images/title-details.webp) |
| Ugyanaz a polc listaként | Egy cím részletei és teljesítményei |
| ![Média](images/media.webp) | ![Profil](images/profile.webp) |
| A meghajtók, a médiakiszolgálók és a letöltött videók | A profilod és a játszott címeid |
| ![Keresés](images/search.webp) | ![Beállítások](images/settings.webp) |
| Keresés gépelés közben | Beállítások |
| ![Téma](images/theme.webp) | ![Témaszerkesztő](images/theme-editor.webp) |
| Témák | A témaszerkesztő |

## Mire jó

- **Játékok és alkalmazások**: minden, ami a merevlemezre és az USB-meghajtókra van telepítve, Games on Demand, Arcade, Indie és demók, eredeti Xbox-játékok, valamint homebrew az `Apps` és `Games` mappákban, borítókkal és az Xbox Marketplace áruházi adataival. [Játékok és alkalmazások](games-and-apps.md)
- **Folytatás**: a legutóbb játszott címeid és a meghajtóban lévő lemez a kezdőlapon.
- **Média**: zene, videók és képek a meghajtókról, adatlemezekről és DLNA-médiakiszolgálókról, például a Plexről, valamint az Xbox LIVE-ról letöltött videóid. [Média](media.md)
- **A profilod**: gamertag, gamerscore és teljesítmények. Minden profilnak saját mentései, saját témája és saját játszott címei vannak, és a Silverdash360 követi, amikor az Útmutatóból be- vagy kijelentkezel. Akkor is működik, ha senki sincs bejelentkezve. [Eligazodás](getting-around.md#me)
- **Témák**: a konzol irányítópultjának témái a háttérképeikkel, a beépített Spectrum, Day és Night, az első irányítópult Blades színei, és egy témaszerkesztő a saját témáid összeállításához, minden profilnak a sajátja. [Beállítások](settings.md#themes)
- **FTP-kiszolgáló, fájlböngésző és tárhely**: a konzol meghajtói a hálózaton keresztül, a rajtuk lévő összes fájl, és hogy mi foglalja a helyet. [Beállítások](settings.md)
- **Frissítések**: szól, ha új verzió érhető el, és telepíti. [Frissítés](updating.md)
- **Üdvözlőképernyő**: az alapbeállítások az első indításkor, és az újak egy frissítés után. [Beállítások](settings.md#welcome-screen)

## Első lépések

1. [Telepítsd](install.md): egy homebrew futtatására képes Xbox 360 kell hozzá, a Digiex alapcsomagja és a GitHubról a legújabb frissítés.
2. Ismerkedj meg vele: az [Eligazodás](getting-around.md) leírja a vezérlést.
3. Ha valami nem stimmel, nézd meg a [Hibaelhárítás](troubleshooting.md) oldalt, és ha nincs ott, [jelentsd](issues.md) a GitHubon. Az ötletek új funkciókhoz is oda valók.

A Silverdash360-at a [Digiex](https://digiex.net) készíti. A forráskódja a [GitHubon](https://github.com/Digiex/Silverdash360) található; ha magad szeretnéd lefordítani, lásd a [Fejlesztés](development.md) oldalt. A hozzájárulásokat és pull requesteket szívesen fogadjuk: lásd a [Közreműködés](contributing.md) oldalt.
