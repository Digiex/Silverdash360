# Frissítés

A Silverdash360 néhány másodperccel az indulása után új verziót keres a GitHubon, amint egy kis ideig nem nyúlsz a kontrollerhez. Ehhez a konzolnak csatlakoznia kell az internetre; Xbox LIVE nem kell hozzá.

Ha van új verzió, megmutatja, mi újság benne, és megkérdezi:

| Választás | |
|---|---|
| **Frissítés most** | Letölti az új verziót, telepíti és elindítja. Néhány másodpercig tart. |
| **Később** (vagy B) | A Silverdash360 következő indításakor újra megkérdezi. |
| **Verzió kihagyása** | Erről a verzióról többé nem kérdez. Az újabbakat a szokásos módon felajánlja. |

A beállításokban a **Frissítések keresése** bármikor keres, és a kihagyott verziót is felajánlja.

## Hogyan települ egy frissítés

Mielőtt bármi megváltozna, a frissítést összeveti a GitHubon lévő kiadással: a méretének és az SHA-256 értékének egyeznie kell. Ezután a Silverdash360 minden új fájlt a lecserélendő mellé tesz, felcseréli őket, és újraindul. A kiadás natív képe (native image), a `Silverdash360.ni.dll` (a Silverdash360 kódja az [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) segítségével lefordítva, amely sokkal gyorsabban fut), csak akkor kerül fel, ha a konzolon az a runtime van, amelyhez fordították, vagyis az alapcsomagé; különben a Silverdash360 kihagyja, és nélküle fut, lassabban. Ha valamelyik lépés nem sikerül, visszakerülnek a régi fájlok, és minden úgy megy tovább, ahogy addig. A `Data` mappában lévő beállításaid és könyvtárad változatlanok maradnak.

## Frissítés kézzel

PC-n az alapcsomag `install_updates.cmd` (Windows) vagy `install_updates.command` (macOS) szkriptje a legújabb kiadást a `Silverdash360` mappájába teszi, hogy a konzolra másolhasd: lásd: [A legújabb frissítés hozzáadása](install.md#2-a-legujabb-frissites-hozzaadasa). Kézzel töltsd le a [legújabb kiadás](https://github.com/Digiex/Silverdash360/releases/latest) zip fájlját, és másold a tartalmát a konzolon lévő Silverdash360 mappa fájljaira, felülírva őket. A runtime fájljai változatlanok maradnak. Ha a Silverdash360-at nem az alapcsomagra, hanem egy saját készítésű runtime-ra telepítetted, és az nem egyezik a `NativeImage.txt` fájlban megadottal, hagyd ki a `Silverdash360.ni.dll` fájlt: a Silverdash360 nem indul el vele egy másik runtime-on.

A 0.1.0-s verzió nem keres frissítéseket, ezért az onnan 0.1.1-es vagy újabb verzióra történő frissítést egyszer kézzel kell elvégezni.

## Melyik verziód van

A beállításokban a **Verzió** mutatja, például `0.1.1, build 50 (commit 80c3ccc)`.
