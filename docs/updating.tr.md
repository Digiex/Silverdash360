# Güncelleştirme { #updating }

Silverdash360, başladıktan birkaç saniye sonra, kumandayı bir süre kullanmadığınızda GitHub'da yeni bir sürüm arar. Konsolun internete bağlı olması gerekir; Xbox LIVE gerekmez.

Yeni bir sürüm olduğunda, içindeki yenilikleri gösterir ve sorar:

| Seçenek | |
|---|---|
| **Şimdi güncelleştir** | Yeni sürümü indirir, yükler ve başlatır. |
| **Daha sonra** (veya B) | Silverdash360 bir sonraki başlatıldığında yeniden sorar. |
| **Bu sürümü atla** | Bu sürüm için bir daha sormaz. Daha yeni bir sürüm her zamanki gibi sunulur. |

Ayarlardaki **Güncelleştirmeleri denetle** istediğiniz zaman bakar ve atladığınız bir sürümü de sunar.

## Güncelleştirme nasıl yüklenir { #how-an-update-installs }

Silverdash360, sürümün `Silverdash360-Xbox360-<version>.zip` dosyasını indirir ve hiçbir şeyi değiştirmeden önce onu GitHub'daki sürümle karşılaştırır: boyutu ve SHA-256 değeri eşleşmelidir. Ardından her yeni dosyayı yerine geçeceği dosyanın yanına koyar, ikisini değiştirir ve yeniden başlar. Zip, üzerinde çalıştığı çalışma zamanı ve derlenmiş kodu dahil Silverdash360'ın tamamıdır, bu yüzden her parça birlikte değiştirilir. Bir adım başarısız olursa eski dosyalar geri konur ve her şey olduğu gibi devam eder. `Data` klasöründeki ayarlarınız ve kitaplığınız olduğu gibi kalır.

Değiştirdiği dosyalar ve yeni sürümün artık kullanmadığı kitaplıklar, `default.xex` dosyasının yanındaki bir `bak` klasörüne gider. Bu klasör, bir sonraki güncelleştirmeye kadar önceki sürümünüzü tutar, böylece [ona geri dönebilirsiniz](troubleshooting.md#going-back-to-the-version-before). Klasörü silebilirsiniz.

## 0.5.0 veya daha eskisinden { #from-050-or-older }

0.5.0'a kadar olan sürümler Silverlight üzerinde çalışır. Güncelleştiricileri yeni sürümü doğrudan yükleyemez, bu yüzden geçiş, ikisi de kendiliğinden olan iki adımda yapılır:

1. Eski sürüm güncelleştirmeyi her zamanki gibi sunar. **Şimdi güncelleştir**, sürümün `AutoUpdate.zip` dosyasını, yani tek işi geçişi yapmak olan son bir Silverlight sürümünü (0.5.2) yükler ve başlatır.
2. Ana ekran göründükten birkaç saniye sonra 0.5.2, `Silverdash360-Xbox360-<version>.zip` dosyasını indirir, sormadan yükler ve yeni sürümü başlatır. Bu bir iki dakika, USB sürücüden daha uzun sürer.

Zaten 0.5.1 kullanıyorsanız, bu sürüm yenisini indiremez: bunun yerine [elle güncelleştirin](#updating-by-hand). Ayarlarınız kalır.

Yeni sürüm başlayana kadar konsola dokunmayın. Ağın kesilmesi gibi bir sorun çıkarsa 0.5.2 bunu bildirir ve çalışmaya devam eder. Bir sonraki başlatılışında güncelleştirme ekranını gösterir ve oradaki **Şimdi güncelleştir** yeniden dener. Silverdash360 geçiş sırasında yeniden başlamak yerine kapanırsa onu kendiniz başlatın: kaldığı yerden devam eder.

Bir sürüm sonrakini başlatırken ekran iki dakikadan uzun süre siyah veya donmuş kalırsa konsolu kapatıp yeniden açın; geçiş kendiliğinden devam eder. Bu, Silverdash360'ı DashLaunch ile başlatan ve bir stealth eklentisi (Proto) yükleyen konsollarda görülmüştür.

Ayarlarınız, kitaplığınız ve temalarınız korunur. Eski sürüm, çalışma zamanı dahil, `bak` klasöründedir. Hoş geldiniz ekranı, yeni olan ayarlarla bir kez daha gösterilir.

## Elle güncelleştirme { #updating-by-hand }

Konsol internete bağlı değilse, güncelleştirmeyi bir PC'de yapın ve dosyaları konsola kopyalayın:

1. GitHub'daki [en son sürümden](https://github.com/Digiex/Silverdash360/releases/latest) `Silverdash360-Xbox360-<version>.zip` dosyasını indirin.
2. Ayıklayın ve dosyalarını konsoldaki `Silverdash360` klasörünün üzerine kopyalayıp oradaki dosyaları değiştirin.

Klasörün `Data` klasöründeki ayarlarınız ve kitaplığınız olduğu gibi kalır. Bu, Silverlight sürümleri dahil, daha eski her sürümden çalışır.

Eski temel paketin `install_updates.cmd` ve `install_updates.command` betikleri de hâlâ çalışır: sürümün, aynı dosyaları içeren `Silverdash360-<version>.zip` dosyasını alırlar.

## Hangi sürüme sahipsiniz { #which-version-you-have }

Ayarlardaki **Sürüm** bunu gösterir, örneğin `1.0.0, derleme 120 (commit 7e1b3a3)`.
