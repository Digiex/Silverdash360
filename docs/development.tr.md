# Geliştirme { #development }

Silverdash360, Xbox 360'ın Silverlight platformu için C# ve XAML ile yazılmıştır ve [Silverlight360](https://github.com/Digiex/Silverlight360) SDK'sıyla derlenir.

## Derleme { #building }

Silverlight360'ın ihtiyaç duyduklarına ([başlangıç kılavuzuna](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) bakın), bir çalışma zamanı profili dahil ([Çalışma zamanı](#the-runtime) bölümüne bakın), ihtiyacınız var. Önce, klonladıktan sonra bir kez, PowerShell'de:

```powershell
.\tools\Configure.ps1
```

Silverlight360'ı bulur: `-Sdk <folder>`, `SILVERLIGHT360` ortam değişkeni, son yapılandırma ya da bu deponun yanındaki bir `Silverlight360` klonu; hiçbiri yoksa oraya klonlamayı önerir (`-CloneSdk` ile sormadan). Ardından Silverlight360'ın kendi `tools\Configure.ps1` betiğini çalıştırır; bu betik MSBuild'i, Silverlight 3 SDK'sını ve çalışma zamanı profilini denetler, XboxNGen'i alır ve xenia-edge'i bulur (ya da indirmeyi önerir); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` ve `-NonInteractive` ona iletilir. Sonra paketin HTTPS için ihtiyaç duyduğu [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) sürümünü indirir, SHA-256 değerine göre denetler ve `lib\Silverlight360.Https` içine açar (git bunu yok sayar). Son olarak bu deponun diğer araçlarının ihtiyaç duyduklarını denetler; derleme bunların hiçbirine ihtiyaç duymadığı için hepsi isteğe bağlıdır: `tools\deploy.py`, `tools\screenshot.py` ve testler için Python 3.7 veya üstü, `tools\Release.ps1` için GitHub CLI ve belgeler için MkDocs. Bulduklarını `config.json` dosyasına yazar (git bunu yok sayar), böylece diğer araçların `-Sdk` gerekmez; `.\tools\Configure.ps1 -Show` bunu yazdırır. Eksik olduğunu bildirdiği bir şeyi yükledikten sonra ya da XboxNGen'i güncellemek için yeniden çalıştırın.

Ardından:

```powershell
.\tools\Build.ps1 -Debug
```

Her derleme iki türden biridir:

- `-Debug` hata ayıklama sunucusu açık başlar (aşağıya bakın) ve `src\Silverdash360\bin\Debug\xbox\` içine yazılır. `tools\deploy.py`, `tools\Run.ps1` ve testler bunu kullanır.
- `-Release` hata ayıklama sunucusu kapalı başlar, ta ki Ayarlar > **Hata ayıklama sunucusu** onu açana kadar, ve `src\Silverdash360\bin\Release\xbox\` içine yazılır. Başkaları için yapılan derlemeler bunlardır. `tools\Run.ps1 -Release` bunu çalıştırır.

Her ikisi de `Silverdash360.dll` dosyasını [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) ile bir yerel görüntüye, `Silverdash360.ni.dll`, derler (SDK'nın `Build-XboxApp.ps1` betiğinin varsayılan olarak yaptığı gibi; onun [yerel görüntüler](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) sayfasına bakın); böylece panonun kodu, çalışma zamanının IL yorumlayıcısı yerine derlenmiş olarak çalışır: bir konsolda kıyaslamaları onlarca ila yüzlerce kat daha hızlı çalışır. Bu, `tools\Configure.ps1` betiğinin kurduğu [xenia-edge](https://github.com/has207/xenia-edge)'i (commit 1198c6b veya sonrası) bir dakika kadar çalıştırır ve başka bir xenia-edge çalışırken bunu yapamaz. `-NoNGen` görüntü olmadan, daha hızlı derler; o paket yorumlanarak çalışır. Görüntü imzasızdır; Silverdash360'ın çalıştığı konsollar buna izin verir.

Bir görüntü, yapıldığı `Silverdash360.dll` dosyasının tam olarak kendisine bağlıdır: daha yeni bir `Silverdash360.dll` yanında bırakılan bir görüntü, çalışma zamanını başlarken durdurur. Bir derlemede her zaman eşleşen bir görüntü vardır ya da hiç yoktur; `tools\deploy.py`, `tools\Run.ps1 -Install` ve uygulama içi güncelleştirme, koydukları şeyde görüntü yoksa yüklü bir görüntüyü yeniden adlandırır veya siler. XboxNGen'in lisansının istediği gibi, görüntü yüklüyken ayarlar **XboxNGen**'i listeler.

`-AppOnly`, Silverdash360'ın yalnızca kendi dosyalarını, çalışma zamanı olmadan ama yerel görüntüyle birlikte, `bin\<Debug|Release>\app\` içine yazar. Görüntü önce `bin\<Debug|Release>\xbox\` içinde kalan paketin tamamında yapılır ve yalnızca SDK'nın profiliyle aynı kaynak (donor) uygulamadan (temel paketinki gibi Plex'inkinden) yapılmış bir çalışma zamanına uyar; `-NoNGen` onu dışarıda bırakır. `-Sdk`, `SILVERLIGHT360` ortam değişkeninin yaptığı gibi, `Configure.ps1` betiğinin bulduğundan başka bir SDK seçer.

Paket, SDK'nın çalışma zamanı profilinin geldiği oyun kimliğiyle (varsayılan olarak Plex) çalışır, bu yüzden o uygulama gibi başlatılır. Hata ayıklama sunucusu 4601 numaralı bağlantı noktasını parolasız dinler; Release derlemelerinin onu kapalı bırakmasının nedeni budur: onu açmak ağdaki herkesin panoyu denetlemesine izin verir.

## Çalışma zamanı { #the-runtime }

Silverdash360, konsolun kendi uygulamalarının birlikte geldiği Silverlight platformunda çalışır: çalışma zamanı (`default.xex`, `xcoreclr.dll`, `agcore.dll` ve diğerleri) ve framework derlemeleri. Bunlar Microsoft'a ve kaynak (donor) uygulamaya aittir, bu yüzden GitHub sürümlerinde yalnızca Silverdash360'ın kendi dosyaları vardır; kullanıcılar çalışma zamanını [Digiex konusundaki](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) temel paketle alır ([Kurulum](install.md) sayfasına bakın). Silverdash360'ı derlemek veya temel paketi oluşturmak için çalışma zamanını Xbox 360 için Plex uygulamasının ayıklanmış 0.0.0.7 sürümünden kendiniz oluşturun; [Silverlight360 başlangıç kılavuzu](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) onu nereden alacağınızı ve nasıl ayıklayacağınızı anlatır. Silverlight360 klasöründe PowerShell'de:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Çalışma zamanı, oluşturduğu `runtime\plex-2015\package` klasörüdür; Silverdash360'ın her sürümü için bir kez. Bir derleme onu ve Silverdash360'ın dosyalarını bir araya getirir; bir sürüm zip dosyasının dosyalarını o klasörün bir kopyasının üzerine kopyalamak da aynısını yapar. Paketin `default.xex` dosyası platformunkidir, kaynak uygulamanın oyun kimliğini çıkaracak şekilde değiştirilmiştir, bu yüzden yalnızca homebrew çalıştıran bir konsolda başlar.

## Sürümler { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1`, Silverdash360'ın kendi dosyalarının (`Build.ps1 -Release -AppOnly`, SDK'nın `XboxAppOnly` listesindekiler) bir Release derlemesini yapar, onları bir `INSTALL.txt` ile birlikte zipler ve zip dosyasını, son sürümden bu yana yapılan commit'leri notları olarak kullanıp GitHub Releases'te yayımlar. Zip dosyasında `default.xex`, çalışma zamanı veya framework derlemeleri, ya da bunların görüntüleri yoktur: bunlar Microsoft'a ve kaynak uygulamaya aittir ve biri oradaysa betik durur; bu yüzden onu yükleyen, temel paketin veya kendi çalışma zamanı profilinin üzerine koyar.

