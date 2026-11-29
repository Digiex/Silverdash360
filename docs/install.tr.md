# Kurulum

Silverdash360 iki parçadan oluşur: çalışması için gereken her şeyi içeren, [Digiex'teki Silverdash360 konusundan](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) alınan bir temel paket ve bunun üzerine kopyalanan, [GitHub](https://github.com/Digiex/Silverdash360/releases/latest)'dan alınan en son güncelleştirmenin dosyaları.

## Gerekenler

- **Homebrew çalıştıran bir Xbox 360** (RGH veya JTAG). Silverdash360 perakende konsol için imzalanmamıştır, bu yüzden perakende bir konsolda başlamaz.
- **Konsola dosya kopyalamanın bir yolu**, örneğin bir FTP istemcisi veya bir USB sürücü.

## 1. Temel paketi indirin

`Silverdash360-0.1.2-console.zip` gibi temel paketi [Digiex'teki Silverdash360 konusunun](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) ilk mesajından indirin ve ayıklayın. İçinde, Silverdash360'ın ihtiyaç duyduğu her şeyi içeren bir `Silverdash360` klasörü vardır.

## 2. En son güncelleştirmeyi ekleyin

Temel paket her sürümde güncellenmez, bu yüzden en yeni sürümün dosyalarını ona ekleyin. `Silverdash360` klasörünün yanında bunu yapan iki betik vardır; GitHub'dan en son sürümü indirir, denetler ve dosyalarını klasöre koyarlar:

- **Windows 10 veya üstü**: `install_updates.cmd` dosyasına çift tıklayın.
- **macOS 12 veya üstü**: `install_updates.command` dosyasına çift tıklayın. macOS kötü amaçlı yazılım denetimi yapamadığını söylerse, dosyaya sağ tıklayın, **Aç**'ı seçin, sonra yine **Aç**'ı seçin; ya da Terminal'de `bash install_updates.command` komutunu çalıştırın.

Paketin çalışma zamanı, yerel görüntülerin oluşturulduğu çalışma zamanı değilse, betikler konsolun kendi güncelleştirmesi gibi yerel görüntüleri dışarıda bırakır. Daha yeni bir sürüm çıktığında, klasörü konsola kopyalamadan önce birini yeniden çalıştırın.

Ya da elle:

1. GitHub'daki [en son sürümün](https://github.com/Digiex/Silverdash360/releases/latest) zip dosyasını, örneğin `Silverdash360-0.1.2.zip`, indirin.
2. İçindeki her şeyi temel paketin `Silverdash360` klasörüne ayıklayın ve oradaki dosyaları değiştirin. `LICENSE.md`, `INSTALL.txt` ve `NativeImage.txt` dışarıda bırakılabilir.

En son sürüm temel paketle aynı sürümdeyse eklenecek bir şey yoktur.

## 3. Konsola kopyalayın

`Silverdash360` klasörünü FTP üzerinden veya bir USB sürücüden konsolun sabit diskine, örneğin `Hdd1:\Apps\Silverdash360` konumuna kopyalayın.

## 4. Başlatın

O klasördeki `default.xex` dosyasını dosya yöneticinizle veya başlatıcınızla başlatın. İlk başlatmada, FTP sunucusunu Silverdash360 ile başlatmak gibi birkaç temel ayarla sizi bir hoş geldiniz ekranı karşılar ([Hoş geldiniz ekranı](settings.md#welcome-screen) sayfasına bakın) ve konsoldaki her paket okunur; büyük bir koleksiyonda bu bir iki dakika sürer. Oyunlar ve uygulamalar okundukça görünür, sonraki başlatmalar hızlıdır.

Silverdash360 ayarlarını, okuduğu kitaplığı ve indirdiği kapak görsellerini `default.xex` dosyasının yanındaki bir `Data` klasöründe tutar. `Data` silinirse her şeye baştan başlar.

## Sonraki adımlar

- Yeni sürümler siz onayladığınızda kendiliğinden yüklenir: [Güncelleştirme](updating.md) sayfasına bakın.
- Yolunuzu bulmak için [Gezinme](getting-around.md) sayfasına bakın.
- Silverdash360'ı kendiniz derlemek veya temel paketi üzerinde çalıştığı uygulamadan oluşturmak için [Geliştirme](development.md) sayfasına bakın.
