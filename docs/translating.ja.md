# 翻訳 { #translating }

Silverdash360 は、翻訳がある言語ならどれでも表示できます。テキストは本体のアプリ (たとえば Viaplay のもの) と同じ方法で持っています: 英語は `Silverdash360.dll` に組み込まれ、翻訳はそれぞれ `default.xex` の隣にある `Strings.<language>.resources` ファイルです。翻訳にまだない文字列は英語で表示されます。

Xbox 360 自身のダッシュボードにあるすべての言語と、さらに 7 つの言語の翻訳があります:

| | |
|---|---|
| ダッシュボードの言語 | 中国語 (簡体字と繁体字)、オランダ語、フランス語、ドイツ語、イタリア語、日本語、韓国語、ノルウェー語、ポーランド語、ポルトガル語 (ブラジルとポルトガル)、ロシア語、スペイン語 (ラテンアメリカとスペイン)、スウェーデン語、トルコ語 |
| 追加の言語 | チェコ語、デンマーク語、フィンランド語、ギリシャ語、ハンガリー語、スロバキア語、ウクライナ語 |

これらは機械翻訳で作ったので、ネイティブ スピーカーの目が必要です: 修正を大いに歓迎します ([翻訳を作る](#making-a-translation) を参照)。

## 表示される言語 { #which-language-is-shown }

設定とようこそ画面の **言語** で選びます。既定の **本体と同じ** では、本体のアプリと同じ方法で選びます:

1. スウェーデンとノルウェー、そして本体にその国の言語のメニューがない国では、本体の国や地域の言語: 本体がスウェーデン、ノルウェー、デンマーク、フィンランド、ギリシャ、ハンガリー、スロバキア、チェコに設定されていれば、本体の言語にかかわらず、スウェーデン語、ノルウェー語、デンマーク語、フィンランド語、ギリシャ語、ハンガリー語、スロバキア語、チェコ語。本体にはウクライナがないので、ウクライナ語は設定の言語で選びます。
2. 本体の言語とその国 (ブラジルのポルトガル語なら `pt-br` など)、次に言語だけ (`pt`)。
3. どれの翻訳もなければ英語。

別の言語を選ぶと、その言語で Silverdash360 が再起動します。選んだ言語はほかの設定と一緒に保存されます。もうない翻訳を選んでいた場合は、本体の言語に戻ります。

動画プレーヤーのバーなど、Silverlight プラットフォームに付属するコントロールも同じ言語になり、ランタイムの `Microsoft.Xbox.Strings.<culture>.resources` を使います。ランタイムには 18 の言語があります: デンマーク語、オランダ語、英語、フィンランド語、フランス語 (フランスとカナダ)、ドイツ語、イタリア語、日本語、韓国語、ノルウェー語、ポーランド語、ポルトガル語 (ブラジル)、ロシア語、スペイン語 (スペインとメキシコ)、スウェーデン語、中国語 (香港)。それ以外については [プラットフォームの文字列](#the-platforms-strings) を参照してください。

## 翻訳を作る { #making-a-translation }

文字列は [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings) にあります。`Strings.resx` が英語です。翻訳は、それを言語の名前でコピーしたものです:

1. `Strings.resx` を `Strings.<code>.resx` (`Strings.fi.resx` など) にコピーします。コードは言語のもので、小文字です: `fi`、`de`、`pt-br`。Silverdash360 は次のものを探します:

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    それ以外の言語は、`src/Silverdash360/Core/Languages.cs` の `Known` に追加する必要があります。

2. 各 `<value>` を翻訳し、`name` はそのままにします。各文字列の `<comment>` に、わかりにくい場合はどこに表示されるかが書いてあります。省いた文字列は英語で表示されるので、翻訳は少しずつ進められます。
3. `Language.Name` は言語の自称で、言語の一覧にそのまま表示されます: `suomi`、`Deutsch` (大文字はその言語が大文字で書く場合だけ)。

### 地域による違い { #regional-variants }

国によって違いがある言語では、1 つのファイルがその言語の全体で、国の名前を付けたもう 1 つのファイルには、その国で違う言い方をするものだけが入ります。国のファイルの各文字列が言語のものより、言語のものが英語より優先されます:

| ファイル | |
|---|---|
| `Strings.es.resx` | ラテンアメリカで書かれるスペイン語 |
| `Strings.es-es.resx` | スペインで違う言い方をするもの: `video` の代わりに `vídeo` |
| `Strings.pt.resx` | ブラジルで書かれるポルトガル語 |
| `Strings.pt-pt.resx` | ポルトガルで違う言い方をするもの: `tela` の代わりに `ecrã`、`arquivo` の代わりに `ficheiro` |

ある国に設定された本体はその国のファイルを選ぶので、スペインのスペイン語の本体では `es` の上に `es-es` が表示され、メキシコやアルゼンチンの本体では `es` が表示されます。各ファイルの `Language.Name` は、言語の一覧に表示されるとおりにその地域版を名乗ります: `español (España)`、`español (Latinoamérica)`。国のファイルには、違う文字列とその `Language.Name` だけを入れます。`tools/strings.py check` で、そのファイル独自の文字列がいくつあるかがわかります。

そのままにしておくもの:

- `{0}`、`{1}` など、入れられる値: 名前、サイズ、数。文の中で位置を動かしてもかまいません。
- ページ下部のボタンの説明 (`A select   B back`) では、ボタンの名前: `A`、`B`、`X`、`Y`、`LB`、`RB`、`LT`、`RT`、`START`、`BACK` と、矢印として描かれる `LEFT`、`RIGHT`、`UP`、`DOWN`。キーやリモコンのボタンを使った後は、その機器のボタンとして表示されます。各項目はボタンで始まり、項目の間は 3 つのスペースで区切ります: `A valitse   B takaisin`。ボタンの名前が出てくる文 (`Press A to ...`) でも、同じ理由で、名前は 1 回だけ、独立した単語として残します。
- `Controls.Keyboard.Letters` は検索キーボードのキーで、順に 1 行に 10 個ずつ並びます: その言語の文字、次に数字。フィンランド語やスウェーデン語なら `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789` などです。検索はアクセント記号を区別しないので、アクセントのない文字でもアクセント付きの名前が見つかります。それ以外の文字には、検索ページで Y を押すと本体自身のキーボードが開きます。
- `Format.Date` と `Format.DateTime` は日付の書き方で、.NET のカスタム形式です: フィンランド語では `dd.MM.yyyy` と `dd.MM.yyyy HH:mm`。各部分を表す文字 (`dd`、`MM`、`yyyy`、`HH`、`mm`) はそのままにして、順序と間にあるものを変えます。

数を表す文字列には、数がとる形ごとにキーがあります: 英語では `.One` と `.Other` (`{0} title`、`{0} titles`)。言語によってはほかの形もあります:

| 言語 | 形 |
|---|---|
| ほとんどの言語 (ドイツ語、フィンランド語、スウェーデン語、スペイン語、ヨーロッパのポルトガル語など) | `.One` (1)、`.Other` |
| フランス語、ブラジルのポルトガル語 | `.One` (0 と 1)、`.Other` |
| 日本語、韓国語、中国語、トルコ語 | `.Other` のみ |
| ポーランド語 | `.One` (1)、`.Few` (2 ～ 4、22 ～ 24...)、`.Many` (それ以外) |
| ロシア語、ウクライナ語 | `.One` (1、21、31...)、`.Few` (2 ～ 4、22 ～ 24...)、`.Many` (それ以外) |
| チェコ語、スロバキア語 | `.One` (1)、`.Few` (2 ～ 4)、`.Other` |

`Shelf.Titles.Few` など、その言語に必要な形を追加します。その言語にない形には `.Other` が使われます。

## 試す { #trying-it }

ビルドしなくても、`tools/strings.py` で Silverdash360 が読むファイルを作れます:

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

書き出された `Strings.fi.resources` を、本体の Silverdash360 のフォルダーの `default.xex` の隣に (たとえば FTP で) コピーし、Silverdash360 を再起動して、設定 > **言語** で言語を選びます。

ビルド (`.\tools\Build.ps1`) はすべての翻訳を自動的にパッケージに入れ、リリースにも入っているので、アップデートでも翻訳が届きます。

送る前に翻訳を確認します:

```
python tools/strings.py check
```

翻訳に英語にないキーがある場合や、英語と違う `{0}` を持つ文字列がある場合に知らせ、まだ英語のままの文字列の数を表示します。開発者向けに、コードが使うすべてのキーが `Strings.resx` にあり、そこにあるすべてのキーが使われていることも確認します。

翻訳はプル リクエストとして送るか ([コントリビュート](contributing.md) を参照)、Issue に添付してください。

## プラットフォームの文字列 { #the-platforms-strings }

プラットフォームのコントロールには独自の文字列があり、ランタイムの `Microsoft.Xbox.Strings.<culture>.resources` です。これはドナー アプリから来た Microsoft のものなのでリポジトリには入っていませんが、その翻訳は入れられます: `src/Silverdash360/Strings/Microsoft.Xbox` に `Microsoft.Xbox.Strings.<culture>.resx` として、言語と国 (`cs-cz` や `pt-pt` など) を付けて置きます。ビルドはそれをランタイムのものの隣にパッケージし、ランタイムにあるカルチャのものは、ランタイムのものより優先されます。

ランタイムの英語から始めるには、ランタイム プロファイルをビルドした状態で次を実行します:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

git が無視する `src/Silverdash360/Strings/Microsoft.Xbox/base` に `Microsoft.Xbox.Strings.en-us.resx` を書き出します。それを `base` からコピーし、カルチャに合わせて名前を変えて翻訳します。`Runes` で終わるキー (プラットフォーム自身のキーボード コントロールが提供する文字) は文字のままにし、その言語の文字を追加します (`abcdefghijklmnopqrstuvwxyzåäö`)。

コントロールは、表示中の言語と本体の国のカルチャ (ブラジルの本体なら `pt-br`) を先に、次にその言語の通常のカルチャ (`fi-fi`)、次に `en-us` を選びます。

プラットフォームのデバッグ用文字列 (コントロールが投げる例外のメッセージ) は英語のままです。ランタイムはそれを `Microsoft.Xbox.DebugStrings.resources` だけから読み、アプリが別の言語を選ぶことを許しません。表示されるのはログの中だけです。`tools/strings.py sdk` は、読めるようにそれも `Microsoft.Xbox.DebugStrings.resx` として `base` に書き出します。

## すべてが翻訳されているかのテスト { #testing-that-everything-is-translated }

`tools/strings.py pseudo` はテスト用の言語 `qps` を書き出します: すべての文字列が英語で、かっこで囲まれ、アクセント記号が付いています。ページ上でかっこやアクセントなしに表示されるテキストは、文字列に移されていません。Debug ビルドの後に:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

プラットフォームのコントロールの分も含めてパッケージに書き込むので、`.\tools\Run.ps1 -Install` と `tools\deploy.py` で一緒に運ばれます。設定 > **言語** で **Pseudo [qps]** を選びます。デバッグ サーバーの `lang.state` で表示中の言語とその文字列の数がわかり、`lang.pick <code>` で次の起動時の言語を選びます。

## 翻訳のレビュー { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` は、棚にテスト ライブラリを並べた状態で xenia で翻訳の画面を撮り、収まらないテキスト (使える幅より広く、端で切れてしまうもの) がないかそれぞれ確認します。Debug ビルドの後に:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

そのフォルダー (`%TEMP%\silverdash-screenshots\review`) の `index.html` に、英語を先にして画面を並べ、収まらない各テキストを、その画面の下に文字列のキー (`Settings.FileBrowser.Detail` など) と一緒に、そしてすべてを上部に一覧表示します。そのような文字列は短くしてください。デバッグ サーバーの `ui.clipped` は、画面に表示中のものに同じ確認を行います。本体でも使えるので、システム設定など xenia で表示できない画面に使えます。

## 中国語、日本語、韓国語 { #chinese-japanese-and-korean }

本体の Silverlight ランタイムには、日本語と韓国語 (Xbox JK) と繁体字中国語 (Xbox TC) のフォントがありますが、簡体字中国語のものはありません。Silverdash360 は簡体字中国語を Noto Sans SC (SIL Open Font License) で表示します。文字列が使う文字だけに絞ったもので、`src/Silverdash360/Assets/Fonts` にあります。簡体字中国語の文字列を変更したら、Noto Sans SC ([Google Fonts](https://github.com/google/fonts) の `ofl/notosanssc`) から作り直します:

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check` は、フォントにない文字を含む文字列があると知らせます。

## ドキュメントの翻訳 { #translating-the-docs }

これらのページもほかの言語にできます: ページの翻訳はその隣に言語の名前を付けて置きます。`docs/install.es.md` は `docs/install.md` のスペイン語版で、`/es/install/` に公開されます。ホーム、インストール、アップデートは、アプリと同じすべての言語にあり、スペイン語とポルトガル語はそれぞれ 1 つです (ここでは中国語は `zh_TW` と `zh_CN` です: サイトのテーマは言語の名前に文字と `_` しか使えません)。翻訳したページのリンクは英語のページと同じにしておきます (`install.md`、`images/home.webp`): 同じ言語のページがあればそこへ、なければ英語のページへつながります。画面にあるものは、アプリの翻訳と同じ名前で呼びます。サイトにまだない言語は、ナビゲーションの名前と一緒に `mkdocs.yml` の `i18n` プラグインの `languages` に追加し、テーマにすべての訳がない言語の場合はテーマの言葉 (Search docs、Previous、Next...) を `tools/docs_theme_words.json` に追加します。

翻訳したページのスクリーンショットはその言語のものです: `images/home.webp` の代わりに `images/home.es.webp`。`tools/Screenshots.ps1` は、Debug ビルドの後、棚にテスト ライブラリを並べた状態で、xenia でそれを撮ります:

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
