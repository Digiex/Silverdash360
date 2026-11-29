# Jeux et applications { #games-and-apps }

Les sections **jeux** et **applications** sont des étagères de tout ce qui est installé sur le disque dur et les lecteurs USB de la console. Chaque titre a sa jaquette, issue de [x360db](https://github.com/xenia-manager/x360db), une archive des visuels de la boutique Xbox Marketplace, ou sinon de la boutique Xbox Marketplace elle-même, où le tableau de bord de la console la prend, ou encore l'image du paquet lui-même.

**Interface Xbox** figure toujours parmi les applications : elle lance le tableau de bord de la console depuis sa mémoire flash. Elle lance ce tableau de bord même là où Silverdash360 est configuré comme tableau de bord par défaut, comme avec DashLaunch, ce que quitter vers le tableau de bord par défaut ne ferait pas.

| | |
|---|---|
| ![Jeux en jaquettes](images/games-covers.webp) | ![Jeux en liste](images/games-list.webp) |
| ![Applications en jaquettes](images/apps-covers.webp) | ![Applications en liste](images/apps-list.webp) |

## Ce qui est affiché { #whats-listed }

- **Jeux Xbox 360** : disques installés, Games on Demand et Arcade, jeux Indépendants et XNA, et démos.
- **Jeux de la 1re Xbox**, chacun comme un titre à part : ceux qui sont installés, et ceux gardés dans un dossier avec un `default.xbe` dans `Games` ou dans un [dossier de recherche](settings.md#scan-folders), comme `Games\OG\Halo`. Un jeu en dossier prend le nom de son `default.xbe`, et démarre dans l'émulateur de la première Xbox de la console elle-même, comme l'Interface Xbox lance un disque : il faut que l'émulateur soit installé, et il fait tourner les jeux que l'émulateur prend en charge.
- **Applications**, comme les applications multimédias, distinguées des jeux par leur ID de titre.
- **Homebrew** : un `default.xex` dans chaque dossier des dossiers `Apps` et `Games` d'un lecteur (`Hdd1`, `Usb0` à `Usb2`), et les fichiers `.xex` placés directement dans `Apps`. Un dossier de `Apps` sans `default.xex` démarre à partir du `.xex` qui porte le nom du dossier, comme `Aurora\Aurora.xex`, ou sinon de son unique `.xex` ; un dossier qui en a plusieurs sans aucun qui porte son nom n'est pas affiché. Chacun prend le nom de son dossier, sauf si un paquet ou votre profil lui donne un nom, ou si vous le nommez avec [vos propres visuels](#your-own-art-and-details).
- **Les dossiers que vous avez choisi de parcourir** dans [Dossiers de recherche](settings.md#scan-folders), comme `Games\360`, examinés comme `Games` et `Apps` le sont.
- **Les exécutables que vous avez ajoutés** dans l'[explorateur de fichiers](settings.md#file-browser) avec Y, où qu'ils soient, sur l'étagère que vous avez choisie : **Jeux** ou **Applications**. Un exécutable déjà dans `Apps` ou `Games` passe sur l'étagère que vous avez choisie. Un `default.xex` prend le nom de son dossier, un autre `.xex` son propre nom, et l'un comme l'autre peut avoir [vos propres visuels](#your-own-art-and-details) à côté de lui.
- **Les raccourcis QuickBoot** apparaissent comme l'application ou le jeu qu'ils lancent ; un raccourci et le dossier qu'il lance ne sont affichés qu'une fois.
- **Les titres sans rien à lancer**, comme un jeu dont il ne reste que des sauvegardes ou des extensions, sont masqués jusqu'à ce que vous les affichiez avec les options de l'étagère.

Silverdash360 garde ce qu'il a lu, il démarre donc rapidement. Au démarrage, il affiche la bibliothèque qu'il a enregistrée et ne cherche que ce qui lance des jeux et des applications, et les thèmes, au fur et à mesure qu'ils arrivent et disparaissent ; les extensions, mises à jour et sauvegardes d'un titre sont relues quand vous ouvrez sa page. **Actualiser la bibliothèque** dans les paramètres relit tout.

Les jaquettes et les détails de la boutique sont téléchargés en arrière-plan et gardés dans le dossier `Data\Art`, ils sont donc là ensuite sans Internet. La jaquette, le fond, la bannière et la vignette viennent d'abord de x360db, sauf s'ils sont déjà gardés depuis le Marketplace, et la jaquette d'un jeu de la première Xbox que x360db n'a pas vient de [xdb](https://github.com/xemu-project/xdb). Les détails de la boutique, la description, le genre, le développeur, l'éditeur et la date de sortie, viennent aussi de x360db, ou du Marketplace pour un titre que x360db n'a pas ; les captures d'écran viennent du Marketplace. Un titre qu'aucun des deux ne connaît reçoit une jaquette de son type avec son icône ou ses initiales.

## Vos propres visuels et détails { #your-own-art-and-details }

Un jeu ou une application gardé dans un dossier, un `default.xex` (ou le `.xex` propre à une application, comme `Aurora.xex`) dans un dossier de `Apps` ou `Games`, peut avoir ses propres visuels, son propre nom et sa propre description. Créez un dossier nommé `Silverdash360Art` à côté de son `.xex`, organisé comme le dossier d'un titre dans [x360db](https://github.com/xenia-manager/x360db/tree/main/titles) :

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| Fichier | Ce que c'est | Taille |
|---|---|---|
| `artwork\boxart.jpg` | La face avant de la boîte sur la page du titre | 219 sur 300 (ou de cette forme) |
| `artwork\background.jpg` | Le fond derrière la page du titre | 1280 sur 720 |
| `artwork\icon.png` | La vignette sur les étagères | 64 sur 64 ou plus, carrée |
| `info.json` | Le nom, la description, l'éditeur, le développeur, le genre et la date de sortie | |

Chaque fichier est facultatif, et les images peuvent être directement dans `Silverdash360Art` au lieu de `artwork`. Les images sont en JPEG ou PNG, jusqu'à 8 Mo chacune. Le dossier d'un titre de x360db peut être copié tel quel : son `info.json` et son dossier `artwork` sont ce que Silverdash360 lit.

`info.json` est celui de x360db : seul `title` est nécessaire, et tout le reste peut être omis.

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

Ce qui se trouve dans `Silverdash360Art` passe avant tout ce qui est téléchargé et avant le nom et la description que donnent les fichiers du jeu. Silverdash360 ne fait que lire le dossier, et le jeu n'y regarde jamais, il ne gêne donc pas les fichiers propres du jeu. Un nouveau nom apparaît une fois la bibliothèque relue, au prochain démarrage ou avec **Actualiser la bibliothèque** ; les visuels apparaissent la prochaine fois que le titre est affiché.

## Jaquettes et listes { #covers-and-lists }

Y fait passer une étagère des jaquettes, deux rangées qui défilent sur le côté, à une liste avec les tailles et la progression des succès. LT et RT avancent d'un écran à la fois.

Une étagère triée par nom et assez longue a une vignette de lettre en tête des titres de chaque lettre. A sur une lettre affiche les lettres seules, pour sauter dans l'étagère ; A de nouveau sur une lettre affiche tout, avec cette lettre là où elle était.

## Les options de l'étagère { #the-shelfs-options }

BACK sur une étagère ouvre ses options. A change un paramètre, X le fait revenir d'un cran, et B termine ; l'étagère suit aussitôt et les garde :

| Option | |
|---|---|
| **Afficher** | Les titres installés (par défaut), un type (Jeux Xbox 360, Arcade, Indépendants et XNA, Démos, Jeux de la 1re Xbox, Homebrew), les titres non installés, ou tout |
| **Stocké sur** | Un lecteur, ou tous |
| **Trier par** | Nom, taille ou dernière session |
| **Vue** | Jaquettes ou liste |
| **Bouton A** | Si A lance un titre ou affiche ses détails ; START fait l'autre |

## Les détails d'un titre { #a-titles-details }

La page d'un titre a son fond, la description de la boutique, le développeur, le genre et la date de sortie, et deux listes entre lesquelles LB et RB basculent : **succès**, votre progression, quand vous êtes connecté et y avez joué, et **contenu**, ce qui est stocké pour lui (le jeu, les mises à jour du titre, les extensions, les sauvegardes) avec les tailles. **Jouer** le lance, avec **Jouer depuis le disque** quand son disque est dans le lecteur, un **Jouer le disque** pour chaque disque d'un jeu qui en a plusieurs, et un **Jouer la version** pour chaque ancienne version d'un jeu gardée à côté de la plus récente, comme peuvent en avoir les jeux Arcade ; **Succès** et **Contenu stocké** mènent aux listes. Un titre sans succès, comme un jeu de la première Xbox ou une application, n'a pas de liste de succès.

**Renommer** donne au titre un nom à vous avec le clavier de la console, que les étagères, la recherche et sa page affichent dès lors, à la place de tout autre. **Utiliser son propre nom** remet le nom qu'il avait. Les noms sont gardés dans `Data\names.txt`.

| | |
|---|---|
| ![Succès](images/title-details.webp) | ![Contenu stocké](images/title-content.webp) |

## Disques { #discs }

Un disque dans le lecteur vient en premier dans reprendre, avec un petit disque sur sa jaquette. Un disque de jeu se lance ; un disque de fichiers s'ouvre dans médias ; un film DVD, un CD audio ou un disque de la première Xbox se lit dans le lecteur de la console elle-même. Pour un jeu à plusieurs disques, sa page a un **Jouer le disque** pour chacun. Y sur accueil ouvre et ferme le lecteur.
