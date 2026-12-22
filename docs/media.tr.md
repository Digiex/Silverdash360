# Medya { #media }

**Medya** bölümü müziklerinizin, videolarınızın ve resimlerinizin nerede olduğunu listeler:

![Medya](images/media.webp)


- **Sürücüler**: sabit disk, USB sürücüler ve bir veri diski.
- Ağınızda DLNA üzerinden paylaşım yapan **medya sunucuları**, örneğin Windows Media Player, Plex ve Kodi. Medya bölümünde kaldığınızda aranırlar.
- **İndirilen videolar**: Xbox LIVE'dan indirdiğiniz filmler, TV programları ve fragmanlar, resimleriyle birlikte. Ayarlardaki son **Kitaplığı yenile**'den sonra indirilen bir video, bir sonrakinden sonra görünür.
- Sürücüde bir DVD filmi veya oyun varken **Diski oynat**.

Bir kaynak klasörler olarak açılır. LB ve RB bunları filtreler: tümü, müzik, videolar veya resimler.

## Oynatma { #playing }

Bir şarkıda veya videoda A onu, ardından klasördeki aynı türden diğerlerini oynatır. Oynatılırken:

| Düğme | |
|---|---|
| A | Oynatır ve duraklatır |
| LB ve RB | 10 saniye geri ve ileri |
| X ve Y | Klasördeki önceki ve sonraki |
| Sol ve sağ, sol çubuk veya LT ve RT | İlerleme çubuğu boyunca hareket eder; ne kadar çok iter veya çekerseniz o kadar hızlı; bıraktığınızda oradan oynatır |
| Aşağı, ardından sol ve sağ | Çubuğun altındaki düğmelere gider; A birine basar, yukarı çubuğa döner |
| Sağ çubuk, basılınca | Ayrıntıları gösterir ve gizler: biçimler, bit hızları ve kare hızları |
| B | Geri gider |

Denetimler bir düğmeye bastığınızda görünür ve dört saniyelik videodan sonra kaybolur. Bir video oynarken konsolun ekran koruyucusu kapalı kalır. Rehber açıkken video duraklar, kapattığınızda devam eder; müzik çalmayı sürdürür.

**Uzaktan kumanda** da çalışır, Xbox'ınki veya Windows Media Center için olan biri: oynat, duraklat, durdur, atla, ileri sar ve geri sar düğmeleri oynatıcıda ve slayt gösterisinde adlarının söylediğini yapar. Silverdash360'ın diğer yerlerinde oynat, seçili olanı açar; atlama düğmeleri sonraki veya önceki bölüme gider; ileri ve geri sarma ise rafta bir ekran ilerler veya geriler: [Kontroller](getting-around.md#controls) bölümüne bakın.

### Ses parçaları ve altyazılar { #audio-tracks-and-subtitles }

Bir videoda birden çok ses parçası veya altyazı varsa, bunların düğmeleri çubuğun altında diğerlerinden sonra gelir. Birinde A, parçaları listeler. Silverdash360 seçtiğiniz dili hatırlar ve onu içeren sonraki videolarda kullanır; siz bir dil seçene kadar ses, varsa konsolun dilindedir ve altyazılar yalnızca zorunlu (forced) olarak işaretlenenler için gösterilir.

Altyazılar dosyanın içinde (SRT, ASS, SSA, WebVTT ve MP4 metni) ya da videonun yanında aynı adı taşıyan ayrı bir dosyada olabilir; örneğin `Film.mkv` için `Film.srt` veya `Film.en.srt`. Düz metin olarak gösterilirler. DVD ve Blu-ray'lerdeki gibi resim olan altyazılar gösterilmez.

Resimler sola ve sağa gider, A bir slayt gösterisi başlatır.

## Biçimler { #formats }

- **Video**: içinde H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 ve diğer yaygın video biçimleri olan MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV ve OGV dosyaları.
- **Müzik**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 ve DTS.
- **Resimler**: JPEG ve PNG.

Bunlar için konsola hiçbir şey yüklenmesi gerekmez. RealMedia dosyaları soluk listelenir ve oynatılmaz.

720p, HEVC dahil iyi oynar; 1080p dosyaya bağlıdır ve bit hızı yüksek bir dosya kare atlayabilir veya takılabilir. Windows Media biçimleri şimdiye kadar bir konsolda az denendi.

## Medya sunucuları { #media-servers }

Bir medya sunucusunun dosyaları doğrudan sunucudan oynatılır. Sunucu bir dosyayı birden çok biçimde sunduğunda Silverdash360, konsolun yetişebildiği ilkini alır. 15 saniye boyunca yanıt vermeyen bir sunucudan vazgeçilir, bağlantıyı kesen bir sunucuya ise yeniden sorulur. Sizinki listelenmiyorsa:

- DLNA paylaşımının açık olduğunu denetleyin. Plex'te bu **Settings, DLNA, Enable the DLNA server**'dır.
- Konsol ve sunucu aynı ağda olmalıdır ve ağın çok noktaya yayını (multicast) geçirmesi gerekir; bazı Wi-Fi kurulumları bunu engeller.
