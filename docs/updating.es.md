# Actualización

Silverdash360 busca una nueva versión en GitHub unos segundos después de iniciarse, cuando deja de usar el control por un momento. Necesita que la consola esté conectada a Internet; no necesita Xbox LIVE.

Cuando hay una nueva versión, muestra sus novedades y pregunta:

| Opción | |
|---|---|
| **Actualizar ahora** | Descarga la nueva versión, la instala y la inicia. Tarda unos segundos. |
| **Más tarde** (o B) | Vuelve a preguntar la próxima vez que se inicie Silverdash360. |
| **Omitir esta versión** | No vuelve a preguntar por esta versión. Las más recientes se ofrecen como siempre. |

**Buscar actualizaciones** en configuración busca en cualquier momento, y también ofrece una versión que haya omitido.

## Cómo se instala una actualización

Antes de cambiar nada, la actualización se comprueba con la versión publicada en GitHub: su tamaño y su SHA-256 deben coincidir. Luego Silverdash360 coloca cada archivo nuevo junto al que reemplaza, los intercambia y se reinicia. La imagen nativa de la versión, `Silverdash360.ni.dll` (el código de Silverdash360 compilado con [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), que se ejecuta mucho más rápido), solo se instala cuando la consola tiene el runtime para el que se compiló, el del paquete base; si no, Silverdash360 la deja fuera y se ejecuta sin ella, más lento. Si falla un paso, se restauran los archivos anteriores y sigue como estaba. Su configuración y su biblioteca en la carpeta `Data` no cambian.

## Actualizar a mano

En una PC, `install_updates.cmd` (Windows) o `install_updates.command` (macOS) del paquete base coloca la última versión en su carpeta `Silverdash360`, para copiarla a la consola: consulte [Agregar la última actualización](install.md#2-agregar-la-ultima-actualizacion). A mano, descargue el zip de la [última versión](https://github.com/Digiex/Silverdash360/releases/latest) y copie su contenido sobre los archivos de la carpeta de Silverdash360 en la consola, reemplazándolos. Los archivos del runtime no cambian. Si instaló Silverdash360 sobre un runtime que creó usted mismo en lugar del paquete base, y no es el mismo que indica `NativeImage.txt`, deje fuera `Silverdash360.ni.dll`: Silverdash360 no se inicia con ella sobre otro runtime.

La versión 0.1.0 no busca actualizaciones, así que la actualización desde ella a la 0.1.1 o posterior se hace a mano una vez.

## Qué versión tiene

**Versión** en configuración la muestra, por ejemplo `0.1.1, compilación 50 (commit 80c3ccc)`.
