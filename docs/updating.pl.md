# Aktualizacja { #updating }

Silverdash360 szuka nowej wersji na GitHub kilka sekund po uruchomieniu, gdy na chwilę odłożysz kontroler. Konsola musi mieć połączenie z internetem; Xbox LIVE nie jest potrzebny.

Gdy jest nowa wersja, pokazuje, co w niej nowego, i pyta:

| Wybór | |
|---|---|
| **Aktualizuj teraz** | Pobiera nową wersję, instaluje ją i uruchamia. |
| **Później** (lub B) | Pyta ponownie przy następnym uruchomieniu Silverdash360. |
| **Pomiń tę wersję** | Nie pyta już o tę wersję. Nowsza jest proponowana jak zwykle. |

**Sprawdź aktualizacje** w ustawieniach sprawdza w dowolnym momencie i proponuje też pominiętą wersję.

## Jak instaluje się aktualizacja { #how-an-update-installs }

Silverdash360 pobiera `Silverdash360-Xbox360-<version>.zip` z wydania i, zanim cokolwiek zostanie zmienione, sprawdza go z wydaniem na GitHub: jego rozmiar i SHA-256 muszą się zgadzać. Następnie umieszcza każdy nowy plik obok tego, który zastępuje, zamienia je i uruchamia się ponownie. Plik zip to cały Silverdash360, razem ze środowiskiem uruchomieniowym, na którym działa, i skompilowanym kodem, więc wszystkie części są zastępowane razem. Jeśli któryś krok się nie powiedzie, stare pliki wracają na miejsce i wszystko działa jak wcześniej. Twoje ustawienia i biblioteka w folderze `Data` pozostają bez zmian.

Zastępowane pliki oraz biblioteki, których nowa wersja już nie używa, trafiają do folderu `bak` obok `default.xex`. Do następnej aktualizacji zawiera on wersję, którą miałeś wcześniej, więc możesz [do niej wrócić](troubleshooting.md#going-back-to-the-version-before). Możesz go usunąć.

## Z wersji 0.5.0 lub starszej { #from-050-or-older }

Wersje do 0.5.0 działają na platformie Silverlight. Ich aktualizator nie może zainstalować nowej wersji bezpośrednio, więc odbywa się to w dwóch krokach, obu automatycznych:

1. Stara wersja proponuje aktualizację jak zwykle. **Aktualizuj teraz** instaluje `AutoUpdate.zip` z wydania, czyli ostatnią wersję na Silverlight (0.5.2), której jedynym zadaniem jest przejście dalej, i uruchamia ją.
2. Kilka sekund po pojawieniu się huba 0.5.2 pobiera `Silverdash360-Xbox360-<version>.zip`, instaluje go bez pytania i uruchamia nową wersję. Trwa to minutę lub dwie, dłużej z dysku USB.

Jeśli masz już 0.5.1, nie potrafi ona pobrać nowej wersji: [zaktualizuj ręcznie](#updating-by-hand). Twoje ustawienia pozostaną.

Zostaw konsolę w spokoju, dopóki nowa wersja się nie uruchomi. Jeśli coś pójdzie nie tak, na przykład zerwie się połączenie z siecią, 0.5.2 informuje o tym i działa dalej. Przy następnym uruchomieniu pokazuje ekran aktualizacji, a **Aktualizuj teraz** na nim próbuje ponownie. Jeśli podczas przejścia Silverdash360 zamknie się, zamiast uruchomić się ponownie, uruchom go samodzielnie: kontynuuje od miejsca, w którym przerwał.

Jeśli ekran pozostaje czarny lub zamrożony przez ponad dwie minuty, gdy jedna wersja uruchamia następną, wyłącz konsolę i włącz ją ponownie; przejście będzie kontynuowane samo. Zdarzało się to na konsolach, które uruchamiają Silverdash360 przez DashLaunch i ładują wtyczkę stealth (Proto).

Twoje ustawienia, biblioteka i tematy zostają zachowane. Stara wersja, razem ze swoim środowiskiem uruchomieniowym, jest w folderze `bak`. Ekran powitalny pojawia się jeszcze raz, z nowymi ustawieniami.

## Ręczna aktualizacja { #updating-by-hand }

Gdy konsola nie ma dostępu do internetu, zaktualizuj Silverdash360 za pomocą komputera PC i skopiuj pliki:

1. Pobierz `Silverdash360-Xbox360-<version>.zip` z [najnowszego wydania](https://github.com/Digiex/Silverdash360/releases/latest) na GitHub.
2. Rozpakuj go i skopiuj jego pliki do folderu `Silverdash360` na konsoli, zastępując istniejące pliki.

Twoje ustawienia i biblioteka w jego folderze `Data` pozostają bez zmian. Działa to z każdej starszej wersji, także z tych na Silverlight.

Skrypty `install_updates.cmd` i `install_updates.command` ze starego pakietu bazowego też nadal działają: pobierają `Silverdash360-<version>.zip` z wydania, który zawiera te same pliki.

## Którą wersję masz { #which-version-you-have }

**Wersja** w ustawieniach ją pokazuje, na przykład `1.0.0, kompilacja 120 (commit 7e1b3a3)`.
