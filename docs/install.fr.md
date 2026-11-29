# Installation

Silverdash360 se compose de deux parties : un paquet de base avec tout ce qu'il faut pour le faire fonctionner, issu du [fil Silverdash360 sur Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), et les fichiers de la dernière mise à jour sur [GitHub](https://github.com/Digiex/Silverdash360/releases/latest), qui viennent par-dessus.

## Ce qu'il vous faut

- **Une Xbox 360 qui exécute du homebrew** (RGH ou JTAG). Silverdash360 n'est pas signé pour une console du commerce, il ne démarre donc pas sur une telle console.
- **Un moyen de copier des fichiers sur la console**, comme un client FTP ou un lecteur USB.

## 1. Télécharger le paquet de base

Téléchargez le paquet de base, par exemple `Silverdash360-0.1.2-console.zip`, depuis le premier message du [fil Silverdash360 sur Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), et extrayez-le. Il contient un dossier `Silverdash360` avec tout ce dont Silverdash360 a besoin.

## 2. Ajouter la dernière mise à jour

Le paquet de base n'est pas mis à jour à chaque version, ajoutez-y donc les fichiers de la plus récente. À côté de son dossier `Silverdash360` se trouvent deux scripts qui le font : ils téléchargent la dernière version publiée sur GitHub, la vérifient et placent ses fichiers dans le dossier :

- **Windows 10 ou ultérieur** : double-cliquez sur `install_updates.cmd`.
- **macOS 12 ou ultérieur** : double-cliquez sur `install_updates.command`. Si macOS indique qu'il ne peut pas vérifier l'absence de logiciel malveillant, faites un clic droit dessus, choisissez **Ouvrir**, puis de nouveau **Ouvrir** ; ou exécutez `bash install_updates.command` dans le Terminal.

Comme la mise à jour sur la console elle-même, ils laissent de côté les images natives lorsque le runtime du paquet n'est pas celui pour lequel elles ont été créées. Relancez l'un d'eux chaque fois qu'une version plus récente sort, avant de copier le dossier sur la console.

Ou à la main :

1. Téléchargez le zip de la [dernière version](https://github.com/Digiex/Silverdash360/releases/latest) sur GitHub, par exemple `Silverdash360-0.1.2.zip`.
2. Extrayez tout son contenu dans le dossier `Silverdash360` du paquet de base, en remplaçant les fichiers qui s'y trouvent. `LICENSE.md`, `INSTALL.txt` et `NativeImage.txt` peuvent être laissés de côté.

Si la dernière version est la même que celle du paquet de base, il n'y a rien à ajouter.

## 3. Le copier sur la console

Copiez le dossier `Silverdash360` sur le disque dur de la console, par exemple dans `Hdd1:\Apps\Silverdash360`, par FTP ou depuis un lecteur USB.

## 4. Le lancer

Lancez `default.xex` dans ce dossier avec votre gestionnaire de fichiers ou votre lanceur. Le premier démarrage vous accueille avec quelques paramètres de base, comme le démarrage du serveur FTP avec Silverdash360 (consultez [Écran d'accueil](settings.md#welcome-screen)), et lit tous les paquets de la console, ce qui prend une minute ou deux avec une grande collection ; les jeux et applications apparaissent au fur et à mesure, et les démarrages suivants sont rapides.

Silverdash360 garde ses paramètres, la bibliothèque qu'il a lue et les jaquettes qu'il a téléchargées dans un dossier `Data` à côté de `default.xex`. Si vous supprimez `Data`, il repart de zéro.

## Ensuite

- Les nouvelles versions s'installent d'elles-mêmes quand vous le décidez : consultez [Mise à jour](updating.md).
- Pour prendre vos repères, consultez [Se déplacer](getting-around.md).
- Pour compiler Silverdash360 vous-même, ou créer le paquet de base à partir de l'application sur laquelle il s'exécute, consultez [Développement](development.md).
