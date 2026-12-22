# Problèmes et idées { #problems-and-ideas }

Les problèmes et les demandes de fonctionnalités vont dans les [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), où ils sont suivis jusqu'à ce qu'ils soient corrigés ou réalisés. Il vous faut un compte GitHub, qui est gratuit. Pour les questions et les discussions sur Silverdash360, il y a le [fil Silverdash360 sur Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Avant d'en ouvrir une, parcourez les [issues ouvertes](https://github.com/Digiex/Silverdash360/issues) au cas où elle y serait déjà. Un 👍 sur une issue indique que vous le voulez aussi, et un commentaire peut ajouter ce qui est différent chez vous.

## Signaler un problème { #reporting-a-problem }

Consultez d'abord [Dépannage](troubleshooting.md). Si ce n'est pas là, [signalez le problème](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). Le formulaire demande :

- **Ce qui s'est passé**, et ce à quoi vous vous attendiez à la place.
- **Comment le reproduire** : la section, la page ou le titre, et les boutons sur lesquels vous avez appuyé.
- **La version** : **Version** dans les paramètres, comme `1.0.0, build 700 (commit 3c4fe74)`, et si cela a commencé après une mise à jour depuis la 0.5.0 ou une version antérieure. Mettre d'abord à jour vers la [dernière version](updating.md) vaut la peine, au cas où ce serait déjà corrigé.
- **La console** : **Version du système** dans les paramètres, et s'il s'agit d'une console du commerce (RGH, JTAG), d'un kit de développement ou de l'émulateur xenia.
- **Le style du tableau de bord et les plugins** que vous avez, le cas échéant : les deux sont dans les paramètres. Savoir si cela se produit encore sans eux aide beaucoup : consultez [Dépannage](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **Le journal**, si vous le pouvez : `Data\Logs\silverdash.log.last` dans le dossier de Silverdash360, de la session qui a mal tourné, ou `silverdash.log` pendant qu'il s'exécute encore. Si Silverdash360 s'est fermé de lui-même ou ne démarre pas, ajoutez `default.log` (ou `default.log.last`, de la session précédente), à côté de `default.xex`, et une photo du message affiché par la console, s'il y en a eu un. Copiez-les avec le [serveur FTP](settings.md#ftp-server) et faites-les glisser dans le formulaire. Ils contiennent votre gamertag et les noms de vos jeux et applications.

Une capture d'écran ou une photo de l'écran aide aussi.

## Demander une fonctionnalité { #asking-for-a-feature }

[Demandez une fonctionnalité](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml) : ce que vous aimeriez que Silverdash360 fasse, et en quoi cela vous aiderait. La façon dont l'Interface Xbox ou un autre tableau de bord le fait est utile à savoir.

Pour le corriger ou le réaliser vous-même, consultez [Contribuer](contributing.md) : les pull requests sont les bienvenues.
