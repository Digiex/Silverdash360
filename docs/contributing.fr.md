# Contribuer { #contributing }

Les contributions sont les bienvenues : corrections, fonctionnalités, documentation, tests sur votre console, et bons rapports de bugs. Les pull requests vont sur [GitHub](https://github.com/Digiex/Silverdash360/pulls).

## Comment aider { #ways-to-help }

- **Signalez les problèmes et les idées** dans les [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) : consultez [Problèmes et idées](issues.md).
- **Testez sur votre console**, surtout avec une grande collection, des lecteurs USB, des serveurs multimédias ou des thèmes que d'autres n'ont peut-être pas, et dites ce qui fonctionne et ce qui ne fonctionne pas.
- **Traduisez-le** dans votre langue : consultez [Traduire](translating.md).
- **Améliorez la documentation** : chaque page ici a un lien de modification vers son fichier dans le dossier `docs`.
- **Corrigez quelque chose ou ajoutez une fonctionnalité** avec une pull request.

## Avant de commencer { #before-you-start }

Pour une petite correction, une pull request seule suffit. Pour une nouvelle fonctionnalité ou un changement plus important, ouvrez d'abord une [issue](https://github.com/Digiex/Silverdash360/issues), ou commentez-en une existante, pour que nous puissions nous mettre d'accord sur son fonctionnement avant que vous y passiez du temps. Les issues étiquetées [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) et [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) sont un bon point de départ.

## Faire un changement { #making-a-change }

1. Forkez le dépôt et créez une branche à partir de `master`.
2. Préparez la compilation : exécutez `.\tools\Configure.ps1`, qui trouve ou clone le SDK [Silverlight360](https://github.com/Digiex/Silverlight360) et le configure, et créez un runtime vous-même (consultez [Développement](development.md#building) et [Le runtime](development.md#the-runtime)).
3. Faites le changement, dans le style du code qui l'entoure.
4. Essayez-le sur une console qui exécute du homebrew, ou dans [xenia-edge](development.md#running-in-xenia-edge) : un build Debug, `tools\deploy.py` pour le mettre sur la console, et les tests de `tests` (consultez [Serveur de débogage et tests](development.md#debug-server-and-tests)).
5. Mettez à jour la documentation dans `docs` quand vous changez ce que les utilisateurs voient ou font.
6. Ouvrez une pull request vers `master`.

## Pull requests { #pull-requests }

- Limitez chacune à un seul changement, pour qu'elle soit facile à relire ; une correction et une fonctionnalité sans rapport font deux pull requests.
- Dites ce qu'elle change et pourquoi, quelle issue elle corrige (`Fixes #12`), et comment vous l'avez testée : sur quelle console ou dans xenia, et quelles suites de tests ont réussi.
- Les captures d'écran aident pour tout ce qui est à l'écran : `tools\screenshot.py` les prend depuis un build Debug en cours d'exécution (consultez le [README des tests](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)).
- Les messages de commit disent ce que fait le changement, en une première ligne courte, comme « Keep a theme pick for each profile ».
- Elle doit compiler avec `tools\Build.ps1 -Release` sans nouveaux avertissements.

## Ce qui ne peut pas y entrer { #what-cant-go-in }

- **Le runtime et les fichiers de l'application donneuse** : `default.xex`, `xcoreclr.dll`, les assemblys du framework et tout ce qui vient de l'application Plex ou de Microsoft. Ce n'est pas à Digiex de les distribuer, ils ne vont donc jamais dans le dépôt ni dans une version publiée sur GitHub.
- **Du code ou des fichiers du SDK Xbox 360**, ou des projets d'autres personnes dont les licences ne le permettent pas.
- **Tout ce qui est extrait du firmware d'une console**, comme les fichiers de son tableau de bord : Silverdash360 les lit sur la console à la place.

## Licence { #license }

Silverdash360 est distribué sous la [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) avec une condition supplémentaire. En ouvrant une pull request, vous acceptez que votre contribution soit distribuée sous les mêmes conditions.

## Questions { #questions }

Posez-les sur le [fil Silverdash360 sur Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/), ou dans l'issue sur laquelle vous travaillez.
