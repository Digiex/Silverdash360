# Silverdash360

Silverdash360 es un panel para la Xbox 360: muestra los juegos y aplicaciones de la consola, con sus carátulas, y los inicia. También reproduce su música, videos e imágenes, desde las unidades de la consola y desde servidores multimedia de su red, y comparte las unidades de la consola por FTP. Está escrito en C# sobre la propia plataforma Silverlight de la consola con [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Inicio](images/home.webp) | ![Juegos como carátulas](images/games-covers.webp) |
| Inicio: lo último que jugó y las aplicaciones | Un estante de carátulas, con un encabezado para cada letra |
| ![Juegos como lista](images/games-list.webp) | ![Detalles del título](images/title-details.webp) |
| El mismo estante como lista | Los detalles y logros de un título |
| ![Multimedia](images/media.webp) | ![Perfil](images/profile.webp) |
| Las unidades, los servidores multimedia y los videos descargados | Su perfil y los títulos que ha jugado |
| ![Buscar](images/search.webp) | ![Configuración](images/settings.webp) |
| Búsqueda mientras escribe | Configuración |
| ![Tema](images/theme.webp) | ![Editor de temas](images/theme-editor.webp) |
| Temas | El editor de temas |

## Qué hace

- **Juegos y aplicaciones**: todo lo instalado en el disco duro y en las unidades USB, Juegos bajo demanda, Arcade, Indie y demos, juegos de la Xbox original y homebrew en las carpetas `Apps` y `Games`, con carátulas y detalles de la tienda del Xbox Marketplace. [Juegos y aplicaciones](games-and-apps.md)
- **Seguir jugando**: los últimos títulos que jugó, y el disco de la unidad, en la página de inicio.
- **Multimedia**: música, videos e imágenes de las unidades, de discos de datos y de servidores multimedia DLNA como Plex, y los videos que descargó de Xbox LIVE. [Multimedia](media.md)
- **Su perfil**: gamertag, gamerscore y logros. Cada perfil tiene sus propias partidas guardadas, su tema y sus títulos jugados, y Silverdash360 detecta cuando usted inicia o cierra sesión desde la Guía. También funciona sin nadie con sesión iniciada. [Cómo moverse](getting-around.md#me)
- **Temas**: los temas del panel de la consola con sus fondos, sus temas integrados Spectrum, Day y Night, los colores Blades del primer panel y un editor de temas para combinar los suyos, cada perfil con el suyo. [Configuración](settings.md#themes)
- **Servidor FTP, explorador de archivos y almacenamiento**: las unidades de la consola por la red, todos sus archivos y lo que ocupa el espacio. [Configuración](settings.md)
- **Actualizaciones**: avisa cuando hay una nueva versión y la instala. [Actualización](updating.md)
- **Pantalla de bienvenida**: la configuración básica en el primer inicio, y las opciones nuevas después de una actualización. [Configuración](settings.md#welcome-screen)

## Primeros pasos

1. [Instálelo](install.md): necesita una Xbox 360 que ejecute homebrew, el paquete base de Digiex y la última actualización de GitHub.
2. Aprenda a moverse: [Cómo moverse](getting-around.md) explica los controles.
3. Si algo no funciona bien, consulte [Solución de problemas](troubleshooting.md), y [notifíquelo](issues.md) en GitHub si no aparece allí. Las ideas para nuevas funciones también van allí.

Silverdash360 está hecho por [Digiex](https://digiex.net). Su código fuente está en [GitHub](https://github.com/Digiex/Silverdash360); consulte [Desarrollo](development.md) para compilarlo usted mismo. Las contribuciones y las pull requests son bienvenidas: consulte [Contribuir](contributing.md).
