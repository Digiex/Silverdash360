# Problemas e ideas { #problems-and-ideas }

Los problemas y las solicitudes de funciones van a [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), donde se les da seguimiento hasta que se corrigen o se hacen. Necesita una cuenta de GitHub, que es gratuita. Para preguntas y conversaciones sobre Silverdash360, está el [hilo de Silverdash360 en Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Antes de abrir uno, revise los [issues abiertos](https://github.com/Digiex/Silverdash360/issues) por si ya está allí. Un 👍 en un issue indica que usted también lo quiere, y un comentario puede agregar lo que es diferente en su caso.

## Notificar un problema { #reporting-a-problem }

Consulte primero [Solución de problemas](troubleshooting.md). Si no aparece allí, [notifique el problema](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). El formulario pide:

- **Qué pasó**, y qué esperaba en su lugar.
- **Cómo hacer que pase**: la sección, la página o el título, y los botones que presionó.
- **La versión**: **Versión** en configuración, como `1.0.0, compilación 700 (commit 3c4fe74)`, y si empezó después de una actualización desde la 0.5.0 o anterior. Vale la pena actualizar primero a la [última versión](updating.md), por si ya está corregido.
- **La consola**: **Versión del sistema** en configuración, y si es una consola retail (RGH, JTAG), un kit de desarrollo o el emulador xenia.
- **El estilo del panel y los plugins** que tiene, si los hay: ambos están en configuración. Ayuda mucho saber si sigue pasando sin ellos: consulte [Solución de problemas](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **El registro**, si puede: `Data\Logs\silverdash.log.last` en la carpeta de Silverdash360, de la ejecución que falló, o `silverdash.log` mientras todavía se está ejecutando. Si Silverdash360 se cerró solo o no se inicia, agregue `default.log` (o `default.log.last`, de la ejecución anterior), junto a `default.xex`, y una foto del mensaje que mostró la consola, si lo hizo. Cópielos con el [servidor FTP](settings.md#ftp-server) y arrástrelos al formulario. Contienen su gamertag y los nombres de sus juegos y aplicaciones.

Una captura de pantalla o una foto de la pantalla también ayuda.

## Solicitar una función { #asking-for-a-feature }

[Solicite una función](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): qué le gustaría que hiciera Silverdash360, y en qué le ayudaría. Es útil saber cómo lo hace la Interfaz Xbox u otro panel.

Para corregirlo o hacerlo usted mismo, consulte [Contribuir](contributing.md): las pull requests son bienvenidas.