Zip dosyasında ayrıca her zaman, derlemenin tüm Release paketinde yaptığı, kendi `Silverdash360.dll` dosyasının yerel görüntüsü ve görüntünün karşısında yapıldığı çalışma zamanını kaydeden `NativeImage.txt` vardır: çalışma zamanının her yerel görüntüsü ve `xcoreclr.dll`, boyutlarıyla. Temel paketin çalışma zamanı budur (Plex'inki). Uygulama içi güncelleştirme, görüntüyü yalnızca panonun klasöründeki dosyalar kayıtla eşleştiğinde yükler; yoksa görüntüyü dışarıda bırakır ve pano yorumlanarak çalışır. `INSTALL.txt`, başka bir çalışma zamanı üzerine onu elle dışarıda bırakmayı söyler.

Her sürümün sürüm numarası bir öncekinden yüksektir ve `v<version>` olarak etiketlenir. Bu, son sürümünkinden yüksek olduğunda `Silverdash360.csproj` içindeki `Silverdash360Version` değeridir, böylece küçük veya büyük bir sürüm elle ayarlanabilir; yoksa betik son sürümün yama numarasını (ya da `-Bump Minor` veya `-Bump Major`'ın adlandırdığı kısmı) artırır. Yeni bir sürüm proje dosyasına commit edilir ve o commit push edilir, böylece sürüm ondan derlenip etiketlenir; ondan önceki her şeyin zaten commit edilip push edilmiş olması gerekir. Sürümün başlığında ayarların gösterdiği derleme numarası vardır. Betik, oturum açılmış GitHub CLI (`gh`) gerektirir. `-DryRun` sürümü gösterir, zip dosyasını derler ve notları gösterir; commit, push veya yayımlama yapmaz. `-Highlight 'Huge performance improvements'` notların en üstüne, commit'lerin üstüne satırlar koyar; güncelleştirme ekranı notların ilk satırlarını gösterir. `-NotesFile <file>`, commit'ler yerine panonun kullanıcıları için yazılmış bir Markdown not dosyası kullanır; güncelleştirme ekranı onun ilk 12 satırını düz metin olarak gösterir, bu yüzden en önemli olanı, her biri bir satır olmak üzere, başa koyun.

`.\tools\Release.ps1 -Console`, [Digiex konusunun](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) sunduğu temel paketi oluşturur ve hiçbir şey yayımlamaz: konsola kopyalanmak üzere, çalışma zamanı dahil tüm Release paketi, bir `Silverdash360` klasöründe (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`). İçinde kaynak uygulamanın ve Microsoft'un dosyaları vardır, bu yüzden GitHub yerine Digiex'te yayımlanır. Klasörün yanında `install_updates.cmd` ve `install_updates.command` (`tools\package`) vardır; bunlar en son GitHub sürümünü indirir ve dosyalarını panonun kendi güncelleştirmesinin yaptığı gibi klasöre koyar: GitHub'ın SHA-256 değerine göre denetlenmiş, `INSTALL.txt` olmadan ve `NativeImage.txt` dosyasının listelediğinden başka bir çalışma zamanı üzerine yerel görüntüler olmadan.

## Belgeler { #the-documentation }

Bu site, [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) ile derlenen `docs` klasörüdür. `master`'a onu değiştiren bir push, onu GitHub Pages'te yayımlar (`.github/workflows/docs.yml`). Önizlemek için:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Hata ayıklama sunucusu ve testler { #debug-server-and-tests }

Hata ayıklama sunucusu açıkken (bir Debug derlemesinde başlangıçtan itibaren; bir Release derlemesinde Ayarlar > **Hata ayıklama sunucusu** onu açtığında), TCP 4601 numaralı bağlantı noktasında her biri bir satır olan komutlar alır ve bir satır JSON ile yanıt verir: kitaplığın içerdikleri, doğrudan çağrılan konsol işlevleri, bellek, günlük, ekrandakiler, düğme basışları, kare hızları ve panonun kendi işlerinin kıyaslamaları. Ayarlar adresini gösterir. Ayar saklanır, bu yüzden ayarı açık olan bir derlemenin üzerine dağıtılan bir derleme de açık başlar; parolası yoktur, bu yüzden açıkken ağdaki herkes panoyu denetleyebilir.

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

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot`, xenia'ya kendine ait bir içerik klasörü verir, böylece pano, xenia'nınkine dokunmadan bilinen bir paket kümesi üzerinde denenebilir ([Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md) sayfasına bakın). Pano, xenia-edge'de henüz olmayan aşağıdaki XAM işlevlerine ihtiyaç duyar; bunlar xenia-edge'e önerilmek üzere `pr-dashboard-content` dalındadır.

| İşlev | Panonun ne için kullandığı |
|---|---|
| `XamContentAggregateCreateEnumerator` | Konsolun panosunun listelediği gibi, her oyunun her paketi |
| `XamContentGetMetaDataInternal` | Bir paket başlığının adları, açıklaması ve görseli |
| `XamContentLaunchImageInternalEx` | Bir paketi başlatma |

xenia'nın sabit diskinde yalnızca `Content` klasörü vardır, bu yüzden `bin\Debug\xbox` içinden çalıştırılan bir derleme kitaplığını, görsellerini veya günlüklerini kaydedemez. Kaydetmesi için onu içerik klasörünün altına yükleyin: `-Install` derlemeyi `<ContentRoot>\Silverdash360` içine kopyalar ve oradan çalıştırır; pano orada kendini `/Hdd1/Content/Silverdash360` olarak bulur ve verilerini yanındaki `Data` içinde tutar. `-Fresh`, yeni bir kurulum gibi, önce o `Data` klasörünü siler.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Belgeler için ekran görüntüleri { #screenshots-for-the-docs }

`tools/docs_screenshots.py`, belgelerin ekran görüntülerini çalışan bir panodan alır; `tools/Screenshots.ps1` bunu xenia'da, her seferinde bir dil, o dile ve o dili konuşan bir ülkeye ayarlı bir konsol gibi, test kitaplığının oyunlarıyla yapar:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

İngilizce olanlar `docs/images/<name>.webp`, diğerleri ise `<name>.<language>.webp` olur; belgelerin o dildeki sayfaları bunları gösterir ([Belgeleri çevirme](translating.md#translating-the-docs)).

### Test kitaplığı { #the-test-library }

Arayüzü, xenia'da olduğu gibi az şeyin yüklü olduğu bir yerde her boyutta bir kitaplıkla denemek için Debug derlemelerinde bir test kitaplığı vardır: gerçek oyunlar için uydurulmuş paketler, konsolun kendi paketleriyle birlikte listelenir. Raflar, filtreler, arama, depolama ve oyun sayfaları bunlara gerçek paketler gibi davranır, kapak görselleri ve ayrıntıları da her oyununki gibi oyun kimliğine göre x360db ve xdb'den gelir. Hiçbiri bir sürücüde değildir, bu yüzden birini başlatmak yalnızca test kitaplığında olduğunu söyler ve kitaplık önbelleğinde tutulmazlar.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (ya da konsolda da hata ayıklama sunucusunun `library.test` komutu) her türden kaç oyun olacağını alır: Xbox 360 oyunları, Arcade, Indie ve XNA, Orijinal Xbox oyunları ve uygulamalar; burada her biri en fazla 50, ya da hepsi için `all`, yaklaşık 7.000, veya `off`. `library.test` kitaplığı hemen yeniden okur. xenia'da her türden 300 kadarla sınırlı kalın: daha fazlasıyla xenia, kitaplık okunurken "Overflowed stackpoints" ile durur; bir konsolda bu olmaz (kendi paketlerinin yanında her türden 1.000, yaklaşık 3.800 oyun gösterir). İlk 12 oyunun her birinde, oyun sayfasının içeriği için bir eklenti, bir oyun güncelleştirmesi ve bir kayıt vardır. Bunlar kendilerine ait bir depolama cihazındadır: rafların seçeneklerindeki **Test kitaplığı**.

Oyunlar, `tools/test_library.py` betiğinin oluşturduğu `tests/library/TestLibrary.tsv` dosyasındadır: x360db'nin `games.json` dosyasından Xbox 360 oyunları, xdb'den Orijinal Xbox oyunları ve ayıklanmış bir uygulama dökümünden uygulamalar (`--apps <folder>`, her uygulamanın `default.xex` içeren klasörü, xextool ile okunur). Oyunları güncellemek için yeniden çalıştırın.

Başlangıçta bir profille oturum açmak için `-ExtraArgs` içinde `--logged_profile_slot_0_xuid=<offline XUID>` verin; xenia kendisine verilen bayrakları yapılandırmasında tutar, bu yüzden yeniden kimse oturum açmamış başlamak için oradaki o satırı temizleyin. Pano çalışırken oturum açmak ve kapatmak xenia'nın Profile menüsünden yapılır.

Pano yaptıklarını xenia'nın günlüğüne `(DbgPrint) [Silverdash] ...` olarak yazar. FTP sunucusu için `--systemlink_transport=off` ile çalıştırın (örneğin `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): yoksa xenia'nın System Link öykünmesi panonun soketlerini taşır ve PC'de hiçbir şey dinlemez. xenia 21 numaralı bağlantı noktasını 10021'e taşır ve sabit diskte orada yalnızca `Content` klasörü vardır.

## Nasıl çalışır { #how-it-works }

Her şey C#'tır. Konsolun kendi işlevleri sıra numarasıyla `DllImport` kullanılarak çağrılır; yapılar sabitlenmiş big-endian arabellekler olarak geçirilir: `NativeBuffer` ve `BigEndian`, Silverlight360'ın ortak kitaplığı Silverlight360.Common'dan ([belgeleri](https://digiex.github.io/Silverlight360/common-library/)); SDK'nın derlemesi buna başvurur ve onu kendi yerel görüntüsüyle birlikte `Silverdash360.dll` dosyasının yanına paketler.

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

Kitaplık, konsolun panosunun okuduğu gibi okunur:

1. **İçerik**: her oyun için, ortak içerik ve oturum açan profil için `XamContentAggregateCreateEnumerator`; 0x200 baytlık `XCONTENT_DATA_INTERNAL` kayıtları döndürür: ilk başlatmada veya tam yenilemede her türden, aksi halde oyun ve uygulama başlatan türlerden (aşağıya bakın).
2. **Meta veriler**: adlar, açıklama, yayıncı, sürüm, boyut ve küçük resimler için paket başına `XamContentGetMetaDataInternal`.
3. **Profil**: `XamUserGetSigninInfo`, oyuncu kartı için `XamUserReadProfileSettings`, `XamUserCreateTitlesPlayedEnumerator` ve `XamUserCreateAchievementEnumerator`, oyun kutucukları ve oyuncu resimleri için `XamReadTile`.
4. **Başlatma**: kısmen indirilmiş veya bozuk olmadığı denetlendikten sonra paketin kaydıyla `XamContentLaunchImageInternalEx`. Bir Apps veya Games klasöründeki yürütülebilir dosya, klasörü D: sürücüsü olarak, `XamLoaderLaunchTitleEx` ve 0 bayraklarıyla başlar.
5. **FTP**: konsolun Winsock'u (`Socket`: `Services/NetSockets.cs`) kendi iş parçacıklarında ve çekirdeğin sürücülerin aygıt yolları üzerindeki dosya çağrıları.

`LibraryCache`, kayıtları ve başlık meta verilerini panonun yüklü olduğu klasörün `Data` klasöründe tutar: konsolun paketleri ile Apps ve Games yürütülebilir dosyaları, kim oturum açmış olursa olsun aynı, `library.bin` içinde; her profilin kendi paketleri (kayıtları ve temaları) `Profiles\<offline XUID>.bin` içinde. Bir paket, kaydının XUID'si ne derse desin, profilin listelemesi onu bulduğunda profilindir. Başlatmada önce kaydedilmiş kitaplık, konsolun paketleri oturum açan profilinkilerle birlikte gösterilir. Ardından yalnızca oyun ve uygulama başlatan türler, disk kurulumları ve temalarla birlikte yeniden listelenir: bir konsolda listelenen her tür, ne kadar az paketi olursa olsun 2 saniyeden fazla, artı paket başına yaklaşık 16 ms sürer, ve bunlar binlerce paketin birkaç yüzüdür. Konsolun listelemeleri örtüştüğü için dokuz tür aynı anda, her biri bir iş parçacığında listelenir: art arda 25 s, aynı anda 13 s (hata ayıklama sunucusunun `library.types` komutu ikisini de ölçer). Eklentiler, kayıtlar, avatar öğeleri, videolar ve geri kalanlar kaydedildiği gibi kalır; bir oyunun sayfası o oyunun paketlerini yeniden listeler (Air Band gibi bir uygulama içeren bir eklenti, içinde bulunanı korur) ve ayarlardaki **Kitaplığı yenile** her şeyi listeler. Yalnızca dosyaların bilmediği paketlerin başlıkları okunur. Kimse oturum açmamışken yalnızca konsolunkiler gösterilir. Rehber'den bir profilin oturum açması veya kapatması yalnızca profilin kısmını değiştirir: yeni profilin dosyası ve listelemesi okunur, onun ve eski profilin dokunduğu oyunlar yeniden oluşturulur (ya da yalnızca oynama istatistikleri ve kayıtları değiştiğinde kopyalanır) ve konsolun paketleri olduğu gibi kalır. Yenileme sırasında oturum açmak, profil gösterilene kadar yenilemeyi duraklatır. Hata ayıklama sunucusunun `library.profile` komutu bunu adım adım ölçer ve tam bir oluşturmayla karşılaştırır. Kitaplığın, görsellerin ve Marketplace'in okunması kullanıcı hareket ederken duraklar (`UiIdle`) ve bir kayıt, eskisi değiştirilmeden önce yeni bir dosyaya yazılır, böylece işlemin ortasında bir oyun başlatmak onu kaybettirmez.

**Temalar**: kullanılan tema profil başına `Data\CurrentTheme\<offline XUID>` içinde tutulur: duvar kağıtları ve birincisinden çıkarılan renkler, temayı adlandıran `theme.txt` ile (`package:<title>/<file>` veya `builtin:<n>`). Bir başlatma yalnızca profilin tema seçimini okur; saklanan temayı adlandırdığında duvar kağıtları ve renkler oradan gelir, paket bağlanmadan veya bir duvar kağıdından yeniden örnek alınmadan. Tema dosyaları değişmez, bu yüzden karşılaştırılan yalnızca addır. Yerleşik temaların listesi DashPack'ten (konsolda `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) yalnızca tema seçici onu istediğinde okunur. Xbox Panosu'nda yapılan bir resim teması, duvar kağıdını JPEG yerine ham pikseller olarak tutar: ` RGB`, big-endian sözcükler olarak genişlik ve yükseklik, ardından her seferinde bir satır kırmızı, yeşil ve mavi baytlar; `WallpaperImage` bunları arka planda bir `WriteableBitmap`'in piksellerine dönüştürür. Seçilen tema da her profilin ve kimsenin oturum açmadığı durumun kendisinedir, `Data\ThemeChoice\<offline XUID or Nobody>.txt` içinde; seçimi olmayan Xbox Panosu'nun temasını izler, bu da kimse oturum açmamışken Silverdash'in kendi görünümüdür. Düzenleyiciden gelen temalar profil başına `Data\CustomTheme` içinde, herkes için kaydedilenler de `Data\SavedThemes` içinde tutulur.

**Medya**: platformun oynatıcısı yalnızca bir URI'den oynatır, bu yüzden pano bir sürücüdeki dosyayı ona konsolun kendisinde HTTP üzerinden sunar (4602 numaralı bağlantı noktası, her URL'de her başlatmada uydurulan bir anahtarla). Oynatıcı başka bir makineden oynatmadığı için bir medya sunucusunun dosyaları da aynı sunucudan geçer. Medya sunucuları bir SSDP aramasıyla bulunur ve ContentDirectory'leri üzerinden gezilir; `tests/dlna_server.py` bunu denemek için küçük bir sunucudur.

**Görseller** (`Services/MarketplaceArt.cs`): kapak görseli, arka plan, afiş ve kutucuk, Marketplace'ten zaten tutulmayanlar için (ondan tutulan görsel kalır), önce [x360db](https://github.com/xenia-manager/x360db)'nin GitHub Pages üzerindeki kendi kopyalarından gelir (`titles/<title ID>/artwork/`; bir Orijinal Xbox oyununun görselleri, Marketplace'teki gibi, Xbox Originals sürümünün altında) ve `Data\Art\<title ID>\x360db-<file>` olarak tutulur. x360db'de olmayan bir Orijinal Xbox oyununun kapak görseli, oyunun kendi kimliği altında, [xdb](https://github.com/xemu-project/xdb)'den, kapağının 256 x 365 küçük resminden gelir (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, yani 4D530002 `MS/002`'dir) ve `xdb-boxartlg.jpg` olarak tutulur; bunlar olmadan ve ekran görüntüleri için ise Xbox Marketplace'ten (`download.xbox.com` ve katalog, HTTP üzerinden) gelir. Bir oyunun ayrıntıları (adı, açıklaması, türü, geliştiricisi, yayıncısı ve çıkış tarihi) da x360db'nin `info.json` dosyasından gelir ve `x360db-info.json` olarak tutulur; katalogdan yalnızca x360db'de olmayan bir oyun için gelir. GitHub yalnızca HTTPS sunar. Platformun `HttpWebRequest` sınıfı HTTPS yapar, ama yalnızca konsolun eski sertifika yetkilileriyle (bugün `api.github.com` ve GitHub Pages'e ulaşır, `github.com` veya `example.com`'a ulaşmaz) ve arayüz iş parçacığında; bu yüzden [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) üzerinden geçer: TLS 1.2 ve 1.3 ile Mbed TLS üzerinde libcurl, `default.xex` yanında `https360.dll` olarak, Mozilla'nın kök sertifikaları olan `cacert.pem` ile birlikte; projenin başvurduğu `Silverlight360.Https.dll` içindeki `HttpsClient` üzerinden çağrılır. Uygulama onu kitaplığın 96 MB'ı yerine 16 MB'lık bir yığınla başlatır (`App.xaml.cs`). `tools\Configure.ps1` bunları GitHub sürümünden, SHA-256 değerine göre denetlenmiş olarak `lib/Silverlight360.Https` içine indirir (git bunu yok sayar); daha yeni bir sürüm, oradaki `$httpsVersion` ve `$httpsSha256` değerlerinin değiştirilmesidir. 0x8D000000 adresine yüklenir; bu, konsolda bir Silverlight uygulamasının işleminde boş olan bir taban adresidir. Bir kaynağın sahip olmadığı bir dosya bir `.missing` işareti bırakır ve 7 gün sonra yeniden sorulur; ulaşılamayan bir kaynak, diğerini bekletmeden 2 dakika boyunca bırakılır. Hata ayıklama sunucusunun `net.https <url>` komutu Silverlight360.Https üzerinden bir istek yapar. `net.dropin`, pano yeniden başlayana kadar `https://` için Silverlight360.Https'in yerine geçen bileşenini (`HttpsRequestCreator`) kaydeder, böylece `net.fetch` (bir `HttpWebRequest`) ve `net.webclient` (bir `WebClient` GET'i ya da gövdeyle bir POST) onun üzerinden geçer; panonun kendisi onu kaydetmez.

**Sistem ayarları** (`Services/ConsoleSettings.cs`): Xbox Panosu'nun Konsol Ayarları (pano 2.0.17559) onun yaptığı gibi okunur ve yazılır: `ExGetXConfigSetting`/`ExSetXConfigSetting` üzerinden XConfig ayarları (kullanıcı kategorisi 3, Xbox kategorisi 7), video sürücüsünün seçenekleri (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` ve uzaktan kumanda için sistem denetleyicisi. Ağ Ayarları (`Services/NetworkSettings.cs`, `Native/XNet.cs`) xam'ın ağ yapılandırmasından (`XnpLoadConfigParams`/`XnpSaveConfigParams`, ardından `XnpConfig`; xam onu XConfig kategorisi 5'te şifreli tutar) ve kablosuz bağdaştırıcının seçeneklerinden (`XNetGetOpt`/`XNetSetOpt`) geçer; Ağ İstatistikleri, Xbox Panosu'nun yaptığı gibi konsolun soketleriyle ölçer: `x1ds.xboxlive.com:3074` adresine bir UDP yankısı, `networktest.xboxlive.com` adresine bir yükleme ve `speedtest.xboxlive.com` adresinden bir HTTP indirmesi. Sistem Bilgileri (`Services/SystemInfo.cs`), seri numarasını ve konsol kimliğini `XeKeysGetKey`/`XeKeysGetConsoleID` ile, çekirdeğin sürümlerini dışa aktarımlarından, destek kodlarını da E ve P dışında Xbox Panosu'nun oluşturduğu gibi okur: `XamPackageManagerGetAuthoritativeManifestVersion` bir uygulama onu çağırdığında konsolu çökertir, bu yüzden bu ikisi dışarıda bırakılır. HDMI veya DVI bir ekran için çözünürlük listesi `VdEnumerateVideoModes`'un verdiği modları ekler, ama bu yönetilen koda geri çağrı yapar ve konsolun çalışma zamanı bunu reddeder (xenia'nın ekranı hiçbir zaman oraya kadar gelmez); bunun yerine HDTV listesi gösterilir. Bir çözünürlük, ekranın bir sonraki başlatması için `VdSetDisplayModeOverride` ile kaydedilir. Listeleri, yani 83 saat dilimi, 42 yerel ayar ve dil listeleri, `ConsoleSettingsTables.cs` içindedir. Xbox Panosu bir video ayarını kendi ekranını sıfırlayarak kullanmaya başlar; Silverdash360 ise yeniden başlar, bir çözünürlük için de yeni çözünürlükteki başlatma 10 saniye içinde onaylanmazsa geri koymak üzere eskisini `Data\display-trial.txt` içinde tutar. Bir ayarlar sayfasından yeniden başlatıldığında, Ayarlar bölümü ve Sistem ayarları üzerinden o sayfaya geri döner (`Data\settings-return.txt`), böylece B aynı yoldan geri gelir. Sistem denetleyicisinin ayar komutları (Uzaktan Kumanda'nın 0x95'i) yanıt arabelleği olmadan gönderilir: `HalSendSMCMessage` çekirdek tutulurken bir yanıt bekler ve bunlar yanıt göndermez. Hata ayıklama sunucusunun `xconfig.get <category> <setting> <size>` ve `xconfig.av` komutları bunları okur.

**Güncelleştirmeler**: en son sürüm, GitHub'ın API'sinden HTTPS üzerinden Silverlight360.Https ile (bkz. **Görseller**), bir arka plan iş parçacığında gelir; zip dosyası ise sürümün indirmesinden, GitHub'ın dosya depolamasına yönlendirmesi izlenerek gelir. 0.1.4 ve öncesi, GitHub'ın API'sine konsolun kendi sertifika yetkilileriyle ulaşan platformun `HttpWebRequest` sınıfıyla getirir; Silverlight360.Https, GitHub'ın sertifikaları konsolun bilmediği bir yetkiliye geçerse güncelleştirmelerin çalışmaya devam etmesini sağlar. Zip dosyası sürümün boyutuna ve SHA-256 değerine göre denetlenir, dosyaları panonunkilerin yanına `.new` olarak yazılır, çalışan her dosya `.old` olarak yeniden adlandırılır (sistem kullanımdaki bir dosya için buna izin verir) ve yenisi onun yerine konur; bir hata eskilerini geri koyar. Bir sürümün yerel görüntüsü yalnızca `NativeImage.txt` dosyasının kaydettiği çalışma zamanının üzerine konur; o olmadan güncelleştirme yüklü bir `Silverdash360.ni.dll` dosyasını da `.old` olarak yeniden adlandırır ve pano yorumlanarak çalışır. Pano yeniden başlar ve bir sonraki başlatma `.old` dosyalarını siler. Debug derlemeleri kendiliğinden bakmaz; hata ayıklama sunucusunun `update.check`, `update.verify` ve `update.install` komutları bunu test eder.

## Genişletme { #extending-it }

- **Yeni bir hub bölümü**: `IDashboardModule` arayüzünü uygulayın (veya `DashboardModule` sınıfından türetin) ve `ModuleRegistry`'ye ekleyin ya da hub gösterilmeden önce `ModuleRegistry.Register` çağırın. Bir bölüm bir görünüm, bir başlık, bir sıra ve bir açıklama verir ve D-pad'in sol ve sağ kenarlarını `ForwardEdges` ile hub'a devreder.
- **Yeni bir temel ayar**: `BasicSettings.All` listesine, `Since` değeri en yenisinden bir fazla olan bir `BasicSetting` ekleyin. Ayarlar onu listeler, hoş geldiniz ekranı da onu getiren güncelleştirmeden sonra bir kez, onu yeni olarak işaretleyerek açılır.
- **Daha fazla uygulamayı oyunlardan ayırma**: `Library.Classifiers` listesine bir `ITitleClassifier` ekleyin. Sınıflandırıcılara sırayla sorulur ve ilk yanıt kazanır.
- **Başka bir içerik kaynağı**: örneğin bir ağ paylaşımından paket listelemek için `IContentSource` arayüzünü uygulayın ve onu `Library`'ye geçirin.
- **Oyunların yeni bir görünümü**: `TileGrid` herhangi bir `ITileTemplate` alır. `RowTemplate` bir `RowData` tanımından satırlar, `CoverTileTemplate` ise kapaklar oluşturur.
