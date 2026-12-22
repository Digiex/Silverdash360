# Médias { #media }

La section **médias** indique où se trouvent votre musique, vos vidéos et vos images :

![Médias](images/media.webp)


- **Les lecteurs** : le disque dur, les lecteurs USB et un disque de données.
- **Les serveurs multimédias** de votre réseau qui partagent par DLNA, comme le Lecteur Windows Media, Plex et Kodi. Ils sont recherchés quand vous restez sur la section médias.
- **Vidéos téléchargées** : les films, séries TV et bandes-annonces que vous avez téléchargés sur Xbox LIVE, avec leurs images. Une vidéo téléchargée depuis le dernier **Actualiser la bibliothèque** dans les paramètres apparaît après le suivant.
- **Lire le disque**, avec un film DVD ou un jeu dans le lecteur.

Une source s'ouvre sous forme de dossiers. LB et RB les filtrent : tout, musique, vidéos ou images.

## Lecture { #playing }

A sur un morceau ou une vidéo le lit, puis le reste de son type dans le dossier. Pendant la lecture :

| Bouton | |
|---|---|
| A | Lecture et pause |
| LB et RB | 10 secondes en arrière et en avant |
| X et Y | Le précédent et le suivant dans le dossier |
| Gauche et droite, le stick gauche, ou LT et RT | Se déplace le long de la barre, d'autant plus vite que vous poussez ou appuyez fort ; la lecture reprend à cet endroit quand vous relâchez |
| Bas, puis gauche et droite | Va aux boutons sous la barre ; A appuie sur l'un d'eux, haut revient à la barre |
| Stick droit, enfoncé | Affiche et masque les détails : formats, débits et fréquences d'images |
| B | Revient en arrière |

Les commandes s'affichent quand vous appuyez sur un bouton et disparaissent après quatre secondes de vidéo. Pendant la lecture d'une vidéo, l'économiseur d'écran de la console reste désactivé. Une vidéo se met en pause tant que le Guide est ouvert et reprend quand vous le fermez ; la musique continue.

**Une télécommande** fonctionne aussi, celle de la Xbox ou une pour Windows Media Center : ses boutons lecture, pause, arrêt, saut, avance rapide et retour rapide font ce qu'ils indiquent dans le lecteur et pour un diaporama. Ailleurs dans Silverdash360, lecture ouvre ce qui est sélectionné, les boutons de saut vont à la section suivante ou précédente, et l'avance et le retour rapides se déplacent d'un écran sur une étagère : consultez [Commandes](getting-around.md#controls).

### Pistes audio et sous-titres { #audio-tracks-and-subtitles }

Quand une vidéo a plus d'une piste audio, ou a des sous-titres, des boutons pour ceux-ci se trouvent après les autres sous la barre. A sur l'un d'eux liste les pistes. Silverdash360 retient la langue que vous choisissez et l'utilise pour les vidéos suivantes qui l'ont ; tant que vous n'en avez pas choisi, le son est dans la langue de la console quand elle est disponible, et les sous-titres ne s'affichent que pour ce qui est marqué comme forcé.

Les sous-titres peuvent être dans le fichier (SRT, ASS, SSA, WebVTT et texte MP4), ou dans un fichier à part à côté de la vidéo et du même nom, comme `Film.srt` ou `Film.en.srt` pour `Film.mkv`. Ils s'affichent en texte brut. Les sous-titres sous forme d'images, comme sur les DVD et les Blu-ray, ne sont pas affichés.

Les images défilent à gauche et à droite, et A lance un diaporama.

## Formats { #formats }

- **Vidéo** : fichiers MP4, M4V, MOV, MKV, WebM, AVI, WMV, MPEG, TS, VOB, FLV et OGV, contenant de la vidéo H.264, HEVC, MPEG-4, MPEG-2, VC-1, VP8, VP9 ou d'autres formats courants.
- **Musique** : MP3, M4A, AAC, FLAC, OGG, Opus, WMA, WAV, AIFF, AC-3 et DTS.
- **Images** : JPEG et PNG.

Rien n'a besoin d'être installé sur la console pour les lire. Les fichiers RealMedia sont affichés grisés, et ne sont pas lus.

Le 720p se lit bien, HEVC compris ; pour le 1080p, cela dépend du fichier, et un fichier à haut débit peut perdre des images ou saccader. Les formats Windows Media ont été peu testés sur une console jusqu'ici.

## Serveurs multimédias { #media-servers }

Les fichiers d'un serveur multimédia sont lus directement depuis le serveur. Quand le serveur propose un fichier sous plusieurs formes, Silverdash360 prend la première que la console peut suivre. Un serveur qui ne répond plus pendant 15 secondes est abandonné, et un serveur qui coupe la connexion est sollicité de nouveau. Si le vôtre n'est pas affiché :

- Vérifiez que son partage DLNA est activé. Dans Plex, c'est **Settings, DLNA, Enable the DLNA server**.
- La console et le serveur doivent être sur le même réseau, et le réseau doit laisser passer le multicast, ce que certaines configurations Wi-Fi bloquent.
