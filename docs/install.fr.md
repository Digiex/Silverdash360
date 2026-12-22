# Installation { #installing }

Silverdash360 tient en un seul téléchargement sur [GitHub](https://github.com/Digiex/Silverdash360/releases/latest) : un dossier avec tout ce qu'il lui faut, que vous copiez sur la console.

## Ce qu'il vous faut { #what-you-need }

- **Une Xbox 360 qui exécute du homebrew** (RGH ou JTAG). Silverdash360 n'est pas signé pour une console du commerce, il ne démarre donc pas sur une telle console.
- **Un moyen de copier des fichiers sur la console**, comme un client FTP ou un lecteur USB.

## 1. Le télécharger { #1-download-it }

Sur la page de la [dernière version](https://github.com/Digiex/Silverdash360/releases/latest), téléchargez **`Silverdash360-Xbox360-<version>.zip`**, par exemple `Silverdash360-Xbox360-1.0.0.zip`, et extrayez-le dans un nouveau dossier nommé `Silverdash360`.

!!! note "Quel fichier ?"
    Une version comporte plusieurs zips. Pour une nouvelle installation sur la console, ou pour une mise à jour à la main, il vous faut seulement `Silverdash360-Xbox360-<version>.zip`.

    - `AutoUpdate.zip` est destiné aux consoles qui utilisent encore Silverdash360 0.5.0 ou une version antérieure : leur programme de mise à jour le prend de lui-même et passe à la nouvelle version (consultez [Mise à jour](updating.md#from-050-or-older)). Ne l'installez pas à la main.
    - `Silverdash360-<version>.zip` contient les mêmes fichiers, pour les scripts `install_updates` de l'ancien paquet de base. Vous n'en avez pas besoin.
    - `Silverdash360-Windows-<version>.zip` est Silverdash360 pour PC : consultez [Sur un PC](pc.md).

    Le paquet de base de Digiex n'est plus nécessaire : le zip contient tout, avec sa licence dans `LICENSE.md` et celles des logiciels qu'il contient dans `THIRD-PARTY-NOTICES.md` et le dossier `licenses`.

## 2. Le copier sur la console { #2-copy-it-to-the-console }

Copiez le dossier `Silverdash360` sur le disque dur de la console, par exemple dans `Hdd1:\Apps\Silverdash360`, par FTP ou depuis un lecteur USB.

## 3. Le lancer { #3-start-it }

Lancez `default.xex` dans ce dossier avec votre gestionnaire de fichiers ou votre lanceur. Le premier démarrage vous accueille avec quelques paramètres de base, comme le démarrage du serveur FTP avec Silverdash360 (consultez [Écran d'accueil](settings.md#welcome-screen)), et lit tous les paquets de la console, ce qui prend une minute ou deux avec une grande collection ; les jeux et applications apparaissent au fur et à mesure, et les démarrages suivants sont rapides.

Silverdash360 garde ses paramètres, la bibliothèque qu'il a lue et les jaquettes qu'il a téléchargées dans un dossier `Data` à côté de `default.xex`. Si vous supprimez `Data`, il repart de zéro.

## Ensuite { #next }

- Les nouvelles versions s'installent d'elles-mêmes quand vous le décidez : consultez [Mise à jour](updating.md).
- Pour prendre vos repères, consultez [Se déplacer](getting-around.md).
- Si quelque chose ne va pas, consultez [Dépannage](troubleshooting.md).
- Pour compiler Silverdash360 vous-même, consultez [Développement](development.md).
