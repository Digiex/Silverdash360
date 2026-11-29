# インストール

Silverdash360 は 2 つの部分に分かれています。実行に必要なものがすべて入ったベース パッケージ ([Digiex の Silverdash360 スレッド](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)から) と、その上に重ねる最新アップデートのファイル ([GitHub](https://github.com/Digiex/Silverdash360/releases/latest) から) です。

## 必要なもの

- **Homebrew を実行できる Xbox 360** (RGH または JTAG)。Silverdash360 は製品版の本体用に署名されていないので、製品版の本体では起動しません。
- **本体にファイルをコピーする方法**。FTP クライアントや USB ドライブなど。

## 1. ベース パッケージをダウンロードする

[Digiex の Silverdash360 スレッド](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)の最初の投稿から、`Silverdash360-0.5.0-console.zip` などのベース パッケージをダウンロードして展開します。Silverdash360 に必要なものがすべて入った `Silverdash360` フォルダーがあります。

<a id="2-add-the-latest-update"></a>
## 2. 最新のアップデートを追加する

ベース パッケージはバージョンごとには更新されないので、最新バージョンのファイルを追加します。`Silverdash360` フォルダーの隣に、それを行う 2 つのスクリプトがあります。GitHub から最新リリースをダウンロードし、確認して、そのファイルをフォルダーに入れます:

- **Windows 10 以降**: `install_updates.cmd` をダブルクリックします。
- **macOS 12 以降**: `install_updates.command` をダブルクリックします。macOS が悪質なソフトウェアかどうかを確認できないと表示した場合は、右クリックして **開く** を選び、もう一度 **開く** を選びます。または、ターミナルで `bash install_updates.command` を実行します。

パッケージのランタイムがネイティブ イメージの作成対象と違う場合、スクリプトは本体でのアップデートと同じく、ネイティブ イメージを入れません。新しいリリースが出たら、フォルダーを本体にコピーする前に、もう一度実行してください。

または手作業で:

1. GitHub の [最新リリース](https://github.com/Digiex/Silverdash360/releases/latest) の zip (`Silverdash360-0.5.0.zip` など) をダウンロードします。
2. 中身をすべてベース パッケージの `Silverdash360` フォルダーに展開し、既存のファイルを置き換えます。`LICENSE.md`、`INSTALL.txt`、`NativeImage.txt` は入れなくてもかまいません。

最新リリースのバージョンがベース パッケージと同じなら、追加するものはありません。

## 3. 本体にコピーする

`Silverdash360` フォルダーを、FTP または USB ドライブで本体のハード ドライブ (`Hdd1:\Apps\Silverdash360` など) にコピーします。

## 4. 起動する

ファイル マネージャーやランチャーで、そのフォルダーの `default.xex` を起動します。最初の起動では、Silverdash360 と一緒に FTP サーバーを起動するかなど、いくつかの基本的な設定をするようこそ画面が表示され ([ようこそ画面](settings.md#welcome-screen) を参照)、本体のすべてのパッケージを読み込みます。コレクションが大きいと 1、2 分かかります。読み込みが進むにつれてゲームとアプリが表示され、2 回目以降の起動はすぐです。

Silverdash360 は設定、読み込んだライブラリ、ダウンロードしたボックスアートを、`default.xex` の隣の `Data` フォルダーに保存します。`Data` を削除すると、最初からやり直しになります。

## 次へ

- 新しいバージョンは、指示すれば自動でインストールされます: [アップデート](updating.md) を参照してください。
- 使い方は [操作方法](getting-around.md) を参照してください。
- Silverdash360 を自分でビルドしたり、実行の土台となるアプリからベース パッケージを作ったりするには、[開発](development.md) を参照してください。
