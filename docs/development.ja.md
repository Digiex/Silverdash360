# 開発 { #development }

Silverdash360 は .NET 10 と Avalonia 上の C# と XAML で、[Xbox360ADK](https://github.com/Digiex/Xbox360ADK) で Xbox 360 用にビルドします。

## ビルド { #building }

必要なものは、Windows、[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)、そして Xbox360ADK です。Xbox360ADK は、このリポジトリの隣の `Xbox360ADK` という名前のフォルダーに置くか、別の場所に置いて `ADK360` 環境変数でそのフォルダーを指定します。キットの [リリース](https://github.com/Digiex/Xbox360ADK/releases) の zip には、本体用のランタイムがビルド済みで入っています。リポジトリをクローンした場合は、ランタイムを [ソースからビルド](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md) する必要があります。事前コンパイルには [xenia-edge](https://github.com/has207/xenia-edge) も必要です。その場所は、キットのフォルダーで、PowerShell で一度だけキットに設定します:

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

次に、同じフォルダーで:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

パッケージは `src\Silverdash360\bin\Release\xbox\` にできます。Silverdash360 の実行に必要なものはすべて入っているので、フォルダーを本体にコピーして、その `default.xex` を起動します。

- `-Aot` は、コードを事前にネイティブ イメージ (`.ni.dll` ファイル) にコンパイルします。コンパイラーは本体自身のものなので、xenia で、または `-CompileOn Devkit` を付けて開発機で実行します。`aot-assemblies.txt` にはコンパイルするアセンブリ、`app.aotprofile` にはメソッドが並んでいます。キットの [事前コンパイル](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) のページを参照してください。
- 付けない場合、ビルドは速くなり xenia も不要ですが、本体は実行しながらコードをコンパイルします: Silverdash360 の起動は、約 5 秒に対して、この方法では 18 秒かかりました。
- デバッグ サーバーは、設定 > **デバッグ サーバー** でオンにするまでオフです。`default.xex` の隣に `debug-server` という名前のファイルを置くと、ファイルがある間は起動のたびにオンになります。テスト用です。パスワードはないので、ほかの人向けのビルドにはこのファイルを入れないでください。

PC 用のバージョンは別のプロジェクトです: [PC で使う](pc.md#building-it) を参照してください。[AVALONIA.md](../AVALONIA.md) には本体用のバージョンができるまでの経緯と測定結果のメモがあり、[PLUGINS.md](../PLUGINS.md) はプラグインとダッシュボードのスタイルの作り方を説明しています。

## リリース { #releasing }

1. 公開するビルドそのもので、本体でのテスト (`tests/run_tests.py`) が通ること。製品版の本体でも確認します。
2. `docs` とその画像が新しいバージョンの動作に合っていて、プロジェクト ファイルの `Silverdash360Version` が新しいバージョンになっていること。コミットします。
3. `AutoUpdate.zip` は `silverlight-autoupdate` ブランチのもの (その `AUTOUPDATE.md` を参照) です。Silverlight 用の最後のバージョンで、0.5.0 以前の本体をこのバージョンに移行します。どのリリースでも同じものです。
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` は、zip を `dist` にビルドして確認します: すべてコミット済みであること、バージョンが前回のリリースより高いこと、パッケージがこのコミットのものであること、ネイティブ イメージとライセンスがそろっていること、テストで使ったものが残っていないこと。`-Trial` は、見つかった問題を警告に変えます。自分の PC にとどめる zip 用です。`.\tools\Release-Windows.ps1` は、同じ確認をして PC 用の `Silverdash360-Windows-<version>.zip` (専用の .NET が付いた 64 ビット Windows 用で、`files.txt` にすべてのファイル名が書かれています) をビルドします。PC 用ビルドのアップデート機能は、この zip だけを受け付けます。
5. `dist\release-notes.md` を書きます。0.5.0 のアップデート画面は最初の 12 行をプレーン テキストで表示するので、アップデートがどう進むかを先頭に書きます。
6. どのリリースも通らなければならないアップデート テストを実行します: `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`。`dist` にある Xbox 360 用の zip と Windows 用の zip のそれぞれについて、前回のリリースが自分自身を新しいバージョンにアップデートし、新しいバージョンが自分自身をさらに後のバージョン (同じコミットを 999.0.0 としてビルドし直したもの) にアップデートすることを確かめます。どちらも、GitHub と同じように応答する PC 上のサーバーから、それぞれのアップデート機能を使って行います。Windows 用の zip は PC でウィンドウを出さずに試し、Xbox 360 用の zip は、ダッシュボードが動いていてデバッグ サーバーがオンになっている本体で、テスト専用のフォルダー (`-Folder`) を使って試します。通ったものは、各 zip の SHA-256 とともに `dist\Silverdash360-<version>-update-test.json` に記録されるので、zip をビルドし直したらテストもやり直す必要があります。詳しくは `tests/README.md` を参照してください。
7. コミットに `v<version>` のタグを付けてプッシュし、`.\tools\Publish-Release.ps1` で公開します: 4 つの zip とその `.sha256` ファイルを付けたプレリリースになります。両方の zip が今の状態のままアップデート テストに通っていなければ、何も公開しません (`-Check` は確認だけを行います)。名前順で `AutoUpdate.zip` が最初になることを確認してください: 0.5.0 は最初に見つけた zip を使います。
8. すべてのダッシュボードに案内される前に、GitHub 上の実際のファイルで試します: 本体で `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>` を実行します (0.5.2 では `update.url`。`AUTOUPDATE.md` を参照)。そのあと、最新のリリースにします: `gh release edit v<version> --prerelease=false --latest`。`Silverdash360-<version>-build.txt` は保管しておいてください: リリースのビルドに使ったコミットとランタイムが書かれています。

## ドキュメント { #the-documentation }

このサイトは `docs` フォルダーで、[MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) でビルドします。それを変更する `master` へのプッシュで、GitHub Pages に公開されます (`.github/workflows/docs.yml`)。プレビューするには:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## デバッグ サーバーとテスト { #debug-server-and-tests }

デバッグ サーバーがオンの間 (設定 > **デバッグ サーバー** でオンにしてから、または `default.xex` の隣に `debug-server` ファイルがあれば起動時から)、TCP ポート 4601 で 1 行ずつコマンドを受け付け、JSON の 1 行で応答します: ライブラリの内容、本体の関数の直接呼び出し、メモリー、ログ、画面の内容、ボタンの入力、フレーム レート、ダッシュボード自身の処理のベンチマーク。設定にそのアドレスが表示されます。この設定は保存されるので、オンになっているビルドの上に配置したビルドはオンの状態で起動します。パスワードはないので、オンの間はネットワーク上の誰でもダッシュボードを操作できます。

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

ビルドができたら、キットのフォルダーで次を実行します:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

ダッシュボードのログを書き込まれるそばから表示し、指定した秒数が過ぎると xenia を止めます。ダッシュボードは、古いバージョンの xenia-edge にはない本体の関数でパッケージを読み込むので、最新のものを使ってください。xenia では、システム設定は本体の設定を読み込めません。

xenia は起動するタイトルに専用のドライブを与えるので、ダッシュボードは自分がどこから実行されているかを判別できません。また、xenia のハード ドライブには `Content` フォルダーしかありません。設定、ライブラリ、アートを保存させるには、パッケージを xenia のコンテンツ フォルダーの `Content\Silverdash360` にコピーして、そこから実行します: ダッシュボードは自分の場所を `/Hdd1/Content/Silverdash360` と認識し、その隣の `Data` にデータを保存します。新しいインストールとして起動するには、`Data` を削除します。

### ドキュメント用のスクリーンショット { #screenshots-for-the-docs }

`tools/docs_screenshots.py` は、本体か xenia で、デバッグ サーバーをオンにして実行中のダッシュボードから、ドキュメントのスクリーンショットを 1 言語ずつ撮ります。`--test-library` は、そのために棚をテスト ライブラリのタイトルで埋めます:

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

英語のものは `docs/images/<name>.webp`、ほかは `<name>.<language>.webp` で、その言語のドキュメントのページに表示されます ([ドキュメントの翻訳](translating.md#translating-the-docs))。

### テスト ライブラリ { #the-test-library }

xenia のようにインストールされているものが少ない環境でも、任意の大きさのライブラリで UI を試せるよう、テスト ライブラリがあります: 実在のタイトルの架空のパッケージで、本体自身のものと一緒に表示されます。棚、フィルター、検索、ストレージ、タイトルのページはそれを本物のパッケージとして扱い、そのボックスアートと詳細は、ほかのタイトルと同じくタイトル ID で x360db と xdb から取得します。どれもドライブには存在しないので、起動してもテスト ライブラリのものだと表示されるだけで、ライブラリのキャッシュにも保存されません。

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

パッケージには入っていないので、`tests/library/TestLibrary.tsv` を `default.xex` の隣にコピーしておく必要があります。デバッグ サーバーの `library.test` は、種類ごとのタイトル数を受け取ります: Xbox 360 ゲーム、アーケード、インディーズと XNA、初代 Xbox のゲーム、アプリで、ここではそれぞれ 50 まで、または約 7,000 のすべてなら `all`、なしなら `off` です。`library.test` はすぐにライブラリを読み込み直します。xenia では種類ごとに 300 程度にとどめてください: それより多いと、ライブラリを読み込む間に xenia が "Overflowed stackpoints" で止まります。本体ではそうならず、本体自身のものと一緒に種類ごとに 1,000、約 3,800 タイトルを表示します。最初の 12 本のゲームには、タイトルのページのコンテンツ用に、それぞれ追加コンテンツ、タイトル アップデート、セーブ データが 1 つずつあります。これらは専用のストレージ デバイスにあり、棚のオプションでは **テスト ライブラリ** です。

タイトルは `tests/library/TestLibrary.tsv` で、`tools/test_library.py` が作ります: Xbox 360 のゲームは x360db の `games.json` から、初代 Xbox のゲームは xdb から、アプリは展開したアプリのダンプ (`--apps <folder>`、各アプリのフォルダーとその `default.xex` を xextool で読みます) からです。タイトルを最新にするには、もう一度実行します。

起動時にプロフィールでサインインさせるには、`--logged_profile_slot_0_xuid=<offline XUID>` を付けて xenia を起動します。xenia は渡されたフラグを構成に保存するので、誰もサインインしていない状態で起動し直すには、そこのその行を消します。ダッシュボードの実行中のサインインとサインアウトは、xenia の Profile メニューで行います。

デバッグ サーバーと FTP サーバーを使うには、そのオプションがあれば `--systemlink_transport=off` を付けて xenia を起動します: そうしないと xenia のシステム リンクのエミュレーションがダッシュボードのソケットを運んでしまい、PC 側で何も待ち受けません。xenia ではポート 21 が 10021 に移り、ハード ドライブには `Content` フォルダーしかありません。

## しくみ { #how-it-works }

すべて C# です。本体自身の関数は、序数による `DllImport` で呼び出し、構造体は固定したビッグ エンディアンのバッファーで渡します: `Common/` の `NativeBuffer` と `BigEndian` です。画面、コントローラー、ガイド、タイルのグリッド、スクリーン キーボード、メディア プレーヤーといった、どのアプリにも共通する本体の機能は、Xbox360ADK のものです。

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

ライブラリは、本体のダッシュボードと同じ方法で読み込みます:

1. **コンテンツ**: すべてのタイトルに対して、共通のコンテンツとサインインしているプロフィールのコンテンツについて `XamContentAggregateCreateEnumerator` を使い、0x200 バイトの `XCONTENT_DATA_INTERNAL` レコードを返します: 最初の起動時や完全な更新ではすべての種類、それ以外ではゲームとアプリを起動する種類 (下記を参照) のものです。
2. **メタデータ**: パッケージごとの `XamContentGetMetaDataInternal` で、名前、説明、発売元、バージョン、サイズ、サムネイルを取得します。
3. **プロフィール**: `XamUserGetSigninInfo`、ゲーマー カード用の `XamUserReadProfileSettings`、`XamUserCreateTitlesPlayedEnumerator` と `XamUserCreateAchievementEnumerator`、ゲームのタイルとゲーマー アイコン用の `XamReadTile`。
4. **起動**: パッケージのレコードで `XamContentLaunchImageInternalEx` を使います。その前に、ダウンロードが途中でないか、壊れていないかを確認します。Apps フォルダーや Games フォルダーの実行ファイルは、`XamLoaderLaunchTitleEx` とフラグ 0 で、そのフォルダーを D: ドライブにして起動します。
5. **FTP**: .NET のブロッキング `Socket` (`Services/NetSockets.cs`、本体の Winsock 上にある xsdk のソケット経由) を専用のスレッドで使い、ソケットを閉じれば止まるよう、待機は毎回最大 250 ミリ秒の `Poll` で行います。ファイルには、ドライブのデバイス パスに対するカーネルのファイル呼び出しを使います。

`LibraryCache` は、レコードとヘッダーのメタデータを、ダッシュボードがインストールされているフォルダーの `Data` フォルダーに保存します: 本体のパッケージと Apps と Games の実行ファイル (誰がサインインしていても同じもの) は `library.bin` に、各プロフィールのパッケージ (そのセーブ データとテーマ) は `Profiles\<offline XUID>.bin` に保存します。パッケージは、レコードの XUID が何であれ、プロフィールの列挙で見つかればそのプロフィールのものです。起動時にはまず保存したライブラリを、本体のパッケージとサインインしているプロフィールのものを合わせて表示します。その後、ゲームとアプリを起動する種類だけを、ディスクのインストールとテーマと一緒に、もう一度列挙します: 本体では、列挙する種類ごとに、パッケージがいくつであっても 2 秒以上かかり、さらにパッケージ 1 つにつき約 16 ミリ秒かかります。そしてこれらは数千のうちの数百です。9 つの種類は、本体の列挙が重なり合うので、それぞれ 1 スレッドで同時に列挙します: 順番に行うと 25 秒、同時なら 13 秒です (デバッグ サーバーの `library.types` で両方を計れます)。追加コンテンツ、セーブ データ、アバター アイテム、ビデオなどは保存したままです。タイトルのページはそのタイトルのパッケージをもう一度列挙し (Air Band のようにアプリを含む追加コンテンツは、その中で見つかったものを保持します)、設定の **ライブラリを更新** はすべてを列挙します。ヘッダーを読むのは、ファイルが知らないパッケージだけです。誰もサインインしていないときは、本体のものだけを表示します。ガイドからプロフィールがサインインやサインアウトをすると、プロフィールの部分だけが変わります: 新しいプロフィールのファイルと列挙を読み、そのプロフィールと前のプロフィールに関わるタイトルを作り直し (プレイの統計とセーブ データだけが変わる場合はコピーし)、本体のパッケージはそのままです。更新中のサインインでは、プロフィールが表示されるまで更新を一時停止します。デバッグ サーバーの `library.profile` で、その処理を段階ごとに計り、全体を作り直した場合と照合します。ライブラリ、アート、マーケットプレースの読み込みは、ユーザーが操作している間は一時停止し (`UiIdle`)、保存は古いファイルを置き換える前に新しいファイルに書くので、途中でゲームを起動しても失われません。

**テーマ**: 使用中のテーマは、プロフィールごとに `Data\CurrentTheme\<offline XUID>` に保存されます: その壁紙と、1 枚目から算出した色、テーマの名前を書いた `theme.txt` (`package:<title>/<file>` または `builtin:<n>`) です。起動時にはプロフィールのテーマの選択だけを読み、それが保存したテーマを指していれば、パッケージをマウントしたり壁紙から色を取り直したりせずに、壁紙と色をそこから取得します。テーマのファイルは変わらないので、比べるのは名前だけです。内蔵テーマの一覧は、テーマの選択画面が必要とするときだけ DashPack (本体では `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`) から読みます。Xbox ダッシュボードで作ったピクチャー テーマは、壁紙を JPEG ではなく生のピクセルで保存します: ` RGB`、ビッグ エンディアンのワードで幅と高さ、その後に 1 行ずつ赤、緑、青のバイトです。`WallpaperImage` がバックグラウンドでそれを `WriteableBitmap` のピクセルに変換します。選んだテーマもプロフィールごと、そして誰もサインインしていないときの分が、`Data\ThemeChoice\<offline XUID or Nobody>.txt` にあります。選んでいなければ Xbox ダッシュボードのテーマに従い、誰もサインインしていないときは Silverdash 自身の外観になります。エディターで作ったテーマは、プロフィールごとに `Data\CustomTheme` に、全員用に保存したものは `Data\SavedThemes` に保存されます。

**メディア**: 音楽とビデオはキットの `MediaPlayer` (`adkmedia.dll` に入った FFmpeg。最初に何かを再生するときに読み込まれます) で再生し、ドライブ上のファイルはデバイス パスで、メディア サーバーのファイルは URL で開きます。本体自身の上の HTTP サーバー `LocalMediaServer` (ポート 4602、すべての URL に起動ごとに作るキー付き) は、画像と、プラグインが中継するストリームを配信します。メディア サーバーは SSDP の検索で見つけ、その ContentDirectory で閲覧します。`tests/dlna_server.py` は試すための小さなサーバーです。

**アート** (`Services/MarketplaceArt.cs`): ボックスアート、背景、バナー、タイルは、まず [x360db](https://github.com/xenia-manager/x360db) の GitHub Pages 上にあるそれ自身のコピー (`titles/<title ID>/artwork/`。初代 Xbox のゲームは、マーケットプレースにあるとおり、その Xbox Originals のリリースの下) から取得し、`Data\Art\<title ID>\x360db-<file>` として保存します。マーケットプレースからのものがすでに保存されているものは除きます (保存済みのものはそのまま残ります)。x360db にない初代 Xbox のゲームのボックスアートは [xdb](https://github.com/xemu-project/xdb) から、そのカバーの 256 x 365 のサムネイル (`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`。つまり 4D530002 は `MS/002`) をゲーム自身の ID で取得し、`xdb-boxartlg.jpg` として保存します。それらがない場合と、スクリーンショットは、Xbox マーケットプレース (`download.xbox.com` とカタログ、HTTP 経由) から取得します。タイトルの詳細 (名前、説明、ジャンル、開発元、発売元、発売日) も x360db の `info.json` から取得して `x360db-info.json` として保存し、x360db にないタイトルの場合だけカタログから取得します。HTTPS は .NET の `HttpClient` (`Compat/Https.cs`) を通し、TLS は `default.xex` に入っている OpenSSL、ルート証明書は `ssl\cert.pem` にある Mozilla のものを使います。ソースにないファイルには `.missing` マーカーが残り、7 日後にもう一度問い合わせます。届かないソースは、もう一方を待たせずに 2 分間そのままにします。デバッグ サーバーの `net.https <url>` は、同じ方法でリクエストします。

**システム設定** (`Services/ConsoleSettings.cs`): Xbox ダッシュボード (dash 2.0.17559) の本体の設定を、それと同じ方法で読み書きします: `ExGetXConfigSetting`/`ExSetXConfigSetting` による XConfig の設定 (ユーザー カテゴリ 3、Xbox カテゴリ 7)、ビデオ ドライバーのオプション (`VdSetOption`)、`XAudioSetSpeakerConfig`、`XamSetCountry`、`NtSetSystemTime`、`XamSetConsoleFriendlyName`、そしてリモコン用のシステム コントローラーです。ネットワークの設定 (`Services/NetworkSettings.cs`、`Native/XNet.cs`) は、xam のネットワーク構成 (`XnpLoadConfigParams`/`XnpSaveConfigParams`、次に `XnpConfig`。xam はこれを XConfig のカテゴリ 5 に暗号化して保存します) と、ワイヤレス アダプターのオプション (`XNetGetOpt`/`XNetSetOpt`) を通します。ネットワーク情報は、Xbox ダッシュボードと同じく本体のソケットで測ります: `x1ds.xboxlive.com:3074` への UDP エコー、`networktest.xboxlive.com` へのアップロード、`speedtest.xboxlive.com` からの HTTP ダウンロードです。システム情報 (`Services/SystemInfo.cs`) は、`XeKeysGetKey`/`XeKeysGetConsoleID` でシリアル番号と本体 ID を、カーネルのエクスポートからそのバージョンを読み、サポート コードは Xbox ダッシュボードと同じ方法で組み立てます。ただし E と P は除きます: `XamPackageManagerGetAuthoritativeManifestVersion` はアプリが呼び出すと本体を落とすので、その 2 つは省いています。HDMI や DVI のディスプレイでは、解像度の一覧に `VdEnumerateVideoModes` が返すモードを加え、モードを取得できないときは代わりに HDTV の一覧を表示します。解像度は `VdSetDisplayModeOverride` で記録し、続いて `VdSetDisplayMode` が、設定とオーバーライドから決まるモードに出力を切り替えます。カーネルはタイトルが終わるとオーバーライドを忘れて設定だけからモードを決め、HDMI ではそれで選ばれるのは 60 Hz のモードだけです。そのため、設定だけでは選ばれないモード (50 Hz の 576p、720p、1080p、または試用中のタイミング) は `Data\display-mode.txt` に保存し、起動のたびにディスプレイを開く前にもう一度設定し (`Services/DisplayModes.cs`)、ケーブルが変わると破棄します。一覧 (83 のタイム ゾーン、42 の国や地域、言語の一覧) は `ConsoleSettingsTables.cs` にあります。その後、Silverdash360 は新しいサイズでディスプレイを開くために再起動し、解像度の場合は、新しい解像度での起動が 10 秒以内に確認されなければ戻せるよう、古い解像度を `Data\display-trial.txt` に保存します。設定のページから再起動した場合は、設定セクションとシステム設定を通ってそのページに戻るので (`Data\settings-return.txt`)、B で同じ道を戻れます。システム コントローラーの設定コマンド (リモコンの 0x95) は応答バッファーなしで送ります: `HalSendSMCMessage` はカーネルを保持したまま応答を待ちますが、それらは応答を返しません。デバッグ サーバーの `xconfig.get <category> <setting> <size>` と `xconfig.av` でそれらを読めます。`display.state` は、出力のモード、ケーブル、ビデオのフラグ、ディスプレイが対応するモードを返します。`display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` は、カーネルにそのレートのタイミングがあるモードなら何でも、画面の設定と同じ方法 (解像度の設定とケーブルのタイミング、0x2B) で設定し、設定だけでそのモードになるかどうかを示し、反映して再起動します (`test` を付けると問い合わせるだけです)。`display.state` は有効なオーバーライドを表示し、`display.regs <index> [count]` はディスプレイ コントローラーのレジスターを読み、`display.clear` はオーバーライドと保存したモードを消去します。

**アップデート**: 最新のリリースは、バックグラウンドのスレッドで、HTTPS で GitHub の API から取得します。その `Silverdash360-Xbox360-<version>.zip` をダッシュボードのフォルダーの `_release` にダウンロードし、リリースのサイズと SHA-256 と照合して、そこに展開します。次に、各ファイルを名前の変更で本来の場所に入れ、置き換えられるファイルを `bak` に移します (使用中のファイルでもシステムはそれを許します)。本体のランタイムはフォルダー内のすべての DLL を読み込むので、新しいバージョンの `files.txt` に名前のない DLL も一緒に移します。失敗すると古いファイルが戻されます。その後、ダッシュボードは再起動します。デバッグ サーバーの `update.check`、`update.verify`、`update.install` でテストします。

## 拡張する { #extending-it }

- **別の外観**: `IDashboardShell` を実装し、`ShellRegistry.Register` で ID を付けて追加します。`Shell` の設定で、次の起動時に使うものを選びます (知らない ID ならハブが起動します)。シェルは自分のホーム ページと独自のページを持ち、デバッグ サーバーと `ShellFlows` のためにセクションに ID で名前を付けます。`Lists/` の一覧は独自の方法で描き、共通のページは `DashboardContext` を通して開きます。`ShellFlows` を作り、ホーム ページの表示と終了を知らせると、ようこそ画面、画面設定の試用の確認、アップデートがハブと同じように案内されます。シェルはプラグインとして別にビルドすることもできます: `default.xex` の隣の `Shells\` に置く 1 つのアセンブリで、`[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]` を付け、Silverdash のビルドをコピーせずに参照します (Silverdash360-Blades リポジトリがその例です)。すると、設定に「ダッシュボードのスタイル」が表示されます。`default.xex` の隣に `shell-hub` という名前のファイルを置くと、設定にかかわらずハブが起動します。
- **新しいハブのセクション**: `IDashboardModule` を実装し (または `DashboardModule` から派生し)、`ModuleRegistry` に追加するか、ハブが表示される前に `ModuleRegistry.Register` を呼び出します。セクションは、ビュー、ヘッダー、順序、ボタンの説明を提供し、`ForwardEdges` で方向パッドの左右の端をハブに渡します。
- **新しい基本設定**: `Since` を最新のものより 1 つ大きくして、`BasicSettings.All` に `BasicSetting` を追加します。設定にそれが表示され、それを含むアップデートの後にようこそ画面が一度開き、新しいものとして表示されます。
- **アプリとゲームの区別を増やす**: `Library.Classifiers` に `ITitleClassifier` を追加します。分類器は順に尋ねられ、最初の答えが採用されます。
- **別のコンテンツ ソース**: `IContentSource` を実装し (たとえばネットワーク共有からパッケージを一覧にするため)、`Library` に渡します。
- **タイトルの新しい表示方法**: キットの `TileGrid` はどんな `ITileTemplate` でも受け取ります。キットの `RowTemplate` は `RowData` の記述から行を作り、このリポジトリの `CoverTileTemplate` はカバーを作ります。
