# Sorunlar ve fikirler { #problems-and-ideas }

Sorunlar ve özellik istekleri, düzeltilene veya yapılana kadar takip edildikleri [GitHub Issues](https://github.com/Digiex/Silverdash360/issues)'a gider. Ücretsiz bir GitHub hesabına ihtiyacınız var. Silverdash360 hakkında sorular ve sohbet için [Digiex'teki Silverdash360 konusu](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) var.

Bir tane açmadan önce, zaten orada olup olmadığına bakmak için [açık konulara](https://github.com/Digiex/Silverdash360/issues) göz atın. Bir konuya 👍 sizin de istediğinizi belirtir, bir yorum da sizde neyin farklı olduğunu ekleyebilir.

## Sorun bildirme { #reporting-a-problem }

Önce [Sorun giderme](troubleshooting.md) sayfasına bakın. Orada yoksa [sorunu bildirin](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Form şunları sorar:

- **Ne oldu** ve bunun yerine ne bekliyordunuz.
- **Nasıl tekrarlanır**: bölüm, sayfa veya oyun ve bastığınız düğmeler.
- **Sürüm**: ayarlardaki **Sürüm**, örneğin `1.0.0, derleme 700 (commit 3c4fe74)`, ve sorunun 0.5.0 veya daha eskisinden bir güncelleştirmeden sonra başlayıp başlamadığı. Düzeltilmiş olabileceği için önce [en son sürüme](updating.md) güncelleştirmeye değer.
- **Konsol**: ayarlardaki **Sistem sürümü** ve bunun perakende bir konsol mu (RGH, JTAG), bir geliştirme kiti mi yoksa xenia öykünücüsü mü olduğu.
- Varsa kullandığınız **pano stili ve eklentiler (plugin)**: ikisi de ayarlardadır. Sorunun onlar olmadan da yaşanıp yaşanmadığını bilmek çok yardımcı olur: [Sorun giderme](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style) sayfasına bakın.
- **Günlük**, yapabiliyorsanız: Silverdash360'ın klasöründeki, sorunun yaşandığı çalıştırmadan kalan `Data\Logs\silverdash.log.last` ya da hâlâ çalışıyorsa `silverdash.log`. Silverdash360 kendiliğinden kapandıysa veya başlamıyorsa, `default.xex` dosyasının yanındaki `default.log` dosyasını (veya bir önceki çalıştırmadan kalan `default.log.last` dosyasını) ve konsol bir ileti gösterdiyse onun fotoğrafını ekleyin. [FTP sunucusu](settings.md#ftp-server) ile kopyalayın ve forma sürükleyin. İçlerinde oyuncu etiketiniz ve oyunlarınızla uygulamalarınızın adları vardır.

Bir ekran görüntüsü veya ekranın fotoğrafı da yardımcı olur.

## Özellik isteme { #asking-for-a-feature }

[Bir özellik isteyin](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): Silverdash360'ın ne yapmasını istediğinizi ve bunun size neyde yardımcı olacağını yazın. Xbox Panosu'nun veya başka bir panonun bunu nasıl yaptığını bilmek faydalıdır.

Kendiniz düzeltmek veya yapmak için [Katkıda bulunma](contributing.md) sayfasına bakın: pull request'ler memnuniyetle karşılanır.
