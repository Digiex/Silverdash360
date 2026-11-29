# Contribuire { #contributing }

I contributi sono benvenuti: correzioni, funzioni, documentazione, test sulla tua console e buone segnalazioni di bug. Le pull request vanno su [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Come aiutare { #ways-to-help }

- **Segnala problemi e idee** su [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): vedi [Problemi e idee](issues.md).
- **Fai test sulla tua console**, soprattutto con una raccolta grande, unità USB, server multimediali o temi che altri potrebbero non avere, e di' cosa funziona e cosa no.
- **Traducila** nella tua lingua: vedi [Traduzione](translating.md).
- **Migliora la documentazione**: ogni pagina qui ha un link di modifica al suo file nella cartella `docs`.
- **Correggi qualcosa o aggiungi una funzione** con una pull request.

## Prima di iniziare { #before-you-start }

Per una piccola correzione basta una pull request. Per una nuova funzione o una modifica più grande, apri prima una [issue](https://github.com/Digiex/Silverdash360/issues), o commenta una già aperta, così possiamo metterci d'accordo su come dovrebbe funzionare prima che tu ci dedichi del tempo. Le issue con l'etichetta [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) e [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) sono un buon punto di partenza.

## Fare una modifica { #making-a-change }

1. Fai un fork del repository e crea un branch da `master`.
2. Prepara la build: esegui `.\tools\Configure.ps1`, che trova o clona l'SDK [Silverlight360](https://github.com/Digiex/Silverlight360) e lo configura, e crea un runtime da solo (vedi [Sviluppo](development.md#building) e [Il runtime](development.md#the-runtime)).
3. Fai la modifica, nello stile del codice che la circonda.
4. Provala su una console che esegue homebrew, o in [xenia-edge](development.md#running-in-xenia-edge): una build Debug, `tools\deploy.py` per metterla sulla console, e i test in `tests` (vedi [Server di debug e test](development.md#debug-server-and-tests)).
5. Aggiorna la documentazione in `docs` quando cambi ciò che gli utenti vedono o fanno.
6. Apri una pull request verso `master`.

## Pull request { #pull-requests }

- Limita ognuna a una sola modifica, così è facile da revisionare; una correzione e una funzione non correlata sono due pull request.
- Di' cosa cambia e perché, quale issue risolve (`Fixes #12`), e come l'hai provata: su quale console o in xenia, e quali suite di test sono passate.
- Le schermate aiutano per tutto ciò che si vede sullo schermo: `tools\screenshot.py` le cattura da una build Debug in esecuzione (vedi il [README dei test](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- I messaggi di commit dicono cosa fa la modifica, in una prima riga breve, come "Keep a theme pick for each profile".
- Deve compilare con `tools\Build.ps1 -Release` senza nuovi avvisi.

## Cosa non può entrare { #what-cant-go-in }

- **Il runtime e i file dell'app donatrice**: `default.xex`, `xcoreclr.dll`, gli assembly del framework e qualsiasi altra cosa dell'app Plex o di Microsoft. Non spetta a Digiex distribuirli, quindi non entrano mai nel repository né in una release su GitHub.
- **Codice o file dell'SDK di Xbox 360** o di progetti altrui le cui licenze non lo permettono.
- **Qualsiasi cosa presa dal firmware di una console**, come i file della sua dashboard: Silverdash360 li legge invece sulla console.

## Licenza { #license }

Silverdash360 è distribuita con la [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) con una condizione aggiuntiva. Aprendo una pull request, accetti che il tuo contributo sia distribuito alle stesse condizioni.

## Domande { #questions }

Chiedi nel [thread di Silverdash360 su Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), o nella issue su cui stai lavorando.
