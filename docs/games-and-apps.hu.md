# Játékok és alkalmazások { #games-and-apps }

A **játékok** és az **alkalmazások** rész polcain minden ott van, ami a konzol merevlemezére és USB-meghajtóira telepítve van. Minden cím borítója az [x360db](https://github.com/xenia-manager/x360db)-ből, az Xbox Marketplace képeinek archívumából származik, vagy ha onnan nem, akkor magáról az Xbox Marketplace-ről, ahonnan a konzol saját irányítópultja is veszi, vagy a csomag saját képéből.

Az **Xbox Dashboard** mindig ott van az alkalmazások között: a konzol saját irányítópultját indítja el a flash memóriájából. Akkor is ezt az irányítópultot indítja el, ha a Silverdash360 van beállítva alapértelmezett irányítópultnak, például a DashLaunch-csal, amikor az alapértelmezett irányítópultra való kilépés nem tenné ezt.

| | |
|---|---|
| ![Játékok borítóként](images/games-covers.webp) | ![Játékok listaként](images/games-list.webp) |
| ![Alkalmazások borítóként](images/apps-covers.webp) | ![Alkalmazások listaként](images/apps-list.webp) |

## Mi szerepel a listán { #whats-listed }

- **Xbox 360-játékok**: telepített lemezek, Games on Demand és Arcade, Indie és XNA játékok, valamint demók.
- **Eredeti Xbox-játékok**, mindegyik külön címként: a telepítettek, és azok, amelyek mappaként vannak meg egy `default.xbe` fájllal a `Games` mappában vagy egy [keresési mappában](settings.md#scan-folders), például `Games\OG\Halo`. Egy mappás játék a `default.xbe` fájlja alapján kap nevet, és a konzol saját eredeti Xbox-emulátorában indul, ahogy az Xbox irányítópult egy lemezt indít: ehhez telepítve kell lennie az emulátornak, és azokat a játékokat futtatja, amelyeket az emulátor támogat.
- **Alkalmazások**, például médiaalkalmazások, amelyeket a címazonosítójuk (title ID) különböztet meg a játékoktól.
- **Homebrew**: egy `default.xex` a meghajtók (`Hdd1`, `Usb0`–`Usb2`) `Apps` és `Games` mappáinak minden mappájában, valamint a közvetlenül az `Apps` mappában lévő `.xex` fájlok. Az `Apps` egy `default.xex` nélküli mappája a mappáról elnevezett `.xex` fájlból indul, például `Aurora\Aurora.xex`, vagy ha ilyen nincs, az egyetlen `.xex` fájljából; ha több is van, és egyik sem a mappáról van elnevezve, nem kerül a listára. Mindegyik a mappájáról kapja a nevét, hacsak egy csomag vagy a profilod nem nevezi el, vagy te nem adsz neki nevet [saját képekkel](#your-own-art-and-details).
- **Keresésre kiválasztott mappák** a [Keresési mappák](settings.md#scan-folders) között, például `Games\360`, amelyekben ugyanúgy keres, mint a `Games` és az `Apps` mappában.
- **Általad hozzáadott futtatható fájlok** a [fájlböngészőben](settings.md#file-browser) az Y gombbal, bárhol is vannak, a kiválasztott polcon: **Játékok** vagy **Alkalmazások**. Egy már az `Apps` vagy a `Games` mappában lévő fájl átkerül a kiválasztott polcra. Egy `default.xex` a mappájáról kapja a nevét, egy másik `.xex` a saját nevét viseli, és mindkettő mellett lehetnek [saját képek](#your-own-art-and-details).
- **QuickBoot-parancsikonok**: azt az alkalmazást vagy játékot mutatják, amelyet elindítanak; egy parancsikon és az általa indított mappa egyszer szerepel.
- **Címek, amelyekből nincs mit elindítani**, például egy játék, amelyből csak mentések vagy kiegészítők maradtak: rejtve vannak, amíg meg nem jeleníted őket a polc beállításaiban.

A Silverdash360 megjegyzi, amit beolvasott, így gyorsan indul. Induláskor a mentett könyvtárat mutatja, és csak azt keresi, ami játékokat és alkalmazásokat indít, valamint a témákat, ahogy jönnek-mennek; egy cím kiegészítőit, frissítéseit és mentéseit akkor listázza újra, amikor megnyitod az oldalát. A beállításokban a **Könyvtár frissítése** mindent újra beolvas.

A borítók és az áruházi adatok a háttérben töltődnek le, és a `Data\Art` mappában maradnak, így utána internet nélkül is megvannak. A borító, a háttér, a szalagkép és a csempe elsősorban az x360db-ből jön, hacsak nincs már meg a Marketplace-ről, egy eredeti Xbox-játék borítója pedig, ha az x360db-ben nincs meg, az [xdb](https://github.com/xemu-project/xdb)-ből. Az áruházi adatok, vagyis a leírás, a műfaj, a fejlesztő, a kiadó és a megjelenés dátuma szintén az x360db-ből jönnek, vagy a Marketplace-ről, ha egy cím nincs meg az x360db-ben; a képernyőképek a Marketplace-ről jönnek. Egy cím, amelyet egyik sem ismer, a fajtájának megfelelő borítót kap az ikonjával vagy a kezdőbetűivel.

## Saját képek és adatok { #your-own-art-and-details }

Egy mappaként meglévő játéknak vagy alkalmazásnak, vagyis egy `default.xex` fájlnak (vagy egy alkalmazás saját `.xex` fájljának, például `Aurora.xex`) az `Apps` vagy a `Games` egy mappájában, lehetnek saját képei, saját neve és saját leírása. Hozz létre a `.xex` mellett egy `Silverdash360Art` nevű mappát, ugyanolyan felépítéssel, mint egy cím mappája az [x360db](https://github.com/xenia-manager/x360db/tree/main/titles)-ben:

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Fájl | Mi ez | Méret |
|---|---|---|
| `artwork\boxart.jpg` | A doboz eleje a cím oldalán | 219 × 300 (vagy ilyen arányú) |
| `artwork\background.jpg` | A cím oldala mögötti háttér | 1280 × 720 |
| `artwork\icon.png` | A csempe a polcokon | 64 × 64 vagy nagyobb, négyzetes |
| `info.json` | A név, a leírás, a kiadó, a fejlesztő, a műfaj és a megjelenés dátuma | |

Minden fájl elhagyható, és a képek az `artwork` helyett közvetlenül a `Silverdash360Art` mappában is lehetnek. A képek JPEG vagy PNG formátumúak, egyenként legfeljebb 8 MB-osak. Egy cím x360db-s mappája úgy, ahogy van, bemásolható: az `info.json` fájlját és az `artwork` mappáját olvassa be a Silverdash360.

Az `info.json` az x360db formátuma: csak a `title` kötelező, minden más elhagyható.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Ami a `Silverdash360Art` mappában van, az előbbre való bárminél, amit letöltött, és a játék fájljaiban szereplő névnél és leírásnál is. A Silverdash360 csak olvassa a mappát, a játék pedig sosem néz bele, így nem zavarja a játék saját fájljait. Az új név akkor jelenik meg, amikor a könyvtár újra beolvasásra kerül, a következő indításkor vagy a **Könyvtár frissítése** után; a képek a cím következő megjelenítésekor látszanak.

## Borítók és lista { #covers-and-lists }

Az Y egy polcot a borítók, vagyis két oldalra görgethető sor, és egy méreteket és teljesítmény-előrehaladást is mutató lista között váltja. Az LT és az RT egyszerre egy képernyőnyit lép.

Egy név szerint rendezett, elég hosszú polcon minden betű címei előtt egy betűcsempe áll. Az A egy betűn csak a betűket mutatja, hogy a polcon ugrálni lehessen; az A ismét egy betűn újra mindent mutat, azzal a betűvel ott, ahol volt.

## A polc beállításai { #the-shelfs-options }

A BACK egy polcon megnyitja a beállításait. Az A módosít egy beállítást, az X egy lépést visszalép, a B pedig befejezi; a polc azonnal követi a változást, és megjegyzi:

| Beállítás | |
|---|---|
| **Megjelenítés** | Telepített címek (alapértelmezés), egy fajta (Xbox 360-játékok, Arcade, Indie és XNA, Demók, Eredeti Xbox, Homebrew), a nem telepített címek, vagy minden |
| **Tárolás helye** | Egy meghajtó, vagy mind |
| **Rendezés** | Név, méret vagy utoljára játszva |
| **Nézet** | Borítók vagy lista |
| **A gomb** | Az A elindítja-e a címet, vagy a részleteit mutatja; a START a másikat teszi |

## Egy cím részletei { #a-titles-details }

Egy cím oldalán ott a háttérképe, az áruház leírása, a fejlesztő, a műfaj és a megjelenés dátuma, valamint két lista, amelyek között az LB és az RB vált: a **teljesítmények**, vagyis az előrehaladásod benne, ha be vagy jelentkezve és játszottál vele, és a **tartalom**, vagyis ami hozzá tárolva van (a játék, a címfrissítések, a kiegészítők, a mentések) a méreteikkel. A **Játék** elindítja; ha a lemeze a meghajtóban van, a **Játék lemezről** is ott van, egy több lemezes játéknál minden lemezhez egy **N. lemez lejátszása**, és egy játék legújabb verziója mellett megtartott minden régebbi verzióhoz egy **N verzió indítása**, ahogy az Arcade-játékoknál előfordul; a **Teljesítmények** és a **Tárolt tartalom** a listákra visz. Egy teljesítmények nélküli címnek, például egy eredeti Xbox-játéknak vagy egy alkalmazásnak, nincs teljesítménylistája.

Az **Átnevezés** a konzol billentyűzetével saját nevet ad a címnek, amelyet ettől kezdve a polcok, a keresés és a cím oldala mutat, minden más helyett. A **Saját nevének használata** visszaadja a korábbi nevét. A nevek a `Data\names.txt` fájlban vannak.

| | |
|---|---|
| ![Teljesítmények](images/title-details.webp) | ![Tárolt tartalom](images/title-content.webp) |

## Lemezek { #discs }

A meghajtóban lévő lemez áll elöl a folytatás sorban, a borítóján egy kis lemezzel. Egy játéklemez elindul; egy fájlokat tartalmazó lemez a médiában nyílik meg; egy DVD-film, egy hang-CD vagy egy eredeti Xbox-lemez a konzol saját lejátszójában indul. Egy több lemezes játék oldalán minden lemezhez van egy **N. lemez lejátszása**. Az Y a kezdőlapon kinyitja és bezárja a tálcát.
