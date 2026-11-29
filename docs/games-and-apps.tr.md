# Oyunlar ve uygulamalar { #games-and-apps }

**Oyunlar** ve **uygulamalar** bölümleri, konsolun sabit diskinde ve USB sürücülerinde yüklü olan her şeyin raflarıdır. Her oyunun kapak görseli, Xbox Marketplace görsellerinin bir arşivi olan [x360db](https://github.com/xenia-manager/x360db)'den, yoksa konsolun kendi panosunun da aldığı Xbox Marketplace'in kendisinden ya da paketin kendi resminden gelir.

**Xbox Dashboard** her zaman uygulamalar arasındadır: konsolun kendi panosunu flash belleğinden başlatır. Silverdash360 varsayılan pano olarak kurulmuş olsa bile, örneğin DashLaunch ile, o panoyu başlatır; varsayılan panoya çıkmak bunu yapmaz.

| | |
|---|---|
| ![Kapak olarak oyunlar](images/games-covers.webp) | ![Liste olarak oyunlar](images/games-list.webp) |
| ![Kapak olarak uygulamalar](images/apps-covers.webp) | ![Liste olarak uygulamalar](images/apps-list.webp) |

## Neler listelenir { #whats-listed }

- **Xbox 360 oyunları**: yüklü diskler, İsteğe Bağlı Oyunlar ve Arcade, Indie ve XNA oyunları ve demolar.
- **Orijinal Xbox oyunları**, her biri ayrı bir oyun olarak: yüklü olanlar ve `Games` içinde ya da bir [taranan klasörde](settings.md#scan-folders) `default.xbe` içeren bir klasör olarak tutulanlar, örneğin `Games\OG\Halo`. Klasör olarak tutulan bir oyun adını `default.xbe` dosyasından alır ve Xbox Panosu'nun bir diski başlattığı gibi konsolun kendi Orijinal Xbox öykünücüsünde başlar: öykünücünün yüklü olması gerekir ve öykünücünün desteklediği oyunları çalıştırır.
- **Uygulamalar**, örneğin medya uygulamaları; oyunlardan oyun kimlikleriyle ayrılırlar.
- **Homebrew**: bir sürücünün (`Hdd1`, `Usb0` ile `Usb2` arası) `Apps` ve `Games` klasörlerindeki her klasörde bir `default.xex` ve doğrudan `Apps` içindeki `.xex` dosyaları. `Apps` içinde `default.xex` olmayan bir klasör, klasörün adını taşıyan `.xex` dosyasından, örneğin `Aurora\Aurora.xex`, yoksa içindeki tek `.xex` dosyasından başlar; birkaç tane olup hiçbiri klasörün adını taşımıyorsa listelenmez. Her biri klasörünün adını alır, ancak bir paket veya profiliniz ona bir ad veriyorsa ya da [kendi görselinizle](#your-own-art-and-details) siz ad veriyorsanız o ad kullanılır.
- **Taranmak üzere seçtiğiniz klasörler**: [Taranan klasörler](settings.md#scan-folders) içinde, örneğin `Games\360`; bunlara `Games` ve `Apps` gibi bakılır.
- **Eklediğiniz yürütülebilir dosyalar**: [dosya tarayıcısında](settings.md#file-browser) Y ile eklenenler, nerede olurlarsa olsunlar, seçtiğiniz rafta: **Oyunlar** veya **Uygulamalar**. Zaten `Apps` veya `Games` içinde olan bir dosya seçtiğiniz rafa taşınır. Bir `default.xex` klasörünün adını, başka bir `.xex` kendi adını alır ve her ikisinin yanında [kendi görseliniz](#your-own-art-and-details) olabilir.
- **QuickBoot kısayolları** başlattıkları uygulama veya oyun olarak görünür; bir kısayol ve başlattığı klasör bir kez listelenir.
- **Başlatılacak bir şeyi olmayan oyunlar**, örneğin yalnızca kayıtları veya eklentileri kalmış bir oyun, rafın seçenekleriyle gösterene kadar gizlidir.

Silverdash360 okuduğunu saklar, bu yüzden hızlı başlar. Başlarken kaydettiği kitaplığı gösterir ve geldikçe ve gittikçe yalnızca oyun ve uygulama başlatanları ve temaları arar; bir oyunun eklentileri, güncelleştirmeleri ve kayıtları sayfasını açtığınızda yeniden listelenir. Ayarlardaki **Kitaplığı yenile** her şeyi yeniden okur.

Kapak görselleri ve mağaza ayrıntıları arka planda indirilir ve `Data\Art` klasöründe tutulur, böylece sonrasında internet olmadan da oradadır. Kapak görseli, arka plan, afiş ve kutucuk önce x360db'den gelir, Marketplace'ten zaten tutulmuyorsa; x360db'de olmayan bir Orijinal Xbox oyununun kapak görseli ise [xdb](https://github.com/xemu-project/xdb)'den gelir. Mağaza ayrıntıları, yani açıklama, tür, geliştirici, yayıncı ve çıkış tarihi de x360db'den, x360db'de olmayan bir oyun içinse Marketplace'ten gelir; ekran görüntüleri Marketplace'ten gelir. İkisinin de bilmediği bir oyun, türüne göre simgesini veya baş harflerini taşıyan bir kapak alır.

## Kendi görseliniz ve ayrıntılarınız { #your-own-art-and-details }

Klasör olarak tutulan bir oyun veya uygulama, yani `Apps` veya `Games` içindeki bir klasörde bir `default.xex` (veya bir uygulamanın kendi `.xex` dosyası, örneğin `Aurora.xex`), kendi görselinize, adınıza ve açıklamanıza sahip olabilir. `.xex` dosyasının yanında `Silverdash360Art` adlı bir klasör oluşturun ve onu [x360db](https://github.com/xenia-manager/x360db/tree/main/titles) içindeki bir oyunun klasörü gibi düzenleyin:

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Dosya | Ne olduğu | Boyut |
|---|---|---|
| `artwork\boxart.jpg` | Oyunun sayfasındaki kutu ön yüzü | 219 x 300 (veya bu oranda) |
| `artwork\background.jpg` | Oyunun sayfasının arkasındaki arka plan | 1280 x 720 |
| `artwork\icon.png` | Raflardaki kutucuk | 64 x 64 veya daha büyük, kare |
| `info.json` | Ad, açıklama, yayıncı, geliştirici, tür ve çıkış tarihi | |

Her dosya isteğe bağlıdır ve resimler `artwork` yerine doğrudan `Silverdash360Art` içinde de olabilir. Resimler JPEG veya PNG'dir, her biri en fazla 8 MB. x360db'deki bir oyunun klasörü olduğu gibi kopyalanabilir: Silverdash360'ın okuduğu, onun `info.json` dosyası ve `artwork` klasörüdür.

`info.json` x360db'ninkiyle aynıdır: yalnızca `title` gereklidir, geri kalan her şey çıkarılabilir.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

`Silverdash360Art` içindekiler, indirilen her şeyden ve oyunun dosyalarının verdiği ad ve açıklamadan önce gelir. Silverdash360 klasörü yalnızca okur, oyun da ona hiç bakmaz, bu yüzden oyunun kendi dosyalarına engel olmaz. Yeni bir ad, kitaplık yeniden okunduğunda, bir sonraki başlatmada veya **Kitaplığı yenile** ile görünür; görsel, oyun bir sonraki gösterildiğinde görünür.

## Kapaklar ve listeler { #covers-and-lists }

Y bir rafı kapaklar, yani yana kayan iki satır, ile boyutları ve başarı ilerlemesini gösteren bir liste arasında değiştirir. LT ve RT bir seferde bir ekran ilerler.

Ada göre sıralanmış ve yeterince uzun bir rafta her harfin oyunlarının başında bir harf kutucuğu vardır. Bir harfte A, rafta atlamak için yalnızca harfleri gösterir; bir harfte yeniden A her şeyi gösterir ve o harf bulunduğu yerde kalır.

## Rafın seçenekleri { #the-shelfs-options }

Bir rafta BACK, rafın seçeneklerini açar. A bir ayarı değiştirir, X bir adım geri alır, B bitirir; raf hemen uyum sağlar ve bunları saklar:

| Seçenek | |
|---|---|
| **Göster** | Yüklü oyunlar (varsayılan), bir tür (Xbox 360 oyunları, Arcade, Indie ve XNA, Demolar, Orijinal Xbox, Homebrew), yüklü olmayan oyunlar veya her şey |
| **Depolandığı yer** | Bir sürücü veya hepsi |
| **Sırala** | Ad, boyut veya son oynanan |
| **Görünüm** | Kapaklar veya liste |
| **A düğmesi** | A'nın bir oyunu oynatması mı yoksa ayrıntılarını göstermesi mi; START diğerini yapar |

## Bir oyunun ayrıntıları { #a-titles-details }

Bir oyunun sayfasında arka planı, mağazadaki açıklaması, geliştiricisi, türü ve çıkış tarihi ile LB ve RB'nin arasında geçiş yaptığı iki liste vardır: **başarılar**, oturum açmışsanız ve oynadıysanız o oyundaki ilerlemeniz, ve **içerik**, onun için depolananlar (oyun, oyun güncelleştirmeleri, eklentiler, kayıtlar) boyutlarıyla. **Oyna** oyunu başlatır; diski sürücüdeyse **Diskten oyna**, birkaç diskli bir oyunun her diski için bir **Disk ile oyna**, ve en yenisinin yanında tutulan eski her sürüm için bir **Sürüm ile oyna** vardır, Arcade oyunlarında olabileceği gibi; **Başarılar** ve **Depolanan içerik** listelere gider. Orijinal Xbox oyunu veya uygulama gibi başarısı olmayan bir oyunun başarı listesi yoktur.

**Yeniden adlandır**, konsolun klavyesiyle oyuna kendi adınızı verir; raflar, arama ve oyunun sayfası bundan sonra diğer adların yerine bunu gösterir. **Kendi adını kullan** eski adını geri getirir. Adlar `Data\names.txt` dosyasında tutulur.

| | |
|---|---|
| ![Başarılar](images/title-details.webp) | ![Depolanan içerik](images/title-content.webp) |

## Diskler { #discs }

Sürücüdeki disk, kaldığın yerden devam et içinde en başta, kapağında küçük bir diskle görünür. Bir oyun diski başlar; dosya içeren bir disk medyada açılır; bir DVD filmi, ses CD'si veya Orijinal Xbox diski konsolun kendi oynatıcısında oynatılır. Birkaç diskli bir oyunun sayfasında her disk için bir **Disk ile oyna** vardır. Ana sayfada Y tepsiyi açar ve kapatır.
