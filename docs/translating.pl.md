# Tłumaczenie { #translating }

Silverdash360 może być wyświetlany w każdym języku, dla którego jest tłumaczenie. Przechowuje swoje teksty tak jak własne aplikacje konsoli (na przykład Viaplay): angielski jest wbudowany w `Silverdash360.dll`, a każde tłumaczenie to plik `Strings.<language>.resources` obok `default.xex`. Tekst, którego tłumaczenie jeszcze nie ma, jest pokazywany po angielsku.

Ma tłumaczenia na wszystkie języki, które ma własny panel Xbox 360, i siedem kolejnych:

| | |
|---|---|
| Języki panelu | chiński (uproszczony i tradycyjny), francuski, hiszpański (Ameryka Łacińska i Hiszpania), holenderski, japoński, koreański, niemiecki, norweski, polski, portugalski (Brazylia i Portugalia), rosyjski, szwedzki, turecki, włoski |
| Kolejne | czeski, duński, fiński, grecki, słowacki, ukraiński, węgierski |

Zostały wykonane tłumaczeniem maszynowym, więc przydałoby się spojrzenie rodzimego użytkownika języka: poprawki są bardzo mile widziane (zobacz [Tworzenie tłumaczenia](#making-a-translation)).

## Który język jest pokazywany { #which-language-is-shown }

Wybiera go **Język** w ustawieniach i na ekranie powitalnym. **Taki jak konsola**, ustawienie domyślne, wybiera go tak jak własne aplikacje konsoli:

1. Język regionu konsoli, dla Szwecji i Norwegii oraz dla krajów, w których języku konsola nie ma menu: szwedzki, norweski, duński, fiński, grecki, węgierski, słowacki lub czeski, gdy konsola jest ustawiona na Szwecję, Norwegię, Danię, Finlandię, Grecję, Węgry, Słowację lub Czechy, niezależnie od jej języka. Konsola nie ma Ukrainy, więc ukraiński wybiera się w Język, w ustawieniach.
2. Język konsoli z jej krajem, na przykład `pt-br` dla portugalskiego w Brazylii, a potem sam język (`pt`).
3. Angielski, gdy nie ma tłumaczenia dla żadnego z nich.

Wybranie innego języka uruchamia Silverdash360 ponownie w tym języku. Wybrany język jest zachowywany z innymi ustawieniami; jeśli tłumaczenia już nie ma, używany jest język konsoli.

## Tworzenie tłumaczenia { #making-a-translation }

Teksty są w [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` to angielski. Tłumaczenie to jego kopia nazwana od języka:

1. Skopiuj `Strings.resx` do `Strings.<code>.resx`, na przykład `Strings.fi.resx`. Kod to kod języka, małymi literami: `fi`, `de`, `pt-br`. Silverdash360 szuka tych:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Inny trzeba dodać do `Known` w `src/Silverdash360/Core/Languages.cs`.

2. Przetłumacz każdy `<value>`, a `name` zostaw bez zmian. `<comment>` każdego tekstu mówi, gdzie się pojawia, gdy nie jest to oczywiste. Pominięte teksty są pokazywane po angielsku, więc tłumaczenie można robić po kawałku.
3. `Language.Name` to nazwa języka w nim samym, tak jak pokazuje ją lista języków: `suomi`, `Deutsch` (wielką literą tylko tam, gdzie język ją pisze).

### Odmiany regionalne { #regional-variants }

Gdy język różni się między krajami, jeden plik zawiera pełny język, a drugi, nazwany od kraju, tylko to, co ten kraj mówi inaczej. Każdy tekst z pliku kraju ma pierwszeństwo przed plikiem języka, a plik języka przed angielskim:

| Plik | |
|---|---|
| `Strings.es.resx` | Hiszpański, tak jak pisze się go w Ameryce Łacińskiej |
| `Strings.es-es.resx` | To, co Hiszpania mówi inaczej: `vídeo` zamiast `video` |
| `Strings.pt.resx` | Portugalski, tak jak pisze się go w Brazylii |
| `Strings.pt-pt.resx` | To, co Portugalia mówi inaczej: `ecrã` zamiast `tela`, `ficheiro` zamiast `arquivo` |

Konsola ustawiona na dany kraj wybiera jego plik, więc hiszpańska konsola w Hiszpanii pokazuje `es-es` przed `es`, a w Meksyku lub Argentynie `es`. `Language.Name` każdego pliku nazywa jego odmianę, tak jak pokazuje je lista języków: `español (España)`, `español (Latinoamérica)`. W pliku kraju umieść tylko teksty, które się różnią, i jego `Language.Name`; `tools/strings.py check` mówi, ile ma własnych.

Co zostawić bez zmian:

- `{0}`, `{1}` i tak dalej, czyli wstawiane wartości: nazwa, rozmiar, liczba. Mogą się przesuwać w zdaniu.
- W legendach przycisków na dole strony (`A select   B back`) nazwy przycisków: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` i `BACK` oraz `LEFT`, `RIGHT`, `UP` i `DOWN`, które są rysowane jako strzałki. Po użyciu klawisza lub przycisku pilota są pokazywane jako przyciski tego urządzenia. Każdy element zaczyna się od swoich przycisków, a trzy spacje oddzielają elementy: `A valitse   B takaisin`. Zdanie, które wymienia przycisk (`Press A to ...`), z tego samego powodu zachowuje jego nazwę raz, jako osobne słowo.
- `Controls.Keyboard.Letters` to klawisze klawiatury wyszukiwania, po kolei, dziesięć w rzędzie: litery twojego języka, potem cyfry, na przykład `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` dla fińskiego lub szwedzkiego. Wyszukiwanie ignoruje znaki diakrytyczne, więc zwykłe litery znajdują też nazwy z nimi, a Y na stronie wyszukiwania otwiera własną klawiaturę konsoli dla całej reszty.
- `Format.Date` i `Format.DateTime` to sposób zapisu daty, w niestandardowym formacie .NET: `dd.MM.yyyy` i `dd.MM.yyyy HH:mm` dla fińskiego. Zostaw litery części (`dd`, `MM`, `yyyy`, `HH`, `mm`) i zmieniaj ich kolejność oraz to, co jest między nimi.

Tekst z liczbą ma klucz dla każdej formy, jaką przyjmuje liczba: `.One` i `.Other` w angielskim (`{0} title`, `{0} titles`). Język może mieć inne:

| Język | Formy |
|---|---|
| Większość, na przykład niemiecki, fiński, szwedzki, hiszpański, portugalski europejski | `.One` (1), `.Other` |
| Francuski, portugalski brazylijski | `.One` (0 i 1), `.Other` |
| Japoński, koreański, chiński, turecki | Tylko `.Other` |
| Polski | `.One` (1), `.Few` (2 do 4, 22 do 24...), `.Many` (reszta) |
| Rosyjski, ukraiński | `.One` (1, 21, 31...), `.Few` (2 do 4, 22 do 24...), `.Many` (reszta) |
| Czeski, słowacki | `.One` (1), `.Few` (2 do 4), `.Other` |

Dodaj formy, których potrzebuje twój język, na przykład `Shelf.Titles.Few`; forma, której nie ma, używa `.Other`.

## Wypróbowanie { #trying-it }

Bez kompilacji `tools/strings.py` tworzy plik, który odczytuje Silverdash360:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Skopiuj zapisany przez niego `Strings.fi.resources` do folderu Silverdash360 na konsoli, obok `default.xex` (na przykład przez FTP), uruchom ponownie Silverdash360 i wybierz język w Ustawienia > **Język**.

Kompilacja sama umieszcza każde tłumaczenie w pakiecie, a wydania je mają, więc aktualizacja też je przynosi.

Sprawdź tłumaczenie przed wysłaniem:

```
python tools/strings.py check
```

Mówi, gdy tłumaczenie ma klucz, którego nie ma angielski, albo tekst z innymi `{0}` niż angielski, i ile tekstów jest wciąż po angielsku. Dla programistów sprawdza też, czy każdy klucz używany w kodzie jest w `Strings.resx` i czy każdy klucz stamtąd jest używany.

Wyślij tłumaczenie jako pull request (zobacz [Współtworzenie](contributing.md)) lub załącz je do zgłoszenia.

## Sprawdzanie, czy wszystko jest przetłumaczone { #testing-that-everything-is-translated }

`tools/strings.py pseudo` zapisuje język testowy, `qps`: każdy tekst po angielsku, w nawiasach, ze znakami diakrytycznymi. Tekst, który pojawia się na stronie bez nich, nie został przeniesiony do tekstów. Po kompilacji:

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

zapisuje go do pakietu, więc `tools\deploy.py` go zabiera; wybierz **Pseudo [qps]** w Ustawienia > **Język**. `lang.state` serwera debugowania mówi, który język jest pokazywany i ile ma tekstów, a `lang.pick <code>` wybiera język na następne uruchomienie.

## Przegląd tłumaczenia { #reviewing-a-translation }

Przejrzyj strony w danym języku, na konsoli lub w xenia, szukając tekstu, który się nie mieści: szerszego niż miejsce, które ma, więc uciętego na krawędzi. Najmniej miejsca mają ustawienia, legendy przycisków i przyciski. Skróć taki tekst. `tools/screenshot.py` zapisuje to, co jest na ekranie, jako PNG, z panelu z włączonym serwerem debugowania:

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Chiński, japoński i koreański { #chinese-japanese-and-korean }

Silverdash360 ma własne czcionki, wszystkie na licencji SIL Open Font License, w `src/Silverdash360/Assets/Fonts/Avalonia`: Noto Sans dla alfabetu łacińskiego, greckiego i cyrylicy oraz Noto Sans SC, TC, JP i KR dla chińskiego uproszczonego i tradycyjnego, japońskiego i koreańskiego. Są ograniczone do znaków używanych w ich tekstach i najczęstszych znaków każdego języka, dla nazw gier. Gdy w tekstach pojawią się nowe znaki, utwórz je ponownie z czcionek z [Google Fonts](https://github.com/google/fonts), które wymienia `tools/avalonia_fonts.py`, umieszczonych w osobnym folderze:

```
python tools/avalonia_fonts.py <folder>
```

`tools/strings.py check` mówi, gdy tekst ma znak, którego nie mają czcionki.

## Tłumaczenie dokumentacji { #translating-the-docs }

Te strony też mogą być w innych językach: tłumaczenie strony leży obok niej, nazwane od swojego języka, tak jak `docs/install.es.md` to `docs/install.md` po hiszpańsku, opublikowane pod `/es/install/`. Każda strona oprócz stron Sklep i Na komputerze PC jest w każdym języku aplikacji, przy czym hiszpański i portugalski mają po jednej wersji (chiński to tutaj `zh_TW` i `zh_CN`: motyw strony przyjmuje w nazwie języka tylko litery i `_`). Zachowaj linki przetłumaczonej strony takie jak na stronie angielskiej (`install.md`, `images/home.webp`): prowadzą do strony w tym samym języku, gdy taka jest, a do strony angielskiej, gdy jej nie ma. Nazywaj to, co jest na ekranie, tak jak tłumaczenie aplikacji. Język, którego strona jeszcze nie ma, dodaje się do `languages` wtyczki `i18n` w `mkdocs.yml`, z nazwami jego nawigacji, a słowa motywu (Search docs, Previous, Next...) do `tools/docs_theme_words.json` dla języka, w którym motyw nie ma ich wszystkich.

Zrzuty ekranu na przetłumaczonej stronie są w jej języku: `images/home.es.webp` zamiast `images/home.webp`. `tools/docs_screenshots.py` robi je z działającego panelu z włączonym serwerem debugowania, z [biblioteką testową](development.md#the-test-library) na półkach:

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
