# Traduire { #translating }

Silverdash360 peut s'afficher dans toute langue pour laquelle il existe une traduction. Il garde ses textes comme le font les applications de la console elle-même (celle de Viaplay, par exemple) : l'anglais est intégré à `Silverdash360.dll`, et chaque traduction est un fichier `Strings.<language>.resources` à côté de `default.xex`. Une chaîne qu'une traduction n'a pas encore s'affiche en anglais.

Il a des traductions dans toutes les langues du tableau de bord de la Xbox 360 elle-même, et sept de plus :

| | |
|---|---|
| Celles du tableau de bord | Chinois (simplifié et traditionnel), néerlandais, français, allemand, italien, japonais, coréen, norvégien, polonais, portugais (Brésil et Portugal), russe, espagnol (Amérique latine et Espagne), suédois, turc |
| En plus | Tchèque, danois, finnois, grec, hongrois, slovaque, ukrainien |

Elles ont été faites par traduction automatique, elles méritent donc le regard d'un locuteur natif : les corrections sont les bienvenues (consultez [Faire une traduction](#making-a-translation)).

## Quelle langue est affichée { #which-language-is-shown }

**Langue** dans les paramètres, et sur l'écran d'accueil, la choisit. **Comme la console**, par défaut, la choisit comme le font les applications de la console elle-même :

1. La langue de la région de la console, pour la Suède et la Norvège, et pour les pays dans la langue desquels la console n'a pas de menus : suédois, norvégien, danois, finnois, grec, hongrois, slovaque ou tchèque quand la console est réglée sur la Suède, la Norvège, le Danemark, la Finlande, la Grèce, la Hongrie, la Slovaquie ou la République tchèque, quelle que soit sa langue. La console n'a pas l'Ukraine, l'ukrainien se choisit donc dans Langue, dans les paramètres.
2. La langue de la console avec son pays, comme `pt-br` pour le portugais au Brésil, puis la langue seule (`pt`).
3. L'anglais, quand il n'y a de traduction pour aucune d'elles.

Choisir une autre langue redémarre Silverdash360 dans celle-ci. La langue choisie est gardée avec les autres paramètres ; une traduction qui n'est plus là revient à celle de la console.

## Faire une traduction { #making-a-translation }

