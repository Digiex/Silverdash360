# Rozwiązywanie problemów { #troubleshooting }

## Nie uruchamia się albo wraca do panelu konsoli { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Sprawdź, czy folder ma wszystkie pliki z `Silverdash360-Xbox360-<version>.zip`, takie jak `default.xex`, `Silverdash360.dll`, pliki kończące się na `.ni.dll` oraz foldery `Fonts` i `ssl`. Gdy jakiegoś pliku brakuje, pomaga ponowne skopiowanie całej zawartości pliku zip do folderu. Zobacz [Instalacja](install.md).
- Konsola musi obsługiwać homebrew.
- Jeśli uruchamiał się, zanim dodałeś wtyczkę lub zmieniłeś styl panelu, zobacz następną sekcję. Jeśli tylko nic nie widać, zobacz [Brak obrazu](#no-picture-after-changing-the-display-mode).
- `default.log` obok `default.xex` mówi, jak daleko doszedł: zobacz [Dzienniki](#logs).

## Przestał się uruchamiać po dodaniu wtyczki lub zmianie stylu panelu { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Umieść pusty plik o jednej z tych nazw obok `default.xex`, przez FTP lub na komputerze PC, i uruchom go ponownie:

| Plik | |
|---|---|
| `plugins-off` | Uruchamia się bez żadnej wtyczki |
| `shell-hub` | Uruchamia się z własnym hubem Silverdash360, niezależnie od tego, co mówi **Styl panelu** |

Potem wyłącz wtyczkę lub wybierz inny styl w ustawieniach albo usuń wtyczkę w sklepie, i usuń ten plik. Dopóki go nie usuniesz, każde uruchomienie odbywa się bez nich.

Nazwy nie mają rozszerzenia: Windows może dodać `.txt` do nowego pliku, więc włącz **Rozszerzenia nazw plików** w Eksploratorze, aby je zobaczyć.

## Uruchamia się dwa razy po dodaniu wtyczki { #it-starts-twice-after-adding-a-plugin }

Nowe i zaktualizowane wtyczki i style panelu są kompilowane dla konsoli przy pierwszym użyciu. Silverdash360 mówi, które to, kompiluje je wszystkie i sam uruchamia się ponownie. Do tego czasu zostaw konsolę włączoną. Dzieje się to raz dla każdej wersji wtyczki i raz dla wszystkich po aktualizacji samego Silverdash360.

Każda jest próbowana najwyżej dwa razy. Ta, której nie da się skompilować, i tak działa, ale wolniej.

## Brak obrazu po zmianie trybu wyświetlania { #no-picture-after-changing-the-display-mode }

Nowa rozdzielczość wraca do starej po 10 sekundach, jeśli nie potwierdzisz, że ją widzisz, więc najpierw poczekaj.

Tryb, który zachowałeś, jest używany przy każdym uruchomieniu Silverdash360, także po podłączeniu konsoli do innego telewizora. Jeśli ten telewizor nie może go pokazać, obraz znika, gdy uruchamia się Silverdash360, i wraca w innych aplikacjach. Usuń `display-mode.txt` w jego folderze `Data`, aby wrócić do własnego ustawienia konsoli. Gdy [serwer debugowania](settings.md#debug-server) jest włączony, `display.clear` robi to samo z komputera PC.

## Brakuje gry lub aplikacji { #a-game-or-app-is-missing }

- Półki pokazują tylko zainstalowane tytuły. BACK na półce, **Pokaż**, **Wszystko** pokazuje też resztę.
- **Odśwież bibliotekę** w ustawieniach odczytuje ponownie wszystkie pakiety.
- Homebrew jest szukane w folderach `Apps` i `Games` na `Hdd1` i od `Usb0` do `Usb2`, w osobnych folderach z `default.xex` w każdym. Folder aplikacji w `Apps` bez niego potrzebuje pliku `.xex` nazwanego tak jak folder (`Aurora\Aurora.xex`) albo tylko jednego `.xex`.

## Brakuje dodatku, zapisu lub pobranego wideo { #an-add-on-save-or-downloaded-video-is-missing }

Przy uruchomieniu szukane są tylko nowe gry, aplikacje i tematy. Dodatki, aktualizacje i zapisy tytułu są odczytywane ponownie, gdy otworzysz jego stronę; **Odśwież bibliotekę** w ustawieniach odczytuje wszystko, także pobrane wideo.

## Okładki, sklep lub aktualizacje się nie ładują { #art-the-store-or-updates-dont-load }

- Sprawdź datę i godzinę konsoli. Bezpieczne połączenia są odrzucane, gdy zegar myli się o całe lata, co zdarza się, gdy konsola była bez zasilania. **Ustaw zegar z internetu** w ustawieniach, domyślnie włączone, ustawia go, gdy wskazuje datę wcześniejszą niż twoja wersja Silverdash360; zły zegar z datą późniejszą nie jest zauważany, więc ustaw go w ustawieniach konsoli.
- Konsola musi mieć połączenie z internetem. Xbox LIVE nie jest potrzebny i może pozostać zablokowany.

## Brakuje okładki lub tematu { #the-box-art-or-the-theme-is-missing }

- Okładki pochodzą z x360db albo z Xbox Marketplace przy pierwszym wyświetleniu tytułu, więc konsola potrzebuje internetu raz. Tytuł, którego nie ma żadne z nich, dostaje okładkę swojego rodzaju.
- Używany temat jest zachowywany, więc przy uruchomieniu pojawia się od razu. Za pierwszym razem lub po wybraniu innego pojawia się, gdy zostanie znaleziony jego pakiet.
- Każdy profil ma własny temat, i tak samo stan, gdy nikt nie jest zalogowany: zobacz [Tematy](settings.md#themes).

## Wideo się nie odtwarza { #a-video-doesnt-play }

- **Ten film jest chroniony przed kopiowaniem**: niektóre filmy kupione w Xbox LIVE są zaszyfrowane i może je odtworzyć tylko własny panel konsoli.
- Formaty opisuje strona [Multimedia](media.md#formats). Plik pokazywany jako przyciemniony jest w formacie, którego Silverdash360 nie może odtworzyć, takim jak RealMedia.
- Konsola dekoduje wideo bez pomocy układu graficznego, więc pliki 1080p o dużej przepływności mogą się zacinać. Wersja 720p pliku odtwarza się płynniej.

## Serwera multimediów nie ma na liście { #a-media-server-isnt-listed }

Zobacz [Serwery multimediów](media.md#media-servers).

## Zaczynanie od nowa { #starting-afresh }

Silverdash360 przechowuje swoje ustawienia, odczytaną bibliotekę, okładki i dzienniki w folderze `Data` obok swojego `default.xex`. Usuń folder lub plik w nim, aby zacząć bez niego:

| W `Data` | |
|---|---|
| `settings.txt` | Twoje opcje półek i inne ustawienia |
| `library.bin` | Odczytane gry, aplikacje i inne pakiety konsoli, takie same dla każdego profilu, by szybko się uruchamiał |
| `Profiles` | Własne pakiety każdego profilu, takie jak jego zapisy i tematy, plik na profil |
| `recent.txt` | W co ostatnio grałeś z Silverdash360 |
| `Plugins` | Co przechowuje każda wtyczka, folder na wtyczkę |
| `store-index.json` | Lista aplikacji sklepu, ostatnio pobrana |
| `display-mode.txt` | Zachowany przez ciebie tryb wyświetlania, którego nie da się zapisać we własnych ustawieniach konsoli |
| `ThemeChoice` | Temat wybrany przez każdy profil i ten na czas, gdy nikt nie jest zalogowany |
| `CurrentTheme` | Używany temat każdego profilu, by pojawiał się od razu |
| `CustomTheme` | Tematy utworzone w edytorze tematów, każdego profilu i dla niezalogowanych |
| `SavedThemes` | Tematy zapisane przez **Zapisz jako...**, dla wszystkich |
| `Art` | Pobrane okładki i szczegóły ze sklepu |
| `Screenshots` | Zrzuty ekranu wykonane przez serwer debugowania |
| `Logs` | Co robił: zobacz [Dzienniki](#logs) |

## Dzienniki { #logs }

- `Data\Logs\silverdash.log` to zapis tego, co Silverdash360 robił w tym uruchomieniu, a `silverdash.log.last` w poprzednim. Są zapisywane na bieżąco, więc po awarii są kompletne aż do tego momentu.
- `default.log` obok `default.xex` ma te same wiersze oraz wiersze samego środowiska uruchomieniowego, jeszcze sprzed startu Silverdash360. To do niego warto zajrzeć, gdy się nie uruchamia. Ten z poprzedniego uruchomienia to `default.log.last`.
- Gdy Silverdash360 sam się zamknie z powodu błędu, konsola pokazuje komunikat z tym, co poszło nie tak, kodem wyjścia i dziennikiem, do którego trzeba zajrzeć: od razu albo przy następnym uruchomieniu Silverdash360. Jego zdjęcie pomaga w zgłoszeniu problemu. Niektóre awarie nie zostawiają komunikatu, tylko dziennik.

## Co jest w folderze { #whats-in-the-folder }

Folder zawiera Silverdash360 i wszystko, na czym działa. Oprócz plików z pliku zip może mieć:

| W folderze | | Można usunąć |
|---|---|---|
| `Data` | Twoje ustawienia, biblioteka i okładki: zobacz [Zaczynanie od nowa](#starting-afresh) | Tak, ale zaczyna od nowa |
| `bak` | Wersja sprzed ostatniej aktualizacji: zobacz [Powrót](#going-back-to-the-version-before) | Tak |
| `last-exit.txt` | Dlaczego ostatnio sam się zamknął, dla komunikatu przy następnym uruchomieniu, które go usuwa | Tak |
| `default.log.last` | `default.log` z poprzedniego uruchomienia | Tak |
| `_release` | Rozpakowywana aktualizacja | Tak, gdy nie trwa aktualizacja. Każde uruchomienie go usuwa |
| `_update` | Kompilacja wysłana przez narzędzia programistów | Tak |
| `aot` | Wtyczki skompilowane dla tej konsoli | Tak. Zostaną skompilowane ponownie przy następnym użyciu |
| `Plugins`, `Shells` | Wtyczki i style panelu | Tylko aby je usunąć. Te, które zainstalował sklep, usuwa się w sklepie |

Resztę zostaw: pliki `.dll`, także te `.ni.dll`, `Assets`, `Fonts`, `ssl` (certyfikaty, którymi sprawdzane są bezpieczne połączenia) oraz `files.txt` i `ni.txt`, listy, którymi kieruje się aktualizacja.

## Powrót do poprzedniej wersji { #going-back-to-the-version-before }

Aktualizacja umieszcza wersję, którą zastępuje, w folderze `bak` obok `default.xex`. Aby do niej wrócić, przez FTP z komputera PC lub menedżerem plików na konsoli, gdy Silverdash360 nie działa:

1. W folderze `Silverdash360` usuń `default.xex` i wszystkie pliki `.dll` obok niego.
2. Skopiuj wszystko z `bak` do folderu `Silverdash360`, zastępując istniejące pliki.
3. Uruchom `default.xex`.

Twoje ustawienia w `Data` zostają. `bak` przechowuje tylko ostatnią wersję, do następnej aktualizacji. Aktualizacja przez skopiowanie plików z komputera PC umieszcza tam tylko pozostałe, zbędne biblioteki, więc jeśli możesz chcieć wrócić, najpierw skopiuj folder z konsoli.

### Do 0.5.0, wersji na Silverlight { #going-back-to-050 }

Po przejściu z wersji 0.5.0 lub starszej `bak` zawiera całą wersję 0.5.2, ostatnią na Silverlight: powyższe kroki znowu ją uruchamiają. Proponuje ona nową wersję na swoim ekranie aktualizacji, gdzie **Pomiń tę wersję** sprawia, że przestaje pytać. Znika z `bak` po pierwszej aktualizacji samej nowej wersji. Potem skopiuj stary pakiet bazowy z `Silverdash360-0.5.0.zip` z [wydań](https://github.com/Digiex/Silverdash360/releases) do osobnego folderu, a nie na nową wersję.

## W emulatorze xenia { #in-xenia }

W emulatorze xenia można uruchomić Silverdash360, żeby się rozejrzeć, ale nie wszystko tam działa: nikt nie jest zalogowany, sklep nie ma dysku, na którym mógłby instalować, klawiatura konsoli się nie otwiera, a strona Wyświetlacz w **Ustawienia systemu** może zakończyć działanie Silverdash360.

## Nadal nie działa { #still-stuck }

Gdy nic tutaj nie pomaga, [zgłoś problem](issues.md#reporting-a-problem) na GitHub; pomaga `Logs\silverdash.log.last` z uruchomienia, w którym coś poszło nie tak.
