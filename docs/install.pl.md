# Instalacja { #installing }

Silverdash360 to jeden plik do pobrania z [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): folder ze wszystkim, czego potrzebuje, który kopiujesz na konsolę.

## Czego potrzebujesz { #what-you-need }

- **Konsoli Xbox 360 z obsługą homebrew** (RGH lub JTAG). Silverdash360 nie jest podpisany dla konsoli detalicznej, więc się na niej nie uruchomi.
- **Sposobu na skopiowanie plików na konsolę**, na przykład klienta FTP lub dysku USB.

## 1. Pobierz go { #1-download-it }

Ze strony [najnowszego wydania](https://github.com/Digiex/Silverdash360/releases/latest) pobierz **`Silverdash360-Xbox360-<version>.zip`**, na przykład `Silverdash360-Xbox360-1.0.0.zip`, i rozpakuj go do nowego folderu o nazwie `Silverdash360`.

!!! note "Który plik?"
    Wydanie ma kilka plików zip. Do nowej instalacji na konsoli lub do ręcznej aktualizacji potrzebujesz tylko `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` jest dla konsol, na których wciąż działa Silverdash360 0.5.0 lub starszy: ich aktualizator sam go pobiera i przechodzi na nową wersję (zobacz [Aktualizacja](updating.md#from-050-or-older)). Nie instaluj go ręcznie.
    - `Silverdash360-<version>.zip` to te same pliki dla skryptów `install_updates` ze starego pakietu bazowego. Nie potrzebujesz go.
    - `Silverdash360-Windows-<version>.zip` to Silverdash360 na komputer PC: zobacz [Na komputerze PC](pc.md).

    Pakiet bazowy z Digiex nie jest już potrzebny: plik zip ma wszystko, ze swoją licencją w `LICENSE.md`, a licencjami zawartego w nim oprogramowania w `THIRD-PARTY-NOTICES.md` i folderze `licenses`.

## 2. Skopiuj go na konsolę { #2-copy-it-to-the-console }

Skopiuj folder `Silverdash360` na dysk twardy konsoli, na przykład do `Hdd1:\Apps\Silverdash360`, przez FTP lub z dysku USB.

## 3. Uruchom go { #3-start-it }

Uruchom `default.xex` z tego folderu za pomocą menedżera plików lub launchera. Przy pierwszym uruchomieniu wita cię kilkoma podstawowymi ustawieniami, takimi jak uruchamianie serwera FTP razem z Silverdash360 (zobacz [Ekran powitalny](settings.md#welcome-screen)), i odczytuje każdy pakiet na konsoli, co przy dużej kolekcji trwa minutę lub dwie; gry i aplikacje pojawiają się w miarę postępu, a kolejne uruchomienia są szybkie.

Silverdash360 przechowuje swoje ustawienia, odczytaną bibliotekę i pobrane okładki w folderze `Data` obok `default.xex`. Usunięcie folderu `Data` sprawia, że zaczyna od nowa.

## Dalej { #next }

- Nowe wersje instalują się same, gdy się na to zgodzisz: zobacz [Aktualizacja](updating.md).
- Aby nauczyć się poruszać, zobacz [Poruszanie się](getting-around.md).
- Jeśli coś jest nie tak, zobacz [Rozwiązywanie problemów](troubleshooting.md).
- Aby samodzielnie zbudować Silverdash360, zobacz [Rozwój](development.md).
