# Kurulum { #installing }

Silverdash360, [GitHub](https://github.com/Digiex/Silverdash360/releases/latest)'dan tek bir indirmedir: ihtiyaç duyduğu her şeyi içeren, konsola kopyaladığınız bir klasör.

## Gerekenler { #what-you-need }

- **Homebrew çalıştıran bir Xbox 360** (RGH veya JTAG). Silverdash360 perakende konsol için imzalanmamıştır, bu yüzden perakende bir konsolda başlamaz.
- **Konsola dosya kopyalamanın bir yolu**, örneğin bir FTP istemcisi veya bir USB sürücü.

## 1. İndirin { #1-download-it }

[En son sürümden](https://github.com/Digiex/Silverdash360/releases/latest) **`Silverdash360-Xbox360-<version>.zip`** dosyasını, örneğin `Silverdash360-Xbox360-1.0.0.zip`, indirin ve `Silverdash360` adlı yeni bir klasöre ayıklayın.

!!! note "Hangi dosya?"
    Bir sürümde birkaç zip bulunur. Konsola yeni bir kurulum için veya konsoldakini elle güncelleştirmek için yalnızca `Silverdash360-Xbox360-<version>.zip` gerekir.

    - `AutoUpdate.zip`, hâlâ Silverdash360 0.5.0 veya daha eskisini çalıştıran konsollar içindir: güncelleştiricileri onu kendiliğinden alır ve yeni sürüme geçer ([Güncelleştirme](updating.md#from-050-or-older) sayfasına bakın). Elle yüklemeyin.
    - `Silverdash360-<version>.zip`, eski temel paketin `install_updates` betikleri için aynı dosyalardır. Ona ihtiyacınız yok.
    - `Silverdash360-Windows-<version>.zip`, PC için Silverdash360'tır: [PC'de](pc.md) sayfasına bakın.

    Digiex'teki temel pakete artık gerek yok: zip her şeyi içerir; lisansı `LICENSE.md` dosyasında, içindeki yazılımların lisansları ise `THIRD-PARTY-NOTICES.md` dosyasında ve `licenses` klasöründedir.

## 2. Konsola kopyalayın { #2-copy-it-to-the-console }

`Silverdash360` klasörünü FTP üzerinden veya bir USB sürücüden konsolun sabit diskine, örneğin `Hdd1:\Apps\Silverdash360` konumuna kopyalayın.

## 3. Başlatın { #3-start-it }

O klasördeki `default.xex` dosyasını dosya yöneticinizle veya başlatıcınızla başlatın. İlk başlatmada, FTP sunucusunu Silverdash360 ile başlatmak gibi birkaç temel ayarla sizi bir hoş geldiniz ekranı karşılar ([Hoş geldiniz ekranı](settings.md#welcome-screen) sayfasına bakın) ve konsoldaki her paket okunur; büyük bir koleksiyonda bu bir iki dakika sürer. Oyunlar ve uygulamalar okundukça görünür, sonraki başlatmalar hızlıdır.

Silverdash360 ayarlarını, okuduğu kitaplığı ve indirdiği kapak görsellerini `default.xex` dosyasının yanındaki bir `Data` klasöründe tutar. `Data` silinirse her şeye baştan başlar.

## Sonraki adımlar { #next }

- Yeni sürümler siz onayladığınızda kendiliğinden yüklenir: [Güncelleştirme](updating.md) sayfasına bakın.
- Yolunuzu bulmak için [Gezinme](getting-around.md) sayfasına bakın.
- Bir şey yolunda gitmiyorsa [Sorun giderme](troubleshooting.md) sayfasına bakın.
- Silverdash360'ı kendiniz derlemek için [Geliştirme](development.md) sayfasına bakın.
