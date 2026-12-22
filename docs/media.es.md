# Multimedia { #media }

La sección **multimedia** muestra dónde están su música, sus videos y sus imágenes:

![Multimedia](images/media.webp)


- **Las unidades**: el disco duro, las unidades USB y un disco de datos.
- **Servidores multimedia** de su red que comparten por DLNA, como Windows Media Player, Plex y Kodi. Se buscan mientras permanece en la sección multimedia.
- **Videos descargados**: las películas, series y tráilers que descargó de Xbox LIVE, con sus imágenes. Un video descargado después del último uso de **Actualizar biblioteca** en configuración aparece después del siguiente.
- **Reproducir disco**, con una película en DVD o un juego en la unidad.

Una fuente se abre como carpetas. LB y RB las filtran: todo, música, videos o imágenes.

## Reproducción { #playing }

A en una canción o un video lo reproduce, y luego el resto de su tipo en la carpeta. Mientras se reproduce:

| Botón | |
|---|---|
| A | Reproduce y pausa |
| LB y RB | 10 segundos atrás y adelante |
| X e Y | El anterior y el siguiente de la carpeta |
| Izquierda y derecha, el stick izquierdo, o LT y RT | Se mueve por la barra, más rápido cuanto más empuje o apriete; la reproducción sigue desde allí en cuanto suelta |
| Abajo, luego izquierda y derecha | Va a los botones debajo de la barra; A presiona uno, arriba vuelve a la barra |
| Stick derecho, presionado | Muestra y oculta los detalles: formatos, tasas de bits y cuadros por segundo |
| B | Vuelve atrás |

Los controles aparecen cuando presiona un botón y desaparecen después de cuatro segundos de video. Mientras se reproduce un video, el protector de pantalla de la consola no se activa. Un video se pausa mientras la Guía está abierta y continúa cuando la cierra; la música sigue sonando.

**Un control remoto** también funciona, el de Xbox o uno para Windows Media Center: sus botones de reproducir, pausar, detener, saltar, avance rápido y rebobinar hacen lo que indican en el reproductor y en una presentación. En el resto de Silverdash360, reproducir abre lo seleccionado, los botones de saltar van a la sección siguiente o a la anterior, y avance rápido y rebobinar se mueven una pantalla por un estante: consulte [Controles](getting-around.md#controls).

### Pistas de audio y subtítulos { #audio-tracks-and-subtitles }

Cuando un video tiene más de una pista de audio, o tiene subtítulos, los botones para ellos están después de los demás, debajo de la barra. A en uno muestra las pistas. Silverdash360 recuerda el idioma que elige y lo usa en los siguientes videos que lo tengan; hasta que elija uno, el sonido está en el idioma de la consola cuando lo hay, y solo se muestran los subtítulos marcados como forzados.

Los subtítulos pueden estar en el archivo (SRT, ASS, SSA, WebVTT y texto MP4), o en un archivo propio junto al video con el mismo nombre, como `Film.srt` o `Film.en.srt` para `Film.mkv`. Se muestran como texto sin formato. Los subtítulos que son imágenes, como en los DVD y Blu-ray, no se muestran.

Las imágenes pasan a la izquierda y a la derecha, y A inicia una presentación.

## Formatos { #formats }

- **Video**: archivos MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV y OGV, con video H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 y otros comunes.
- **Música**: MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 y DTS.
- **Imágenes**: JPEG y PNG.

No hay que instalar nada en la consola para ellos. Los archivos RealMedia aparecen atenuados y no se reproducen.

El 720p se reproduce bien, también en HEVC; el 1080p depende del archivo, y uno con una tasa de bits alta puede perder cuadros o entrecortarse. Los formatos de Windows Media se han probado poco en una consola hasta ahora.

## Servidores multimedia { #media-servers }

Los archivos de un servidor multimedia se reproducen directamente desde el servidor. Cuando el servidor ofrece un archivo en más de una forma, Silverdash360 toma la primera que la consola puede reproducir sin retrasarse. Si un servidor deja de responder durante 15 segundos, se abandona el intento, y si corta la conexión, se le vuelve a pedir. Si el suyo no aparece:

- Compruebe que tiene activado el uso compartido DLNA. En Plex es **Settings, DLNA, Enable the DLNA server**.
- La consola y el servidor deben estar en la misma red, y la red tiene que dejar pasar multicast, que algunas configuraciones Wi-Fi bloquean.
