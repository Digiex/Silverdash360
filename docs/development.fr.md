# Développement { #development }

Silverdash360 est écrit en C# et en XAML pour la plateforme Silverlight de la Xbox 360, et compilé avec le SDK [Silverlight360](https://github.com/Digiex/Silverlight360).

## Compilation { #building }

Il vous faut ce dont Silverlight360 a besoin (consultez son [guide de démarrage](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)), y compris un profil de runtime (consultez [Le runtime](#the-runtime)). D'abord, une fois après le clonage, dans PowerShell :

```powershell
.\tools\Configure.ps1
```

Il trouve Silverlight360 : `-Sdk <folder>`, la variable d'environnement `SILVERLIGHT360`, la dernière configuration, ou un clone `Silverlight360` à côté de ce dépôt ; sans rien de cela, il propose de le cloner à cet endroit (`-CloneSdk` sans demander). Il exécute ensuite le `tools\Configure.ps1` propre à Silverlight360, qui vérifie MSBuild, le SDK Silverlight 3 et le profil de runtime, récupère XboxNGen et trouve xenia-edge (ou propose de le télécharger) ; `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen` et `-NonInteractive` lui sont transmis. Puis il télécharge la version publiée de [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https), dont le paquet a besoin pour HTTPS, la vérifie avec son SHA-256 et la décompresse dans `lib\Silverlight360.Https` (git l'ignore). Enfin il vérifie ce dont ont besoin les autres outils de ce dépôt, tous facultatifs, car la compilation n'a besoin de rien de cela : Python 3.7 ou ultérieur pour `tools\deploy.py`, `tools\screenshot.py` et les tests, la GitHub CLI pour `tools\Release.ps1` et MkDocs pour la documentation. Ce qu'il a trouvé va dans `config.json` (git l'ignore), les autres outils n'ont donc pas besoin de `-Sdk` ; `.\tools\Configure.ps1 -Show` l'affiche. Relancez-le après avoir installé quelque chose qu'il signale comme manquant, ou pour mettre à jour XboxNGen.

Ensuite :

```powershell
.\tools\Build.ps1 -Debug
```

Chaque build est l'un de ces deux :

- `-Debug` démarre avec le serveur de débogage activé (voir plus bas) et arrive dans `src\Silverdash360\bin\Debug\xbox\`. `tools\deploy.py`, `tools\Run.ps1` et les tests l'utilisent.
- `-Release` démarre avec le serveur de débogage désactivé, jusqu'à ce que Paramètres > **Serveur de débogage** l'active, et arrive dans `src\Silverdash360\bin\Release\xbox\`. Les builds destinés aux autres sont ceux-là. `tools\Run.ps1 -Release` l'exécute.

Les deux compilent `Silverdash360.dll` en une image native, `Silverdash360.ni.dll`, avec [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) (comme le fait par défaut le `Build-XboxApp.ps1` du SDK ; consultez sa page sur les [images natives](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md)), pour que le code du tableau de bord s'exécute compilé plutôt que par l'interpréteur IL du runtime : sur une console, ses benchmarks s'exécutent des dizaines à des centaines de fois plus vite. Cela exécute [xenia-edge](https://github.com/has207/xenia-edge) (commit 1198c6b ou ultérieur), celui que `tools\Configure.ps1` a configuré, pendant une minute environ, et ne peut pas se faire pendant qu'un autre xenia-edge tourne. `-NoNGen` compile sans l'image, plus vite ; ce paquet s'exécute en mode interprété. L'image n'est pas signée, ce que permettent les consoles sur lesquelles Silverdash360 s'exécute.

Une image est liée au `Silverdash360.dll` exact à partir duquel elle a été créée : une image laissée à côté d'un `Silverdash360.dll` plus récent arrête le runtime à son démarrage. Un build a toujours une image correspondante ou aucune, et `tools\deploy.py`, `tools\Run.ps1 -Install` et la mise à jour intégrée renomment ou suppriment une image installée quand ce qu'ils installent n'en a pas. Les paramètres listent **XboxNGen** tant que l'image est chargée, comme le demande la licence de XboxNGen.

`-AppOnly` écrit les fichiers propres à Silverdash360 seuls, sans le runtime mais avec l'image native, dans `bin\<Debug|Release>\app\`. L'image est d'abord créée dans le paquet complet, qui reste dans `bin\<Debug|Release>\xbox\`, et ne convient qu'à un runtime créé à partir de la même application donneuse que le profil du SDK (celle de Plex, comme celui du paquet de base) ; `-NoNGen` la laisse de côté. `-Sdk` choisit un autre SDK que celui trouvé par `Configure.ps1`, comme le fait la variable d'environnement `SILVERLIGHT360`.

Le paquet s'exécute en tant que titre dont provient le profil de runtime du SDK (Plex par défaut), il se lance donc comme cette application. Le serveur de débogage écoute sur le port 4601 sans mot de passe, c'est pourquoi les builds Release le laissent désactivé : l'activer permet à n'importe qui sur le réseau de contrôler le tableau de bord.

## Le runtime { #the-runtime }

Silverdash360 s'exécute sur la plateforme Silverlight avec laquelle les applications de la console ont été livrées : le runtime (`default.xex`, `xcoreclr.dll`, `agcore.dll` et le reste) et ses assemblys du framework. Ils appartiennent à Microsoft et à l'application donneuse, les versions publiées sur GitHub ne contiennent donc que les fichiers propres à Silverdash360, et les utilisateurs obtiennent le runtime avec le paquet de base du [fil sur Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) (consultez [Installation](install.md)). Pour compiler Silverdash360, ou pour créer le paquet de base, créez le runtime vous-même à partir de l'application Plex pour Xbox 360, version 0.0.0.7, extraite ; le [guide de démarrage de Silverlight360](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) indique où l'obtenir et comment l'extraire. Dans PowerShell, dans le dossier de Silverlight360 :

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

Le runtime est le dossier `runtime\plex-2015\package` qu'il crée, une seule fois pour toutes les versions de Silverdash360. Un build le réunit avec les fichiers de Silverdash360 ; copier les fichiers d'un zip de version par-dessus une copie de ce dossier fait de même. Le `default.xex` du paquet est celui de la plateforme, modifié pour ne plus porter le titre de l'application donneuse, il ne démarre donc que sur une console qui exécute du homebrew.

## Versions publiées { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` fait un build Release des fichiers propres à Silverdash360 (`Build.ps1 -Release -AppOnly`, ceux que liste le `XboxAppOnly` du SDK), les zippe avec un `INSTALL.txt`, et publie le zip sur GitHub Releases avec, comme notes, les commits depuis la dernière version. Le zip ne contient ni `default.xex`, ni runtime, ni assemblys du framework, ni leurs images : ils appartiennent à Microsoft et à l'application donneuse, et le script s'arrête si l'un d'eux s'y trouve, ce qui fait que celui qui l'installe le pose par-dessus le paquet de base ou un profil de runtime à lui.

Le zip contient toujours aussi l'image native de son `Silverdash360.dll`, que le build crée dans le paquet Release complet, et `NativeImage.txt`, le runtime pour lequel l'image a été créée : chacune des images natives du runtime et `xcoreclr.dll`, avec sa taille. Le runtime du paquet de base est celui-là (celui de Plex). La mise à jour intégrée n'installe l'image que quand les fichiers du dossier du tableau de bord correspondent à cet enregistrement ; sinon elle laisse l'image de côté et le tableau de bord s'exécute en mode interprété. `INSTALL.txt` dit de la laisser de côté à la main par-dessus un autre runtime.

Chaque version a un numéro plus élevé que la précédente, avec l'étiquette `v<version>`. C'est `Silverdash360Version` dans `Silverdash360.csproj` quand il est plus élevé que celui de la dernière version, ce qui permet de fixer à la main une version mineure ou majeure ; sinon le script augmente le numéro de correctif de la dernière version (ou la partie que nomme `-Bump Minor` ou `-Bump Major`). Une nouvelle version est commitée dans le fichier projet et ce commit poussé, pour que la version soit compilée et étiquetée à partir de lui ; tout ce qui précède doit déjà être commité et poussé. Le titre de la version contient le numéro de build qu'affichent les paramètres. Le script a besoin de la GitHub CLI (`gh`) connectée. `-DryRun` affiche la version, crée le zip et affiche les notes, sans commiter, pousser ni publier. `-Highlight 'Huge performance improvements'` place des lignes en haut des notes, au-dessus des commits ; l'écran de mise à jour affiche les premières lignes des notes. `-NotesFile <file>` utilise un fichier Markdown de notes écrites pour les utilisateurs du tableau de bord à la place des commits ; l'écran de mise à jour affiche ses 12 premières lignes en texte brut, mettez donc en premier ce qui compte le plus, une ligne pour chaque chose.

`.\tools\Release.ps1 -Console` crée le paquet de base que propose le [fil sur Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), et ne publie rien : le paquet Release complet, runtime compris, dans un dossier `Silverdash360` (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) à copier sur la console. Il contient les fichiers de l'application donneuse et de Microsoft, il est donc publié sur Digiex plutôt que sur GitHub. À côté du dossier, il contient `install_updates.cmd` et `install_updates.command` (`tools\package`), qui téléchargent la dernière version publiée sur GitHub et placent ses fichiers dans le dossier comme le fait la mise à jour propre au tableau de bord : vérifiés avec le SHA-256 de GitHub, sans `INSTALL.txt`, et sans les images natives par-dessus un autre runtime que celui que liste `NativeImage.txt`.

## La documentation { #the-documentation }

Ce site est le dossier `docs`, compilé avec [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Un push sur `master` qui le modifie le publie sur GitHub Pages (`.github/workflows/docs.yml`). Pour le prévisualiser :

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## Serveur de débogage et tests { #debug-server-and-tests }

Tant que le serveur de débogage est activé (dès le démarrage dans un build Debug ; dans un build Release une fois que Paramètres > **Serveur de débogage** l'active), il reçoit des commandes sur le port TCP 4601, une ligne chacune, et répond par une ligne de JSON : ce que contient la bibliothèque, les fonctions de la console appelées directement, la mémoire, le journal, ce qui est à l'écran, les appuis sur les boutons, les fréquences d'images et les benchmarks du travail propre au tableau de bord. Les paramètres affichent son adresse. Le paramètre est gardé, donc un build déployé par-dessus un build où il est activé démarre avec lui activé ; il n'a pas de mot de passe, donc n'importe qui sur le réseau peut contrôler le tableau de bord tant qu'il est activé.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

Le premier exécute les tests d'API, fonctionnels et de performances sur la console et peut comparer les performances avec une exécution précédente ; le second est un shell pour taper des commandes. Consultez [tests/README.md](../tests/README.md) pour les commandes, le protocole et l'ajout de tests.

Pour mettre un nouveau build sur la console et le lancer, par le serveur FTP propre au tableau de bord et le serveur de débogage :

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

Il trouve d'où s'exécute le tableau de bord (sinon `/Hdd1/Apps/Silverdash360`), n'envoie que les fichiers qui ont changé, lance le nouveau build par un dossier intermédiaire pour qu'aucun fichier en cours d'exécution ne soit écrasé, vérifie qu'il a bien démarré, et exécute les tests donnés après `--`. Consultez [Déployer un build](../tests/README.md#deploying-a-build).

## Exécution dans xenia-edge { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` donne à xenia un dossier de contenu à lui, pour que le tableau de bord puisse être essayé sur un ensemble connu de paquets sans toucher à ceux de xenia (consultez [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)). Le tableau de bord a besoin des fonctions XAM ci-dessous, que xenia-edge n'a pas encore ; elles sont sur la branche `pr-dashboard-content`, pour être proposées à xenia-edge.

| Fonction | Ce à quoi le tableau de bord l'utilise |
|---|---|
| `XamContentAggregateCreateEnumerator` | Chaque paquet de chaque titre, comme le tableau de bord de la console les liste |
| `XamContentGetMetaDataInternal` | Les noms, la description et les visuels de l'en-tête d'un paquet |
| `XamContentLaunchImageInternalEx` | Lancer un paquet |

Le disque dur de xenia n'a que son dossier `Content`, donc un build exécuté depuis `bin\Debug\xbox` ne peut pas enregistrer sa bibliothèque, ses visuels ni ses journaux. Pour qu'il les enregistre, installez-le sous le dossier de contenu : `-Install` copie le build dans `<ContentRoot>\Silverdash360` et l'exécute depuis là, où le tableau de bord se trouve lui-même sous `/Hdd1/Content/Silverdash360` et garde ses données dans `Data` à côté. `-Fresh` supprime d'abord ce `Data`, comme pour une nouvelle installation.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### Captures d'écran pour la documentation { #screenshots-for-the-docs }

`tools/docs_screenshots.py` prend les captures d'écran de la documentation depuis un tableau de bord en cours d'exécution ; `tools/Screenshots.ps1` le fait dans xenia, une langue à la fois, comme une console réglée sur cette langue et sur un pays qui la parle, avec les titres de la bibliothèque de test :

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

Les captures en anglais sont `docs/images/<name>.webp`, les autres `<name>.<language>.webp`, que montrent les pages de la documentation dans cette langue ([Traduire la documentation](translating.md#translating-the-docs)).

### La bibliothèque de test { #the-test-library }

Pour essayer l'interface avec une bibliothèque de n'importe quelle taille là où peu de choses sont installées, comme dans xenia, les builds Debug ont une bibliothèque de test : des paquets inventés pour de vrais titres, listés avec ceux de la console. Les étagères, les filtres, la recherche, le stockage et les pages des titres les traitent comme de vrais paquets, et leurs jaquettes et détails viennent de x360db et de xdb par ID de titre, comme pour n'importe quel titre. Rien d'eux n'est sur un lecteur, donc en lancer un indique seulement qu'il fait partie de la bibliothèque de test, et ils ne sont pas gardés dans le cache de la bibliothèque.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (ou la commande `library.test` du serveur de débogage, sur une console aussi) prend le nombre de titres de chaque type : jeux Xbox 360, Arcade, Indépendants et XNA, jeux de la première Xbox et applications, jusqu'à 50 chacun ici, ou `all` pour tous, environ 7 000, ou `off`. `library.test` relit la bibliothèque aussitôt. Dans xenia, restez à 300 environ de chaque type : au-delà, xenia s'arrête avec « Overflowed stackpoints » pendant la lecture de la bibliothèque, ce que ne fait pas une console (elle en affiche 1 000 de chaque type, environ 3 800 titres, à côté des siens). Les 12 premiers jeux ont chacun une extension, une mise à jour du titre et une sauvegarde, pour le contenu de la page du titre. Ils sont sur un périphérique de stockage à eux, **Bibliothèque de test** dans les options des étagères.

Les titres sont `tests/library/TestLibrary.tsv`, que crée `tools/test_library.py` : les jeux Xbox 360 du `games.json` de x360db, les jeux de la première Xbox de xdb, et les applications d'un dump d'applications extrait (`--apps <folder>`, le dossier de chaque application avec son `default.xex`, lu avec xextool). Relancez-le pour mettre les titres à jour.

Pour connecter un profil au démarrage, passez `--logged_profile_slot_0_xuid=<offline XUID>` dans `-ExtraArgs` ; xenia garde dans sa configuration les options qu'on lui donne, effacez donc cette ligne à cet endroit pour démarrer de nouveau sans personne de connecté. Se connecter et se déconnecter pendant que le tableau de bord s'exécute se fait par le menu Profile de xenia.

Le tableau de bord écrit ce qu'il fait dans le journal de xenia sous la forme `(DbgPrint) [Silverdash] ...`. Pour le serveur FTP, exécutez avec `--systemlink_transport=off` (par exemple `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`) : sinon l'émulation System Link de xenia transporte les sockets du tableau de bord et rien n'écoute sur le PC. xenia déplace le port 21 vers 10021, et le disque dur n'y a que son dossier `Content`.

## Fonctionnement { #how-it-works }

Tout est en C#. Les fonctions de la console elle-même sont appelées avec `DllImport` par ordinal, avec les structures passées sous forme de tampons big-endian épinglés : `NativeBuffer` et `BigEndian`, de la bibliothèque commune de Silverlight360, Silverlight360.Common ([sa documentation](https://digiex.github.io/Silverlight360/common-library/)), que le build du SDK référence et met dans le paquet à côté de `Silverdash360.dll`, avec sa propre image native.

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

La bibliothèque est lue comme le tableau de bord de la console la lit :

1. **Contenu** : `XamContentAggregateCreateEnumerator` sur chaque titre, pour le contenu commun et pour le profil connecté, qui renvoie des enregistrements `XCONTENT_DATA_INTERNAL` de 0x200 octets : de tous les types au premier démarrage ou lors d'une actualisation complète, sinon des types qui lancent des jeux et des applications (voir plus bas).
2. **Métadonnées** : `XamContentGetMetaDataInternal` pour chaque paquet, pour les noms, la description, l'éditeur, la version, la taille et les miniatures.
3. **Profil** : `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pour la carte de joueur, `XamUserCreateTitlesPlayedEnumerator` et `XamUserCreateAchievementEnumerator`, et `XamReadTile` pour les vignettes des jeux et les images de joueur.
4. **Lancement** : `XamContentLaunchImageInternalEx` avec l'enregistrement du paquet, après avoir vérifié qu'il n'est pas partiellement téléchargé ni endommagé. Un exécutable d'un dossier Apps ou Games démarre avec `XamLoaderLaunchTitleEx` et les flags 0, avec son dossier comme lecteur D:.
5. **FTP** : le Winsock de la console (.NET `Socket`, `Services/NetSockets.cs`) sur des threads à lui, et les appels de fichiers du noyau sur les chemins de périphérique des lecteurs.

`LibraryCache` garde les enregistrements et les métadonnées des en-têtes dans le dossier `Data` du dossier où le tableau de bord est installé : les paquets de la console et les exécutables de Apps et Games, les mêmes quel que soit le profil connecté, dans `library.bin`, et les paquets propres à chaque profil (ses sauvegardes et ses thèmes) dans `Profiles\<offline XUID>.bin`. Un paquet appartient au profil quand l'énumération du profil l'a trouvé, quoi que dise le XUID de son enregistrement. Au démarrage, la bibliothèque enregistrée est affichée d'abord, les paquets de la console avec ceux du profil connecté. Ensuite seuls les types qui lancent des jeux et des applications, avec les installations de disques et les thèmes, sont de nouveau listés : sur une console, chaque type listé coûte plus de 2 s quel que soit le petit nombre de paquets qu'il a, plus environ 16 ms par paquet, et ceux-là sont quelques centaines sur des milliers. Les neuf types sont listés en même temps, un thread chacun, car les listages de la console se chevauchent : 25 s l'un après l'autre, 13 s en même temps (la commande `library.types` du serveur de débogage mesure les deux). Les extensions, sauvegardes, objets d'avatar, vidéos et le reste restent tels qu'enregistrés ; la page d'un titre liste de nouveau les paquets de ce titre (une extension qui contient une application, comme Air Band, garde ce qui y a été trouvé), et **Actualiser la bibliothèque** dans les paramètres liste tout. Seuls les paquets que les fichiers ne connaissent pas voient leurs en-têtes lus. Sans personne de connecté, seuls ceux de la console sont affichés. Un profil qui se connecte ou se déconnecte depuis le Guide ne change que la partie du profil : le fichier et l'énumération du nouveau profil sont lus, les titres qu'il touche et que touche l'ancien profil sont reconstruits (ou copiés, quand seuls leurs statistiques de jeu et leurs sauvegardes changent), et les paquets de la console restent tels qu'ils sont. Une connexion pendant une actualisation met l'actualisation en pause jusqu'à ce que le profil soit affiché. La commande `library.profile` du serveur de débogage mesure cette étape pas à pas et la vérifie par rapport à une construction complète. La lecture de la bibliothèque, des visuels et du Marketplace se met en pause pendant que l'utilisateur se déplace (`UiIdle`), et un enregistrement est écrit dans un nouveau fichier avant que l'ancien soit remplacé, donc lancer un jeu en cours de route ne le perd pas.

**Thèmes** : le thème utilisé est gardé par profil dans `Data\CurrentTheme\<offline XUID>` : ses fonds d'écran et les couleurs calculées à partir du premier, avec `theme.txt` qui nomme le thème (`package:<title>/<file>` ou `builtin:<n>`). Un démarrage ne lit que le choix de thème du profil ; quand il nomme le thème gardé, les fonds d'écran et les couleurs viennent de là, sans monter le paquet ni échantillonner de nouveau un fond d'écran. Les fichiers de thème ne changent pas, seul le nom est donc comparé. La liste des thèmes intégrés est lue dans le DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` sur une console) seulement quand le sélecteur de thème en a besoin. Un thème d'images créé dans l'Interface Xbox garde son fond d'écran en pixels bruts plutôt qu'en JPEG : ` RGB`, la largeur et la hauteur en mots big-endian, puis les octets rouge, vert et bleu, une rangée à la fois ; `WallpaperImage` les transforme en pixels d'un `WriteableBitmap` en arrière-plan. Le thème choisi est aussi propre à chaque profil, et à personne de connecté, dans `Data\ThemeChoice\<offline XUID or Nobody>.txt` ; un profil sans choix suit le thème de l'Interface Xbox, qui pour personne de connecté est l'apparence propre à Silverdash. Les thèmes de l'éditeur sont gardés par profil dans `Data\CustomTheme` et, enregistrés pour tous, dans `Data\SavedThemes`.

**Médias** : le lecteur de la plateforme ne lit qu'à partir d'un URI, donc le tableau de bord lui sert un fichier d'un lecteur par HTTP sur la console elle-même (port 4602, avec une clé tirée à chaque démarrage dans chaque URL). Les fichiers d'un serveur multimédia passent par le même serveur, car le lecteur ne lit pas depuis une autre machine. Les serveurs multimédias sont trouvés avec une recherche SSDP et parcourus par leur ContentDirectory ; `tests/dlna_server.py` en est un petit pour l'essayer.

**Visuels** (`Services/MarketplaceArt.cs`) : la jaquette, le fond, la bannière et la vignette viennent d'abord de [x360db](https://github.com/xenia-manager/x360db), ses propres copies sur GitHub Pages (`titles/<title ID>/artwork/` ; pour un jeu de la première Xbox, sous sa version Xbox Originals, comme l'a le Marketplace), gardés sous `Data\Art\<title ID>\x360db-<file>`, pour ce qui n'est pas déjà gardé depuis le Marketplace (les visuels gardés depuis celui-ci restent). La jaquette d'un jeu de la première Xbox que x360db n'a pas vient de [xdb](https://github.com/xemu-project/xdb), la miniature 256 sur 365 de sa couverture (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, donc 4D530002 est `MS/002`), sous l'ID propre au jeu, gardée sous `xdb-boxartlg.jpg` ; sans eux, et pour les captures d'écran, de la boutique Xbox Marketplace (`download.xbox.com` et le catalogue, par HTTP). Les détails d'un titre (son nom, sa description, son genre, son développeur, son éditeur et sa date de sortie) viennent aussi du `info.json` de x360db, gardé sous `x360db-info.json`, et du catalogue seulement pour un titre que x360db n'a pas. GitHub ne sert qu'en HTTPS. Le `HttpWebRequest` de la plateforme fait du HTTPS, mais seulement avec les anciennes autorités de certification de la console (il atteint `api.github.com` et GitHub Pages aujourd'hui, pas `github.com` ni `example.com`) et sur le thread de l'interface, il passe donc par [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) : libcurl sur Mbed TLS avec TLS 1.2 et 1.3, sous la forme de `https360.dll` à côté de `default.xex` avec `cacert.pem`, les certificats racines de Mozilla, appelée par `HttpsClient` dans `Silverlight360.Https.dll`, que le projet référence. L'application la démarre avec un tas de 16 Mo (`App.xaml.cs`), et non les 96 Mo de la bibliothèque. `tools\Configure.ps1` les télécharge depuis sa version publiée sur GitHub, vérifiés avec son SHA-256, dans `lib/Silverlight360.Https` (git l'ignore) ; une version plus récente est une modification de `$httpsVersion` et `$httpsSha256` à cet endroit. Elle se charge à 0x8D000000, une base libre dans le processus d'une application Silverlight sur la console. Un fichier qu'une source n'a pas laisse un marqueur `.missing`, redemandé après 7 jours, et une source injoignable est laissée de côté pendant 2 minutes sans retarder l'autre. La commande `net.https <url>` du serveur de débogage fait une requête par Silverlight360.Https. `net.dropin` enregistre le remplaçant direct de Silverlight360.Https (`HttpsRequestCreator`) pour `https://` jusqu'au prochain démarrage du tableau de bord, donc `net.fetch` (un `HttpWebRequest`) et `net.webclient` (un GET `WebClient`, ou avec un corps un POST) passent par lui ; le tableau de bord lui-même ne l'enregistre pas.

**Paramètres système** (`Services/ConsoleSettings.cs`) : les Paramètres de la console de l'Interface Xbox (dash 2.0.17559) lus et écrits comme elle le fait : les paramètres XConfig par `ExGetXConfigSetting`/`ExSetXConfigSetting` (catégorie utilisateur 3, catégorie Xbox 7), les options du pilote vidéo (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` et le contrôleur système pour la télécommande. Les Paramètres réseau (`Services/NetworkSettings.cs`, `Native/XNet.cs`) passent par la configuration réseau de xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, puis `XnpConfig` ; xam la garde chiffrée dans la catégorie XConfig 5) et les options de l'adaptateur sans fil (`XNetGetOpt`/`XNetSetOpt`) ; Statistiques réseau mesure avec les sockets de la console, un écho UDP vers `x1ds.xboxlive.com:3074`, un envoi vers `networktest.xboxlive.com` et un téléchargement HTTP depuis `speedtest.xboxlive.com`, comme le fait l'Interface Xbox. Infos système (`Services/SystemInfo.cs`) lit le numéro de série et l'ID de la console avec `XeKeysGetKey`/`XeKeysGetConsoleID`, les versions du noyau dans ses exports, et les codes d'assistance comme l'Interface Xbox les construit, sauf E et P : `XamPackageManagerGetAuthoritativeManifestVersion` fait planter la console quand une application l'appelle, ces deux-là sont donc laissés de côté. Pour un écran HDMI ou DVI, la liste des résolutions ajoute les modes que donne `VdEnumerateVideoModes`, mais celui-ci rappelle du code managé, ce que le runtime de la console refuse (l'affichage de xenia ne va jamais aussi loin) ; la liste TVHD est affichée à la place. Une résolution est enregistrée avec `VdSetDisplayModeOverride` pour le prochain démarrage de l'affichage. Ses listes, les 83 fuseaux horaires, les 42 régions et les listes de langues, sont dans `ConsoleSettingsTables.cs`. L'Interface Xbox applique un paramètre vidéo en réinitialisant son propre affichage ; Silverdash360 redémarre à la place, et pour une résolution garde l'ancienne dans `Data\display-trial.txt` pour la remettre sauf si le démarrage dans la nouvelle est confirmé dans les 10 secondes. Redémarré depuis une page de paramètres, il revient à cette page par la section Paramètres et Paramètres système (`Data\settings-return.txt`), donc B revient par le même chemin. Les commandes de réglage du contrôleur système (le 0x95 de Télécommande) partent sans tampon de réponse : `HalSendSMCMessage` attend une réponse en bloquant le noyau, et elles n'en envoient pas. Les commandes `xconfig.get <category> <setting> <size>` et `xconfig.av` du serveur de débogage les lisent.

**Mises à jour** : la dernière version vient de l'API de GitHub en HTTPS par Silverlight360.Https (consultez **Visuels**), sur un thread d'arrière-plan, et le zip du téléchargement de la version, en suivant sa redirection vers le stockage de fichiers de GitHub. Les versions 0.1.4 et antérieures récupèrent par le `HttpWebRequest` de la plateforme, qui atteint l'API de GitHub avec les autorités de certification de la console elle-même ; Silverlight360.Https garde les mises à jour fonctionnelles si les certificats de GitHub passent à une autorité que la console ne connaît pas. Le zip est vérifié avec la taille et le SHA-256 de la version, ses fichiers écrits à côté de ceux du tableau de bord sous `.new`, chaque fichier en cours d'exécution renommé en `.old` (le système le permet pour un fichier en cours d'utilisation) et le nouveau mis à sa place ; un échec remet les anciens. L'image native d'une version n'est installée que par-dessus le runtime qu'enregistre son `NativeImage.txt` ; sans lui, la mise à jour renomme aussi un `Silverdash360.ni.dll` installé en `.old`, et le tableau de bord s'exécute en mode interprété. Le tableau de bord redémarre, et le démarrage suivant supprime les fichiers `.old`. Les builds Debug ne cherchent pas d'eux-mêmes ; les commandes `update.check`, `update.verify` et `update.install` du serveur de débogage le testent.

## L'étendre { #extending-it }

- **Une nouvelle section du hub** : implémentez `IDashboardModule` (ou dérivez de `DashboardModule`) et ajoutez-la à `ModuleRegistry`, ou appelez `ModuleRegistry.Register` avant que le hub soit affiché. Une section fournit une vue, un en-tête, un ordre et une légende, et confie les bords gauche et droit de la croix directionnelle au hub avec `ForwardEdges`.
- **Un nouveau paramètre de base** : ajoutez un `BasicSetting` à `BasicSettings.All` avec `Since` supérieur d'un au plus récent. Les paramètres le listent, et l'écran d'accueil s'ouvre une fois après la mise à jour qui l'apporte, avec lui marqué comme nouveau.
- **Distinguer plus d'applications des jeux** : ajoutez un `ITitleClassifier` à `Library.Classifiers`. Les classificateurs sont interrogés dans l'ordre et la première réponse l'emporte.
- **Une autre source de contenu** : implémentez `IContentSource`, par exemple pour lister des paquets depuis un partage réseau, et passez-la à `Library`.
- **Une nouvelle vue des titres** : `TileGrid` accepte n'importe quel `ITileTemplate`. `RowTemplate` crée des rangées à partir d'une description `RowData`, et `CoverTileTemplate` crée des jaquettes.
