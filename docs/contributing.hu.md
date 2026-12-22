# Közreműködés { #contributing }

A hozzájárulásokat szívesen fogadjuk: javításokat, funkciókat, dokumentációt, tesztelést a konzolodon és jó hibajelentéseket. A pull requestek a [GitHubra](https://github.com/Digiex/Silverdash360/pulls) valók.

## Hogyan segíthetsz { #ways-to-help }

- **Jelentsd a hibákat és az ötleteket** a [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) oldalon: lásd: [Hibák és ötletek](issues.md).
- **Teszteld a konzolodon**, főleg nagy gyűjteménnyel, USB-meghajtókkal, médiakiszolgálókkal vagy olyan témákkal, amelyek másoknak talán nincsenek meg, és írd meg, mi működik és mi nem.
- **Fordítsd le** a nyelvedre: lásd: [Fordítás](translating.md).
- **Javítsd a dokumentációt**: minden oldalon van egy szerkesztési hivatkozás a `docs` mappában lévő fájljára.
- **Javíts ki valamit, vagy adj hozzá egy funkciót** egy pull requesttel.

## Mielőtt belekezdesz { #before-you-start }

Egy kis javításhoz elég egy pull request. Egy új funkcióhoz vagy nagyobb változtatáshoz előbb nyiss egy [issue-t](https://github.com/Digiex/Silverdash360/issues), vagy szólj hozzá egy meglévőhöz, hogy megegyezhessünk, hogyan működjön, mielőtt időt töltesz vele. A [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) és a [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) címkéjű issue-k jó kiindulópontok.

## Egy változtatás elkészítése { #making-a-change }

1. Forkold a tárházat, és hozz létre egy ágat a `master` ágból.
2. Állítsd be a buildet: a .NET 10 SDK, és az [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) a tárház mellett (lásd: [Fejlesztés](development.md#building)).
3. Végezd el a változtatást a környező kód stílusában.
4. Próbáld ki egy homebrew futtatására képes konzolon vagy a [xenia-edge](development.md#running-in-xenia-edge)-ben: egy build bekapcsolt hibakereső kiszolgálóval, a `tools\deploy.py` a konzolra telepítéshez, és a `tests` mappában lévő tesztek (lásd: [Hibakereső kiszolgáló és tesztek](development.md#debug-server-and-tests)).
5. Frissítsd a `docs` mappában a dokumentációt, ha megváltoztatod, amit a felhasználók látnak vagy csinálnak.
6. Nyiss egy pull requestet a `master` ágra.

## Pull requestek { #pull-requests }

- Mindegyikben csak egy változtatás legyen, hogy könnyű legyen átnézni; egy javítás és egy hozzá nem kapcsolódó funkció két pull request.
- Írd le, mit változtat és miért, melyik issue-t javítja (`Fixes #12`), és hogyan tesztelted: melyik konzolon vagy a xeniában, és mely tesztcsomagok futottak le sikeresen.
- Mindenhez, ami a képernyőn látszik, segítenek a képernyőképek: a `tools\screenshot.py` egy futó irányítópultról készíti őket (lásd a [tests README](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md) fájlt).
- A commitüzenetek egy rövid első sorban leírják, mit csinál a változtatás, például „Keep a theme pick for each profile”.
- Új figyelmeztetések nélkül kell lefordulnia az ADK `tools\Build-XboxApp.ps1` parancsával, és a [PC-s verziónak](pc.md#building-it) is.

## Ami nem kerülhet be { #what-cant-go-in }

- **A konzol saját alkalmazásainak fájljai**, vagy bármi más, ami a Microsofté. Ezeket nem a Digiex adhatja tovább, ezért sosem kerülnek a tárházba vagy egy GitHub-kiadásba.
- **Kód vagy fájlok az Xbox 360 SDK-ból**, vagy mások olyan projektjeiből, amelyek licence ezt nem engedi.
- **Bármi, ami egy konzol firmware-éből származik**, például az irányítópultjának fájljai: a Silverdash360 ehelyett a konzolon olvassa be őket.

## Licenc { #license }

A Silverdash360 a [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) licenc alatt érhető el, egy kiegészítő feltétellel. Egy pull request megnyitásával elfogadod, hogy a hozzájárulásod ugyanezen feltételek szerint licencelt.

## Kérdések { #questions }

Kérdezz a [Digiex Silverdash360 témájában](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), vagy abban az issue-ban, amelyen dolgozol.