Les chaînes sont dans [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` est l'anglais. Une traduction en est une copie nommée d'après sa langue :

1. Copiez `Strings.resx` en `Strings.<code>.resx`, comme `Strings.fi.resx`. Le code est celui de la langue, en minuscules : `fi`, `de`, `pt-br`. Silverdash360 cherche ceux-ci :

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Un autre doit être ajouté à `Known` dans `src/Silverdash360/Core/Languages.cs`.

2. Traduisez chaque `<value>`, et laissez les `name` tels quels. Le `<comment>` de chaque chaîne dit où elle s'affiche, quand ce n'est pas évident. Les chaînes que vous laissez de côté s'affichent en anglais, une traduction peut donc se faire partie par partie.
3. `Language.Name` est le nom que la langue se donne, tel que la liste des langues l'affiche : `suomi`, `Deutsch` (avec une majuscule seulement là où la langue en met une).

### Variantes régionales { #regional-variants }

Là où une langue diffère d'un pays à l'autre, un fichier contient la langue complète et un autre, nommé d'après son pays, seulement ce que ce pays dit autrement. Chaque chaîne du fichier du pays passe avant celle de la langue, et celle de la langue avant l'anglais :

| Fichier | |
|---|---|
| `Strings.es.resx` | L'espagnol, tel que l'écrit l'Amérique latine |
| `Strings.es-es.resx` | Ce que l'Espagne dit autrement : `vídeo` pour `video` |
| `Strings.pt.resx` | Le portugais, tel que l'écrit le Brésil |
| `Strings.pt-pt.resx` | Ce que le Portugal dit autrement : `ecrã` pour `tela`, `ficheiro` pour `arquivo` |

Une console réglée sur un pays choisit son fichier, donc une console espagnole en Espagne affiche `es-es` avant `es`, et une au Mexique ou en Argentine `es`. Le `Language.Name` de chaque fichier nomme sa variante, telle que la liste des langues les affiche : `español (España)`, `español (Latinoamérica)`. Ne mettez dans le fichier d'un pays que les chaînes qui diffèrent, et son `Language.Name` ; `tools/strings.py check` indique combien il en a en propre.

Ce qu'il faut garder tel quel :

- `{0}`, `{1}` et ainsi de suite, les valeurs insérées : un nom, une taille, un nombre. Elles peuvent changer de place dans la phrase.
- Dans les légendes des boutons en bas d'une page (`A select   B back`), les noms des boutons : `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` et `BACK`, ainsi que `LEFT`, `RIGHT`, `UP` et `DOWN`, qui sont dessinés comme des flèches. Après une touche ou un bouton de télécommande, ils sont affichés comme ceux de cet appareil. Chaque élément commence par ses boutons, et trois espaces séparent les éléments : `A valitse   B takaisin`. Une phrase qui nomme un bouton (`Press A to ...`) garde ce nom une seule fois, comme un mot à part, pour la même raison.
- `Controls.Keyboard.Letters` correspond aux touches du clavier de recherche, dans l'ordre, dix par rangée : les lettres de votre langue, puis les chiffres, comme `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` pour le finnois ou le suédois. La recherche ignore les accents, donc des lettres simples trouvent aussi les noms accentués, et Y sur la page de recherche ouvre le clavier de la console elle-même pour tout le reste.
- `Format.Date` et `Format.DateTime` indiquent comment une date s'écrit, au format personnalisé de .NET : `dd.MM.yyyy` et `dd.MM.yyyy HH:mm` pour le finnois. Laissez les lettres des parties (`dd`, `MM`, `yyyy`, `HH`, `mm`) et changez l'ordre et ce qui les sépare.

Une chaîne pour un nombre a une clé pour chaque forme que prend le nombre : `.One` et `.Other` en anglais (`{0} title`, `{0} titles`). Une langue peut en avoir d'autres :

| Langue | Formes |
|---|---|
| La plupart, comme l'allemand, le finnois, le suédois, l'espagnol, le portugais européen | `.One` (1), `.Other` |
| Français, portugais du Brésil | `.One` (0 et 1), `.Other` |
| Japonais, coréen, chinois, turc | `.Other` seulement |
| Polonais | `.One` (1), `.Few` (2 à 4, 22 à 24...), `.Many` (le reste) |
| Russe, ukrainien | `.One` (1, 21, 31...), `.Few` (2 à 4, 22 à 24...), `.Many` (le reste) |
| Tchèque, slovaque | `.One` (1), `.Few` (2 à 4), `.Other` |

Ajoutez les formes dont votre langue a besoin, comme `Shelf.Titles.Few` ; une forme qu'elle n'a pas utilise `.Other`.

## L'essayer { #trying-it }

Sans compiler, `tools/strings.py` crée le fichier que Silverdash360 lit :

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Copiez le `Strings.fi.resources` qu'il écrit dans le dossier de Silverdash360 sur la console, à côté de `default.xex` (par FTP, par exemple), redémarrez Silverdash360 et choisissez la langue sous Paramètres > **Langue**.

Un build met de lui-même chaque traduction dans le paquet, et les versions publiées les contiennent, une mise à jour les apporte donc aussi.

Vérifiez une traduction avant de l'envoyer :

```
python tools/strings.py check
```

Il indique quand une traduction a une clé que l'anglais n'a pas, ou une chaîne avec d'autres `{0}` que l'anglais, et combien de chaînes sont encore en anglais. Pour les développeurs, il vérifie aussi que chaque clé utilisée par le code est dans `Strings.resx`, et que chacune de celles qui s'y trouvent est utilisée.

Envoyez une traduction sous forme de pull request (consultez [Contribuer](contributing.md)), ou joignez-la à une issue.

## Vérifier que tout est traduit { #testing-that-everything-is-translated }

`tools/strings.py pseudo` écrit une langue de test, `qps` : chaque chaîne en anglais, entre crochets, avec des accents. Un texte qui s'affiche sans eux sur une page n'a pas été déplacé dans les chaînes. Après un build :

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

l'écrit dans le paquet, donc `tools\deploy.py` l'emporte ; choisissez **Pseudo [qps]** sous Paramètres > **Langue**. La commande `lang.state` du serveur de débogage indique quelle langue est affichée et combien de chaînes elle a, et `lang.pick <code>` en choisit une pour le prochain démarrage.

## Relire une traduction { #reviewing-a-translation }

Parcourez les pages dans la langue, sur une console ou dans xenia, à la recherche de texte qui ne tient pas : plus large que la place qu'il a, donc coupé au bord. Les paramètres, les légendes des boutons et les boutons sont ce qui a le moins de place. Raccourcissez une telle chaîne. `tools/screenshot.py` enregistre ce qui est à l'écran en PNG, depuis un tableau de bord avec le serveur de débogage activé :

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Chinois, japonais et coréen { #chinese-japanese-and-korean }

Silverdash360 apporte ses propres polices, toutes sous la SIL Open Font License, dans `src/Silverdash360/Assets/Fonts/Avalonia` : Noto Sans pour le latin, le grec et le cyrillique, et Noto Sans SC, TC, JP et KR pour le chinois simplifié et traditionnel, le japonais et le coréen. Elles sont réduites aux caractères qu'utilisent leurs chaînes et aux plus courants de chaque langue, pour les noms des jeux. Quand les chaînes gagnent des caractères, refaites-les à partir des polices de [Google Fonts](https://github.com/google/fonts) que liste `tools/avalonia_fonts.py`, placées dans un dossier à elles :

```
python tools/avalonia_fonts.py <folder>
```

`tools/strings.py check` indique quand une chaîne a un caractère que les polices n'ont pas.

## Traduire la documentation { #translating-the-docs }

Ces pages peuvent aussi être dans d'autres langues : la traduction d'une page se trouve à côté d'elle, nommée d'après sa langue, comme `docs/install.es.md` est `docs/install.md` en espagnol, publié à `/es/install/`. Toutes les pages sauf La boutique et Sur un PC sont dans toutes les langues de l'application, avec l'espagnol et le portugais en une seule version chacun (le chinois est `zh_TW` et `zh_CN` ici : le thème du site n'accepte que des lettres et `_` dans le nom d'une langue). Gardez les liens d'une page traduite comme ceux de la page anglaise (`install.md`, `images/home.webp`) : ils mènent à la page dans la même langue là où il y en a une, et à la page anglaise là où il n'y en a pas. Nommez ce qui est à l'écran comme le fait la traduction de l'application. Une langue que le site n'a pas encore s'ajoute aux `languages` du plugin `i18n` dans `mkdocs.yml`, avec les noms de sa navigation, et les mots du thème (Search docs, Previous, Next...) à `tools/docs_theme_words.json` pour une langue dans laquelle le thème ne les a pas tous.

Les captures d'écran d'une page traduite sont dans sa langue : `images/home.es.webp` à la place de `images/home.webp`. `tools/docs_screenshots.py` les prend depuis un tableau de bord en cours d'exécution avec le serveur de débogage activé, avec la [bibliothèque de test](development.md#the-test-library) sur les étagères :

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
