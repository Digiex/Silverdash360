# Média { #media }

A **média** rész azt listázza, hol vannak a zenéid, videóid és képeid:

![Média](images/media.webp)


- **A meghajtók**: a merevlemez, az USB-meghajtók és egy adatlemez.
- **Médiakiszolgálók** a hálózatodon, amelyek DLNA-n osztanak meg, például a Windows Media Player, a Plex és a Kodi. Akkor keresi őket, amikor a média részen maradsz.
- **Letöltött videók**: az Xbox LIVE-ról letöltött filmek, tévéműsorok és előzetesek, a képeikkel. Egy videó, amelyet a beállításokban a legutóbbi **Könyvtár frissítése** óta töltöttél le, a következő után jelenik meg.
- **Lemez lejátszása**, ha egy DVD-film vagy egy játék van a meghajtóban.

Egy forrás mappaként nyílik meg. Az LB és az RB szűri őket: minden, zene, videók vagy képek.

## Lejátszás { #playing }

Az A egy dalon vagy videón lejátssza, majd a mappában lévő többi ugyanilyet. Lejátszás közben:

| Gomb | |
|---|---|
| A | Lejátszás és szünet |
| LB és RB | 10 másodperccel vissza és előre |
| X és Y | Az előző és a következő a mappában |
| Balra és jobbra, a bal kar, vagy LT és RT | Mozgás a sávon, annál gyorsabban, minél jobban nyomod vagy húzod; onnan játszik tovább, ahol elengeded |
| Le, majd balra és jobbra | A sáv alatti gombokhoz lép; az A megnyom egyet, a fel visszavisz a sávra |
| Jobb kar, benyomva | Megjeleníti és elrejti a részleteket: formátumok, bitráták és képkockasebességek |
| B | Vissza |

A vezérlők egy gomb megnyomására jelennek meg, és videónál négy másodperc után eltűnnek. Amíg egy videó megy, a konzol képernyőkímélője nem kapcsol be. Egy videó szünetel, amíg az Útmutató nyitva van, és folytatódik, amikor bezárod; a zene tovább szól.

Egy **távirányító** is működik, az Xboxé vagy egy Windows Media Centerhez való: a lejátszás, szünet, leállítás, ugrás, előre- és visszatekerés gombja a lejátszóban és a diavetítésnél azt teszi, ami rá van írva. A Silverdash360 más részein a lejátszás megnyitja a kijelölt elemet, az ugrás gombok a következő vagy az előző részre lépnek, az előre- és visszatekerés pedig egy képernyőnyit mozdul egy polcon: lásd: [Vezérlés](getting-around.md#controls).

### Hangsávok és feliratok { #audio-tracks-and-subtitles }

Ha egy videónak több hangsávja vagy felirata van, a gombjaik a többi után vannak a sáv alatt. Az A egy ilyen gombon kilistázza a sávokat. A Silverdash360 megjegyzi a választott nyelvet, és a következő videóknál is azt használja, ha megvan bennük; amíg nem választasz, a hang a konzol nyelvén szól, ha van ilyen, felirat pedig csak ahhoz jelenik meg, ami kényszerítettként van megjelölve.

A feliratok lehetnek a fájlban (SRT, ASS, SSA, WebVTT és MP4-szöveg), vagy a videó mellett egy külön, azonos nevű fájlban, például `Film.srt` vagy `Film.en.srt` a `Film.mkv` mellett. Egyszerű szövegként jelennek meg. A képekből álló feliratok, mint a DVD-ken és a Blu-ray lemezeken, nem jelennek meg.

A képek között balra és jobbra lehet lépni, az A pedig diavetítést indít.

## Formátumok { #formats }

- **Videó**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV és OGV fájlok, bennük H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 és más elterjedt videóformátumok.
- **Zene**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 és DTS.
- **Képek**: JPEG és PNG.

Ezekhez semmit sem kell a konzolra telepíteni. A RealMedia-fájlok halványan jelennek meg a listán, és nem játszhatók le.

A 720p jól megy, a HEVC is; az 1080p a fájltól függ, és egy nagy bitrátájú fájl képkockákat hagyhat ki vagy akadozhat. A Windows Media-formátumokat eddig keveset teszteltük konzolon.

## Médiakiszolgálók { #media-servers }

Egy médiakiszolgáló fájljait közvetlenül a kiszolgálóról játssza le. Ha a kiszolgáló egy fájlt többféle formában is kínál, a Silverdash360 az elsőt választja, amellyel a konzol lépést tud tartani. Ha egy kiszolgáló 15 másodpercig nem válaszol, feladja, ha pedig megszakítja a kapcsolatot, újra kéri tőle a fájlt. Ha a tiéd nincs a listán:

- Ellenőrizd, hogy be van-e kapcsolva a DLNA-megosztása. A Plexben ez a **Settings, DLNA, Enable the DLNA server**.
- A konzolnak és a kiszolgálónak ugyanazon a hálózaton kell lennie, és a hálózatnak át kell engednie a multicast forgalmat, amit egyes Wi-Fi-beállítások letiltanak.
