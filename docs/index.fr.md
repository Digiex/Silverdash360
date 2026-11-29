# Silverdash360

Silverdash360 est un tableau de bord pour la Xbox 360 : il affiche les jeux et applications de votre console, avec leurs jaquettes, et les lance. Il lit aussi votre musique, vos vidéos et vos images, depuis les lecteurs de la console et depuis les serveurs multimédias de votre réseau, et partage les lecteurs de la console par FTP. Il est écrit en C# sur la plateforme Silverlight de la console elle-même, avec [Silverlight360](https://github.com/Digiex/Silverlight360).

| | |
|---|---|
| ![Accueil](images/home.webp) | ![Jeux en jaquettes](images/games-covers.webp) |
| Accueil : les derniers titres joués et les applications | Une étagère de jaquettes, avec un en-tête pour chaque lettre |
| ![Jeux en liste](images/games-list.webp) | ![Détails du titre](images/title-details.webp) |
| La même étagère en liste | Les détails et les succès d'un titre |
| ![Médias](images/media.webp) | ![Profil](images/profile.webp) |
| Les lecteurs, les serveurs multimédias et les vidéos téléchargées | Votre profil et les titres auxquels vous avez joué |
| ![Rechercher](images/search.webp) | ![Paramètres](images/settings.webp) |
| La recherche pendant la saisie | Paramètres |
| ![Thème](images/theme.webp) | ![Éditeur de thème](images/theme-editor.webp) |
| Thèmes | L'éditeur de thème |

## Ce qu'il fait

- **Jeux et applications** : tout ce qui est installé sur le disque dur et les lecteurs USB, Games on Demand, Arcade, Indie et démos, jeux de la première Xbox, et homebrew dans les dossiers `Apps` et `Games`, avec les jaquettes et les détails de la boutique Xbox Marketplace. [Jeux et applications](games-and-apps.md)
- **Reprendre** : les derniers titres joués, et le disque dans le lecteur, sur la page d'accueil.
- **Médias** : musique, vidéos et images des lecteurs, des disques de données et des serveurs multimédias DLNA comme Plex, et les vidéos que vous avez téléchargées sur Xbox LIVE. [Médias](media.md)
- **Votre profil** : gamertag, gamerscore et succès. Chaque profil a ses propres sauvegardes, son thème et ses titres joués, et Silverdash360 suit vos connexions et déconnexions depuis le Guide. Il fonctionne aussi quand personne n'est connecté. [Se déplacer](getting-around.md#me)
- **Thèmes** : les thèmes du tableau de bord de la console avec leurs fonds d'écran, ses thèmes intégrés Spectrum, Day et Night, les couleurs Blades du premier tableau de bord, et un éditeur de thème pour composer le vôtre, chaque profil avec le sien. [Paramètres](settings.md#themes)
- **Serveur FTP, explorateur de fichiers et stockage** : les lecteurs de la console sur le réseau, chaque fichier qu'ils contiennent, et ce qui occupe l'espace. [Paramètres](settings.md)
- **Mises à jour** : il vous prévient quand une nouvelle version est disponible et l'installe. [Mise à jour](updating.md)
- **Écran d'accueil** : les paramètres de base au premier démarrage, et les nouveaux après une mise à jour. [Paramètres](settings.md#welcome-screen)

## Pour commencer

1. [Installez-le](install.md) : il faut une Xbox 360 qui exécute du homebrew, le paquet de base de Digiex et la dernière mise à jour de GitHub.
2. Prenez vos repères : [Se déplacer](getting-around.md) présente les commandes.
3. Si quelque chose ne va pas, consultez [Dépannage](troubleshooting.md), et [signalez-le](issues.md) sur GitHub si ce n'est pas indiqué. Les idées de fonctionnalités vont là aussi.

Silverdash360 est réalisé par [Digiex](https://digiex.net). Son code source est sur [GitHub](https://github.com/Digiex/Silverdash360) ; consultez [Développement](development.md) pour le compiler vous-même. Les contributions et les pull requests sont les bienvenues : consultez [Contribuer](contributing.md).
