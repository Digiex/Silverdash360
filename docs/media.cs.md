# Média { #media }

Sekce **média** ukazuje, kde je vaše hudba, videa a obrázky:

![Média](images/media.webp)


- **Jednotky**: pevný disk, jednotky USB a datový disk.
- **Mediální servery** ve vaší síti, které sdílejí přes DLNA, například Windows Media Player, Plex a Kodi. Hledají se, když zůstanete v sekci média.
- **Stažená videa**: filmy, TV a upoutávky, které jste stáhli ze služby Xbox LIVE, s jejich obrázky. Video stažené od posledního **Obnovit knihovnu** v nastavení se ukáže po dalším.
- **Přehrát disk**, když je v mechanice film na DVD nebo hra.

Zdroj se otevře jako složky. LB a RB je filtrují: vše, hudba, videa nebo obrázky.

## Přehrávání { #playing }

A na skladbě nebo videu ho přehraje a pak zbytek stejného druhu ve složce. Během přehrávání:

| Tlačítko | |
|---|---|
| A | Přehraje a pozastaví |
| LB a RB | O 10 sekund zpět a vpřed |
| X a Y | Předchozí a další ve složce |
| Doleva a doprava, levá páčka nebo LT a RT | Pohyb po liště, tím rychlejší, čím víc páčku vychýlíte nebo spoušť stisknete; po uvolnění se přehrává od daného místa |
| Dolů, pak doleva a doprava | Přejde na tlačítka pod lištou; A tlačítko stiskne, nahoru se vrátí na lištu |
| Pravá páčka, stisknutá | Zobrazí a skryje podrobnosti: formáty, datové toky a snímkové frekvence |
| B | Zpět |

Ovládací prvky se zobrazí, když stisknete tlačítko, a po čtyřech sekundách videa zmizí. Během přehrávání videa se spořič obrazovky konzole nezapne. Video se pozastaví, když je otevřený průvodce (Guide), a pokračuje, když ho zavřete; hudba hraje dál.

**Dálkový ovladač** funguje také, ten pro Xbox i ovladač pro Windows Media Center: jeho tlačítka pro přehrávání, pozastavení, zastavení, přeskočení a rychlý posun vpřed a vzad dělají v přehrávači a v prezentaci to, co je na nich. Jinde v Silverdash360 tlačítko přehrávání otevře to, co je vybrané, tlačítka přeskočení přejdou na další nebo předchozí sekci a rychlý posun vpřed a vzad se v polici posouvá o obrazovku: viz [Tlačítka](getting-around.md#controls).

### Zvukové stopy a titulky { #audio-tracks-and-subtitles }

Když má video víc než jednu zvukovou stopu nebo má titulky, tlačítka pro ně jsou pod lištou za ostatními. A na jednom z nich ukáže seznam stop. Silverdash360 si vybraný jazyk pamatuje a použije ho u dalších videí, která ho mají; dokud žádný nevyberete, zvuk je v jazyce konzole, pokud ho video má, a titulky se zobrazí jen tam, kde jsou označené jako vynucené.

Titulky mohou být v souboru (SRT, ASS, SSA, WebVTT a text v MP4) nebo ve vlastním souboru vedle videa se stejným názvem, například `Film.srt` nebo `Film.en.srt` pro `Film.mkv`. Zobrazují se jako prostý text. Titulky, které jsou obrázky, jako na DVD a Blu-ray, se nezobrazují.

Obrázky se procházejí doleva a doprava a A spustí prezentaci.

## Formáty { #formats }

- **Video**: soubory MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV a OGV s videem H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 a dalšími běžnými formáty.
- **Hudba**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 a DTS.
- **Obrázky**: JPEG a PNG.

Do konzole kvůli nim není potřeba nic instalovat. Soubory RealMedia se zobrazují ztlumeně a nepřehrávají se.

720p se přehrává dobře, i HEVC; u 1080p záleží na souboru a ten s vysokým datovým tokem může vynechávat snímky nebo se trhat. Formáty Windows Media byly zatím na konzoli testovány jen málo.

## Mediální servery { #media-servers }

Soubory mediálního serveru se přehrávají přímo ze serveru. Když server nabízí soubor ve více podobách, Silverdash360 vezme první, kterou konzole stíhá. Server, který 15 sekund neodpovídá, Silverdash360 vzdá, a server, který přeruší spojení, požádá znovu. Pokud váš server není v seznamu:

- Zkontrolujte, že má zapnuté sdílení DLNA. V Plexu je to **Settings, DLNA, Enable the DLNA server**.
- Konzole a server musí být ve stejné síti a síť musí propouštět multicast, který některá nastavení Wi-Fi blokují.
