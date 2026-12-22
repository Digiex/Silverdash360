# Solución de problemas { #troubleshooting }

## No se inicia, o vuelve al panel de la consola { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Compruebe que la carpeta tiene todos los archivos de `Silverdash360-Xbox360-<version>.zip`, como `default.xex`, `Silverdash360.dll`, los archivos que terminan en `.ni.dll` y las carpetas `Fonts` y `ssl`. Volver a copiar todo el contenido del zip sobre la carpeta corrige que falte un archivo. Consulte [Instalación](install.md).
- La consola tiene que ejecutar homebrew.
- Si se iniciaba antes de que agregara un plugin o cambiara el estilo del panel, consulte la sección siguiente. Si solo no muestra nada, consulte [Sin imagen](#no-picture-after-changing-the-display-mode).
- `default.log`, junto a `default.xex`, indica hasta dónde llegó: consulte [Registros](#logs).

## Dejó de iniciarse después de un plugin o un estilo del panel { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Ponga un archivo vacío con uno de estos nombres junto a `default.xex`, por FTP o en una PC, y vuelva a iniciarlo:

| Archivo | |
|---|---|
| `plugins-off` | Se inicia sin ningún plugin |
| `shell-hub` | Se inicia con el hub propio de Silverdash360, diga lo que diga **Estilo del panel** |

Luego desactive el plugin o elija otro estilo en configuración, o quite el plugin en la tienda, y elimine el archivo. Hasta que lo elimine, todos los inicios se hacen sin ellos.

Los nombres no llevan extensión: Windows puede agregar `.txt` a un archivo nuevo, así que active **Extensiones de nombre de archivo** en el Explorador para verla.

## Se inicia dos veces después de agregar un plugin { #it-starts-twice-after-adding-a-plugin }

Los plugins y los estilos del panel nuevos y actualizados se compilan para la consola la primera vez que se usan. Silverdash360 indica cuáles, los compila todos y se reinicia solo. Deje la consola encendida hasta que termine. Ocurre una vez por cada versión de un plugin, y una vez para todos después de actualizar el propio Silverdash360.

Cada uno se intenta como máximo dos veces. Uno que no se puede compilar funciona igual, pero más lento.

## Sin imagen después de cambiar el modo de pantalla { #no-picture-after-changing-the-display-mode }

Una resolución nueva vuelve a la anterior después de 10 segundos a menos que usted diga que la ve, así que primero espere.

Un modo que conservó se usa en todos los inicios de Silverdash360, también después de llevar la consola a otro televisor. Si ese televisor no puede mostrarlo, la imagen desaparece cuando se inicia Silverdash360 y vuelve en otras aplicaciones. Elimine `display-mode.txt` de su carpeta `Data` para volver a la configuración propia de la consola. Con el [servidor de depuración](settings.md#debug-server) activado, `display.clear` hace lo mismo desde una PC.

## Falta un juego o una aplicación { #a-game-or-app-is-missing }

- Los estantes solo muestran los títulos instalados. BACK en el estante, **Mostrar**, **Todo** muestra también el resto.
- **Actualizar biblioteca** en configuración vuelve a leer todos los paquetes.
- El homebrew se busca en las carpetas `Apps` y `Games` de `Hdd1` y de `Usb0` a `Usb2`, una carpeta para cada uno con un `default.xex` dentro. La carpeta de una aplicación en `Apps` sin él necesita un `.xex` con el nombre de la carpeta (`Aurora\Aurora.xex`), o un solo `.xex`.

## Falta un complemento, una partida guardada o un video descargado { #an-add-on-save-or-downloaded-video-is-missing }

Al iniciarse solo se buscan juegos, aplicaciones y temas nuevos. Los complementos, las actualizaciones y las partidas guardadas de un título se vuelven a leer cuando abre su página; **Actualizar biblioteca** en configuración lo lee todo, también los videos descargados.

## No se cargan las carátulas, la tienda ni las actualizaciones { #art-the-store-or-updates-dont-load }

- Compruebe la fecha y la hora de la consola. Las conexiones seguras se rechazan cuando el reloj está desfasado por años, lo que ocurre cuando una consola ha estado sin corriente. **Ajustar el reloj desde Internet** en configuración, activado de forma predeterminada, lo ajusta cuando es anterior a su versión de Silverdash360; un reloj equivocado que va más adelante que eso no se detecta, así que ajústelo en la configuración de la consola.
- La consola tiene que estar conectada a Internet. No necesita Xbox LIVE, y Xbox LIVE puede seguir bloqueado.

## Faltan las carátulas o el tema { #the-box-art-or-the-theme-is-missing }

- Las carátulas vienen de x360db, o si no del Xbox Marketplace, la primera vez que se muestra un título, así que la consola necesita Internet una vez. Un título que no está en ninguno recibe una portada de su tipo.
- El tema en uso se guarda, así que aparece al instante al iniciarse. La primera vez, o después de elegir otro, aparece en cuanto se encuentra su paquete.
- Cada perfil tiene su propio tema, y también cuando no hay nadie con sesión iniciada: consulte [Temas](settings.md#themes).

## Un video no se reproduce { #a-video-doesnt-play }

- **Este vídeo está protegido contra copia**: algunos videos comprados en Xbox LIVE están cifrados, y solo el panel propio de la consola puede reproducirlos.
- Consulte [Multimedia](media.md#formats) para ver los formatos. Un archivo que aparece atenuado está en uno que Silverdash360 no puede reproducir, como RealMedia.
- La consola decodifica el video sin ayuda de su chip gráfico, así que los archivos 1080p con una tasa de bits alta pueden entrecortarse. Una versión 720p del archivo se reproduce con más fluidez.

## No aparece un servidor multimedia { #a-media-server-isnt-listed }

Consulte [Servidores multimedia](media.md#media-servers).

## Empezar desde cero { #starting-afresh }

Silverdash360 guarda su configuración, la biblioteca que leyó, las carátulas y sus registros en la carpeta `Data` junto a su `default.xex`. Elimine la carpeta, o un archivo dentro de ella, para empezar sin él:

| En `Data` | |
|---|---|
| `settings.txt` | Las opciones de sus estantes y el resto de la configuración |
| `library.bin` | Los juegos, las aplicaciones y los demás paquetes de la consola que leyó, los mismos para todos los perfiles, para que se inicie rápido |
| `Profiles` | Los paquetes propios de cada perfil, como sus partidas guardadas y sus temas, un archivo por perfil |
| `recent.txt` | Lo último que jugó desde Silverdash360 |
| `Plugins` | Lo que guarda cada plugin, una carpeta por plugin |
| `store-index.json` | La lista de aplicaciones de la tienda, tal como se descargó por última vez |
| `display-mode.txt` | Un modo de pantalla que conservó y que la configuración propia de la consola no puede guardar |
| `ThemeChoice` | El tema que eligió cada perfil, y el de cuando no hay nadie con sesión iniciada |
| `CurrentTheme` | El tema en uso de cada perfil, para que aparezca al instante |
| `CustomTheme` | Los temas creados en el editor de temas, los de cada perfil y el de cuando no hay nadie con sesión iniciada |
| `SavedThemes` | Los temas guardados con **Guardar como...**, para todos |
| `Art` | Las carátulas y los detalles de la tienda que descargó |
| `Screenshots` | Las capturas de pantalla tomadas a través del servidor de depuración |
| `Logs` | Lo que hizo: consulte [Registros](#logs) |

## Registros { #logs }

- `Data\Logs\silverdash.log` es lo que Silverdash360 hizo en esta ejecución, y `silverdash.log.last` en la anterior. Se escriben sobre la marcha, así que un cierre inesperado los deja completos hasta ese punto.
- `default.log`, junto a `default.xex`, tiene las mismas líneas y las del propio runtime, desde antes de que Silverdash360 se esté ejecutando. Es el que hay que mirar cuando no se inicia. El de la ejecución anterior es `default.log.last`.
- Cuando Silverdash360 se cierra solo por un error, la consola muestra un mensaje con lo que falló, el código de salida y qué registro revisar: al instante, o la próxima vez que se inicia Silverdash360. Una foto del mensaje ayuda al notificar un problema. Algunos cierres inesperados no dejan ningún mensaje, solo el registro.

## Qué hay en la carpeta { #whats-in-the-folder }

La carpeta tiene Silverdash360 y todo aquello sobre lo que se ejecuta. Además de los archivos del zip, puede tener:

| En la carpeta | | Se puede eliminar |
|---|---|---|
| `Data` | Su configuración, su biblioteca y las carátulas: consulte [Empezar desde cero](#starting-afresh) | Sí, pero empieza desde cero |
| `bak` | La versión anterior a la última actualización: consulte [Volver a la versión anterior](#going-back-to-the-version-before) | Sí |
| `last-exit.txt` | Por qué se cerró sola la última ejecución, para el mensaje del siguiente inicio, que lo elimina | Sí |
| `default.log.last` | El `default.log` de la ejecución anterior | Sí |
| `_release` | Una actualización que se está descomprimiendo | Sí, mientras no haya una actualización en curso. Cada inicio la elimina |
| `_update` | Una compilación enviada por las herramientas de los desarrolladores | Sí |
| `aot` | Plugins compilados para esta consola | Sí. Se vuelven a compilar la próxima vez que se usan |
| `Plugins`, `Shells` | Plugins y estilos del panel | Solo para quitarlos. La tienda lo hace con los que instaló |

Conserve el resto: los archivos `.dll`, incluidos los `.ni.dll`, `Assets`, `Fonts`, `ssl` (los certificados con los que se comprueban las conexiones seguras), y `files.txt` y `ni.txt`, las listas por las que se guía una actualización.

## Volver a la versión anterior { #going-back-to-the-version-before }

Una actualización pone la versión que reemplaza en la carpeta `bak` junto a `default.xex`. Para volver a ella, por FTP desde una PC o con un administrador de archivos en la consola, mientras Silverdash360 no se está ejecutando:

1. En la carpeta `Silverdash360`, elimine `default.xex` y todos los archivos `.dll` que haya junto a él.
2. Copie todo lo que hay en `bak` a la carpeta `Silverdash360`, reemplazando los archivos que haya.
3. Inicie `default.xex`.

Su configuración en `Data` se conserva. `bak` guarda solo la última versión, hasta la siguiente actualización. Si actualiza copiando archivos desde una PC, allí solo quedan las bibliotecas de código sobrantes, así que copie primero la carpeta fuera de la consola si es posible que quiera volver.

### A la 0.5.0, la versión Silverlight { #going-back-to-050 }

Después de pasar de la 0.5.0 o anterior, `bak` contiene la 0.5.1, la última versión Silverlight, completa: los pasos de arriba la vuelven a iniciar. Ofrece la nueva versión en su pantalla de actualización, donde **Omitir esta versión** hace que deje de preguntar. Desaparece de `bak` tras la primera actualización de la propia versión nueva. Después de eso, copie el antiguo paquete base con el `Silverdash360-0.5.0.zip` de las [versiones publicadas](https://github.com/Digiex/Silverdash360/releases) en una carpeta aparte, no sobre la nueva versión.

## En xenia { #in-xenia }

El emulador xenia ejecuta Silverdash360 para echarle un vistazo, pero no todo funciona allí: no hay nadie con sesión iniciada, la tienda no tiene ninguna unidad donde instalar, el teclado de la consola no se abre y la página Pantalla de **Configuración del sistema** puede terminar la ejecución.

## Si sigue sin resolverse { #still-stuck }

Cuando nada de esto ayuda, [notifique el problema](issues.md#reporting-a-problem) en GitHub; ayuda `Logs\silverdash.log.last` de la ejecución que falló.
