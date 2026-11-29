# Hibaelhárítás { #troubleshooting }

## Nem indul el, vagy visszalép a konzol irányítópultjára { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Ellenőrizd, hogy a mappában megvan-e minden az alapcsomagból (`default.xex`, `xcoreclr.dll`, `agcore.dll` és a többi), és fölöttük a frissítés fájljai (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Lásd: [Telepítés](install.md).
- Egy saját készítésű runtime-nak a Plex v0.0.0.7-ből kell származnia: lásd: [A runtime](development.md#the-runtime).
- A konzolnak homebrew futtatására képesnek kell lennie.

## Hiányzik egy játék vagy alkalmazás { #a-game-or-app-is-missing }

- A polcok csak a telepített címeket mutatják. A polcon a BACK, **Megjelenítés**, **Minden** a többit is megmutatja.
- A beállításokban a **Könyvtár frissítése** minden csomagot újra beolvas.
- A homebrew-t a `Hdd1` és az `Usb0`–`Usb2` `Apps` és `Games` mappáiban keresi, mappánként egy `default.xex` fájllal. Egy alkalmazás `Apps` mappabeli, ilyen fájl nélküli mappájának a mappáról elnevezett `.xex` fájl kell (`Aurora\Aurora.xex`), vagy csak egyetlen `.xex`.

## Hiányzik egy kiegészítő, mentés vagy letöltött videó { #an-add-on-save-or-downloaded-video-is-missing }

Induláskor csak új játékokat, alkalmazásokat és témákat keres. Egy cím kiegészítőit, frissítéseit és mentéseit akkor olvassa be újra, amikor megnyitod az oldalát; a beállításokban a **Könyvtár frissítése** mindent beolvas, a letöltött videókat is.

## Hiányzik a borító vagy a téma { #the-box-art-or-the-theme-is-missing }

- A borító az x360db-ből jön, vagy ha onnan nem, az Xbox Marketplace-ről, amikor egy cím először megjelenik, ezért a konzolnak egyszer internetre kell csatlakoznia. Egy cím, amely egyikben sincs meg, a fajtájának megfelelő borítót kap.
- A használatban lévő témát megjegyzi, így induláskor azonnal látszik. Az első alkalommal, vagy egy másik kiválasztása után akkor jelenik meg, amikor megtalálta a csomagját.
- Minden profilnak saját témája van, és a bejelentkezés nélküli állapotnak is: lásd: [Témák](settings.md#themes).

## Nem játszik le egy videót { #a-video-doesnt-play }

A konzol által lejátszott formátumokat lásd a [Média](media.md#formats) oldalon. Az MKV és az AVI fájlok megjelennek a listán, de nem játszhatók le.

## Nem szerepel egy médiakiszolgáló { #a-media-server-isnt-listed }

Lásd: [Médiakiszolgálók](media.md#media-servers).

## Újrakezdés { #starting-afresh }

A Silverdash360 a beállításait, a beolvasott könyvtárat, a borítókat és a naplóit a `default.xex` melletti `Data` mappában tárolja. Töröld a mappát, vagy egy fájlt belőle, hogy nélküle induljon:

| A `Data` mappában | |
|---|---|
| `settings.txt` | A polcok beállításai és a többi beállításod |
| `library.bin` | A konzol beolvasott játékai, alkalmazásai és egyéb csomagjai, minden profilnál ugyanazok, hogy gyorsan induljon |
| `Profiles` | Minden profil saját csomagjai, például a mentései és témái, profilonként egy fájl |
| `ThemeChoice` | Az egyes profilok által választott téma, és a bejelentkezés nélküli állapoté |
| `CurrentTheme` | Az egyes profilok használatban lévő témája, hogy azonnal látsszon |
| `CustomTheme` | A témaszerkesztőben készített témák, az egyes profiloké és a bejelentkezés nélküli állapoté |
| `SavedThemes` | A **Mentés másként...** paranccsal mentett témák, mindenkinek |
| `Art` | A letöltött borítók és áruházi adatok |
| `Logs` | Amit csinált: `silverdash.log` az aktuális futásról, `silverdash.log.last` az előzőről |

Ha az itt leírtak nem segítenek, [jelentsd a problémát](issues.md#reporting-a-problem) a GitHubon; a hibás futásból származó `Logs\silverdash.log.last` sokat segít.
