# Translating

Silverdash360 can be shown in any language there's a translation for. It keeps its text as the console's own apps do (Viaplay's, for one): English is built into `Silverdash360.dll`, and each translation is a `Strings.<language>.resources` file beside `default.xex`. A string a translation doesn't have yet is shown in English.

It has translations into every language the Xbox 360's own dashboard has, and seven more:

| | |
|---|---|
| The dashboard's | Chinese (Simplified and Traditional), Dutch, French, German, Italian, Japanese, Korean, Norwegian, Polish, Portuguese (Brazil and Portugal), Russian, Spanish (Latin America and Spain), Swedish, Turkish |
| More | Czech, Danish, Finnish, Greek, Hungarian, Slovak, Ukrainian |

They were made by machine translation, so they want a native speaker's eye: corrections are very welcome (see [Making a translation](#making-a-translation)).

## Which language is shown

**Language** in settings, and on the welcome screen, picks it. **Same as the console**, the default, picks it as the console's own apps do:

1. The language of the console's locale, for Sweden and Norway, and for the countries whose language the console has no menus in: Swedish, Norwegian, Danish, Finnish, Greek, Hungarian, Slovak or Czech when the console is set to Sweden, Norway, Denmark, Finland, Greece, Hungary, Slovakia or the Czech Republic, whatever its language. The console has no Ukraine, so Ukrainian is picked in Language, in the settings.
2. The console's language with its country, such as `pt-br` for Portuguese in Brazil, then the language alone (`pt`).
3. English, when there's no translation for any of them.

Picking another language starts Silverdash360 again in it. The language picked is kept with the other settings; a translation that's no longer there falls back to the console's.

## Making a translation

The strings are in [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` is English. A translation is a copy of it named for its language:

1. Copy `Strings.resx` to `Strings.<code>.resx`, such as `Strings.fi.resx`. The code is the language's, in lower case: `fi`, `de`, `pt-br`. Silverdash360 looks for these:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Another needs adding to `Known` in `src/Silverdash360/Core/Languages.cs`.

2. Translate each `<value>`, and leave the `name`s as they are. Each string's `<comment>` says where it shows, when that isn't plain. Strings you leave out are shown in English, so a translation can be done a part at a time.
3. `Language.Name` is the language's name for itself, as the language list shows it: `suomi`, `Deutsch` (with a capital letter only where the language writes one).

### Regional variants

Where a language differs between countries, one file is the language in full and another, named for its country, has only what that country says differently. Each string of the country's file comes before the language's, and the language's before English:

| File | |
|---|---|
| `Strings.es.resx` | Spanish, as Latin America writes it |
| `Strings.es-es.resx` | What Spain says differently: `vídeo` for `video` |
| `Strings.pt.resx` | Portuguese, as Brazil writes it |
| `Strings.pt-pt.resx` | What Portugal says differently: `ecrã` for `tela`, `ficheiro` for `arquivo` |

A console set to a country picks its file, so a Spanish console in Spain shows `es-es` over `es`, and one in Mexico or Argentina `es`. Each file's `Language.Name` names its variant, as the language list shows them: `español (España)`, `español (Latinoamérica)`. Put in a country's file only the strings that differ, and its `Language.Name`; `tools/strings.py check` says how many it has of its own.

What to keep as it is:

- `{0}`, `{1}` and so on, the values put in: a name, a size, a count. They can move within the sentence.
- In the button legends at the bottom of a page (`A select   B back`), the buttons' names: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` and `BACK`, and `LEFT`, `RIGHT`, `UP` and `DOWN`, which are drawn as arrows. After a key or a remote's button they're shown as that device's. Each item starts with its buttons, and three spaces part the items: `A valitse   B takaisin`. A sentence that names a button (`Press A to ...`) keeps the name once, as a word of its own, for the same reason.
- `Controls.Keyboard.Letters` is the search keyboard's keys, in order, ten to a row: your language's letters, then the digits, such as `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` for Finnish or Swedish. Search ignores accents, so plain letters find accented names too, and Y on the search page opens the console's own keyboard for anything else.
- `Format.Date` and `Format.DateTime` are how a date is written, in .NET's custom format: `dd.MM.yyyy` and `dd.MM.yyyy HH:mm` for Finnish. Leave the letters for the parts (`dd`, `MM`, `yyyy`, `HH`, `mm`) and change the order and what's between them.

A string for a count has a key for each form the count takes: `.One` and `.Other` in English (`{0} title`, `{0} titles`). A language can have others:

| Language | Forms |
|---|---|
| Most, such as German, Finnish, Swedish, Spanish, European Portuguese | `.One` (1), `.Other` |
| French, Brazilian Portuguese | `.One` (0 and 1), `.Other` |
| Japanese, Korean, Chinese, Turkish | `.Other` only |
| Polish | `.One` (1), `.Few` (2 to 4, 22 to 24...), `.Many` (the rest) |
| Russian, Ukrainian | `.One` (1, 21, 31...), `.Few` (2 to 4, 22 to 24...), `.Many` (the rest) |
| Czech, Slovak | `.One` (1), `.Few` (2 to 4), `.Other` |

Add the forms your language needs, such as `Shelf.Titles.Few`; one it doesn't have uses `.Other`.

## Trying it

Without building, `tools/strings.py` makes the file Silverdash360 reads:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Copy the `Strings.fi.resources` it writes into Silverdash360's folder on the console, beside `default.xex` (over FTP, for one), start Silverdash360 again and pick the language under Settings > **Language**.

A build puts every translation in the package by itself, and releases have them, so an update brings them too.

Check a translation before sending it in:

```
python tools/strings.py check
```

It says when a translation has a key English hasn't, or a string with other `{0}`s than English's, and how many strings are still in English. For developers, it also checks that every key the code uses is in `Strings.resx`, and every one there is used.

Send a translation as a pull request (see [Contributing](contributing.md)), or attach it to an issue.

## Testing that everything is translated

`tools/strings.py pseudo` writes a test language, `qps`: every string in English, in brackets, with accents. Text that shows without them on a page wasn't moved into the strings. After a build:

```
python tools/strings.py pseudo src/Silverdash360/bin/Release/xbox
```

writes it into the package, so `tools\deploy.py` takes it along; pick **Pseudo [qps]** under Settings > **Language**. The debug server's `lang.state` says which language is shown and how many strings it has, and `lang.pick <code>` picks one for the next start.

## Reviewing a translation

Look through the pages in the language, on a console or in xenia, for text that doesn't fit: wider than the room it has, so it's cut off at the edge. Settings, the button legends and the buttons have the least room. Make such a string shorter. `tools/screenshot.py` saves what's on the screen as a PNG, from a dashboard with the debug server on:

```
python tools/screenshot.py 192.168.1.20 settings.png
```

## Chinese, Japanese and Korean

Silverdash360 brings its own fonts, all under the SIL Open Font License, in `src/Silverdash360/Assets/Fonts/Avalonia`: Noto Sans for Latin, Greek and Cyrillic, and Noto Sans SC, TC, JP and KR for Simplified and Traditional Chinese, Japanese and Korean. They're cut down to the characters their strings use and the most common ones of each language, for the names of games. After the strings gain characters, make them again from the fonts in [Google Fonts](https://github.com/google/fonts), which `tools/avalonia_fonts.py` lists, in a folder of their own:

```
python tools/avalonia_fonts.py <folder>
```

`tools/strings.py check` says when a string has a character the fonts haven't.

## Translating the docs

These pages can be in other languages too: a translation of a page sits beside it, named for its language, as `docs/install.es.md` is `docs/install.md` in Spanish, published at `/es/install/`. Every page but The store and On a PC is in every language the app is, with Spanish and Portuguese as one each (Chinese is `zh_TW` and `zh_CN` here: the site's theme takes only letters and `_` in a language's name). Keep a translated page's links as the English page's (`install.md`, `images/home.webp`): they go to the page in the same language where there's one, and to the English page where there isn't. Name what's on screen as the app's translation does. A language the site doesn't have yet is added to the `i18n` plugin's `languages` in `mkdocs.yml`, with its navigation's names, and the theme's words (Search docs, Previous, Next...) to `tools/docs_theme_words.json` for a language the theme hasn't them all in.

The screenshots on a translated page are in its language: `images/home.es.webp` in place of `images/home.webp`. `tools/docs_screenshots.py` takes them from a running dashboard with the debug server on, with the [test library](development.md#the-test-library) on the shelves:

```
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```
