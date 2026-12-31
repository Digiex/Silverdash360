# Desarrollo { #development }

Silverdash360 está escrito en C# y XAML sobre .NET 10 y Avalonia, y se compila para la Xbox 360 con el [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Compilación { #building }

Necesita Windows, el [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) y el Xbox360ADK en una carpeta llamada `Xbox360ADK` junto a este repositorio, o en cualquier otro lugar si la variable de entorno `ADK360` indica su carpeta. El zip del kit que está en sus [versiones](https://github.com/Digiex/Xbox360ADK/releases) ya trae compilado el runtime de la consola; un clon de su repositorio necesita uno [compilado desde el código fuente](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). La compilación anticipada también necesita [xenia-edge](https://github.com/has207/xenia-edge), cuya ubicación se le indica al kit una sola vez, desde su carpeta en PowerShell:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Luego, desde la misma carpeta:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

El paquete queda en `src\Silverdash360\bin\Release\xbox\`: contiene todo lo que Silverdash360 necesita para ejecutarse, así que copie la carpeta a la consola e inicie su `default.xex`.

- `-Aot` compila el código de forma anticipada en imágenes nativas, los archivos `.ni.dll`. El compilador es el de la propia consola, así que se ejecuta en xenia, o en un kit de desarrollo con `-CompileOn Devkit`. `aot-assemblies.txt` enumera los ensamblados que compila y `app.aotprofile` los métodos. Consulte la página [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) del kit.
- Sin esa opción, la compilación es más rápida y no necesita xenia, pero la consola compila el código mientras lo ejecuta: así, Silverdash360 tardaba 18 segundos en iniciarse, frente a unos 5.
- El servidor de depuración está desactivado hasta que Configuración > **Servidor de depuración** lo activa. Un archivo llamado `debug-server` junto a `default.xex` lo activa en cada ejecución mientras esté ahí, para hacer pruebas. No tiene contraseña, así que no incluya ese archivo en las compilaciones para otras personas.

La versión para PC es un proyecto aparte: consulte [En una PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) tiene notas sobre cómo se llegó a la versión de la consola y qué se midió, y [PLUGINS.md](../PLUGINS.md) trata de cómo crear plugins y estilos del panel.

## Publicar una versión { #releasing }

1. Las pruebas pasan en una consola, también en las retail (`tests/run_tests.py`), con la compilación que se va a publicar.
2. `docs` y sus imágenes reflejan lo que hace la versión nueva, y `Silverdash360Version` en el archivo del proyecto es la versión nueva. Haga un commit.
3. `AutoUpdate.zip` es el de la rama `silverlight-autoupdate` (su `AUTOUPDATE.md`), la última versión para Silverlight, que pasa a esta las consolas que tienen la 0.5.0 o una anterior; es el mismo en todas las versiones.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` crea los zips en `dist` y los comprueba: que todo esté en commits, que la versión sea mayor que la última publicada, que el paquete sea de este commit, que estén sus imágenes nativas y sus licencias, y que no quede en él nada de una prueba. `-Trial` convierte lo que encuentra en advertencias, para zips que se quedan en su PC. `.\tools\Release-Windows.ps1` crea el de la PC, `Silverdash360-Windows-<version>.zip` (Windows de 64 bits con su propio .NET, y `files.txt` con el nombre de cada archivo), con las mismas comprobaciones; el actualizador de la versión para PC solo acepta ese.
5. Complete `dist\release-notes.md`. La pantalla de actualización de la 0.5.0 muestra las primeras 12 líneas como texto simple, así que lo primero es explicar cómo se hace la actualización.
6. Ejecute la prueba de actualización, que toda versión debe pasar: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Para el zip de Xbox 360 y el zip de Windows que están en `dist`, hace que la última versión publicada se actualice a sí misma a la nueva, y que la nueva se actualice a sí misma a una posterior (el mismo commit compilado de nuevo como 999.0.0), cada una con su propio actualizador desde un servidor en la PC que responde como lo hace GitHub. El zip de Windows se prueba en la PC, sin ventana; el zip de Xbox 360, en una consola con un panel en ejecución y su servidor de depuración activado, en una carpeta propia de la prueba (`-Folder`). Lo que pasó queda en `dist\Silverdash360-<version>-update-test.json` con el SHA-256 de cada zip, así que un zip que se vuelve a crear necesita de nuevo su prueba. Los detalles están en `tests/README.md`.
7. Etiquete el commit con `v<version>`, envíe la etiqueta con push y publique con `.\tools\Publish-Release.ps1`: una versión preliminar (pre-release) con los cuatro zips y sus archivos `.sha256`. No publica nada a menos que los dos zips, tal como están ahora, hayan pasado la prueba de actualización (`-Check` solo comprueba). Compruebe que `AutoUpdate.zip` sea el primero por nombre: la 0.5.0 toma el primer zip que haya.
8. Pruébela desde los propios archivos de GitHub antes de que se ofrezca a todos los paneles: `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` en una consola (`update.url` en la 0.5.2, consulte `AUTOUPDATE.md`). Luego conviértala en la más reciente: `gh release edit v<version> --prerelease=false --latest`. Conserve `Silverdash360-<version>-build.txt`: contiene los commits y el runtime con los que se compiló la versión.

## La documentación { #the-documentation }

Este sitio es la carpeta `docs`, compilada con [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Un push a `master` que la cambia la publica en GitHub Pages (`.github/workflows/docs.yml`). Para obtener una vista previa:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Servidor de depuración y pruebas { #debug-server-and-tests }

Mientras el servidor de depuración está activado (en cuanto Configuración > **Servidor de depuración** lo activa, o desde el inicio con un archivo `debug-server` junto a `default.xex`), recibe comandos en el puerto TCP 4601, uno por línea, y responde con una línea de JSON: lo que contiene la biblioteca, las funciones propias de la consola llamadas directamente, la memoria, el registro, lo que hay en pantalla, pulsaciones de botones, velocidades de fotogramas y benchmarks del trabajo propio del panel. Configuración muestra su dirección. La opción se guarda, así que una compilación instalada sobre una que la tiene activada se inicia con ella activada; no tiene contraseña, así que cualquier persona de la red puede controlar el panel mientras está activada.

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

Con una compilación hecha, desde la carpeta del kit:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Muestra el registro del panel a medida que se escribe y detiene xenia después de los segundos indicados. El panel lee sus paquetes con funciones de la consola que las versiones anteriores de xenia-edge no tienen, así que use una actual. Configuración del sistema no puede leer allí la configuración de la consola.

xenia le da al título que inicia una unidad propia, así que el panel no puede saber desde dónde se ejecuta, y el disco duro de xenia solo tiene su carpeta `Content`. Para que conserve su configuración, su biblioteca y sus imágenes, copie el paquete a `Content\Silverdash360` en la carpeta de contenido de xenia y ejecútelo desde allí: el panel se encuentra a sí mismo como `/Hdd1/Content/Silverdash360` y guarda sus datos en `Data` junto a él. Elimine `Data` para empezar como en una instalación nueva.

### Capturas de pantalla para la documentación { #screenshots-for-the-docs }

`tools/docs_screenshots.py` toma las capturas de pantalla de la documentación de un panel en ejecución con el servidor de depuración activado, en una consola o en xenia, un idioma a la vez. `--test-library` llena los estantes con los títulos de la biblioteca de prueba para ellas:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Las de inglés son `docs/images/<name>.webp`, las demás `<name>.<language>.webp`, que muestran las páginas de la documentación en ese idioma ([Traducir la documentación](translating.md#translating-the-docs)).

### La biblioteca de prueba { #the-test-library }

Para probar la interfaz con una biblioteca de cualquier tamaño donde hay poco instalado, como en xenia, hay una biblioteca de prueba: paquetes inventados para títulos reales, que aparecen junto a los de la consola. Los estantes, los filtros, la búsqueda, el almacenamiento y las páginas de títulos los tratan como paquetes reales, y sus carátulas y detalles vienen de x360db y xdb por Id. de título, como los de cualquier título. Nada de ellos está en una unidad, así que iniciar uno solo indica que está en la biblioteca de prueba, y no se guardan en la caché de la biblioteca.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Necesita que `tests/library/TestLibrary.tsv` se copie junto a `default.xex`, ya que los paquetes no lo tienen. El `library.test` del servidor de depuración recibe cuántos títulos de cada tipo: juegos de Xbox 360, Arcade, Indie y XNA, juegos de Xbox original y aplicaciones, hasta 50 de cada uno aquí, o `all` para todos, unos 7000, u `off`. `library.test` vuelve a leer la biblioteca al instante. En xenia, no pase de unos 300 de cada tipo: con más, xenia se detiene con "Overflowed stackpoints" mientras se lee la biblioteca, algo que no pasa en una consola (muestra 1000 de cada tipo, unos 3800 títulos, junto a los suyos). Los primeros 12 juegos tienen cada uno un complemento, una actualización del título y una partida guardada, para el contenido de la página del título. Están en un dispositivo de almacenamiento propio, **Biblioteca de prueba** en las opciones de los estantes.

Los títulos son `tests/library/TestLibrary.tsv`, que crea `tools/test_library.py`: los juegos de Xbox 360 del `games.json` de x360db, los juegos de Xbox original de xdb, y las aplicaciones de un volcado de aplicaciones extraído (`--apps <folder>`, la carpeta de cada aplicación con su `default.xex`, leída con xextool). Vuelva a ejecutarlo para actualizar los títulos.

Para iniciar sesión con un perfil al iniciar, inicie xenia con `--logged_profile_slot_0_xuid=<offline XUID>`; xenia guarda en su configuración los indicadores que recibe, así que borre esa línea allí para volver a iniciar sin nadie con sesión iniciada. Iniciar y cerrar sesión mientras el panel se ejecuta se hace en el menú Profile de xenia.

Para el servidor de depuración y el servidor FTP, inicie xenia con `--systemlink_transport=off`, si tiene esa opción: si no, la emulación de System Link de xenia lleva los sockets del panel y nada escucha en la PC. xenia mueve el puerto 21 al 10021, y el disco duro allí solo tiene su carpeta `Content`.

## Cómo funciona { #how-it-works }

Todo es C#. Las funciones propias de la consola se llaman con `DllImport` por ordinal, con las estructuras pasadas como búferes big-endian fijados: `NativeBuffer` y `BigEndian`, en `Common/`. Lo que la consola tiene en común para cualquier aplicación, su pantalla, los controles, la Guía, las cuadrículas de iconos, el teclado en pantalla y el reproductor multimedia, es del Xbox360ADK.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

La biblioteca se lee como la lee el panel de la consola:

1. **Contenido**: `XamContentAggregateCreateEnumerator` sobre todos los títulos, para el contenido común y para el perfil con sesión iniciada, que devuelve registros `XCONTENT_DATA_INTERNAL` de 0x200 bytes: de todos los tipos en un primer inicio o en una actualización completa, y si no, de los tipos que inician juegos y aplicaciones (consulte más abajo).
2. **Metadatos**: `XamContentGetMetaDataInternal` por paquete, para los nombres, la descripción, el editor, la versión, el tamaño y las miniaturas.
3. **Perfil**: `XamUserGetSigninInfo`, `XamUserReadProfileSettings` para la tarjeta de jugador, `XamUserCreateTitlesPlayedEnumerator` y `XamUserCreateAchievementEnumerator`, y `XamReadTile` para los iconos de juegos y las imágenes de jugador.
4. **Inicio de títulos**: `XamContentLaunchImageInternalEx` con el registro del paquete, después de comprobar que no está descargado en parte ni dañado. Un ejecutable de una carpeta Apps o Games se inicia con `XamLoaderLaunchTitleEx` y los indicadores 0, con su carpeta como la unidad D:.
5. **FTP**: los `Socket` con bloqueo de .NET (`Services/NetSockets.cs`, sobre los sockets de xsdk en el Winsock de la consola) en hilos propios, con cada espera hecha con un `Poll` de 250 ms como máximo para que cerrar un socket la detenga, y las llamadas de archivos del kernel en las rutas de dispositivo de las unidades.

`LibraryCache` guarda los registros y los metadatos de los encabezados en la carpeta `Data` de la carpeta en la que está instalado el panel: los paquetes de la consola y los ejecutables de Apps y Games, los mismos sea quien sea quien tenga sesión iniciada, en `library.bin`, y los paquetes propios de cada perfil (sus partidas guardadas y sus temas) en `Profiles\<offline XUID>.bin`. Un paquete es del perfil cuando la enumeración del perfil lo encontró, diga lo que diga el XUID de su registro. Al iniciarse se muestra primero la biblioteca guardada, los paquetes de la consola con los del perfil con sesión iniciada. Luego solo se vuelven a listar los tipos que inician juegos y aplicaciones, con las instalaciones de discos y los temas: en una consola cada tipo listado cuesta más de 2 s por pocos paquetes que tenga, más unos 16 ms por paquete, y esos son unos pocos cientos entre miles. Los nueve tipos se listan a la vez, un hilo cada uno, ya que los listados de la consola se solapan: 25 s uno tras otro, 13 s a la vez (el `library.types` del servidor de depuración mide ambos). Los complementos, las partidas guardadas, los elementos de avatar, los videos y el resto se quedan como se guardaron; la página de un título vuelve a listar los paquetes de ese título (un complemento que contiene una aplicación, como Air Band, conserva lo que se encontró en él), y **Actualizar biblioteca** en configuración lo lista todo. Solo se leen los encabezados de los paquetes que los archivos no conocen. Sin nadie con sesión iniciada, solo se muestran los de la consola. Un perfil que inicia o cierra sesión desde la Guía cambia solo la parte del perfil: se leen el archivo y la enumeración del perfil nuevo, los títulos que tocan él y el perfil anterior se vuelven a crear (o se copian, cuando solo cambian sus estadísticas de juego y sus partidas guardadas), y los paquetes de la consola se quedan como están. Un inicio de sesión durante una actualización pausa la actualización hasta que se muestra el perfil. El `library.profile` del servidor de depuración mide ese paso a paso y lo compara con una creación completa. La lectura de la biblioteca, las imágenes y el Marketplace se pausan mientras el usuario se mueve (`UiIdle`), y un guardado se escribe en un archivo nuevo antes de reemplazar el anterior, así que iniciar un juego a mitad no lo pierde.

**Temas**: el tema en uso se guarda por perfil en `Data\CurrentTheme\<offline XUID>`: sus fondos y los colores calculados a partir del primero, con `theme.txt` que nombra el tema (`package:<title>/<file>` o `builtin:<n>`). Un inicio solo lee la elección de tema del perfil; cuando nombra el tema guardado, los fondos y los colores vienen de allí, sin montar el paquete ni volver a muestrear un fondo. Los archivos de tema no cambian, así que solo se compara el nombre. La lista de los temas integrados se lee del DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` en una consola) solo cuando el selector de temas la necesita. Un tema de imágenes creado en la Interfaz Xbox guarda su fondo como píxeles sin procesar en lugar de un JPEG: ` RGB`, el ancho y el alto como palabras big-endian, y luego bytes de rojo, verde y azul fila por fila; `WallpaperImage` los convierte en los píxeles de un `WriteableBitmap` en segundo plano. El tema elegido también es de cada perfil, y del caso sin nadie con sesión iniciada, en `Data\ThemeChoice\<offline XUID or Nobody>.txt`; uno sin elección sigue el tema de la Interfaz Xbox, que sin nadie con sesión iniciada es el aspecto propio de Silverdash. Los temas del editor se guardan por perfil en `Data\CustomTheme` y, los guardados para todos, en `Data\SavedThemes`.

**Multimedia**: la música y los videos se reproducen con el `MediaPlayer` del kit (FFmpeg, en `adkmedia.dll`, que se carga cuando se reproduce algo por primera vez), que abre un archivo de una unidad por su ruta de dispositivo y uno de un servidor multimedia por su URL. `LocalMediaServer`, un servidor HTTP en la propia consola (puerto 4602, con una clave generada en cada inicio en cada URL), sirve las imágenes y las transmisiones que retransmiten los plugins. Los servidores multimedia se encuentran con una búsqueda SSDP y se exploran a través de su ContentDirectory; `tests/dlna_server.py` es uno pequeño para probarlo.

**Imágenes** (`Services/MarketplaceArt.cs`): la carátula, el fondo, el banner y el icono vienen primero de [x360db](https://github.com/xenia-manager/x360db), de sus propias copias en GitHub Pages (`titles/<title ID>/artwork/`; las de un juego de Xbox original en su versión de Xbox Originals, como la tiene el Marketplace), guardadas como `Data\Art\<title ID>\x360db-<file>`, para lo que no está ya guardado del Marketplace (las imágenes guardadas de allí se quedan). La carátula de un juego de Xbox original que x360db no tiene viene de [xdb](https://github.com/xemu-project/xdb), la miniatura de 256 por 365 de su portada (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, así que 4D530002 es `MS/002`), con el Id. propio del juego, guardada como `xdb-boxartlg.jpg`; sin ellos, y para las capturas de pantalla, del Xbox Marketplace (`download.xbox.com` y el catálogo, por HTTP). Los detalles de un título (su nombre, descripción, género, desarrollador, editor y fecha de lanzamiento) también vienen del `info.json` de x360db, guardado como `x360db-info.json`, y del catálogo solo para un título que x360db no tiene. HTTPS pasa por el `HttpClient` de .NET (`Compat/Https.cs`), con el TLS del OpenSSL de `default.xex` y los certificados raíz de Mozilla en `ssl\cert.pem`. Un archivo que una fuente no tiene deja una marca `.missing`, que se vuelve a pedir después de 7 días, y una fuente a la que no se puede llegar se deja 2 minutos sin retrasar la otra. El `net.https <url>` del servidor de depuración hace una solicitud del mismo modo.

**Configuración del sistema** (`Services/ConsoleSettings.cs`): la Configuración de la consola de la Interfaz Xbox (dash 2.0.17559) leída y escrita como lo hace ella: las opciones de XConfig mediante `ExGetXConfigSetting`/`ExSetXConfigSetting` (categoría de usuario 3, categoría Xbox 7), las opciones del controlador de video (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` y el controlador del sistema para el control remoto. La Configuración de red (`Services/NetworkSettings.cs`, `Native/XNet.cs`) pasa por la configuración de red de xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, luego `XnpConfig`; xam la guarda cifrada en la categoría 5 de XConfig) y las opciones del adaptador inalámbrico (`XNetGetOpt`/`XNetSetOpt`); Estadísticas de red mide con los sockets de la consola, un eco UDP a `x1ds.xboxlive.com:3074`, una subida a `networktest.xboxlive.com` y una descarga HTTP desde `speedtest.xboxlive.com`, como lo hace la Interfaz Xbox. Información del sistema (`Services/SystemInfo.cs`) lee el número de serie y el Id. de la consola con `XeKeysGetKey`/`XeKeysGetConsoleID`, las versiones del kernel de sus exportaciones, y los códigos de soporte como los construye la Interfaz Xbox, excepto E y P: `XamPackageManagerGetAuthoritativeManifestVersion` hace caer la consola cuando una aplicación la llama, así que esos dos se omiten. Para una pantalla HDMI o DVI, la lista de resoluciones agrega los modos que da `VdEnumerateVideoModes`, y cuando no se pueden obtener, se muestra en su lugar la lista HDTV. Una resolución se registra con `VdSetDisplayModeOverride` como modo forzado, y `VdSetDisplayMode` pone entonces la salida en el modo que resulta de la configuración y de ese modo forzado. El kernel olvida el modo forzado cuando un título termina y calcula el modo solo a partir de la configuración, y por HDMI esta solo da modos de 60 Hz; por eso, un modo que no da (576p, 720p o 1080p a 50 Hz, o una temporización en prueba) se guarda en `Data\display-mode.txt` y se vuelve a establecer en cada inicio antes de que se abra la pantalla (`Services/DisplayModes.cs`), y se descarta cuando cambia el cable. Sus listas, las 83 zonas horarias, las 42 configuraciones regionales y las listas de idiomas, están en `ConsoleSettingsTables.cs`. Silverdash360 se reinicia entonces, para abrir su pantalla con el tamaño nuevo, y para una resolución guarda la anterior en `Data\display-trial.txt` para restaurarla a menos que el inicio en la nueva se confirme en 10 segundos. Al reiniciarse desde una página de configuración, vuelve a esa página a través de la sección Configuración y Configuración del sistema (`Data\settings-return.txt`), así que B regresa por el mismo camino. Los comandos de ajuste del controlador del sistema (el 0x95 de Control remoto) se envían sin búfer de respuesta: `HalSendSMCMessage` espera una respuesta con el kernel retenido, y ellos no envían ninguna. El `xconfig.get <category> <setting> <size>` y el `xconfig.av` del servidor de depuración los leen. `display.state` da el modo de la salida, el cable, los indicadores de video y los modos que acepta la pantalla; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` establece cualquier modo para el que el kernel tenga una temporización a esa frecuencia, como lo hace la configuración de pantalla (la opción de resolución y la temporización del cable, 0x2B), dice si la configuración por sí sola lo da, lo pone en uso y reinicia (con `test`, solo pregunta); `display.state` muestra el modo forzado vigente; `display.regs <index> [count]` lee los registros del controlador de pantalla; `display.clear` borra el modo forzado y el modo guardado.

**Actualizaciones**: la última versión viene de la API de GitHub por HTTPS, en un hilo en segundo plano, y su `Silverdash360-Xbox360-<version>.zip` se descarga en `_release` en la carpeta del panel, se comprueba con el tamaño y el SHA-256 de la versión, y se descomprime allí. Luego cada archivo se pone en su lugar cambiándole el nombre y el que reemplaza se mueve a `bak` (el sistema lo permite para un archivo en uso), junto con las DLL que el `files.txt` de la versión nueva no nombra, ya que el runtime de la consola carga todas las DLL de la carpeta; un fallo vuelve a poner los anteriores. Después el panel se reinicia. El `update.check`, el `update.verify` y el `update.install` del servidor de depuración lo prueban.

## Ampliarlo { #extending-it }

- **Otro aspecto**: implemente `IDashboardShell` y agréguelo con `ShellRegistry.Register` con un id; la opción `Shell` lo elige en el siguiente inicio (si no conoce el id, se inicia el hub). Un shell tiene su página de inicio y las páginas propias que quiera, y nombra sus secciones por id para el servidor de depuración y `ShellFlows`; dibuja a su manera las listas de `Lists/` y abre las páginas compartidas a través de `DashboardContext`. Cree un `ShellFlows` e indíquele cuándo se muestra y cuándo se deja la página de inicio, para que la pantalla de bienvenida, la prueba de pantalla y las actualizaciones se ofrezcan como en el hub. Un shell también se puede compilar aparte, como plugin: un ensamblado en `Shells\` junto a `default.xex` con `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, que haga referencia a la compilación de Silverdash sin copiarla (el repositorio Silverdash360-Blades es uno). Configuración ofrece entonces "Estilo del panel"; un archivo llamado `shell-hub` junto a `default.xex` inicia el hub diga lo que diga la opción.
- **Una nueva sección del hub**: implemente `IDashboardModule` (o derive de `DashboardModule`) y agréguela a `ModuleRegistry`, o llame a `ModuleRegistry.Register` antes de que se muestre el hub. Una sección proporciona una vista, un encabezado, un orden y una leyenda, y le pasa al hub los bordes izquierdo y derecho del pad direccional con `ForwardEdges`.
- **Una nueva opción básica**: agregue un `BasicSetting` a `BasicSettings.All` con `Since` uno mayor que el más reciente. Configuración la muestra, y la pantalla de bienvenida se abre una vez después de la actualización que la trae, con ella marcada como nueva.
- **Distinguir más aplicaciones de los juegos**: agregue un `ITitleClassifier` a `Library.Classifiers`. Los clasificadores se consultan en orden y gana la primera respuesta.
- **Otra fuente de contenido**: implemente `IContentSource`, por ejemplo para mostrar paquetes de un recurso compartido de red, y páselo a `Library`.
- **Una nueva vista de títulos**: el `TileGrid` del kit acepta cualquier `ITileTemplate`. Su `RowTemplate` crea filas a partir de una descripción `RowData`, y el `CoverTileTemplate` de aquí crea portadas.
