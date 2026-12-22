# Traduzione { #translating }

Silverdash360 può essere mostrata in qualsiasi lingua per cui esiste una traduzione. Conserva i suoi testi come fanno le app della console stessa (quella di Viaplay, per esempio): l'inglese è integrato in `Silverdash360.dll`, e ogni traduzione è un file `Strings.<language>.resources` accanto a `default.xex`. Una stringa che una traduzione non ha ancora viene mostrata in inglese.

Ha traduzioni in tutte le lingue che ha la dashboard di Xbox 360 stessa, e in altre sette:

| | |
|---|---|
| Quelle della dashboard | Cinese (semplificato e tradizionale), coreano, francese, giapponese, italiano, norvegese, olandese, polacco, portoghese (Brasile e Portogallo), russo, spagnolo (America Latina e Spagna), svedese, tedesco, turco |
| Altre | Ceco, danese, finlandese, greco, slovacco, ucraino, ungherese |

Sono state fatte con la traduzione automatica, quindi hanno bisogno dell'occhio di un madrelingua: le correzioni sono molto gradite (vedi [Creare una traduzione](#making-a-translation)).

## Quale lingua viene mostrata { #which-language-is-shown }

**Lingua** nelle impostazioni, e nella schermata di benvenuto, la sceglie. **Come la console**, il valore predefinito, la sceglie come fanno le app della console stessa:

1. La lingua delle impostazioni internazionali della console, per Svezia e Norvegia, e per i paesi nella cui lingua la console non ha menu: svedese, norvegese, danese, finlandese, greco, ungherese, slovacco o ceco quando la console è impostata su Svezia, Norvegia, Danimarca, Finlandia, Grecia, Ungheria, Slovacchia o Repubblica Ceca, qualunque sia la sua lingua. La console non ha l'Ucraina, quindi l'ucraino si sceglie in Lingua, nelle impostazioni.
2. La lingua della console con il suo paese, come `pt-br` per il portoghese in Brasile, poi la lingua da sola (`pt`).
3. L'inglese, quando non c'è una traduzione per nessuna di queste.

Scegliere un'altra lingua riavvia Silverdash360 in quella lingua. La lingua scelta viene conservata con le altre impostazioni; una traduzione che non c'è più ricade su quella della console.

## Creare una traduzione { #making-a-translation }

