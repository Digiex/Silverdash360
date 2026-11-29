# Solución de problemas { #troubleshooting }

## No se inicia, o vuelve al panel de la consola { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Compruebe que la carpeta tiene todo lo del paquete base (`default.xex`, `xcoreclr.dll`, `agcore.dll` y el resto) y encima los archivos de la actualización (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Consulte [Instalación](install.md).
- Un runtime que creó usted mismo tiene que venir de Plex v0.0.0.7: consulte [El runtime](development.md#the-runtime).
- La consola tiene que ejecutar homebrew.

## Falta un juego o una aplicación { #a-game-or-app-is-missing }

- Los estantes solo muestran los títulos instalados. BACK en el estante, **Mostrar**, **Todo** muestra también el resto.
- **Actualizar biblioteca** en configuración vuelve a leer todos los paquetes.
- El homebrew se busca en las carpetas `Apps` y `Games` de `Hdd1` y de `Usb0` a `Usb2`, una carpeta para cada uno con un `default.xex` dentro. La carpeta de una aplicación en `Apps` sin él necesita un `.xex` con el nombre de la carpeta (`Aurora\Aurora.xex`), o un solo `.xex`.

## Falta un complemento, una partida guardada o un video descargado { #an-add-on-save-or-downloaded-video-is-missing }

Al iniciarse solo se buscan juegos, aplicaciones y temas nuevos. Los complementos, las actualizaciones y las partidas guardadas de un título se vuelven a leer cuando abre su página; **Actualizar biblioteca** en configuración lo lee todo, también los videos descargados.

## Faltan las carátulas o el tema { #the-box-art-or-the-theme-is-missing }

- Las carátulas vienen de x360db, o si no del Xbox Marketplace, la primera vez que se muestra un título, así que la consola necesita Internet una vez. Un título que no está en ninguno recibe una portada de su tipo.
- El tema en uso se guarda, así que aparece al instante al iniciarse. La primera vez, o después de elegir otro, aparece en cuanto se encuentra su paquete.
- Cada perfil tiene su propio tema, y también cuando no hay nadie con sesión iniciada: consulte [Temas](settings.md#themes).

## Un video no se reproduce { #a-video-doesnt-play }

Consulte [Multimedia](media.md#formats) para ver los formatos que reproduce la consola. Los archivos MKV y AVI aparecen, pero no se pueden reproducir.

## No aparece un servidor multimedia { #a-media-server-isnt-listed }

Consulte [Servidores multimedia](media.md#media-servers).

## Empezar desde cero { #starting-afresh }

Silverdash360 guarda su configuración, la biblioteca que leyó, las carátulas y sus registros en la carpeta `Data` junto a su `default.xex`. Elimine la carpeta, o un archivo dentro de ella, para empezar sin él:

| En `Data` | |
|---|---|
| `settings.txt` | Las opciones de sus estantes y el resto de la configuración |
| `library.bin` | Los juegos, las aplicaciones y los demás paquetes de la consola que leyó, los mismos para todos los perfiles, para que se inicie rápido |
| `Profiles` | Los paquetes propios de cada perfil, como sus partidas guardadas y sus temas, un archivo por perfil |
| `ThemeChoice` | El tema que eligió cada perfil, y el de cuando no hay nadie con sesión iniciada |
| `CurrentTheme` | El tema en uso de cada perfil, para que aparezca al instante |
| `CustomTheme` | Los temas creados en el editor de temas, los de cada perfil y el de cuando no hay nadie con sesión iniciada |
| `SavedThemes` | Los temas guardados con **Guardar como...**, para todos |
| `Art` | Las carátulas y los detalles de la tienda que descargó |
| `Logs` | Lo que hizo: `silverdash.log` para esta ejecución, `silverdash.log.last` para la anterior |

Cuando nada de esto ayuda, [notifique el problema](issues.md#reporting-a-problem) en GitHub; ayuda `Logs\silverdash.log.last` de la ejecución que falló.
