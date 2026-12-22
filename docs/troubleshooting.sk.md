# Riešenie problémov { #troubleshooting }

## Nespustí sa alebo sa vráti do dashboardu konzoly { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Skontrolujte, či má priečinok všetky súbory zo `Silverdash360-Xbox360-<version>.zip`, napríklad `default.xex`, `Silverdash360.dll`, súbory končiace sa na `.ni.dll` a priečinky `Fonts` a `ssl`. Keď sa niektorý súbor stratil, pomôže znova skopírovať celý obsah zipu cez priečinok. Pozrite si [Inštalácia](install.md).
- Konzola musí spúšťať homebrew.
- Ak sa spúšťal, kým ste nepridali plugin alebo nezmenili štýl panela, pozrite si ďalšiu časť. Ak len nič nezobrazuje, pozrite si [Žiadny obraz](#no-picture-after-changing-the-display-mode).
- `default.log` vedľa `default.xex` hovorí, ako ďaleko sa dostal: pozrite si [Záznamy](#logs).

## Prestal sa spúšťať po pridaní pluginu alebo zmene štýlu panela { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Vložte vedľa `default.xex` prázdny súbor s jedným z týchto názvov, cez FTP alebo na PC, a spustite ho znova:

| Súbor | |
|---|---|
| `plugins-off` | Spustí sa bez všetkých pluginov |
| `shell-hub` | Spustí sa s vlastným hubom Silverdash360, nech **Štýl panela** hovorí čokoľvek |

Potom v nastaveniach plugin vypnite alebo vyberte iný štýl, prípadne plugin odstráňte v obchode, a súbor odstráňte. Kým ho neodstránite, každé spustenie prebehne bez nich.

Názvy nemajú žiadnu príponu: Windows môže k novému súboru pridať `.txt`, preto v Prieskumníkovi zapnite **Prípony názvov súborov**, aby ste ju videli.

## Po pridaní pluginu sa spustí dvakrát { #it-starts-twice-after-adding-a-plugin }

Nové a aktualizované pluginy a štýly panela sa pri prvom použití skompilujú pre konzolu. Silverdash360 oznámi, ktoré to sú, všetky ich skompiluje a sám sa znova spustí. Dovtedy nechajte konzolu zapnutú. Stane sa to raz pre každú verziu pluginu a raz pre všetky po aktualizácii samotného Silverdash360.

Každý sa skúša najviac dvakrát. Ten, ktorý sa nedá skompilovať, beží aj tak, len pomalšie.

## Žiadny obraz po zmene režimu zobrazenia { #no-picture-after-changing-the-display-mode }

Nové rozlíšenie sa po 10 sekundách vráti na pôvodné, ak nepotvrdíte, že ho vidíte, takže najprv počkajte.

Režim, ktorý ste si ponechali, sa používa pri každom spustení Silverdash360, aj po prenesení konzoly k inému televízoru. Ak ho ten televízor nedokáže zobraziť, obraz pri spustení Silverdash360 zmizne a v iných aplikáciách sa vráti. Odstránením súboru `display-mode.txt` v jeho priečinku `Data` sa vrátite k vlastnému nastaveniu konzoly. So zapnutým [ladiacim serverom](settings.md#debug-server) urobí to isté z PC príkaz `display.clear`.

## Chýba hra alebo aplikácia { #a-game-or-app-is-missing }

- Police zobrazujú len nainštalované tituly. BACK na polici, **Zobraziť**, **Všetko** zobrazí aj ostatné.
- **Obnoviť knižnicu** v nastaveniach znova načíta všetky balíky.
- Homebrew sa hľadá v priečinkoch `Apps` a `Games` na `Hdd1` a `Usb0` až `Usb2`, každý v priečinku so súborom `default.xex`. Priečinok aplikácie v `Apps` bez neho potrebuje súbor `.xex` pomenovaný podľa priečinka (`Aurora\Aurora.xex`) alebo len jeden súbor `.xex`.

## Chýba doplnok, uložená hra alebo stiahnuté video { #an-add-on-save-or-downloaded-video-is-missing }

Pri spustení sa hľadajú len nové hry, aplikácie a motívy. Doplnky, aktualizácie a uložené hry titulu sa znova načítajú, keď otvoríte jeho stránku; **Obnoviť knižnicu** v nastaveniach načíta všetko, aj stiahnuté videá.

## Obaly, obchod alebo aktualizácie sa nenačítajú { #art-the-store-or-updates-dont-load }

- Skontrolujte dátum a čas konzoly. Zabezpečené pripojenia sa odmietajú, keď sú hodiny o celé roky mimo, čo sa stáva, keď bola konzola bez napájania. **Nastaviť hodiny z internetu** v nastaveniach, predvolene zapnuté, ich nastaví, keď sú staršie ako vaša verzia Silverdash360; zle idúce hodiny s neskorším dátumom si nevšimne, takže tie nastavte v nastaveniach konzoly.
- Konzola musí byť pripojená na internet. Xbox LIVE nepotrebuje a môže zostať zablokovaný.

## Chýba obal alebo motív { #the-box-art-or-the-theme-is-missing }

- Obal pochádza z x360db, alebo inak z Xbox Marketplace, pri prvom zobrazení titulu, takže konzola musí byť raz pripojená na internet. Titul, ktorý nemá ani jeden, dostane obal podľa svojho druhu.
- Používaný motív sa ukladá, takže pri spustení sa zobrazí hneď. Prvýkrát, alebo po výbere iného, sa zobrazí, keď sa nájde jeho balík.
- Každý profil má vlastný motív a rovnako aj stav bez prihlásenia: pozrite si [Motívy](settings.md#themes).

## Video sa neprehrá { #a-video-doesnt-play }

- **Toto video je chránené proti kopírovaniu**: niektoré videá zakúpené na Xbox LIVE sú zašifrované a prehrá ich len vlastný dashboard konzoly.
- Formáty nájdete v časti [Médiá](media.md#formats). Súbor, ktorý je v zozname stlmený, je vo formáte, ktorý Silverdash360 nedokáže prehrať, napríklad RealMedia.
- Konzola dekóduje video bez pomoci grafického čipu, takže súbory 1080p s vysokým dátovým tokom sa môžu trhať. Verzia súboru v 720p sa prehráva plynulejšie.

## Mediálny server sa nezobrazuje { #a-media-server-isnt-listed }

Pozrite si [Mediálne servery](media.md#media-servers).

## Začať odznova { #starting-afresh }

Silverdash360 ukladá svoje nastavenia, načítanú knižnicu, obaly a svoje záznamy do priečinka `Data` vedľa svojho súboru `default.xex`. Odstráňte priečinok alebo súbor v ňom, aby sa spustil bez neho:

| V `Data` | |
|---|---|
| `settings.txt` | Možnosti políc a ostatné nastavenia |
| `library.bin` | Hry, aplikácie a ďalšie balíky konzoly, ktoré načítal, rovnaké pre každý profil, aby sa spúšťal rýchlo |
| `Profiles` | Vlastné balíky každého profilu, napríklad jeho uložené hry a motívy, jeden súbor na profil |
| `recent.txt` | Čo ste naposledy hrali zo Silverdash360 |
| `Plugins` | Čo si ukladá každý plugin, jeden priečinok na plugin |
| `store-index.json` | Zoznam aplikácií obchodu, ako bol naposledy stiahnutý |
| `display-mode.txt` | Režim zobrazenia, ktorý ste si ponechali a ktorý vlastné nastavenia konzoly nedokážu uložiť |
| `ThemeChoice` | Motív, ktorý si vybral každý profil, a motív pre stav bez prihlásenia |
| `CurrentTheme` | Používaný motív pre každý profil, aby sa zobrazil hneď |
| `CustomTheme` | Motívy vytvorené v editore motívov, každého profilu aj stavu bez prihlásenia |
| `SavedThemes` | Motívy uložené cez **Uložiť ako...**, pre všetkých |
| `Art` | Stiahnuté obaly a údaje z obchodu |
| `Screenshots` | Snímky obrazovky vytvorené cez ladiaci server |
| `Logs` | Čo robil: pozrite si [Záznamy](#logs) |

## Záznamy { #logs }

- `Data\Logs\silverdash.log` zaznamenáva, čo Silverdash360 robil v tomto behu, a `silverdash.log.last` v predchádzajúcom. Zapisujú sa priebežne, takže po páde sú až do tej chvíle úplné.
- `default.log` vedľa `default.xex` obsahuje tie isté riadky a k nim riadky samotného runtimu, ešte z času, kým nebeží sám Silverdash360. Doň sa pozrite, keď sa nespustí. Ten z predchádzajúceho behu je `default.log.last`.
- Keď sa Silverdash360 sám ukončí pre chybu, konzola zobrazí správu s tým, čo sa pokazilo, s kódom ukončenia a s tým, do ktorého záznamu sa pozrieť: hneď alebo pri ďalšom spustení Silverdash360. Jej fotka pomôže pri nahlásení problému. Niektoré pády nezanechajú žiadnu správu, len záznam.

## Čo je v priečinku { #whats-in-the-folder }

Priečinok obsahuje Silverdash360 a všetko, na čom beží. Okrem súborov zo zipu v ňom môže byť:

| V priečinku | | Dá sa odstrániť |
|---|---|---|
| `Data` | Vaše nastavenia, knižnica a obaly: pozrite si [Začať odznova](#starting-afresh) | Áno, ale začne odznova |
| `bak` | Verzia pred poslednou aktualizáciou: pozrite si [Návrat](#going-back-to-the-version-before) | Áno |
| `last-exit.txt` | Prečo sa posledný beh sám ukončil, pre správu pri ďalšom spustení, ktoré ho odstráni | Áno |
| `default.log.last` | `default.log` z predchádzajúceho behu | Áno |
| `_release` | Rozbaľovaná aktualizácia | Áno, ak neprebieha aktualizácia. Každé spustenie ju odstráni |
| `_update` | Zostava odoslaná vývojárskymi nástrojmi | Áno |
| `aot` | Pluginy skompilované pre túto konzolu | Áno. Pri ďalšom použití sa skompilujú znova |
| `Plugins`, `Shells` | Pluginy a štýly panela | Len ak ich chcete odobrať. Tie, ktoré nainštaloval obchod, sa odoberajú v obchode |

Ostatné ponechajte: súbory `.dll` vrátane `.ni.dll`, `Assets`, `Fonts`, `ssl` (certifikáty, ktorými sa overujú zabezpečené pripojenia) a `files.txt` a `ni.txt`, zoznamy, podľa ktorých sa riadi aktualizácia.

## Návrat na predchádzajúcu verziu { #going-back-to-the-version-before }

Aktualizácia ukladá verziu, ktorú nahrádza, do priečinka `bak` vedľa `default.xex`. Ak sa k nej chcete vrátiť, cez FTP z PC alebo správcom súborov v konzole, kým Silverdash360 nebeží:

1. V priečinku `Silverdash360` odstráňte `default.xex` a všetky súbory `.dll` vedľa neho.
2. Skopírujte všetko z priečinka `bak` do priečinka `Silverdash360` a nahraďte súbory, ktoré tam sú.
3. Spustite `default.xex`.

Vaše nastavenia v `Data` zostanú. `bak` uchováva len poslednú verziu, a to do ďalšej aktualizácie. Aktualizácia skopírovaním súborov z PC tam uloží len nadbytočné knižnice, takže ak sa možno budete chcieť vrátiť, najprv si priečinok z konzoly skopírujte.

### Na 0.5.0, verziu pre Silverlight { #going-back-to-050 }

Po prechode z verzie 0.5.0 alebo staršej obsahuje `bak` celú verziu 0.5.1, poslednú pre Silverlight: kroky vyššie ju znova spustia. Na svojej obrazovke aktualizácie ponúka novú verziu a **Preskočiť túto verziu** tam zabezpečí, že sa prestane pýtať. Z priečinka `bak` zmizne po prvej aktualizácii samotnej novej verzie. Potom skopírujte starý základný balík so `Silverdash360-0.5.0.zip` z [vydaní](https://github.com/Digiex/Silverdash360/releases) do vlastného priečinka, nie cez novú verziu.

## V emulátore xenia { #in-xenia }

V emulátore xenia sa Silverdash360 dá spustiť na obzretie, ale nefunguje tam všetko: nikto nie je prihlásený, obchod nemá jednotku, na ktorú by inštaloval, klávesnica konzoly sa neotvorí a stránka Displej v **Nastavenia systému** môže beh ukončiť.

## Stále to nefunguje { #still-stuck }

Keď nič z tohto nepomôže, [nahláste problém](issues.md#reporting-a-problem) na GitHube; pomôže `Logs\silverdash.log.last` z behu, pri ktorom sa niečo pokazilo.
