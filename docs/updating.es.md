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

Sin la consola conectada a internet, o para mantener al día una copia de Silverdash360 en una PC, actualice el paquete base en una PC y cópielo a la consola. No todas las versiones traen un paquete base nuevo, así que un paquete base recién descargado también necesita actualizarse.

Automáticamente, con los scripts del paquete base: junto a su carpeta `Silverdash360` están `install_updates.cmd` e `install_updates.command`, que descargan la última versión de GitHub, la comprueban y colocan sus archivos en la carpeta.

- **Windows 10 o posterior**: haga doble clic en `install_updates.cmd`.
- **macOS 12 o posterior**: haga doble clic en `install_updates.command`. Si macOS indica que no puede comprobar si contiene software malicioso, haga clic derecho en él, elija **Abrir** y luego **Abrir** otra vez; o ejecute `bash install_updates.command` en Terminal.

O a mano:

1. Descargue el zip de la [última versión](https://github.com/Digiex/Silverdash360/releases/latest) en GitHub, como `Silverdash360-0.5.0.zip`.
2. Extraiga todo su contenido en la carpeta `Silverdash360`, reemplazando los archivos que haya. Puede omitir `LICENSE.md`, `INSTALL.txt` y `NativeImage.txt`.

Luego copie la carpeta `Silverdash360` a la consola sobre la anterior, reemplazando sus archivos. Su configuración y su biblioteca, en su carpeta `Data`, no cambian. Los archivos del runtime son los mismos en todos los paquetes base, así que un paquete base antiguo actualizado de esta forma sirve igual que uno nuevo.

Si instaló Silverdash360 sobre un runtime que creó usted mismo en lugar del paquete base, y no es el mismo que indica `NativeImage.txt`, deje fuera `Silverdash360.ni.dll`: Silverdash360 no se inicia con ella sobre otro runtime. Los scripts la dejan fuera automáticamente.

La versión 0.1.0 no busca actualizaciones, así que la actualización desde ella a la 0.1.1 o posterior se hace a mano una vez.

## Qué versión tiene

**Versión** en configuración la muestra, por ejemplo `0.1.1, compilación 50 (commit 80c3ccc)`.
