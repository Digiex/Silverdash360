# Paramètres { #settings }

![Paramètres](images/settings.webp)

| Paramètre | |
|---|---|
| **Thème** | Les fonds d'écran et les couleurs : consultez [Thèmes](#themes) |
| **Style du tableau de bord** | L'écran principal de Silverdash360 lui-même ou un autre style installé, affiché quand il y en a un : consultez [Style du tableau de bord](#dashboard-style) |
| Les paramètres propres aux plugins | Comme ceux du plugin Weather, pour les plugins qui en ont |
| **Plugins** | Les plugins installés, affiché quand il y en a : ce que chacun ajoute et ses paramètres, et un interrupteur pour le désactiver. Consultez [La boutique](store.md) pour en obtenir |
| **Langue** | La langue de Silverdash360 : celle de la console, comme ses propres applications la choisissent, ou une autre pour laquelle il existe une traduction. Silverdash360 redémarre dans celle choisie : consultez [Traduire](translating.md#which-language-is-shown) |
| **Régler l'horloge par Internet** | Règle l'horloge de la console quand elle est manifestement fausse : consultez [L'horloge](#the-clock) |
| **Paramètres système** | Les paramètres de la console elle-même, comme l'Interface Xbox les présente : consultez [Paramètres système](#system-settings) |
| **Stockage** | Tout ce qui est stocké, du plus grand au plus petit |
| **Rechercher** | Trouver un jeu ou une application |
| **Explorateur de fichiers** | Chaque fichier des lecteurs de la console |
| **Serveur FTP** | Les lecteurs de la console sur le réseau, activé ou désactivé sur-le-champ : consultez [Serveur FTP](#ftp-server) |
| **Lancer le serveur FTP avec Silverdash** | Le lance chaque fois que Silverdash360 démarre |
| **Nom d'utilisateur FTP**, **Mot de passe FTP** | Ce avec quoi les clients FTP se connectent |
| **Écran d'accueil** | Les paramètres de base, comme au premier démarrage : consultez [Écran d'accueil](#welcome-screen) |
| **Dossiers de recherche** | D'autres dossiers où chercher des jeux et des applications, en plus des dossiers `Games` et `Apps` de chaque lecteur : consultez [Dossiers de recherche](#scan-folders) |
| **Actualiser la bibliothèque** | Relit chaque paquet, extensions, sauvegardes et vidéos comprises, pour quand quelque chose manque ou n'est pas à jour |
| **Se connecter** | Connecte un profil |
| **Version du système**, **Heure de la console** | Celles de la console |
| **Exécuté en tant que titre**, **Exécuté depuis** | L'ID de titre sous lequel Silverdash360 s'exécute, et son dossier |
| **Version** | La version, le build et le commit de Silverdash360. Indique aussi quand certains fichiers de Silverdash360 manquent : réinstallez-le alors |
| **Rechercher des mises à jour** | Cherche une nouvelle version : consultez [Mise à jour](updating.md) |
| **À propos de Silverdash360**, **Digiex**, **Conçu avec Xbox360ADK** | Où se trouvent sur le Web Silverdash360, ses auteurs et le kit avec lequel il est fait |
| **Revenir à l'Interface Xbox** | Quitte Silverdash360 pour le tableau de bord de la console, comme **Interface Xbox** dans applications, même là où Silverdash360 est le tableau de bord par défaut |
| **Serveur de débogage** | Pour les tests et le développement, désactivé sauf si vous l'activez : consultez [Serveur de débogage](#debug-server). Quand il est activé, n'importe qui sur votre réseau peut contrôler Silverdash360 |

## Paramètres système { #system-settings }

**Paramètres système** contient les Paramètres de la console et les Paramètres réseau de l'Interface Xbox, page par page dans son ordre, avec ses choix, et les modifie comme elle le fait :

| Page | Paramètres |
|---|---|
| **Affichage** | Paramètres TVHD (ou Résolution d'écran), Format de l'écran, Niveaux de référence (ou Niveau de noir), Paramètres PAL, Espace de couleurs HDMI, Détection d'affichage, Économiseur d'écran, TV 3D, Taille de la TV |
| **Audio** | Sortie numérique, Effets sonores, Signal sonore de collecte des données |
| **Langue et région** | Langue, Région |
| **Horloge** | Date et heure, Format de l'heure, Fuseau horaire, Heure d'été |
| **Démarrage et arrêt** | Démarrage, Arrêt automatique, Téléchargements en arrière-plan |
| **Lecture automatique**, **Téléchargement automatique**, **Télécommande** | Activé ou désactivé, et quelles télécommandes |
| **Infos système** | Le numéro de série et l'ID de la console, les versions, et les codes que demande l'assistance |
| **Nom de la console** | Xbox 360, Living Room, Family Room, Game Room, Bedroom, ou un nom à vous (Personnalisé...) |
| **Paramètres réseau** | Configurer le réseau (Paramètres IP, Paramètres DNS, Sans fil, Paramètres PPPoE, Paramètres avancés, Rétablir les paramètres d'usine), Tester la connexion Xbox Live, Statistiques réseau, et l'adresse, le masque, la passerelle et les serveurs DNS utilisés |

Seul ce que votre câble, votre TV et votre région proposent est affiché, comme dans l'Interface Xbox : Paramètres PAL, par exemple, seulement sur une console PAL. Taille de la TV est affiché pour une TV qui indique sa taille ; l'Interface Xbox ne l'affiche que pour une TV 3D, car les jeux 3D l'utilisent. La plupart des modifications prennent effet aussitôt.

- **Paramètres TVHD** liste ce que votre écran accepte, comme le fait l'Interface Xbox : sa meilleure résolution d'abord, comme **Résolution optimale**, 480p, 720p, 1080i et 1080p (grisées quand une TV HDMI ne les accepte pas), puis les autres qu'il accepte. Silverdash360 redémarre dans celle choisie et demande s'il faut la garder. Si vous ne dites pas oui dans les 10 secondes, comme quand la TV n'affiche rien, il essaie la synchronisation suivante de la console pour cette résolution (HDMI, DVI et VGA), et quand il n'y en a plus, revient à l'ancienne résolution.
- **Paramètres PAL** : gardés seulement si vous dites oui dans les 10 secondes, là aussi.
- **Format de l'écran**, **Niveaux de référence** et **Espace de couleurs HDMI** : Silverdash360 redémarre pour les utiliser.
- **Détection d'affichage** et **TV 3D** : la console redémarre, une fois que vous avez accepté de redémarrer maintenant. Désactiver Détection d'affichage passe en 640 x 480, au format d'écran normal et en stéréo numérique, comme le fait l'Interface Xbox.
- **Fuseau horaire** et **Heure d'été** gardent l'horloge à la même heure locale, sauf si Xbox Live règle l'horloge ; **Date et heure** ne peut pas être modifié non plus dans ce cas.
- **Démarrage** : à partir du prochain démarrage. Un tableau de bord configuré avec DashLaunch démarre à la place de l'Interface Xbox.

- **Paramètres réseau** : le bouton **Terminé** de chaque page enregistre ses paramètres, et le réseau les utilise aussitôt. **Sans fil** liste les réseaux trouvés, du plus fort au plus faible ; en choisir un demande sa clé, puis indique dans les 20 secondes si la console l'a rejoint. La console utilise plutôt un câble réseau branché, donc avec un câble branché, le réseau est seulement enregistré. **Tester la connexion Xbox Live** vérifie le réseau, Internet et Xbox Live. **Statistiques réseau** le fait aussi, puis mesure la latence et la perte de paquets, les débits montant et descendant avec les serveurs de test de Xbox Live, et en sans fil la force du signal et le débit Wi-Fi. Chaque test prend environ 10 secondes.

- **Infos système** : la fonction cachée **Réinitialiser les paramètres système** de l'Interface Xbox est là aussi. Sur la page Infos système, appuyez sur la séquence de boutons de l'Interface Xbox (LT, RT, X, Y, LB, RB) ; après votre accord, les paramètres de la console reviennent à ceux d'usine et elle redémarre. Vos jeux, profils et sauvegardes restent.

Périphériques connectés n'est pas encore là, pas plus que les tests PC et Windows Media Center des Paramètres réseau, les réseaux ad hoc et les ponts sans fil.

## L'horloge { #the-clock }

Une console restée sans alimentation peut se rallumer avec une horloge décalée de plusieurs années, et alors aucune connexion sécurisée ne fonctionne : pas de jaquettes, pas de boutique, pas de mises à jour. Avec **Régler l'horloge par Internet** activé, comme il l'est sauf si vous le désactivez, Silverdash360 interroge un serveur de temps sur Internet quand l'horloge est antérieure à votre version de Silverdash360, et la règle. Sinon, il ne touche pas à l'horloge. Le fuseau horaire et l'heure d'été sont les réglages de la console elle-même.

Les heures et les dates sont écrites comme le veulent votre langue et votre pays, et l'horloge de l'écran principal suit le **Format de l'heure** de la console.

## Style du tableau de bord { #dashboard-style }

Un style du tableau de bord remplace toute l'apparence, avec les mêmes jeux, applications, médias et paramètres dedans. **Style du tableau de bord** liste ceux du dossier de Silverdash360, et A sur l'un d'eux redémarre Silverdash360 avec lui. Un nouveau style est d'abord compilé pour la console, ce qui prend un moment, une seule fois. Si un style ne démarre pas, Silverdash360 affiche son propre écran principal, dit pourquoi, et n'essaie plus ce style tant que vous ne le choisissez pas de nouveau ou qu'il n'est pas mis à jour.

## Écran d'accueil { #welcome-screen }

![Bienvenue](images/welcome.webp)

L'écran d'accueil, **Bienvenue dans Silverdash360**, s'ouvre au premier démarrage avec les paramètres de base : la langue, le réglage de l'horloge par Internet, et si le serveur FTP démarre avec Silverdash360, avec son nom d'utilisateur et son mot de passe dès que c'est le cas. Il s'ouvre de nouveau après une mise à jour qui ajoute des paramètres de base, ceux-ci marqués **nouveau** : c'est donc le cas après le passage depuis la 0.5.0 ou une version antérieure. Continuer ou B passe à Silverdash360. **Écran d'accueil** dans les paramètres l'ouvre à tout moment.

## Thèmes { #themes }

![Thème](images/theme.webp)

Le thème suit par défaut celui du tableau de bord de la console (**Comme l'Interface Xbox**), vos fonds d'écran vous suivent donc. **Thème** liste les thèmes intégrés au tableau de bord de la console et ceux installés sur la console ; A en utilise un. Chaque profil garde le thème qu'il a choisi, et de même quand personne n'est connecté : se déconnecter affiche celui choisi sans personne de connecté, ou les couleurs de Silverdash360 si aucun ne l'a été. Les thèmes intégrés (Spectrum, Day et Night) sont lus dans les fichiers du tableau de bord de la console, ce sont donc ceux de votre version du tableau de bord ; le thème Xbox 360 du tableau de bord ne fait pas partie de ces fichiers, Silverdash360 affiche donc ses propres couleurs pour lui. Les quatre fonds d'écran d'un thème vont aux sections comme ils allaient aux onglets du premier tableau de bord : le premier (celui de Xbox Live) à accueil, applications et moi, le deuxième à jeux, le troisième à médias et le quatrième (celui de Système) à paramètres. Ses couleurs deviennent celles de Silverdash360. **Silverdash** correspond aux couleurs de Silverdash360, sans fond d'écran. **Blades (Par défaut)** et **Blades (Carbone)** sont des couleurs d'après les deux styles du premier tableau de bord de la Xbox 360, sans fond d'écran ; comme ses onglets, chaque section a sa propre couleur : moi l'orange de Xbox Live, jeux le vert, médias le bleu, applications celle de l'onglet Marketplace et paramètres celle de l'onglet Système. Les thèmes d'images créés dans l'Interface Xbox à partir de vos propres images fonctionnent aussi. Si le thème du tableau de bord pour votre profil est un paquet de thème qui n'est plus installé, comme un thème d'un ancien tableau de bord, Silverdash360 affiche ses propres couleurs et les paramètres indiquent le nom du thème manquant.

## Éditeur de thème { #theme-editor }

**Modifier le thème actuel**, la première ligne de **Thème**, crée un thème à vous, à partir de celui affiché :

![Éditeur de thème](images/theme-editor.webp)


- **Couleurs** : l'accent, le texte secondaire, les panneaux, le panneau sélectionné et les trois couleurs du fond. A sur l'une d'elles ouvre une grille de couleurs ; le tableau de bord prend chacune pendant que vous vous déplacez, A la garde et B remet l'ancienne.
- **Fonds d'écran 1 à 4** : pour accueil, applications et moi, pour jeux, pour médias, et pour paramètres, comme ceux d'un thème. Un fond d'écran peut être aucun, une image JPEG ou PNG sur les lecteurs de la console (jusqu'à 4 Mo), ou n'importe quel fond d'écran des thèmes intégrés et installés, affiché derrière la liste pendant que vous choisissez.
- **Enregistrer** en fait le thème personnalisé du profil connecté (ou de personne de connecté, quand personne ne l'est) et l'utilise. **Enregistrer aussi hors connexion** le garde aussi pour quand personne n'est connecté.
- **Enregistrer sous...** demande un nom et le garde dans Silverdash360 pour tous sur la console ; il est listé dans **Thème** sous ce nom. X sur un thème enregistré à cet endroit, deux fois, le supprime.

B quitte sans enregistrer et remet les couleurs. Une fois enregistré, **Thème personnalisé** dans la liste des thèmes le choisit de nouveau ; il est listé pour un profil qui en a un, ou pour personne de connecté quand il y en a un pour personne.

## Stockage { #storage }

![Stockage](images/storage.webp)

Tout ce qui est stocké sur la console, du plus grand au plus petit, par type : jeux, applications, extensions, mises à jour de titres, sauvegardes et médias. LB et RB le filtrent. A ouvre le titre auquel appartient un paquet. Les extensions et les sauvegardes sont telles que Silverdash360 les a lues la dernière fois : quand vous avez ouvert la page de leur titre, ou au dernier **Actualiser la bibliothèque**.

## Explorateur de fichiers { #file-browser }

Chaque dossier et chaque fichier des lecteurs de la console. A ouvre un dossier, lit un morceau, une vidéo ou une image, ou lance un `.xex`, ou un `.xbe` de la première Xbox dans l'émulateur de la console. Un paquet de contenu affiche son nom et son image. Un `.xex` ou un `.xbe` affiche l'icône de son jeu ou de son application : la sienne quand le fichier peut être lu, ou sinon celle de la bibliothèque ou, si la console est en ligne, celle de x360db. Les fichiers de la plupart des jeux sont chiffrés, leurs icônes viennent donc de ces deux dernières sources.

Y sur un `.xex` ou un `.xbe` l'ajoute à la bibliothèque, où qu'il soit : choisissez **Jeux** ou **Applications** pour l'étagère où il est listé. Y sur un fichier ajouté auparavant le fait passer sur l'autre étagère, ou **Retirer de la bibliothèque** l'enlève de nouveau ; le fichier lui-même reste où il est. Consultez [Ce qui est affiché](games-and-apps.md#whats-listed).

Y sur un dossier le fait parcourir par la bibliothèque : consultez [Dossiers de recherche](#scan-folders).

## Dossiers de recherche { #scan-folders }

Silverdash360 cherche les jeux et les applications dans les dossiers `Games` et `Apps` de chaque lecteur. Si vous les gardez ailleurs, ou rangés dans des dossiers à eux comme `Games\360`, ajoutez ces dossiers à parcourir :

1. Dans l'[explorateur de fichiers](#file-browser), allez au dossier qui contient les dossiers des jeux, comme `Hdd1\Games\360`.
2. Sélectionnez-le (sans l'ouvrir) et appuyez sur Y.
3. Choisissez **Rechercher des jeux** ou **Rechercher des applications**.

Chaque dossier qu'il contient est alors examiné comme ceux de `Games` : son `default.xex`, ou pour les applications aussi le `.xex` qui porte le nom du dossier (`Aurora\Aurora.xex`), et listé avec les jeux ou les applications. Seuls les dossiers directement à l'intérieur sont examinés, pas les dossiers qu'ils contiennent. La bibliothèque est relue aussitôt, et un jeu déjà trouvé ailleurs n'est listé qu'une fois.

**Dossiers de recherche** dans les paramètres liste les dossiers parcourus, avec **Ajouter un dossier** pour aller aux lecteurs. Y sur l'un d'eux dans la liste le fait parcourir pour l'autre étagère, ou **Arrêter la recherche** retire ses jeux de la bibliothèque ; les fichiers restent où ils sont. Un dossier sur un lecteur USB qui n'est pas branché apparaît comme non connecté et est examiné de nouveau quand il revient.

Les jeux de la première Xbox gardés dans des dossiers, avec un `default.xbe` au lieu d'un `default.xex`, sont trouvés de la même façon, donc `Games\OG` peut aussi être parcouru pour les jeux.

## Serveur FTP { #ftp-server }

Le serveur FTP partage les lecteurs de la console pendant que Silverdash360 s'exécute. **Serveur FTP** l'active et le désactive avec A, et affiche l'adresse, le nom d'utilisateur et le mot de passe tant qu'il est activé. Avec **Lancer le serveur FTP avec Silverdash** activé, il démarre de lui-même à chaque fois.

Le nom d'utilisateur est `xbox` et le mot de passe six chiffres tirés au premier démarrage ; les deux restent les mêmes jusqu'à ce que vous les changiez. A sur **Nom d'utilisateur FTP** ou **Mot de passe FTP** ouvre le clavier de la console pour le changer.

- Connectez-vous en FTP simple, comme FileZilla avec **Only use plain FTP** ; il n'y a pas de TLS.
- Chaque lecteur est un dossier : `Hdd1`, `Usb0` à `Usb2`, `Mu0`, `Mu1` et `Dvd` (en lecture seule).
- Vous pouvez télécharger, envoyer, renommer et supprimer, et créer et supprimer des dossiers.
- FTP envoie le mot de passe sans chiffrement, utilisez-le donc sur un réseau de confiance.

## Serveur de débogage { #debug-server }

**Serveur de débogage**, le dernier paramètre, active un port TCP (4601) qui reçoit des commandes d'un PC : ce qu'utilisent les tests, `tools\deploy.py` et les autres outils du [dépôt](https://github.com/Digiex/Silverdash360) (consultez [Serveur de débogage et tests](development.md#debug-server-and-tests)). A l'active et le désactive aussitôt, et il reste comme vous l'avez laissé au prochain démarrage de Silverdash360. Il est désactivé sauf si vous l'activez ; les builds faits pour les tests l'ont activé.

**Il n'a pas de mot de passe.** Tant qu'il est activé, n'importe qui sur votre réseau peut contrôler Silverdash360, lire les fichiers des lecteurs de la console et lancer des programmes. Laissez-le désactivé sauf si vous testez ou développez, et utilisez-le alors sur un réseau de confiance.
