# Güncelleştirme

Silverdash360, başladıktan birkaç saniye sonra, kumandayı bir süre kullanmadığınızda GitHub'da yeni bir sürüm arar. Konsolun internete bağlı olması gerekir; Xbox LIVE gerekmez.

Yeni bir sürüm olduğunda, içindeki yenilikleri gösterir ve sorar:

| Seçenek | |
|---|---|
| **Şimdi güncelleştir** | Yeni sürümü indirir, yükler ve başlatır. Birkaç saniye sürer. |
| **Daha sonra** (veya B) | Silverdash360 bir sonraki başlatıldığında yeniden sorar. |
| **Bu sürümü atla** | Bu sürüm için bir daha sormaz. Daha yeni bir sürüm her zamanki gibi sunulur. |

Ayarlardaki **Güncelleştirmeleri denetle** istediğiniz zaman bakar ve atladığınız bir sürümü de sunar.

## Güncelleştirme nasıl yüklenir

Hiçbir şey değiştirilmeden önce güncelleştirme GitHub'daki sürümle karşılaştırılır: boyutu ve SHA-256 değeri eşleşmelidir. Ardından Silverdash360 her yeni dosyayı yerine geçeceği dosyanın yanına koyar, ikisini değiştirir ve yeniden başlar. Sürümün yerel görüntüsü `Silverdash360.ni.dll` (Silverdash360'ın [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) ile derlenmiş kodu; çok daha hızlı çalışır), yalnızca konsolda derlendiği çalışma zamanı, yani temel paketinki varsa yüklenir; yoksa Silverdash360 onu dışarıda bırakır ve onsuz, daha yavaş çalışır. Bir adım başarısız olursa eski dosyalar geri konur ve her şey olduğu gibi devam eder. `Data` klasöründeki ayarlarınız ve kitaplığınız olduğu gibi kalır.

## Elle güncelleştirme

Konsol internete bağlı değilse ya da bir PC'deki Silverdash360 kopyasını güncel tutmak istiyorsanız, temel paketi bir PC'de güncelleştirin ve konsola kopyalayın. Her sürümün yeni bir temel paketi yoktur, bu yüzden yeni indirilmiş bir temel paketin de güncelleştirilmesi gerekir.

Temel paketin betikleriyle otomatik olarak: `Silverdash360` klasörünün yanında `install_updates.cmd` ve `install_updates.command` vardır; GitHub'dan en son sürümü indirir, denetler ve dosyalarını klasöre koyarlar.

- **Windows 10 veya üstü**: `install_updates.cmd` dosyasına çift tıklayın.
- **macOS 12 veya üstü**: `install_updates.command` dosyasına çift tıklayın. macOS kötü amaçlı yazılım denetimi yapamadığını söylerse, dosyaya sağ tıklayın, **Aç**'ı seçin, sonra yine **Aç**'ı seçin; ya da Terminal'de `bash install_updates.command` komutunu çalıştırın.

Ya da elle:

1. GitHub'daki [en son sürümün](https://github.com/Digiex/Silverdash360/releases/latest) zip dosyasını, örneğin `Silverdash360-0.5.0.zip`, indirin.
2. İçindeki her şeyi `Silverdash360` klasörüne ayıklayın ve oradaki dosyaları değiştirin. `LICENSE.md`, `INSTALL.txt` ve `NativeImage.txt` dışarıda bırakılabilir.

Ardından `Silverdash360` klasörünü konsola, eskisinin üzerine kopyalayın ve dosyalarını değiştirin. Klasörün `Data` klasöründeki ayarlarınız ve kitaplığınız olduğu gibi kalır. Çalışma zamanı dosyaları her temel pakette aynıdır, bu yüzden bu şekilde güncelleştirilen eski bir temel paket yenisi kadar iyidir.

Silverdash360'ı temel paket yerine kendi oluşturduğunuz bir çalışma zamanının üzerine kurduysanız ve bu, `NativeImage.txt` dosyasında yazanla aynı değilse, `Silverdash360.ni.dll` dosyasını dışarıda bırakın: Silverdash360 başka bir çalışma zamanı üzerinde bu dosyayla başlamaz. Betikler onu sizin yerinize dışarıda bırakır.

0.1.0 sürümü güncelleştirme aramaz, bu yüzden ondan 0.1.1 veya sonrasına güncelleştirme bir kez elle yapılır.

## Hangi sürüme sahipsiniz

Ayarlardaki **Sürüm** bunu gösterir, örneğin `0.1.1, derleme 50 (commit 80c3ccc)`.
