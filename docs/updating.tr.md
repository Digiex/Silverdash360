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

Bir PC'de, temel paketin `install_updates.cmd` (Windows) veya `install_updates.command` (macOS) dosyası en son sürümü paketin `Silverdash360` klasörüne koyar, siz de onu konsola kopyalarsınız: [En son güncelleştirmeyi ekleyin](install.md#2-en-son-guncellestirmeyi-ekleyin) bölümüne bakın. Tamamen elle yapmak için [en son sürümün](https://github.com/Digiex/Silverdash360/releases/latest) zip dosyasını indirin ve içindekileri konsoldaki Silverdash360 klasöründeki dosyaların üzerine kopyalayıp onları değiştirin. Çalışma zamanı dosyaları olduğu gibi kalır. Silverdash360'ı temel paket yerine kendi oluşturduğunuz bir çalışma zamanının üzerine kurduysanız ve bu, `NativeImage.txt` dosyasında yazanla aynı değilse, `Silverdash360.ni.dll` dosyasını dışarıda bırakın: Silverdash360 başka bir çalışma zamanı üzerinde bu dosyayla başlamaz.

0.1.0 sürümü güncelleştirme aramaz, bu yüzden ondan 0.1.1 veya sonrasına güncelleştirme bir kez elle yapılır.

## Hangi sürüme sahipsiniz

Ayarlardaki **Sürüm** bunu gösterir, örneğin `0.1.1, derleme 50 (commit 80c3ccc)`.
