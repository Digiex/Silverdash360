# Développement { #development }

Silverdash360 est écrit en C# et en XAML sur .NET 10 et Avalonia, et compilé pour la Xbox 360 avec le [Xbox360ADK](https://github.com/Digiex/Xbox360ADK).

## Compilation { #building }

Il vous faut Windows, le [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) et le Xbox360ADK dans un dossier nommé `Xbox360ADK` à côté de ce dépôt, ou n'importe où si la variable d'environnement `ADK360` indique son dossier. Le zip du kit, dans ses [versions publiées](https://github.com/Digiex/Xbox360ADK/releases), contient le runtime de la console déjà compilé ; un clone de son dépôt en demande un [compilé à partir des sources](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md). La compilation anticipée a aussi besoin de [xenia-edge](https://github.com/has207/xenia-edge), que l'on indique au kit une seule fois, depuis son dossier dans PowerShell :

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

Ensuite, depuis le même dossier :

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

Le paquet est dans `src\Silverdash360\bin\Release\xbox\` : il contient tout ce dont Silverdash360 a besoin pour s'exécuter, copiez donc le dossier sur la console et lancez son `default.xex`.

- `-Aot` compile le code à l'avance en images natives, les fichiers `.ni.dll`. Le compilateur est celui de la console elle-même, il s'exécute donc dans xenia, ou sur un kit de développement avec `-CompileOn Devkit`. `aot-assemblies.txt` liste les assemblys qu'il compile et `app.aotprofile` les méthodes. Consultez la page [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) du kit.
- Sans cette option, la compilation est plus rapide et n'a pas besoin de xenia, mais la console compile le code pendant qu'il s'exécute : Silverdash360 mettait ainsi 18 secondes à démarrer, contre environ 5.
- Le serveur de débogage est désactivé jusqu'à ce que Paramètres > **Serveur de débogage** l'active. Un fichier nommé `debug-server` à côté de `default.xex` l'active à chaque exécution tant qu'il est là, pour les tests. Le serveur n'a pas de mot de passe, ne laissez donc pas ce fichier dans les builds destinés aux autres.

La version pour PC est un projet à part : consultez [Sur un PC](pc.md#building-it). [AVALONIA.md](../AVALONIA.md) contient des notes sur la façon dont la version pour la console a vu le jour et sur ce qui a été mesuré, et [PLUGINS.md](../PLUGINS.md) explique comment créer des plugins et des styles de tableau de bord.

## Publier une version { #releasing }

1. Les tests réussissent sur une console, y compris du commerce (`tests/run_tests.py`), avec le build qui va être publié.
2. `docs` et ses images disent ce que fait la nouvelle version, et `Silverdash360Version` dans le fichier projet est la nouvelle version. Commitez.
3. `AutoUpdate.zip` est celui de la branche `silverlight-autoupdate` (son `AUTOUPDATE.md`), la dernière version pour Silverlight, qui fait passer à celle-ci les consoles en 0.5.0 ou antérieure ; il est le même dans chaque version publiée.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` crée les zips dans `dist` et les vérifie : tout est commité, la version est supérieure à la dernière publiée, le paquet vient de ce commit, ses images natives et ses licences sont là, et rien n'y reste d'un test. `-Trial` transforme ce qu'il trouve en avertissements, pour des zips qui restent sur votre PC. `.\tools\Release-Windows.ps1` crée celui du PC, `Silverdash360-Windows-<version>.zip` (Windows 64 bits avec son propre .NET, et `files.txt` qui nomme chaque fichier), avec les mêmes vérifications ; la mise à jour intégrée du build PC ne prend que celui-là.
5. Remplissez `dist\release-notes.md`. L'écran de mise à jour de la 0.5.0 affiche les 12 premières lignes en texte brut, commencez donc par le déroulement de la mise à jour.
6. Lancez le test de mise à jour, que chaque version publiée doit réussir : `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. Pour le zip Xbox 360 et le zip Windows de `dist`, il fait se mettre à jour elle-même la dernière version publiée vers la nouvelle, et la nouvelle vers une version ultérieure (le même commit compilé à nouveau en 999.0.0), chacune par sa propre mise à jour intégrée depuis un serveur sur le PC qui répond comme le fait GitHub. Le zip Windows est essayé sur le PC, sans fenêtre ; le zip Xbox 360 sur une console où tourne un tableau de bord avec son serveur de débogage activé, dans un dossier propre au test (`-Folder`). Ce qui a réussi est inscrit dans `dist\Silverdash360-<version>-update-test.json` avec le SHA-256 de chaque zip, si bien qu'un zip créé à nouveau doit repasser son test. Les détails sont dans `tests/README.md`.
7. Étiquetez le commit `v<version>`, poussez l'étiquette, et publiez avec `.\tools\Publish-Release.ps1` : une préversion (pre-release) avec les quatre zips et leurs fichiers `.sha256`. Il ne publie rien tant que les deux zips, tels qu'ils sont maintenant, n'ont pas réussi le test de mise à jour (`-Check` ne fait que vérifier). Vérifiez que `AutoUpdate.zip` est le premier par nom : la 0.5.0 prend le premier zip venu.
8. Essayez-la depuis les fichiers mêmes de GitHub avant qu'elle soit proposée à tous les tableaux de bord : `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` sur une console (`update.url` sur la 0.5.2, consultez `AUTOUPDATE.md`). Faites-en ensuite la dernière version : `gh release edit v<version> --prerelease=false --latest`. Gardez `Silverdash360-<version>-build.txt` : il contient les commits et le runtime à partir desquels la version a été compilée.

## La documentation { #the-documentation }

Ce site est le dossier `docs`, compilé avec [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`). Un push sur `master` qui le modifie le publie sur GitHub Pages (`.github/workflows/docs.yml`). Pour le prévisualiser :

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## Serveur de débogage et tests { #debug-server-and-tests }

