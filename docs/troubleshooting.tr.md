# Sorun giderme { #troubleshooting }

## Başlamıyor ya da konsolun panosuna geri dönüyor { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Klasörde temel paketteki her şeyin (`default.xex`, `xcoreclr.dll`, `agcore.dll` ve diğerleri) ve bunların üzerine güncelleştirmenin dosyalarının (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`) olduğunu denetleyin. [Kurulum](install.md) sayfasına bakın.
- Kendiniz oluşturduğunuz bir çalışma zamanı Plex v0.0.0.7'den gelmelidir: [Çalışma zamanı](development.md#the-runtime) bölümüne bakın.
- Konsolun homebrew çalıştırması gerekir.

## Bir oyun veya uygulama eksik { #a-game-or-app-is-missing }

- Raflar yalnızca yüklü oyunları gösterir. Rafta BACK, **Göster**, **Her şey** geri kalanları da gösterir.
- Ayarlardaki **Kitaplığı yenile** tüm paketleri yeniden okur.
- Homebrew, `Hdd1` ve `Usb0` ile `Usb2` arasının `Apps` ve `Games` klasörlerinde, her biri içinde bir `default.xex` olan klasörler olarak aranır. `Apps` içinde bunu içermeyen bir uygulama klasörünün, klasörün adını taşıyan bir `.xex` dosyasına (`Aurora\Aurora.xex`) ya da tek bir `.xex` dosyasına ihtiyacı vardır.

## Bir eklenti, kayıt veya indirilen video eksik { #an-add-on-save-or-downloaded-video-is-missing }

Başlatma sırasında yalnızca yeni oyunlar, uygulamalar ve temalar aranır. Bir oyunun eklentileri, güncelleştirmeleri ve kayıtları sayfasını açtığınızda yeniden okunur; ayarlardaki **Kitaplığı yenile**, indirilen videolar dahil her şeyi okur.

## Kapak görseli veya tema eksik { #the-box-art-or-the-theme-is-missing }

- Kapak görseli, bir oyun ilk gösterildiğinde x360db'den, yoksa Xbox Marketplace'ten gelir, bu yüzden konsolun bir kez internete bağlanması gerekir. İkisinde de olmayan bir oyun türüne göre bir kapak alır.
- Kullanılan tema saklanır, bu yüzden başlatmada hemen görünür. İlk seferde ya da başka bir tema seçtikten sonra, paketi bulunduğunda görünür.
- Her profilin kendi teması vardır, kimsenin oturum açmadığı durumun da: [Temalar](settings.md#themes) bölümüne bakın.

## Bir video oynatılmıyor { #a-video-doesnt-play }

Konsolun oynattığı biçimler için [Medya](media.md#formats) sayfasına bakın. MKV ve AVI dosyaları listelenir ama oynatılamaz.

## Bir medya sunucusu listelenmiyor { #a-media-server-isnt-listed }

[Medya sunucuları](media.md#media-servers) bölümüne bakın.

## Baştan başlamak { #starting-afresh }

Silverdash360 ayarlarını, okuduğu kitaplığı, kapak görsellerini ve günlüklerini `default.xex` dosyasının yanındaki `Data` klasöründe tutar. Onsuz başlamak için klasörü ya da içindeki bir dosyayı silin:

| `Data` içinde | |
|---|---|
| `settings.txt` | Raf seçenekleriniz ve diğer ayarlar |
| `library.bin` | Okuduğu konsol oyunları, uygulamaları ve diğer paketleri; her profil için aynıdır, böylece hızlı başlar |
| `Profiles` | Her profilin kendi paketleri, örneğin kayıtları ve temaları; profil başına bir dosya |
| `ThemeChoice` | Her profilin seçtiği tema ve kimse oturum açmamışken kullanılan |
| `CurrentTheme` | Her profil için kullanılan tema, böylece hemen görünür |
| `CustomTheme` | Tema düzenleyicide yapılan temalar, her profilinki ve kimsenin oturum açmadığı durumunki |
| `SavedThemes` | **Farklı kaydet...** ile herkes için kaydedilen temalar |
| `Art` | İndirdiği kapak görselleri ve mağaza ayrıntıları |
| `Logs` | Ne yaptığı: bu çalıştırma için `silverdash.log`, bir öncekisi için `silverdash.log.last` |

Buradakiler işe yaramazsa sorunu GitHub'da [bildirin](issues.md#reporting-a-problem); sorunun yaşandığı çalıştırmadan kalan `Logs\silverdash.log.last` yardımcı olur.
