# Traducción { #translating }

Silverdash360 se puede mostrar en cualquier idioma para el que haya una traducción. Guarda sus textos como lo hacen las propias aplicaciones de la consola (la de Viaplay, por ejemplo): el inglés está integrado en `Silverdash360.dll`, y cada traducción es un archivo `Strings.<language>.resources` junto a `default.xex`. Un texto que una traducción aún no tiene se muestra en inglés.

Tiene traducciones a todos los idiomas que tiene el propio panel de la Xbox 360, y siete más:

| | |
|---|---|
| Los del panel | Alemán, chino (simplificado y tradicional), coreano, español (Latinoamérica y España), francés, italiano, japonés, neerlandés, noruego, polaco, portugués (Brasil y Portugal), ruso, sueco, turco |
| Más | Checo, danés, eslovaco, finés, griego, húngaro, ucraniano |

Se hicieron con traducción automática, así que necesitan la revisión de un hablante nativo: las correcciones son muy bienvenidas (consulte [Hacer una traducción](#making-a-translation)).

## Qué idioma se muestra { #which-language-is-shown }

**Idioma** en configuración, y en la pantalla de bienvenida, lo elige. **Igual que la consola**, lo predeterminado, lo elige como lo hacen las propias aplicaciones de la consola:

1. El idioma de la configuración regional de la consola, para Suecia y Noruega, y para los países en cuyo idioma la consola no tiene menús: sueco, noruego, danés, finés, griego, húngaro, eslovaco o checo cuando la consola está configurada para Suecia, Noruega, Dinamarca, Finlandia, Grecia, Hungría, Eslovaquia o la República Checa, sea cual sea su idioma. La consola no tiene Ucrania, así que el ucraniano se elige en Idioma, en la configuración.
2. El idioma de la consola con su país, como `pt-br` para el portugués de Brasil, y luego el idioma solo (`pt`).
3. El inglés, cuando no hay traducción para ninguno de ellos.

Elegir otro idioma reinicia Silverdash360 en él. El idioma elegido se guarda con el resto de la configuración; una traducción que ya no está vuelve al de la consola.

Los controles que vienen con la plataforma Silverlight, como la barra del reproductor de video, siguen el mismo idioma, desde el `Microsoft.Xbox.Strings.<culture>.resources` del runtime. El runtime los tiene en 18 idiomas: danés, neerlandés, inglés, finés, francés (Francia y Canadá), alemán, italiano, japonés, coreano, noruego, polaco, portugués (Brasil), ruso, español (España y México), sueco y chino (Hong Kong). Consulte [Los textos de la plataforma](#the-platforms-strings) para los demás.

## Hacer una traducción { #making-a-translation }

Los textos están en [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` es el inglés. Una traducción es una copia de él con el nombre de su idioma:

1. Copie `Strings.resx` a `Strings.<code>.resx`, como `Strings.fi.resx`. El código es el del idioma, en minúsculas: `fi`, `de`, `pt-br`. Silverdash360 busca estos:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Otro hay que agregarlo a `Known` en `src/Silverdash360/Core/Languages.cs`.

2. Traduzca cada `<value>`, y deje los `name` como están. El `<comment>` de cada texto dice dónde aparece, cuando no es evidente. Los textos que omita se muestran en inglés, así que una traducción se puede hacer por partes.
3. `Language.Name` es el nombre del idioma en sí mismo, como lo muestra la lista de idiomas: `suomi`, `Deutsch` (con mayúscula solo donde el idioma la usa).

### Variantes regionales { #regional-variants }

Cuando un idioma difiere entre países, un archivo es el idioma completo y otro, con el nombre de su país, tiene solo lo que ese país dice de otra forma. Cada texto del archivo del país tiene prioridad sobre el del idioma, y el del idioma sobre el inglés:

| Archivo | |
|---|---|
| `Strings.es.resx` | El español, como se escribe en Latinoamérica |
| `Strings.es-es.resx` | Lo que en España se dice de otra forma: `vídeo` por `video` |
| `Strings.pt.resx` | El portugués, como se escribe en Brasil |
| `Strings.pt-pt.resx` | Lo que en Portugal se dice de otra forma: `ecrã` por `tela`, `ficheiro` por `arquivo` |

Una consola configurada para un país elige su archivo, así que una consola en español en España muestra `es-es` sobre `es`, y una en México o Argentina `es`. El `Language.Name` de cada archivo nombra su variante, como las muestra la lista de idiomas: `español (España)`, `español (Latinoamérica)`. Ponga en el archivo de un país solo los textos que difieren, y su `Language.Name`; `tools/strings.py check` indica cuántos propios tiene.

Lo que se deja como está:

- `{0}`, `{1}` y así sucesivamente, los valores que se insertan: un nombre, un tamaño, una cantidad. Se pueden mover dentro de la frase.
- En las leyendas de botones de la parte inferior de una página (`A select   B back`), los nombres de los botones: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` y `BACK`, y `LEFT`, `RIGHT`, `UP` y `DOWN`, que se dibujan como flechas. Después de una tecla o de un botón de un control remoto, se muestran como los de ese dispositivo. Cada elemento empieza con sus botones, y tres espacios separan los elementos: `A valitse   B takaisin`. Una frase que nombra un botón (`Press A to ...`) conserva el nombre una vez, como palabra aparte, por la misma razón.
- `Controls.Keyboard.Letters` son las teclas del teclado de búsqueda, en orden, diez por fila: las letras de su idioma y luego los dígitos, como `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` para el finés o el sueco. La búsqueda ignora los acentos, así que las letras simples también encuentran nombres con acentos, e Y en la página de búsqueda abre el teclado propio de la consola para todo lo demás.
- `Format.Date` y `Format.DateTime` son cómo se escribe una fecha, en el formato personalizado de .NET: `dd.MM.yyyy` y `dd.MM.yyyy HH:mm` para el finés. Deje las letras de las partes (`dd`, `MM`, `yyyy`, `HH`, `mm`) y cambie el orden y lo que hay entre ellas.

Un texto para una cantidad tiene una clave para cada forma que toma la cantidad: `.One` y `.Other` en inglés (`{0} title`, `{0} titles`). Un idioma puede tener otras:

| Idioma | Formas |
|---|---|
| La mayoría, como el alemán, el finés, el sueco, el español, el portugués europeo | `.One` (1), `.Other` |
| Francés, portugués de Brasil | `.One` (0 y 1), `.Other` |
| Japonés, coreano, chino, turco | Solo `.Other` |
| Polaco | `.One` (1), `.Few` (2 a 4, 22 a 24...), `.Many` (el resto) |
| Ruso, ucraniano | `.One` (1, 21, 31...), `.Few` (2 a 4, 22 a 24...), `.Many` (el resto) |
| Checo, eslovaco | `.One` (1), `.Few` (2 a 4), `.Other` |

Agregue las formas que necesita su idioma, como `Shelf.Titles.Few`; una que no tiene usa `.Other`.

## Probarla { #trying-it }

Sin compilar, `tools/strings.py` crea el archivo que lee Silverdash360:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Copie el `Strings.fi.resources` que escribe a la carpeta de Silverdash360 en la consola, junto a `default.xex` (por FTP, por ejemplo), reinicie Silverdash360 y elija el idioma en Configuración > **Idioma**.

Una compilación pone todas las traducciones en el paquete por sí sola (`.\tools\Build.ps1`), y las versiones las incluyen, así que una actualización también las trae.

Revise una traducción antes de enviarla:

```
python tools/strings.py check
```

Indica cuando una traducción tiene una clave que el inglés no tiene, o un texto con otros `{0}` que los del inglés, y cuántos textos siguen en inglés. Para los desarrolladores, también comprueba que cada clave que usa el código está en `Strings.resx`, y que se usa cada una de las que hay allí.

Envíe una traducción como pull request (consulte [Contribuir](contributing.md)), o adjúntela a un issue.

## Los textos de la plataforma { #the-platforms-strings }

Los controles de la plataforma tienen sus propios textos, el `Microsoft.Xbox.Strings.<culture>.resources` del runtime. Son de Microsoft, de la aplicación donante, así que no están en el repositorio, pero sus traducciones sí pueden estar: póngalas en `src/Silverdash360/Strings/Microsoft.Xbox` como `Microsoft.Xbox.Strings.<culture>.resx`, con un idioma y un país, como `cs-cz` o `pt-pt`. La compilación las pone en el paquete junto a las del runtime, y una para una cultura que el runtime tiene tiene prioridad sobre la del runtime.

Para empezar una a partir del inglés del runtime, con su perfil de runtime creado:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Escribe `Microsoft.Xbox.Strings.en-us.resx` en `src/Silverdash360/Strings/Microsoft.Xbox/base`, que git ignora. Cópielo fuera de `base`, cámbiele el nombre para la cultura y tradúzcalo. Deje las claves que terminan en `Runes`, las letras que ofrece el control de teclado propio de la plataforma, como letras: agrégueles las de su idioma (`abcdefghijklmnopqrstuvwxyzåäö`).

Los controles eligen primero la cultura del idioma mostrado con el país de la consola (`pt-br` en una consola brasileña), luego la habitual del idioma (`fi-fi`), y luego `en-us`.

Los textos de depuración de la plataforma, los mensajes de las excepciones que lanzan sus controles, se quedan en inglés. El runtime los lee solo de `Microsoft.Xbox.DebugStrings.resources`, y no deja que una aplicación elija otro idioma para ellos. Solo aparecen en los registros. `tools/strings.py sdk` también los escribe en `base`, como `Microsoft.Xbox.DebugStrings.resx`, para leerlos.

## Comprobar que todo está traducido { #testing-that-everything-is-translated }

`tools/strings.py pseudo` escribe un idioma de prueba, `qps`: todos los textos en inglés, entre corchetes, con acentos. El texto que aparece sin ellos en una página no se pasó a los textos. Después de una compilación Debug:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

lo escribe en el paquete, con los controles de la plataforma también, así que `.\tools\Run.ps1 -Install` y `tools\deploy.py` lo incluyen; elija **Pseudo [qps]** en Configuración > **Idioma**. El `lang.state` del servidor de depuración indica qué idioma se muestra y cuántos textos tiene, y `lang.pick <code>` elige uno para el siguiente inicio.

## Revisar una traducción { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` toma las pantallas de una traducción en xenia, con la biblioteca de prueba en los estantes, y revisa en cada una el texto que no cabe: más ancho que el espacio que tiene, así que se corta en el borde. Después de una compilación Debug:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Pone las pantallas lado a lado, el inglés primero, en `index.html` en su carpeta (`%TEMP%\silverdash-screenshots\review`), con cada texto que no cabe indicado bajo su pantalla con la clave de su texto, como `Settings.FileBrowser.Detail`, y todos ellos al principio. Acorte ese texto. El `ui.clipped` del servidor de depuración hace la misma revisión en lo que haya en pantalla, también en una consola, para las pantallas que xenia no puede mostrar, como Configuración del sistema.

## Chino, japonés y coreano { #chinese-japanese-and-korean }

El runtime Silverlight de la consola tiene fuentes para el japonés y el coreano (Xbox JK) y el chino tradicional (Xbox TC), pero no para el chino simplificado. Silverdash360 muestra el chino simplificado en Noto Sans SC (SIL Open Font License), reducida a los caracteres que usan sus textos, en `src/Silverdash360/Assets/Fonts`. Después de que cambien los textos en chino simplificado, vuelva a crearla a partir de Noto Sans SC (`ofl/notosanssc` en [Google Fonts](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` indica cuando un texto tiene un carácter que la fuente no tiene.

## Traducir la documentación { #translating-the-docs }

Estas páginas también pueden estar en otros idiomas: la traducción de una página está junto a ella, con el nombre de su idioma, como `docs/install.es.md` es `docs/install.md` en español, publicada en `/es/install/`. Inicio, Instalación y Actualización están en todos los idiomas en los que está la aplicación, con el español y el portugués como uno cada uno (el chino es `zh_TW` y `zh_CN` aquí: el tema del sitio solo acepta letras y `_` en el nombre de un idioma). Mantenga los enlaces de una página traducida como los de la página en inglés (`install.md`, `images/home.webp`): van a la página en el mismo idioma donde la hay, y a la página en inglés donde no. Nombre lo que aparece en pantalla como lo hace la traducción de la aplicación. Un idioma que el sitio aún no tiene se agrega a los `languages` del plugin `i18n` en `mkdocs.yml`, con los nombres de su navegación, y las palabras del tema (Search docs, Previous, Next...) a `tools/docs_theme_words.json` para un idioma en el que el tema no las tiene todas.

Las capturas de pantalla de una página traducida están en su idioma: `images/home.es.webp` en lugar de `images/home.webp`. `tools/Screenshots.ps1` las toma en xenia, con la biblioteca de prueba en los estantes, después de una compilación Debug:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
