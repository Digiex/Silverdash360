# Aktualizacja

Silverdash360 szuka nowej wersji na GitHub kilka sekund po uruchomieniu, gdy na chwilę odłożysz kontroler. Konsola musi mieć połączenie z internetem; Xbox LIVE nie jest potrzebny.

Gdy jest nowa wersja, pokazuje, co w niej nowego, i pyta:

| Wybór | |
|---|---|
| **Aktualizuj teraz** | Pobiera nową wersję, instaluje ją i uruchamia. Trwa to kilka sekund. |
| **Później** (lub B) | Pyta ponownie przy następnym uruchomieniu Silverdash360. |
| **Pomiń tę wersję** | Nie pyta już o tę wersję. Nowsza jest proponowana jak zwykle. |

**Sprawdź aktualizacje** w ustawieniach sprawdza w dowolnym momencie i proponuje też pominiętą wersję.

## Jak instaluje się aktualizacja

Zanim cokolwiek zostanie zmienione, aktualizacja jest sprawdzana z wydaniem na GitHub: jej rozmiar i SHA-256 muszą się zgadzać. Następnie Silverdash360 umieszcza każdy nowy plik obok tego, który zastępuje, zamienia je i uruchamia się ponownie. Obraz natywny wydania, `Silverdash360.ni.dll` (kod Silverdash360 skompilowany za pomocą [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), który działa znacznie szybciej), jest instalowany tylko wtedy, gdy konsola ma środowisko uruchomieniowe, dla którego został skompilowany, czyli to z pakietu bazowego; w przeciwnym razie Silverdash360 go pomija i działa bez niego, wolniej. Jeśli któryś krok się nie powiedzie, stare pliki wracają na miejsce i wszystko działa jak wcześniej. Twoje ustawienia i biblioteka w folderze `Data` pozostają bez zmian.

## Ręczna aktualizacja

Na komputerze PC `install_updates.cmd` (Windows) lub `install_updates.command` (macOS) z pakietu bazowego umieszcza najnowsze wydanie w jego folderze `Silverdash360`, do skopiowania na konsolę: zobacz [Dodaj najnowszą aktualizację](install.md#2-dodaj-najnowsza-aktualizacje). Ręcznie: pobierz plik zip [najnowszego wydania](https://github.com/Digiex/Silverdash360/releases/latest) i skopiuj jego zawartość na pliki w folderze Silverdash360 na konsoli, zastępując je. Pliki środowiska uruchomieniowego pozostają bez zmian. Jeśli zainstalowałeś Silverdash360 na środowisku uruchomieniowym utworzonym samodzielnie zamiast na pakiecie bazowym i nie jest ono takie samo jak to, które podaje `NativeImage.txt`, pomiń `Silverdash360.ni.dll`: z nim Silverdash360 nie uruchamia się na innym środowisku uruchomieniowym.

Wersja 0.1.0 nie szuka aktualizacji, więc aktualizację z niej do 0.1.1 lub nowszej wykonuje się raz ręcznie.

## Którą wersję masz

**Wersja** w ustawieniach ją pokazuje, na przykład `0.1.1, kompilacja 50 (commit 80c3ccc)`.
