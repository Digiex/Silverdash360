# Přispívání { #contributing }

Příspěvky jsou vítány: opravy, funkce, dokumentace, testování na vaší konzoli a dobrá hlášení chyb. Pull requesty patří na [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Jak pomoci { #ways-to-help }

- **Hlaste problémy a nápady** v [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): viz [Problémy a nápady](issues.md).
- **Testujte na své konzoli**, zvlášť s velkou sbírkou, jednotkami USB, mediálními servery nebo motivy, které jiní mít nemusí, a napište, co funguje a co ne.
- **Přeložte ho** do svého jazyka: viz [Překlady](translating.md).
- **Vylepšete dokumentaci**: každá stránka tady má odkaz na úpravu svého souboru ve složce `docs`.
- **Něco opravte nebo přidejte funkci** pomocí pull requestu.

## Než začnete { #before-you-start }

U malé opravy stačí samotný pull request. U nové funkce nebo větší změny nejdřív založte [issue](https://github.com/Digiex/Silverdash360/issues), nebo okomentujte existující, abychom se dohodli, jak by to mělo fungovat, než tomu budete věnovat čas. Issues označené [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) a [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) jsou dobré místo, kde začít.

## Provedení změny { #making-a-change }

1. Vytvořte fork repozitáře a větev z `master`.
2. Připravte sestavení: spusťte `.\tools\Configure.ps1`, který najde nebo naklonuje SDK [Silverlight360](https://github.com/Digiex/Silverlight360) a nastaví ho, a vytvořte si runtime sami (viz [Vývoj](development.md#building) a [Runtime](development.md#the-runtime)).
3. Proveďte změnu ve stylu okolního kódu.
4. Vyzkoušejte ji na konzoli, na které běží homebrew, nebo v [xenia-edge](development.md#running-in-xenia-edge): sestavení Debug, `tools\deploy.py` pro nahrání do konzole a testy v `tests` (viz [Ladicí server a testy](development.md#debug-server-and-tests)).
5. Když měníte, co uživatelé vidí nebo dělají, aktualizujte dokumentaci v `docs`.
6. Otevřete pull request proti `master`.

## Pull requesty { #pull-requests }

- Každý omezte na jednu změnu, aby se snadno kontroloval; oprava a nesouvisející funkce jsou dva pull requesty.
- Napište, co mění a proč, které issue opravuje (`Fixes #12`) a jak jste ho testovali: na jaké konzoli nebo v xenii a které sady testů prošly.
- U všeho, co je na obrazovce, pomohou snímky obrazovky: `tools\screenshot.py` je pořídí ze spuštěného sestavení Debug (viz [README testů](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Zprávy commitů říkají, co změna dělá, krátkým prvním řádkem, například „Keep a theme pick for each profile“.
- Musí se sestavit pomocí `tools\Build.ps1 -Release` bez nových varování.

## Co se nesmí přidat { #what-cant-go-in }

- **Runtime a soubory dárcovské aplikace**: `default.xex`, `xcoreclr.dll`, sestavení frameworku a cokoli dalšího z aplikace Plex nebo od Microsoftu. Digiex je nemá právo šířit, takže nikdy nepatří do repozitáře ani do vydání na GitHubu.
- **Kód nebo soubory ze Xbox 360 SDK** nebo z projektů jiných lidí, jejichž licence to nedovolují.
- **Cokoli převzaté z firmwaru konzole**, například soubory jejího dashboardu: Silverdash360 je místo toho čte v konzoli.

## Licence { #license }

Silverdash360 je licencován pod [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) s dodatečnou podmínkou. Otevřením pull requestu souhlasíte, že váš příspěvek je licencován za stejných podmínek.

## Dotazy { #questions }

Ptejte se ve [vlákně Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) nebo v issue, na kterém pracujete.
