# Katkıda bulunma { #contributing }

Katkılar memnuniyetle karşılanır: düzeltmeler, özellikler, belgeler, konsolunuzda test ve iyi hata raporları. Pull request'ler [GitHub](https://github.com/Digiex/Silverdash360/pulls)'a gider.

## Yardım etmenin yolları { #ways-to-help }

- **Sorunları ve fikirleri bildirin**: [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) üzerinde; [Sorunlar ve fikirler](issues.md) sayfasına bakın.
- **Konsolunuzda test edin**, özellikle başkalarında olmayabilecek büyük bir koleksiyonla, USB sürücülerle, medya sunucularıyla veya temalarla, ve neyin çalışıp neyin çalışmadığını söyleyin.
- **Kendi dilinize çevirin**: [Çeviri](translating.md) sayfasına bakın.
- **Belgeleri iyileştirin**: buradaki her sayfada, `docs` klasöründeki dosyasına giden bir düzenleme bağlantısı vardır.
- **Bir şeyi düzeltin veya bir özellik ekleyin**: bir pull request ile.

## Başlamadan önce { #before-you-start }

Küçük bir düzeltme için tek başına bir pull request yeterlidir. Yeni bir özellik veya daha büyük bir değişiklik için önce bir [konu](https://github.com/Digiex/Silverdash360/issues) açın ya da var olan birine yorum yapın; böylece siz zaman harcamadan önce nasıl çalışması gerektiği konusunda anlaşabiliriz. [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) ve [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) etiketli konular başlamak için iyi bir yerdir.

## Değişiklik yapma { #making-a-change }

1. Depoyu fork edin ve `master`'dan bir dal oluşturun.
2. Derlemeyi kurun: [Silverlight360](https://github.com/Digiex/Silverlight360) SDK'sını bulan veya klonlayan ve kuran `.\tools\Configure.ps1` betiğini çalıştırın, bir çalışma zamanını da kendiniz oluşturun ([Geliştirme](development.md#building) ve [Çalışma zamanı](development.md#the-runtime) bölümlerine bakın).
3. Değişikliği çevresindeki kodun stilinde yapın.
4. Homebrew çalıştıran bir konsolda veya [xenia-edge](development.md#running-in-xenia-edge) içinde deneyin: bir Debug derlemesi, konsola koymak için `tools\deploy.py` ve `tests` içindeki testler ([Hata ayıklama sunucusu ve testler](development.md#debug-server-and-tests) bölümüne bakın).
5. Kullanıcıların gördüğünü veya yaptığını değiştirdiğinizde `docs` içindeki belgeleri güncelleyin.
6. `master`'a karşı bir pull request açın.

## Pull request'ler { #pull-requests }

- Kolay incelenebilmesi için her birini tek bir değişiklikle sınırlayın; bir düzeltme ve ilgisiz bir özellik iki ayrı pull request'tir.
- Neyi ve neden değiştirdiğini, hangi konuyu düzelttiğini (`Fixes #12`) ve nasıl test ettiğinizi söyleyin: hangi konsolda veya xenia'da ve hangi test paketleri geçti.
- Ekrandaki her şey için ekran görüntüleri yardımcı olur: `tools\screenshot.py` bunları çalışan bir Debug derlemesinden alır ([testlerin README dosyasına](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md) bakın).
- Commit mesajları, değişikliğin ne yaptığını kısa bir ilk satırda söyler, örneğin "Keep a theme pick for each profile".
- `tools\Build.ps1 -Release` ile yeni uyarı olmadan derlenmesi gerekir.

## Neler eklenemez { #what-cant-go-in }

- **Çalışma zamanı ve kaynak (donor) uygulamanın dosyaları**: `default.xex`, `xcoreclr.dll`, framework derlemeleri ve Plex uygulamasından veya Microsoft'tan gelen başka her şey. Bunları dağıtmak Digiex'e ait bir hak değildir, bu yüzden asla depoya veya GitHub'daki bir sürüme girmezler.
- **Xbox 360 SDK'sından** veya lisansları buna izin vermeyen başkalarının projelerinden kod veya dosyalar.
- **Bir konsolun donanım yazılımından alınan her şey**, örneğin panosunun dosyaları: Silverdash360 bunları bunun yerine konsolda okur.

## Lisans { #license }

Silverdash360, ek bir koşulla [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) altında lisanslanmıştır. Bir pull request açarak katkınızın aynı koşullar altında lisanslandığını kabul edersiniz.

## Sorular { #questions }

[Digiex'teki Silverdash360 konusunda](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) ya da üzerinde çalıştığınız konuda sorun.
