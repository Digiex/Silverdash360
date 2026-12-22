# Mise à jour { #updating }

Silverdash360 cherche une nouvelle version sur GitHub quelques secondes après son démarrage, dès que vous laissez la manette tranquille un instant. La console doit être connectée à Internet ; Xbox LIVE n'est pas nécessaire.

Quand une nouvelle version est disponible, il affiche ses nouveautés et demande :

| Choix | |
|---|---|
| **Mettre à jour** | Télécharge la nouvelle version, l'installe et la lance. |
| **Plus tard** (ou B) | Redemande au prochain démarrage de Silverdash360. |
| **Ignorer cette version** | Ne redemande plus pour cette version. Une version plus récente est proposée comme d'habitude. |

**Rechercher des mises à jour** dans les paramètres cherche à tout moment, et propose aussi une version que vous avez ignorée.

## Comment une mise à jour s'installe { #how-an-update-installs }

Silverdash360 télécharge le fichier `Silverdash360-Xbox360-<version>.zip` de la version et, avant toute modification, le vérifie par rapport à la version publiée sur GitHub : sa taille et son SHA-256 doivent correspondre. Il place ensuite chaque nouveau fichier à côté de celui qu'il remplace, les échange et redémarre. Le zip contient Silverdash360 en entier, y compris le runtime sur lequel il s'exécute et son code compilé : tout est donc remplacé ensemble. Si une étape échoue, les anciens fichiers sont remis en place et il continue comme avant. Vos paramètres et votre bibliothèque dans le dossier `Data` ne changent pas.

Les fichiers qu'il remplace, et les bibliothèques que la nouvelle version n'utilise plus, vont dans un dossier `bak` à côté de `default.xex`. Il conserve la version que vous aviez jusqu'à la mise à jour suivante, vous pouvez donc [y revenir](troubleshooting.md#going-back-to-the-version-before). Vous pouvez le supprimer.

## Depuis la version 0.5.0 ou antérieure { #from-050-or-older }

Les versions jusqu'à la 0.5.0 s'exécutent sur Silverlight. Leur programme de mise à jour ne peut pas installer directement la nouvelle version ; cela se fait donc en deux étapes, automatiques l'une et l'autre :

1. L'ancienne version propose la mise à jour comme d'habitude. **Mettre à jour** installe le fichier `AutoUpdate.zip` de la version, une dernière version Silverlight (0.5.2) dont le seul rôle est de faire la transition, et la lance.
2. Quelques secondes après l'affichage de l'écran principal, la 0.5.2 télécharge `Silverdash360-Xbox360-<version>.zip`, l'installe sans rien demander et lance la nouvelle version. Cela prend une minute ou deux, davantage depuis un lecteur USB.

Si vous avez déjà la 0.5.1, elle ne peut pas télécharger la nouvelle version : [mettez à jour à la main](#updating-by-hand). Vos paramètres sont conservés.

Ne touchez pas à la console tant que la nouvelle version n'a pas démarré. En cas de problème, comme une coupure du réseau, la 0.5.2 le signale et continue de fonctionner. À son démarrage suivant, elle affiche l'écran de mise à jour, où **Mettre à jour** essaie de nouveau. Si Silverdash360 se ferme pendant la transition au lieu de redémarrer, lancez-le vous-même : il reprend là où il en était.

Si l'écran reste noir ou figé plus de deux minutes au moment où une version lance la suivante, éteignez la console et rallumez-la ; la transition reprend d'elle-même. Cela a été constaté sur des consoles qui lancent Silverdash360 avec DashLaunch et chargent un plugin stealth (Proto).

Vos paramètres, votre bibliothèque et vos thèmes sont conservés. L'ancienne version, runtime compris, est dans le dossier `bak`. L'écran d'accueil s'affiche une fois de plus, avec les paramètres qui sont nouveaux.

## Mettre à jour à la main { #updating-by-hand }

Sans connexion Internet sur la console, faites la mise à jour sur un PC et copiez les fichiers :

1. Téléchargez `Silverdash360-Xbox360-<version>.zip` depuis la [dernière version](https://github.com/Digiex/Silverdash360/releases/latest) sur GitHub.
2. Extrayez-le, et copiez ses fichiers par-dessus le dossier `Silverdash360` de la console, en remplaçant les fichiers qui s'y trouvent.

Vos paramètres et votre bibliothèque, dans son dossier `Data`, ne changent pas. Cela fonctionne depuis n'importe quelle version antérieure, y compris les versions Silverlight.

Les scripts `install_updates.cmd` et `install_updates.command` de l'ancien paquet de base fonctionnent toujours aussi : ils prennent le fichier `Silverdash360-<version>.zip` de la version, qui contient les mêmes fichiers.

## Quelle version vous avez { #which-version-you-have }

**Version** dans les paramètres l'affiche, par exemple `1.0.0, build 120 (commit 7e1b3a3)`.
