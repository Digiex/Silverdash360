# Übersetzen { #translating }

Silverdash360 kann in jeder Sprache angezeigt werden, für die es eine Übersetzung gibt. Es hält seine Texte so wie die eigenen Apps der Konsole (die von Viaplay zum Beispiel): Englisch ist in `Silverdash360.dll` eingebaut, und jede Übersetzung ist eine Datei `Strings.<language>.resources` neben `default.xex`. Ein String, den eine Übersetzung noch nicht hat, wird auf Englisch angezeigt.

Es hat Übersetzungen in jede Sprache, die die Xbox Steuerung der Xbox 360 hat, und sieben weitere:

| | |
|---|---|
| Die des Dashboards | Chinesisch (vereinfacht und traditionell), Niederländisch, Französisch, Deutsch, Italienisch, Japanisch, Koreanisch, Norwegisch, Polnisch, Portugiesisch (Brasilien und Portugal), Russisch, Spanisch (Lateinamerika und Spanien), Schwedisch, Türkisch |
| Weitere | Tschechisch, Dänisch, Finnisch, Griechisch, Ungarisch, Slowakisch, Ukrainisch |

Sie wurden maschinell übersetzt und brauchen daher den Blick von Muttersprachlern: Korrekturen sind sehr willkommen (siehe [Eine Übersetzung erstellen](#making-a-translation)).

## Welche Sprache angezeigt wird { #which-language-is-shown }

**Sprache** in den Einstellungen und auf dem Willkommensbildschirm wählt sie. **Wie die Konsole**, der Standard, wählt sie so wie die eigenen Apps der Konsole:

1. Die Sprache der Region der Konsole, für Schweden und Norwegen und für die Länder, in deren Sprache die Konsole keine Menüs hat: Schwedisch, Norwegisch, Dänisch, Finnisch, Griechisch, Ungarisch, Slowakisch oder Tschechisch, wenn die Konsole auf Schweden, Norwegen, Dänemark, Finnland, Griechenland, Ungarn, die Slowakei oder Tschechien eingestellt ist, gleich welche Sprache sie hat. Die Konsole kennt keine Ukraine, daher wird Ukrainisch unter Sprache in den Einstellungen gewählt.
2. Die Sprache der Konsole mit ihrem Land, etwa `pt-br` für Portugiesisch in Brasilien, dann die Sprache allein (`pt`).
3. Englisch, wenn es für keine davon eine Übersetzung gibt.

Wählen Sie eine andere Sprache, startet Silverdash360 in ihr neu. Die gewählte Sprache wird mit den anderen Einstellungen gespeichert; eine Übersetzung, die nicht mehr da ist, fällt auf die der Konsole zurück.

Die Steuerelemente, die mit der Silverlight-Plattform kommen, etwa die Leiste des Videoplayers, folgen derselben Sprache, aus `Microsoft.Xbox.Strings.<culture>.resources` der Laufzeitumgebung. Die Laufzeitumgebung hat sie in 18 Sprachen: Dänisch, Niederländisch, Englisch, Finnisch, Französisch (Frankreich und Kanada), Deutsch, Italienisch, Japanisch, Koreanisch, Norwegisch, Polnisch, Portugiesisch (Brasilien), Russisch, Spanisch (Spanien und Mexiko), Schwedisch und Chinesisch (Hongkong). Für andere siehe [Die Strings der Plattform](#the-platforms-strings).

## Eine Übersetzung erstellen { #making-a-translation }

Die Strings liegen in [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings). `Strings.resx` ist Englisch. Eine Übersetzung ist eine Kopie davon, nach ihrer Sprache benannt:

1. Kopieren Sie `Strings.resx` nach `Strings.<code>.resx`, etwa `Strings.fi.resx`. Der Code ist der der Sprache, in Kleinbuchstaben: `fi`, `de`, `pt-br`. Silverdash360 sucht nach diesen:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    Eine andere muss zu `Known` in `src/Silverdash360/Core/Languages.cs` hinzugefügt werden.

2. Übersetzen Sie jedes `<value>` und lassen Sie die `name`s, wie sie sind. Der `<comment>` jedes Strings sagt, wo er erscheint, wenn das nicht offensichtlich ist. Strings, die Sie auslassen, werden auf Englisch angezeigt, eine Übersetzung kann also Stück für Stück entstehen.
3. `Language.Name` ist der Name der Sprache in ihr selbst, wie die Sprachliste ihn zeigt: `suomi`, `Deutsch` (mit einem Großbuchstaben nur dort, wo die Sprache einen schreibt).

### Regionale Varianten { #regional-variants }

Wo sich eine Sprache zwischen Ländern unterscheidet, ist eine Datei die vollständige Sprache und eine andere, nach ihrem Land benannt, enthält nur das, was dieses Land anders sagt. Jeder String der Länderdatei geht dem der Sprache vor, und der der Sprache dem Englischen:

| Datei | |
|---|---|
| `Strings.es.resx` | Spanisch, wie Lateinamerika es schreibt |
| `Strings.es-es.resx` | Was Spanien anders sagt: `vídeo` für `video` |
| `Strings.pt.resx` | Portugiesisch, wie Brasilien es schreibt |
| `Strings.pt-pt.resx` | Was Portugal anders sagt: `ecrã` für `tela`, `ficheiro` für `arquivo` |

Eine auf ein Land eingestellte Konsole wählt dessen Datei, eine spanische Konsole in Spanien zeigt also `es-es` über `es`, und eine in Mexiko oder Argentinien `es`. Der `Language.Name` jeder Datei nennt ihre Variante, wie die Sprachliste sie zeigt: `español (España)`, `español (Latinoamérica)`. Nehmen Sie in die Datei eines Landes nur die Strings auf, die sich unterscheiden, und ihren `Language.Name`; `tools/strings.py check` sagt, wie viele eigene sie hat.

Was so bleibt, wie es ist:

- `{0}`, `{1}` und so weiter, die eingesetzten Werte: ein Name, eine Größe, eine Anzahl. Sie können sich im Satz verschieben.
- In den Tastenlegenden unten auf einer Seite (`A select   B back`) die Namen der Tasten: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START` und `BACK`, sowie `LEFT`, `RIGHT`, `UP` und `DOWN`, die als Pfeile gezeichnet werden. Nach einer Taste der Tastatur oder einer Fernbedienung erscheinen sie als die dieses Geräts. Jeder Eintrag beginnt mit seinen Tasten, und drei Leerzeichen trennen die Einträge: `A valitse   B takaisin`. Ein Satz, der eine Taste nennt (`Press A to ...`), behält aus demselben Grund den Namen einmal bei, als eigenes Wort.
- `Controls.Keyboard.Letters` sind die Tasten der Suchtastatur, der Reihe nach, zehn pro Zeile: die Buchstaben Ihrer Sprache, dann die Ziffern, etwa `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` für Finnisch oder Schwedisch. Die Suche ignoriert Akzente, einfache Buchstaben finden also auch Namen mit Akzenten, und Y auf der Suchseite öffnet die Tastatur der Konsole für alles andere.
- `Format.Date` und `Format.DateTime` sind die Schreibweise eines Datums, im benutzerdefinierten Format von .NET: `dd.MM.yyyy` und `dd.MM.yyyy HH:mm` für Finnisch. Lassen Sie die Buchstaben für die Teile (`dd`, `MM`, `yyyy`, `HH`, `mm`) und ändern Sie die Reihenfolge und das, was dazwischen steht.

Ein String für eine Anzahl hat einen Schlüssel für jede Form, die die Anzahl annimmt: `.One` und `.Other` im Englischen (`{0} title`, `{0} titles`). Eine Sprache kann andere haben:

| Sprache | Formen |
|---|---|
| Die meisten, etwa Deutsch, Finnisch, Schwedisch, Spanisch, europäisches Portugiesisch | `.One` (1), `.Other` |
| Französisch, brasilianisches Portugiesisch | `.One` (0 und 1), `.Other` |
| Japanisch, Koreanisch, Chinesisch, Türkisch | nur `.Other` |
| Polnisch | `.One` (1), `.Few` (2 bis 4, 22 bis 24...), `.Many` (der Rest) |
| Russisch, Ukrainisch | `.One` (1, 21, 31...), `.Few` (2 bis 4, 22 bis 24...), `.Many` (der Rest) |
| Tschechisch, Slowakisch | `.One` (1), `.Few` (2 bis 4), `.Other` |

Fügen Sie die Formen hinzu, die Ihre Sprache braucht, etwa `Shelf.Titles.Few`; eine, die sie nicht hat, verwendet `.Other`.

## Ausprobieren { #trying-it }

Ohne Build erstellt `tools/strings.py` die Datei, die Silverdash360 liest:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

Kopieren Sie die `Strings.fi.resources`, die es schreibt, in den Ordner von Silverdash360 auf der Konsole, neben `default.xex` (zum Beispiel über FTP), starten Sie Silverdash360 neu und wählen Sie die Sprache unter Einstellungen > **Sprache**.

Ein Build legt jede Übersetzung von selbst ins Paket (`.\tools\Build.ps1`), und Versionen enthalten sie, ein Update bringt sie also mit.

Prüfen Sie eine Übersetzung, bevor Sie sie einreichen:

```
python tools/strings.py check
```

Es meldet, wenn eine Übersetzung einen Schlüssel hat, den das Englische nicht hat, oder einen String mit anderen `{0}`s als im Englischen, und wie viele Strings noch auf Englisch sind. Für Entwickler prüft es auch, dass jeder Schlüssel, den der Code verwendet, in `Strings.resx` steht, und jeder dort verwendet wird.

Reichen Sie eine Übersetzung als Pull Request ein (siehe [Mitwirken](contributing.md)) oder hängen Sie sie an ein Issue an.

## Die Strings der Plattform { #the-platforms-strings }

Die Steuerelemente der Plattform haben ihre eigenen Strings, `Microsoft.Xbox.Strings.<culture>.resources` der Laufzeitumgebung. Sie gehören Microsoft und stammen aus der Spender-App, daher sind sie nicht im Repository, Übersetzungen davon können es aber sein: Legen Sie sie in `src/Silverdash360/Strings/Microsoft.Xbox` als `Microsoft.Xbox.Strings.<culture>.resx` ab, mit Sprache und Land, etwa `cs-cz` oder `pt-pt`. Der Build legt sie neben die der Laufzeitumgebung ins Paket, und eine für eine Kultur, die die Laufzeitumgebung hat, geht der der Laufzeitumgebung vor.

Um eine aus dem Englischen der Laufzeitumgebung zu beginnen, mit gebautem Laufzeitprofil:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

Es schreibt `Microsoft.Xbox.Strings.en-us.resx` nach `src/Silverdash360/Strings/Microsoft.Xbox/base`, das git ignoriert. Kopieren Sie sie aus `base` heraus, benennen Sie sie nach der Kultur um und übersetzen Sie sie. Lassen Sie die Schlüssel, die auf `Runes` enden, die Buchstaben, die das eigene Tastatur-Steuerelement der Plattform anbietet, als Buchstaben: Fügen Sie die Ihrer Sprache hinzu (`abcdefghijklmnopqrstuvwxyzåäö`).

Die Steuerelemente wählen die Kultur der angezeigten Sprache mit dem Land der Konsole zuerst (`pt-br` auf einer brasilianischen Konsole), dann die übliche der Sprache (`fi-fi`), dann `en-us`.

Die Debug-Strings der Plattform, die Meldungen der Ausnahmen, die ihre Steuerelemente auslösen, bleiben auf Englisch. Die Laufzeitumgebung liest sie nur aus `Microsoft.Xbox.DebugStrings.resources` und lässt eine App keine andere Sprache dafür wählen. Sie erscheinen nur in Protokollen. `tools/strings.py sdk` schreibt sie ebenfalls nach `base`, als `Microsoft.Xbox.DebugStrings.resx`, zum Lesen.

## Prüfen, ob alles übersetzt ist { #testing-that-everything-is-translated }

`tools/strings.py pseudo` schreibt eine Testsprache, `qps`: jeder String auf Englisch, in Klammern, mit Akzenten. Text, der auf einer Seite ohne sie erscheint, wurde nicht in die Strings verschoben. Nach einem Debug-Build:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

schreibt sie ins Paket, mit den Steuerelementen der Plattform darin, sodass `.\tools\Run.ps1 -Install` und `tools\deploy.py` sie mitnehmen; wählen Sie **Pseudo [qps]** unter Einstellungen > **Sprache**. `lang.state` des Debug-Servers sagt, welche Sprache angezeigt wird und wie viele Strings sie hat, und `lang.pick <code>` wählt eine für den nächsten Start.

## Eine Übersetzung prüfen { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` nimmt die Bildschirme einer Übersetzung in xenia auf, mit der Testbibliothek in den Regalen, und prüft jeden auf Text, der nicht passt: breiter als der Platz, den er hat, sodass er am Rand abgeschnitten wird. Nach einem Debug-Build:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

Es stellt die Bildschirme nebeneinander, Englisch zuerst, in `index.html` in seinem Ordner (`%TEMP%\silverdash-screenshots\review`), mit jedem Text, der nicht passt, unter seinem Bildschirm und mit dem Schlüssel seines Strings, etwa `Settings.FileBrowser.Detail`, und alle zusammen oben. Kürzen Sie einen solchen String. `ui.clipped` des Debug-Servers macht dieselbe Prüfung für das, was gerade auf dem Bildschirm ist, auch auf einer Konsole, für die Bildschirme, die xenia nicht zeigen kann, etwa Systemeinstellungen.

## Chinesisch, Japanisch und Koreanisch { #chinese-japanese-and-korean }

Die Silverlight-Laufzeitumgebung der Konsole hat Schriftarten für Japanisch und Koreanisch (Xbox JK) und traditionelles Chinesisch (Xbox TC), aber nicht für vereinfachtes Chinesisch. Silverdash360 zeigt vereinfachtes Chinesisch in Noto Sans SC (SIL Open Font License), reduziert auf die Zeichen, die seine Strings verwenden, in `src/Silverdash360/Assets/Fonts`. Wenn sich die Strings für vereinfachtes Chinesisch ändern, erstellen Sie sie erneut aus Noto Sans SC (`ofl/notosanssc` in [Google Fonts](https://github.com/google/fonts)):

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` meldet, wenn ein String ein Zeichen hat, das die Schriftart nicht hat.

## Die Dokumentation übersetzen { #translating-the-docs }

Diese Seiten können auch in anderen Sprachen sein: Die Übersetzung einer Seite liegt neben ihr, nach ihrer Sprache benannt, so wie `docs/install.es.md` die Seite `docs/install.md` auf Spanisch ist, veröffentlicht unter `/es/install/`. Startseite, Installation und Aktualisieren gibt es in jeder Sprache, die die App hat, mit Spanisch und Portugiesisch als jeweils einer (Chinesisch ist hier `zh_TW` und `zh_CN`: Das Theme der Website nimmt im Namen einer Sprache nur Buchstaben und `_`). Behalten Sie die Links einer übersetzten Seite wie die der englischen (`install.md`, `images/home.webp`): Sie führen zur Seite in derselben Sprache, wo es eine gibt, und sonst zur englischen Seite. Benennen Sie, was auf dem Bildschirm ist, so wie die Übersetzung der App. Eine Sprache, die die Website noch nicht hat, wird zu `languages` des Plugins `i18n` in `mkdocs.yml` hinzugefügt, mit den Namen ihrer Navigation, und die Wörter des Themes (Search docs, Previous, Next...) zu `tools/docs_theme_words.json` für eine Sprache, für die das Theme sie nicht alle hat.

Die Screenshots auf einer übersetzten Seite sind in ihrer Sprache: `images/home.es.webp` anstelle von `images/home.webp`. `tools/Screenshots.ps1` nimmt sie in xenia auf, mit der Testbibliothek in den Regalen, nach einem Debug-Build:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
