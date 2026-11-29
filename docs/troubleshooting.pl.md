# Rozwiązywanie problemów { #troubleshooting }

## Nie uruchamia się albo wraca do panelu konsoli { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Sprawdź, czy folder ma wszystko z pakietu bazowego (`default.xex`, `xcoreclr.dll`, `agcore.dll` i resztę), a na nich pliki aktualizacji (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Zobacz [Instalacja](install.md).
- Środowisko uruchomieniowe utworzone samodzielnie musi pochodzić z Plex v0.0.0.7: zobacz [Środowisko uruchomieniowe](development.md#the-runtime).
- Konsola musi obsługiwać homebrew.

## Brakuje gry lub aplikacji { #a-game-or-app-is-missing }

- Półki pokazują tylko zainstalowane tytuły. BACK na półce, **Pokaż**, **Wszystko** pokazuje też resztę.
- **Odśwież bibliotekę** w ustawieniach odczytuje ponownie wszystkie pakiety.
- Homebrew jest szukane w folderach `Apps` i `Games` na `Hdd1` i od `Usb0` do `Usb2`, w osobnych folderach z `default.xex` w każdym. Folder aplikacji w `Apps` bez niego potrzebuje pliku `.xex` nazwanego tak jak folder (`Aurora\Aurora.xex`) albo tylko jednego `.xex`.

## Brakuje dodatku, zapisu lub pobranego wideo { #an-add-on-save-or-downloaded-video-is-missing }

Przy uruchomieniu szukane są tylko nowe gry, aplikacje i tematy. Dodatki, aktualizacje i zapisy tytułu są odczytywane ponownie, gdy otworzysz jego stronę; **Odśwież bibliotekę** w ustawieniach odczytuje wszystko, także pobrane wideo.

## Brakuje okładki lub tematu { #the-box-art-or-the-theme-is-missing }

- Okładki pochodzą z x360db albo z Xbox Marketplace przy pierwszym wyświetleniu tytułu, więc konsola potrzebuje internetu raz. Tytuł, którego nie ma żadne z nich, dostaje okładkę swojego rodzaju.
- Używany temat jest zachowywany, więc przy uruchomieniu pojawia się od razu. Za pierwszym razem lub po wybraniu innego pojawia się, gdy zostanie znaleziony jego pakiet.
- Każdy profil ma własny temat, i tak samo stan, gdy nikt nie jest zalogowany: zobacz [Tematy](settings.md#themes).

## Wideo się nie odtwarza { #a-video-doesnt-play }

Formaty, które odtwarza konsola, opisuje strona [Multimedia](media.md#formats). Pliki MKV i AVI są na liście, ale nie można ich odtworzyć.

## Serwera multimediów nie ma na liście { #a-media-server-isnt-listed }

Zobacz [Serwery multimediów](media.md#media-servers).

## Zaczynanie od nowa { #starting-afresh }

Silverdash360 przechowuje swoje ustawienia, odczytaną bibliotekę, okładki i dzienniki w folderze `Data` obok swojego `default.xex`. Usuń folder lub plik w nim, aby zacząć bez niego:

| W `Data` | |
|---|---|
| `settings.txt` | Twoje opcje półek i inne ustawienia |
| `library.bin` | Odczytane gry, aplikacje i inne pakiety konsoli, takie same dla każdego profilu, by szybko się uruchamiał |
| `Profiles` | Własne pakiety każdego profilu, takie jak jego zapisy i tematy, plik na profil |
| `ThemeChoice` | Temat wybrany przez każdy profil i ten na czas, gdy nikt nie jest zalogowany |
| `CurrentTheme` | Używany temat każdego profilu, by pojawiał się od razu |
| `CustomTheme` | Tematy utworzone w edytorze tematów, każdego profilu i dla niezalogowanych |
| `SavedThemes` | Tematy zapisane przez **Zapisz jako...**, dla wszystkich |
| `Art` | Pobrane okładki i szczegóły ze sklepu |
| `Logs` | Co robił: `silverdash.log` dla tego uruchomienia, `silverdash.log.last` dla poprzedniego |

Gdy nic tutaj nie pomaga, [zgłoś problem](issues.md#reporting-a-problem) na GitHub; pomaga `Logs\silverdash.log.last` z uruchomienia, w którym coś poszło nie tak.
