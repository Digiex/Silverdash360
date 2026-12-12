# 開発 { #development }

Silverdash360 は Xbox 360 の Silverlight プラットフォーム用の C# と XAML で、[Silverlight360](https://github.com/Digiex/Silverlight360) SDK でビルドします。

## ビルド { #building }

Silverlight360 に必要なもの (その [入門ガイド](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) を参照) が必要で、ランタイム プロファイルも含みます ([ランタイム](#the-runtime) を参照)。最初に、クローンした後に一度だけ、PowerShell で次を実行します:

```powershell
.\tools\Configure.ps1
```

Silverlight360 を探します: `-Sdk <folder>`、`SILVERLIGHT360` 環境変数、前回の構成、またはこのリポジトリの隣にある `Silverlight360` のクローン。どれもなければ、そこにクローンすることを提案します (`-CloneSdk` で確認なし)。次に Silverlight360 自身の `tools\Configure.ps1` を実行し、MSBuild、Silverlight 3 SDK、ランタイム プロファイルを確認し、XboxNGen を取得し、xenia-edge を探します (またはダウンロードを提案します)。`-MsBuild`、`-Xenia`、`-DonorApp`、`-Tag`、`-DownloadXenia`、`-SkipXboxNGen`、`-NonInteractive` はそちらに渡されます。次に、パッケージが HTTPS に使う [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) のリリースをダウンロードし、SHA-256 と照合して `lib\Silverlight360.Https` に展開します (git はこれを無視します)。最後に、このリポジトリのほかのツールに必要なものを確認します。ビルドにはどれも不要なので、すべて省略可能です: `tools\deploy.py`、`tools\screenshot.py`、テスト用の Python 3.7 以降、`tools\Release.ps1` 用の GitHub CLI、ドキュメント用の MkDocs。見つかったものは `config.json` に書かれるので (git はこれを無視します)、ほかのツールに `-Sdk` は不要です。`.\tools\Configure.ps1 -Show` で内容を表示します。足りないと表示されたものをインストールした後や、XboxNGen を更新するときは、もう一度実行してください。

次に:

```powershell
.\tools\Build.ps1 -Debug
```

ビルドは 2 種類のどちらかです:

- `-Debug` はデバッグ サーバーがオンの状態で起動し (下記を参照)、`src\Silverdash360\bin\Debug\xbox\` に出力されます。`tools\deploy.py`、`tools\Run.ps1`、テストはこれを使います。
- `-Release` は、設定 > **デバッグ サーバー** でオンにするまでデバッグ サーバーがオフの状態で起動し、`src\Silverdash360\bin\Release\xbox\` に出力されます。ほかの人向けのビルドはこれです。`tools\Run.ps1 -Release` で実行します。

どちらも [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) で `Silverdash360.dll` をネイティブ イメージ `Silverdash360.ni.dll` にコンパイルします (SDK の `Build-XboxApp.ps1` が既定で行うのと同じです。その [ネイティブ イメージ](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) のページを参照)。これでダッシュボードのコードは、ランタイムの IL インタープリターを通さずコンパイル済みで動きます: 本体では、ベンチマークが数十倍から数百倍速くなります。これには `tools\Configure.ps1` が設定した [xenia-edge](https://github.com/has207/xenia-edge) (コミット 1198c6b 以降) を 1 分ほど実行するので、別の xenia-edge の実行中はできません。`-NoNGen` ではイメージなしで、より速くビルドします。そのパッケージはインタープリターで動きます。イメージは署名されていませんが、Silverdash360 が動く本体ではそれが許されます。

イメージは、もとになったまさにその `Silverdash360.dll` に結び付いています: 新しい `Silverdash360.dll` の隣に古いイメージが残っていると、ランタイムは起動時に止まります。ビルドには必ず一致するイメージがあるか、何もありません。`tools\deploy.py`、`tools\Run.ps1 -Install`、アプリ内のアップデートは、入れるものにイメージがないとき、インストール済みのイメージの名前を変えるか削除します。XboxNGen のライセンスに従い、イメージが読み込まれている間は設定に **XboxNGen** が表示されます。

`-AppOnly` は、Silverdash360 自身のファイルだけを、ランタイムなしでネイティブ イメージ付きで `bin\<Debug|Release>\app\` に書き出します。イメージはまずパッケージ全体の中で作られ、それは `bin\<Debug|Release>\xbox\` に残ります。イメージは、SDK のプロファイルと同じドナー アプリ (ベース パッケージと同じ Plex のもの) から作ったランタイムにだけ合います。`-NoNGen` ではイメージを入れません。`-Sdk` は、`SILVERLIGHT360` 環境変数と同じく、`Configure.ps1` が見つけたものとは別の SDK を選びます。

パッケージは SDK のランタイム プロファイルのもとになったタイトル (既定では Plex) として実行されるので、そのアプリと同じように起動します。デバッグ サーバーはパスワードなしでポート 4601 で待ち受けるので、Release ビルドではオフにしています: オンにすると、ネットワーク上の誰でもダッシュボードを操作できます。

## ランタイム { #the-runtime }

Silverdash360 は、本体のアプリに付属していた Silverlight プラットフォーム上で動きます: ランタイム (`default.xex`、`xcoreclr.dll`、`agcore.dll` など) とそのフレームワークのアセンブリです。これらは Microsoft とドナー アプリのものなので、GitHub のリリースには Silverdash360 自身のファイルしかなく、ユーザーはランタイムを [Digiex のスレッド](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) のベース パッケージで入手します ([インストール](install.md) を参照)。Silverdash360 をビルドしたり、ベース パッケージを作ったりするには、展開した Xbox 360 用 Plex アプリのバージョン 0.0.0.7 から、ランタイムを自分で作ります。どこで入手してどう展開するかは [Silverlight360 の入門ガイド](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) にあります。Silverlight360 のフォルダーで、PowerShell で次を実行します:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

ランタイムはこれが作る `runtime\plex-2015\package` フォルダーで、Silverdash360 のどのバージョンにも一度作れば足ります。ビルドはそれと Silverdash360 のファイルを組み合わせます。リリースの zip のファイルをそのフォルダーのコピーの上に重ねても同じです。パッケージの `default.xex` はプラットフォームのもので、ドナー アプリのタイトルを外すよう変更してあるので、Homebrew を実行できる本体でだけ起動します。

## リリース { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` は Silverdash360 自身のファイル (`Build.ps1 -Release -AppOnly`、SDK の `XboxAppOnly` が挙げるもの) の Release ビルドを作り、`INSTALL.txt` と一緒に zip にし、前回のリリース以降のコミットをノートにして、GitHub Releases に zip を公開します。zip には `default.xex`、ランタイム、フレームワークのアセンブリも、それらのイメージも入っていません: これらは Microsoft とドナー アプリのものなので、どれかがあるとスクリプトは止まります。インストールする人は、それをベース パッケージか自分のランタイム プロファイルの上に重ねます。

zip には必ず、`Silverdash360.dll` のネイティブ イメージ (ビルドが Release パッケージ全体の中で作るもの) と、`NativeImage.txt` (イメージの作成対象のランタイム: ランタイムの各ネイティブ イメージと `xcoreclr.dll` とそのサイズ) も入っています。ベース パッケージのランタイムはそれ (Plex のもの) です。アプリ内のアップデートは、ダッシュボードのフォルダーのファイルが記録と一致するときだけイメージを入れます。そうでなければイメージを入れず、ダッシュボードはインタープリターで動きます。`INSTALL.txt` には、別のランタイムの上では手作業でそれを入れないように書いてあります。

各リリースは前回より高いバージョンで、`v<version>` のタグが付きます。それは、前回のリリースより高ければ `Silverdash360.csproj` の `Silverdash360Version` なので、マイナー バージョンやメジャー バージョンは手で設定できます。そうでなければ、スクリプトが前回のリリースのパッチ番号 (または `-Bump Minor` か `-Bump Major` で指定した部分) を上げます。新しいバージョンはプロジェクト ファイルにコミットされ、そのコミットがプッシュされるので、リリースはそこからビルドされ、タグが付けられます。それより前のものはすべてコミットとプッシュが済んでいる必要があります。リリースのタイトルには、設定に表示されるビルド番号が入ります。スクリプトにはサインインした GitHub CLI (`gh`) が必要です。`-DryRun` は、コミット、プッシュ、公開をせずに、バージョンを表示し、zip をビルドし、ノートを表示します。`-Highlight 'Huge performance improvements'` は、ノートの先頭、コミットの上に行を入れます。アップデート画面にはノートの最初の行が表示されます。`-NotesFile <file>` は、コミットの代わりに、ダッシュボードのユーザー向けに書いた Markdown のノートのファイルを使います。アップデート画面はその最初の 12 行をプレーン テキストで表示するので、最も大事なことを 1 行ずつ先頭に書いてください。

`.\tools\Release.ps1 -Console` は、[Digiex のスレッド](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) で配布するベース パッケージを作り、何もリリースしません: ランタイムを含む Release パッケージ全体を、本体にコピーするための `Silverdash360` フォルダー (`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`) に入れたものです。ドナー アプリと Microsoft のファイルが入っているので、GitHub ではなく Digiex に投稿します。フォルダーの隣には `install_updates.cmd` と `install_updates.command` (`tools\package`) があり、GitHub の最新リリースをダウンロードして、ダッシュボード自身のアップデートと同じようにそのファイルをフォルダーに入れます: GitHub の SHA-256 と照合し、`INSTALL.txt` は入れず、`NativeImage.txt` に書かれたものと違うランタイムの上ではネイティブ イメージを入れません。

## ドキュメント { #the-documentation }

このサイトは `docs` フォルダーで、[MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) でビルドします。それを変更する `master` へのプッシュで、GitHub Pages に公開されます (`.github/workflows/docs.yml`)。プレビューするには:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## デバッグ サーバーとテスト { #debug-server-and-tests }

デバッグ サーバーがオンの間 (Debug ビルドでは起動時から、Release ビルドでは設定 > **デバッグ サーバー** でオンにしてから)、TCP ポート 4601 で 1 行ずつコマンドを受け付け、JSON の 1 行で応答します: ライブラリの内容、本体の関数の直接呼び出し、メモリー、ログ、画面の内容、ボタンの入力、フレーム レート、ダッシュボード自身の処理のベンチマーク。設定にそのアドレスが表示されます。この設定は保存されるので、オンになっているビルドの上に配置したビルドはオンの状態で起動します。パスワードはないので、オンの間はネットワーク上の誰でもダッシュボードを操作できます。

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

1 つ目は本体に対して API、機能、パフォーマンスのテストを実行し、以前の実行とパフォーマンスを比べられます。2 つ目はコマンドを入力するためのシェルです。コマンド、プロトコル、テストの追加については [tests/README.md](../tests/README.md) を参照してください。

新しいビルドを本体に入れて起動するには、ダッシュボード自身の FTP サーバーとデバッグ サーバーを使って:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

ダッシュボードがどこから実行されているかを調べ (なければ `/Hdd1/Apps/Silverdash360`)、変わったファイルだけをアップロードし、実行中のファイルを上書きしないようステージング フォルダーを通して新しいビルドを起動し、起動したことを確認して、`--` の後に指定したテストを実行します。[ビルドの配置](../tests/README.md#deploying-a-build) を参照してください。

## xenia-edge での実行 { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` は xenia に専用のコンテンツ フォルダーを与えるので、xenia のものに触れずに、決まったパッケージの組み合わせでダッシュボードを試せます ([xenia でのテスト](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md) を参照)。ダッシュボードには下の XAM 関数が必要ですが、xenia-edge にはまだありません。これらは `pr-dashboard-content` ブランチにあり、xenia-edge に提案する予定です。

| 関数 | ダッシュボードでの用途 |
|---|---|
| `XamContentAggregateCreateEnumerator` | 本体のダッシュボードと同じく、すべてのタイトルのすべてのパッケージ |
| `XamContentGetMetaDataInternal` | パッケージのヘッダーの名前、説明、アート |
| `XamContentLaunchImageInternalEx` | パッケージの起動 |

xenia のハード ドライブには `Content` フォルダーしかないので、`bin\Debug\xbox` から実行したビルドはライブラリ、アート、ログを保存できません。保存させるには、コンテンツ フォルダーの下にインストールします: `-Install` はビルドを `<ContentRoot>\Silverdash360` にコピーしてそこから実行します。ダッシュボードは自分の場所を `/Hdd1/Content/Silverdash360` と認識し、その隣の `Data` にデータを保存します。`-Fresh` は、新しいインストールのように、先にその `Data` を削除します。

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### ドキュメント用のスクリーンショット { #screenshots-for-the-docs }

`tools/docs_screenshots.py` は実行中のダッシュボードからドキュメントのスクリーンショットを撮ります。`tools/Screenshots.ps1` は xenia でそれを行い、1 言語ずつ、その言語とその言語を話す国に設定した本体として、テスト ライブラリのタイトルで撮ります:

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

英語のものは `docs/images/<name>.webp`、ほかは `<name>.<language>.webp` で、その言語のドキュメントのページに表示されます ([ドキュメントの翻訳](translating.md#translating-the-docs))。

### テスト ライブラリ { #the-test-library }

xenia のようにインストールされているものが少ない環境でも、任意の大きさのライブラリで UI を試せるよう、Debug ビルドにはテスト ライブラリがあります: 実在のタイトルの架空のパッケージで、本体自身のものと一緒に表示されます。棚、フィルター、検索、ストレージ、タイトルのページはそれを本物のパッケージとして扱い、そのボックスアートと詳細は、ほかのタイトルと同じくタイトル ID で x360db と xdb から取得します。どれもドライブには存在しないので、起動してもテスト ライブラリのものだと表示されるだけで、ライブラリのキャッシュにも保存されません。

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary` (または本体でも使えるデバッグ サーバーの `library.test`) は、種類ごとのタイトル数を受け取ります: Xbox 360 ゲーム、アーケード、インディーズと XNA、初代 Xbox のゲーム、アプリで、ここではそれぞれ 50 まで、または約 7,000 のすべてなら `all`、なしなら `off` です。`library.test` はすぐにライブラリを読み込み直します。xenia では種類ごとに 300 程度にとどめてください: それより多いと、ライブラリを読み込む間に xenia が "Overflowed stackpoints" で止まります。本体ではそうならず、本体自身のものと一緒に種類ごとに 1,000、約 3,800 タイトルを表示します。最初の 12 本のゲームには、タイトルのページのコンテンツ用に、それぞれ追加コンテンツ、タイトル アップデート、セーブ データが 1 つずつあります。これらは専用のストレージ デバイスにあり、棚のオプションでは **テスト ライブラリ** です。

タイトルは `tests/library/TestLibrary.tsv` で、`tools/test_library.py` が作ります: Xbox 360 のゲームは x360db の `games.json` から、初代 Xbox のゲームは xdb から、アプリは展開したアプリのダンプ (`--apps <folder>`、各アプリのフォルダーとその `default.xex` を xextool で読みます) からです。タイトルを最新にするには、もう一度実行します。

起動時にプロフィールでサインインさせるには、`-ExtraArgs` で `--logged_profile_slot_0_xuid=<offline XUID>` を渡します。xenia は渡されたフラグを構成に保存するので、誰もサインインしていない状態で起動し直すには、そこのその行を消します。ダッシュボードの実行中のサインインとサインアウトは、xenia の Profile メニューで行います。

ダッシュボードは動作を xenia のログに `(DbgPrint) [Silverdash] ...` として書き出します。FTP サーバーを使うには、`--systemlink_transport=off` を付けて実行します (例: `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`): そうしないと xenia のシステム リンクのエミュレーションがダッシュボードのソケットを運んでしまい、PC 側で何も待ち受けません。xenia ではポート 21 が 10021 に移り、ハード ドライブには `Content` フォルダーしかありません。

## しくみ { #how-it-works }

すべて C# です。本体自身の関数は、序数による `DllImport` で呼び出し、構造体は固定したビッグ エンディアンのバッファーで渡します: Silverlight360 の共通ライブラリ Silverlight360.Common ([そのドキュメント](https://digiex.github.io/Silverlight360/common-library/)) の `NativeBuffer` と `BigEndian` です。SDK のビルドがこれを参照し、独自のネイティブ イメージと一緒に `Silverdash360.dll` の隣にパッケージします。

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

ライブラリは、本体のダッシュボードと同じ方法で読み込みます:

1. **コンテンツ**: すべてのタイトルに対して、共通のコンテンツとサインインしているプロフィールのコンテンツについて `XamContentAggregateCreateEnumerator` を使い、0x200 バイトの `XCONTENT_DATA_INTERNAL` レコードを返します: 最初の起動時や完全な更新ではすべての種類、それ以外ではゲームとアプリを起動する種類 (下記を参照) のものです。
2. **メタデータ**: パッケージごとの `XamContentGetMetaDataInternal` で、名前、説明、発売元、バージョン、サイズ、サムネイルを取得します。
3. **プロフィール**: `XamUserGetSigninInfo`、ゲーマー カード用の `XamUserReadProfileSettings`、`XamUserCreateTitlesPlayedEnumerator` と `XamUserCreateAchievementEnumerator`、ゲームのタイルとゲーマー アイコン用の `XamReadTile`。
4. **起動**: パッケージのレコードで `XamContentLaunchImageInternalEx` を使います。その前に、ダウンロードが途中でないか、壊れていないかを確認します。Apps フォルダーや Games フォルダーの実行ファイルは、`XamLoaderLaunchTitleEx` とフラグ 0 で、そのフォルダーを D: ドライブにして起動します。
5. **FTP**: 本体の Winsock (`Socket`: `Services/NetSockets.cs`) を専用のスレッドで使い、ドライブのデバイス パスに対してカーネルのファイル呼び出しを使います。

`LibraryCache` は、レコードとヘッダーのメタデータを、ダッシュボードがインストールされているフォルダーの `Data` フォルダーに保存します: 本体のパッケージと Apps と Games の実行ファイル (誰がサインインしていても同じもの) は `library.bin` に、各プロフィールのパッケージ (そのセーブ データとテーマ) は `Profiles\<offline XUID>.bin` に保存します。パッケージは、レコードの XUID が何であれ、プロフィールの列挙で見つかればそのプロフィールのものです。起動時にはまず保存したライブラリを、本体のパッケージとサインインしているプロフィールのものを合わせて表示します。その後、ゲームとアプリを起動する種類だけを、ディスクのインストールとテーマと一緒に、もう一度列挙します: 本体では、列挙する種類ごとに、パッケージがいくつであっても 2 秒以上かかり、さらにパッケージ 1 つにつき約 16 ミリ秒かかります。そしてこれらは数千のうちの数百です。9 つの種類は、本体の列挙が重なり合うので、それぞれ 1 スレッドで同時に列挙します: 順番に行うと 25 秒、同時なら 13 秒です (デバッグ サーバーの `library.types` で両方を計れます)。追加コンテンツ、セーブ データ、アバター アイテム、ビデオなどは保存したままです。タイトルのページはそのタイトルのパッケージをもう一度列挙し (Air Band のようにアプリを含む追加コンテンツは、その中で見つかったものを保持します)、設定の **ライブラリを更新** はすべてを列挙します。ヘッダーを読むのは、ファイルが知らないパッケージだけです。誰もサインインしていないときは、本体のものだけを表示します。ガイドからプロフィールがサインインやサインアウトをすると、プロフィールの部分だけが変わります: 新しいプロフィールのファイルと列挙を読み、そのプロフィールと前のプロフィールに関わるタイトルを作り直し (プレイの統計とセーブ データだけが変わる場合はコピーし)、本体のパッケージはそのままです。更新中のサインインでは、プロフィールが表示されるまで更新を一時停止します。デバッグ サーバーの `library.profile` で、その処理を段階ごとに計り、全体を作り直した場合と照合します。ライブラリ、アート、マーケットプレースの読み込みは、ユーザーが操作している間は一時停止し (`UiIdle`)、保存は古いファイルを置き換える前に新しいファイルに書くので、途中でゲームを起動しても失われません。

**テーマ**: 使用中のテーマは、プロフィールごとに `Data\CurrentTheme\<offline XUID>` に保存されます: その壁紙と、1 枚目から算出した色、テーマの名前を書いた `theme.txt` (`package:<title>/<file>` または `builtin:<n>`) です。起動時にはプロフィールのテーマの選択だけを読み、それが保存したテーマを指していれば、パッケージをマウントしたり壁紙から色を取り直したりせずに、壁紙と色をそこから取得します。テーマのファイルは変わらないので、比べるのは名前だけです。内蔵テーマの一覧は、テーマの選択画面が必要とするときだけ DashPack (本体では `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) から読みます。Xbox ダッシュボードで作ったピクチャー テーマは、壁紙を JPEG ではなく生のピクセルで保存します: ` RGB`、ビッグ エンディアンのワードで幅と高さ、その後に 1 行ずつ赤、緑、青のバイトです。`WallpaperImage` がバックグラウンドでそれを `WriteableBitmap` のピクセルに変換します。選んだテーマもプロフィールごと、そして誰もサインインしていないときの分が、`Data\ThemeChoice\<offline XUID or Nobody>.txt` にあります。選んでいなければ Xbox ダッシュボードのテーマに従い、誰もサインインしていないときは Silverdash 自身の外観になります。エディターで作ったテーマは、プロフィールごとに `Data\CustomTheme` に、全員用に保存したものは `Data\SavedThemes` に保存されます。

**メディア**: プラットフォームのプレーヤーは URI からしか再生しないので、ダッシュボードはドライブ上のファイルを本体自身の上の HTTP (ポート 4602、すべての URL に起動ごとに作るキー付き) でプレーヤーに渡します。プレーヤーは別のマシンからは再生しないので、メディア サーバーのファイルも同じサーバーを通します。メディア サーバーは SSDP の検索で見つけ、その ContentDirectory で閲覧します。`tests/dlna_server.py` は試すための小さなサーバーです。

**アート** (`Services/MarketplaceArt.cs`): ボックスアート、背景、バナー、タイルは、まず [x360db](https://github.com/xenia-manager/x360db) の GitHub Pages 上にあるそれ自身のコピー (`titles/<title ID>/artwork/`。初代 Xbox のゲームは、マーケットプレースにあるとおり、その Xbox Originals のリリースの下) から取得し、`Data\Art\<title ID>\x360db-<file>` として保存します。マーケットプレースからのものがすでに保存されているものは除きます (保存済みのものはそのまま残ります)。x360db にない初代 Xbox のゲームのボックスアートは [xdb](https://github.com/xemu-project/xdb) から、そのカバーの 256 x 365 のサムネイル (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`。つまり 4D530002 は `MS/002`) をゲーム自身の ID で取得し、`xdb-boxartlg.jpg` として保存します。それらがない場合と、スクリーンショットは、Xbox マーケットプレース (`download.xbox.com` とカタログ、HTTP 経由) から取得します。タイトルの詳細 (名前、説明、ジャンル、開発元、発売元、発売日) も x360db の `info.json` から取得して `x360db-info.json` として保存し、x360db にないタイトルの場合だけカタログから取得します。GitHub は HTTPS でしか配信しません。プラットフォームの `HttpWebRequest` は HTTPS を扱えますが、本体の古い認証局でしか使えず (現在 `api.github.com` と GitHub Pages には届きますが、`github.com` や `example.com` には届きません)、UI スレッドでしか動かないので、[Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) を通します: TLS 1.2 と 1.3 に対応した Mbed TLS 上の libcurl で、`default.xex` の隣に `https360.dll` と `cacert.pem` (Mozilla のルート証明書) として置き、プロジェクトが参照する `Silverlight360.Https.dll` の `HttpsClient` を通して呼び出します。アプリはライブラリの 96 MB ではなく 16 MB のヒープでこれを起動します (`App.xaml.cs`)。`tools\Configure.ps1` はこれらを GitHub のリリースからダウンロードし、SHA-256 と照合して `lib/Silverlight360.Https` に置きます (git はこれを無視します)。新しいリリースにするには、そこの `$httpsVersion` と `$httpsSha256` を変更します。読み込まれるのは 0x8D000000 で、本体の Silverlight アプリのプロセスで空いているベースです。ソースにないファイルには `.missing` マーカーが残り、7 日後にもう一度問い合わせます。届かないソースは、もう一方を待たせずに 2 分間そのままにします。デバッグ サーバーの `net.https <url>` は Silverlight360.Https を通してリクエストします。`net.dropin` は、ダッシュボードが再起動するまで `https://` 用に Silverlight360.Https のドロップイン (`HttpsRequestCreator`) を登録するので、`net.fetch` (`HttpWebRequest`) と `net.webclient` (`WebClient` の GET、本文付きなら POST) がそれを通ります。ダッシュボード自体はこれを登録しません。

**システム設定** (`Services/ConsoleSettings.cs`): Xbox ダッシュボード (dash 2.0.17559) の本体の設定を、それと同じ方法で読み書きします: `ExGetXConfigSetting`/`ExSetXConfigSetting` による XConfig の設定 (ユーザー カテゴリ 3、Xbox カテゴリ 7)、ビデオ ドライバーのオプション (`VdSetOption`)、`XAudioSetSpeakerConfig`、`XamSetCountry`、`NtSetSystemTime`、`XamSetConsoleFriendlyName`、そしてリモコン用のシステム コントローラーです。ネットワークの設定 (`Services/NetworkSettings.cs`、`Native/XNet.cs`) は、xam のネットワーク構成 (`XnpLoadConfigParams`/`XnpSaveConfigParams`、次に `XnpConfig`。xam はこれを XConfig のカテゴリ 5 に暗号化して保存します) と、ワイヤレス アダプターのオプション (`XNetGetOpt`/`XNetSetOpt`) を通します。ネットワーク情報は、Xbox ダッシュボードと同じく本体のソケットで測ります: `x1ds.xboxlive.com:3074` への UDP エコー、`networktest.xboxlive.com` へのアップロード、`speedtest.xboxlive.com` からの HTTP ダウンロードです。システム情報 (`Services/SystemInfo.cs`) は、`XeKeysGetKey`/`XeKeysGetConsoleID` でシリアル番号と本体 ID を、カーネルのエクスポートからそのバージョンを読み、サポート コードは Xbox ダッシュボードと同じ方法で組み立てます。ただし E と P は除きます: `XamPackageManagerGetAuthoritativeManifestVersion` はアプリが呼び出すと本体を落とすので、その 2 つは省いています。HDMI や DVI のディスプレイでは、解像度の一覧に `VdEnumerateVideoModes` が返すモードを加えますが、それはマネージ コードにコールバックするので本体のランタイムが拒否します (xenia のディスプレイはそこまで行きません)。代わりに HDTV の一覧を表示します。解像度は、ディスプレイの次の起動用に `VdSetDisplayModeOverride` で記録します。一覧 (83 のタイム ゾーン、42 の国や地域、言語の一覧) は `ConsoleSettingsTables.cs` にあります。Xbox ダッシュボードはビデオの設定を反映するために自身のディスプレイをリセットしますが、Silverdash360 は代わりに再起動し、解像度の場合は、新しい解像度での起動が 10 秒以内に確認されなければ戻せるよう、古い解像度を `Data\display-trial.txt` に保存します。設定のページから再起動した場合は、設定セクションとシステム設定を通ってそのページに戻るので (`Data\settings-return.txt`)、B で同じ道を戻れます。システム コントローラーの設定コマンド (リモコンの 0x95) は応答バッファーなしで送ります: `HalSendSMCMessage` はカーネルを保持したまま応答を待ちますが、それらは応答を返しません。デバッグ サーバーの `xconfig.get <category> <setting> <size>` と `xconfig.av` でそれらを読めます。

**アップデート**: 最新のリリースは、バックグラウンドのスレッドで、Silverlight360.Https (**アート** を参照) を通して HTTPS で GitHub の API から取得し、zip はリリースのダウンロードから、GitHub のファイル ストレージへのリダイレクトに従って取得します。0.1.4 以前はプラットフォームの `HttpWebRequest` で取得しており、それは本体自身の認証局で GitHub の API に届きます。GitHub の証明書が本体の知らない認証局に移っても、Silverlight360.Https があればアップデートは動き続けます。zip はリリースのサイズと SHA-256 と照合され、そのファイルはダッシュボードのファイルの隣に `.new` として書かれ、実行中の各ファイルは `.old` に名前を変え (使用中のファイルでもシステムはそれを許します)、新しいファイルがその場所に入ります。失敗すると古いファイルが戻されます。リリースのネイティブ イメージは、その `NativeImage.txt` が記録するランタイムの上でだけ入ります。入らない場合、アップデートはインストール済みの `Silverdash360.ni.dll` も `.old` に名前を変え、ダッシュボードはインタープリターで動きます。ダッシュボードは再起動し、次の起動で `.old` ファイルを削除します。Debug ビルドは自分からは探しません。デバッグ サーバーの `update.check`、`update.verify`、`update.install` でテストします。

## 拡張する { #extending-it }

- **新しいハブのセクション**: `IDashboardModule` を実装し (または `DashboardModule` から派生し)、`ModuleRegistry` に追加するか、ハブが表示される前に `ModuleRegistry.Register` を呼び出します。セクションは、ビュー、ヘッダー、順序、ボタンの説明を提供し、`ForwardEdges` で方向パッドの左右の端をハブに渡します。
- **新しい基本設定**: `Since` を最新のものより 1 つ大きくして、`BasicSettings.All` に `BasicSetting` を追加します。設定にそれが表示され、それを含むアップデートの後にようこそ画面が一度開き、新しいものとして表示されます。
- **アプリとゲームの区別を増やす**: `Library.Classifiers` に `ITitleClassifier` を追加します。分類器は順に尋ねられ、最初の答えが採用されます。
- **別のコンテンツ ソース**: `IContentSource` を実装し (たとえばネットワーク共有からパッケージを一覧にするため)、`Library` に渡します。
- **タイトルの新しい表示方法**: `TileGrid` はどんな `ITileTemplate` でも受け取ります。`RowTemplate` は `RowData` の記述から行を作り、`CoverTileTemplate` はカバーを作ります。
