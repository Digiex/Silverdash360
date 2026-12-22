# Problemy i pomysły { #problems-and-ideas }

Problemy i prośby o nowe funkcje trafiają do [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), gdzie są śledzone, dopóki nie zostaną naprawione lub zrobione. Potrzebujesz konta GitHub, które jest darmowe. Na pytania i rozmowy o Silverdash360 jest [wątek Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Zanim otworzysz zgłoszenie, przejrzyj [otwarte zgłoszenia](https://github.com/Digiex/Silverdash360/issues), czy go tam już nie ma. 👍 pod zgłoszeniem mówi, że też tego chcesz, a komentarz może dodać, co jest u ciebie inaczej.

## Zgłaszanie problemu { #reporting-a-problem }

Najpierw zajrzyj do [Rozwiązywania problemów](troubleshooting.md). Jeśli tego tam nie ma, [zgłoś problem](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Formularz pyta o:

- **Co się stało** i czego oczekiwałeś zamiast tego.
- **Jak to wywołać**: sekcję, stronę lub tytuł oraz przyciski, które naciskałeś.
- **Wersję**: **Wersja** w ustawieniach, na przykład `1.0.0, kompilacja 700 (commit 3c4fe74)`, i czy zaczęło się to po aktualizacji z 0.5.0 lub starszej. Warto najpierw zaktualizować do [najnowszej wersji](updating.md), bo może to już być naprawione.
- **Konsolę**: **Wersja systemu** w ustawieniach oraz to, czy jest to konsola detaliczna (RGH, JTAG), zestaw deweloperski czy emulator xenia.
- **Styl panelu i wtyczki**, które masz, jeśli jakieś masz: jedno i drugie jest w ustawieniach. Bardzo pomaga informacja, czy bez nich nadal się to dzieje: zobacz [Rozwiązywanie problemów](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Dziennik**, jeśli możesz: `Data\Logs\silverdash.log.last` w folderze Silverdash360, z uruchomienia, w którym coś poszło nie tak, albo `silverdash.log`, gdy wciąż działa. Jeśli Silverdash360 sam się zamknął lub się nie uruchamia, dodaj `default.log` (lub `default.log.last`, z poprzedniego uruchomienia) obok `default.xex` oraz zdjęcie komunikatu, który pokazała konsola, jeśli jakiś był. Skopiuj je przez [serwer FTP](settings.md#ftp-server) i przeciągnij do formularza. Zawierają twój gamertag oraz nazwy twoich gier i aplikacji.

Pomaga też zrzut ekranu lub zdjęcie ekranu.

## Prośba o funkcję { #asking-for-a-feature }

[Poproś o funkcję](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): co chciałbyś, żeby Silverdash360 robił, i w czym by ci to pomogło. Warto wiedzieć, jak robi to interfejs główny konsoli Xbox lub inny panel.

Aby samemu to naprawić lub zrobić, zobacz [Współtworzenie](contributing.md): pull requesty są mile widziane.
