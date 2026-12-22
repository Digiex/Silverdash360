# Çeviri { #translating }

Silverdash360, çevirisi olan her dilde gösterilebilir. Metnini konsolun kendi uygulamaları gibi (örneğin Viaplay'inki) tutar: İngilizce `Silverdash360.dll` içinde yerleşiktir ve her çeviri `default.xex` dosyasının yanındaki bir `Strings.<language>.resources` dosyasıdır. Bir çevirinin henüz içermediği bir metin İngilizce gösterilir.

Xbox 360'ın kendi panosunun sahip olduğu her dile ve yedi dile daha çevirisi vardır:

| | |
|---|---|
| Panonunkiler | Çince (Basitleştirilmiş ve Geleneksel), Felemenkçe, Fransızca, Almanca, İtalyanca, Japonca, Korece, Norveççe, Lehçe, Portekizce (Brezilya ve Portekiz), Rusça, İspanyolca (Latin Amerika ve İspanya), İsveççe, Türkçe |
| Diğerleri | Çekçe, Danca, Fince, Yunanca, Macarca, Slovakça, Ukraynaca |

Makine çevirisiyle yapıldılar, bu yüzden anadili konuşan birinin gözden geçirmesine ihtiyaçları var: düzeltmeler çok makbule geçer ([Çeviri yapma](#making-a-translation) bölümüne bakın).

## Hangi dil gösterilir { #which-language-is-shown }

Ayarlardaki ve hoş geldiniz ekranındaki **Dil** dili seçer. Varsayılan olan **Konsolla aynı**, dili konsolun kendi uygulamaları gibi seçer:

1. İsveç ve Norveç için ve konsolun menülerinin bulunmadığı dillerin ülkeleri için konsolun yerel ayarının dili: konsol, dili ne olursa olsun İsveç, Norveç, Danimarka, Finlandiya, Yunanistan, Macaristan, Slovakya veya Çek Cumhuriyeti'ne ayarlıysa İsveççe, Norveççe, Danca, Fince, Yunanca, Macarca, Slovakça veya Çekçe. Konsolda Ukrayna yoktur, bu yüzden Ukraynaca ayarlardaki Dil'den seçilir.
2. Konsolun dili ülkesiyle birlikte, örneğin Brezilya'da Portekizce için `pt-br`, ardından yalnızca dil (`pt`).
3. Bunların hiçbiri için çeviri yoksa İngilizce.

Başka bir dil seçmek Silverdash360'ı o dilde yeniden başlatır. Seçilen dil diğer ayarlarla birlikte saklanır; artık bulunmayan bir çeviri konsolunkine geri döner.

Silverlight platformuyla gelen kontroller, örneğin video oynatıcının çubuğu, çalışma zamanının `Microsoft.Xbox.Strings.<culture>.resources` dosyalarından aynı dili izler. Çalışma zamanında bunlar 18 dilde vardır: Danca, Felemenkçe, İngilizce, Fince, Fransızca (Fransa ve Kanada), Almanca, İtalyanca, Japonca, Korece, Norveççe, Lehçe, Portekizce (Brezilya), Rusça, İspanyolca (İspanya ve Meksika), İsveççe ve Çince (Hong Kong). Diğerleri için [Platformun metinleri](#the-platforms-strings) bölümüne bakın.

## Çeviri yapma { #making-a-translation }

Metinler [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings) içindedir. `Strings.resx` İngilizcedir. Bir çeviri, onun diline göre adlandırılmış bir kopyasıdır:

1. `Strings.resx` dosyasını `Strings.<code>.resx` olarak kopyalayın, örneğin `Strings.fi.resx`. Kod, dilin küçük harfli kodudur: `fi`, `de`, `pt-br`. Silverdash360 şunları arar:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Başka biri, `src/Silverdash360/Core/Languages.cs` içindeki `Known` listesine eklenmelidir.

2. Her `<value>` öğesini çevirin, `name` değerlerini olduğu gibi bırakın. Her metnin `<comment>` öğesi, açık değilse nerede göründüğünü söyler. Çıkardığınız metinler İngilizce gösterilir, bu yüzden bir çeviri parça parça yapılabilir.
3. `Language.Name`, dil listesinde göründüğü gibi dilin kendi adıdır: `suomi`, `Deutsch` (büyük harfle yalnızca dil öyle yazıyorsa).

### Bölgesel çeşitler { #regional-variants }

Bir dil ülkeden ülkeye farklılık gösteriyorsa, bir dosya dilin tamamıdır, ülkesinin adını taşıyan diğeri ise yalnızca o ülkenin farklı söylediklerini içerir. Ülke dosyasındaki her metin dilinkinden, dilinki de İngilizceden önce gelir:

| Dosya | |
|---|---|
| `Strings.es.resx` | İspanyolca, Latin Amerika'nın yazdığı gibi |
| `Strings.es-es.resx` | İspanya'nın farklı söyledikleri: `video` yerine `vídeo` |
| `Strings.pt.resx` | Portekizce, Brezilya'nın yazdığı gibi |
| `Strings.pt-pt.resx` | Portekiz'in farklı söyledikleri: `tela` yerine `ecrã`, `arquivo` yerine `ficheiro` |

Bir ülkeye ayarlı konsol o ülkenin dosyasını seçer; böylece İspanya'daki İspanyolca bir konsol `es` üzerine `es-es` gösterir, Meksika'da veya Arjantin'deki ise `es`. Her dosyanın `Language.Name` değeri, dil listesinde göründüğü gibi çeşidini adlandırır: `español (España)`, `español (Latinoamérica)`. Bir ülkenin dosyasına yalnızca farklı olan metinleri ve `Language.Name` değerini koyun; `tools/strings.py check` kendine ait kaç metni olduğunu söyler.

Olduğu gibi bırakılacaklar:

- `{0}`, `{1}` vb., yerleştirilen değerler: bir ad, bir boyut, bir sayı. Cümle içinde yer değiştirebilirler.
- Bir sayfanın altındaki düğme açıklamalarında (`A select   B back`), düğmelerin adları: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` ve `BACK`; ayrıca ok olarak çizilen `LEFT`, `RIGHT`, `UP` ve `DOWN`. Bir tuştan veya uzaktan kumanda düğmesinden sonra o aygıtınkiler olarak gösterilirler. Her öğe düğmeleriyle başlar ve öğeleri üç boşluk ayırır: `A valitse   B takaisin`. Bir düğmenin adını anan bir cümle (`Press A to ...`) aynı nedenle bu adı bir kez, ayrı bir sözcük olarak korur.
- `Controls.Keyboard.Letters`, arama klavyesinin tuşlarıdır, sırayla, satır başına on tane: dilinizin harfleri, ardından rakamlar, örneğin Fince veya İsveççe için `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789`. Arama aksanları dikkate almaz, bu yüzden düz harfler aksanlı adları da bulur; arama sayfasında Y, geri kalan her şey için konsolun kendi klavyesini açar.
- `Format.Date` ve `Format.DateTime`, bir tarihin .NET'in özel biçiminde nasıl yazıldığıdır: Fince için `dd.MM.yyyy` ve `dd.MM.yyyy HH:mm`. Parçaların harflerini (`dd`, `MM`, `yyyy`, `HH`, `mm`) bırakın, sıralarını ve aralarındakini değiştirin.

Bir sayı için metnin, sayının aldığı her biçim için bir anahtarı vardır: İngilizcede `.One` ve `.Other` (`{0} title`, `{0} titles`). Bir dilin başka biçimleri olabilir:

| Dil | Biçimler |
|---|---|
| Çoğu, örneğin Almanca, Fince, İsveççe, İspanyolca, Avrupa Portekizcesi | `.One` (1), `.Other` |
| Fransızca, Brezilya Portekizcesi | `.One` (0 ve 1), `.Other` |
| Japonca, Korece, Çince, Türkçe | Yalnızca `.Other` |
| Lehçe | `.One` (1), `.Few` (2 ile 4, 22 ile 24...), `.Many` (geri kalanı) |
| Rusça, Ukraynaca | `.One` (1, 21, 31...), `.Few` (2 ile 4, 22 ile 24...), `.Many` (geri kalanı) |
| Çekçe, Slovakça | `.One` (1), `.Few` (2 ile 4), `.Other` |

Dilinizin ihtiyaç duyduğu biçimleri ekleyin, örneğin `Shelf.Titles.Few`; dilin sahip olmadığı biçim `.Other` kullanır.

## Deneme { #trying-it }

Derlemeden, `tools/strings.py` Silverdash360'ın okuduğu dosyayı oluşturur:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Yazdığı `Strings.fi.resources` dosyasını konsoldaki Silverdash360 klasörüne, `default.xex` dosyasının yanına kopyalayın (örneğin FTP üzerinden), Silverdash360'ı yeniden başlatın ve dili Ayarlar > **Dil** altından seçin.

Bir derleme her çeviriyi pakete kendiliğinden koyar (`.\tools\Build.ps1`) ve sürümlerde de bulunurlar, böylece bir güncelleştirme onları da getirir.

Bir çeviriyi göndermeden önce denetleyin:

```
python tools/strings.py check
```

Bir çevirinin İngilizcede olmayan bir anahtarı ya da İngilizcedekinden farklı `{0}`'lar içeren bir metni olduğunda bunu ve kaç metnin hâlâ İngilizce olduğunu söyler. Geliştiriciler için ayrıca kodun kullandığı her anahtarın `Strings.resx` içinde olduğunu ve oradaki her birinin kullanıldığını denetler.

Bir çeviriyi pull request olarak gönderin ([Katkıda bulunma](contributing.md) sayfasına bakın) ya da bir konuya ekleyin.

## Platformun metinleri { #the-platforms-strings }

Platformun kontrollerinin kendi metinleri vardır: çalışma zamanının `Microsoft.Xbox.Strings.<culture>.resources` dosyaları. Bunlar Microsoft'a aittir ve kaynak (donor) uygulamadan gelir, bu yüzden depoda değildir, ama çevirileri depoda olabilir: bunları `src/Silverdash360/Strings/Microsoft.Xbox` içine `Microsoft.Xbox.Strings.<culture>.resx` olarak, bir dil ve ülkeyle koyun, örneğin `cs-cz` veya `pt-pt`. Derleme bunları pakete çalışma zamanınınkilerin yanına koyar; çalışma zamanının sahip olduğu bir kültür için olan, çalışma zamanınınkinden önce gelir.

Çalışma zamanı profiliniz derlenmişken çalışma zamanının İngilizcesinden bir tane başlatmak için:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

`Microsoft.Xbox.Strings.en-us.resx` dosyasını, git'in yok saydığı `src/Silverdash360/Strings/Microsoft.Xbox/base` içine yazar. Onu `base` dışına kopyalayın, kültüre göre yeniden adlandırın ve çevirin. `Runes` ile biten anahtarları, yani platformun kendi klavye kontrolünün sunduğu harfleri, harf olarak bırakın: dilinizin harflerini onlara ekleyin (`abcdefghijklmnopqrstuvwxyzåäö`).

Kontroller, gösterilen dilin kültürünü önce konsolun ülkesiyle (Brezilya konsolunda `pt-br`), sonra dilin olağan kültürüyle (`fi-fi`), sonra `en-us` ile seçer.

Platformun hata ayıklama metinleri, yani kontrollerinin fırlattığı istisnaların mesajları, İngilizce kalır. Çalışma zamanı bunları yalnızca `Microsoft.Xbox.DebugStrings.resources` dosyasından okur ve bir uygulamanın bunlar için başka bir dil seçmesine izin vermez. Yalnızca günlüklerde görünürler. `tools/strings.py sdk` bunları da okumak için `base` içine `Microsoft.Xbox.DebugStrings.resx` olarak yazar.

## Her şeyin çevrildiğini test etme { #testing-that-everything-is-translated }

`tools/strings.py pseudo` bir test dili, `qps`, yazar: her metin İngilizce, köşeli parantez içinde ve aksanlı. Bir sayfada bunlar olmadan görünen metin, metinlere taşınmamıştır. Bir Debug derlemesinden sonra:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

bunu platformun kontrolleri de içinde olacak şekilde pakete yazar, böylece `.\tools\Run.ps1 -Install` ve `tools\deploy.py` onu da götürür; Ayarlar > **Dil** altından **Pseudo [qps]** seçin. Hata ayıklama sunucusunun `lang.state` komutu hangi dilin gösterildiğini ve kaç metni olduğunu söyler, `lang.pick <code>` ise bir sonraki başlatma için birini seçer.

## Bir çeviriyi gözden geçirme { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review`, raflarda test kitaplığıyla bir çevirinin ekranlarını xenia'da alır ve her birini sığmayan metin için denetler: kendisine ayrılan yerden geniş olduğu için kenarda kesilen metin. Bir Debug derlemesinden sonra:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Ekranları, önce İngilizce olmak üzere yan yana, kendi klasöründeki (`%TEMP%\silverdash-screenshots\review`) `index.html` içine koyar; sığmayan her metin, ekranının altında metninin anahtarıyla, örneğin `Settings.FileBrowser.Detail`, hepsi de en üstte listelenir. Böyle bir metni kısaltın. Hata ayıklama sunucusunun `ui.clipped` komutu aynı denetimi ekrandaki her şey üzerinde, konsolda da, xenia'nın gösteremediği ekranlar için, örneğin Sistem ayarları, yapar.

## Çince, Japonca ve Korece { #chinese-japanese-and-korean }

Konsolun Silverlight çalışma zamanında Japonca ve Korece (Xbox JK) ile Geleneksel Çince (Xbox TC) için yazı tipleri vardır, ama Basitleştirilmiş Çince için yoktur. Silverdash360, Basitleştirilmiş Çinceyi metinlerinin kullandığı karakterlere indirilmiş Noto Sans SC (SIL Open Font License) ile gösterir; bu, `src/Silverdash360/Assets/Fonts` içindedir. Basitleştirilmiş Çince metinler değiştikten sonra onu Noto Sans SC'den ([Google Fonts](https://github.com/google/fonts) içindeki `ofl/notosanssc`) yeniden oluşturun:

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check`, bir metinde yazı tipinde olmayan bir karakter olduğunda bunu söyler.

## Belgeleri çevirme { #translating-the-docs }

Bu sayfalar başka dillerde de olabilir: bir sayfanın çevirisi, diline göre adlandırılarak yanında durur; örneğin `docs/install.es.md`, `docs/install.md`'nin İspanyolcasıdır ve `/es/install/` adresinde yayımlanır. Ana sayfa, Kurulum ve Güncelleştirme, uygulamanın olduğu her dildedir; İspanyolca ve Portekizce birer tanedir (Çince burada `zh_TW` ve `zh_CN`'dir: sitenin teması bir dilin adında yalnızca harfleri ve `_` karakterini kabul eder). Çevrilmiş bir sayfanın bağlantılarını İngilizce sayfanınkiler gibi tutun (`install.md`, `images/home.webp`): varsa aynı dildeki sayfaya, yoksa İngilizce sayfaya giderler. Ekrandakileri uygulamanın çevirisinin adlandırdığı gibi adlandırın. Sitede henüz olmayan bir dil, `mkdocs.yml` içindeki `i18n` eklentisinin `languages` listesine gezinme adlarıyla eklenir; temanın sözcükleri (Search docs, Previous, Next...) de, temanın hepsini içermediği bir dil için `tools/docs_theme_words.json` dosyasına eklenir.

Çevrilmiş bir sayfadaki ekran görüntüleri kendi dilindedir: `images/home.webp` yerine `images/home.es.webp`. `tools/Screenshots.ps1` bunları bir Debug derlemesinden sonra, raflarda test kitaplığıyla xenia'da alır:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
