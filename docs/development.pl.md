# Rozwój { #development }

Silverdash360 jest napisany w C# i XAML na .NET 10 i Avalonia i budowany dla Xbox 360 za pomocą [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Kompilacja { #building }

Potrzebujesz systemu Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) i Xbox360ADK w folderze o nazwie `Xbox360ADK` obok tego repozytorium albo w dowolnym innym miejscu, gdy jego folder podaje zmienna środowiskowa `ADK360`. Zip z [wydań](https://github.com/Digiex/Xbox360ADK/releases) ADK ma już zbudowane środowisko uruchomieniowe konsoli; klon jego repozytorium wymaga [zbudowania go ze źródeł](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). Kompilacja z wyprzedzeniem wymaga też [xenia-edge](https://github.com/has207/xenia-edge), którego położenie podaje się ADK raz, z jego folderu w PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Potem, z tego samego folderu:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Pakiet jest w `src\Silverdash360\bin\Release\xbox\`: zawiera wszystko, na czym działa Silverdash360, więc skopiuj ten folder na konsolę i uruchom jego `default.xex`.

- `-Aot` kompiluje kod z wyprzedzeniem do obrazów natywnych, plików `.ni.dll`. Kompilator jest własnym kompilatorem konsoli, więc działa w xenia albo na konsoli deweloperskiej z `-CompileOn Devkit`. `aot-assemblies.txt` wymienia zestawy, które kompiluje, a `app.aotprofile` metody. Zobacz stronę [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) w dokumentacji ADK.
- Bez tej opcji kompilacja jest szybsza i nie potrzebuje xenia, ale konsola kompiluje kod w trakcie działania: Silverdash360 uruchamiał się wtedy 18 sekund, a z nią około 5.
- Serwer debugowania jest wyłączony, dopóki Ustawienia > **Serwer debugowania** go nie włączy. Plik o nazwie `debug-server` obok `default.xex` włącza go przy każdym uruchomieniu, dopóki tam jest, do testów. Serwer nie ma hasła, więc nie zostawiaj tego pliku w kompilacjach dla innych.

Wersja na komputer PC to osobny projekt: zobacz [Na komputerze PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) zawiera notatki o tym, jak powstała wersja na konsolę i co zmierzono, a [PLUGINS.md](../PLUGINS.md) opisuje tworzenie wtyczek i stylów panelu.

## Wydawanie { #releasing }

1. Testy przechodzą na konsoli, także zwykłej, nie tylko deweloperskiej (`tests/run_tests.py`), z kompilacją, która ma zostać wydana.
2. `docs` i zrzuty ekranu pokazują to, co robi nowa wersja, a `Silverdash360Version` w pliku projektu to nowa wersja. Zrób commit.
3. `AutoUpdate.zip` pochodzi z gałęzi `silverlight-autoupdate` (jej `AUTOUPDATE.md`); to ostatnia wersja dla Silverlight, która przenosi konsole z 0.5.0 lub starszą na tę; jest taki sam w każdym wydaniu.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` buduje pliki zip w `dist` i je sprawdza: czy wszystko jest zacommitowane, wersja jest wyższa niż w ostatnim wydaniu, pakiet pochodzi z tego commita, są jego obrazy natywne i licencje i nic nie zostało w nim po testach. `-Trial` zamienia to, co znajdzie, w ostrzeżenia, dla plików zip, które zostają na twoim komputerze. `.\tools\Release-Windows.ps1` buduje zip dla komputera PC, `Silverdash360-Windows-<version>.zip` (64-bitowy Windows, z własnym .NET i `files.txt` wymieniającym każdy plik), z tymi samymi sprawdzeniami; aktualizacja wersji na PC przyjmuje tylko ten.
5. Uzupełnij `dist\release-notes.md`. Ekran aktualizacji 0.5.0 pokazuje pierwsze 12 wierszy jako zwykły tekst, więc na początku napisz, jak przebiega aktualizacja.
6. Uruchom test aktualizacji, który każde wydanie musi przejść: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Dla pliku zip dla Xbox 360 i pliku zip dla Windows w `dist` sprawia, że ostatnie wydanie samo aktualizuje się do nowej wersji, a nowa wersja sama aktualizuje się do późniejszej (ten sam commit zbudowany ponownie jako 999.0.0), każda przez własną aktualizację z serwera na komputerze PC, który odpowiada tak jak GitHub. Plik zip dla Windows jest sprawdzany na komputerze PC, bez okna; plik zip dla Xbox 360 na konsoli z działającym panelem i włączonym serwerem debugowania, we własnym folderze testu (`-Folder`). To, co przeszło, trafia do `dist\Silverdash360-<version>-update-test.json` z SHA-256 każdego pliku zip, więc plik zip zbudowany ponownie wymaga ponownego testu. Szczegóły są w `tests/README.md`.
7. Oznacz commit tagiem `v<version>`, wypchnij tag i opublikuj za pomocą `.\tools\Publish-Release.ps1`: wydanie wstępne (pre-release) z czterema plikami zip i ich plikami `.sha256`. Nie publikuje niczego, jeśli oba pliki zip w obecnej postaci nie przeszły testu aktualizacji (`-Check` tylko sprawdza). Sprawdź, czy `AutoUpdate.zip` jest pierwszy według nazwy: 0.5.0 bierze pierwszy zip, jaki jest.
8. Wypróbuj je z plików samego GitHuba, zanim zostanie zaproponowane każdemu panelowi: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` na konsoli (`update.url` w 0.5.2, zobacz `AUTOUPDATE.md`). Następnie ustaw je jako najnowsze: `gh release edit v<version> --prerelease=false --latest`. Zachowaj `Silverdash360-<version>-build.txt`: zawiera commity i środowisko uruchomieniowe, z których zbudowano wydanie.

## Dokumentacja { #the-documentation }

Ta strona to folder `docs`, budowany za pomocą [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Push do `master`, który ją zmienia, publikuje ją w GitHub Pages (`.github/workflows/docs.yml`). Aby zobaczyć podgląd:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Serwer debugowania i testy { #debug-server-and-tests }

Gdy serwer debugowania jest włączony (po włączeniu go w Ustawienia > **Serwer debugowania** albo od startu, gdy obok `default.xex` jest plik `debug-server`), przyjmuje polecenia na porcie TCP 4601, po jednym w wierszu, i odpowiada wierszem JSON: co zawiera biblioteka, bezpośrednio wywoływane funkcje konsoli, pamięć, dziennik, co jest na ekranie, naciśnięcia przycisków, liczba klatek na sekundę i testy wydajności pracy samego panelu. Ustawienia pokazują jego adres. Ustawienie jest zachowywane, więc kompilacja wdrożona na taką, która miała go włączonego, uruchamia się z nim włączonym; nie ma hasła, więc każdy w sieci może sterować panelem, gdy jest włączony.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Pierwsze uruchamia testy API, funkcjonalne i wydajnościowe na konsoli i może porównać wydajność z wcześniejszym uruchomieniem; drugie to powłoka do wpisywania poleceń. Polecenia, protokół i dodawanie testów opisuje [tests/README.md](../tests/README.md).

Aby umieścić nową kompilację na konsoli i ją uruchomić, przez własny serwer FTP panelu i serwer debugowania:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Znajduje miejsce, z którego działa panel (w przeciwnym razie `/Hdd1/Apps/Silverdash360`), wysyła tylko zmienione pliki, uruchamia nową kompilację przez folder przejściowy, aby żaden działający plik nie został nadpisany, sprawdza, czy się uruchomiła, i uruchamia testy podane po `--`. Zobacz [Deploying a build](../tests/README.md#deploying-a-build).

## Uruchamianie w xenia-edge { #running-in-xenia-edge }

Gdy masz gotową kompilację, z folderu ADK:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Wypisuje dziennik panelu na bieżąco i zatrzymuje xenia po podanej liczbie sekund. Panel odczytuje swoje pakiety funkcjami konsoli, których starsze wersje xenia-edge nie mają, więc użyj aktualnej. Ustawienia systemu nie mogą tam odczytać ustawień konsoli.

xenia daje uruchamianemu tytułowi osobny dysk, więc panel nie może ustalić, skąd działa, a dysk twardy xenia ma tylko swój folder `Content`. Aby panel zachowywał ustawienia, bibliotekę i grafiki, skopiuj pakiet do `Content\Silverdash360` w folderze zawartości xenia i uruchom go stamtąd: panel widzi się wtedy jako `/Hdd1/Content/Silverdash360` i trzyma swoje dane w `Data` obok. Usuń `Data`, aby zacząć jak przy nowej instalacji.

### Zrzuty ekranu do dokumentacji { #screenshots-for-the-docs }

`tools/docs_screenshots.py` robi zrzuty ekranu do dokumentacji z działającego panelu z włączonym serwerem debugowania, na konsoli lub w xenia, po jednym języku. `--test-library` wypełnia do nich półki tytułami biblioteki testowej:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Angielskie to `docs/images/<name>.webp`, inne `<name>.<language>.webp`, które pokazują strony dokumentacji w tym języku ([Tłumaczenie dokumentacji](translating.md#translating-the-docs)).

### Biblioteka testowa { #the-test-library }

Aby wypróbować interfejs z biblioteką dowolnej wielkości tam, gdzie mało jest zainstalowane, jak w xenia, jest biblioteka testowa: wymyślone pakiety dla prawdziwych tytułów, pokazywane razem z pakietami konsoli. Półki, filtry, wyszukiwanie, pamięć i strony tytułów traktują je jak prawdziwe pakiety, a ich okładki i szczegóły pochodzą z x360db i xdb według ID tytułu, tak jak dla każdego tytułu. Nic z nich nie ma na dysku, więc uruchomienie jednego tylko informuje, że jest w bibliotece testowej, i nie są one zachowywane w pamięci podręcznej biblioteki.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Wymaga skopiowania `tests/library/TestLibrary.tsv` obok `default.xex`, bo pakiety go nie mają. `library.test` serwera debugowania przyjmuje, ile tytułów każdego rodzaju: gier na Xbox 360, Arcade, Indie i XNA, gier z pierwszej konsoli Xbox i aplikacji, tutaj do 50 każdego, albo `all` dla wszystkich, około 7000, albo `off`. `library.test` od razu odczytuje bibliotekę ponownie. W xenia trzymaj się około 300 każdego rodzaju: przy większej liczbie xenia zatrzymuje się z „Overflowed stackpoints” podczas odczytywania biblioteki, czego konsola nie robi (pokazuje 1000 każdego rodzaju, około 3800 tytułów, obok własnych). Pierwszych 12 gier ma po dodatku, aktualizacji tytułu i zapisie, dla zawartości strony tytułu. Są na własnym urządzeniu pamięci, **Biblioteka testowa** w opcjach półek.

Tytuły są w `tests/library/TestLibrary.tsv`, który tworzy `tools/test_library.py`: gry na Xbox 360 z `games.json` x360db, gry z pierwszej konsoli Xbox z xdb, a aplikacje z rozpakowanego zrzutu aplikacji (`--apps <folder>`, folder każdej aplikacji z jej `default.xex`, odczytany za pomocą xextool). Uruchom go ponownie, aby zaktualizować tytuły.

Aby zalogować profil przy starcie, uruchom xenia z `--logged_profile_slot_0_xuid=<offline XUID>`; xenia zachowuje otrzymane flagi w swojej konfiguracji, więc usuń tam ten wiersz, aby znowu zaczynać bez zalogowanego profilu. Logowanie i wylogowanie podczas działania panelu to menu Profile w xenia.

Dla serwera debugowania i serwera FTP uruchom xenia z `--systemlink_transport=off`, jeśli ma tę opcję: w przeciwnym razie emulacja System Link w xenia przenosi gniazda panelu i nic nie nasłuchuje na komputerze PC. xenia przenosi port 21 na 10021, a dysk twardy ma tam tylko swój folder `Content`.

## Jak to działa { #how-it-works }

Wszystko jest w C#. Własne funkcje konsoli są wywoływane przez `DllImport` po numerze porządkowym, a struktury są przekazywane jako przypięte bufory big-endian: `NativeBuffer` i `BigEndian`, w `Common/`. To, co konsola ma wspólnego dla każdej aplikacji, czyli ekran, kontrolery, Przewodnik, siatki kafelków, klawiatura ekranowa i odtwarzacz multimediów, pochodzi z Xbox360ADK.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

Biblioteka jest odczytywana tak, jak odczytuje ją panel konsoli:

1. **Zawartość**: `XamContentAggregateCreateEnumerator` dla każdego tytułu, dla wspólnej zawartości i dla zalogowanego profilu, zwracający 0x200-bajtowe rekordy `XCONTENT_DATA_INTERNAL`: wszystkich typów przy pierwszym uruchomieniu lub pełnym odświeżeniu, w przeciwnym razie typów, które uruchamiają gry i aplikacje (zobacz niżej).
2. **Metadane**: `XamContentGetMetaDataInternal` dla każdego pakietu, dla nazw, opisu, wydawcy, wersji, rozmiaru i miniatur.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` dla karty gracza, `XamUserCreateTitlesPlayedEnumerator` i `XamUserCreateAchievementEnumerator` oraz `XamReadTile` dla kafelków gier i obrazków graczy.
4. **Uruchamianie**: `XamContentLaunchImageInternalEx` z rekordem pakietu, po sprawdzeniu, że nie jest częściowo pobrany ani uszkodzony. Plik wykonywalny z folderu Apps lub Games uruchamia się przez `XamLoaderLaunchTitleEx` z flagami 0, z jego folderem jako dyskiem D:.
5. **FTP**: blokujące gniazda `Socket` z .NET (`Services/NetSockets.cs`, przez gniazda xsdk na Winsock konsoli) we własnych wątkach, gdzie każde oczekiwanie to `Poll` trwający najwyżej 250 ms, aby zamknięcie gniazda je przerywało, oraz wywołania plikowe jądra na ścieżkach urządzeń dysków.

`LibraryCache` przechowuje rekordy i metadane z nagłówków w folderze `Data` w folderze, w którym zainstalowany jest panel: pakiety konsoli oraz pliki wykonywalne z Apps i Games, takie same niezależnie od tego, kto jest zalogowany, w `library.bin`, a własne pakiety każdego profilu (jego zapisy i tematy) w `Profiles\<offline XUID>.bin`. Pakiet należy do profilu, gdy znalazło go wyliczanie profilu, niezależnie od tego, co mówi XUID w jego rekordzie. Przy uruchomieniu najpierw pokazywana jest zapisana biblioteka, pakiety konsoli z pakietami zalogowanego profilu. Potem ponownie wyliczane są tylko typy, które uruchamiają gry i aplikacje, z instalacjami płyt i tematami: na konsoli każdy wyliczany typ kosztuje ponad 2 s, niezależnie od tego, ile ma pakietów, plus około 16 ms na pakiet, a jest ich kilkaset z tysięcy. Dziewięć typów jest wyliczanych naraz, każdy w osobnym wątku, bo wyliczenia konsoli się nakładają: 25 s jeden po drugim, 13 s naraz (`library.types` serwera debugowania mierzy obie wersje). Dodatki, zapisy, elementy awatara, wideo i reszta zostają takie, jak zapisano; strona tytułu wylicza ponownie pakiety tego tytułu (dodatek zawierający aplikację, taki jak Air Band, zachowuje to, co w nim znaleziono), a **Odśwież bibliotekę** w ustawieniach wylicza wszystko. Nagłówki są odczytywane tylko dla pakietów, których pliki nie znają. Gdy nikt nie jest zalogowany, pokazywane są tylko pakiety konsoli. Zalogowanie lub wylogowanie profilu w Przewodniku zmienia tylko część profilu: odczytywane są plik i wyliczenie nowego profilu, tytuły, których dotyczą on i stary profil, są budowane ponownie (lub kopiowane, gdy zmieniają się tylko ich statystyki gry i zapisy), a pakiety konsoli zostają bez zmian. Zalogowanie podczas odświeżania wstrzymuje odświeżanie, dopóki profil nie zostanie pokazany. `library.profile` serwera debugowania mierzy ten krok etap po etapie i porównuje go z pełnym budowaniem. Odczytywanie biblioteki, grafik i Marketplace wstrzymuje się, gdy użytkownik się porusza (`UiIdle`), a zapis trafia do nowego pliku, zanim stary zostanie zastąpiony, więc uruchomienie gry w trakcie go nie traci.

**Tematy**: używany temat jest przechowywany dla każdego profilu w `Data\CurrentTheme\<offline XUID>`: jego tapety i kolory wyliczone z pierwszej, z `theme.txt` podającym nazwę tematu (`package:<title>/<file>` lub `builtin:<n>`). Uruchomienie odczytuje tylko wybór tematu profilu; gdy wskazuje zachowany temat, tapety i kolory pochodzą stamtąd, bez montowania pakietu i ponownego próbkowania tapety. Pliki tematów się nie zmieniają, więc porównywana jest tylko nazwa. Lista wbudowanych tematów jest odczytywana z DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` na konsoli) tylko wtedy, gdy potrzebuje jej wybór tematu. Temat obrazkowy utworzony w interfejsie głównym konsoli Xbox przechowuje tapetę jako surowe piksele, a nie JPEG: ` RGB`, szerokość i wysokość jako słowa big-endian, a potem bajty czerwieni, zieleni i błękitu, wiersz po wierszu; `WallpaperImage` zamienia je w tle na piksele `WriteableBitmap`. Wybrany temat też jest zachowywany dla każdego profilu i dla stanu bez zalogowanego profilu, w `Data\ThemeChoice\<offline XUID or Nobody>.txt`; profil bez wyboru podąża za tematem interfejsu głównego konsoli Xbox, co dla stanu bez zalogowanego profilu oznacza własny wygląd Silverdash. Tematy z edytora są przechowywane dla każdego profilu w `Data\CustomTheme`, a zapisane dla wszystkich w `Data\SavedThemes`.

**Multimedia**: muzyka i wideo są odtwarzane przez `MediaPlayer` z ADK (FFmpeg, w `adkmedia.dll`, ładowanym, gdy coś jest odtwarzane po raz pierwszy), który otwiera plik na dysku według ścieżki urządzenia, a plik serwera multimediów według jego URL. `LocalMediaServer`, serwer HTTP na samej konsoli (port 4602, z kluczem wymyślanym przy każdym uruchomieniu w każdym URL), udostępnia obrazy i strumienie przekazywane przez wtyczki. Serwery multimediów są znajdowane wyszukiwaniem SSDP i przeglądane przez ich ContentDirectory; `tests/dlna_server.py` to mały serwer do wypróbowania tego.

**Grafika** (`Services/MarketplaceArt.cs`): okładka, tło, baner i kafelek pochodzą najpierw z [x360db](https://github.com/xenia-manager/x360db), z jego własnych kopii w GitHub Pages (`titles/<title ID>/artwork/`; dla gry z pierwszej konsoli Xbox z jej wydania Xbox Originals, tak jak ma ją Marketplace), zachowane jako `Data\Art\<title ID>\x360db-<file>`, dla tego, czego nie zachowano już z Marketplace (grafika zachowana stamtąd zostaje). Okładka gry z pierwszej konsoli Xbox, której x360db nie ma, pochodzi z [xdb](https://github.com/xemu-project/xdb), czyli miniatura okładki 256 na 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, więc 4D530002 to `MS/002`), pod własnym ID gry, zachowana jako `xdb-boxartlg.jpg`; bez nich, i dla zrzutów ekranu, z Xbox Marketplace (`download.xbox.com` i katalog, przez HTTP). Szczegóły tytułu (nazwa, opis, gatunek, producent, wydawca i data wydania) też pochodzą z `info.json` x360db, zachowanego jako `x360db-info.json`, a z katalogu tylko dla tytułu, którego x360db nie ma. HTTPS idzie przez `HttpClient` z .NET (`Compat/Https.cs`), z TLS z OpenSSL w `default.xex` i certyfikatami głównymi Mozilli w `ssl\cert.pem`. Plik, którego źródło nie ma, zostawia znacznik `.missing`, o który pyta się ponownie po 7 dniach, a źródło, do którego nie można dotrzeć, jest pomijane przez 2 minuty bez wstrzymywania drugiego. `net.https <url>` serwera debugowania wysyła żądanie w ten sam sposób.

**Ustawienia systemu** (`Services/ConsoleSettings.cs`): Ustawienia konsoli z interfejsu głównego konsoli Xbox (dash 2.0.17559) odczytywane i zapisywane tak jak on: ustawienia XConfig przez `ExGetXConfigSetting`/`ExSetXConfigSetting` (kategoria użytkownika 3, kategoria Xbox 7), opcje sterownika wideo (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` i kontroler systemowy dla pilota. Ustawienia sieci (`Services/NetworkSettings.cs`, `Native/XNet.cs`) idą przez konfigurację sieci xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, potem `XnpConfig`; xam przechowuje ją zaszyfrowaną w kategorii 5 XConfig) i opcje karty bezprzewodowej (`XNetGetOpt`/`XNetSetOpt`); Statystyki sieci mierzą za pomocą gniazd konsoli, echem UDP do `x1ds.xboxlive.com:3074`, wysyłaniem do `networktest.xboxlive.com` i pobieraniem HTTP z `speedtest.xboxlive.com`, tak jak interfejs główny konsoli Xbox. Dane systemowe (`Services/SystemInfo.cs`) odczytują numer seryjny i identyfikator konsoli przez `XeKeysGetKey`/`XeKeysGetConsoleID`, wersje jądra z jego eksportów, a kody pomocy technicznej tak, jak buduje je interfejs główny konsoli Xbox, oprócz E i P: `XamPackageManagerGetAuthoritativeManifestVersion` wyłącza konsolę, gdy wywoła ją aplikacja, więc te dwa są pominięte. Dla wyświetlacza HDMI lub DVI lista rozdzielczości dodaje tryby, które podaje `VdEnumerateVideoModes`, a gdy nie da się ich wyliczyć, zamiast tego pokazywana jest lista HDTV. Rozdzielczość jest zapisywana przez `VdSetDisplayModeOverride`, a potem `VdSetDisplayMode` przełącza wyjście w tryb wynikający z ustawień i tego nadpisania. Jądro zapomina nadpisanie, gdy tytuł się kończy, i ustala tryb z samych ustawień, a na HDMI dają one tylko tryby 60 Hz; dlatego tryb, którego nie dają (576p, 720p lub 1080p przy 50 Hz albo wypróbowywane parametry synchronizacji), jest przechowywany w `Data\display-mode.txt` i ustawiany ponownie przy każdym uruchomieniu, zanim otworzy się wyświetlacz (`Services/DisplayModes.cs`), a porzucany, gdy zmieni się kabel. Jej listy, 83 strefy czasowe, 42 ustawienia regionalne i listy języków, są w `ConsoleSettingsTables.cs`. Silverdash360 uruchamia się potem ponownie, aby otworzyć wyświetlacz w nowym rozmiarze, a dla rozdzielczości zachowuje starą w `Data\display-trial.txt`, by ją przywrócić, jeśli uruchomienie w nowej nie zostanie potwierdzone w ciągu 10 sekund. Uruchomiony ponownie ze strony ustawień, wraca do tej strony przez sekcję ustawień i Ustawienia systemu (`Data\settings-return.txt`), więc B wraca tą samą drogą. Polecenia ustawiające kontrolera systemowego (0x95 dla Pilota) idą bez bufora odpowiedzi: `HalSendSMCMessage` czeka na odpowiedź, trzymając jądro, a one jej nie wysyłają. `xconfig.get <category> <setting> <size>` i `xconfig.av` serwera debugowania je odczytują. `display.state` podaje tryb wyjścia, kabel, flagi wideo i tryby, które przyjmuje wyświetlacz; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` ustawia dowolny tryb, dla którego jądro ma parametry synchronizacji przy tej częstotliwości, tak jak robią to ustawienia wyświetlania (ustawienie rozdzielczości i parametry synchronizacji kabla, 0x2B), mówi, czy dają go same ustawienia, zaczyna go używać i uruchamia panel ponownie (z `test` tylko pyta); `display.state` pokazuje obowiązujące nadpisanie; `display.regs <index> [count]` odczytuje rejestry kontrolera wyświetlacza; `display.clear` usuwa nadpisanie i zapisany tryb.

**Aktualizacje**: najnowsze wydanie pochodzi z API GitHub przez HTTPS, w wątku w tle, a jego `Silverdash360-Xbox360-<version>.zip` jest pobierany do `_release` w folderze panelu, sprawdzany z rozmiarem i SHA-256 wydania i tam rozpakowywany. Potem każdy plik trafia na swoje miejsce przez zmianę nazwy, a ten, który zastępuje, jest przenoszony do `bak` (system na to pozwala dla używanego pliku), razem z plikami DLL, których nie wymienia `files.txt` nowej wersji, bo środowisko uruchomieniowe konsoli ładuje każdy plik DLL w folderze; niepowodzenie przywraca stare. Potem panel uruchamia się ponownie. Testują to `update.check`, `update.verify` i `update.install` serwera debugowania.

## Rozszerzanie { #extending-it }

- **Inny wygląd**: zaimplementuj `IDashboardShell` i dodaj go przez `ShellRegistry.Register` pod wybranym id; ustawienie `Shell` wybiera go przy następnym uruchomieniu (gdy id jest nieznane, uruchamia się hub). Styl ma swoją stronę główną i dowolne własne strony oraz nazywa swoje sekcje według id dla serwera debugowania i `ShellFlows`; listy z `Lists/` rysuje po swojemu, a wspólne strony otwiera przez `DashboardContext`. Utwórz `ShellFlows` i zgłaszaj, kiedy strona główna jest pokazywana i opuszczana, aby ekran powitalny, próba wyświetlania i aktualizacje były proponowane tak jak w hubie. Styl można też zbudować osobno, jako wtyczkę: jeden zestaw w `Shells\` obok `default.xex` z `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, odwołujący się do kompilacji Silverdash bez jej kopiowania (przykładem jest repozytorium Silverdash360-Blades). Ustawienia proponują wtedy „Styl panelu”; plik o nazwie `shell-hub` obok `default.xex` uruchamia hub niezależnie od tego ustawienia.
- **Nowa sekcja huba**: zaimplementuj `IDashboardModule` (lub dziedzicz po `DashboardModule`) i dodaj ją do `ModuleRegistry` albo wywołaj `ModuleRegistry.Register`, zanim hub zostanie pokazany. Sekcja dostarcza widok, nagłówek, kolejność i legendę oraz przekazuje lewą i prawą krawędź krzyżaka do huba przez `ForwardEdges`.
- **Nowe podstawowe ustawienie**: dodaj `BasicSetting` do `BasicSettings.All` z `Since` o jeden wyższym niż najnowsze. Ustawienia je pokazują, a ekran powitalny otwiera się raz po aktualizacji, która je przynosi, z nim oznaczonym jako nowe.
- **Odróżnianie większej liczby aplikacji od gier**: dodaj `ITitleClassifier` do `Library.Classifiers`. Klasyfikatory są pytane po kolei, a wygrywa pierwsza odpowiedź.
- **Inne źródło zawartości**: zaimplementuj `IContentSource`, na przykład aby pokazywać pakiety z udziału sieciowego, i przekaż je do `Library`.
- **Nowy widok tytułów**: `TileGrid` z ADK przyjmuje dowolny `ITileTemplate`. Jego `RowTemplate` tworzy wiersze z opisu `RowData`, a tutejszy `CoverTileTemplate` tworzy okładki.
