# Contribuir { #contributing }

Las contribuciones son bienvenidas: correcciones, funciones, documentación, pruebas en su consola y buenos informes de errores. Las pull requests van a [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Formas de ayudar { #ways-to-help }

- **Notifique problemas e ideas** en [GitHub Issues](https://github.com/Digiex/Silverdash360/issues): consulte [Problemas e ideas](issues.md).
- **Haga pruebas en su consola**, sobre todo con una colección grande, unidades USB, servidores multimedia o temas que otros quizá no tengan, y diga qué funciona y qué no.
- **Tradúzcalo** a su idioma: consulte [Traducción](translating.md).
- **Mejore la documentación**: cada página tiene un enlace de edición a su archivo en la carpeta `docs`.
- **Corrija algo o agregue una función** con una pull request.

## Antes de empezar { #before-you-start }

Para una corrección pequeña, basta con una pull request. Para una función nueva o un cambio más grande, abra primero un [issue](https://github.com/Digiex/Silverdash360/issues), o comente en uno que ya exista, para que podamos acordar cómo debe funcionar antes de que le dedique tiempo. Los issues con las etiquetas [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) y [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) son un buen punto de partida.

## Hacer un cambio { #making-a-change }

1. Haga un fork del repositorio y cree una rama a partir de `master`.
2. Prepare la compilación: ejecute `.\tools\Configure.ps1`, que encuentra o clona el SDK de [Silverlight360](https://github.com/Digiex/Silverlight360) y lo configura, y cree un runtime usted mismo (consulte [Desarrollo](development.md#building) y [El runtime](development.md#the-runtime)).
3. Haga el cambio, con el estilo del código que lo rodea.
4. Pruébelo en una consola que ejecute homebrew, o en [xenia-edge](development.md#running-in-xenia-edge): una compilación Debug, `tools\deploy.py` para ponerla en la consola, y las pruebas de `tests` (consulte [Servidor de depuración y pruebas](development.md#debug-server-and-tests)).
5. Actualice la documentación en `docs` cuando cambie lo que los usuarios ven o hacen.
6. Abra una pull request contra `master`.

## Pull requests { #pull-requests }

- Limite cada una a un solo cambio, para que sea fácil de revisar; una corrección y una función no relacionada son dos pull requests.
- Diga qué cambia y por qué, qué issue corrige (`Fixes #12`) y cómo lo probó: en qué consola o en xenia, y qué conjuntos de pruebas pasaron.
- Las capturas de pantalla ayudan para todo lo que se ve en pantalla: `tools\screenshot.py` las toma de una compilación Debug en ejecución (consulte el [README de las pruebas](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Los mensajes de commit dicen qué hace el cambio, en una primera línea corta, como "Keep a theme pick for each profile".
- Tiene que compilar con `tools\Build.ps1 -Release` sin advertencias nuevas.

## Lo que no puede entrar { #what-cant-go-in }

- **El runtime y los archivos de la aplicación donante**: `default.xex`, `xcoreclr.dll`, los ensamblados del framework y cualquier otra cosa de la aplicación de Plex o de Microsoft. No le corresponde a Digiex distribuirlos, así que nunca van en el repositorio ni en una versión en GitHub.
- **Código o archivos del SDK de Xbox 360** o de proyectos de otras personas cuyas licencias no lo permitan.
- **Nada tomado del firmware de una consola**, como los archivos de su panel: Silverdash360 los lee en la consola en su lugar.

## Licencia { #license }

Silverdash360 se distribuye bajo la [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) con una condición adicional. Al abrir una pull request, acepta que su contribución se distribuya bajo los mismos términos.

## Preguntas { #questions }

Pregunte en el [hilo de Silverdash360 en Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), o en el issue en el que está trabajando.
