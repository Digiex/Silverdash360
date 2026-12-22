# Médiá { #media }

Sekcia **médiá** zobrazuje, kde je vaša hudba, videá a obrázky:

![Médiá](images/media.webp)


- **Jednotky**: pevný disk, jednotky USB a dátový disk.
- **Mediálne servery** vo vašej sieti, ktoré zdieľajú cez DLNA, napríklad Windows Media Player, Plex a Kodi. Hľadajú sa, keď zostanete v sekcii médiá.
- **Stiahnuté videá**: filmy, seriály a upútavky, ktoré ste stiahli zo služby Xbox LIVE, s ich obrázkami. Video stiahnuté od posledného **Obnoviť knižnicu** v nastaveniach sa zobrazí po ďalšom.
- **Prehrať disk**, keď je v mechanike film na DVD alebo hra.

Zdroj sa otvorí ako priečinky. LB a RB ich filtrujú: všetko, hudba, videá alebo obrázky.

## Prehrávanie { #playing }

A na skladbe alebo videu ho prehrá a potom aj ostatné rovnakého druhu v priečinku. Počas prehrávania:

| Tlačidlo | |
|---|---|
| A | Prehrá a pozastaví |
| LB a RB | O 10 sekúnd späť a dopredu |
| X a Y | Predchádzajúce a ďalšie v priečinku |
| Doľava a doprava, ľavá páčka alebo LT a RT | Pohyb po lište, tým rýchlejší, čím viac páčku vychýlite alebo spúšť stlačíte; po uvoľnení sa prehráva od daného miesta |
| Dole, potom doľava a doprava | Prejde na tlačidlá pod lištou; A tlačidlo stlačí, hore sa vráti na lištu |
| Pravá páčka, stlačená | Zobrazí a skryje podrobnosti: formáty, dátové toky a snímkové frekvencie |
| B | Späť |

Ovládacie prvky sa zobrazia, keď stlačíte tlačidlo, a po štyroch sekundách videa zmiznú. Počas prehrávania videa sa šetrič obrazovky konzoly nezapne. Video sa pozastaví, keď je otvorený sprievodca (Guide), a pokračuje, keď ho zatvoríte; hudba hrá ďalej.

**Diaľkový ovládač** funguje tiež, ten pre Xbox aj ovládač pre Windows Media Center: jeho tlačidlá na prehrávanie, pozastavenie, zastavenie, preskočenie a rýchly posun dopredu a dozadu robia v prehrávači a v prezentácii to, čo je na nich. Inde v Silverdash360 tlačidlo prehrávania otvorí to, čo je vybrané, tlačidlá preskočenia prejdú na ďalšiu alebo predchádzajúcu sekciu a rýchly posun dopredu a dozadu sa v polici posúva o obrazovku: pozrite si [Ovládače](getting-around.md#controls).

### Zvukové stopy a titulky { #audio-tracks-and-subtitles }

Keď má video viac ako jednu zvukovú stopu alebo má titulky, tlačidlá pre ne sú pod lištou za ostatnými. A na jednom z nich zobrazí zoznam stôp. Silverdash360 si vybraný jazyk pamätá a použije ho pri ďalších videách, ktoré ho majú; kým žiadny nevyberiete, zvuk je v jazyku konzoly, ak ho video má, a titulky sa zobrazia len tam, kde sú označené ako vynútené.

Titulky môžu byť v súbore (SRT, ASS, SSA, WebVTT a text v MP4) alebo vo vlastnom súbore vedľa videa s rovnakým názvom, napríklad `Film.srt` alebo `Film.en.srt` pre `Film.mkv`. Zobrazujú sa ako obyčajný text. Titulky, ktoré sú obrázkami, ako na DVD a Blu-ray, sa nezobrazujú.

Obrázky sa prechádzajú doľava a doprava a A spustí prezentáciu.

## Formáty { #formats }

- **Video**: súbory MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV a OGV s videom H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 a ďalšími bežnými formátmi.
- **Hudba**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 a DTS.
- **Obrázky**: JPEG a PNG.

Do konzoly kvôli nim netreba nič inštalovať. Súbory RealMedia sa zobrazia stlmené a neprehrajú sa.

720p sa prehráva dobre, aj HEVC; pri 1080p záleží na súbore a ten s vysokým dátovým tokom môže vynechávať snímky alebo sa trhať. Formáty Windows Media boli zatiaľ na konzole testované len málo.

## Mediálne servery { #media-servers }

Súbory mediálneho servera sa prehrávajú priamo zo servera. Keď server ponúka súbor vo viacerých podobách, Silverdash360 vezme prvú, ktorú konzola stíha. Server, ktorý 15 sekúnd neodpovedá, Silverdash360 vzdá, a server, ktorý preruší spojenie, požiada znova. Ak sa ten váš nezobrazuje:

- Skontrolujte, či má zapnuté zdieľanie DLNA. V Plexe je to **Settings, DLNA, Enable the DLNA server**.
- Konzola a server musia byť v tej istej sieti a sieť musí prepúšťať multicast, ktorý niektoré nastavenia Wi-Fi blokujú.
