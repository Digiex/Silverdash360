# Instalación { #installing }

Silverdash360 es una sola descarga de [GitHub](https://github.com/Digiex/Silverdash360/releases/latest): una carpeta con todo lo que necesita, que usted copia a la consola.

## Qué necesita { #what-you-need }

- **Una Xbox 360 que ejecute homebrew** (RGH o JTAG). Silverdash360 no está firmado para una consola retail, así que no se inicia en una.
- **Una forma de copiar archivos a la consola**, como un cliente FTP o una unidad USB.

## 1. Descargarlo { #1-download-it }

En la [última versión](https://github.com/Digiex/Silverdash360/releases/latest), descargue **`Silverdash360-Xbox360-<version>.zip`**, como `Silverdash360-Xbox360-1.0.0.zip`, y extráigalo en una carpeta nueva llamada `Silverdash360`.

!!! note "¿Qué archivo?"
    Cada versión tiene varios zips. Para una instalación nueva en la consola, o para actualizarla a mano, solo necesita `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` es para las consolas que todavía ejecutan Silverdash360 0.5.0 o anterior: su actualizador lo toma por sí solo y pasa a la nueva versión (consulte [Actualización](updating.md#from-050-or-older)). No lo instale a mano.
    - `Silverdash360-<version>.zip` contiene los mismos archivos, para los scripts `install_updates` del antiguo paquete base. No lo necesita.
    - `Silverdash360-Windows-<version>.zip` es Silverdash360 para PC: consulte [En una PC](pc.md).

    El paquete base de Digiex ya no hace falta: el zip lo tiene todo, con su licencia en `LICENSE.md` y las del software que incluye en `THIRD-PARTY-NOTICES.md` y en la carpeta `licenses`.

## 2. Copiarlo a la consola { #2-copy-it-to-the-console }

Copie la carpeta `Silverdash360` al disco duro de la consola, por ejemplo a `Hdd1:\Apps\Silverdash360`, por FTP o desde una unidad USB.

## 3. Iniciarlo { #3-start-it }

Inicie `default.xex` de esa carpeta con su administrador de archivos o launcher. El primer inicio le da la bienvenida con algunas opciones básicas, como iniciar el servidor FTP con Silverdash360 (consulte [Pantalla de bienvenida](settings.md#welcome-screen)), y lee todos los paquetes de la consola, lo que tarda uno o dos minutos con una colección grande; los juegos y aplicaciones aparecen a medida que avanza, y los inicios posteriores son rápidos.

Silverdash360 guarda su configuración, la biblioteca que leyó y las carátulas que descargó en una carpeta `Data` junto a `default.xex`. Si elimina `Data`, empieza desde cero.

## Siguientes pasos { #next }

- Las nuevas versiones se instalan solas cuando usted lo indica: consulte [Actualización](updating.md).
- Para aprender a moverse, consulte [Cómo moverse](getting-around.md).
- Si algo no funciona bien, consulte [Solución de problemas](troubleshooting.md).
- Para compilar Silverdash360 usted mismo, consulte [Desarrollo](development.md).
