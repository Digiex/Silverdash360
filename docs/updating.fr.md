# Mise à jour

Silverdash360 cherche une nouvelle version sur GitHub quelques secondes après son démarrage, dès que vous laissez la manette tranquille un instant. La console doit être connectée à Internet ; Xbox LIVE n'est pas nécessaire.

Quand une nouvelle version est disponible, il affiche ses nouveautés et demande :

| Choix | |
|---|---|
| **Mettre à jour** | Télécharge la nouvelle version, l'installe et la lance. Cela prend quelques secondes. |
| **Plus tard** (ou B) | Redemande au prochain démarrage de Silverdash360. |
| **Ignorer cette version** | Ne redemande plus pour cette version. Une version plus récente est proposée comme d'habitude. |

**Rechercher des mises à jour** dans les paramètres cherche à tout moment, et propose aussi une version que vous avez ignorée.

## Comment une mise à jour s'installe

Avant toute modification, la mise à jour est vérifiée par rapport à la version publiée sur GitHub : sa taille et son SHA-256 doivent correspondre. Silverdash360 place ensuite chaque nouveau fichier à côté de celui qu'il remplace, les échange et redémarre. L'image native de la version, `Silverdash360.ni.dll` (le code de Silverdash360 compilé avec [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen), qui s'exécute beaucoup plus vite), n'est installée que si la console a le runtime pour lequel elle a été compilée, celui du paquet de base ; sinon Silverdash360 la laisse de côté et s'exécute sans elle, plus lentement. Si une étape échoue, les anciens fichiers sont remis en place et il continue comme avant. Vos paramètres et votre bibliothèque dans le dossier `Data` ne changent pas.

## Mettre à jour à la main

Sur un PC, `install_updates.cmd` (Windows) ou `install_updates.command` (macOS) du paquet de base place la dernière version dans son dossier `Silverdash360`, à copier sur la console : consultez [Ajouter la dernière mise à jour](install.md#2-ajouter-la-derniere-mise-a-jour). À la main, téléchargez le zip de la [dernière version](https://github.com/Digiex/Silverdash360/releases/latest) et copiez son contenu par-dessus les fichiers du dossier de Silverdash360 sur la console, en les remplaçant. Les fichiers du runtime ne changent pas. Si vous avez installé Silverdash360 sur un runtime que vous avez créé vous-même plutôt que sur le paquet de base, et qu'il n'est pas le même que celui qu'indique `NativeImage.txt`, laissez de côté `Silverdash360.ni.dll` : Silverdash360 ne démarre pas avec elle sur un autre runtime.

La version 0.1.0 ne cherche pas de mises à jour, donc la mise à jour de celle-ci vers la 0.1.1 ou ultérieure se fait une fois à la main.

## Quelle version vous avez

**Version** dans les paramètres l'affiche, par exemple `0.1.1, build 50 (commit 80c3ccc)`.
