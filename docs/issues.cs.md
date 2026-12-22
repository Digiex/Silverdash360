# Problémy a nápady { #problems-and-ideas }

Problémy a požadavky na funkce patří do [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), kde se sledují, dokud nejsou opravené nebo hotové. Potřebujete účet GitHub, který je zdarma. Pro dotazy a diskusi o Silverdash360 je tu [vlákno Silverdash360 na Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Než nějaký založíte, projděte [otevřené issues](https://github.com/Digiex/Silverdash360/issues), jestli už tam není. 👍 u issue říká, že ho chcete také, a komentář může doplnit, co je u vás jinak.

## Nahlášení problému { #reporting-a-problem }

Nejdřív se podívejte do [Řešení problémů](troubleshooting.md). Pokud to tam není, [nahlaste problém](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Formulář se ptá na:

- **Co se stalo** a co jste čekali místo toho.
- **Jak to vyvolat**: sekci, stránku nebo titul a tlačítka, která jste stiskli.
- **Verzi**: **Verze** v nastavení, například `1.0.0, sestavení 700 (commit 3c4fe74)`, a jestli to začalo po aktualizaci z 0.5.0 nebo starší. Vyplatí se nejdřív aktualizovat na [nejnovější verzi](updating.md), pro případ, že už je to opravené.
- **Konzoli**: **Verze systému** v nastavení a to, zda jde o retailovou konzoli (RGH, JTAG), vývojářskou sadu nebo emulátor xenia.
- **Styl panelu a pluginy**, které máte, pokud nějaké: obojí je v nastavení. Hodně pomůže vědět, jestli se to děje i bez nich: viz [Řešení problémů](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Protokol**, pokud můžete: `Data\Logs\silverdash.log.last` ve složce Silverdash360 ze spuštění, které se nepovedlo, nebo `silverdash.log`, dokud ještě běží. Pokud se Silverdash360 sám zavřel nebo se nespustí, přidejte `default.log` (nebo `default.log.last` z předchozího spuštění) vedle `default.xex` a fotku zprávy, kterou konzole zobrazila, pokud nějakou zobrazila. Zkopírujte je přes [server FTP](settings.md#ftp-server) a přetáhněte do formuláře. Obsahují vaši jmenovku hráče a názvy vašich her a aplikací.

Pomůže i snímek obrazovky nebo fotka obrazovky.

## Požadavek na funkci { #asking-for-a-feature }

[Požádejte o funkci](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): co byste chtěli, aby Silverdash360 dělal, a s čím by vám to pomohlo. Užitečné je vědět, jak to dělá Panel Xbox nebo jiný dashboard.

Pokud to chcete opravit nebo vytvořit sami, viz [Přispívání](contributing.md): pull requesty jsou vítány.
