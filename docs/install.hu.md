# Telepítés

A Silverdash360 két részből áll: egy alapcsomagból, amelyben minden benne van, ami a futásához kell, a [Digiex Silverdash360 témájából](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), és a legújabb frissítés fájljaiból a [GitHubról](https://github.com/Digiex/Silverdash360/releases/latest), amelyek ennek a tetejére kerülnek.

## Ami kell hozzá

- **Egy homebrew futtatására képes Xbox 360** (RGH vagy JTAG). A Silverdash360 nincs aláírva a bolti konzolokhoz, ezért azokon nem indul el.
- **Valamilyen mód a fájlok konzolra másolására**, például egy FTP-kliens vagy egy USB-meghajtó.

## 1. Az alapcsomag letöltése

Töltsd le az alapcsomagot, például a `Silverdash360-0.5.0-console.zip` fájlt, a [Digiex Silverdash360 témájának](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) első hozzászólásából, és csomagold ki. Van benne egy `Silverdash360` mappa mindennel, ami a Silverdash360-nak kell.

## 2. A legújabb frissítés hozzáadása

Az alapcsomag nem frissül minden verzióval, ezért add hozzá a legújabb verzió fájljait. A `Silverdash360` mappa mellett van két szkript, amely ezt elvégzi: letöltik a legújabb kiadást a GitHubról, ellenőrzik, és a fájljait a mappába teszik:

- **Windows 10 vagy újabb**: kattints duplán az `install_updates.cmd` fájlra.
- **macOS 12 vagy újabb**: kattints duplán az `install_updates.command` fájlra. Ha a macOS azt írja, hogy nem tudja ellenőrizni, nem tartalmaz-e kártevőt, kattints rá a jobb gombbal, válaszd a **Megnyitás** lehetőséget, majd ismét a **Megnyitás** gombot; vagy futtasd a `bash install_updates.command` parancsot a Terminálban.

A natív képeket (native image) kihagyják, ahogy a konzol saját frissítése is, ha a csomag runtime-ja nem az, amelyhez készültek. Futtasd újra valamelyiket, valahányszor újabb kiadás jelenik meg, mielőtt a mappát a konzolra másolod.

Vagy kézzel:

1. Töltsd le a [legújabb kiadás](https://github.com/Digiex/Silverdash360/releases/latest) zip fájlját a GitHubról, például a `Silverdash360-0.5.0.zip` fájlt.
2. Csomagold ki a teljes tartalmát az alapcsomag `Silverdash360` mappájába, felülírva az ott lévő fájlokat. A `LICENSE.md`, az `INSTALL.txt` és a `NativeImage.txt` kihagyható.

Ha a legújabb kiadás verziója ugyanaz, mint az alapcsomagé, nincs mit hozzáadni.

## 3. Másolás a konzolra

Másold a `Silverdash360` mappát a konzol merevlemezére, például a `Hdd1:\Apps\Silverdash360` helyre, FTP-n keresztül vagy egy USB-meghajtóról.

## 4. Indítás

Indítsd el a mappában lévő `default.xex` fájlt a fájlkezelőddel vagy launchereddel. Az első indításkor néhány alapbeállítás fogad, például az FTP-kiszolgáló indítása a Silverdash360-nal együtt (lásd: [Üdvözlőképernyő](settings.md#welcome-screen)), és beolvassa a konzol összes csomagját, ami nagy gyűjteménynél egy-két percig tart; a játékok és alkalmazások menet közben jelennek meg, a későbbi indítások pedig gyorsak.

A Silverdash360 a beállításait, a beolvasott könyvtárat és a letöltött borítókat a `default.xex` melletti `Data` mappában tárolja. A `Data` törlésével elölről kezdi.

## Következő lépések

- Az új verziók maguktól települnek, ha jóváhagyod: lásd: [Frissítés](updating.md).
- Az eligazodáshoz lásd: [Eligazodás](getting-around.md).
- Ha magad szeretnéd lefordítani a Silverdash360-at, vagy elkészíteni az alapcsomagot abból az alkalmazásból, amelyen fut, lásd: [Fejlesztés](development.md).
