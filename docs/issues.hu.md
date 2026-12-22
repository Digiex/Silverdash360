# Hibák és ötletek { #problems-and-ideas }

A hibák és a funkciókérések a [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) oldalra valók, ahol nyomon követjük őket, amíg ki nem javítjuk vagy el nem készítjük őket. Ehhez egy GitHub-fiók kell, ami ingyenes. A Silverdash360-nal kapcsolatos kérdésekhez és beszélgetéshez ott van a [Digiex Silverdash360 témája](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Mielőtt újat nyitsz, nézd át a [nyitott issue-kat](https://github.com/Digiex/Silverdash360/issues), hátha már ott van. Egy 👍 egy issue-n azt jelzi, hogy te is szeretnéd, egy hozzászólásban pedig leírhatod, mi más nálad.

## Hiba jelentése { #reporting-a-problem }

Először nézd meg a [Hibaelhárítás](troubleshooting.md) oldalt. Ha nincs ott, [jelentsd a hibát](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Az űrlap ezeket kéri:

- **Mi történt**, és mit vártál helyette.
- **Hogyan idézhető elő**: a rész, az oldal vagy a cím, és a gombok, amelyeket megnyomtál.
- **A verzió**: a beállításokban a **Verzió**, például `1.0.0, build 700 (commit 3c4fe74)`, és hogy a hiba egy 0.5.0-s vagy régebbi verzióról való frissítés után kezdődött-e. Érdemes előbb a [legújabb verzióra](updating.md) frissíteni, hátha már javították.
- **A konzol**: a beállításokban a **Rendszerverzió**, és hogy bolti konzol (RGH, JTAG), fejlesztői készlet vagy a xenia emulátor-e.
- **Az irányítópult stílusa és a beépülő modulok**, ha vannak: mindkettő a beállításokban látható. Sokat segít, ha tudjuk, hogy nélkülük is előfordul-e: lásd: [Hibaelhárítás](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **A napló**, ha tudod: a Silverdash360 mappájában a `Data\Logs\silverdash.log.last` a hibás futásból, vagy a `silverdash.log`, amíg még fut. Ha a Silverdash360 magától bezárult vagy nem indul el, add hozzá a `default.xex` melletti `default.log` fájlt (vagy az előző futásból a `default.log.last` fájlt), és egy fényképet a konzol üzenetéről, ha volt ilyen. Másold le őket az [FTP-kiszolgálóval](settings.md#ftp-server), és húzd bele őket az űrlapba. Bennük van a gamertaged, valamint a játékaid és alkalmazásaid neve.

Egy képernyőkép vagy egy fénykép a képernyőről is segít.

## Funkció kérése { #asking-for-a-feature }

[Kérj egy funkciót](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): mit szeretnél, hogy a Silverdash360 csináljon, és miben segítene neked. Hasznos tudni, hogyan csinálja ezt az Xbox irányítópult vagy egy másik irányítópult.

Ha magad javítanád vagy készítenéd el, lásd a [Közreműködés](contributing.md) oldalt: a pull requesteket szívesen fogadjuk.
