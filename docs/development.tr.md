# Geliştirme { #development }

Silverdash360, .NET 10 ve Avalonia üzerinde C# ve XAML ile yazılmıştır ve Xbox 360 için [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) ile derlenir.

## Derleme { #building }

Windows'a, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)'sına ve bu deponun yanındaki `Xbox360ADK` adlı bir klasörde (ya da klasörünü `ADK360` ortam değişkeni gösteriyorsa herhangi bir yerde) Xbox360ADK'ya ihtiyacınız var. Kitin [sürümlerindeki](https://github.com/Digiex/Xbox360ADK/releases) zip dosyasında konsolun çalışma zamanı derlenmiş olarak bulunur; deposunun bir klonu ise [kaynaktan derlenmiş](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md) bir çalışma zamanı gerektirir. Önceden derleme (ahead of time) için ayrıca [xenia-edge](https://github.com/has207/xenia-edge) gerekir; yeri kite bir kez, PowerShell'de kitin klasöründen bildirilir:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Ardından aynı klasörden:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Paket `src\Silverdash360\bin\Release\xbox\` içindedir: Silverdash360'ın çalışmak için ihtiyaç duyduğu her şey oradadır, bu yüzden klasörü konsola kopyalayın ve `default.xex` dosyasını başlatın.

- `-Aot`, kodu önceden yerel görüntülere, yani `.ni.dll` dosyalarına derler. Derleyici konsolun kendi derleyicisidir, bu yüzden xenia'da ya da `-CompileOn Devkit` ile bir geliştirme kitinde çalışır. `aot-assemblies.txt` derlediği bütünleştirilmiş kodları (assembly), `app.aotprofile` ise yöntemleri listeler. Kitin [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) sayfasına bakın.
- Bu seçenek olmadan derleme daha hızlıdır ve xenia gerektirmez, ama konsol kodu çalışırken derler: Silverdash360'ın başlaması bu şekilde 18 saniye sürdü, önceden derlenmişken ise yaklaşık 5.
- Hata ayıklama sunucusu, Ayarlar > **Hata ayıklama sunucusu** onu açana kadar kapalıdır. `default.xex` dosyasının yanındaki `debug-server` adlı bir dosya, orada olduğu sürece onu her çalıştırmada açar; bu, test içindir. Sunucunun parolası yoktur, bu yüzden dosyayı başkaları için olan derlemelerde bırakmayın.

PC sürümü kendi başına bir projedir: [PC'de](pc.md#building-it) sayfasına bakın. [AVALONIA.md](../AVALONIA.md) konsol sürümünün nasıl ortaya çıktığına ve nelerin ölçüldüğüne dair notlar içerir, [PLUGINS.md](../PLUGINS.md) ise eklenti ve pano stili yapmayı anlatır.

## Sürüm yayımlama { #releasing }

1. Testler, çıkacak derlemeyle bir konsolda, perakende konsollarda da geçer (`tests/run_tests.py`).
2. `docs` ve resimleri yeni sürümün ne yaptığını anlatır, proje dosyasındaki `Silverdash360Version` da yeni sürümdür. Commit edin.
3. `AutoUpdate.zip`, `silverlight-autoupdate` dalınınkidir (oradaki `AUTOUPDATE.md`): 0.5.0 veya öncesindeki konsolları bu sürüme geçiren, Silverlight için son sürüm; her sürümde aynıdır.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` zip dosyalarını `dist` içinde oluşturur ve denetler: her şey commit edilmiş, sürüm numarası son sürümünkinden yüksek, paket bu commit'in, yerel görüntüleri ve lisansları yerinde, içinde bir testten kalan hiçbir şey yok. `-Trial`, PC'nizde kalacak zip dosyaları için bulduklarını uyarıya dönüştürür. `.\tools\Release-Windows.ps1`, PC'ninkini, yani `Silverdash360-Windows-<version>.zip` dosyasını (kendi .NET'iyle 64 bit Windows ve her dosyayı adlandıran `files.txt`) aynı denetimlerle oluşturur; PC derlemesinin uygulama içi güncelleştirmesi yalnızca onu alır.
5. `dist\release-notes.md` dosyasını doldurun. 0.5.0'ın güncelleştirme ekranı ilk 12 satırı düz metin olarak gösterir, bu yüzden güncelleştirmenin nasıl ilerlediği en başta yer alır.
6. Her sürümün geçmesi gereken güncelleştirme testini çalıştırın: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. `dist` içindeki Xbox 360 zip dosyası ve Windows zip dosyası için, son sürümün kendini yeni sürüme, yeni sürümün de kendini daha sonraki bir sürüme (aynı commit'in 999.0.0 olarak yeniden derlenmişi) güncelleştirmesini sağlar; her biri kendi güncelleştirmesiyle, PC'de GitHub gibi yanıt veren bir sunucudan. Windows zip dosyası PC'de, pencere olmadan denenir; Xbox 360 zip dosyası ise bir panonun çalıştığı ve hata ayıklama sunucusunun açık olduğu bir konsolda, testin kendi klasöründe (`-Folder`). Geçenler, her zip dosyasının SHA-256 değeriyle birlikte `dist\Silverdash360-<version>-update-test.json` dosyasına yazılır, bu yüzden yeniden oluşturulan bir zip dosyasının testi de yeniden yapılmalıdır. Ayrıntılar `tests/README.md` dosyasındadır.
7. Commit'i `v<version>` olarak etiketleyin, etiketi push edin ve `.\tools\Publish-Release.ps1` ile yayımlayın: dört zip dosyası ve onların `.sha256` dosyalarıyla bir ön sürüm (pre-release). İki zip dosyası da şu anki halleriyle güncelleştirme testini geçmediyse hiçbir şey yayımlamaz (`-Check` yalnızca denetler). `AutoUpdate.zip` dosyasının ada göre ilk sırada olduğunu denetleyin: 0.5.0 bulduğu ilk zip dosyasını alır.
8. Her panoya sunulmadan önce GitHub'ın kendi dosyalarından deneyin: bir konsolda `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` (0.5.2'de `update.url`, `AUTOUPDATE.md` dosyasına bakın). Sonra onu en son sürüm yapın: `gh release edit v<version> --prerelease=false --latest`. `Silverdash360-<version>-build.txt` dosyasını saklayın: sürümün derlendiği commit'ler ve çalışma zamanı ondadır.