Le stringhe sono in [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` è l'inglese. Una traduzione è una sua copia con il nome della sua lingua:

1. Copia `Strings.resx` in `Strings.<code>.resx`, come `Strings.fi.resx`. Il codice è quello della lingua, in minuscolo: `fi`, `de`, `pt-br`. Silverdash360 cerca questi:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Un altro va aggiunto a `Known` in `src/Silverdash360/Core/Languages.cs`.

2. Traduci ogni `<value>`, e lascia i `name` come sono. Il `<comment>` di ogni stringa dice dove compare, quando non è ovvio. Le stringhe che ometti vengono mostrate in inglese, quindi una traduzione si può fare una parte alla volta.
3. `Language.Name` è il nome della lingua nella lingua stessa, come lo mostra l'elenco delle lingue: `suomi`, `Deutsch` (con la maiuscola solo dove la lingua la usa).

### Varianti regionali { #regional-variants }

Dove una lingua cambia da un paese all'altro, un file contiene la lingua completa e un altro, con il nome del suo paese, contiene solo ciò che quel paese dice diversamente. Ogni stringa del file del paese ha la precedenza su quella della lingua, e quella della lingua sull'inglese:

| File | |
|---|---|
| `Strings.es.resx` | Lo spagnolo, come lo scrive l'America Latina |
| `Strings.es-es.resx` | Ciò che la Spagna dice diversamente: `vídeo` per `video` |
| `Strings.pt.resx` | Il portoghese, come lo scrive il Brasile |
| `Strings.pt-pt.resx` | Ciò che il Portogallo dice diversamente: `ecrã` per `tela`, `ficheiro` per `arquivo` |

Una console impostata su un paese sceglie il suo file, quindi una console spagnola in Spagna mostra `es-es` sopra `es`, e una in Messico o in Argentina `es`. Il `Language.Name` di ogni file indica la sua variante, come le mostra l'elenco delle lingue: `español (España)`, `español (Latinoamérica)`. Metti nel file di un paese solo le stringhe che differiscono, e il suo `Language.Name`; `tools/strings.py check` dice quante ne ha di proprie.

Cosa lasciare com'è:

- `{0}`, `{1}` e così via, i valori inseriti: un nome, una dimensione, un numero. Possono spostarsi all'interno della frase.
- Nelle legende dei pulsanti in fondo a una pagina (`A select   B back`), i nomi dei pulsanti: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` e `BACK`, e `LEFT`, `RIGHT`, `UP` e `DOWN`, che vengono disegnati come frecce. Dopo un tasto o un pulsante di un telecomando, vengono mostrati come quelli di quel dispositivo. Ogni voce inizia con i suoi pulsanti, e tre spazi separano le voci: `A valitse   B takaisin`. Una frase che nomina un pulsante (`Press A to ...`) mantiene il nome una volta, come parola a sé, per lo stesso motivo.
- `Controls.Keyboard.Letters` sono i tasti della tastiera di ricerca, in ordine, dieci per riga: le lettere della tua lingua, poi le cifre, come `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` per il finlandese o lo svedese. La ricerca ignora gli accenti, quindi le lettere semplici trovano anche i nomi accentati, e Y nella pagina di ricerca apre la tastiera della console stessa per tutto il resto.
- `Format.Date` e `Format.DateTime` sono il modo in cui si scrive una data, nel formato personalizzato di .NET: `dd.MM.yyyy` e `dd.MM.yyyy HH:mm` per il finlandese. Lascia le lettere delle parti (`dd`, `MM`, `yyyy`, `HH`, `mm`) e cambia l'ordine e ciò che c'è tra loro.

Una stringa per un numero ha una chiave per ogni forma che il numero prende: `.One` e `.Other` in inglese (`{0} title`, `{0} titles`). Una lingua può averne altre:

| Lingua | Forme |
|---|---|
| La maggior parte, come tedesco, finlandese, svedese, spagnolo, portoghese europeo | `.One` (1), `.Other` |
| Francese, portoghese brasiliano | `.One` (0 e 1), `.Other` |
| Giapponese, coreano, cinese, turco | Solo `.Other` |
| Polacco | `.One` (1), `.Few` (da 2 a 4, da 22 a 24...), `.Many` (il resto) |
| Russo, ucraino | `.One` (1, 21, 31...), `.Few` (da 2 a 4, da 22 a 24...), `.Many` (il resto) |
| Ceco, slovacco | `.One` (1), `.Few` (da 2 a 4), `.Other` |

Aggiungi le forme di cui ha bisogno la tua lingua, come `Shelf.Titles.Few`; una che non ha usa `.Other`.

## Provarla { #trying-it }

Senza compilare, `tools/strings.py` crea il file che Silverdash360 legge:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Copia lo `Strings.fi.resources` che scrive nella cartella di Silverdash360 sulla console, accanto a `default.xex` (via FTP, per esempio), riavvia Silverdash360 e scegli la lingua in Impostazioni > **Lingua**.

Una build mette da sola ogni traduzione nel pacchetto, e le release le contengono, quindi anche un aggiornamento le porta.

Controlla una traduzione prima di inviarla:

```
python tools/strings.py check
```

Dice quando una traduzione ha una chiave che l'inglese non ha, o una stringa con `{0}` diversi da quelli dell'inglese, e quante stringhe sono ancora in inglese. Per gli sviluppatori, controlla anche che ogni chiave usata dal codice sia in `Strings.resx`, e che ognuna di quelle sia usata.

Invia una traduzione come pull request (vedi [Contribuire](contributing.md)), o allegala a una issue.

## Verificare che tutto sia tradotto { #testing-that-everything-is-translated }

`tools/strings.py pseudo` scrive una lingua di prova, `qps`: ogni stringa in inglese, tra parentesi, con gli accenti. Un testo che compare senza di essi in una pagina non è stato spostato nelle stringhe. Dopo una build:

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

la scrive nel pacchetto, così `tools\deploy.py` la porta con sé; scegli **Pseudo [qps]** in Impostazioni > **Lingua**. Il `lang.state` del server di debug dice quale lingua viene mostrata e quante stringhe ha, e `lang.pick <code>` ne sceglie una per il prossimo avvio.

## Revisionare una traduzione { #reviewing-a-translation }

Scorri le pagine nella lingua, su una console o in xenia, cercando il testo che non ci sta: più largo dello spazio che ha, quindi tagliato al bordo. Le impostazioni, le legende dei pulsanti e i pulsanti hanno meno spazio di tutti. Accorcia una stringa del genere. `tools/screenshot.py` salva come PNG ciò che c'è sullo schermo, da una dashboard con il server di debug attivo:

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Cinese, giapponese e coreano { #chinese-japanese-and-korean }

Silverdash360 ha i suoi font, tutti sotto la SIL Open Font License, in `src/Silverdash360/Assets/Fonts/Avalonia`: Noto Sans per gli alfabeti latino, greco e cirillico, e Noto Sans SC, TC, JP e KR per il cinese semplificato e tradizionale, il giapponese e il coreano. Sono ridotti ai caratteri usati dalle loro stringhe e a quelli più comuni di ogni lingua, per i nomi dei giochi. Quando nelle stringhe compaiono caratteri nuovi, ricreali dai font di [Google Fonts](https://github.com/google/fonts) elencati da `tools/avalonia_fonts.py`, in una cartella a parte:

```
python tools/avalonia_fonts.py <folder>
```

`tools/strings.py check` dice quando una stringa ha un carattere che i font non hanno.

## Tradurre la documentazione { #translating-the-docs }

Anche queste pagine possono essere in altre lingue: la traduzione di una pagina sta accanto a essa, con il nome della sua lingua, come `docs/install.es.md` è `docs/install.md` in spagnolo, pubblicata in `/es/install/`. Tutte le pagine tranne Il negozio e Su un PC sono in tutte le lingue in cui è l'app, con lo spagnolo e il portoghese come una lingua ciascuno (il cinese qui è `zh_TW` e `zh_CN`: il tema del sito accetta solo lettere e `_` nel nome di una lingua). Mantieni i link di una pagina tradotta come quelli della pagina inglese (`install.md`, `images/home.webp`): portano alla pagina nella stessa lingua dove c'è, e alla pagina inglese dove non c'è. Chiama ciò che c'è sullo schermo come lo chiama la traduzione dell'app. Una lingua che il sito non ha ancora va aggiunta ai `languages` del plugin `i18n` in `mkdocs.yml`, con i nomi della sua navigazione, e le parole del tema (Search docs, Previous, Next...) a `tools/docs_theme_words.json` per una lingua in cui il tema non le ha tutte.

Le schermate di una pagina tradotta sono nella sua lingua: `images/home.es.webp` al posto di `images/home.webp`. `tools/docs_screenshots.py` le cattura da una dashboard in esecuzione con il server di debug attivo, con la [raccolta di prova](development.md#the-test-library) sugli scaffali:

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
