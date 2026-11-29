# Juegos y aplicaciones { #games-and-apps }

Las secciones **juegos** y **aplicaciones** son estantes con todo lo instalado en el disco duro y en las unidades USB de la consola. Cada título tiene su carátula de [x360db](https://github.com/xenia-manager/x360db), un archivo de las imágenes del Xbox Marketplace, o si no del propio Xbox Marketplace, de donde la obtiene el panel de la consola, o la imagen propia del paquete.

**Xbox Dashboard** siempre está entre las aplicaciones: inicia el panel propio de la consola desde su memoria flash. Inicia ese panel incluso cuando Silverdash360 está configurado como el panel predeterminado, como con DashLaunch, algo que salir al panel predeterminado no haría.

| | |
|---|---|
| ![Juegos como portadas](images/games-covers.webp) | ![Juegos como lista](images/games-list.webp) |
| ![Aplicaciones como portadas](images/apps-covers.webp) | ![Aplicaciones como lista](images/apps-list.webp) |

## Qué aparece { #whats-listed }

- **Juegos de Xbox 360**: discos instalados, Juegos bajo demanda y Arcade, juegos y demos Indie y XNA.
- **Juegos de Xbox original**, cada uno como su propio título: los instalados, y los guardados como una carpeta con un `default.xbe` en `Games` o en una [carpeta de búsqueda](settings.md#scan-folders), como `Games\OG\Halo`. Un juego en carpeta recibe el nombre de su `default.xbe`, y se inicia en el emulador de Xbox original propio de la consola, igual que la Interfaz Xbox inicia un disco: necesita el emulador instalado, y ejecuta los juegos que el emulador admite.
- **Aplicaciones**, como las aplicaciones multimedia, que se distinguen de los juegos por su Id. de título.
- **Homebrew**: un `default.xex` en cada carpeta de las carpetas `Apps` y `Games` de una unidad (`Hdd1`, `Usb0` a `Usb2`), y archivos `.xex` directamente en `Apps`. Una carpeta de `Apps` sin `default.xex` se inicia desde el `.xex` con el nombre de la carpeta, como `Aurora\Aurora.xex`, o si no desde su único `.xex`; una con varios y ninguno con su nombre no aparece. Cada uno recibe el nombre de su carpeta, a menos que un paquete o su perfil le den nombre, o que usted le dé uno con [sus propias imágenes](#your-own-art-and-details).
- **Carpetas que eligió buscar** en [Carpetas de búsqueda](settings.md#scan-folders), como `Games\360`, en las que se busca igual que en `Games` y `Apps`.
- **Ejecutables que agregó** en el [explorador de archivos](settings.md#file-browser) con Y, estén donde estén, en el estante que eligió: **Juegos** o **Aplicaciones**. Uno que ya está en `Apps` o `Games` pasa al estante que eligió. Un `default.xex` recibe el nombre de su carpeta, otro `.xex` el suyo propio, y cualquiera de los dos puede tener [sus propias imágenes](#your-own-art-and-details) al lado.
- **Los accesos directos de QuickBoot** aparecen como la aplicación o el juego que inician; un acceso directo y la carpeta que inicia aparecen una sola vez.
- **Los títulos sin nada que iniciar**, como un juego del que solo quedan partidas guardadas o complementos, están ocultos hasta que los muestre con las opciones del estante.

Silverdash360 guarda lo que leyó, así que se inicia rápido. Al iniciarse muestra la biblioteca que guardó y solo busca lo que inicia juegos y aplicaciones, y los temas, a medida que aparecen y desaparecen; los complementos, las actualizaciones y las partidas guardadas de un título se vuelven a mostrar cuando abre su página. **Actualizar biblioteca** en configuración vuelve a leerlo todo.

Las carátulas y los detalles de la tienda se descargan en segundo plano y se guardan en la carpeta `Data\Art`, así que después están ahí sin Internet. La carátula, el fondo, el banner y el icono vienen primero de x360db, a menos que ya estén guardados del Marketplace, y la carátula de un juego de Xbox original que x360db no tiene, de [xdb](https://github.com/xemu-project/xdb). Los detalles de la tienda, la descripción, el género, el desarrollador, el editor y la fecha de lanzamiento, también vienen de x360db, o del Marketplace para un título que x360db no tiene; las capturas de pantalla vienen del Marketplace. Un título que ninguno conoce recibe una portada de su tipo con su icono o sus iniciales.

## Sus propias imágenes y detalles { #your-own-art-and-details }

Un juego o una aplicación guardados como carpeta, un `default.xex` (o el `.xex` propio de una aplicación, como `Aurora.xex`) en una carpeta de `Apps` o `Games`, pueden tener imágenes, un nombre y una descripción propios. Cree una carpeta llamada `Silverdash360Art` junto a su `.xex`, organizada como la carpeta de un título en [x360db](https://github.com/xenia-manager/x360db/tree/main/titles):

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Archivo | Qué es | Tamaño |
|---|---|---|
| `artwork\boxart.jpg` | La portada en la página del título | 219 por 300 (o esa proporción) |
| `artwork\background.jpg` | El fondo detrás de la página del título | 1280 por 720 |
| `artwork\icon.png` | El icono en los estantes | 64 por 64 o más grande, cuadrado |
| `info.json` | El nombre, la descripción, el editor, el desarrollador, el género y la fecha de lanzamiento | |

Todos los archivos son opcionales, y las imágenes pueden estar directamente en `Silverdash360Art` en lugar de en `artwork`. Las imágenes son JPEG o PNG, de hasta 8 MB cada una. La carpeta de un título de x360db se puede copiar tal cual: su `info.json` y su carpeta `artwork` son lo que lee Silverdash360.

`info.json` es el de x360db: solo hace falta `title`, y todo lo demás se puede omitir.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Lo que hay en `Silverdash360Art` tiene prioridad sobre todo lo descargado y sobre el nombre y la descripción que dan los archivos del juego. Silverdash360 solo lee la carpeta, y el juego nunca busca en ella, así que no interfiere con los archivos propios del juego. Un nombre nuevo aparece en cuanto se vuelve a leer la biblioteca, en el siguiente inicio o con **Actualizar biblioteca**; las imágenes aparecen la próxima vez que se muestra el título.

## Portadas y listas { #covers-and-lists }

Y cambia un estante entre portadas, dos filas que se desplazan hacia los lados, y una lista con tamaños y progreso de logros. LT y RT avanzan una pantalla a la vez.

Un estante ordenado por nombre y lo bastante largo tiene un mosaico de letra al principio de los títulos de cada letra. A en una letra muestra solo las letras, para saltar por el estante; A en una letra otra vez lo muestra todo, con esa letra donde estaba.

## Las opciones del estante { #the-shelfs-options }

BACK en un estante abre sus opciones. A cambia una opción, X la retrocede y B termina; el estante cambia al instante y las conserva:

| Opción | |
|---|---|
| **Mostrar** | Los títulos instalados (lo predeterminado), un tipo (Juegos Xbox 360, Arcade, Independientes y XNA, Demos, Xbox original, Homebrew), los títulos no instalados, o todo |
| **Almacenado en** | Una unidad, o todas |
| **Ordenar por** | Nombre, tamaño o jugado por última vez |
| **Vista** | Portadas o una lista |
| **Botón A** | Si A juega un título o muestra sus detalles; START hace lo otro |

## Los detalles de un título { #a-titles-details }

La página de un título tiene su fondo, la descripción de la tienda, el desarrollador, el género y la fecha de lanzamiento, y dos listas entre las que cambian LB y RB: **logros**, su progreso en él, cuando tiene sesión iniciada y lo ha jugado, y **contenido**, lo que está almacenado para él (el juego, las actualizaciones del título, los complementos, las partidas guardadas) con sus tamaños. **Jugar** lo inicia, con **Jugar desde el disco** cuando su disco está en la unidad y un **Jugar disco** para cada disco de un juego con varios, y un **Jugar versión** para cada versión anterior de un juego guardada junto a la más reciente, como pueden tener los juegos Arcade; **Logros** y **Contenido almacenado** van a las listas. Un título sin logros, como un juego de Xbox original o una aplicación, no tiene lista de logros.

**Cambiar nombre** le da al título un nombre propio con el teclado de la consola, que los estantes, la búsqueda y su página muestran a partir de entonces, en lugar de cualquier otro. **Usar su propio nombre** le devuelve el nombre que tenía. Los nombres se guardan en `Data\names.txt`.

| | |
|---|---|
| ![Logros](images/title-details.webp) | ![Contenido almacenado](images/title-content.webp) |

## Discos { #discs }

Un disco en la unidad aparece primero en seguir jugando, con un pequeño disco en su portada. Un disco de juego se inicia; un disco de archivos se abre en multimedia; una película en DVD, un CD de audio o un disco de Xbox original se reproduce en el reproductor propio de la consola. Para un juego con varios discos, su página tiene un **Jugar disco** para cada uno. Y en inicio abre y cierra la bandeja.
