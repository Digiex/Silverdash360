# Osallistuminen { #contributing }

Osallistuminen on tervetullutta: korjaukset, ominaisuudet, dokumentaatio, testaus konsolillasi ja hyvät virheraportit. Pull requestit tehdään [GitHubiin](https://github.com/Digiex/Silverdash360/pulls).

## Tapoja auttaa { #ways-to-help }

- **Ilmoita ongelmista ja ideoista** [GitHub Issuesissa](https://github.com/Digiex/Silverdash360/issues): katso [Ongelmat ja ideat](issues.md).
- **Testaa konsolillasi**, erityisesti suurella kokoelmalla, USB-asemilla, mediapalvelimilla tai teemoilla, joita muilla ei ehkä ole, ja kerro, mikä toimii ja mikä ei.
- **Käännä se** omalle kielellesi: katso [Kääntäminen](translating.md).
- **Paranna ohjeita**: jokaisella sivulla täällä on muokkauslinkki sen tiedostoon `docs`-kansiossa.
- **Korjaa jotain tai lisää ominaisuus** pull requestilla.

## Ennen kuin aloitat { #before-you-start }

Pieneen korjaukseen pelkkä pull request riittää. Uutta ominaisuutta tai suurempaa muutosta varten avaa ensin [issue](https://github.com/Digiex/Silverdash360/issues) tai kommentoi olemassa olevaa, jotta voimme sopia, miten sen pitäisi toimia, ennen kuin käytät siihen aikaa. Issuet, joilla on tunniste [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) tai [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted), ovat hyvä paikka aloittaa.

## Muutoksen tekeminen { #making-a-change }

1. Forkkaa repositorio ja tee haara `master`ista.
2. Valmistele koontiympäristö: suorita `.\tools\Configure.ps1`, joka etsii tai kloonaa [Silverlight360](https://github.com/Digiex/Silverlight360)-SDK:n ja määrittää sen, ja tee runtime itse (katso [Kehitys](development.md#building) ja [Runtime](development.md#the-runtime)).
3. Tee muutos ympäröivän koodin tyyliin.
4. Kokeile sitä konsolilla, joka ajaa homebrew'ta, tai [xenia-edgessä](development.md#running-in-xenia-edge): Debug-koontiversio, `tools\deploy.py` sen viemiseksi konsolille ja testit kansiossa `tests` (katso [Virheenkorjauspalvelin ja testit](development.md#debug-server-and-tests)).
5. Päivitä ohjeet kansiossa `docs`, kun muutat sitä, mitä käyttäjät näkevät tai tekevät.
6. Avaa pull request `master`ia vasten.

## Pull requestit { #pull-requests }

- Pidä jokaisessa yksi muutos, jotta se on helppo arvioida; korjaus ja siihen liittymätön ominaisuus ovat kaksi pull requestia.
- Kerro, mitä se muuttaa ja miksi, minkä issuen se korjaa (`Fixes #12`) ja miten testasit sen: millä konsolilla tai xeniassa ja mitkä testisarjat menivät läpi.
- Kuvakaappaukset auttavat kaikessa näytöllä näkyvässä: `tools\screenshot.py` ottaa niitä käynnissä olevasta Debug-koontiversiosta (katso [testien README](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Commit-viestit kertovat, mitä muutos tekee, lyhyellä ensimmäisellä rivillä, kuten "Keep a theme pick for each profile".
- Sen on käännyttävä komennolla `tools\Build.ps1 -Release` ilman uusia varoituksia.

## Mitä ei voi ottaa mukaan { #what-cant-go-in }

- **Runtime ja luovuttajasovelluksen tiedostot**: `default.xex`, `xcoreclr.dll`, framework-assemblyt ja kaikki muu Plex-sovelluksesta tai Microsoftilta. Digiexillä ei ole oikeutta jakaa niitä, joten ne eivät koskaan päädy repositorioon tai GitHubin julkaisuun.
- **Koodi tai tiedostot Xbox 360 SDK:sta** tai muiden projekteista, joiden lisenssit eivät salli sitä.
- **Mikään konsolin firmwaresta otettu**, kuten sen dashboardin tiedostot: Silverdash360 lukee ne sen sijaan konsolilla.

## Lisenssi { #license }

Silverdash360 on lisensoitu [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) -lisenssillä lisäehdolla. Avaamalla pull requestin hyväksyt, että osallistumisesi lisensoidaan samoilla ehdoilla.

## Kysymykset { #questions }

Kysy [Digiexin Silverdash360-ketjussa](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) tai issuessa, jonka parissa työskentelet.