## Belgeler { #the-documentation }

Bu site, [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) ile derlenen `docs` klasörüdür. `master`'a onu değiştiren bir push, onu GitHub Pages'te yayımlar (`.github/workflows/docs.yml`). Önizlemek için:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Hata ayıklama sunucusu ve testler { #debug-server-and-tests }

Hata ayıklama sunucusu açıkken (Ayarlar > **Hata ayıklama sunucusu** onu açtığında ya da `default.xex` yanındaki bir `debug-server` dosyasıyla başlangıçtan itibaren), TCP 4601 numaralı bağlantı noktasında her biri bir satır olan komutlar alır ve bir satır JSON ile yanıt verir: kitaplığın içerdikleri, doğrudan çağrılan konsol işlevleri, bellek, günlük, ekrandakiler, düğme basışları, kare hızları ve panonun kendi işlerinin kıyaslamaları. Ayarlar adresini gösterir. Ayar saklanır, bu yüzden ayarı açık olan bir derlemenin üzerine dağıtılan bir derleme de açık başlar; parolası yoktur, bu yüzden açıkken ağdaki herkes panoyu denetleyebilir.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

İlki API, işlevsel ve performans testlerini konsola karşı çalıştırır ve performansı daha önceki bir çalıştırmayla karşılaştırabilir; ikincisi komut yazmak için bir kabuktur. Komutlar, protokol ve test ekleme için [tests/README.md](../tests/README.md) dosyasına bakın.

Yeni bir derlemeyi konsola koymak ve başlatmak için, panonun kendi FTP sunucusu ve hata ayıklama sunucusu üzerinden:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Panonun nereden çalıştığını bulur (yoksa `/Hdd1/Apps/Silverdash360`), yalnızca değişen dosyaları yükler, çalışan hiçbir dosyanın üzerine yazılmaması için yeni derlemeyi bir hazırlık klasörü üzerinden başlatır, açıldığını denetler ve `--` sonrasında verilen testleri çalıştırır. [Bir derlemeyi dağıtma](../tests/README.md#deploying-a-build) bölümüne bakın.

## xenia-edge'de çalıştırma { #running-in-xenia-edge }

Bir derleme yaptıktan sonra, kitin klasöründen:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Panonun günlüğünü yazıldıkça gösterir ve verilen saniye sonunda xenia'yı durdurur. Pano, paketlerini konsolun xenia-edge'in eski sürümlerinde bulunmayan işlevleriyle okur, bu yüzden güncel bir sürüm kullanın. Sistem ayarları orada konsolun ayarlarını okuyamaz.

xenia başlattığı oyuna kendine ait bir sürücü verir, bu yüzden pano nereden çalıştığını anlayamaz; xenia'nın sabit diskinde de yalnızca `Content` klasörü vardır. Ayarlarını, kitaplığını ve görsellerini saklaması için paketi xenia'nın içerik klasöründeki `Content\Silverdash360` içine kopyalayın ve oradan çalıştırın: pano kendini `/Hdd1/Content/Silverdash360` olarak bulur ve verilerini yanındaki `Data` içinde tutar. Yeni bir kurulum gibi başlamak için `Data` klasörünü silin.

### Belgeler için ekran görüntüleri { #screenshots-for-the-docs }

`tools/docs_screenshots.py`, belgelerin ekran görüntülerini hata ayıklama sunucusu açıkken çalışan bir panodan, bir konsolda veya xenia'da, her seferinde bir dil olmak üzere alır. `--test-library`, bunlar için rafları test kitaplığının oyunlarıyla doldurur:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

İngilizce olanlar `docs/images/<name>.webp`, diğerleri ise `<name>.<language>.webp` olur; belgelerin o dildeki sayfaları bunları gösterir ([Belgeleri çevirme](translating.md#translating-the-docs)).

### Test kitaplığı { #the-test-library }

Arayüzü, xenia'da olduğu gibi az şeyin yüklü olduğu bir yerde her boyutta bir kitaplıkla denemek için bir test kitaplığı vardır: gerçek oyunlar için uydurulmuş paketler, konsolun kendi paketleriyle birlikte listelenir. Raflar, filtreler, arama, depolama ve oyun sayfaları bunlara gerçek paketler gibi davranır, kapak görselleri ve ayrıntıları da her oyununki gibi oyun kimliğine göre x360db ve xdb'den gelir. Hiçbiri bir sürücüde değildir, bu yüzden birini başlatmak yalnızca test kitaplığında olduğunu söyler ve kitaplık önbelleğinde tutulmazlar.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Paketlerde bulunmadığı için `tests/library/TestLibrary.tsv` dosyasının `default.xex` yanına kopyalanması gerekir. Hata ayıklama sunucusunun `library.test` komutu her türden kaç oyun olacağını alır: Xbox 360 oyunları, Arcade, Indie ve XNA, Orijinal Xbox oyunları ve uygulamalar; burada her biri en fazla 50, ya da hepsi için `all`, yaklaşık 7.000, veya `off`. `library.test` kitaplığı hemen yeniden okur. xenia'da her türden 300 kadarla sınırlı kalın: daha fazlasıyla xenia, kitaplık okunurken "Overflowed stackpoints" ile durur; bir konsolda bu olmaz (kendi paketlerinin yanında her türden 1.000, yaklaşık 3.800 oyun gösterir). İlk 12 oyunun her birinde, oyun sayfasının içeriği için bir eklenti, bir oyun güncelleştirmesi ve bir kayıt vardır. Bunlar kendilerine ait bir depolama cihazındadır: rafların seçeneklerindeki **Test kitaplığı**.

Oyunlar, `tools/test_library.py` betiğinin oluşturduğu `tests/library/TestLibrary.tsv` dosyasındadır: x360db'nin `games.json` dosyasından Xbox 360 oyunları, xdb'den Orijinal Xbox oyunları ve ayıklanmış bir uygulama dökümünden uygulamalar (`--apps <folder>`, her uygulamanın `default.xex` içeren klasörü, xextool ile okunur). Oyunları güncellemek için yeniden çalıştırın.

Başlangıçta bir profille oturum açmak için xenia'yı `--logged_profile_slot_0_xuid=<offline XUID>` ile başlatın; xenia kendisine verilen bayrakları yapılandırmasında tutar, bu yüzden yeniden kimse oturum açmamış başlamak için oradaki o satırı temizleyin. Pano çalışırken oturum açmak ve kapatmak xenia'nın Profile menüsünden yapılır.

Hata ayıklama sunucusu ve FTP sunucusu için xenia'yı, bu seçeneği varsa, `--systemlink_transport=off` ile başlatın: yoksa xenia'nın System Link öykünmesi panonun soketlerini taşır ve PC'de hiçbir şey dinlemez. xenia 21 numaralı bağlantı noktasını 10021'e taşır ve sabit diskte orada yalnızca `Content` klasörü vardır.

## Nasıl çalışır { #how-it-works }

Her şey C#'tır. Konsolun kendi işlevleri sıra numarasıyla `DllImport` kullanılarak çağrılır; yapılar sabitlenmiş big-endian arabellekler olarak geçirilir: `NativeBuffer` ve `BigEndian`, `Common/` içinde. Konsolun her uygulama için ortak olan yanları, yani ekranı, kumandaları, Rehber'i, kutucuk ızgaraları, ekran klavyesi ve medya oynatıcısı, Xbox360ADK'nındır.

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

Kitaplık, konsolun panosunun okuduğu gibi okunur:

1. **İçerik**: her oyun için, ortak içerik ve oturum açan profil için `XamContentAggregateCreateEnumerator`; 0x200 baytlık `XCONTENT_DATA_INTERNAL` kayıtları döndürür: ilk başlatmada veya tam yenilemede her türden, aksi halde oyun ve uygulama başlatan türlerden (aşağıya bakın).
2. **Meta veriler**: adlar, açıklama, yayıncı, sürüm, boyut ve küçük resimler için paket başına `XamContentGetMetaDataInternal`.
3. **Profil**: `XamUserGetSigninInfo`, oyuncu kartı için `XamUserReadProfileSettings`, `XamUserCreateTitlesPlayedEnumerator` ve `XamUserCreateAchievementEnumerator`, oyun kutucukları ve oyuncu resimleri için `XamReadTile`.
4. **Başlatma**: kısmen indirilmiş veya bozuk olmadığı denetlendikten sonra paketin kaydıyla `XamContentLaunchImageInternalEx`. Bir Apps veya Games klasöründeki yürütülebilir dosya, klasörü D: sürücüsü olarak, `XamLoaderLaunchTitleEx` ve 0 bayraklarıyla başlar.
5. **FTP**: kendi iş parçacıklarında .NET'in engelleyen (blocking) `Socket`'leri (`Services/NetSockets.cs`, konsolun Winsock'u üzerindeki xsdk soketleriyle); bir soketi kapatmanın beklemeyi durdurması için her bekleme en fazla 250 ms'lik bir `Poll`'dur; ve çekirdeğin sürücülerin aygıt yolları üzerindeki dosya çağrıları.

`LibraryCache`, kayıtları ve başlık meta verilerini panonun yüklü olduğu klasörün `Data` klasöründe tutar: konsolun paketleri ile Apps ve Games yürütülebilir dosyaları, kim oturum açmış olursa olsun aynı, `library.bin` içinde; her profilin kendi paketleri (kayıtları ve temaları) `Profiles\<offline XUID>.bin` içinde. Bir paket, kaydının XUID'si ne derse desin, profilin listelemesi onu bulduğunda profilindir. Başlatmada önce kaydedilmiş kitaplık, konsolun paketleri oturum açan profilinkilerle birlikte gösterilir. Ardından yalnızca oyun ve uygulama başlatan türler, disk kurulumları ve temalarla birlikte yeniden listelenir: bir konsolda listelenen her tür, ne kadar az paketi olursa olsun 2 saniyeden fazla, artı paket başına yaklaşık 16 ms sürer, ve bunlar binlerce paketin birkaç yüzüdür. Konsolun listelemeleri örtüştüğü için dokuz tür aynı anda, her biri bir iş parçacığında listelenir: art arda 25 s, aynı anda 13 s (hata ayıklama sunucusunun `library.types` komutu ikisini de ölçer). Eklentiler, kayıtlar, avatar öğeleri, videolar ve geri kalanlar kaydedildiği gibi kalır; bir oyunun sayfası o oyunun paketlerini yeniden listeler (Air Band gibi bir uygulama içeren bir eklenti, içinde bulunanı korur) ve ayarlardaki **Kitaplığı yenile** her şeyi listeler. Yalnızca dosyaların bilmediği paketlerin başlıkları okunur. Kimse oturum açmamışken yalnızca konsolunkiler gösterilir. Rehber'den bir profilin oturum açması veya kapatması yalnızca profilin kısmını değiştirir: yeni profilin dosyası ve listelemesi okunur, onun ve eski profilin dokunduğu oyunlar yeniden oluşturulur (ya da yalnızca oynama istatistikleri ve kayıtları değiştiğinde kopyalanır) ve konsolun paketleri olduğu gibi kalır. Yenileme sırasında oturum açmak, profil gösterilene kadar yenilemeyi duraklatır. Hata ayıklama sunucusunun `library.profile` komutu bunu adım adım ölçer ve tam bir oluşturmayla karşılaştırır. Kitaplığın, görsellerin ve Marketplace'in okunması kullanıcı hareket ederken duraklar (`UiIdle`) ve bir kayıt, eskisi değiştirilmeden önce yeni bir dosyaya yazılır, böylece işlemin ortasında bir oyun başlatmak onu kaybettirmez.

**Temalar**: kullanılan tema profil başına `Data\CurrentTheme\<offline XUID>` içinde tutulur: duvar kağıtları ve birincisinden çıkarılan renkler, temayı adlandıran `theme.txt` ile (`package:<title>/<file>` veya `builtin:<n>`). Bir başlatma yalnızca profilin tema seçimini okur; saklanan temayı adlandırdığında duvar kağıtları ve renkler oradan gelir, paket bağlanmadan veya bir duvar kağıdından yeniden örnek alınmadan. Tema dosyaları değişmez, bu yüzden karşılaştırılan yalnızca addır. Yerleşik temaların listesi DashPack'ten (konsolda `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) yalnızca tema seçici onu istediğinde okunur. Xbox Panosu'nda yapılan bir resim teması, duvar kağıdını JPEG yerine ham pikseller olarak tutar: ` RGB`, big-endian sözcükler olarak genişlik ve yükseklik, ardından her seferinde bir satır kırmızı, yeşil ve mavi baytlar; `WallpaperImage` bunları arka planda bir `WriteableBitmap`'in piksellerine dönüştürür. Seçilen tema da her profilin ve kimsenin oturum açmadığı durumun kendisinedir, `Data\ThemeChoice\<offline XUID or Nobody>.txt` içinde; seçimi olmayan Xbox Panosu'nun temasını izler, bu da kimse oturum açmamışken Silverdash'in kendi görünümüdür. Düzenleyiciden gelen temalar profil başına `Data\CustomTheme` içinde, herkes için kaydedilenler de `Data\SavedThemes` içinde tutulur.

**Medya**: müzik ve videolar kitin `MediaPlayer`'ı ile oynatılır (FFmpeg, `adkmedia.dll` içinde, ilk kez bir şey oynatıldığında yüklenir); bir sürücüdeki dosyayı aygıt yoluyla, bir medya sunucusununkini URL'siyle açar. Konsolun kendisindeki bir HTTP sunucusu olan `LocalMediaServer` (4602 numaralı bağlantı noktası, her URL'de her başlatmada uydurulan bir anahtarla) resimleri ve eklentilerin aktardığı akışları sunar. Medya sunucuları bir SSDP aramasıyla bulunur ve ContentDirectory'leri üzerinden gezilir; `tests/dlna_server.py` bunu denemek için küçük bir sunucudur.

**Görseller** (`Services/MarketplaceArt.cs`): kapak görseli, arka plan, afiş ve kutucuk, Marketplace'ten zaten tutulmayanlar için (ondan tutulan görsel kalır), önce [x360db](https://github.com/xenia-manager/x360db)'nin GitHub Pages üzerindeki kendi kopyalarından gelir (`titles/<title ID>/artwork/`; bir Orijinal Xbox oyununun görselleri, Marketplace'teki gibi, Xbox Originals sürümünün altında) ve `Data\Art\<title ID>\x360db-<file>` olarak tutulur. x360db'de olmayan bir Orijinal Xbox oyununun kapak görseli, oyunun kendi kimliği altında, [xdb](https://github.com/xemu-project/xdb)'den, kapağının 256 x 365 küçük resminden gelir (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, yani 4D530002 `MS/002`'dir) ve `xdb-boxartlg.jpg` olarak tutulur; bunlar olmadan ve ekran görüntüleri için ise Xbox Marketplace'ten (`download.xbox.com` ve katalog, HTTP üzerinden) gelir. Bir oyunun ayrıntıları (adı, açıklaması, türü, geliştiricisi, yayıncısı ve çıkış tarihi) da x360db'nin `info.json` dosyasından gelir ve `x360db-info.json` olarak tutulur; katalogdan yalnızca x360db'de olmayan bir oyun için gelir. HTTPS, `default.xex` içindeki OpenSSL'in TLS'i ve `ssl\cert.pem` içindeki Mozilla kök sertifikalarıyla .NET'in `HttpClient` sınıfından (`Compat/Https.cs`) geçer. Bir kaynağın sahip olmadığı bir dosya bir `.missing` işareti bırakır ve 7 gün sonra yeniden sorulur; ulaşılamayan bir kaynak, diğerini bekletmeden 2 dakika boyunca bırakılır. Hata ayıklama sunucusunun `net.https <url>` komutu aynı yolla bir istek yapar.

**Sistem ayarları** (`Services/ConsoleSettings.cs`): Xbox Panosu'nun Konsol Ayarları (pano 2.0.17559) onun yaptığı gibi okunur ve yazılır: `ExGetXConfigSetting`/`ExSetXConfigSetting` üzerinden XConfig ayarları (kullanıcı kategorisi 3, Xbox kategorisi 7), video sürücüsünün seçenekleri (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` ve uzaktan kumanda için sistem denetleyicisi. Ağ Ayarları (`Services/NetworkSettings.cs`, `Native/XNet.cs`) xam'ın ağ yapılandırmasından (`XnpLoadConfigParams`/`XnpSaveConfigParams`, ardından `XnpConfig`; xam onu XConfig kategorisi 5'te şifreli tutar) ve kablosuz bağdaştırıcının seçeneklerinden (`XNetGetOpt`/`XNetSetOpt`) geçer; Ağ İstatistikleri, Xbox Panosu'nun yaptığı gibi konsolun soketleriyle ölçer: `x1ds.xboxlive.com:3074` adresine bir UDP yankısı, `networktest.xboxlive.com` adresine bir yükleme ve `speedtest.xboxlive.com` adresinden bir HTTP indirmesi. Sistem Bilgileri (`Services/SystemInfo.cs`), seri numarasını ve konsol kimliğini `XeKeysGetKey`/`XeKeysGetConsoleID` ile, çekirdeğin sürümlerini dışa aktarımlarından, destek kodlarını da E ve P dışında Xbox Panosu'nun oluşturduğu gibi okur: `XamPackageManagerGetAuthoritativeManifestVersion` bir uygulama onu çağırdığında konsolu çökertir, bu yüzden bu ikisi dışarıda bırakılır. HDMI veya DVI bir ekran için çözünürlük listesi `VdEnumerateVideoModes`'un verdiği modları ekler; bunlar listelenemediğinde yerlerine HDTV listesi gösterilir. Bir çözünürlük `VdSetDisplayModeOverride` ile kaydedilir, ardından `VdSetDisplayMode` çıkışı ayarların ve bu geçersiz kılmanın verdiği moda geçirir. Çekirdek, bir oyun sona erdiğinde geçersiz kılmayı unutur ve modu yalnızca ayarlardan belirler; HDMI'da bunlar yalnızca 60 Hz modları verir. Bu yüzden vermedikleri bir mod (50 Hz'de 576p, 720p veya 1080p ya da denenmekte olan bir zamanlama) `Data\display-mode.txt` içinde tutulur, her başlatmada ekran açılmadan önce yeniden ayarlanır (`Services/DisplayModes.cs`) ve kablo değiştiğinde bırakılır. Listeleri, yani 83 saat dilimi, 42 yerel ayar ve dil listeleri, `ConsoleSettingsTables.cs` içindedir. Ardından Silverdash360 ekranını yeni boyutta açmak için yeniden başlar, bir çözünürlük için de yeni çözünürlükteki başlatma 10 saniye içinde onaylanmazsa geri koymak üzere eskisini `Data\display-trial.txt` içinde tutar. Bir ayarlar sayfasından yeniden başlatıldığında, Ayarlar bölümü ve Sistem ayarları üzerinden o sayfaya geri döner (`Data\settings-return.txt`), böylece B aynı yoldan geri gelir. Sistem denetleyicisinin ayar komutları (Uzaktan Kumanda'nın 0x95'i) yanıt arabelleği olmadan gönderilir: `HalSendSMCMessage` çekirdek tutulurken bir yanıt bekler ve bunlar yanıt göndermez. Hata ayıklama sunucusunun `xconfig.get <category> <setting> <size>` ve `xconfig.av` komutları bunları okur. `display.state` çıkışın modunu, kabloyu, video bayraklarını ve ekranın kabul ettiği modları verir; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]`, çekirdeğin o hızda zamanlamasına sahip olduğu herhangi bir modu, görüntü ayarlarının yaptığı gibi ayarlar (çözünürlük ayarı ve kablonun zamanlaması, 0x2B), ayarların onu tek başına verip vermediğini söyler, onu kullanıma alır ve yeniden başlar (`test` ile yalnızca sorar); `display.state` yürürlükteki geçersiz kılmayı gösterir; `display.regs <index> [count]` ekran denetleyicisinin yazmaçlarını okur; `display.clear` geçersiz kılmayı ve kayıtlı modu temizler.

**Güncelleştirmeler**: en son sürüm, GitHub'ın API'sinden HTTPS üzerinden, bir arka plan iş parçacığında gelir; sürümün `Silverdash360-Xbox360-<version>.zip` dosyası panonun klasöründeki `_release` içine indirilir, sürümün boyutuna ve SHA-256 değerine göre denetlenir ve orada açılır. Ardından her dosya yeniden adlandırılarak yerine konur, yerini aldığı dosya da `bak` içine taşınır (sistem kullanımdaki bir dosya için buna izin verir); konsolun çalışma zamanı klasördeki her DLL'i yüklediği için yeni sürümün `files.txt` dosyasının adlandırmadığı DLL'ler de taşınır. Bir hata eskilerini geri koyar. Sonra pano yeniden başlar. Hata ayıklama sunucusunun `update.check`, `update.verify` ve `update.install` komutları bunu test eder.

## Genişletme { #extending-it }

- **Başka bir görünüm**: `IDashboardShell` arayüzünü uygulayın ve `ShellRegistry.Register` ile bir kimlik altında ekleyin; `Shell` ayarı onu bir sonraki başlatmada seçer (kimliği tanımıyorsa hub başlar). Bir kabuğun ana sayfası ve istediği kadar kendi sayfası vardır; bölümlerini hata ayıklama sunucusu ve `ShellFlows` için kimlikle adlandırır, `Lists/` içindeki listeleri kendi tarzında çizer ve ortak sayfaları `DashboardContext` üzerinden açar. Bir `ShellFlows` oluşturun ve ana sayfanın ne zaman gösterildiğini ve ne zaman terk edildiğini ona bildirin; böylece hoş geldiniz ekranı, görüntü denemesi ve güncelleştirmeler hub'daki gibi sunulur. Bir kabuk ayrıca eklenti olarak ayrı da derlenebilir: `default.xex` yanındaki `Shells\` içinde, `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]` içeren ve Silverdash'in derlemesine onu kopyalamadan başvuran tek bir assembly (Silverdash360-Blades deposu böyle bir kabuktur). O zaman ayarlar "Pano stili" seçeneğini sunar; `default.xex` yanındaki `shell-hub` adlı bir dosya, ayar ne derse desin hub'ı başlatır.
- **Yeni bir hub bölümü**: `IDashboardModule` arayüzünü uygulayın (veya `DashboardModule` sınıfından türetin) ve `ModuleRegistry`'ye ekleyin ya da hub gösterilmeden önce `ModuleRegistry.Register` çağırın. Bir bölüm bir görünüm, bir başlık, bir sıra ve bir açıklama verir ve D-pad'in sol ve sağ kenarlarını `ForwardEdges` ile hub'a devreder.
- **Yeni bir temel ayar**: `BasicSettings.All` listesine, `Since` değeri en yenisinden bir fazla olan bir `BasicSetting` ekleyin. Ayarlar onu listeler, hoş geldiniz ekranı da onu getiren güncelleştirmeden sonra bir kez, onu yeni olarak işaretleyerek açılır.
- **Daha fazla uygulamayı oyunlardan ayırma**: `Library.Classifiers` listesine bir `ITitleClassifier` ekleyin. Sınıflandırıcılara sırayla sorulur ve ilk yanıt kazanır.
- **Başka bir içerik kaynağı**: örneğin bir ağ paylaşımından paket listelemek için `IContentSource` arayüzünü uygulayın ve onu `Library`'ye geçirin.
- **Oyunların yeni bir görünümü**: kitin `TileGrid`'i herhangi bir `ITileTemplate` alır. Onun `RowTemplate`'i bir `RowData` tanımından satırlar, buradaki `CoverTileTemplate` ise kapaklar oluşturur.
