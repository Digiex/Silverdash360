# Ongelmat ja ideat { #problems-and-ideas }

Ongelmat ja ominaisuuspyynnöt kuuluvat [GitHub Issuesiin](https://github.com/Digiex/Silverdash360/issues), jossa niitä seurataan, kunnes ne on korjattu tai tehty. Tarvitset GitHub-tilin, joka on ilmainen. Kysymyksille ja Silverdash360:sta keskustelemiselle on [Digiexin Silverdash360-ketju](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Ennen kuin avaat uuden, katso [avoimet issuet](https://github.com/Digiex/Silverdash360/issues) siltä varalta, että se on jo siellä. 👍 issuessa kertoo, että sinäkin haluaisit sen, ja kommentilla voi lisätä, mikä on sinun kohdallasi erilaista.

## Ongelmasta ilmoittaminen { #reporting-a-problem }

Katso ensin [Vianmääritys](troubleshooting.md). Jos sitä ei löydy sieltä, [ilmoita ongelmasta](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Lomake kysyy:

- **Mitä tapahtui** ja mitä odotit tapahtuvan.
- **Miten sen saa tapahtumaan**: osio, sivu tai nimike ja painikkeet, joita painoit.
- **Versio**: **Versio** asetuksissa, esimerkiksi `1.0.0, koontiversio 700 (commit 3c4fe74)`, ja se, alkoiko ongelma päivityksestä versiosta 0.5.0 tai vanhemmasta. Päivittäminen ensin [uusimpaan versioon](updating.md) kannattaa, siltä varalta että se on jo korjattu.
- **Konsoli**: **Järjestelmän versio** asetuksissa ja se, onko konsoli tavallinen (RGH, JTAG), kehityskonsoli vai xenia-emulaattori.
- **Dashboardin tyyli ja liitännäiset**, jos sinulla on niitä: molemmat näkyvät asetuksissa. Paljon auttaa tieto siitä, tapahtuuko se myös ilman niitä: katso [Vianmääritys](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Loki**, jos voit: `Data\Logs\silverdash.log.last` Silverdash360:n kansiossa epäonnistuneelta ajokerralta, tai `silverdash.log`, kun se on vielä käynnissä. Jos Silverdash360 sulkeutui itsestään tai ei käynnisty, lisää `default.log` (tai edellisen ajokerran `default.log.last`) `default.xex`:n vierestä ja valokuva konsolin näyttämästä viestistä, jos se näytti sellaisen. Kopioi ne konsolilta [FTP-palvelimella](settings.md#ftp-server) ja vedä ne lomakkeeseen. Niissä on gamertagisi sekä pelejesi ja sovellustesi nimet.

Myös kuvakaappaus tai valokuva näytöstä auttaa.

## Ominaisuuden pyytäminen { #asking-for-a-feature }

[Pyydä ominaisuutta](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): mitä haluaisit Silverdash360:n tekevän ja missä se auttaisi sinua. On hyödyllistä tietää, miten Xbox Dashboard tai jokin muu dashboard sen tekee.

Jos haluat korjata tai tehdä sen itse, katso [Osallistuminen](contributing.md): pull requestit ovat tervetulleita.
