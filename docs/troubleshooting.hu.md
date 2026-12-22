# Hibaelhárítás { #troubleshooting }

## Nem indul el, vagy visszalép a konzol irányítópultjára { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Ellenőrizd, hogy a mappában megvan-e a `Silverdash360-Xbox360-<version>.zip` minden fájlja, például a `default.xex`, a `Silverdash360.dll`, a `.ni.dll` végű fájlok, valamint a `Fonts` és az `ssl` mappa. Ha egy fájl eltűnt, segít, ha a zip teljes tartalmát újra a mappába másolod. Lásd: [Telepítés](install.md).
- A konzolnak homebrew futtatására képesnek kell lennie.
- Ha addig elindult, amíg nem adtál hozzá egy beépülő modult, vagy nem váltottál irányítópult-stílust, lásd a következő részt. Ha csak nem látszik semmi, lásd: [Nincs kép](#no-picture-after-changing-the-display-mode).
- A `default.xex` melletti `default.log` megmutatja, meddig jutott: lásd: [Naplók](#logs).

## Egy beépülő modul vagy irányítópult-stílus óta nem indul el { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Tegyél a `default.xex` mellé egy üres fájlt az alábbi nevek egyikével, FTP-n keresztül vagy egy PC-n, és indítsd el újra:

| Fájl | |
|---|---|
| `plugins-off` | Beépülő modulok nélkül indul |
| `shell-hub` | A Silverdash360 saját hubjával indul, bármi legyen is az **Irányítópult stílusa** |

Ezután kapcsold ki a beépülő modult vagy válassz másik stílust a beállításokban, vagy távolítsd el a beépülő modult az áruházban, majd töröld a fájlt. Amíg nem törlöd, minden indítás nélkülük történik.

A neveknek nincs kiterjesztésük: a Windows egy új fájlhoz hozzáteheti a `.txt` végződést, ezért kapcsold be a Fájlkezelőben a **Fájlnévkiterjesztések** lehetőséget, hogy lásd.

## Kétszer indul el egy beépülő modul hozzáadása után { #it-starts-twice-after-adding-a-plugin }

Az új és a frissített beépülő modulokat és irányítópult-stílusokat az első használatukkor lefordítja a konzolra. A Silverdash360 kiírja, melyiket, lefordítja mindet, és magától újraindul. Addig hagyd bekapcsolva a konzolt. Ez egy beépülő modul minden verziójánál egyszer történik meg, a Silverdash360 frissítése után pedig egyszer az összesnél.

Mindegyikkel legfeljebb kétszer próbálkozik. Amelyiket nem lehet lefordítani, az is fut, csak lassabban.

## Nincs kép a megjelenítési mód módosítása után { #no-picture-after-changing-the-display-mode }

Egy új felbontás 10 másodperc után visszaáll a régire, ha nem jelzed, hogy látod a képet, ezért először várj.

A megtartott módot a Silverdash360 minden indításakor használja, akkor is, ha a konzol közben egy másik tévéhez került. Ha az a tévé nem tudja megjeleníteni, a kép a Silverdash360 indulásakor eltűnik, más alkalmazásokban pedig visszajön. A konzol saját beállításához való visszatéréshez töröld a `Data` mappájából a `display-mode.txt` fájlt. Ha a [hibakereső kiszolgáló](settings.md#debug-server) be van kapcsolva, a `display.clear` egy PC-ről ugyanezt teszi.

## Hiányzik egy játék vagy alkalmazás { #a-game-or-app-is-missing }

- A polcok csak a telepített címeket mutatják. A polcon a BACK, **Megjelenítés**, **Minden** a többit is megmutatja.
- A beállításokban a **Könyvtár frissítése** minden csomagot újra beolvas.
- A homebrew-t a `Hdd1` és az `Usb0`–`Usb2` `Apps` és `Games` mappáiban keresi, mappánként egy `default.xex` fájllal. Egy alkalmazás `Apps` mappabeli, ilyen fájl nélküli mappájának a mappáról elnevezett `.xex` fájl kell (`Aurora\Aurora.xex`), vagy csak egyetlen `.xex`.

## Hiányzik egy kiegészítő, mentés vagy letöltött videó { #an-add-on-save-or-downloaded-video-is-missing }

Induláskor csak új játékokat, alkalmazásokat és témákat keres. Egy cím kiegészítőit, frissítéseit és mentéseit akkor olvassa be újra, amikor megnyitod az oldalát; a beállításokban a **Könyvtár frissítése** mindent beolvas, a letöltött videókat is.

## Nem töltődnek be a borítók, az áruház vagy a frissítések { #art-the-store-or-updates-dont-load }

- Ellenőrizd a konzol dátumát és idejét. A biztonságos kapcsolatok meghiúsulnak, ha az óra éveket téved, ami akkor fordul elő, ha a konzol áram nélkül volt. A beállításokban az **Óra beállítása az internetről**, amely alapértelmezés szerint be van kapcsolva, beállítja az órát, ha az régebbi időt mutat, mint a Silverdash360-verziód; az ennél későbbi hibás időt nem veszi észre, ezért azt a konzol beállításaiban állítsd be.
- A konzolnak csatlakoznia kell az internetre. Xbox LIVE nem kell hozzá, és az Xbox LIVE letiltva is maradhat.

## Hiányzik a borító vagy a téma { #the-box-art-or-the-theme-is-missing }

- A borító az x360db-ből jön, vagy ha onnan nem, az Xbox Marketplace-ről, amikor egy cím először megjelenik, ezért a konzolnak egyszer internetre kell csatlakoznia. Egy cím, amely egyikben sincs meg, a fajtájának megfelelő borítót kap.
- A használatban lévő témát megjegyzi, így induláskor azonnal látszik. Az első alkalommal, vagy egy másik kiválasztása után akkor jelenik meg, amikor megtalálta a csomagját.
- Minden profilnak saját témája van, és a bejelentkezés nélküli állapotnak is: lásd: [Témák](settings.md#themes).

## Nem játszik le egy videót { #a-video-doesnt-play }

- **Ez a videó másolásvédett**: néhány, az Xbox LIVE-on vásárolt videó titkosított, és ezeket csak a konzol saját irányítópultja tudja lejátszani.
- A formátumokat lásd a [Média](media.md#formats) oldalon. A listán halványan megjelenő fájl olyan formátumú, amelyet a Silverdash360 nem tud lejátszani, ilyen például a RealMedia.
- A konzol a grafikus chip segítsége nélkül dekódolja a videót, ezért a nagy bitrátájú 1080p-s fájlok akadozhatnak. Ugyanannak a fájlnak a 720p-s változata simábban megy.

## Nem szerepel egy médiakiszolgáló { #a-media-server-isnt-listed }

Lásd: [Médiakiszolgálók](media.md#media-servers).

## Újrakezdés { #starting-afresh }

A Silverdash360 a beállításait, a beolvasott könyvtárat, a borítókat és a naplóit a `default.xex` melletti `Data` mappában tárolja. Töröld a mappát, vagy egy fájlt belőle, hogy nélküle induljon:

| A `Data` mappában | |
|---|---|
| `settings.txt` | A polcok beállításai és a többi beállításod |
| `library.bin` | A konzol beolvasott játékai, alkalmazásai és egyéb csomagjai, minden profilnál ugyanazok, hogy gyorsan induljon |
| `Profiles` | Minden profil saját csomagjai, például a mentései és témái, profilonként egy fájl |
| `recent.txt` | Amit mostanában a Silverdash360-ból játszottál |
| `Plugins` | Amit az egyes beépülő modulok tárolnak, modulonként egy mappa |
| `store-index.json` | Az áruház alkalmazáslistája, ahogy legutóbb letöltötte |
| `display-mode.txt` | Egy megtartott megjelenítési mód, amelyet a konzol saját beállításai nem tudnak tárolni |
| `ThemeChoice` | Az egyes profilok által választott téma, és a bejelentkezés nélküli állapoté |
| `CurrentTheme` | Az egyes profilok használatban lévő témája, hogy azonnal látsszon |
| `CustomTheme` | A témaszerkesztőben készített témák, az egyes profiloké és a bejelentkezés nélküli állapoté |
| `SavedThemes` | A **Mentés másként...** paranccsal mentett témák, mindenkinek |
| `Art` | A letöltött borítók és áruházi adatok |
| `Screenshots` | A hibakereső kiszolgálón keresztül készített képernyőképek |
| `Logs` | Amit csinált: lásd: [Naplók](#logs) |

## Naplók { #logs }

- A `Data\Logs\silverdash.log` azt tartalmazza, amit a Silverdash360 az aktuális futás során csinált, a `silverdash.log.last` pedig azt, amit az előzőben. Működés közben íródnak, így egy összeomlás után addig a pontig minden megvan bennük.
- A `default.xex` melletti `default.log` ugyanezeket a sorokat és a runtime saját sorait tartalmazza, már a Silverdash360 elindulása előttről is. Ezt érdemes megnézni, ha nem indul el. Az előző futásé a `default.log.last`.
- Ha a Silverdash360 hiba miatt magától leáll, a konzol egy üzenetben megmutatja, mi romlott el, mi a kilépési kód, és melyik naplót érdemes megnézni: azonnal, vagy a Silverdash360 következő indításakor. Egy fénykép róla sokat segít a hibajelentésben. Néhány összeomlás után nem marad üzenet, csak a napló.

## Mi van a mappában { #whats-in-the-folder }

A mappában a Silverdash360 van, és minden, amin fut. A zip fájljain kívül ezek lehetnek benne:

| A mappában | | Törölhető |
|---|---|---|
| `Data` | A beállításaid, a könyvtárad és a borítók: lásd: [Újrakezdés](#starting-afresh) | Igen, de elölről kezdi |
| `bak` | A legutóbbi frissítés előtti verzió: lásd: [Visszatérés](#going-back-to-the-version-before) | Igen |
| `last-exit.txt` | Miért állt le magától az előző futás, a következő indításkor megjelenő üzenethez; az az indítás törli is | Igen |
| `default.log.last` | Az előző futás `default.log` fájlja | Igen |
| `_release` | Egy éppen kicsomagolt frissítés | Igen, ha épp nem fut frissítés. Minden indítás törli |
| `_update` | A fejlesztői eszközök által küldött build | Igen |
| `aot` | Az ehhez a konzolhoz lefordított beépülő modulok | Igen. A következő használatukkor újra lefordítja őket |
| `Plugins`, `Shells` | Beépülő modulok és irányítópult-stílusok | Csak ha el akarod távolítani őket. Az áruházból telepítetteket az áruház távolítja el |

A többit tartsd meg: a `.dll` fájlokat, a `.ni.dll` fájlokat is, az `Assets`, a `Fonts` és az `ssl` mappát (az utóbbiban vannak a tanúsítványok, amelyekkel a biztonságos kapcsolatokat ellenőrzi), valamint a `files.txt` és a `ni.txt` fájlt, a listákat, amelyek alapján egy frissítés dolgozik.

## Visszatérés az előző verzióra { #going-back-to-the-version-before }

Egy frissítés a lecserélt verziót a `default.xex` melletti `bak` mappába teszi. Így térhetsz vissza rá FTP-n keresztül egy PC-ről vagy egy fájlkezelővel a konzolon, amíg a Silverdash360 nem fut:

1. A `Silverdash360` mappában töröld a `default.xex` fájlt és mellőle az összes `.dll` fájlt.
2. Másolj mindent a `bak` mappából a `Silverdash360` mappába, felülírva az ott lévő fájlokat.
3. Indítsd el a `default.xex` fájlt.

A `Data` mappában lévő beállításaid megmaradnak. A `bak` csak a legutóbbi verziót őrzi, a következő frissítésig. Ha PC-ről másolt fájlokkal frissítesz, csak a feleslegessé vált függvénytárak kerülnek oda, ezért ha később esetleg vissza akarsz térni, előbb másold le a mappát a konzolról.

### A 0.5.0-ra, a silverlightos verzióra { #going-back-to-050 }

A 0.5.0-s vagy régebbi verzióról való átállás után a `bak` mappában teljes egészében ott van a 0.5.2, az utolsó silverlightos verzió: a fenti lépésekkel újra elindul. A frissítési képernyőjén felajánlja az új verziót, ahol a **Verzió kihagyása** eléri, hogy ne kérdezzen többet. Az új verzió saját első frissítése után már nincs a `bak` mappában. Azután a régi alapcsomagot másold fel a [kiadások](https://github.com/Digiex/Silverdash360/releases) között található `Silverdash360-0.5.0.zip` tartalmával együtt egy külön mappába, ne az új verzióra.

## A xeniában { #in-xenia }

A xenia emulátorban körül lehet nézni a Silverdash360-ban, de ott nem minden működik: senki sincs bejelentkezve, az áruháznak nincs meghajtója, amelyre telepíthetne, a konzol billentyűzete nem nyílik meg, a **Rendszerbeállítások** Kijelző oldala pedig leállíthatja a futást.

## Ha semmi sem segít { #still-stuck }

Ha az itt leírtak nem segítenek, [jelentsd a problémát](issues.md#reporting-a-problem) a GitHubon; a hibás futásból származó `Logs\silverdash.log.last` sokat segít.
