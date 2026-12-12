# Desarrollo { #development }

Silverdash360 está escrito en C# y XAML para la plataforma Silverlight de la Xbox 360, y se compila con el SDK de [Silverlight360](https://github.com/Digiex/Silverlight360).

## Compilación { #building }

Necesita lo que necesita Silverlight360 (consulte su [guía de primeros pasos](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), incluido un perfil de runtime (consulte [El runtime](#the-runtime)). Primero, una vez después de clonar, en PowerShell:

```powershell
.\tools\Configure.ps1
```

Encuentra Silverlight360: `-Sdk <folder>`, la variable de entorno `SILVERLIGHT360`, la última configuración, o un clon de `Silverlight360` junto a este repositorio; si no hay ninguno, ofrece clonarlo allí (`-CloneSdk` sin preguntar). Luego ejecuta el propio `tools\Configure.ps1` de Silverlight360, que comprueba MSBuild, el SDK de Silverlight 3 y el perfil de runtime, obtiene XboxNGen y encuentra xenia-edge (u ofrece descargarlo); `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` y `-NonInteractive` se le pasan a él. Después descarga la versión de [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), que el paquete necesita para HTTPS, la comprueba con su SHA-256 y la descomprime en `lib\Silverlight360.Https` (git la ignora). Por último comprueba lo que necesitan las demás herramientas de este repositorio, todo opcional, ya que para compilar no hace falta nada de ello: Python 3.7 o posterior para `tools\deploy.py`, `tools\screenshot.py` y las pruebas, la CLI de GitHub para `tools\Release.ps1` y MkDocs para la documentación. Lo que encontró va a `config.json` (git lo ignora), así que las demás herramientas no necesitan `-Sdk`; `.\tools\Configure.ps1 -Show` lo muestra. Vuelva a ejecutarlo después de instalar algo que indica que falta, o para actualizar XboxNGen.

Luego:

```powershell
.\tools\Build.ps1 -Debug
```

Cada compilación es de uno de dos tipos:

- `-Debug` se inicia con el servidor de depuración activado (consulte más abajo) y queda en `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` y las pruebas la usan.
- `-Release` se inicia con el servidor de depuración desactivado, hasta que Configuración > **Servidor de depuración** lo activa, y queda en `src\Silverdash360\bin\Release\xbox\`. Las compilaciones para otras personas son de este tipo. `tools\Run.ps1 -Release` la ejecuta.

Ambas compilan `Silverdash360.dll` a una imagen nativa, `Silverdash360.ni.dll`, con [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (como lo hace de forma predeterminada el `Build-XboxApp.ps1` del SDK; consulte su página de [imágenes nativas](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), así que el código del panel se ejecuta compilado en lugar de a través del intérprete de IL del runtime: en una consola sus benchmarks se ejecutan de decenas a cientos de veces más rápido. Eso ejecuta [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b o posterior), el que configuró `tools\Configure.ps1`, durante un minuto más o menos, y no puede hacerlo mientras se ejecuta otro xenia-edge. `-NoNGen` compila sin la imagen, más rápido; ese paquete se ejecuta interpretado. La imagen no está firmada, lo que permiten las consolas en las que se ejecuta Silverdash360.

Una imagen está ligada al `Silverdash360.dll` exacto a partir del cual se creó: una que queda junto a un `Silverdash360.dll` más reciente detiene el runtime al iniciarse. Una compilación siempre tiene una que coincide o ninguna, y `tools\deploy.py`, `tools\Run.ps1 -Install` y la actualización desde la aplicación cambian el nombre de una imagen instalada o la eliminan cuando lo que instalan no tiene ninguna. Configuración muestra **XboxNGen** mientras la imagen está cargada, como pide la licencia de XboxNGen.

`-AppOnly` escribe solo los archivos propios de Silverdash360, sin el runtime pero con la imagen nativa, en `bin\<Debug|Release>\app\`. La imagen se crea primero en el paquete completo, que queda en `bin\<Debug|Release>\xbox\`, y solo sirve para un runtime creado a partir de la misma aplicación donante que el perfil del SDK (la de Plex, como la del paquete base); `-NoNGen` la deja fuera. `-Sdk` elige otro SDK distinto del que encontró `Configure.ps1`, como lo hace la variable de entorno `SILVERLIGHT360`.

El paquete se ejecuta como el título del que vino el perfil de runtime del SDK (Plex de forma predeterminada), así que se inicia como esa aplicación. El servidor de depuración escucha en el puerto 4601 sin contraseña, por eso las compilaciones Release lo dejan desactivado: activarlo permite que cualquier persona de la red controle el panel.

## El runtime { #the-runtime }

Silverdash360 se ejecuta sobre la plataforma Silverlight con la que se distribuyeron las propias aplicaciones de la consola: el runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` y el resto) y sus ensamblados del framework. Son de Microsoft y de la aplicación donante, así que las versiones en GitHub solo tienen los archivos propios de Silverdash360, y los usuarios obtienen el runtime con el paquete base del [hilo de Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (consulte [Instalación](install.md)). Para compilar Silverdash360, o para crear el paquete base, cree el runtime usted mismo a partir de la aplicación de Plex para Xbox 360, versión 0.0.0.7, extraída; la [guía de primeros pasos de Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) explica dónde obtenerla y cómo extraerla. En PowerShell, en la carpeta de Silverlight360:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

El runtime es la carpeta `runtime\plex-2015\package` que crea, una vez para todas las versiones de Silverdash360. Una compilación junta ese runtime y los archivos de Silverdash360; lo mismo hace copiar los archivos del zip de una versión sobre una copia de esa carpeta. El `default.xex` del paquete es el de la plataforma, modificado para quitar el título de la aplicación donante, así que solo se inicia en una consola que ejecuta homebrew.

## Versiones { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` hace una compilación Release de los archivos propios de Silverdash360 (`Build.ps1 -Release -AppOnly`, los que indica el `XboxAppOnly` del SDK), los comprime en un zip con un `INSTALL.txt` y publica el zip en GitHub Releases con los commits desde la última versión como notas. El zip no tiene `default.xex`, runtime ni ensamblados del framework, ni imágenes de ellos: son de Microsoft y de la aplicación donante, y el script se detiene si hay alguno, así que quien lo instala lo coloca sobre el paquete base o sobre un perfil de runtime propio.

El zip siempre tiene también la imagen nativa de su `Silverdash360.dll`, que la compilación crea en el paquete Release completo, y `NativeImage.txt`, el runtime con el que se creó la imagen: cada una de las imágenes nativas del runtime y `xcoreclr.dll`, con su tamaño. El runtime del paquete base es ese (el de Plex). La actualización desde la aplicación solo instala la imagen cuando los archivos de la carpeta del panel coinciden con el registro; si no, deja fuera la imagen y el panel se ejecuta interpretado. `INSTALL.txt` indica dejarla fuera a mano sobre otro runtime.

Cada versión tiene un número mayor que la anterior, con la etiqueta `v<version>`. Es el `Silverdash360Version` de `Silverdash360.csproj` cuando es mayor que el de la última versión, así que una versión menor o mayor se puede fijar a mano; si no, el script sube el número de parche de la última versión (o la parte que indique `-Bump Minor` o `-Bump Major`). Una versión nueva se guarda en un commit en el archivo del proyecto y ese commit se envía con push, así que la versión se compila y se etiqueta a partir de él; todo lo anterior tiene que estar ya en commits y enviado. El título de la versión tiene el número de compilación que muestra configuración. El script necesita la CLI de GitHub (`gh`) con sesión iniciada. `-DryRun` muestra la versión, compila el zip y muestra las notas, sin hacer commit, push ni publicar. `-Highlight 'Huge performance improvements'` pone líneas al principio de las notas, encima de los commits; la pantalla de actualización muestra las primeras líneas de las notas. `-NotesFile <file>` usa un archivo Markdown de notas escritas para los usuarios del panel en lugar de los commits; la pantalla de actualización muestra sus primeras 12 líneas como texto simple, así que ponga primero lo más importante, una línea cada cosa.

`.\tools\Release.ps1 -Console` crea el paquete base que ofrece el [hilo de Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), y no publica nada: el paquete Release completo, con el runtime incluido, en una carpeta `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) para copiar a la consola. Tiene los archivos de la aplicación donante y de Microsoft, así que se publica en Digiex y no en GitHub. Junto a la carpeta tiene `install_updates.cmd` e `install_updates.command` (`tools\package`), que descargan la última versión de GitHub y colocan sus archivos en la carpeta como lo hace la propia actualización del panel: comprobados con el SHA-256 de GitHub, sin `INSTALL.txt`, y sin las imágenes nativas sobre un runtime distinto del que indica `NativeImage.txt`.

## La documentación { #the-documentation }

Este sitio es la carpeta `docs`, compilada con [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Un push a `master` que la cambia la publica en GitHub Pages (`.github/workflows/docs.yml`). Para obtener una vista previa:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Servidor de depuración y pruebas { #debug-server-and-tests }

Mientras el servidor de depuración está activado (desde el inicio en una compilación Debug; en una compilación Release en cuanto Configuración > **Servidor de depuración** lo activa), recibe comandos en el puerto TCP 4601, uno por línea, y responde con una línea de JSON: lo que contiene la biblioteca, las funciones propias de la consola llamadas directamente, la memoria, el registro, lo que hay en pantalla, pulsaciones de botones, velocidades de fotogramas y benchmarks del trabajo propio del panel. Configuración muestra su dirección. La opción se guarda, así que una compilación instalada sobre una que la tiene activada se inicia con ella activada; no tiene contraseña, así que cualquier persona de la red puede controlar el panel mientras está activada.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

El primero ejecuta las pruebas de API, funcionales y de rendimiento contra la consola y puede comparar el rendimiento con una ejecución anterior; el segundo es un shell para escribir comandos. Consulte [tests/README.md](../tests/README.md) para los comandos, el protocolo y cómo agregar pruebas.

Para poner una compilación nueva en la consola e iniciarla, a través del propio servidor FTP del panel y del servidor de depuración:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Encuentra desde dónde se ejecuta el panel (si no, `/Hdd1/Apps/Silverdash360`), sube solo los archivos que cambiaron, inicia la compilación nueva a través de una carpeta de preparación para que no se sobrescriba ningún archivo en ejecución, comprueba que arrancó y ejecuta las pruebas indicadas después de `--`. Consulte [Deploying a build](../tests/README.md#deploying-a-build).

## Ejecución en xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` le da a xenia una carpeta de contenido propia, para poder probar el panel con un conjunto conocido de paquetes sin tocar los de xenia (consulte [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). El panel necesita las funciones de XAM de abajo, que xenia-edge todavía no tiene; están en la rama `pr-dashboard-content`, para proponerlas a xenia-edge.

| Función | Para qué la usa el panel |
|---|---|
| `XamContentAggregateCreateEnumerator` | Todos los paquetes de todos los títulos, como los muestra el panel de la consola |
| `XamContentGetMetaDataInternal` | Los nombres, la descripción y las imágenes del encabezado de un paquete |
| `XamContentLaunchImageInternalEx` | Iniciar un paquete |

El disco duro de xenia solo tiene su carpeta `Content`, así que una compilación ejecutada desde `bin\Debug\xbox` no puede guardar su biblioteca, sus imágenes ni sus registros. Para que los guarde, instálela en la carpeta de contenido: `-Install` copia la compilación a `<ContentRoot>\Silverdash360` y la ejecuta desde allí, donde el panel se encuentra a sí mismo como `/Hdd1/Content/Silverdash360` y guarda sus datos en `Data` junto a él. `-Fresh` elimina primero ese `Data`, como en una instalación nueva.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Capturas de pantalla para la documentación { #screenshots-for-the-docs }

`tools/docs_screenshots.py` toma las capturas de pantalla de la documentación de un panel en ejecución; `tools/Screenshots.ps1` lo hace en xenia, un idioma a la vez, como una consola configurada en ese idioma y en un país que lo habla, con los títulos de la biblioteca de prueba:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Las de inglés son `docs/images/<name>.webp`, las demás `<name>.<language>.webp`, que muestran las páginas de la documentación en ese idioma ([Traducir la documentación](translating.md#translating-the-docs)).

### La biblioteca de prueba { #the-test-library }

Para probar la interfaz con una biblioteca de cualquier tamaño donde hay poco instalado, como en xenia, las compilaciones Debug tienen una biblioteca de prueba: paquetes inventados para títulos reales, que aparecen junto a los de la consola. Los estantes, los filtros, la búsqueda, el almacenamiento y las páginas de títulos los tratan como paquetes reales, y sus carátulas y detalles vienen de x360db y xdb por Id. de título, como los de cualquier título. Nada de ellos está en una unidad, así que iniciar uno solo indica que está en la biblioteca de prueba, y no se guardan en la caché de la biblioteca.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (o el `library.test` del servidor de depuración, también en una consola) recibe cuántos títulos de cada tipo: juegos de Xbox 360, Arcade, Indie y XNA, juegos de Xbox original y aplicaciones, hasta 50 de cada uno aquí, o `all` para todos, unos 7000, u `off`. `library.test` vuelve a leer la biblioteca al instante. En xenia, no pase de unos 300 de cada tipo: con más, xenia se detiene con "Overflowed stackpoints" mientras se lee la biblioteca, algo que no pasa en una consola (muestra 1000 de cada tipo, unos 3800 títulos, junto a los suyos). Los primeros 12 juegos tienen cada uno un complemento, una actualización del título y una partida guardada, para el contenido de la página del título. Están en un dispositivo de almacenamiento propio, **Biblioteca de prueba** en las opciones de los estantes.

Los títulos son `tests/library/TestLibrary.tsv`, que crea `tools/test_library.py`: los juegos de Xbox 360 del `games.json` de x360db, los juegos de Xbox original de xdb, y las aplicaciones de un volcado de aplicaciones extraído (`--apps <folder>`, la carpeta de cada aplicación con su `default.xex`, leída con xextool). Vuelva a ejecutarlo para actualizar los títulos.

Para iniciar sesión con un perfil al iniciar, pase `--logged_profile_slot_0_xuid=<offline XUID>` en `-ExtraArgs`; xenia guarda en su configuración los indicadores que recibe, así que borre esa línea allí para volver a iniciar sin nadie con sesión iniciada. Iniciar y cerrar sesión mientras el panel se ejecuta se hace en el menú Profile de xenia.

El panel escribe lo que hace en el registro de xenia como `(DbgPrint) [Silverdash] ...`. Para el servidor FTP, ejecútelo con `--systemlink_transport=off` (por ejemplo `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): si no, la emulación de System Link de xenia lleva los sockets del panel y nada escucha en la PC. xenia mueve el puerto 21 al 10021, y el disco duro allí solo tiene su carpeta `Content`.

## Cómo funciona { #how-it-works }

Todo es C#. Las funciones propias de la consola se llaman con `DllImport` por ordinal, con las estructuras pasadas como búferes big-endian fijados: `NativeBuffer` y `BigEndian`, de la biblioteca común de Silverlight360, Silverlight360.Common ([su documentación](https://digiex.github.io/Silverlight360/common-library/)), a la que hace referencia la compilación del SDK y que empaqueta junto a `Silverdash360.dll`, con su propia imagen nativa.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

La biblioteca se lee como la lee el panel de la consola:

1. **Contenido**: `XamContentAggregateCreateEnumerator` sobre todos los títulos, para el contenido común y para el perfil con sesión iniciada, que devuelve registros `XCONTENT_DATA_INTERNAL` de 0x200 bytes: de todos los tipos en un primer inicio o en una actualización completa, y si no, de los tipos que inician juegos y aplicaciones (consulte más abajo).
2. **Metadatos**: `XamContentGetMetaDataInternal` por paquete, para los nombres, la descripción, el editor, la versión, el tamaño y las miniaturas.
3. **Perfil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` para la tarjeta de jugador, `XamUserCreateTitlesPlayedEnumerator` y `XamUserCreateAchievementEnumerator`, y `XamReadTile` para los iconos de juegos y las imágenes de jugador.
4. **Inicio de títulos**: `XamContentLaunchImageInternalEx` con el registro del paquete, después de comprobar que no está descargado en parte ni dañado. Un ejecutable de una carpeta Apps o Games se inicia con `XamLoaderLaunchTitleEx` y los indicadores 0, con su carpeta como la unidad D:.
5. **FTP**: el Winsock de la consola (.NET `Socket`, `Services/NetSockets.cs`) en hilos propios, y las llamadas de archivos del kernel en las rutas de dispositivo de las unidades.

`LibraryCache` guarda los registros y los metadatos de los encabezados en la carpeta `Data` de la carpeta en la que está instalado el panel: los paquetes de la consola y los ejecutables de Apps y Games, los mismos sea quien sea quien tenga sesión iniciada, en `library.bin`, y los paquetes propios de cada perfil (sus partidas guardadas y sus temas) en `Profiles\<offline XUID>.bin`. Un paquete es del perfil cuando la enumeración del perfil lo encontró, diga lo que diga el XUID de su registro. Al iniciarse se muestra primero la biblioteca guardada, los paquetes de la consola con los del perfil con sesión iniciada. Luego solo se vuelven a listar los tipos que inician juegos y aplicaciones, con las instalaciones de discos y los temas: en una consola cada tipo listado cuesta más de 2 s por pocos paquetes que tenga, más unos 16 ms por paquete, y esos son unos pocos cientos de miles. Los nueve tipos se listan a la vez, un hilo cada uno, ya que los listados de la consola se solapan: 25 s uno tras otro, 13 s a la vez (el `library.types` del servidor de depuración mide ambos). Los complementos, las partidas guardadas, los elementos de avatar, los videos y el resto se quedan como se guardaron; la página de un título vuelve a listar los paquetes de ese título (un complemento que contiene una aplicación, como Air Band, conserva lo que se encontró en él), y **Actualizar biblioteca** en configuración lo lista todo. Solo se leen los encabezados de los paquetes que los archivos no conocen. Sin nadie con sesión iniciada, solo se muestran los de la consola. Un perfil que inicia o cierra sesión desde la Guía cambia solo la parte del perfil: se leen el archivo y la enumeración del perfil nuevo, los títulos que tocan él y el perfil anterior se vuelven a crear (o se copian, cuando solo cambian sus estadísticas de juego y sus partidas guardadas), y los paquetes de la consola se quedan como están. Un inicio de sesión durante una actualización pausa la actualización hasta que se muestra el perfil. El `library.profile` del servidor de depuración mide ese paso a paso y lo compara con una creación completa. La lectura de la biblioteca, las imágenes y el Marketplace se pausan mientras el usuario se mueve (`UiIdle`), y un guardado se escribe en un archivo nuevo antes de reemplazar el anterior, así que iniciar un juego a mitad no lo pierde.

**Temas**: el tema en uso se guarda por perfil en `Data\CurrentTheme\<offline XUID>`: sus fondos y los colores calculados a partir del primero, con `theme.txt` que nombra el tema (`package:<title>/<file>` o `builtin:<n>`). Un inicio solo lee la elección de tema del perfil; cuando nombra el tema guardado, los fondos y los colores vienen de allí, sin montar el paquete ni volver a muestrear un fondo. Los archivos de tema no cambian, así que solo se compara el nombre. La lista de los temas integrados se lee del DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` en una consola) solo cuando el selector de temas la necesita. Un tema de imágenes creado en la Interfaz Xbox guarda su fondo como píxeles sin procesar en lugar de un JPEG: ` RGB`, el ancho y el alto como palabras big-endian, y luego bytes de rojo, verde y azul fila por fila; `WallpaperImage` los convierte en los píxeles de un `WriteableBitmap` en segundo plano. El tema elegido también es de cada perfil, y del caso sin nadie con sesión iniciada, en `Data\ThemeChoice\<offline XUID or Nobody>.txt`; uno sin elección sigue el tema de la Interfaz Xbox, que sin nadie con sesión iniciada es el aspecto propio de Silverdash. Los temas del editor se guardan por perfil en `Data\CustomTheme` y, los guardados para todos, en `Data\SavedThemes`.

**Multimedia**: el reproductor de la plataforma solo reproduce desde un URI, así que el panel le sirve un archivo de una unidad por HTTP en la propia consola (puerto 4602, con una clave generada en cada inicio en cada URL). Los archivos de un servidor multimedia pasan por el mismo servidor, ya que el reproductor no reproduce desde otra máquina. Los servidores multimedia se encuentran con una búsqueda SSDP y se exploran a través de su ContentDirectory; `tests/dlna_server.py` es uno pequeño para probarlo.

**Imágenes** (`Services/MarketplaceArt.cs`): la carátula, el fondo, el banner y el icono vienen primero de [x360db](https://github.com/xenia-manager/x360db), de sus propias copias en GitHub Pages (`titles/<title ID>/artwork/`; las de un juego de Xbox original en su versión de Xbox Originals, como la tiene el Marketplace), guardadas como `Data\Art\<title ID>\x360db-<file>`, para lo que no está ya guardado del Marketplace (las imágenes guardadas de allí se quedan). La carátula de un juego de Xbox original que x360db no tiene viene de [xdb](https://github.com/xemu-project/xdb), la miniatura de 256 por 365 de su portada (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, así que 4D530002 es `MS/002`), con el Id. propio del juego, guardada como `xdb-boxartlg.jpg`; sin ellos, y para las capturas de pantalla, del Xbox Marketplace (`download.xbox.com` y el catálogo, por HTTP). Los detalles de un título (su nombre, descripción, género, desarrollador, editor y fecha de lanzamiento) también vienen del `info.json` de x360db, guardado como `x360db-info.json`, y del catálogo solo para un título que x360db no tiene. GitHub solo sirve HTTPS. El `HttpWebRequest` de la plataforma hace HTTPS, pero solo con las antiguas autoridades de certificación de la consola (hoy llega a `api.github.com` y a GitHub Pages, no a `github.com` ni a `example.com`) y en el hilo de la interfaz, así que pasa por [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https): libcurl sobre Mbed TLS con TLS 1.2 y 1.3, como `https360.dll` junto a `default.xex` con `cacert.pem`, los certificados raíz de Mozilla, llamado a través de `HttpsClient` en `Silverlight360.Https.dll`, al que hace referencia el proyecto. La aplicación lo inicia con un heap de 16 MB (`App.xaml.cs`), no los 96 MB de la biblioteca. `tools\Configure.ps1` los descarga de su versión en GitHub, comprobados con su SHA-256, en `lib/Silverlight360.Https` (git lo ignora); una versión más reciente es un cambio de `$httpsVersion` y `$httpsSha256` allí. Se carga en 0x8D000000, una base libre en el proceso de una aplicación Silverlight en la consola. Un archivo que una fuente no tiene deja una marca `.missing`, que se vuelve a pedir después de 7 días, y una fuente a la que no se puede llegar se deja 2 minutos sin retrasar la otra. El `net.https <url>` del servidor de depuración hace una solicitud a través de Silverlight360.Https. `net.dropin` registra el reemplazo directo de Silverlight360.Https (`HttpsRequestCreator`) para `https://` hasta que el panel se reinicia, así que `net.fetch` (un `HttpWebRequest`) y `net.webclient` (un GET de `WebClient`, o con un cuerpo un POST) pasan por él; el panel en sí no lo registra.

**Configuración del sistema** (`Services/ConsoleSettings.cs`): la Configuración de la consola de la Interfaz Xbox (dash 2.0.17559) leída y escrita como lo hace ella: las opciones de XConfig mediante `ExGetXConfigSetting`/`ExSetXConfigSetting` (categoría de usuario 3, categoría Xbox 7), las opciones del controlador de video (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` y el controlador del sistema para el control remoto. La Configuración de red (`Services/NetworkSettings.cs`, `Native/XNet.cs`) pasa por la configuración de red de xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, luego `XnpConfig`; xam la guarda cifrada en la categoría 5 de XConfig) y las opciones del adaptador inalámbrico (`XNetGetOpt`/`XNetSetOpt`); Estadísticas de red mide con los sockets de la consola, un eco UDP a `x1ds.xboxlive.com:3074`, una subida a `networktest.xboxlive.com` y una descarga HTTP desde `speedtest.xboxlive.com`, como lo hace la Interfaz Xbox. Información del sistema (`Services/SystemInfo.cs`) lee el número de serie y el Id. de la consola con `XeKeysGetKey`/`XeKeysGetConsoleID`, las versiones del kernel de sus exportaciones, y los códigos de soporte como los construye la Interfaz Xbox, excepto E y P: `XamPackageManagerGetAuthoritativeManifestVersion` hace caer la consola cuando una aplicación la llama, así que esos dos se omiten. Para una pantalla HDMI o DVI, la lista de resoluciones agrega los modos que da `VdEnumerateVideoModes`, pero eso vuelve a llamar a código administrado, lo que el runtime de la consola rechaza (la pantalla de xenia nunca llega tan lejos); en su lugar se muestra la lista HDTV. Una resolución se registra con `VdSetDisplayModeOverride` para el siguiente inicio de la pantalla. Sus listas, las 83 zonas horarias, las 42 configuraciones regionales y las listas de idiomas, están en `ConsoleSettingsTables.cs`. La Interfaz Xbox aplica una opción de video reiniciando su propia pantalla; Silverdash360 se reinicia en su lugar, y para una resolución guarda la anterior en `Data\display-trial.txt` para restaurarla a menos que el inicio en la nueva se confirme en 10 segundos. Al reiniciarse desde una página de configuración, vuelve a esa página a través de la sección Configuración y Configuración del sistema (`Data\settings-return.txt`), así que B regresa por el mismo camino. Los comandos de ajuste del controlador del sistema (el 0x95 de Control remoto) se envían sin búfer de respuesta: `HalSendSMCMessage` espera una respuesta con el kernel retenido, y ellos no envían ninguna. El `xconfig.get <category> <setting> <size>` y el `xconfig.av` del servidor de depuración los leen.

**Actualizaciones**: la última versión viene de la API de GitHub por HTTPS a través de Silverlight360.Https (consulte **Imágenes**), en un hilo en segundo plano, y el zip de la descarga de la versión, siguiendo su redirección al almacenamiento de archivos de GitHub. La 0.1.4 y anteriores descargan a través del `HttpWebRequest` de la plataforma, que llega a la API de GitHub con las autoridades de certificación propias de la consola; Silverlight360.Https mantiene las actualizaciones funcionando si los certificados de GitHub pasan a una autoridad que la consola no conoce. El zip se comprueba con el tamaño y el SHA-256 de la versión, sus archivos se escriben junto a los del panel como `.new`, cada archivo en ejecución se renombra a `.old` (el sistema lo permite para un archivo en uso) y el nuevo se pone en su lugar; un fallo vuelve a poner los anteriores. La imagen nativa de una versión solo se instala sobre el runtime que registra su `NativeImage.txt`; sin ella, la actualización también renombra a `.old` un `Silverdash360.ni.dll` instalado, y el panel se ejecuta interpretado. El panel se reinicia, y el siguiente inicio elimina los archivos `.old`. Las compilaciones Debug no buscan por sí solas; el `update.check`, el `update.verify` y el `update.install` del servidor de depuración lo prueban.

## Ampliarlo { #extending-it }

- **Una nueva sección del hub**: implemente `IDashboardModule` (o derive de `DashboardModule`) y agréguela a `ModuleRegistry`, o llame a `ModuleRegistry.Register` antes de que se muestre el hub. Una sección proporciona una vista, un encabezado, un orden y una leyenda, y le pasa al hub los bordes izquierdo y derecho del pad direccional con `ForwardEdges`.
- **Una nueva opción básica**: agregue un `BasicSetting` a `BasicSettings.All` con `Since` uno mayor que el más reciente. Configuración la muestra, y la pantalla de bienvenida se abre una vez después de la actualización que la trae, con ella marcada como nueva.
- **Distinguir más aplicaciones de los juegos**: agregue un `ITitleClassifier` a `Library.Classifiers`. Los clasificadores se consultan en orden y gana la primera respuesta.
- **Otra fuente de contenido**: implemente `IContentSource`, por ejemplo para mostrar paquetes de un recurso compartido de red, y páselo a `Library`.
- **Una nueva vista de títulos**: `TileGrid` acepta cualquier `ITileTemplate`. `RowTemplate` crea filas a partir de una descripción `RowData`, y `CoverTileTemplate` crea portadas.
