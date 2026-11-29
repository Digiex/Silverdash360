# Prispievanie { #contributing }

Príspevky sú vítané: opravy, funkcie, dokumentácia, testovanie na vašej konzole a dobré hlásenia chýb. Pull requesty patria na [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Ako pomôcť { #ways-to-help }

- **Hláste problémy a nápady** v [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): pozrite si [Problémy a nápady](issues.md).
- **Testujte na svojej konzole**, najmä s veľkou zbierkou, jednotkami USB, mediálnymi servermi alebo motívmi, ktoré iní možno nemajú, a povedzte, čo funguje a čo nie.
- **Preložte ho** do svojho jazyka: pozrite si [Preklad](translating.md).
- **Vylepšite dokumentáciu**: každá stránka tu má odkaz na úpravu svojho súboru v priečinku `docs`.
- **Opravte niečo alebo pridajte funkciu** pomocou pull requestu.

## Skôr než začnete { #before-you-start }

Pri malej oprave stačí samotný pull request. Pri novej funkcii alebo väčšej zmene najprv otvorte [issue](https://github.com/Digiex/Silverdash360/issues) alebo pridajte komentár k existujúcemu, aby sme sa dohodli, ako by to malo fungovať, skôr než na tom strávite čas. Issues so štítkami [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) a [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) sú dobrým miestom na začiatok.

## Ako urobiť zmenu { #making-a-change }

1. Vytvorte fork repozitára a vetvu z `master`.
2. Pripravte zostavovanie: spustite `.\tools\Configure.ps1`, ktorý nájde alebo naklonuje SDK [Silverlight360](https://github.com/Digiex/Silverlight360) a nastaví ho, a vytvorte si runtime sami (pozrite si [Vývoj](development.md#building) a [Runtime](development.md#the-runtime)).
3. Urobte zmenu v štýle okolitého kódu.
4. Vyskúšajte ju na konzole, ktorá spúšťa homebrew, alebo v [xenia-edge](development.md#running-in-xenia-edge): zostava Debug, `tools\deploy.py` na jej nahratie do konzoly a testy v `tests` (pozrite si [Ladiaci server a testy](development.md#debug-server-and-tests)).
5. Aktualizujte dokumentáciu v `docs`, keď meníte, čo používatelia vidia alebo robia.
6. Otvorte pull request do `master`.

## Pull requesty { #pull-requests }

- Každý obmedzte na jednu zmenu, aby sa dal ľahko skontrolovať; oprava a nesúvisiaca funkcia sú dva pull requesty.
- Napíšte, čo mení a prečo, ktoré issue opravuje (`Fixes #12`) a ako ste ho testovali: na ktorej konzole alebo v xenii a ktoré sady testov prešli.
- Pri všetkom na obrazovke pomôžu snímky obrazovky: `tools\screenshot.py` ich zhotoví zo spustenej zostavy Debug (pozrite si [README testov](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Správy commitov hovoria, čo zmena robí, v krátkom prvom riadku, napríklad „Keep a theme pick for each profile“.
- Musí sa zostaviť pomocou `tools\Build.ps1 -Release` bez nových upozornení.

## Čo nemôže byť súčasťou { #what-cant-go-in }

- **Runtime a súbory darcovskej aplikácie**: `default.xex`, `xcoreclr.dll`, zostavenia frameworku a čokoľvek iné z aplikácie Plex alebo od Microsoftu. Digiex ich nemôže rozdávať, takže nikdy nepatria do repozitára ani do vydania na GitHube.
- **Kód alebo súbory zo SDK pre Xbox 360** alebo z projektov iných ľudí, ktorých licencie to nedovoľujú.
- **Čokoľvek prevzaté z firmvéru konzoly**, napríklad súbory jej dashboardu: Silverdash360 ich namiesto toho číta v konzole.

## Licencia { #license }

Silverdash360 je licencovaný pod [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) s dodatočnou podmienkou. Otvorením pull requestu súhlasíte, že váš príspevok je licencovaný za rovnakých podmienok.

## Otázky { #questions }

Pýtajte sa vo [vlákne Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) alebo v issue, na ktorom pracujete.
