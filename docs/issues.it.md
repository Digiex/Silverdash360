# Problemi e idee { #problems-and-ideas }

I problemi e le richieste di funzioni vanno su [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), dove vengono seguiti finché non sono risolti o realizzati. Serve un account GitHub, che è gratuito. Per domande e discussioni su Silverdash360, c'è il [thread di Silverdash360 su Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Prima di aprirne una, scorri le [issue aperte](https://github.com/Digiex/Silverdash360/issues) nel caso ci sia già. Un 👍 su una issue dice che anche tu la vorresti, e un commento può aggiungere cosa c'è di diverso nel tuo caso.

## Segnalare un problema { #reporting-a-problem }

Consulta prima [Risoluzione dei problemi](troubleshooting.md). Se non è lì, [segnala il problema](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Il modulo chiede:

- **Cosa è successo**, e cosa ti aspettavi invece.
- **Come farlo succedere**: la sezione, la pagina o il titolo, e i pulsanti che hai premuto.
- **La versione**: **Versione** nelle impostazioni, come `1.0.0, build 700 (commit 3c4fe74)`, e se è iniziato dopo un aggiornamento dalla 0.5.0 o precedente. Conviene prima aggiornare all'[ultima versione](updating.md), nel caso sia già risolto.
- **La console**: **Versione del sistema** nelle impostazioni, e se è una console retail (RGH, JTAG), un kit di sviluppo o l'emulatore xenia.
- **Lo stile della dashboard e i plugin** che hai, se ce ne sono: entrambi sono nelle impostazioni. Aiuta molto sapere se succede ancora senza di essi: vedi [Risoluzione dei problemi](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Il log**, se puoi: `Data\Logs\silverdash.log.last` nella cartella di Silverdash360, dell'esecuzione andata male, o `silverdash.log` mentre è ancora in esecuzione. Se Silverdash360 si è chiusa da sola o non si avvia, aggiungi `default.log` (o `default.log.last`, dell'esecuzione precedente), accanto a `default.xex`, e una foto del messaggio mostrato dalla console, se c'era. Copiali con il [server FTP](settings.md#ftp-server) e trascinali nel modulo. Contengono il tuo gamertag e i nomi dei tuoi giochi e delle tue app.

Anche una schermata o una foto dello schermo è utile.

## Chiedere una funzione { #asking-for-a-feature }

[Richiedi una funzione](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): cosa vorresti che Silverdash360 facesse, e in cosa ti aiuterebbe. È utile sapere come lo fa Xbox Dashboard o un'altra dashboard.

Per correggerlo o realizzarlo da solo, vedi [Contribuire](contributing.md): le pull request sono benvenute.
