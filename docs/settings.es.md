# Configuración { #settings }

![Configuración](images/settings.webp)

| Opción | |
|---|---|
| **Tema** | Los fondos y los colores: consulte [Temas](#themes) |
| **Estilo del panel** | El hub propio de Silverdash360 u otro estilo instalado, aparece cuando hay alguno: consulte [Estilo del panel](#dashboard-style) |
| La configuración propia de los plugins | Como la del plugin Weather, para los plugins que la tienen |
| **Plugins** | Los plugins instalados, aparece cuando hay alguno: lo que agrega cada uno y su configuración, y un interruptor para desactivarlo. Consulte [La tienda](store.md) para obtenerlos |
| **Idioma** | El idioma en el que está Silverdash360: el de la consola, como lo eligen sus propias aplicaciones, u otro para el que haya una traducción. Silverdash360 se reinicia en el elegido: consulte [Traducción](translating.md#which-language-is-shown) |
| **Ajustar el reloj desde Internet** | Ajusta el reloj de la consola cuando está claramente equivocado: consulte [El reloj](#the-clock) |
| **Configuración del sistema** | La configuración propia de la consola, como la tiene la Interfaz Xbox: consulte [Configuración del sistema](#system-settings) |
| **Almacenamiento** | Todo lo almacenado, de mayor a menor |
| **Buscar** | Encontrar un juego o una aplicación |
| **Explorador de archivos** | Todos los archivos de las unidades de la consola |
| **Servidor FTP** | Las unidades de la consola por la red, activado o desactivado ahora: consulte [Servidor FTP](#ftp-server) |
| **Iniciar el servidor FTP con Silverdash** | Lo inicia cada vez que se inicia Silverdash360 |
| **Usuario FTP**, **Contraseña FTP** | Con lo que inician sesión los clientes FTP |
| **Pantalla de bienvenida** | La configuración básica, como en el primer inicio: consulte [Pantalla de bienvenida](#welcome-screen) |
| **Carpetas de búsqueda** | Más carpetas donde buscar juegos y aplicaciones, además de `Games` y `Apps` de cada unidad: consulte [Carpetas de búsqueda](#scan-folders) |
| **Actualizar biblioteca** | Vuelve a leer todos los paquetes, también complementos, partidas guardadas y videos, para cuando falta algo o está desactualizado |
| **Iniciar sesión** | Inicia sesión con un perfil |
| **Versión del sistema**, **Hora de la consola** | Las de la consola |
| **Se ejecuta como título**, **Se ejecuta desde** | El Id. de título con el que se ejecuta Silverdash360, y su carpeta |
| **Versión** | La versión, la compilación y el commit de Silverdash360. También indica cuando faltan algunos de los archivos de Silverdash360: en ese caso, vuelva a instalarlo |
| **Buscar actualizaciones** | Busca una nueva versión: consulte [Actualización](updating.md) |
| **Acerca de Silverdash360**, **Digiex**, **Creado con Xbox360ADK** | Dónde están en la web Silverdash360, sus creadores y el kit con el que está hecho |
| **Volver a la Interfaz Xbox** | Sale de Silverdash360 al panel propio de la consola, como hace **Xbox Dashboard** en aplicaciones, incluso cuando Silverdash360 es el panel predeterminado |
| **Servidor de depuración** | Para pruebas y desarrollo, desactivado a menos que usted lo active: consulte [Servidor de depuración](#debug-server). Con él activado, cualquier persona de su red puede controlar Silverdash360 |

## Configuración del sistema { #system-settings }

**Configuración del sistema** tiene la Configuración de la consola y la Configuración de red de la Interfaz Xbox, página por página en su orden, con sus opciones, y las cambia como lo hace ella:

| Página | Opciones |
|---|---|
| **Pantalla** | Configuración HDTV (o Resolución de pantalla), Formato de pantalla, Niveles de referencia (o Nivel negro), Configuración PAL, Espacio de color HDMI, Detección de pantalla, Protector de pantalla, TV 3D, Tamaño del televisor |
| **Audio** | Salida digital, Efectos de sonido, Sonido recopilación de datos |
| **Idioma y región** | Idioma, Configuración regional |
| **Reloj** | Fecha y hora, Formato de hora, Zona horaria, Horario de verano |
| **Inicio y apagado** | Inicio, Apagado automático, Descargas de fondo |
| **Inicio automático**, **Autodescargas**, **Control remoto** | Activado o desactivado, y qué controles remotos |
| **Información del sistema** | El número de serie y el Id. de la consola, las versiones y los códigos que pide el soporte técnico |
| **Nombre de la consola** | Xbox 360, Living Room, Family Room, Game Room, Bedroom, o un nombre propio (Personalizar...) |
| **Configuración de red** | Configurar red (Configuración IP, Configuración DNS, Inalámbrico, Configuración PPPoE, Configuración avanzada, Restaurar valores de fábrica), Probar conexión a Xbox Live, Estadísticas de red, y la dirección, la máscara, la puerta de enlace y los servidores DNS en uso |

Solo se muestra lo que tienen su cable, su televisor y su región, como en la Interfaz Xbox: la Configuración PAL, por ejemplo, solo en una consola PAL. Tamaño del televisor se muestra para un televisor que indica su tamaño; la Interfaz Xbox solo lo muestra para un TV 3D, ya que los juegos 3D lo usan. La mayoría de los cambios se aplican al instante.

- **Configuración HDTV** muestra lo que admite su pantalla, como lo hace la Interfaz Xbox: su mejor resolución primero como **Resolución óptima**, 480p, 720p, 1080i y 1080p (en gris cuando un televisor HDMI no las admite), y luego las demás que admite. Silverdash360 se reinicia en la elegida y pregunta si desea conservarla. Si no dice que sí en 10 segundos, como cuando el televisor no muestra nada, prueba la siguiente sincronización de la consola para esa resolución (HDMI, DVI y VGA), y cuando no hay ninguna, vuelve a la resolución anterior.
- **Configuración PAL**: también se conserva solo si dice que sí en 10 segundos.
- **Formato de pantalla**, **Niveles de referencia** y **Espacio de color HDMI**: Silverdash360 se reinicia para usarlos.
- **Detección de pantalla** y **TV 3D**: la consola se reinicia, en cuanto dice que sí a reiniciar ahora. Desactivar Detección de pantalla pasa a 640 x 480, formato de pantalla normal y estéreo digital, como lo hace la Interfaz Xbox.
- **Zona horaria** y **Horario de verano** mantienen el reloj en la misma hora local, a menos que Xbox Live ajuste el reloj; en ese caso tampoco se puede cambiar **Fecha y hora**.
- **Inicio**: desde el siguiente inicio. Un panel configurado con DashLaunch se inicia en lugar de la Interfaz Xbox.

- **Configuración de red**: **Listo** en cada página guarda su configuración, y la red la usa al instante. **Inalámbrico** muestra las redes encontradas, la más fuerte primero; elegir una pide su clave, y luego indica en 20 segundos si la consola se conectó a ella. La consola usa en su lugar un cable de red conectado, así que con uno conectado la red solo se guarda. **Probar conexión a Xbox Live** comprueba la red, Internet y Xbox Live. **Estadísticas de red** también, y luego mide la latencia y la pérdida de paquetes, las velocidades de subida y de descarga con los servidores de prueba de Xbox Live, y en inalámbrico la intensidad de la señal y la velocidad de Wi-Fi. Cada prueba tarda unos 10 segundos.

- **Información del sistema**: el **Restablecer configuración del sistema** oculto de la Interfaz Xbox también está aquí. En la página Información del sistema, presione la secuencia de botones de la Interfaz Xbox (LT, RT, X, Y, LB, RB); después de que diga que sí, la configuración de la consola vuelve a la de fábrica y la consola se reinicia. Sus juegos, perfiles y partidas guardadas se conservan.

Dispositivos conectados todavía no está aquí, ni las pruebas de PC y de Windows Media Center de la Configuración de red, las redes ad hoc ni los puentes inalámbricos.

## El reloj { #the-clock }

Una consola que ha estado sin corriente puede volver con el reloj desfasado por años, y entonces no funciona ninguna conexión segura: ni carátulas, ni tienda, ni actualizaciones. Con **Ajustar el reloj desde Internet** activado, como lo está a menos que usted lo desactive, Silverdash360 consulta un servidor de hora de Internet cuando el reloj es anterior a su versión de Silverdash360, y lo ajusta. En los demás casos no toca el reloj. La zona horaria y el horario de verano son los de la configuración propia de la consola.

Las horas y las fechas se escriben como lo hacen su idioma y su país, y el reloj del hub sigue el **Formato de hora** de la consola.

## Estilo del panel { #dashboard-style }

Un estilo del panel reemplaza todo el aspecto, con los mismos juegos, aplicaciones, contenido multimedia y configuración. **Estilo del panel** muestra los que hay en la carpeta de Silverdash360, y A en uno reinicia Silverdash360 con él. Un estilo nuevo se compila primero para la consola, lo que tarda un rato una sola vez. Si un estilo no se inicia, Silverdash360 muestra su propio hub, indica por qué y no vuelve a intentar ese estilo hasta que usted lo elija de nuevo o se actualice.

## Pantalla de bienvenida { #welcome-screen }

![Bienvenida](images/welcome.webp)

La pantalla de bienvenida, **Bienvenido a Silverdash360**, se abre en el primer inicio con la configuración básica: el idioma, ajustar el reloj desde Internet y si el servidor FTP se inicia con Silverdash360, con su usuario y su contraseña cuando lo hace. Se vuelve a abrir después de una actualización que agrega opciones básicas, con estas marcadas como **nuevo**: así ocurre después de pasar de la 0.5.0 o anterior. Continuar o B pasa a Silverdash360. **Pantalla de bienvenida** en configuración la abre en cualquier momento.

## Temas { #themes }

![Tema](images/theme.webp)

El tema sigue de forma predeterminada el del panel de la consola (**Igual que la Interfaz Xbox**), así que sus fondos lo acompañan. **Tema** muestra los temas integrados en el panel de la consola y los instalados en la consola; A usa uno. Cada perfil conserva el tema que eligió, y también cuando no hay nadie con sesión iniciada: al cerrar sesión se muestra el elegido sin nadie con sesión iniciada, o los colores propios de Silverdash360 si no se eligió ninguno. Los temas integrados (Spectrum, Day y Night) se leen de los archivos del propio panel de la consola, así que son los que tiene su versión del panel; el tema Xbox 360 del panel no está entre esos archivos, así que Silverdash360 muestra sus propios colores para él. Los cuatro fondos de un tema van a las secciones como iban a las blades del primer panel: el primero (el de Xbox Live) a inicio, aplicaciones y yo, el segundo a juegos, el tercero a multimedia y el cuarto (el de Sistema) a configuración. Sus colores van a los de Silverdash360. **Silverdash** son los colores propios de Silverdash360, sin fondo. **Blades (predeterminado)** y **Blades (Carbon)** son colores inspirados en los dos estilos del primer panel de Xbox 360, sin fondo; como hacían sus blades, cada sección tiene un color propio: yo es el naranja de Xbox Live, juegos verde, multimedia azul, aplicaciones el de la blade del Marketplace y configuración el de la blade de Sistema. Los temas de imágenes creados en la Interfaz Xbox a partir de sus propias imágenes también funcionan. Si el tema del panel para su perfil es un paquete de tema que ya no está instalado, como uno de un panel anterior, Silverdash360 muestra sus propios colores y configuración indica el nombre del tema que falta.

## Editor de temas { #theme-editor }

**Editar tema actual**, la primera fila de **Tema**, crea un tema propio, a partir del que se muestra:

![Editor de temas](images/theme-editor.webp)


- **Colores**: el énfasis, el texto secundario, los paneles, el panel seleccionado y los tres colores del fondo. A en uno abre una cuadrícula de colores; el panel adopta cada uno mientras se mueve, A lo conserva y B vuelve a poner el anterior.
- **Fondo 1 a 4**: para inicio, aplicaciones y yo, para juegos, para multimedia y para configuración, como los de un tema. Un fondo puede ser ninguno, una imagen JPEG o PNG en las unidades de la consola (de hasta 4 MB), o cualquier fondo de los temas integrados e instalados, que se muestra detrás de la lista mientras elige.
- **Guardar** lo convierte en el tema personalizado del perfil con sesión iniciada (o de cuando no hay sesión, si no la hay) y lo usa. **Guardar también para sin sesión** también lo conserva para cuando no hay nadie con sesión iniciada.
- **Guardar como...** pide un nombre y lo guarda en Silverdash360 para todos en la consola; aparece en **Tema** con ese nombre. X dos veces en un tema guardado allí lo elimina.

B sale sin guardar y vuelve a poner los colores. Una vez guardado, **Tema personalizado** en la lista de temas lo vuelve a elegir; aparece para un perfil que tiene uno, o para cuando no hay sesión iniciada si hay uno para ese caso.

## Almacenamiento { #storage }

![Almacenamiento](images/storage.webp)

Todo lo almacenado en la consola, de mayor a menor, por tipo: juegos, aplicaciones, complementos, actualizaciones de títulos, partidas guardadas y multimedia. LB y RB lo filtran. A abre el título al que pertenece un paquete. Los complementos y las partidas guardadas están como Silverdash360 los leyó por última vez: cuando abrió la página de su título, o en el último uso de **Actualizar biblioteca**.

## Explorador de archivos { #file-browser }

Todas las carpetas y todos los archivos de las unidades de la consola. A abre una carpeta, reproduce una canción, un video o una imagen, o inicia un `.xex`, o un `.xbe` de Xbox original en el emulador de la consola. Un paquete de contenido muestra su nombre y su imagen. Un `.xex` o un `.xbe` muestra el icono de su juego o aplicación: el suyo propio cuando se puede leer el archivo, o si no el de la biblioteca o, con la consola conectada a Internet, el de x360db. Los archivos de la mayoría de los juegos están cifrados, así que los suyos vienen de estos dos últimos.

Y en un `.xex` o un `.xbe` lo agrega a la biblioteca, esté donde esté: elija **Juegos** o **Aplicaciones** para el estante en el que aparece. Y en uno agregado antes lo pasa al otro estante, o **Quitar de la biblioteca** lo vuelve a quitar; el archivo en sí se queda donde está. Consulte [Qué aparece](games-and-apps.md#whats-listed).

Y en una carpeta hace que la biblioteca busque en ella: consulte [Carpetas de búsqueda](#scan-folders).

## Carpetas de búsqueda { #scan-folders }

Silverdash360 busca juegos y aplicaciones en las carpetas `Games` y `Apps` de cada unidad. Si los guarda en otro lugar, u ordenados en carpetas propias como `Games\360`, agregue esas carpetas para que se busque en ellas:

1. En el [explorador de archivos](#file-browser), vaya a la carpeta que contiene las carpetas de los juegos, como `Hdd1\Games\360`.
2. Selecciónela (no la abra) y presione Y.
3. Elija **Buscar juegos** o **Buscar aplicaciones**.

Luego se busca en cada carpeta que contiene igual que en las de `Games`: su `default.xex`, o para las aplicaciones también el `.xex` con el nombre de la carpeta (`Aurora\Aurora.xex`), y aparecen con los juegos o con las aplicaciones. Solo se busca en las carpetas que están directamente dentro de ella, no en las carpetas dentro de esas. La biblioteca se vuelve a leer al instante, y un juego que ya se encontró en otro lugar aparece una sola vez.

**Carpetas de búsqueda** en configuración muestra las carpetas en las que se busca, con **Agregar una carpeta** para ir a las unidades. Y en una de la lista busca en ella para el otro estante, o **Dejar de buscar** quita sus juegos de la biblioteca; los archivos se quedan donde están. Una carpeta en una unidad USB que no está conectada aparece como no conectada, y se vuelve a buscar en ella cuando vuelve.

Los juegos de Xbox original guardados como carpetas, con un `default.xbe` en lugar de un `default.xex`, se encuentran de la misma forma, así que también se puede buscar juegos en `Games\OG`.

## Servidor FTP { #ftp-server }

El servidor FTP comparte las unidades de la consola mientras Silverdash360 se ejecuta. **Servidor FTP** lo activa y lo desactiva con A, y muestra la dirección, el usuario y la contraseña mientras está activado. Con **Iniciar el servidor FTP con Silverdash** activado, se inicia solo cada vez.

El usuario es `xbox` y la contraseña seis dígitos generados en el primer inicio; ambos se mantienen hasta que usted los cambie. A en **Usuario FTP** o **Contraseña FTP** abre el teclado de la consola para cambiarlo.

- Conéctese con FTP simple, como FileZilla con **Only use plain FTP**; no hay TLS.
- Cada unidad es una carpeta: `Hdd1`, `Usb0` a `Usb2`, `Mu0`, `Mu1` y `Dvd` (solo lectura).
- Puede descargar, subir, cambiar el nombre y eliminar, y crear y quitar carpetas.
- FTP envía la contraseña sin cifrar, así que úselo en una red de confianza.

## Servidor de depuración { #debug-server }

**Servidor de depuración**, la última opción, activa un puerto TCP (4601) que recibe comandos de una PC: lo que usan las pruebas, `tools\deploy.py` y las demás herramientas del [repositorio](https://github.com/Digiex/Silverdash360) (consulte [Servidor de depuración y pruebas](development.md#debug-server-and-tests)). A lo activa y lo desactiva al instante, y se queda como lo dejó la próxima vez que se inicie Silverdash360. Está desactivado a menos que usted lo active; las compilaciones hechas para pruebas lo tienen activado.

**No tiene contraseña.** Mientras está activado, cualquier persona de su red puede controlar Silverdash360, leer los archivos de las unidades de la consola e iniciar programas. Déjelo desactivado a menos que esté haciendo pruebas o desarrollando, y en ese caso úselo en una red de confianza.
