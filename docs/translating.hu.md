# Fordítás { #translating }

A Silverdash360 bármelyik nyelven megjeleníthető, amelyhez van fordítás. A szövegeit ugyanúgy tárolja, mint a konzol saját alkalmazásai (például a Viaplayé): az angol a `Silverdash360.dll` része, minden fordítás pedig egy `Strings.<language>.resources` fájl a `default.xex` mellett. Egy szöveg, amely egy fordításban még nincs meg, angolul jelenik meg.

Minden olyan nyelvre van fordítása, amelyen az Xbox 360 saját irányítópultja megjelenik, és még hétre:

| | |
|---|---|
| Az irányítópultéi | Kínai (egyszerűsített és hagyományos), holland, francia, német, olasz, japán, koreai, norvég, lengyel, portugál (Brazília és Portugália), orosz, spanyol (Latin-Amerika és Spanyolország), svéd, török |
| További | Cseh, dán, finn, görög, magyar, szlovák, ukrán |

Ezek gépi fordítással készültek, ezért jól jönne, ha egy anyanyelvi beszélő átnézné őket: a javításokat nagyon szívesen fogadjuk (lásd: [Fordítás készítése](#making-a-translation)).

## Melyik nyelv jelenik meg { #which-language-is-shown }

A beállításokban és az üdvözlőképernyőn a **Nyelv** választja ki. A **Mint a konzolon**, az alapértelmezés, úgy választ, ahogy a konzol saját alkalmazásai:

1. A konzol területi beállításának nyelve Svédország és Norvégia esetén, valamint azoknál az országoknál, amelyek nyelvén a konzolnak nincsenek menüi: svéd, norvég, dán, finn, görög, magyar, szlovák vagy cseh, ha a konzol Svédországra, Norvégiára, Dániára, Finnországra, Görögországra, Magyarországra, Szlovákiára vagy Csehországra van állítva, bármi legyen is a nyelve. A konzolon nincs Ukrajna, ezért az ukrán nyelvet a beállításokban, a Nyelv alatt kell kiválasztani.
2. A konzol nyelve az országával, például `pt-br` a brazíliai portugálhoz, majd csak a nyelv (`pt`).
3. Angol, ha egyikhez sincs fordítás.

Egy másik nyelv kiválasztásakor a Silverdash360 azon a nyelven indul újra. A kiválasztott nyelvet a többi beállítással együtt megjegyzi; egy már nem létező fordítás helyett a konzol nyelvére vált vissza.

## Fordítás készítése { #making-a-translation }

A szövegek az [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings) mappában vannak. A `Strings.resx` az angol. Egy fordítás ennek a nyelvéről elnevezett másolata:

1. Másold a `Strings.resx` fájlt `Strings.<code>.resx` néven, például `Strings.fi.resx`. A kód a nyelvé, kisbetűvel: `fi`, `de`, `pt-br`. A Silverdash360 ezeket keresi:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Egy másikat hozzá kell adni a `src/Silverdash360/Core/Languages.cs` fájlban a `Known` listához.

2. Fordítsd le az összes `<value>` értéket, a `name` értékeket pedig hagyd, ahogy vannak. Minden szöveg `<comment>` eleme megmondja, hol jelenik meg, ha ez nem egyértelmű. A kihagyott szövegek angolul jelennek meg, így egy fordítás részletekben is elkészíthető.
3. A `Language.Name` a nyelv saját neve, ahogy a nyelvlista mutatja: `suomi`, `Deutsch` (nagybetűvel csak ott, ahol a nyelv nagybetűvel írja).

### Regionális változatok { #regional-variants }

Ahol egy nyelv országonként eltér, az egyik fájl a teljes nyelv, egy másik, az ország nevét viselő pedig csak azt tartalmazza, amit az az ország másként mond. Az ország fájljának minden szövege előbbre való a nyelvénél, a nyelvé pedig az angolnál:

| Fájl | |
|---|---|
| `Strings.es.resx` | Spanyol, ahogy Latin-Amerikában írják |
| `Strings.es-es.resx` | Amit Spanyolország másként mond: `vídeo` a `video` helyett |
| `Strings.pt.resx` | Portugál, ahogy Brazíliában írják |
| `Strings.pt-pt.resx` | Amit Portugália másként mond: `ecrã` a `tela` helyett, `ficheiro` az `arquivo` helyett |

Egy országra állított konzol az ország fájlját választja, így egy spanyolországi spanyol konzol az `es-es` fájlt mutatja az `es` fölött, egy mexikói vagy argentin pedig az `es` fájlt. Minden fájl `Language.Name` értéke a saját változatát nevezi meg, ahogy a nyelvlista mutatja őket: `español (España)`, `español (Latinoamérica)`. Egy ország fájljába csak az eltérő szövegeket tedd, és a `Language.Name` értékét; a `tools/strings.py check` megmondja, hány saját szöveg van benne.

Amit változatlanul kell hagyni:

- A `{0}`, `{1}` és így tovább, a beillesztett értékek: egy név, egy méret, egy szám. A mondaton belül áthelyezhetők.
- Az oldalak alján lévő gombfeliratokban (`A select   B back`) a gombok neve: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` és `BACK`, valamint a `LEFT`, a `RIGHT`, az `UP` és a `DOWN`, amelyek nyilakként jelennek meg. Egy billentyű vagy egy távirányítógomb megnyomása után annak az eszköznek a gombjaiként látszanak. Minden elem a gombjaival kezdődik, az elemeket pedig három szóköz választja el: `A valitse   B takaisin`. Egy gombot megnevező mondat (`Press A to ...`) ugyanezért egyszer, önálló szóként tartalmazza a nevét.
- A `Controls.Keyboard.Letters` a keresőbillentyűzet billentyűi, sorrendben, soronként tíz: a nyelved betűi, majd a számjegyek, például `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` a finnhez vagy a svédhez. A keresés figyelmen kívül hagyja az ékezeteket, így az ékezet nélküli betűk az ékezetes neveket is megtalálják, a keresőoldalon pedig az Y minden máshoz megnyitja a konzol saját billentyűzetét.
- A `Format.Date` és a `Format.DateTime` azt adja meg, hogyan íródik egy dátum, a .NET egyéni formátumában: `dd.MM.yyyy` és `dd.MM.yyyy HH:mm` a finnhez. A részek betűit (`dd`, `MM`, `yyyy`, `HH`, `mm`) hagyd meg, és a sorrendjüket és a közöttük lévő jeleket változtasd.

Egy számot tartalmazó szövegnek minden alakhoz, amelyet a szám felvesz, saját kulcsa van: angolul `.One` és `.Other` (`{0} title`, `{0} titles`). Egy nyelvnek lehetnek más alakjai is:

| Nyelv | Alakok |
|---|---|
| A legtöbb, például a német, a finn, a svéd, a spanyol és az európai portugál | `.One` (1), `.Other` |
| Francia, brazíliai portugál | `.One` (0 és 1), `.Other` |
| Japán, koreai, kínai, török | Csak `.Other` |
| Lengyel | `.One` (1), `.Few` (2–4, 22–24...), `.Many` (a többi) |
| Orosz, ukrán | `.One` (1, 21, 31...), `.Few` (2–4, 22–24...), `.Many` (a többi) |
| Cseh, szlovák | `.One` (1), `.Few` (2–4), `.Other` |

Add hozzá azokat az alakokat, amelyekre a nyelvednek szüksége van, például `Shelf.Titles.Few`; ahol egy alak hiányzik, a `.Other` lesz használva.

## Kipróbálás { #trying-it }

Build nélkül a `tools/strings.py` elkészíti azt a fájlt, amelyet a Silverdash360 beolvas:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Másold az általa írt `Strings.fi.resources` fájlt a konzolon a Silverdash360 mappájába, a `default.xex` mellé (például FTP-n), indítsd újra a Silverdash360-at, és válaszd ki a nyelvet a Beállítások > **Nyelv** alatt.

Egy build minden fordítást magától a csomagba tesz, és a kiadásokban is benne vannak, így egy frissítés is elhozza őket.

Beküldés előtt ellenőrizd a fordítást:

```
python tools/strings.py check
```

Megmondja, ha egy fordításban olyan kulcs van, amely az angolban nincs, vagy olyan szöveg, amelyben más `{0}`-k vannak, mint az angolban, és hogy hány szöveg van még angolul. Fejlesztőknek azt is ellenőrzi, hogy a kód által használt minden kulcs megvan-e a `Strings.resx` fájlban, és hogy az ott lévők mindegyike használatban van-e.

Egy fordítást pull requestként küldj be (lásd: [Közreműködés](contributing.md)), vagy csatold egy issue-hoz.

## Annak ellenőrzése, hogy minden le van-e fordítva { #testing-that-everything-is-translated }

A `tools/strings.py pseudo` egy tesztnyelvet ír, a `qps` nyelvet: minden szöveg angolul, zárójelben, ékezetekkel. Ami egy oldalon ezek nélkül jelenik meg, az nem került át a szövegek közé. Egy build után:

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

ez a csomagba írja, így a `tools\deploy.py` is viszi; válaszd a **Pseudo [qps]** nyelvet a Beállítások > **Nyelv** alatt. A hibakereső kiszolgáló `lang.state` parancsa megmondja, melyik nyelv látszik és hány szövege van, a `lang.pick <code>` pedig kiválaszt egyet a következő indításra.

## Fordítás átnézése { #reviewing-a-translation }

Nézd végig az oldalakat az adott nyelven, konzolon vagy a xeniában, olyan szöveget keresve, amely nem fér el: szélesebb a helyénél, így a szélén levágódik. A beállításokban, a gombfeliratokban és a gombokon van a legkevesebb hely. Az ilyen szöveget rövidítsd le. A `tools/screenshot.py` PNG-ként menti, ami a képernyőn van, egy bekapcsolt hibakereső kiszolgálójú irányítópultról:

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Kínai, japán és koreai { #chinese-japanese-and-korean }

A Silverdash360 saját betűtípusokat hoz magával, mindet SIL Open Font License alatt, az `src/Silverdash360/Assets/Fonts/Avalonia` mappában: a Noto Sans a latin, a görög és a cirill betűkhöz, a Noto Sans SC, TC, JP és KR pedig az egyszerűsített és a hagyományos kínaihoz, a japánhoz és a koreaihoz való. A szövegeik által használt karakterekre és az egyes nyelvek leggyakoribb karaktereire vannak szűkítve, ez utóbbiakra a játékok nevei miatt. Ha a szövegekbe új karakterek kerülnek, készítsd el őket újra a [Google Fonts](https://github.com/google/fonts) betűtípusaiból, amelyeket a `tools/avalonia_fonts.py` sorol fel, egy külön mappában:

```
python tools/avalonia_fonts.py <folder>
```

A `tools/strings.py check` megmondja, ha egy szövegben olyan karakter van, amely a betűtípusokban nincs meg.

## A dokumentáció fordítása { #translating-the-docs }

Ezek az oldalak is lehetnek más nyelveken: egy oldal fordítása mellette van, a nyelvéről elnevezve, ahogy a `docs/install.es.md` a `docs/install.md` spanyolul, amely a `/es/install/` címen jelenik meg. „Az áruház” és a „PC-n” kivételével minden oldal megvan az alkalmazás minden nyelvén, a spanyol és a portugál egy-egy változattal (a kínai itt `zh_TW` és `zh_CN`: a webhely témája egy nyelv nevében csak betűket és `_` jelet fogad el). Egy lefordított oldal hivatkozásai maradjanak ugyanazok, mint az angol oldalon (`install.md`, `images/home.webp`): az azonos nyelvű oldalra visznek, ahol van ilyen, és az angol oldalra, ahol nincs. A képernyőn látható dolgokat úgy nevezd meg, ahogy az alkalmazás fordítása. Egy nyelvet, amely még nincs meg a webhelyen, az `mkdocs.yml` fájlban az `i18n` bővítmény `languages` listájához kell hozzáadni, a navigáció neveivel, a téma szavait (Search docs, Previous, Next...) pedig a `tools/docs_theme_words.json` fájlhoz, ha a téma nem tartalmazza őket mind az adott nyelven.

Egy lefordított oldal képernyőképei az oldal nyelvén vannak: `images/home.es.webp` az `images/home.webp` helyett. A `tools/docs_screenshots.py` egy futó, bekapcsolt hibakereső kiszolgálójú irányítópultról készíti el őket, a polcokon a [tesztkönyvtárral](development.md#the-test-library):

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
