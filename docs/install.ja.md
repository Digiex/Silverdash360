# インストール { #installing }

Silverdash360 は、[GitHub](https://github.com/Digiex/Silverdash360/releases/latest) からのダウンロード 1 つだけです。必要なものがすべて入ったフォルダーで、それを本体にコピーします。

## 必要なもの { #what-you-need }

- **Homebrew を実行できる Xbox 360** (RGH または JTAG)。Silverdash360 は製品版の本体用に署名されていないので、製品版の本体では起動しません。
- **本体にファイルをコピーする方法**。FTP クライアントや USB ドライブなど。

## 1. ダウンロードする { #1-download-it }

[最新リリース](https://github.com/Digiex/Silverdash360/releases/latest) から **`Silverdash360-Xbox360-<version>.zip`** (`Silverdash360-Xbox360-1.0.0.zip` など) をダウンロードし、`Silverdash360` という名前の新しいフォルダーに展開します。

!!! note "どのファイル?"
    1 つのリリースには zip がいくつかあります。本体に新しくインストールするときや、手作業でアップデートするときに必要なのは `Silverdash360-Xbox360-<version>.zip` だけです。

    - `AutoUpdate.zip` は、まだ Silverdash360 0.5.0 以前を使っている本体用です。そのアップデート機能が自動で取得し、新しいバージョンに移行します ([アップデート](updating.md#from-050-or-older) を参照)。手作業ではインストールしないでください。
    - `Silverdash360-<version>.zip` は、以前のベース パッケージの `install_updates` スクリプト用で、中身は同じファイルです。必要ありません。
    - `Silverdash360-Windows-<version>.zip` は PC 用の Silverdash360 です: [PC で使う](pc.md) を参照してください。

    Digiex のベース パッケージはもう必要ありません。zip にすべて入っています。ライセンスは `LICENSE.md` に、含まれているソフトウェアのライセンスは `THIRD-PARTY-NOTICES.md` と `licenses` フォルダーにあります。

## 2. 本体にコピーする { #2-copy-it-to-the-console }

`Silverdash360` フォルダーを、FTP または USB ドライブで本体のハード ドライブ (`Hdd1:\Apps\Silverdash360` など) にコピーします。

## 3. 起動する { #3-start-it }

ファイル マネージャーやランチャーで、そのフォルダーの `default.xex` を起動します。最初の起動では、Silverdash360 と一緒に FTP サーバーを起動するかなど、いくつかの基本的な設定をするようこそ画面が表示され ([ようこそ画面](settings.md#welcome-screen) を参照)、本体のすべてのパッケージを読み込みます。コレクションが大きいと 1、2 分かかります。読み込みが進むにつれてゲームとアプリが表示され、2 回目以降の起動はすぐです。

Silverdash360 は設定、読み込んだライブラリ、ダウンロードしたボックスアートを、`default.xex` の隣の `Data` フォルダーに保存します。`Data` を削除すると、最初からやり直しになります。

## 次へ { #next }

- 新しいバージョンは、指示すれば自動でインストールされます: [アップデート](updating.md) を参照してください。
- 使い方は [操作方法](getting-around.md) を参照してください。
- うまくいかないことがあれば、[トラブルシューティング](troubleshooting.md) を参照してください。
- Silverdash360 を自分でビルドするには、[開発](development.md) を参照してください。
