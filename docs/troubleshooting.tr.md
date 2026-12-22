# Sorun giderme { #troubleshooting }

## Başlamıyor ya da konsolun panosuna geri dönüyor { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Klasörde `Silverdash360-Xbox360-<version>.zip` içindeki her dosyanın olduğunu denetleyin: örneğin `default.xex`, `Silverdash360.dll`, `.ni.dll` ile biten dosyalar ve `Fonts` ile `ssl` klasörleri. Zip'in tüm içeriğini klasörün üzerine yeniden kopyalamak, kaybolan bir dosyayı geri getirir. [Kurulum](install.md) sayfasına bakın.
- Konsolun homebrew çalıştırması gerekir.
- Bir eklenti (plugin) eklemeden veya pano stilini değiştirmeden önce başlıyorduysa sonraki bölüme bakın. Yalnızca hiçbir şey göstermiyorsa [Görüntü yok](#no-picture-after-changing-the-display-mode) bölümüne bakın.
- `default.xex` dosyasının yanındaki `default.log` ne kadar ilerlediğini gösterir: [Günlükler](#logs) bölümüne bakın.

## Bir eklentiden veya pano stilinden sonra başlamaz oldu { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

FTP üzerinden veya bir PC'de, `default.xex` dosyasının yanına şu adlardan birini taşıyan boş bir dosya koyun ve yeniden başlatın:

| Dosya | |
|---|---|
| `plugins-off` | Hiçbir eklenti olmadan başlar |
| `shell-hub` | **Pano stili** ne derse desin, Silverdash360'ın kendi ana ekranıyla başlar |

Ardından ayarlarda eklentiyi kapatın veya başka bir stil seçin ya da mağazada eklentiyi kaldırın ve dosyayı silin. Silinene kadar her başlatma onlarsız olur.

Adların uzantısı yoktur: Windows yeni bir dosyaya `.txt` ekleyebilir, bu yüzden uzantıyı görmek için Dosya Gezgini'nde **Dosya adı uzantıları** seçeneğini açın.

## Bir eklenti ekledikten sonra iki kez başlıyor { #it-starts-twice-after-adding-a-plugin }

Yeni ve güncelleştirilmiş eklentiler ile pano stilleri, ilk kullanıldıklarında konsol için derlenir. Silverdash360 hangileri olduğunu söyler, hepsini derler ve kendiliğinden yeniden başlar. O zamana kadar konsolu açık bırakın. Bu, bir eklentinin her sürümü için bir kez, Silverdash360'ın kendisi güncelleştirildikten sonra da hepsi için bir kez olur.

Her biri en fazla iki kez denenir. Derlenemeyen bir eklenti yine de çalışır, ama daha yavaş.

## Görüntü modunu değiştirdikten sonra görüntü yok { #no-picture-after-changing-the-display-mode }

Yeni bir çözünürlük, gördüğünüzü söylemezseniz 10 saniye sonra eskisine döner, bu yüzden önce bekleyin.

Koruduğunuz bir mod, konsol başka bir TV'ye taşındıktan sonra bile Silverdash360'ın her başlatılışında kullanılır. O TV bu modu gösteremiyorsa görüntü Silverdash360 başladığında gider, diğer uygulamalarda geri gelir. Konsolun kendi ayarına dönmek için `Data` klasöründeki `display-mode.txt` dosyasını silin. [Hata ayıklama sunucusu](settings.md#debug-server) açıkken `display.clear` aynısını bir PC'den yapar.

## Bir oyun veya uygulama eksik { #a-game-or-app-is-missing }

- Raflar yalnızca yüklü oyunları gösterir. Rafta BACK, **Göster**, **Her şey** geri kalanları da gösterir.
- Ayarlardaki **Kitaplığı yenile** tüm paketleri yeniden okur.
- Homebrew, `Hdd1` ve `Usb0` ile `Usb2` arasının `Apps` ve `Games` klasörlerinde, her biri içinde bir `default.xex` olan klasörler olarak aranır. `Apps` içinde bunu içermeyen bir uygulama klasörünün, klasörün adını taşıyan bir `.xex` dosyasına (`Aurora\Aurora.xex`) ya da tek bir `.xex` dosyasına ihtiyacı vardır.

## Bir eklenti, kayıt veya indirilen video eksik { #an-add-on-save-or-downloaded-video-is-missing }

Başlatma sırasında yalnızca yeni oyunlar, uygulamalar ve temalar aranır. Bir oyunun eklentileri, güncelleştirmeleri ve kayıtları sayfasını açtığınızda yeniden okunur; ayarlardaki **Kitaplığı yenile**, indirilen videolar dahil her şeyi okur.

## Görseller, mağaza veya güncelleştirmeler yüklenmiyor { #art-the-store-or-updates-dont-load }

- Konsolun tarihini ve saatini denetleyin. Saat yıllarca yanlışsa güvenli bağlantılar reddedilir; bu, bir konsol elektriksiz kaldığında olur. Ayarlardaki, varsayılan olarak açık olan **Saati Internet'ten ayarla**, saat Silverdash360 sürümünüzden eskiyse onu ayarlar; bundan ileri olan yanlış bir saat fark edilmez, bu yüzden onu konsolun ayarlarından ayarlayın.
- Konsolun internete bağlı olması gerekir. Xbox LIVE gerekmez ve Xbox LIVE engelli kalabilir.

## Kapak görseli veya tema eksik { #the-box-art-or-the-theme-is-missing }

- Kapak görseli, bir oyun ilk gösterildiğinde x360db'den, yoksa Xbox Marketplace'ten gelir, bu yüzden konsolun bir kez internete bağlanması gerekir. İkisinde de olmayan bir oyun türüne göre bir kapak alır.
- Kullanılan tema saklanır, bu yüzden başlatmada hemen görünür. İlk seferde ya da başka bir tema seçtikten sonra, paketi bulunduğunda görünür.
- Her profilin kendi teması vardır, kimsenin oturum açmadığı durumun da: [Temalar](settings.md#themes) bölümüne bakın.

## Bir video oynatılmıyor { #a-video-doesnt-play }

- **Bu video kopya korumalı**: Xbox LIVE'dan satın alınan bazı videolar şifrelidir ve bunları yalnızca konsolun kendi panosu oynatabilir.
- Biçimler için [Medya](media.md#formats) sayfasına bakın. Soluk listelenen bir dosya, RealMedia gibi Silverdash360'ın oynatamadığı bir biçimdedir.
- Konsol videoyu grafik yongasının yardımı olmadan çözer, bu yüzden bit hızı yüksek 1080p dosyalar takılabilir. Dosyanın 720p sürümü daha akıcı oynar.

## Bir medya sunucusu listelenmiyor { #a-media-server-isnt-listed }

[Medya sunucuları](media.md#media-servers) bölümüne bakın.

## Baştan başlamak { #starting-afresh }

Silverdash360 ayarlarını, okuduğu kitaplığı, kapak görsellerini ve günlüklerini `default.xex` dosyasının yanındaki `Data` klasöründe tutar. Onsuz başlamak için klasörü ya da içindeki bir dosyayı silin:

| `Data` içinde | |
|---|---|
| `settings.txt` | Raf seçenekleriniz ve diğer ayarlar |
| `library.bin` | Okuduğu konsol oyunları, uygulamaları ve diğer paketleri; her profil için aynıdır, böylece hızlı başlar |
| `Profiles` | Her profilin kendi paketleri, örneğin kayıtları ve temaları; profil başına bir dosya |
| `recent.txt` | Silverdash360'tan son zamanlarda oynadıklarınız |
| `Plugins` | Her eklentinin (plugin) sakladıkları; eklenti başına bir klasör |
| `store-index.json` | Mağazanın en son indirilen uygulama listesi |
| `display-mode.txt` | Koruduğunuz, konsolun kendi ayarlarının tutamadığı bir görüntü modu |
| `ThemeChoice` | Her profilin seçtiği tema ve kimse oturum açmamışken kullanılan |
| `CurrentTheme` | Her profil için kullanılan tema, böylece hemen görünür |
| `CustomTheme` | Tema düzenleyicide yapılan temalar, her profilinki ve kimsenin oturum açmadığı durumunki |
| `SavedThemes` | **Farklı kaydet...** ile herkes için kaydedilen temalar |
| `Art` | İndirdiği kapak görselleri ve mağaza ayrıntıları |
| `Screenshots` | Hata ayıklama sunucusu üzerinden alınan ekran görüntüleri |
| `Logs` | Ne yaptığı: [Günlükler](#logs) bölümüne bakın |

## Günlükler { #logs }

- `Data\Logs\silverdash.log` Silverdash360'ın bu çalıştırmada, `silverdash.log.last` ise bir önceki çalıştırmada yaptıklarıdır. Çalışırken yazılırlar, bu yüzden bir çökme onları o ana kadar eksiksiz bırakır.
- `default.xex` dosyasının yanındaki `default.log`, aynı satırları ve Silverdash360'ın kendisi çalışmaya başlamadan öncesinden itibaren çalışma zamanının kendi satırlarını içerir. Başlamadığında bakılacak dosya budur. Bir önceki çalıştırmanınki `default.log.last` dosyasıdır.
- Silverdash360 bir hata yüzünden kendiliğinden sonlandığında konsol, neyin yanlış gittiğini, çıkış kodunu ve hangi günlüğe bakılacağını içeren bir ileti gösterir: hemen ya da Silverdash360 bir sonraki başlatıldığında. Bunun bir fotoğrafı sorun bildiriminde yardımcı olur. Bazı çökmeler ileti bırakmaz, yalnızca günlük kalır.

## Klasörde neler var { #whats-in-the-folder }

Klasörde Silverdash360 ve üzerinde çalıştığı her şey bulunur. Zip'teki dosyaların yanında şunlar da olabilir:

| Klasörde | | Silmek güvenli mi |
|---|---|---|
| `Data` | Ayarlarınız, kitaplığınız ve görseller: [Baştan başlamak](#starting-afresh) bölümüne bakın | Evet, ama baştan başlar |
| `bak` | Son güncelleştirmeden önceki sürüm: [Geri dönmek](#going-back-to-the-version-before) bölümüne bakın | Evet |
| `last-exit.txt` | Son çalıştırmanın neden kendiliğinden sonlandığı; onu silen bir sonraki başlatmadaki ileti için | Evet |
| `default.log.last` | Bir önceki çalıştırmanın `default.log` dosyası | Evet |
| `_release` | Ayıklanmakta olan bir güncelleştirme | Evet, süren bir güncelleştirme yokken. Her başlatma onu siler |
| `_update` | Geliştirici araçlarının gönderdiği bir derleme | Evet |
| `aot` | Bu konsol için derlenen eklentiler | Evet. Bir sonraki kullanımda yeniden derlenirler |
| `Plugins`, `Shells` | Eklentiler ve pano stilleri | Yalnızca onları kaldırmak için. Mağaza, kendi yükledikleri için bunu yapar |

Geri kalanını tutun: `.ni.dll` olanlar dahil `.dll` dosyaları, `Assets`, `Fonts`, `ssl` (güvenli bağlantıların denetlendiği sertifikalar) ve bir güncelleştirmenin dayandığı listeler olan `files.txt` ile `ni.txt`.

## Önceki sürüme geri dönmek { #going-back-to-the-version-before }

Bir güncelleştirme, yerini aldığı sürümü `default.xex` dosyasının yanındaki `bak` klasörüne koyar. Ona geri dönmek için, Silverdash360 çalışmıyorken, bir PC'den FTP üzerinden veya konsoldaki bir dosya yöneticisiyle:

1. `Silverdash360` klasöründe `default.xex` dosyasını ve yanındaki tüm `.dll` dosyalarını silin.
2. `bak` içindeki her şeyi `Silverdash360` klasörüne kopyalayın ve oradaki dosyaları değiştirin.
3. `default.xex` dosyasını başlatın.

`Data` içindeki ayarlarınız kalır. `bak`, bir sonraki güncelleştirmeye kadar yalnızca son sürümü tutar. Bir PC'den dosya kopyalayarak güncelleştirmek oraya yalnızca artık kalan kitaplıkları koyar, bu yüzden geri dönmek isteyebilecekseniz önce klasörü konsoldan başka bir yere kopyalayın.

### Silverlight sürümü olan 0.5.0'a { #going-back-to-050 }

0.5.0 veya daha eskisinden geçişten sonra `bak`, son Silverlight sürümü olan 0.5.2'yi eksiksiz tutar: yukarıdaki adımlar onu yeniden başlatır. Yeni sürümü güncelleştirme ekranında sunar; oradaki **Bu sürümü atla** yeniden sormasını engeller. Yeni sürümün kendi ilk güncelleştirmesinden sonra `bak` içinde artık bulunmaz. Ondan sonra, eski temel paketi [sürümler](https://github.com/Digiex/Silverdash360/releases) sayfasındaki `Silverdash360-0.5.0.zip` ile birlikte yeni sürümün üzerine değil, kendine ait bir klasöre kopyalayın.

## xenia'da { #in-xenia }

xenia öykünücüsü Silverdash360'ı bir göz atmak için çalıştırır, ama orada her şey çalışmaz: kimse oturum açmamıştır, mağazanın yükleme yapacağı bir sürücü yoktur, konsolun klavyesi açılmaz ve **Sistem ayarları** içindeki Ekran sayfası çalıştırmayı sonlandırabilir.

## Hâlâ çözülmediyse { #still-stuck }

Buradakiler işe yaramazsa sorunu GitHub'da [bildirin](issues.md#reporting-a-problem); sorunun yaşandığı çalıştırmadan kalan `Logs\silverdash.log.last` yardımcı olur.
