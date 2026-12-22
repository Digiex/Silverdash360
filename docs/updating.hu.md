# Frissítés { #updating }

A Silverdash360 néhány másodperccel az indulása után új verziót keres a GitHubon, amint egy kis ideig nem nyúlsz a kontrollerhez. Ehhez a konzolnak csatlakoznia kell az internetre; Xbox LIVE nem kell hozzá.

Ha van új verzió, megmutatja, mi újság benne, és megkérdezi:

| Választás | |
|---|---|
| **Frissítés most** | Letölti az új verziót, telepíti és elindítja. |
| **Később** (vagy B) | A Silverdash360 következő indításakor újra megkérdezi. |
| **Verzió kihagyása** | Erről a verzióról többé nem kérdez. Az újabbakat a szokásos módon felajánlja. |

A beállításokban a **Frissítések keresése** bármikor keres, és a kihagyott verziót is felajánlja.

## Hogyan települ egy frissítés { #how-an-update-installs }

A Silverdash360 letölti a kiadás `Silverdash360-Xbox360-<version>.zip` fájlját, és mielőtt bármi megváltozna, összeveti a GitHubon lévő kiadással: a méretének és az SHA-256 értékének egyeznie kell. Ezután minden új fájlt a lecserélendő mellé tesz, felcseréli őket, és újraindul. A zip a teljes Silverdash360, a runtime-mal, amelyen fut, és a lefordított kódjával együtt, így minden része egyszerre cserélődik le. Ha valamelyik lépés nem sikerül, visszakerülnek a régi fájlok, és minden úgy megy tovább, ahogy addig. A `Data` mappában lévő beállításaid és könyvtárad változatlanok maradnak.

A lecserélt fájlok, és azok a függvénytárak, amelyeket az új verzió már nem használ, a `default.xex` melletti `bak` mappába kerülnek. Ez a következő frissítésig megőrzi az addigi verziódat, így [vissza tudsz térni rá](troubleshooting.md#going-back-to-the-version-before). A mappa törölhető.

## A 0.5.0-s vagy régebbi verzióról { #from-050-or-older }

A 0.5.0-s és az annál régebbi verziók Silverlighton futnak. A frissítőjük nem tudja közvetlenül telepíteni az új verziót, ezért a frissítés két lépésből áll, és mindkettő magától megy végbe:

1. A régi verzió a szokásos módon felajánlja a frissítést. A **Frissítés most** a kiadás `AutoUpdate.zip` fájlját telepíti, egy utolsó silverlightos verziót (0.5.1), amelynek egyetlen dolga az átállás, és elindítja.
2. Néhány másodperccel a hub megjelenése után a 0.5.1 letölti a `Silverdash360-Xbox360-<version>.zip` fájlt, kérdés nélkül telepíti, és elindítja az új verziót. Ez egy-két percig tart, USB-meghajtóról tovább.

Ha még az új verzió megjelenése előtt tértél át a 0.5.1-re, az a többi frissítéshez hasonlóan ajánlja fel, a fenti választási lehetőségekkel.

Ne nyúlj a konzolhoz, amíg az új verzió el nem indul. Ha valami félresikerül, például megszakad a hálózat, a 0.5.1 szól róla, és tovább fut. A következő indításakor megjeleníti a frissítési képernyőt, és ott a **Frissítés most** újra megpróbálja. Ha a Silverdash360 az átállás közben újraindulás helyett bezárul, indítsd el te: onnan folytatja, ahol abbahagyta.

Ha a képernyő több mint két percig fekete marad vagy lefagy, amikor az egyik verzió a következőt indítja, kapcsold ki, majd be a konzolt; az átállás magától folytatódik. Ez olyan konzolokon fordult elő, amelyek DashLaunch-csal indítják a Silverdash360-at, és stealth plugint (Proto) töltenek be.

A beállításaid, a könyvtárad és a témáid megmaradnak. A régi verzió a runtime-jával együtt a `bak` mappában van. Az üdvözlőképernyő még egyszer megjelenik, az új beállításokkal.

## Frissítés kézzel { #updating-by-hand }

Ha a konzol nincs az interneten, töltsd le a frissítést egy PC-n, és másold át a fájlokat:

1. Töltsd le a `Silverdash360-Xbox360-<version>.zip` fájlt a GitHubról, a [legújabb kiadásból](https://github.com/Digiex/Silverdash360/releases/latest).
2. Csomagold ki, és másold a fájljait a konzolon lévő `Silverdash360` mappába, felülírva az ott lévő fájlokat.

A `Data` mappájában lévő beállításaid és könyvtárad változatlanok maradnak. Ez bármelyik régebbi verzióról működik, a silverlightosakról is.

A régi alapcsomag `install_updates.cmd` és `install_updates.command` szkriptje is működik még: ezek a kiadás `Silverdash360-<version>.zip` fájlját töltik le, amelyben ugyanazok a fájlok vannak.

## Melyik verziód van { #which-version-you-have }

A beállításokban a **Verzió** mutatja, például `1.0.0, build 120 (commit 7e1b3a3)`.
