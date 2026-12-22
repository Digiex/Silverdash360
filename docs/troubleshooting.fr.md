# Dépannage { #troubleshooting }

## Il ne démarre pas, ou revient au tableau de bord de la console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Vérifiez que le dossier contient tous les fichiers de `Silverdash360-Xbox360-<version>.zip`, comme `default.xex`, `Silverdash360.dll`, les fichiers qui se terminent par `.ni.dll`, et les dossiers `Fonts` et `ssl`. Copier de nouveau tout le contenu du zip par-dessus le dossier répare un fichier manquant. Consultez [Installation](install.md).
- La console doit exécuter du homebrew.
- S'il démarrait avant que vous ajoutiez un plugin ou changiez le style du tableau de bord, consultez la section suivante. S'il n'affiche simplement rien, consultez [Pas d'image](#no-picture-after-changing-the-display-mode).
- `default.log` à côté de `default.xex` indique jusqu'où il est allé : consultez [Journaux](#logs).

## Il ne démarre plus après un plugin ou un style du tableau de bord { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

Placez un fichier vide portant l'un de ces noms à côté de `default.xex`, par FTP ou sur un PC, et relancez-le :

| Fichier | |
|---|---|
| `plugins-off` | Démarre sans aucun plugin |
| `shell-hub` | Démarre avec l'écran principal de Silverdash360 lui-même, quoi que dise **Style du tableau de bord** |

Désactivez ensuite le plugin ou choisissez un autre style dans les paramètres, ou retirez le plugin dans la boutique, puis supprimez le fichier. Tant qu'il n'est pas supprimé, chaque démarrage se fait sans eux.

Ces noms n'ont pas d'extension : Windows peut ajouter `.txt` à un nouveau fichier, activez donc **Extensions de noms de fichiers** dans l'Explorateur pour la voir.

## Il démarre deux fois après l'ajout d'un plugin { #it-starts-twice-after-adding-a-plugin }

Les plugins et styles du tableau de bord nouveaux ou mis à jour sont compilés pour la console à leur première utilisation. Silverdash360 indique lesquels, les compile tous et redémarre de lui-même. Laissez la console allumée jusque-là. Cela se produit une fois pour chaque version d'un plugin, et une fois pour tous après une mise à jour de Silverdash360 lui-même.

Chacun est essayé deux fois au maximum. Celui qui ne peut pas être compilé fonctionne quand même, mais plus lentement.

## Pas d'image après un changement de mode d'affichage { #no-picture-after-changing-the-display-mode }

Une nouvelle résolution revient à l'ancienne au bout de 10 secondes, sauf si vous dites que vous la voyez : commencez donc par attendre.

Un mode que vous avez gardé est utilisé à chaque démarrage de Silverdash360, même après avoir branché la console sur une autre TV. Si cette TV ne peut pas l'afficher, l'image disparaît au démarrage de Silverdash360 et revient dans les autres applications. Supprimez `display-mode.txt` dans son dossier `Data` pour revenir au réglage de la console elle-même. Quand le [serveur de débogage](settings.md#debug-server) est activé, `display.clear` fait la même chose depuis un PC.

## Un jeu ou une application manque { #a-game-or-app-is-missing }

- Les étagères n'affichent que les titres installés. BACK sur l'étagère, **Afficher**, **Tout** affiche aussi le reste.
- **Actualiser la bibliothèque** dans les paramètres relit chaque paquet.
- Le homebrew est recherché dans les dossiers `Apps` et `Games` de `Hdd1` et de `Usb0` à `Usb2`, un dossier chacun avec un `default.xex` dedans. Le dossier d'une application dans `Apps` qui n'en a pas doit avoir un `.xex` qui porte le nom du dossier (`Aurora\Aurora.xex`), ou un seul `.xex`.

## Une extension, une sauvegarde ou une vidéo téléchargée manque { #an-add-on-save-or-downloaded-video-is-missing }

Un démarrage ne cherche que les nouveaux jeux, applications et thèmes. Les extensions, mises à jour et sauvegardes d'un titre sont relues quand vous ouvrez sa page ; **Actualiser la bibliothèque** dans les paramètres relit tout, vidéos téléchargées comprises.

## Les jaquettes, la boutique ou les mises à jour ne se chargent pas { #art-the-store-or-updates-dont-load }

- Vérifiez la date et l'heure de la console. Les connexions sécurisées sont refusées quand l'horloge est décalée de plusieurs années, ce qui arrive quand une console est restée sans alimentation. **Régler l'horloge par Internet** dans les paramètres, activé par défaut, la règle quand elle est antérieure à votre version de Silverdash360 ; une horloge fausse mais postérieure n'est pas détectée, réglez-la donc dans les paramètres de la console.
- La console doit être connectée à Internet. Elle n'a pas besoin de Xbox LIVE, qui peut rester bloqué.

## La jaquette ou le thème manque { #the-box-art-or-the-theme-is-missing }

- Les jaquettes viennent de x360db, ou sinon de la boutique Xbox Marketplace, la première fois qu'un titre est affiché, la console a donc besoin d'Internet une fois. Un titre qu'aucun des deux n'a reçoit une jaquette de son type.
- Le thème utilisé est gardé, il s'affiche donc aussitôt au démarrage. La première fois, ou après en avoir choisi un autre, il s'affiche une fois son paquet trouvé.
- Chaque profil a son propre thème, et de même quand personne n'est connecté : consultez [Thèmes](settings.md#themes).

## Une vidéo ne se lit pas { #a-video-doesnt-play }

- **Cette vidéo est protégée contre la copie** : certaines vidéos achetées sur Xbox LIVE sont chiffrées, et seul le tableau de bord de la console peut les lire.
- Consultez [Médias](media.md#formats) pour les formats. Un fichier affiché grisé est dans un format que Silverdash360 ne peut pas lire, comme RealMedia.
- La console décode la vidéo sans l'aide de sa puce graphique, les fichiers 1080p à haut débit peuvent donc saccader. Une version 720p du fichier est plus fluide.

## Un serveur multimédia n'est pas affiché { #a-media-server-isnt-listed }

Consultez [Serveurs multimédias](media.md#media-servers).

## Repartir de zéro { #starting-afresh }

Silverdash360 garde ses paramètres, la bibliothèque qu'il a lue, les jaquettes et ses journaux dans le dossier `Data` à côté de son `default.xex`. Supprimez le dossier, ou un fichier qu'il contient, pour démarrer sans lui :

| Dans `Data` | |
|---|---|
| `settings.txt` | Vos options d'étagère et les autres paramètres |
| `library.bin` | Les jeux, applications et autres paquets de la console qu'il a lus, les mêmes pour chaque profil, pour qu'il démarre rapidement |
| `Profiles` | Les paquets propres à chaque profil, comme ses sauvegardes et ses thèmes, un fichier par profil |
| `recent.txt` | Ce que vous avez lancé récemment depuis Silverdash360 |
| `Plugins` | Ce que garde chaque plugin, un dossier par plugin |
| `store-index.json` | La liste des applications de la boutique, telle que téléchargée la dernière fois |
| `display-mode.txt` | Un mode d'affichage que vous avez gardé et que les paramètres de la console ne peuvent pas contenir |
| `ThemeChoice` | Le thème que chaque profil a choisi, et celui pour quand personne n'est connecté |
| `CurrentTheme` | Le thème utilisé pour chaque profil, pour qu'il s'affiche aussitôt |
| `CustomTheme` | Les thèmes créés dans l'éditeur de thème, ceux de chaque profil et celui pour quand personne n'est connecté |
| `SavedThemes` | Les thèmes enregistrés avec **Enregistrer sous...**, pour tous |
| `Art` | Les jaquettes et les détails de la boutique qu'il a téléchargés |
| `Screenshots` | Les captures d'écran prises par le serveur de débogage |
| `Logs` | Ce qu'il a fait : consultez [Journaux](#logs) |

## Journaux { #logs }

- `Data\Logs\silverdash.log` est ce que Silverdash360 a fait pendant cette session, et `silverdash.log.last` pendant la précédente. Ils sont écrits au fur et à mesure, un plantage les laisse donc entiers jusqu'à cet instant.
- `default.log` à côté de `default.xex` contient les mêmes lignes et celles du runtime, dès avant l'exécution de Silverdash360 lui-même. C'est celui à regarder quand il ne démarre pas. Celui de la session précédente est `default.log.last`.
- Quand Silverdash360 s'arrête de lui-même à cause d'une erreur, la console affiche un message avec ce qui s'est passé, le code de sortie et le journal à consulter : aussitôt, ou au démarrage suivant de Silverdash360. Une photo de ce message est utile dans un signalement. Certains plantages ne laissent pas de message, seulement le journal.

## Ce que contient le dossier { #whats-in-the-folder }

Le dossier contient Silverdash360 et tout ce sur quoi il s'exécute. En plus des fichiers du zip, il peut contenir :

| Dans le dossier | | Suppression sans risque |
|---|---|---|
| `Data` | Vos paramètres, votre bibliothèque et les jaquettes : consultez [Repartir de zéro](#starting-afresh) | Oui, mais il repart de zéro |
| `bak` | La version d'avant la dernière mise à jour : consultez [Revenir en arrière](#going-back-to-the-version-before) | Oui |
| `last-exit.txt` | Pourquoi la dernière session s'est arrêtée d'elle-même, pour le message au démarrage suivant, qui le supprime | Oui |
| `default.log.last` | Le `default.log` de la session précédente | Oui |
| `_release` | Une mise à jour en cours d'extraction | Oui, tant qu'aucune mise à jour n'est en cours. Chaque démarrage le supprime |
| `_update` | Un build envoyé par les outils des développeurs | Oui |
| `aot` | Les plugins compilés pour cette console | Oui. Ils sont compilés de nouveau à leur prochaine utilisation |
| `Plugins`, `Shells` | Les plugins et les styles du tableau de bord | Seulement pour les retirer. La boutique le fait pour ceux qu'elle a installés |

Gardez le reste : les fichiers `.dll`, y compris les `.ni.dll`, `Assets`, `Fonts`, `ssl` (les certificats avec lesquels les connexions sécurisées sont vérifiées), ainsi que `files.txt` et `ni.txt`, les listes sur lesquelles s'appuie une mise à jour.

## Revenir à la version précédente { #going-back-to-the-version-before }

Une mise à jour place la version qu'elle remplace dans le dossier `bak` à côté de `default.xex`. Pour y revenir, par FTP depuis un PC ou avec un gestionnaire de fichiers sur la console, pendant que Silverdash360 ne s'exécute pas :

1. Dans le dossier `Silverdash360`, supprimez `default.xex` et tous les fichiers `.dll` à côté.
2. Copiez tout le contenu de `bak` dans le dossier `Silverdash360`, en remplaçant les fichiers qui s'y trouvent.
3. Lancez `default.xex`.

Vos paramètres dans `Data` restent. `bak` ne garde que la dernière version, jusqu'à la mise à jour suivante. Une mise à jour par copie de fichiers depuis un PC n'y place que les bibliothèques devenues inutiles, copiez donc d'abord le dossier hors de la console si vous pensez vouloir revenir en arrière.

### Vers la 0.5.0, la version Silverlight { #going-back-to-050 }

Après le passage depuis la 0.5.0 ou une version antérieure, `bak` contient la 0.5.1, la dernière version Silverlight, en entier : les étapes ci-dessus la relancent. Elle propose la nouvelle version sur son écran de mise à jour, où **Ignorer cette version** l'empêche de redemander. Elle disparaît de `bak` après la première mise à jour de la nouvelle version elle-même. Ensuite, copiez l'ancien paquet de base avec `Silverdash360-0.5.0.zip`, depuis les [versions publiées](https://github.com/Digiex/Silverdash360/releases), dans un dossier à part, et non par-dessus la nouvelle version.

## Dans xenia { #in-xenia }

L'émulateur xenia exécute Silverdash360 pour y jeter un œil, mais tout n'y fonctionne pas : personne n'est connecté, la boutique n'a pas de lecteur où installer, le clavier de la console ne s'ouvre pas, et la page Affichage dans **Paramètres système** peut mettre fin à la session.

## Toujours bloqué { #still-stuck }

Quand rien ici n'aide, [signalez le problème](issues.md#reporting-a-problem) sur GitHub ; `Logs\silverdash.log.last` de la session qui a mal tourné aide.
