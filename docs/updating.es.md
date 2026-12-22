# Actualización { #updating }

Silverdash360 busca una nueva versión en GitHub unos segundos después de iniciarse, cuando deja de usar el control por un momento. Necesita que la consola esté conectada a Internet; no necesita Xbox LIVE.

Cuando hay una nueva versión, muestra sus novedades y pregunta:

| Opción | |
|---|---|
| **Actualizar ahora** | Descarga la nueva versión, la instala y la inicia. |
| **Más tarde** (o B) | Vuelve a preguntar la próxima vez que se inicie Silverdash360. |
| **Omitir esta versión** | No vuelve a preguntar por esta versión. Las más recientes se ofrecen como siempre. |

**Buscar actualizaciones** en configuración busca en cualquier momento, y también ofrece una versión que haya omitido.

## Cómo se instala una actualización { #how-an-update-installs }

Silverdash360 descarga el `Silverdash360-Xbox360-<version>.zip` de la versión y, antes de cambiar nada, lo comprueba con la versión publicada en GitHub: su tamaño y su SHA-256 deben coincidir. Luego coloca cada archivo nuevo junto al que reemplaza, los intercambia y se reinicia. El zip es Silverdash360 completo, incluidos el runtime sobre el que se ejecuta y su código compilado, así que todas las partes se reemplazan a la vez. Si falla un paso, se restauran los archivos anteriores y sigue como estaba. Su configuración y su biblioteca en la carpeta `Data` no cambian.

Los archivos que reemplaza, y las bibliotecas de código que la nueva versión ya no usa, van a una carpeta `bak` junto a `default.xex`. Conserva la versión que tenía hasta la siguiente actualización, así que puede [volver a ella](troubleshooting.md#going-back-to-the-version-before). Puede eliminarla.

## Desde la 0.5.0 o anterior { #from-050-or-older }

Las versiones hasta la 0.5.0 se ejecutan sobre Silverlight. Su actualizador no puede instalar la nueva versión directamente, así que lo hace en dos pasos, ambos automáticos:

1. La versión antigua ofrece la actualización como siempre. **Actualizar ahora** instala el `AutoUpdate.zip` de la versión publicada, una última versión Silverlight (0.5.2) cuya única función es pasar a la nueva, y la inicia.
2. Unos segundos después de que aparece el hub, la 0.5.2 descarga `Silverdash360-Xbox360-<version>.zip`, lo instala sin preguntar e inicia la nueva versión. Tarda uno o dos minutos, más desde una unidad USB.

Si ya tiene la 0.5.1, esta no puede descargar la nueva versión: [actualice a mano](#updating-by-hand). Su configuración se conserva.

No toque la consola hasta que se inicie la nueva versión. Si algo sale mal, por ejemplo si se cae la red, la 0.5.2 lo indica y sigue funcionando. La próxima vez que se inicia, muestra la pantalla de actualización, y allí **Actualizar ahora** lo vuelve a intentar. Si Silverdash360 se cierra durante el cambio en lugar de reiniciarse, inícielo usted: continúa desde donde estaba.

Si la pantalla se queda en negro o congelada más de dos minutos cuando una versión inicia la siguiente, apague la consola y vuelva a encenderla; el cambio continúa solo. Se ha visto en consolas que inician Silverdash360 con DashLaunch y cargan un plugin de stealth (Proto).

Su configuración, su biblioteca y sus temas se conservan. La versión antigua, incluido su runtime, queda en la carpeta `bak`. La pantalla de bienvenida aparece una vez más, con las opciones que son nuevas.

## Actualizar a mano { #updating-by-hand }

Sin la consola conectada a Internet, actualice con una PC y copie los archivos a la consola:

1. Descargue `Silverdash360-Xbox360-<version>.zip` de la [última versión](https://github.com/Digiex/Silverdash360/releases/latest) en GitHub.
2. Extráigalo y copie sus archivos sobre la carpeta `Silverdash360` de la consola, reemplazando los archivos que haya.

Su configuración y su biblioteca, en su carpeta `Data`, no cambian. Esto funciona desde cualquier versión anterior, también las de Silverlight.

Los scripts `install_updates.cmd` e `install_updates.command` del antiguo paquete base también siguen funcionando: toman el `Silverdash360-<version>.zip` de la versión, que tiene los mismos archivos.

## Qué versión tiene { #which-version-you-have }

**Versión** en configuración la muestra, por ejemplo `1.0.0, compilación 120 (commit 7e1b3a3)`.
