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

Gdy konsola nie ma dostępu do internetu albo żeby aktualizować kopię Silverdash360 na komputerze PC, zaktualizuj pakiet bazowy na komputerze PC i skopiuj go na konsolę. Nie każde wydanie ma nowy pakiet bazowy, więc świeżo pobrany pakiet bazowy też trzeba zaktualizować.

Automatycznie, skryptami pakietu bazowego: obok jego folderu `Silverdash360` są `install_updates.cmd` i `install_updates.command`, które pobierają najnowsze wydanie z GitHub, sprawdzają je i umieszczają jego pliki w folderze.

- **Windows 10 lub nowszy**: kliknij dwukrotnie `install_updates.cmd`.
- **macOS 12 lub nowszy**: kliknij dwukrotnie `install_updates.command`. Jeśli macOS informuje, że nie może sprawdzić, czy plik nie zawiera złośliwego oprogramowania, kliknij go prawym przyciskiem, wybierz **Otwórz**, a potem ponownie **Otwórz**; albo uruchom `bash install_updates.command` w Terminalu.

Albo ręcznie:

1. Pobierz plik zip [najnowszego wydania](https://github.com/Digiex/Silverdash360/releases/latest) z GitHub, na przykład `Silverdash360-0.5.0.zip`.
2. Rozpakuj całą jego zawartość do folderu `Silverdash360`, zastępując istniejące pliki. `LICENSE.md`, `INSTALL.txt` i `NativeImage.txt` można pominąć.

Następnie skopiuj folder `Silverdash360` na konsolę w miejsce starego, zastępując jego pliki. Twoje ustawienia i biblioteka w jego folderze `Data` pozostają bez zmian. Pliki środowiska uruchomieniowego są takie same w każdym pakiecie bazowym, więc starszy pakiet bazowy zaktualizowany w ten sposób jest równie dobry jak nowy.

Jeśli zainstalowałeś Silverdash360 na środowisku uruchomieniowym utworzonym samodzielnie zamiast na pakiecie bazowym i nie jest ono takie samo jak to, które podaje `NativeImage.txt`, pomiń `Silverdash360.ni.dll`: z nim Silverdash360 nie uruchamia się na innym środowisku uruchomieniowym. Skrypty pomijają go same.

Wersja 0.1.0 nie szuka aktualizacji, więc aktualizację z niej do 0.1.1 lub nowszej wykonuje się raz ręcznie.

## Którą wersję masz

**Wersja** w ustawieniach ją pokazuje, na przykład `0.1.1, kompilacja 50 (commit 80c3ccc)`.