Tant que le serveur de débogage est activé (une fois que Paramètres > **Serveur de débogage** l'active, ou dès le démarrage avec un fichier `debug-server` à côté de `default.xex`), il reçoit des commandes sur le port TCP 4601, une ligne chacune, et répond par une ligne de JSON : ce que contient la bibliothèque, les fonctions de la console appelées directement, la mémoire, le journal, ce qui est à l'écran, les appuis sur les boutons, les fréquences d'images et les benchmarks du travail propre au tableau de bord. Les paramètres affichent son adresse. Le paramètre est gardé, donc un build déployé par-dessus un build où il est activé démarre avec lui activé ; il n'a pas de mot de passe, donc n'importe qui sur le réseau peut contrôler le tableau de bord tant qu'il est activé.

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

Une fois un build fait, depuis le dossier du kit :

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

Il affiche le journal du tableau de bord à mesure qu'il s'écrit et arrête xenia après le nombre de secondes donné. Le tableau de bord lit ses paquets avec des fonctions de la console que les anciennes versions de xenia-edge n'ont pas, utilisez donc une version actuelle. Paramètres système ne peut pas y lire les paramètres de la console.

xenia donne au titre qu'il lance un lecteur à lui, le tableau de bord ne peut donc pas savoir d'où il s'exécute, et le disque dur de xenia n'a que son dossier `Content`. Pour qu'il garde ses paramètres, sa bibliothèque et ses visuels, copiez le paquet dans `Content\Silverdash360` dans le dossier de contenu de xenia et exécutez-le depuis là : le tableau de bord se trouve lui-même sous `/Hdd1/Content/Silverdash360` et garde ses données dans `Data` à côté. Supprimez `Data` pour démarrer comme une nouvelle installation.

### Captures d'écran pour la documentation { #screenshots-for-the-docs }

`tools/docs_screenshots.py` prend les captures d'écran de la documentation depuis un tableau de bord en cours d'exécution avec le serveur de débogage activé, sur une console ou dans xenia, une langue à la fois. `--test-library` remplit pour elles les étagères avec les titres de la bibliothèque de test :

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

Les captures en anglais sont `docs/images/<name>.webp`, les autres `<name>.<language>.webp`, que montrent les pages de la documentation dans cette langue ([Traduire la documentation](translating.md#translating-the-docs)).

### La bibliothèque de test { #the-test-library }

Pour essayer l'interface avec une bibliothèque de n'importe quelle taille là où peu de choses sont installées, comme dans xenia, il existe une bibliothèque de test : des paquets inventés pour de vrais titres, listés avec ceux de la console. Les étagères, les filtres, la recherche, le stockage et les pages des titres les traitent comme de vrais paquets, et leurs jaquettes et détails viennent de x360db et de xdb par ID de titre, comme pour n'importe quel titre. Rien d'eux n'est sur un lecteur, donc en lancer un indique seulement qu'il fait partie de la bibliothèque de test, et ils ne sont pas gardés dans le cache de la bibliothèque.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

Elle a besoin de `tests/library/TestLibrary.tsv` copié à côté de `default.xex`, car les paquets ne l'ont pas. La commande `library.test` du serveur de débogage prend le nombre de titres de chaque type : jeux Xbox 360, Arcade, Indépendants et XNA, jeux de la première Xbox et applications, jusqu'à 50 chacun ici, ou `all` pour tous, environ 7 000, ou `off`. `library.test` relit la bibliothèque aussitôt. Dans xenia, restez à 300 environ de chaque type : au-delà, xenia s'arrête avec « Overflowed stackpoints » pendant la lecture de la bibliothèque, ce que ne fait pas une console (elle en affiche 1 000 de chaque type, environ 3 800 titres, à côté des siens). Les 12 premiers jeux ont chacun une extension, une mise à jour du titre et une sauvegarde, pour le contenu de la page du titre. Ils sont sur un périphérique de stockage à eux, **Bibliothèque de test** dans les options des étagères.

Les titres sont `tests/library/TestLibrary.tsv`, que crée `tools/test_library.py` : les jeux Xbox 360 du `games.json` de x360db, les jeux de la première Xbox de xdb, et les applications d'un dump d'applications extrait (`--apps <folder>`, le dossier de chaque application avec son `default.xex`, lu avec xextool). Relancez-le pour mettre les titres à jour.

Pour connecter un profil au démarrage, lancez xenia avec `--logged_profile_slot_0_xuid=<offline XUID>` ; xenia garde dans sa configuration les options qu'on lui donne, effacez donc cette ligne à cet endroit pour démarrer de nouveau sans personne de connecté. Se connecter et se déconnecter pendant que le tableau de bord s'exécute se fait par le menu Profile de xenia.

Pour le serveur de débogage et le serveur FTP, lancez xenia avec `--systemlink_transport=off`, s'il a cette option : sinon l'émulation System Link de xenia transporte les sockets du tableau de bord et rien n'écoute sur le PC. xenia déplace le port 21 vers 10021, et le disque dur n'y a que son dossier `Content`.

## Fonctionnement { #how-it-works }

Tout est en C#. Les fonctions de la console elle-même sont appelées avec `DllImport` par ordinal, avec les structures passées sous forme de tampons big-endian épinglés : `NativeBuffer` et `BigEndian`, dans `Common/`. Ce que la console a en commun pour toute application, son écran, ses manettes, son Guide, les grilles de vignettes, le clavier à l'écran et le lecteur multimédia, relève du Xbox360ADK.

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

La bibliothèque est lue comme le tableau de bord de la console la lit :

1. **Contenu** : `XamContentAggregateCreateEnumerator` sur chaque titre, pour le contenu commun et pour le profil connecté, qui renvoie des enregistrements `XCONTENT_DATA_INTERNAL` de 0x200 octets : de tous les types au premier démarrage ou lors d'une actualisation complète, sinon des types qui lancent des jeux et des applications (voir plus bas).
2. **Métadonnées** : `XamContentGetMetaDataInternal` pour chaque paquet, pour les noms, la description, l'éditeur, la version, la taille et les miniatures.
3. **Profil** : `XamUserGetSigninInfo`, `XamUserReadProfileSettings` pour la carte de joueur, `XamUserCreateTitlesPlayedEnumerator` et `XamUserCreateAchievementEnumerator`, et `XamReadTile` pour les vignettes des jeux et les images de joueur.
4. **Lancement** : `XamContentLaunchImageInternalEx` avec l'enregistrement du paquet, après avoir vérifié qu'il n'est pas partiellement téléchargé ni endommagé. Un exécutable d'un dossier Apps ou Games démarre avec `XamLoaderLaunchTitleEx` et les flags 0, avec son dossier comme lecteur D:.
5. **FTP** : les `Socket` bloquants de .NET (`Services/NetSockets.cs`, par-dessus les sockets de xsdk sur le Winsock de la console) sur des threads à lui, chaque attente étant un `Poll` de 250 ms au plus pour que fermer un socket l'arrête, et les appels de fichiers du noyau sur les chemins de périphérique des lecteurs.

`LibraryCache` garde les enregistrements et les métadonnées des en-têtes dans le dossier `Data` du dossier où le tableau de bord est installé : les paquets de la console et les exécutables de Apps et Games, les mêmes quel que soit le profil connecté, dans `library.bin`, et les paquets propres à chaque profil (ses sauvegardes et ses thèmes) dans `Profiles\<offline XUID>.bin`. Un paquet appartient au profil quand l'énumération du profil l'a trouvé, quoi que dise le XUID de son enregistrement. Au démarrage, la bibliothèque enregistrée est affichée d'abord, les paquets de la console avec ceux du profil connecté. Ensuite seuls les types qui lancent des jeux et des applications, avec les installations de disques et les thèmes, sont de nouveau listés : sur une console, chaque type listé coûte plus de 2 s quel que soit le petit nombre de paquets qu'il a, plus environ 16 ms par paquet, et ceux-là sont quelques centaines sur des milliers. Les neuf types sont listés en même temps, un thread chacun, car les listages de la console se chevauchent : 25 s l'un après l'autre, 13 s en même temps (la commande `library.types` du serveur de débogage mesure les deux). Les extensions, sauvegardes, objets d'avatar, vidéos et le reste restent tels qu'enregistrés ; la page d'un titre liste de nouveau les paquets de ce titre (une extension qui contient une application, comme Air Band, garde ce qui y a été trouvé), et **Actualiser la bibliothèque** dans les paramètres liste tout. Seuls les paquets que les fichiers ne connaissent pas voient leurs en-têtes lus. Sans personne de connecté, seuls ceux de la console sont affichés. Un profil qui se connecte ou se déconnecte depuis le Guide ne change que la partie du profil : le fichier et l'énumération du nouveau profil sont lus, les titres qu'il touche et que touche l'ancien profil sont reconstruits (ou copiés, quand seuls leurs statistiques de jeu et leurs sauvegardes changent), et les paquets de la console restent tels qu'ils sont. Une connexion pendant une actualisation met l'actualisation en pause jusqu'à ce que le profil soit affiché. La commande `library.profile` du serveur de débogage mesure cette étape pas à pas et la vérifie par rapport à une construction complète. La lecture de la bibliothèque, des visuels et du Marketplace se met en pause pendant que l'utilisateur se déplace (`UiIdle`), et un enregistrement est écrit dans un nouveau fichier avant que l'ancien soit remplacé, donc lancer un jeu en cours de route ne le perd pas.

**Thèmes** : le thème utilisé est gardé par profil dans `Data\CurrentTheme\<offline XUID>` : ses fonds d'écran et les couleurs calculées à partir du premier, avec `theme.txt` qui nomme le thème (`package:<title>/<file>` ou `builtin:<n>`). Un démarrage ne lit que le choix de thème du profil ; quand il nomme le thème gardé, les fonds d'écran et les couleurs viennent de là, sans monter le paquet ni échantillonner de nouveau un fond d'écran. Les fichiers de thème ne changent pas, seul le nom est donc comparé. La liste des thèmes intégrés est lue dans le DashPack (`\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006` sur une console) seulement quand le sélecteur de thème en a besoin. Un thème d'images créé dans l'Interface Xbox garde son fond d'écran en pixels bruts plutôt qu'en JPEG : ` RGB`, la largeur et la hauteur en mots big-endian, puis les octets rouge, vert et bleu, une rangée à la fois ; `WallpaperImage` les transforme en pixels d'un `WriteableBitmap` en arrière-plan. Le thème choisi est aussi propre à chaque profil, et à personne de connecté, dans `Data\ThemeChoice\<offline XUID or Nobody>.txt` ; un profil sans choix suit le thème de l'Interface Xbox, qui pour personne de connecté est l'apparence propre à Silverdash. Les thèmes de l'éditeur sont gardés par profil dans `Data\CustomTheme` et, enregistrés pour tous, dans `Data\SavedThemes`.

**Médias** : la musique et les vidéos sont lues par le `MediaPlayer` du kit (FFmpeg, dans `adkmedia.dll`, chargé à la première lecture), qui ouvre un fichier d'un lecteur par son chemin de périphérique et celui d'un serveur multimédia par son URL. `LocalMediaServer`, un serveur HTTP sur la console elle-même (port 4602, avec une clé tirée à chaque démarrage dans chaque URL), sert les images, et les flux que relaient les plugins. Les serveurs multimédias sont trouvés avec une recherche SSDP et parcourus par leur ContentDirectory ; `tests/dlna_server.py` en est un petit pour l'essayer.

**Visuels** (`Services/MarketplaceArt.cs`) : la jaquette, le fond, la bannière et la vignette viennent d'abord de [x360db](https://github.com/xenia-manager/x360db), ses propres copies sur GitHub Pages (`titles/<title ID>/artwork/` ; pour un jeu de la première Xbox, sous sa version Xbox Originals, comme l'a le Marketplace), gardés sous `Data\Art\<title ID>\x360db-<file>`, pour ce qui n'est pas déjà gardé depuis le Marketplace (les visuels gardés depuis celui-ci restent). La jaquette d'un jeu de la première Xbox que x360db n'a pas vient de [xdb](https://github.com/xemu-project/xdb), la miniature 256 sur 365 de sa couverture (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, donc 4D530002 est `MS/002`), sous l'ID propre au jeu, gardée sous `xdb-boxartlg.jpg` ; sans eux, et pour les captures d'écran, de la boutique Xbox Marketplace (`download.xbox.com` et le catalogue, par HTTP). Les détails d'un titre (son nom, sa description, son genre, son développeur, son éditeur et sa date de sortie) viennent aussi du `info.json` de x360db, gardé sous `x360db-info.json`, et du catalogue seulement pour un titre que x360db n'a pas. HTTPS passe par le `HttpClient` de .NET (`Compat/Https.cs`), avec le TLS de l'OpenSSL contenu dans `default.xex` et les certificats racines de Mozilla dans `ssl\cert.pem`. Un fichier qu'une source n'a pas laisse un marqueur `.missing`, redemandé après 7 jours, et une source injoignable est laissée de côté pendant 2 minutes sans retarder l'autre. La commande `net.https <url>` du serveur de débogage fait une requête de la même manière.

**Paramètres système** (`Services/ConsoleSettings.cs`) : les Paramètres de la console de l'Interface Xbox (dash 2.0.17559) lus et écrits comme elle le fait : les paramètres XConfig par `ExGetXConfigSetting`/`ExSetXConfigSetting` (catégorie utilisateur 3, catégorie Xbox 7), les options du pilote vidéo (`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName` et le contrôleur système pour la télécommande. Les Paramètres réseau (`Services/NetworkSettings.cs`, `Native/XNet.cs`) passent par la configuration réseau de xam (`XnpLoadConfigParams`/`XnpSaveConfigParams`, puis `XnpConfig` ; xam la garde chiffrée dans la catégorie XConfig 5) et les options de l'adaptateur sans fil (`XNetGetOpt`/`XNetSetOpt`) ; Statistiques réseau mesure avec les sockets de la console, un écho UDP vers `x1ds.xboxlive.com:3074`, un envoi vers `networktest.xboxlive.com` et un téléchargement HTTP depuis `speedtest.xboxlive.com`, comme le fait l'Interface Xbox. Infos système (`Services/SystemInfo.cs`) lit le numéro de série et l'ID de la console avec `XeKeysGetKey`/`XeKeysGetConsoleID`, les versions du noyau dans ses exports, et les codes d'assistance comme l'Interface Xbox les construit, sauf E et P : `XamPackageManagerGetAuthoritativeManifestVersion` fait planter la console quand une application l'appelle, ces deux-là sont donc laissés de côté. Pour un écran HDMI ou DVI, la liste des résolutions ajoute les modes que donne `VdEnumerateVideoModes`, et quand ils ne peuvent pas être listés, la liste TVHD est affichée à la place. Une résolution est enregistrée avec `VdSetDisplayModeOverride`, et `VdSetDisplayMode` met ensuite la sortie dans le mode que donnent les paramètres et ce remplacement. Le noyau oublie le remplacement quand un titre se termine et détermine le mode à partir des seuls paramètres, et en HDMI ceux-ci ne donnent que des modes à 60 Hz ; un mode qu'ils ne donnent pas (576p, 720p ou 1080p à 50 Hz, ou un timing à l'essai) est donc gardé dans `Data\display-mode.txt` et remis à chaque démarrage avant que l'affichage s'ouvre (`Services/DisplayModes.cs`), et abandonné quand le câble change. Ses listes, les 83 fuseaux horaires, les 42 régions et les listes de langues, sont dans `ConsoleSettingsTables.cs`. Silverdash360 redémarre ensuite, pour ouvrir son affichage à la nouvelle taille, et pour une résolution garde l'ancienne dans `Data\display-trial.txt` pour la remettre sauf si le démarrage dans la nouvelle est confirmé dans les 10 secondes. Redémarré depuis une page de paramètres, il revient à cette page par la section Paramètres et Paramètres système (`Data\settings-return.txt`), donc B revient par le même chemin. Les commandes de réglage du contrôleur système (le 0x95 de Télécommande) partent sans tampon de réponse : `HalSendSMCMessage` attend une réponse en bloquant le noyau, et elles n'en envoient pas. Les commandes `xconfig.get <category> <setting> <size>` et `xconfig.av` du serveur de débogage les lisent. `display.state` donne le mode de la sortie, le câble, les indicateurs vidéo et les modes que l'écran accepte ; `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` règle n'importe quel mode pour lequel le noyau a un timing à cette fréquence, comme le font les paramètres d'affichage (le paramètre de résolution et le timing du câble, 0x2B), dit si les paramètres seuls le donnent, le met en service et redémarre (avec `test`, demande seulement) ; `display.state` affiche le remplacement en vigueur ; `display.regs <index> [count]` lit les registres du contrôleur d'affichage ; `display.clear` efface le remplacement et le mode enregistré.

**Mises à jour** : la dernière version vient de l'API de GitHub en HTTPS, sur un thread d'arrière-plan, et son `Silverdash360-Xbox360-<version>.zip` est téléchargé dans `_release` dans le dossier du tableau de bord, vérifié avec la taille et le SHA-256 de la version, et décompressé à cet endroit. Chaque fichier est ensuite mis en place en le renommant et celui qu'il remplace est déplacé dans `bak` (le système le permet pour un fichier en cours d'utilisation), avec les DLL que le `files.txt` de la nouvelle version ne nomme pas, car le runtime de la console charge chaque DLL du dossier ; un échec remet les anciens. Le tableau de bord redémarre alors. Les commandes `update.check`, `update.verify` et `update.install` du serveur de débogage le testent.

## L'étendre { #extending-it }

- **Une autre apparence** : implémentez `IDashboardShell` et ajoutez-le avec `ShellRegistry.Register` sous un id ; le paramètre `Shell` le choisit au prochain démarrage (si l'id lui est inconnu, le hub démarre). Un shell a sa page d'accueil et les pages qu'il veut en propre, et nomme ses sections par id pour le serveur de débogage et `ShellFlows` ; il dessine à sa façon les listes de `Lists/` et ouvre les pages partagées par `DashboardContext`. Créez un `ShellFlows` et indiquez-lui quand la page d'accueil est affichée et quittée, pour que l'écran d'accueil, l'essai d'affichage et les mises à jour soient proposés comme dans le hub. Un shell peut aussi être compilé à part, comme plugin : un seul assembly dans `Shells\` à côté de `default.xex` avec `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`, qui référence le build de Silverdash sans le copier (le dépôt Silverdash360-Blades en est un). Les paramètres proposent alors « Style du tableau de bord » ; un fichier nommé `shell-hub` à côté de `default.xex` démarre le hub quoi que dise le paramètre.
- **Une nouvelle section du hub** : implémentez `IDashboardModule` (ou dérivez de `DashboardModule`) et ajoutez-la à `ModuleRegistry`, ou appelez `ModuleRegistry.Register` avant que le hub soit affiché. Une section fournit une vue, un en-tête, un ordre et une légende, et confie les bords gauche et droit de la croix directionnelle au hub avec `ForwardEdges`.
- **Un nouveau paramètre de base** : ajoutez un `BasicSetting` à `BasicSettings.All` avec `Since` supérieur d'un au plus récent. Les paramètres le listent, et l'écran d'accueil s'ouvre une fois après la mise à jour qui l'apporte, avec lui marqué comme nouveau.
- **Distinguer plus d'applications des jeux** : ajoutez un `ITitleClassifier` à `Library.Classifiers`. Les classificateurs sont interrogés dans l'ordre et la première réponse l'emporte.
- **Une autre source de contenu** : implémentez `IContentSource`, par exemple pour lister des paquets depuis un partage réseau, et passez-la à `Library`.
- **Une nouvelle vue des titres** : le `TileGrid` du kit accepte n'importe quel `ITileTemplate`. Son `RowTemplate` crée des rangées à partir d'une description `RowData`, et ici `CoverTileTemplate` crée des jaquettes.
