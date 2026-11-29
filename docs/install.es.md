# Instalación

Silverdash360 viene en dos partes: un paquete base con todo lo que necesita para ejecutarse, del [hilo de Silverdash360 en Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), y los archivos de la última actualización de [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), que se copian encima.

## Qué necesita

- **Una Xbox 360 que ejecute homebrew** (RGH o JTAG). Silverdash360 no está firmado para una consola retail, así que no se inicia en una.
- **Una forma de copiar archivos a la consola**, como un cliente FTP o una unidad USB.

## 1. Descargar el paquete base

Descargue el paquete base, como `Silverdash360-0.1.2-console.zip`, del primer mensaje del [hilo de Silverdash360 en Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), y extráigalo. Contiene una carpeta `Silverdash360` con todo lo que Silverdash360 necesita.

## 2. Agregar la última actualización

El paquete base no se actualiza con cada versión, así que agréguele los archivos de la más reciente. Junto a su carpeta `Silverdash360` hay dos scripts que lo hacen: descargan la última versión de GitHub, la comprueban y colocan sus archivos en la carpeta:

- **Windows 10 o posterior**: haga doble clic en `install_updates.cmd`.
- **macOS 12 o posterior**: haga doble clic en `install_updates.command`. Si macOS indica que no puede comprobar si contiene software malicioso, haga clic derecho en él, elija **Abrir** y luego **Abrir** otra vez; o ejecute `bash install_updates.command` en Terminal.

Dejan fuera las imágenes nativas, igual que la actualización desde la consola, cuando el runtime del paquete no es aquel para el que se crearon. Vuelva a ejecutar uno siempre que haya una versión más reciente, antes de copiar la carpeta a la consola.

O a mano:

1. Descargue el zip de la [última versión](https://github.com/Digiex/Silverdash360/releases/latest) en GitHub, como `Silverdash360-0.1.2.zip`.
2. Extraiga todo su contenido en la carpeta `Silverdash360` del paquete base, reemplazando los archivos que haya. Puede omitir `LICENSE.md`, `INSTALL.txt` y `NativeImage.txt`.

Si la última versión es la misma que la del paquete base, no hay nada que agregar.

## 3. Copiarlo a la consola

Copie la carpeta `Silverdash360` al disco duro de la consola, por ejemplo a `Hdd1:\Apps\Silverdash360`, por FTP o desde una unidad USB.

## 4. Iniciarlo

Inicie `default.xex` de esa carpeta con su administrador de archivos o launcher. El primer inicio le da la bienvenida con algunas opciones básicas, como iniciar el servidor FTP con Silverdash360 (consulte [Pantalla de bienvenida](settings.md#welcome-screen)), y lee todos los paquetes de la consola, lo que tarda uno o dos minutos con una colección grande; los juegos y aplicaciones aparecen a medida que avanza, y los inicios posteriores son rápidos.

Silverdash360 guarda su configuración, la biblioteca que leyó y las carátulas que descargó en una carpeta `Data` junto a `default.xex`. Si elimina `Data`, empieza desde cero.

## Siguientes pasos

- Las nuevas versiones se instalan solas cuando usted lo indica: consulte [Actualización](updating.md).
- Para aprender a moverse, consulte [Cómo moverse](getting-around.md).
- Para compilar Silverdash360 usted mismo, o crear el paquete base a partir de la aplicación sobre la que se ejecuta, consulte [Desarrollo](development.md).
