# Telepítés { #installing }

A Silverdash360 egyetlen letöltés a [GitHubról](https://github.com/Digiex/Silverdash360/releases/latest): egy mappa mindennel, ami kell hozzá, és ezt másolod a konzolra.

## Ami kell hozzá { #what-you-need }

- **Egy homebrew futtatására képes Xbox 360** (RGH vagy JTAG). A Silverdash360 nincs aláírva a bolti konzolokhoz, ezért azokon nem indul el.
- **Valamilyen mód a fájlok konzolra másolására**, például egy FTP-kliens vagy egy USB-meghajtó.

## 1. Letöltés { #1-download-it }

A [legújabb kiadás](https://github.com/Digiex/Silverdash360/releases/latest) oldaláról töltsd le a **`Silverdash360-Xbox360-<version>.zip`** fájlt, például a `Silverdash360-Xbox360-1.0.0.zip` fájlt, és csomagold ki egy új, `Silverdash360` nevű mappába.

!!! note "Melyik fájl kell?"
    Egy kiadásban több zip fájl van. Ha most telepíted a konzolra, vagy kézzel frissíted, csak a `Silverdash360-Xbox360-<version>.zip` kell.

    - Az `AutoUpdate.zip` azoknak a konzoloknak való, amelyeken még a Silverdash360 0.5.0-s vagy régebbi verziója fut: a frissítőjük magától letölti, és átáll az új verzióra (lásd: [Frissítés](updating.md#from-050-or-older)). Ne telepítsd kézzel.
    - A `Silverdash360-<version>.zip` ugyanezeket a fájlokat tartalmazza a régi alapcsomag `install_updates` szkriptjeihez. Nincs rá szükséged.
    - A `Silverdash360-Windows-<version>.zip` a Silverdash360 PC-re: lásd: [PC-n](pc.md).

    A Digiexről származó alapcsomag már nem kell: a zipben minden benne van, a saját licence a `LICENSE.md` fájlban, a benne lévő szoftvereké pedig a `THIRD-PARTY-NOTICES.md` fájlban és a `licenses` mappában.

## 2. Másolás a konzolra { #2-copy-it-to-the-console }

Másold a `Silverdash360` mappát a konzol merevlemezére, például a `Hdd1:\Apps\Silverdash360` helyre, FTP-n keresztül vagy egy USB-meghajtóról.

## 3. Indítás { #3-start-it }

Indítsd el a mappában lévő `default.xex` fájlt a fájlkezelőddel vagy launchereddel. Az első indításkor néhány alapbeállítás fogad, például az FTP-kiszolgáló indítása a Silverdash360-nal együtt (lásd: [Üdvözlőképernyő](settings.md#welcome-screen)), és beolvassa a konzol összes csomagját, ami nagy gyűjteménynél egy-két percig tart; a játékok és alkalmazások menet közben jelennek meg, a későbbi indítások pedig gyorsak.

A Silverdash360 a beállításait, a beolvasott könyvtárat és a letöltött borítókat a `default.xex` melletti `Data` mappában tárolja. A `Data` törlésével elölről kezdi.

## Következő lépések { #next }

- Az új verziók maguktól települnek, ha jóváhagyod: lásd: [Frissítés](updating.md).
- Az eligazodáshoz lásd: [Eligazodás](getting-around.md).
- Ha valami nem stimmel, lásd: [Hibaelhárítás](troubleshooting.md).
- Ha magad szeretnéd lefordítani a Silverdash360-at, lásd: [Fejlesztés](development.md).
