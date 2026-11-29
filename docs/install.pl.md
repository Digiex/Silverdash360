# Instalacja

Silverdash360 składa się z dwóch części: pakietu bazowego ze wszystkim, czego potrzebuje do działania, z [wątku Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), oraz plików najnowszej aktualizacji z [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), które kopiuje się na niego.

## Czego potrzebujesz

- **Konsoli Xbox 360 z obsługą homebrew** (RGH lub JTAG). Silverdash360 nie jest podpisany dla konsoli detalicznej, więc się na niej nie uruchomi.
- **Sposobu na skopiowanie plików na konsolę**, na przykład klienta FTP lub dysku USB.

## 1. Pobierz pakiet bazowy

Pobierz pakiet bazowy, na przykład `Silverdash360-0.1.2-console.zip`, z pierwszego posta [wątku Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) i rozpakuj go. Zawiera folder `Silverdash360` ze wszystkim, czego potrzebuje Silverdash360.

## 2. Dodaj najnowszą aktualizację

Pakiet bazowy nie jest aktualizowany przy każdej wersji, więc dodaj do niego pliki najnowszej. Obok jego folderu `Silverdash360` są dwa skrypty, które to robią: pobierają najnowsze wydanie z GitHub, sprawdzają je i umieszczają jego pliki w folderze:

- **Windows 10 lub nowszy**: kliknij dwukrotnie `install_updates.cmd`.
- **macOS 12 lub nowszy**: kliknij dwukrotnie `install_updates.command`. Jeśli macOS informuje, że nie może sprawdzić, czy plik nie zawiera złośliwego oprogramowania, kliknij go prawym przyciskiem, wybierz **Otwórz**, a potem ponownie **Otwórz**; albo uruchom `bash install_updates.command` w Terminalu.

Tak jak aktualizacja na samej konsoli, pomijają obrazy natywne, gdy środowisko uruchomieniowe pakietu nie jest tym, dla którego zostały utworzone. Uruchom jeden z nich ponownie za każdym razem, gdy pojawi się nowsze wydanie, przed skopiowaniem folderu na konsolę.

Albo ręcznie:

1. Pobierz plik zip [najnowszego wydania](https://github.com/Digiex/Silverdash360/releases/latest) z GitHub, na przykład `Silverdash360-0.1.2.zip`.
2. Rozpakuj całą jego zawartość do folderu `Silverdash360` pakietu bazowego, zastępując istniejące pliki. `LICENSE.md`, `INSTALL.txt` i `NativeImage.txt` można pominąć.

Jeśli najnowsze wydanie ma tę samą wersję co pakiet bazowy, nie ma nic do dodania.

## 3. Skopiuj go na konsolę

Skopiuj folder `Silverdash360` na dysk twardy konsoli, na przykład do `Hdd1:\Apps\Silverdash360`, przez FTP lub z dysku USB.

## 4. Uruchom go

Uruchom `default.xex` z tego folderu za pomocą menedżera plików lub launchera. Przy pierwszym uruchomieniu wita cię kilkoma podstawowymi ustawieniami, takimi jak uruchamianie serwera FTP razem z Silverdash360 (zobacz [Ekran powitalny](settings.md#welcome-screen)), i odczytuje każdy pakiet na konsoli, co przy dużej kolekcji trwa minutę lub dwie; gry i aplikacje pojawiają się w miarę postępu, a kolejne uruchomienia są szybkie.

Silverdash360 przechowuje swoje ustawienia, odczytaną bibliotekę i pobrane okładki w folderze `Data` obok `default.xex`. Usunięcie folderu `Data` sprawia, że zaczyna od nowa.

## Dalej

- Nowe wersje instalują się same, gdy się na to zgodzisz: zobacz [Aktualizacja](updating.md).
- Aby nauczyć się poruszać, zobacz [Poruszanie się](getting-around.md).
- Aby samodzielnie zbudować Silverdash360 lub utworzyć pakiet bazowy z aplikacji, na której działa, zobacz [Rozwój](development.md).
