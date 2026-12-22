# Problémy a nápady { #problems-and-ideas }

Problémy a žiadosti o funkcie patria do [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), kde sa sledujú, kým sa neopravia alebo nedokončia. Potrebujete účet GitHub, ktorý je zadarmo. Na otázky a diskusiu o Silverdash360 je tu [vlákno Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Skôr než ho otvoríte, prezrite si [otvorené issues](https://github.com/Digiex/Silverdash360/issues), či tam už nie je. 👍 na issue hovorí, že by ste to chceli tiež, a komentárom môžete doplniť, čo je u vás iné.

## Nahlásenie problému { #reporting-a-problem }

Najprv si pozrite [Riešenie problémov](troubleshooting.md). Ak to tam nie je, [nahláste problém](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Formulár sa pýta na:

- **Čo sa stalo** a čo ste očakávali namiesto toho.
- **Ako to vyvolať**: sekcia, stránka alebo titul a tlačidlá, ktoré ste stlačili.
- **Verzia**: **Verzia** v nastaveniach, napríklad `1.0.0, zostava 700 (commit 3c4fe74)`, a či to začalo po aktualizácii z 0.5.0 alebo staršej. Oplatí sa najprv aktualizovať na [najnovšiu verziu](updating.md), pre prípad, že je to už opravené.
- **Konzola**: **Verzia systému** v nastaveniach a to, či ide o retailovú konzolu (RGH, JTAG), vývojársku súpravu alebo emulátor xenia.
- **Štýl panela a pluginy**, ktoré máte, ak nejaké: oboje je v nastaveniach. Veľmi pomôže vedieť, či sa to deje aj bez nich: pozrite si [Riešenie problémov](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Záznam**, ak môžete: `Data\Logs\silverdash.log.last` v priečinku Silverdash360 z behu, pri ktorom sa niečo pokazilo, alebo `silverdash.log`, kým ešte beží. Ak sa Silverdash360 sám zavrel alebo sa nespustí, pridajte `default.log` (alebo `default.log.last` z predchádzajúceho behu) vedľa `default.xex` a fotku správy, ktorú konzola zobrazila, ak nejakú zobrazila. Skopírujte ich cez [server FTP](settings.md#ftp-server) a pretiahnite ich do formulára. Je v nich vaša menovka hráča a názvy vašich hier a aplikácií.

Pomôže aj snímka obrazovky alebo fotka obrazovky.

## Žiadosť o funkciu { #asking-for-a-feature }

[Požiadajte o funkciu](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): čo by ste chceli, aby Silverdash360 robil, a s čím by vám to pomohlo. Je užitočné vedieť, ako to robí Panel Xbox alebo iný dashboard.

Ak to chcete opraviť alebo vytvoriť sami, pozrite si [Prispievanie](contributing.md): pull requesty sú vítané.
