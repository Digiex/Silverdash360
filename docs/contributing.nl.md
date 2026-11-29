# Bijdragen { #contributing }

Bijdragen zijn welkom: oplossingen, functies, documentatie, testen op je console, en goede bugmeldingen. Pull requests gaan naar [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Manieren om te helpen { #ways-to-help }

- **Meld problemen en ideeën** op [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): zie [Problemen en ideeën](issues.md).
- **Test op je console**, vooral met een grote verzameling, USB-stations, mediaservers of thema's die anderen misschien niet hebben, en zeg wat werkt en wat niet.
- **Vertaal het** in je taal: zie [Vertalen](translating.md).
- **Verbeter de documentatie**: elke pagina hier heeft een bewerkingslink naar het bestand ervan in de map `docs`.
- **Los iets op of voeg een functie toe** met een pull request.

## Voordat je begint { #before-you-start }

Voor een kleine oplossing is alleen een pull request prima. Open voor een nieuwe functie of een grotere wijziging eerst een [issue](https://github.com/Digiex/Silverdash360/issues), of reageer op een bestaand issue, zodat we het eens kunnen worden over hoe het moet werken voordat je er tijd in steekt. Issues met het label [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) en [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) zijn een goede plek om te beginnen.

## Een wijziging maken { #making-a-change }

1. Fork de repository en maak een branch vanaf `master`.
2. Richt de build in: voer `.\tools\Configure.ps1` uit, dat de SDK van [Silverlight360](https://github.com/Digiex/Silverlight360) vindt of kloont en inricht, en maak zelf een runtime (zie [Ontwikkeling](development.md#building) en [De runtime](development.md#the-runtime)).
3. Maak de wijziging, in de stijl van de code eromheen.
4. Probeer het uit op een console die homebrew draait, of in [xenia-edge](development.md#running-in-xenia-edge): een Debug-build, `tools\deploy.py` om het op de console te zetten, en de tests in `tests` (zie [Debugserver en tests](development.md#debug-server-and-tests)).
5. Werk de documentatie in `docs` bij als je wijzigt wat gebruikers zien of doen.
6. Open een pull request tegen `master`.

## Pull requests { #pull-requests }

- Houd elk pull request bij één wijziging, zodat het makkelijk te beoordelen is; een oplossing en een functie die er niets mee te maken heeft, zijn twee pull requests.
- Zeg wat het wijzigt en waarom, welk issue het oplost (`Fixes #12`), en hoe je het hebt getest: op welke console of in xenia, en welke testsuites slaagden.
- Schermafbeeldingen helpen voor alles wat op het scherm staat: `tools\screenshot.py` maakt ze van een draaiende Debug-build (zie de [README van de tests](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Commitberichten zeggen wat de wijziging doet, in een korte eerste regel, zoals "Keep a theme pick for each profile".
- Het moet bouwen met `tools\Build.ps1 -Release` zonder nieuwe waarschuwingen.

## Wat er niet in mag { #what-cant-go-in }

- **De runtime en de bestanden van de donor-app**: `default.xex`, `xcoreclr.dll`, de framework-assembly's en alles wat verder van de Plex-app of van Microsoft komt. Digiex mag die niet verspreiden, dus ze gaan nooit in de repository of in een release op GitHub.
- **Code of bestanden uit de Xbox 360 SDK** of uit projecten van anderen waarvan de licentie dat niet toestaat.
- **Alles wat uit de firmware van een console is gehaald**, zoals de bestanden van het dashboard: Silverdash360 leest die in plaats daarvan op de console.

## Licentie { #license }

Silverdash360 valt onder de [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) met een aanvullende voorwaarde. Door een pull request te openen, ga je ermee akkoord dat je bijdrage onder dezelfde voorwaarden valt.

## Vragen { #questions }

Stel ze in de [Silverdash360-thread op Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), of in het issue waaraan je werkt.
