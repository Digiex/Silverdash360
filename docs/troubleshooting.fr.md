# Dépannage { #troubleshooting }

## Il ne démarre pas, ou revient au tableau de bord de la console { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- Vérifiez que le dossier contient tout le paquet de base (`default.xex`, `xcoreclr.dll`, `agcore.dll` et le reste) et les fichiers de la mise à jour par-dessus (`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`). Consultez [Installation](install.md).
- Un runtime que vous avez créé vous-même doit provenir de Plex v0.0.0.7 : consultez [Le runtime](development.md#the-runtime).
- La console doit exécuter du homebrew.

## Un jeu ou une application manque { #a-game-or-app-is-missing }

- Les étagères n'affichent que les titres installés. BACK sur l'étagère, **Afficher**, **Tout** affiche aussi le reste.
- **Actualiser la bibliothèque** dans les paramètres relit chaque paquet.
- Le homebrew est recherché dans les dossiers `Apps` et `Games` de `Hdd1` et de `Usb0` à `Usb2`, un dossier chacun avec un `default.xex` dedans. Le dossier d'une application dans `Apps` qui n'en a pas doit avoir un `.xex` qui porte le nom du dossier (`Aurora\Aurora.xex`), ou un seul `.xex`.

## Une extension, une sauvegarde ou une vidéo téléchargée manque { #an-add-on-save-or-downloaded-video-is-missing }

Un démarrage ne cherche que les nouveaux jeux, applications et thèmes. Les extensions, mises à jour et sauvegardes d'un titre sont relues quand vous ouvrez sa page ; **Actualiser la bibliothèque** dans les paramètres relit tout, vidéos téléchargées comprises.

## La jaquette ou le thème manque { #the-box-art-or-the-theme-is-missing }

- Les jaquettes viennent de x360db, ou sinon de la boutique Xbox Marketplace, la première fois qu'un titre est affiché, la console a donc besoin d'Internet une fois. Un titre qu'aucun des deux n'a reçoit une jaquette de son type.
- Le thème utilisé est gardé, il s'affiche donc aussitôt au démarrage. La première fois, ou après en avoir choisi un autre, il s'affiche une fois son paquet trouvé.
- Chaque profil a son propre thème, et de même quand personne n'est connecté : consultez [Thèmes](settings.md#themes).

## Une vidéo ne se lit pas { #a-video-doesnt-play }

Consultez [Médias](media.md#formats) pour les formats que lit la console. Les fichiers MKV et AVI sont affichés mais ne peuvent pas être lus.

## Un serveur multimédia n'est pas affiché { #a-media-server-isnt-listed }

Consultez [Serveurs multimédias](media.md#media-servers).

## Repartir de zéro { #starting-afresh }

Silverdash360 garde ses paramètres, la bibliothèque qu'il a lue, les jaquettes et ses journaux dans le dossier `Data` à côté de son `default.xex`. Supprimez le dossier, ou un fichier qu'il contient, pour démarrer sans lui :

| Dans `Data` | |
|---|---|
| `settings.txt` | Vos options d'étagère et les autres paramètres |
| `library.bin` | Les jeux, applications et autres paquets de la console qu'il a lus, les mêmes pour chaque profil, pour qu'il démarre rapidement |
| `Profiles` | Les paquets propres à chaque profil, comme ses sauvegardes et ses thèmes, un fichier par profil |
| `ThemeChoice` | Le thème que chaque profil a choisi, et celui pour quand personne n'est connecté |
| `CurrentTheme` | Le thème utilisé pour chaque profil, pour qu'il s'affiche aussitôt |
| `CustomTheme` | Les thèmes créés dans l'éditeur de thème, ceux de chaque profil et celui pour quand personne n'est connecté |
| `SavedThemes` | Les thèmes enregistrés avec **Enregistrer sous...**, pour tous |
| `Art` | Les jaquettes et les détails de la boutique qu'il a téléchargés |
| `Logs` | Ce qu'il a fait : `silverdash.log` pour cette session, `silverdash.log.last` pour la précédente |

Quand rien ici n'aide, [signalez le problème](issues.md#reporting-a-problem) sur GitHub ; `Logs\silverdash.log.last` de la session qui a mal tourné aide.
