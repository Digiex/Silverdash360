# Rozwój { #development }

Silverdash360 jest napisany w C# i XAML dla platformy Silverlight konsoli Xbox 360 i budowany za pomocą SDK [Silverlight360](https://github.com/Digiex/Silverlight360).

## Kompilacja { #building }

Potrzebujesz tego, czego potrzebuje Silverlight360 (zobacz jego [przewodnik na start](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), w tym profilu środowiska uruchomieniowego (zobacz [Środowisko uruchomieniowe](#the-runtime)). Najpierw, raz po sklonowaniu, w PowerShell:

```powershell
.\tools\Configure.ps1
```

Znajduje Silverlight360: `-Sdk <folder>`, zmienną środowiskową `SILVERLIGHT360`, ostatnią konfigurację albo klon `Silverlight360` obok tego repozytorium; gdy nie ma żadnego, proponuje go tam sklonować (`-CloneSdk` bez pytania). Potem uruchamia własny `tools\Configure.ps1` Silverlight360, który sprawdza MSBuild, Silverlight 3 SDK i profil środowiska uruchomieniowego, pobiera XboxNGen i znajduje xenia-edge (lub proponuje jego pobranie); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` i `-NonInteractive` są przekazywane do niego. Następnie pobiera wydanie [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), którego pakiet potrzebuje do HTTPS, sprawdza je z jego SHA-256 i rozpakowuje do `lib\Silverlight360.Https` (git go ignoruje). Na koniec sprawdza, czego potrzebują inne narzędzia tego repozytorium, wszystko opcjonalne, bo do kompilacji nic z tego nie jest potrzebne: Python 3.7 lub nowszy dla `tools\deploy.py`, `tools\screenshot.py` i testów, GitHub CLI dla `tools\Release.ps1` i MkDocs dla dokumentacji. To, co znalazł, trafia do `config.json` (git go ignoruje), więc inne narzędzia nie potrzebują `-Sdk`; `.\tools\Configure.ps1 -Show` to wypisuje. Uruchom go ponownie po zainstalowaniu czegoś, czego brak zgłasza, lub aby zaktualizować XboxNGen.

Potem:

```powershell
.\tools\Build.ps1 -Debug
```

Każda kompilacja jest jedną z dwóch:

- `-Debug` uruchamia się z włączonym serwerem debugowania (zobacz niżej) i trafia do `src\Silverdash360\bin\Debug\xbox\`. Używają jej `tools\deploy.py`, `tools\Run.ps1` i testy.
- `-Release` uruchamia się z wyłączonym serwerem debugowania, dopóki Ustawienia > **Serwer debugowania** go nie włączy, i trafia do `src\Silverdash360\bin\Release\xbox\`. To są kompilacje dla innych. `tools\Run.ps1 -Release` ją uruchamia.

Obie kompilują `Silverdash360.dll` do obrazu natywnego, `Silverdash360.ni.dll`, za pomocą [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (tak jak domyślnie robi to `Build-XboxApp.ps1` z SDK; zobacz jego stronę o [obrazach natywnych](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), więc kod panelu działa skompilowany zamiast przez interpreter IL środowiska uruchomieniowego: na konsoli jego testy wydajności działają od kilkudziesięciu do kilkuset razy szybciej. To uruchamia [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b lub nowszy), ten, który skonfigurował `tools\Configure.ps1`, na mniej więcej minutę, i nie może się udać, gdy działa inny xenia-edge. `-NoNGen` kompiluje bez obrazu, szybciej; taki pakiet działa w trybie interpretowanym. Obraz nie jest podpisany, na co pozwalają konsole, na których działa Silverdash360.

Obraz jest związany z dokładnie tym `Silverdash360.dll`, z którego został utworzony: obraz pozostawiony obok nowszego `Silverdash360.dll` zatrzymuje środowisko uruchomieniowe przy starcie. Kompilacja zawsze ma pasujący obraz albo żadnego, a `tools\deploy.py`, `tools\Run.ps1 -Install` i aktualizacja w aplikacji zmieniają nazwę zainstalowanego obrazu lub go usuwają, gdy to, co umieszczają, go nie ma. Ustawienia pokazują **XboxNGen**, gdy obraz jest załadowany, o co prosi licencja XboxNGen.

`-AppOnly` zapisuje tylko własne pliki Silverdash360, bez środowiska uruchomieniowego, ale z obrazem natywnym, do `bin\<Debug|Release>\app\`. Obraz jest najpierw tworzony w całym pakiecie, który zostaje w `bin\<Debug|Release>\xbox\`, i pasuje tylko do środowiska uruchomieniowego utworzonego z tej samej aplikacji dawcy co profil SDK (z Plex, tak jak w pakiecie bazowym); `-NoNGen` go pomija. `-Sdk` wybiera inne SDK niż to, które znalazł `Configure.ps1`, tak jak zmienna środowiskowa `SILVERLIGHT360`.

Pakiet działa jako tytuł, z którego pochodzi profil środowiska uruchomieniowego SDK (domyślnie Plex), więc uruchamia się go tak jak tę aplikację. Serwer debugowania nasłuchuje na porcie 4601 bez hasła, dlatego kompilacje Release mają go wyłączonego: jego włączenie pozwala każdemu w sieci sterować panelem.

## Środowisko uruchomieniowe { #the-runtime }

Silverdash360 działa na platformie Silverlight, z którą były dostarczane własne aplikacje konsoli: środowisku uruchomieniowym (`default.xex`, `xcoreclr.dll`, `agcore.dll` i reszta) i jego zestawach platformy. Należą do Microsoft i aplikacji dawcy, więc wydania na GitHub mają tylko własne pliki Silverdash360, a użytkownicy dostają środowisko uruchomieniowe z pakietem bazowym z [wątku na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (zobacz [Instalacja](install.md)). Aby zbudować Silverdash360 lub utworzyć pakiet bazowy, utwórz środowisko uruchomieniowe samodzielnie z rozpakowanej aplikacji Plex dla Xbox 360 w wersji 0.0.0.7; [przewodnik na start Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) mówi, skąd ją wziąć i jak ją rozpakować. W PowerShell w folderze Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Środowisko uruchomieniowe to folder `runtime\plex-2015\package`, który tworzy, raz dla wszystkich wersji Silverdash360. Kompilacja łączy go z plikami Silverdash360; to samo robi skopiowanie plików z zipa wydania na kopię tego folderu. `default.xex` pakietu to plik platformy, zmieniony tak, by usunąć tytuł aplikacji dawcy, więc uruchamia się tylko na konsoli z obsługą homebrew.

## Wydania { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` tworzy kompilację Release własnych plików Silverdash360 (`Build.ps1 -Release -AppOnly`, tych, które wymienia `XboxAppOnly` z SDK), pakuje je do zipa z `INSTALL.txt` i publikuje zip w GitHub Releases z commitami od ostatniego wydania jako opisem. Zip nie ma `default.xex`, środowiska uruchomieniowego ani zestawów platformy, ani ich obrazów: należą do Microsoft i aplikacji dawcy, a skrypt się zatrzymuje, jeśli któryś tam jest, więc ten, kto go instaluje, kładzie go na pakiet bazowy lub własny profil środowiska uruchomieniowego.

Zip zawsze ma też obraz natywny swojego `Silverdash360.dll`, który kompilacja tworzy w całym pakiecie Release, oraz `NativeImage.txt`, środowisko uruchomieniowe, dla którego utworzono obraz: każdy z obrazów natywnych środowiska uruchomieniowego i `xcoreclr.dll`, z rozmiarem. Środowisko uruchomieniowe pakietu bazowego jest właśnie tym (z Plex). Aktualizacja w aplikacji instaluje obraz tylko wtedy, gdy pliki w folderze panelu zgadzają się z tym zapisem; w przeciwnym razie pomija obraz, a panel działa w trybie interpretowanym. `INSTALL.txt` mówi, by pominąć go ręcznie na innym środowisku uruchomieniowym.

Każde wydanie ma wyższą wersję niż poprzednie, oznaczoną tagiem `v<version>`. To `Silverdash360Version` w `Silverdash360.csproj`, gdy jest wyższa niż wersja ostatniego wydania, więc wersję minor lub major można ustawić ręcznie; w przeciwnym razie skrypt podnosi numer patch ostatniego wydania (lub część, którą wskazuje `-Bump Minor` albo `-Bump Major`). Nowa wersja jest commitowana do pliku projektu, a ten commit wypychany, więc wydanie jest z niego budowane i tagowane; wszystko przed nim musi już być zacommitowane i wypchnięte. Tytuł wydania ma numer kompilacji pokazywany w ustawieniach. Skrypt potrzebuje zalogowanego GitHub CLI (`gh`). `-DryRun` pokazuje wersję, buduje zip i pokazuje opis, bez commitowania, wypychania i publikowania. `-Highlight 'Huge performance improvements'` umieszcza wiersze na początku opisu, nad commitami; ekran aktualizacji pokazuje pierwsze wiersze opisu. `-NotesFile <file>` używa zamiast commitów pliku Markdown z opisem napisanym dla użytkowników panelu; ekran aktualizacji pokazuje jego pierwsze 12 wierszy jako zwykły tekst, więc to, co najważniejsze, umieść na początku, po wierszu na punkt.

`.\tools\Release.ps1 -Console` tworzy pakiet bazowy, który oferuje [wątek na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), i niczego nie wydaje: cały pakiet Release, ze środowiskiem uruchomieniowym, w folderze `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) do skopiowania na konsolę. Zawiera pliki aplikacji dawcy i Microsoft, więc jest publikowany na Digiex, a nie na GitHub. Obok folderu ma `install_updates.cmd` i `install_updates.command` (`tools\package`), które pobierają najnowsze wydanie z GitHub i umieszczają jego pliki w folderze tak jak własna aktualizacja panelu: sprawdzone z SHA-256 z GitHub, bez `INSTALL.txt` i bez obrazów natywnych na innym środowisku uruchomieniowym niż to, które podaje `NativeImage.txt`.

## Dokumentacja { #the-documentation }

Ta strona to folder `docs`, budowany za pomocą [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Push do `master`, który ją zmienia, publikuje ją w GitHub Pages (`.github/workflows/docs.yml`). Aby zobaczyć podgląd:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Serwer debugowania i testy { #debug-server-and-tests }

Gdy serwer debugowania jest włączony (od startu w kompilacji Debug; w kompilacji Release po włączeniu go w Ustawienia > **Serwer debugowania**), przyjmuje polecenia na porcie TCP 4601, po jednym w wierszu, i odpowiada wierszem JSON: co zawiera biblioteka, bezpośrednio wywoływane funkcje konsoli, pamięć, dziennik, co jest na ekranie, naciśnięcia przycisków, liczba klatek na sekundę i testy wydajności pracy samego panelu. Ustawienia pokazują jego adres. Ustawienie jest zachowywane, więc kompilacja wdrożona na taką, która miała go włączonego, uruchamia się z nim włączonym; nie ma hasła, więc każdy w sieci może sterować panelem, gdy jest włączony.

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

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` daje xenia własny folder zawartości, więc panel można wypróbować na znanym zestawie pakietów bez naruszania zawartości xenia (zobacz [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Panel potrzebuje poniższych funkcji XAM, których xenia-edge jeszcze nie ma; są w gałęzi `pr-dashboard-content`, do zaproponowania dla xenia-edge.

| Funkcja | Do czego panel jej używa |
|---|---|
| `XamContentAggregateCreateEnumerator` | Każdy pakiet każdego tytułu, tak jak pokazuje je panel konsoli |
| `XamContentGetMetaDataInternal` | Nazwy, opis i grafika z nagłówka pakietu |
| `XamContentLaunchImageInternalEx` | Uruchamianie pakietu |

Dysk twardy xenia ma tylko swój folder `Content`, więc kompilacja uruchomiona z `bin\Debug\xbox` nie może zapisać swojej biblioteki, grafik ani dzienników. Aby je zapisywała, zainstaluj ją w folderze zawartości: `-Install` kopiuje kompilację do `<ContentRoot>\Silverdash360` i uruchamia ją stamtąd, gdzie panel widzi się jako `/Hdd1/Content/Silverdash360` i trzyma swoje dane w `Data` obok. `-Fresh` najpierw usuwa ten `Data`, jak przy nowej instalacji.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Zrzuty ekranu do dokumentacji { #screenshots-for-the-docs }

`tools/docs_screenshots.py` robi zrzuty ekranu do dokumentacji z działającego panelu; `tools/Screenshots.ps1` robi to w xenia, po jednym języku, jak konsola ustawiona na ten język i kraj, w którym się nim mówi, z tytułami biblioteki testowej:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Angielskie to `docs/images/<name>.webp`, inne `<name>.<language>.webp`, które pokazują strony dokumentacji w tym języku ([Tłumaczenie dokumentacji](translating.md#translating-the-docs)).

### Biblioteka testowa { #the-test-library }

Aby wypróbować interfejs z biblioteką dowolnej wielkości tam, gdzie mało jest zainstalowane, jak w xenia, kompilacje Debug mają bibliotekę testową: wymyślone pakiety dla prawdziwych tytułów, pokazywane razem z pakietami konsoli. Półki, filtry, wyszukiwanie, pamięć i strony tytułów traktują je jak prawdziwe pakiety, a ich okładki i szczegóły pochodzą z x360db i xdb według ID tytułu, tak jak dla każdego tytułu. Nic z nich nie ma na dysku, więc uruchomienie jednego tylko informuje, że jest w bibliotece testowej, i nie są one zachowywane w pamięci podręcznej biblioteki.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (lub `library.test` serwera debugowania, także na konsoli) przyjmuje, ile tytułów każdego rodzaju: gier na Xbox 360, Arcade, Indie i XNA, gier z pierwszej konsoli Xbox i aplikacji, tutaj do 50 każdego, albo `all` dla wszystkich, około 7000, albo `off`. `library.test` od razu odczytuje bibliotekę ponownie. W xenia trzymaj się około 300 każdego rodzaju: przy większej liczbie xenia zatrzymuje się z „Overflowed stackpoints” podczas odczytywania biblioteki, czego konsola nie robi (pokazuje 1000 każdego rodzaju, około 3800 tytułów, obok własnych). Pierwszych 12 gier ma po dodatku, aktualizacji tytułu i zapisie, dla zawartości strony tytułu. Są na własnym urządzeniu pamięci, **Biblioteka testowa** w opcjach półek.

Tytuły są w `tests/library/TestLibrary.tsv`, który tworzy `tools/test_library.py`: gry na Xbox 360 z `games.json` x360db, gry z pierwszej konsoli Xbox z xdb, a aplikacje z rozpakowanego zrzutu aplikacji (`--apps <folder>`, folder każdej aplikacji z jej `default.xex`, odczytany za pomocą xextool). Uruchom go ponownie, aby zaktualizować tytuły.

Aby zalogować profil przy starcie, przekaż `--logged_profile_slot_0_xuid=<offline XUID>` w `-ExtraArgs`; xenia zachowuje otrzymane flagi w swojej konfiguracji, więc usuń tam ten wiersz, aby znowu zaczynać bez zalogowanego profilu. Logowanie i wylogowanie podczas działania panelu to menu Profile w xenia.

Panel zapisuje to, co robi, do dziennika xenia jako `(DbgPrint) [Silverdash] ...`. Dla serwera FTP uruchom z `--systemlink_transport=off` (na przykład `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): w przeciwnym razie emulacja System Link w xenia przenosi gniazda panelu i nic nie nasłuchuje na komputerze PC. xenia przenosi port 21 na 10021, a dysk twardy ma tam tylko swój folder `Content`.

## Jak to działa { #how-it-works }

Wszystko jest w C#. Własne funkcje konsoli są wywoływane przez `DllImport` po numerze porządkowym, a struktury są przekazywane jako przypięte bufory big-endian: `NativeBuffer` i `BigEndian` ze wspólnej biblioteki Silverlight360, Silverlight360.Common ([jej dokumentacja](https://digiex.github.io/Silverlight360/common-library/)), do której odwołuje się kompilacja SDK i którą pakuje obok `Silverdash360.dll`, z jej własnym obrazem natywnym.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

Biblioteka jest odczytywana tak, jak odczytuje ją panel konsoli:

1. **Zawartość**: `XamContentAggregateCreateEnumerator` dla każdego tytułu, dla wspólnej zawartości i dla zalogowanego profilu, zwracający 0x200-bajtowe rekordy `XCONTENT_DATA_INTERNAL`: wszystkich typów przy pierwszym uruchomieniu lub pełnym odświeżeniu, w przeciwnym razie typów, które uruchamiają gry i aplikacje (zobacz niżej).
2. **Metadane**: `XamContentGetMetaDataInternal` dla każdego pakietu, dla nazw, opisu, wydawcy, wersji, rozmiaru i miniatur.
3. **Profil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` dla karty gracza, `XamUserCreateTitlesPlayedEnumerator` i `XamUserCreateAchievementEnumerator` oraz `XamReadTile` dla kafelków gier i obrazków graczy.
4. **Uruchamianie**: `XamContentLaunchImageInternalEx` z rekordem pakietu, po sprawdzeniu, że nie jest częściowo pobrany ani uszkodzony. Plik wykonywalny z folderu Apps lub Games uruchamia się przez `XamLoaderLaunchTitleEx` z flagami 0, z jego folderem jako dyskiem D:.
5. **FTP**: Winsock konsoli (`Socket`: `Services/NetSockets.cs`) we własnych wątkach oraz wywołania plikowe jądra na ścieżkach urządzeń dysków.

`LibraryCache` przechowuje rekordy i metadane z nagłówków w folderze `Data` w folderze, w którym zainstalowany jest panel: pakiety konsoli oraz pliki wykonywalne z Apps i Games, takie same niezależnie od tego, kto jest zalogowany, w `library.bin`, a własne pakiety każdego profilu (jego zapisy i tematy) w `Profiles\<offline XUID>.bin`. Pakiet należy do profilu, gdy znalazło go wyliczanie profilu, niezależnie od tego, co mówi XUID w jego rekordzie. Przy uruchomieniu najpierw pokazywana jest zapisana biblioteka, pakiety konsoli z pakietami zalogowanego profilu. Potem ponownie wyliczane są tylko typy, które uruchamiają gry i aplikacje, z instalacjami płyt i tematami: na konsoli każdy wyliczany typ kosztuje ponad 2 s, niezależnie od tego, ile ma pakietów, plus około 16 ms na pakiet, a jest ich kilkaset z tysięcy. Dziewięć typów jest wyliczanych naraz, każdy w osobnym wątku, bo wyliczenia konsoli się nakładają: 25 s jeden po drugim, 13 s naraz (`library.types` serwera debugowania mierzy obie wersje). Dodatki, zapisy, elementy awatara, wideo i reszta zostają takie, jak zapisano; strona tytułu wylicza ponownie pakiety tego tytułu (dodatek zawierający aplikację, taki jak Air Band, zachowuje to, co w nim znaleziono), a **Odśwież bibliotekę** w ustawieniach wylicza wszystko. Nagłówki są odczytywane tylko dla pakietów, których pliki nie znają. Gdy nikt nie jest zalogowany, pokazywane są tylko pakiety konsoli. Zalogowanie lub wylogowanie profilu w Przewodniku zmienia tylko część profilu: odczytywane są plik i wyliczenie nowego profilu, tytuły, których dotyczą on i stary profil, są budowane ponownie (lub kopiowane, gdy zmieniają się tylko ich statystyki gry i zapisy), a pakiety konsoli zostają bez zmian. Zalogowanie podczas odświeżania wstrzymuje odświeżanie, dopóki profil nie zostanie pokazany. `library.profile` serwera debugowania mierzy ten krok etap po etapie i porównuje go z pełnym budowaniem. Odczytywanie biblioteki, grafik i Marketplace wstrzymuje się, gdy użytkownik się porusza (`UiIdle`), a zapis trafia do nowego pliku, zanim stary zostanie zastąpiony, więc uruchomienie gry w trakcie go nie traci.

**Tematy**: używany temat jest przechowywany dla każdego profilu w `Data\CurrentTheme\<offline XUID>`: jego tapety i kolory wyliczone z pierwszej, z `theme.txt` podającym nazwę tematu (`package:<title>/<file>` lub `builtin:<n>`). Uruchomienie odczytuje tylko wybór tematu profilu; gdy wskazuje zachowany temat, tapety i kolory pochodzą stamtąd, bez montowania pakietu i ponownego próbkowania tapety. Pliki tematów się nie zmieniają, więc porównywana jest tylko nazwa. Lista wbudowanych tematów jest odczytywana z DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` na konsoli) tylko wtedy, gdy potrzebuje jej wybór tematu. Temat obrazkowy utworzony w interfejsie głównym konsoli Xbox przechowuje tapetę jako surowe piksele, a nie JPEG: ` RGB`, szerokość i wysokość jako słowa big-endian, a potem bajty czerwieni, zieleni i błękitu, wiersz po wierszu; `WallpaperImage` zamienia je w tle na piksele `WriteableBitmap`. Wybrany temat też jest zachowywany dla każdego profilu i dla stanu bez zalogowanego profilu, w `Data\ThemeChoice\<offline XUID or Nobody>.txt`; profil bez wyboru podąża za tematem interfejsu głównego konsoli Xbox, co dla stanu bez zalogowanego profilu oznacza własny wygląd Silverdash. Tematy z edytora są przechowywane dla każdego profilu w `Data\CustomTheme`, a zapisane dla wszystkich w `Data\SavedThemes`.

**Multimedia**: odtwarzacz platformy odtwarza tylko z URI, więc panel udostępnia mu plik z dysku przez HTTP na samej konsoli (port 4602, z kluczem wymyślanym przy każdym uruchomieniu w każdym URL). Pliki serwera multimediów idą przez ten sam serwer, bo odtwarzacz nie odtwarza z innej maszyny. Serwery multimediów są znajdowane wyszukiwaniem SSDP i przeglądane przez ich ContentDirectory; `tests/dlna_server.py` to mały serwer do wypróbowania tego.

**Grafika** (`Services/MarketplaceArt.cs`): okładka, tło, baner i kafelek pochodzą najpierw z [x360db](https://github.com/xenia-manager/x360db), z jego własnych kopii w GitHub Pages (`titles/<title ID>/artwork/`; dla gry z pierwszej konsoli Xbox z jej wydania Xbox Originals, tak jak ma ją Marketplace), zachowane jako `Data\Art\<title ID>\x360db-<file>`, dla tego, czego nie zachowano już z Marketplace (grafika zachowana stamtąd zostaje). Okładka gry z pierwszej konsoli Xbox, której x360db nie ma, pochodzi z [xdb](https://github.com/xemu-project/xdb), czyli miniatura okładki 256 na 365 (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, więc 4D530002 to `MS/002`), pod własnym ID gry, zachowana jako `xdb-boxartlg.jpg`; bez nich, i dla zrzutów ekranu, z Xbox Marketplace (`download.xbox.com` i katalog, przez HTTP). Szczegóły tytułu (nazwa, opis, gatunek, producent, wydawca i data wydania) też pochodzą z `info.json` x360db, zachowanego jako `x360db-info.json`, a z katalogu tylko dla tytułu, którego x360db nie ma. GitHub udostępnia tylko HTTPS. `HttpWebRequest` platformy obsługuje HTTPS, ale tylko ze starymi urzędami certyfikacji konsoli (dociera dziś do `api.github.com` i GitHub Pages, ale nie do `github.com` ani `example.com`) i w wątku interfejsu, więc ruch idzie przez [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl na Mbed TLS z TLS 1.2 i 1.3, jako `https360.dll` obok `default.xex` z `cacert.pem`, certyfikatami głównymi Mozilli, wywoływany przez `HttpsClient` w `Silverlight360.Https.dll`, do którego odwołuje się projekt. Aplikacja uruchamia go ze stertą 16 MB (`App.xaml.cs`), a nie 96 MB biblioteki. `tools\Configure.ps1` pobiera je z jego wydania na GitHub, sprawdzone z jego SHA-256, do `lib/Silverlight360.Https` (git go ignoruje); nowsze wydanie to zmiana `$httpsVersion` i `$httpsSha256` tam. Ładuje się pod 0x8D000000, adresem bazowym wolnym w procesie aplikacji Silverlight na konsoli. Plik, którego źródło nie ma, zostawia znacznik `.missing`, o który pyta się ponownie po 7 dniach, a źródło, do którego nie można dotrzeć, jest pomijane przez 2 minuty bez wstrzymywania drugiego. `net.https <url>` serwera debugowania wysyła żądanie przez Silverlight360.Https. `net.dropin` rejestruje zamiennik Silverlight360.Https (`HttpsRequestCreator`) dla `https://` do ponownego uruchomienia panelu, więc `net.fetch` (`HttpWebRequest`) i `net.webclient` (GET przez `WebClient`, a z treścią POST) idą przez niego; sam panel go nie rejestruje.

**Ustawienia systemu** (`Services/ConsoleSettings.cs`): Ustawienia konsoli z interfejsu głównego konsoli Xbox (dash 2.0.17559) odczytywane i zapisywane tak jak on: ustawienia XConfig przez `ExGetXConfigSetting`/`ExSetXConfigSetting` (kategoria użytkownika 3, kategoria Xbox 7), opcje sterownika wideo (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` i kontroler systemowy dla pilota. Ustawienia sieci (`Services/NetworkSettings.cs`, `Native/XNet.cs`) idą przez konfigurację sieci xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, potem `XnpConfig`; xam przechowuje ją zaszyfrowaną w kategorii 5 XConfig) i opcje karty bezprzewodowej (`XNetGetOpt`/`XNetSetOpt`); Statystyki sieci mierzą za pomocą gniazd konsoli, echem UDP do `x1ds.xboxlive.com:3074`, wysyłaniem do `networktest.xboxlive.com` i pobieraniem HTTP z `speedtest.xboxlive.com`, tak jak interfejs główny konsoli Xbox. Dane systemowe (`Services/SystemInfo.cs`) odczytują numer seryjny i identyfikator konsoli przez `XeKeysGetKey`/`XeKeysGetConsoleID`, wersje jądra z jego eksportów, a kody pomocy technicznej tak, jak buduje je interfejs główny konsoli Xbox, oprócz E i P: `XamPackageManagerGetAuthoritativeManifestVersion` wyłącza konsolę, gdy wywoła ją aplikacja, więc te dwa są pominięte. Dla wyświetlacza HDMI lub DVI lista rozdzielczości dodaje tryby, które podaje `VdEnumerateVideoModes`, ale ta funkcja wywołuje z powrotem kod zarządzany, czego środowisko uruchomieniowe konsoli odmawia (wyświetlacz xenia nigdy tak daleko nie dochodzi); zamiast tego pokazywana jest lista HDTV. Rozdzielczość jest zapisywana przez `VdSetDisplayModeOverride` na następne uruchomienie wyświetlacza. Jej listy, 83 strefy czasowe, 42 ustawienia regionalne i listy języków, są w `ConsoleSettingsTables.cs`. Interfejs główny konsoli Xbox wprowadza ustawienie wideo, resetując własny wyświetlacz; Silverdash360 zamiast tego uruchamia się ponownie, a dla rozdzielczości zachowuje starą w `Data\display-trial.txt`, by ją przywrócić, jeśli uruchomienie w nowej nie zostanie potwierdzone w ciągu 10 sekund. Uruchomiony ponownie ze strony ustawień, wraca do tej strony przez sekcję ustawień i Ustawienia systemu (`Data\settings-return.txt`), więc B wraca tą samą drogą. Polecenia ustawiające kontrolera systemowego (0x95 dla Pilota) idą bez bufora odpowiedzi: `HalSendSMCMessage` czeka na odpowiedź, trzymając jądro, a one jej nie wysyłają. `xconfig.get <category> <setting> <size>` i `xconfig.av` serwera debugowania je odczytują.

**Aktualizacje**: najnowsze wydanie pochodzi z API GitHub przez HTTPS za pośrednictwem Silverlight360.Https (zobacz **Grafika**), w wątku w tle, a zip z pliku do pobrania wydania, po przekierowaniu do magazynu plików GitHub. 0.1.4 i wcześniejsze pobierają przez `HttpWebRequest` platformy, który dociera do API GitHub z własnymi urzędami certyfikacji konsoli; Silverlight360.Https sprawia, że aktualizacje działają dalej, jeśli certyfikaty GitHub przejdą do urzędu, którego konsola nie zna. Zip jest sprawdzany z rozmiarem i SHA-256 wydania, jego pliki zapisywane obok plików panelu jako `.new`, nazwa każdego działającego pliku zmieniana na `.old` (system na to pozwala dla używanego pliku), a nowy umieszczany na jego miejscu; niepowodzenie przywraca stare. Obraz natywny wydania jest instalowany tylko na środowisku uruchomieniowym, które zapisuje jego `NativeImage.txt`; bez tego aktualizacja zmienia też nazwę zainstalowanego `Silverdash360.ni.dll` na `.old`, a panel działa w trybie interpretowanym. Panel uruchamia się ponownie, a następne uruchomienie usuwa pliki `.old`. Kompilacje Debug same nie sprawdzają; testują to `update.check`, `update.verify` i `update.install` serwera debugowania.

## Rozszerzanie { #extending-it }

- **Nowa sekcja huba**: zaimplementuj `IDashboardModule` (lub dziedzicz po `DashboardModule`) i dodaj ją do `ModuleRegistry` albo wywołaj `ModuleRegistry.Register`, zanim hub zostanie pokazany. Sekcja dostarcza widok, nagłówek, kolejność i legendę oraz przekazuje lewą i prawą krawędź krzyżaka do huba przez `ForwardEdges`.
- **Nowe podstawowe ustawienie**: dodaj `BasicSetting` do `BasicSettings.All` z `Since` o jeden wyższym niż najnowsze. Ustawienia je pokazują, a ekran powitalny otwiera się raz po aktualizacji, która je przynosi, z nim oznaczonym jako nowe.
- **Odróżnianie większej liczby aplikacji od gier**: dodaj `ITitleClassifier` do `Library.Classifiers`. Klasyfikatory są pytane po kolei, a wygrywa pierwsza odpowiedź.
- **Inne źródło zawartości**: zaimplementuj `IContentSource`, na przykład aby pokazywać pakiety z udziału sieciowego, i przekaż je do `Library`.
- **Nowy widok tytułów**: `TileGrid` przyjmuje dowolny `ITileTemplate`. `RowTemplate` tworzy wiersze z opisu `RowData`, a `CoverTileTemplate` tworzy okładki.
