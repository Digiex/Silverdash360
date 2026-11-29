# Współtworzenie { #contributing }

Wkład jest mile widziany: poprawki, funkcje, dokumentacja, testy na twojej konsoli i dobre zgłoszenia błędów. Pull requesty trafiają na [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Jak pomóc { #ways-to-help }

- **Zgłaszaj problemy i pomysły** w [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): zobacz [Problemy i pomysły](issues.md).
- **Testuj na swojej konsoli**, zwłaszcza z dużą kolekcją, dyskami USB, serwerami multimediów lub tematami, których inni mogą nie mieć, i mów, co działa, a co nie.
- **Przetłumacz go** na swój język: zobacz [Tłumaczenie](translating.md).
- **Ulepszaj dokumentację**: każda strona tutaj ma link do edycji swojego pliku w folderze `docs`.
- **Napraw coś lub dodaj funkcję** za pomocą pull requesta.

## Zanim zaczniesz { #before-you-start }

Przy małej poprawce wystarczy sam pull request. Przy nowej funkcji lub większej zmianie najpierw otwórz [zgłoszenie](https://github.com/Digiex/Silverdash360/issues) albo skomentuj istniejące, abyśmy mogli uzgodnić, jak ma działać, zanim poświęcisz na to czas. Zgłoszenia oznaczone [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) i [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) są dobre na początek.

## Wprowadzanie zmiany { #making-a-change }

1. Zrób fork repozytorium i utwórz gałąź od `master`.
2. Przygotuj kompilację: uruchom `.\tools\Configure.ps1`, który znajduje lub klonuje SDK [Silverlight360](https://github.com/Digiex/Silverlight360) i je konfiguruje, i samodzielnie utwórz środowisko uruchomieniowe (zobacz [Rozwój](development.md#building) i [Środowisko uruchomieniowe](development.md#the-runtime)).
3. Wprowadź zmianę w stylu otaczającego ją kodu.
4. Wypróbuj ją na konsoli z obsługą homebrew lub w [xenia-edge](development.md#running-in-xenia-edge): kompilacja Debug, `tools\deploy.py`, aby umieścić ją na konsoli, i testy w `tests` (zobacz [Serwer debugowania i testy](development.md#debug-server-and-tests)).
5. Zaktualizuj dokumentację w `docs`, gdy zmieniasz to, co użytkownicy widzą lub robią.
6. Otwórz pull request do `master`.

## Pull requesty { #pull-requests }

- Każdy powinien zawierać jedną zmianę, aby łatwo go było przejrzeć; poprawka i niezwiązana z nią funkcja to dwa pull requesty.
- Napisz, co zmienia i dlaczego, które zgłoszenie naprawia (`Fixes #12`) i jak go przetestowałeś: na jakiej konsoli lub w xenia i które zestawy testów przeszły.
- Przy wszystkim, co widać na ekranie, pomagają zrzuty ekranu: `tools\screenshot.py` robi je z działającej kompilacji Debug (zobacz [README testów](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Opisy commitów mówią, co robi zmiana, w krótkim pierwszym wierszu, na przykład „Keep a theme pick for each profile”.
- Musi się kompilować za pomocą `tools\Build.ps1 -Release` bez nowych ostrzeżeń.

## Czego nie można dodać { #what-cant-go-in }

- **Środowiska uruchomieniowego i plików aplikacji dawcy**: `default.xex`, `xcoreclr.dll`, zestawów platformy i wszystkiego innego z aplikacji Plex lub od Microsoft. Digiex nie może ich rozpowszechniać, więc nigdy nie trafiają do repozytorium ani do wydania na GitHub.
- **Kodu ani plików z Xbox 360 SDK** ani z cudzych projektów, których licencje na to nie pozwalają.
- **Niczego pobranego z firmware'u konsoli**, na przykład plików jej panelu: Silverdash360 odczytuje je zamiast tego na konsoli.

## Licencja { #license }

Silverdash360 jest objęty licencją [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) z dodatkowym warunkiem. Otwierając pull request, zgadzasz się, że twój wkład jest objęty tymi samymi warunkami.

## Pytania { #questions }

Pytaj w [wątku Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) lub w zgłoszeniu, nad którym pracujesz.
