# Gry i aplikacje { #games-and-apps }

Sekcje **gry** i **aplikacje** to półki ze wszystkim, co jest zainstalowane na dysku twardym i dyskach USB konsoli. Każdy tytuł ma okładkę z [x360db](https://github.com/xenia-manager/x360db), archiwum grafik ze sklepu Xbox Marketplace, albo z samego Xbox Marketplace, skąd bierze ją własny panel konsoli, albo własny obrazek pakietu.

**Xbox Dashboard** jest zawsze wśród aplikacji: uruchamia własny panel konsoli z jej pamięci flash. Uruchamia ten panel nawet wtedy, gdy Silverdash360 jest ustawiony jako panel domyślny, na przykład za pomocą DashLaunch, czego nie zrobiłoby przejście do panelu domyślnego.

| | |
|---|---|
| ![Gry jako okładki](images/games-covers.webp) | ![Gry jako lista](images/games-list.webp) |
| ![Aplikacje jako okładki](images/apps-covers.webp) | ![Aplikacje jako lista](images/apps-list.webp) |

## Co jest na liście { #whats-listed }

- **Gry na Xbox 360**: zainstalowane płyty, Games on Demand i Arcade, gry Indie i XNA oraz wersje demo.
- **Gry z pierwszej konsoli Xbox**, każda jako osobny tytuł: zainstalowane oraz trzymane jako folder z `default.xbe` w `Games` lub w [skanowanym folderze](settings.md#scan-folders), na przykład `Games\OG\Halo`. Gra w folderze ma nazwę ze swojego `default.xbe` i uruchamia się we własnym emulatorze pierwszej konsoli Xbox, tak jak interfejs główny konsoli Xbox uruchamia płytę: emulator musi być zainstalowany i działają gry, które emulator obsługuje.
- **Aplikacje**, na przykład aplikacje multimedialne, odróżniane od gier po ID tytułu.
- **Homebrew**: `default.xex` w każdym folderze w folderach `Apps` i `Games` dysku (`Hdd1`, `Usb0` do `Usb2`) oraz pliki `.xex` bezpośrednio w `Apps`. Folder w `Apps` bez `default.xex` uruchamia się z pliku `.xex` nazwanego tak jak folder, na przykład `Aurora\Aurora.xex`, a w przeciwnym razie z jego jedynego `.xex`; folder z kilkoma, z których żaden nie ma nazwy folderu, nie jest pokazywany. Każdy ma nazwę swojego folderu, chyba że nazywa go pakiet lub twój profil albo nadasz mu nazwę [własną grafiką](#your-own-art-and-details).
- **Foldery wybrane do skanowania** w [Skanowanych folderach](settings.md#scan-folders), na przykład `Games\360`, przeszukiwane tak jak `Games` i `Apps`.
- **Pliki wykonywalne dodane** w [przeglądarce plików](settings.md#file-browser) przyciskiem Y, gdziekolwiek są, na wybranej półce: **Gry** lub **Aplikacje**. Plik, który już jest w `Apps` lub `Games`, przenosi się na wybraną półkę. `default.xex` ma nazwę swojego folderu, inny `.xex` swoją własną, i każdy może mieć obok [własną grafikę](#your-own-art-and-details).
- **Skróty QuickBoot** są pokazywane jako aplikacja lub gra, którą uruchamiają; skrót i folder, który uruchamia, są na liście raz.
- **Tytuły, których nie da się uruchomić**, na przykład gra, po której zostały tylko zapisy lub dodatki, są ukryte, dopóki nie pokażesz ich w opcjach półki.

Silverdash360 zachowuje to, co odczytał, więc szybko się uruchamia. Przy starcie pokazuje zapisaną bibliotekę i szuka tylko tego, co uruchamia gry i aplikacje, oraz tematów, gdy się pojawiają i znikają; dodatki, aktualizacje i zapisy tytułu są odczytywane ponownie, gdy otworzysz jego stronę. **Odśwież bibliotekę** w ustawieniach odczytuje wszystko ponownie.

Okładki i szczegóły ze sklepu są pobierane w tle i przechowywane w folderze `Data\Art`, więc potem są dostępne bez internetu. Okładka, tło, baner i kafelek pochodzą najpierw z x360db, chyba że są już zachowane z Marketplace, a okładka gry z pierwszej konsoli Xbox, której x360db nie ma, z [xdb](https://github.com/xemu-project/xdb). Szczegóły ze sklepu, czyli opis, gatunek, producent, wydawca i data wydania, też pochodzą z x360db albo z Marketplace dla tytułu, którego x360db nie ma; zrzuty ekranu pochodzą z Marketplace. Tytuł, którego nie zna żadne z nich, dostaje okładkę swojego rodzaju ze swoją ikoną lub inicjałami.

## Własna grafika i szczegóły { #your-own-art-and-details }

Gra lub aplikacja trzymana jako folder, czyli `default.xex` (lub własny `.xex` aplikacji, na przykład `Aurora.xex`) w folderze w `Apps` lub `Games`, może mieć własną grafikę, nazwę i opis. Utwórz folder o nazwie `Silverdash360Art` obok jej `.xex`, ułożony tak jak folder tytułu w [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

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

| Plik | Co to jest | Rozmiar |
|---|---|---|
| `artwork\boxart.jpg` | Przód pudełka na stronie tytułu | 219 na 300 (lub te proporcje) |
| `artwork\background.jpg` | Tło za stroną tytułu | 1280 na 720 |
| `artwork\icon.png` | Kafelek na półkach | 64 na 64 lub większy, kwadratowy |
| `info.json` | Nazwa, opis, wydawca, producent, gatunek i data wydania | |

Każdy plik jest opcjonalny, a obrazy mogą być bezpośrednio w `Silverdash360Art` zamiast w `artwork`. Obrazy to JPEG lub PNG, do 8 MB każdy. Folder tytułu z x360db można skopiować bez zmian: Silverdash360 odczytuje jego `info.json` i folder `artwork`.

`info.json` ma format x360db: wymagany jest tylko `title`, a wszystko inne można pominąć.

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

To, co jest w `Silverdash360Art`, ma pierwszeństwo przed wszystkim, co pobrano, oraz przed nazwą i opisem z plików gry. Silverdash360 tylko odczytuje ten folder, a gra nigdy do niego nie zagląda, więc nie przeszkadza on plikom gry. Nowa nazwa pojawia się po ponownym odczytaniu biblioteki, przy następnym uruchomieniu lub po **Odśwież bibliotekę**; grafika pojawia się przy następnym wyświetleniu tytułu.

## Okładki i listy { #covers-and-lists }

Y przełącza półkę między okładkami, czyli dwoma rzędami przewijanymi w bok, a listą z rozmiarami i postępem osiągnięć. LT i RT przesuwają o ekran naraz.

Półka posortowana według nazwy i wystarczająco długa ma kafelek z literą przed tytułami na każdą literę. A na literze pokazuje same litery, by przeskakiwać po półce; ponowne A na literze pokazuje wszystko, z tą literą tam, gdzie była.

## Opcje półki { #the-shelfs-options }

BACK na półce otwiera jej opcje. A zmienia ustawienie, X cofa je o krok, a B kończy; półka od razu się dostosowuje i je zachowuje:

| Opcja | |
|---|---|
| **Pokaż** | Zainstalowane tytuły (domyślnie), rodzaj (Gry na konsolę Xbox 360, Zręcznościowe, Niezależne i XNA, Wersje demo, Starsza konsola Xbox, Homebrew), tytuły niezainstalowane lub wszystko |
| **Zapisane na** | Jeden dysk lub wszystkie |
| **Sortuj według** | Nazwa, rozmiar lub ostatnio grane |
| **Widok** | Okładki lub lista |
| **Przycisk A** | Czy A uruchamia tytuł, czy pokazuje jego szczegóły; START robi to drugie |

## Szczegóły tytułu { #a-titles-details }

Strona tytułu ma jego tło, opis ze sklepu, producenta, gatunek i datę wydania oraz dwie listy, między którymi przełączają LB i RB: **osiągnięcia**, twoje postępy w nim, gdy jesteś zalogowany i w niego grałeś, oraz **zawartość**, czyli to, co jest dla niego zapisane (gra, aktualizacje tytułu, dodatki, zapisy), z rozmiarami. **Graj** go uruchamia, z **Graj z dysku**, gdy jego płyta jest w napędzie, z **Graj z dysku** dla każdej płyty gry, która ma ich kilka, oraz z **Graj w wersję** dla każdej starszej wersji gry trzymanej obok najnowszej, co zdarza się w grach Arcade; **Osiągnięcia** i **Zapisana zawartość** przechodzą do list. Tytuł bez osiągnięć, na przykład gra z pierwszej konsoli Xbox lub aplikacja, nie ma listy osiągnięć.

**Zmień nazwę** nadaje tytułowi własną nazwę za pomocą klawiatury konsoli, którą odtąd pokazują półki, wyszukiwanie i jego strona, zamiast każdej innej. **Użyj własnej nazwy** przywraca nazwę, którą miał. Nazwy są przechowywane w `Data\names.txt`.

| | |
|---|---|
| ![Osiągnięcia](images/title-details.webp) | ![Zapisana zawartość](images/title-content.webp) |

## Płyty { #discs }

Płyta w napędzie jest pierwsza w „wróć do gry”, z małą płytą na okładce. Płyta z grą się uruchamia; płyta z plikami otwiera się w multimediach; film DVD, płyta audio CD lub płyta z pierwszej konsoli Xbox jest odtwarzana we własnym odtwarzaczu konsoli. Dla gry z kilkoma płytami jej strona ma **Graj z dysku** dla każdej z nich. Y na stronie głównej otwiera i zamyka szufladę.
