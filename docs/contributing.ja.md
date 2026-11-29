# コントリビュート { #contributing }

コントリビューションを歓迎します: 修正、機能、ドキュメント、自分の本体でのテスト、そしてよいバグ報告。プル リクエストは [GitHub](https://github.com/Digiex/Silverdash360/pulls) へどうぞ。

## 手伝う方法 { #ways-to-help }

- **問題とアイデアを報告する**: [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) で。[問題とアイデア](issues.md) を参照してください。
- **自分の本体でテストする**: 特に、大きなコレクション、USB ドライブ、メディア サーバー、ほかの人が持っていないかもしれないテーマで。何が動いて何が動かないかを教えてください。
- **自分の言語に翻訳する**: [翻訳](translating.md) を参照してください。
- **ドキュメントを改善する**: ここのどのページにも、`docs` フォルダーにあるそのファイルへの編集リンクがあります。
- **何かを直す、または機能を追加する**: プル リクエストで。

## 始める前に { #before-you-start }

小さな修正なら、プル リクエストだけでかまいません。新しい機能や大きめの変更の場合は、時間をかける前にどう動くべきかを合意できるよう、まず [Issue](https://github.com/Digiex/Silverdash360/issues) を作るか、既存の Issue にコメントしてください。[good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) と [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) のラベルが付いた Issue は、始めるのにちょうどよいものです。

## 変更する { #making-a-change }

1. リポジトリをフォークし、`master` からブランチを作ります。
2. ビルドの準備をします: `.\tools\Configure.ps1` を実行して [Silverlight360](https://github.com/Digiex/Silverlight360) SDK を見つけるかクローンして設定し、ランタイムを自分で作ります ([開発](development.md#building) と [ランタイム](development.md#the-runtime) を参照)。
3. 周りのコードのスタイルに合わせて変更します。
4. Homebrew を実行できる本体か [xenia-edge](development.md#running-in-xenia-edge) で試します: Debug ビルド、本体に入れるための `tools\deploy.py`、`tests` のテスト ([デバッグ サーバーとテスト](development.md#debug-server-and-tests) を参照)。
5. ユーザーが見るものや行うことを変えたときは、`docs` のドキュメントを更新します。
6. `master` に対してプル リクエストを作ります。

## プル リクエスト { #pull-requests }

- レビューしやすいように、1 つのプル リクエストには 1 つの変更だけにします。修正と無関係な機能は 2 つのプル リクエストです。
- 何をなぜ変えるのか、どの Issue を直すのか (`Fixes #12`)、どうテストしたのか (どの本体か xenia か、どのテスト スイートが通ったか) を書いてください。
- 画面に関わるものにはスクリーンショットがあると助かります: `tools\screenshot.py` で実行中の Debug ビルドから撮れます ([tests の README](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md) を参照)。
- コミット メッセージには、変更が何をするかを短い 1 行目で書きます。"Keep a theme pick for each profile" など。
- `tools\Build.ps1 -Release` で、新しい警告なしにビルドできる必要があります。

## 入れられないもの { #what-cant-go-in }

- **ランタイムとドナー アプリのファイル**: `default.xex`、`xcoreclr.dll`、フレームワークのアセンブリなど、Plex アプリや Microsoft のもの。Digiex が配布してよいものではないので、リポジトリにも GitHub のリリースにも決して入れません。
- **Xbox 360 SDK のコードやファイル**、またはライセンスが許していないほかの人のプロジェクトのもの。
- **本体のファームウェアから取り出したもの** (ダッシュボードのファイルなど): Silverdash360 は代わりに本体上でそれを読みます。

## ライセンス { #license }

Silverdash360 は、追加の条件付きで [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) の下でライセンスされています。プル リクエストを作ることで、あなたのコントリビューションが同じ条件の下でライセンスされることに同意したものとします。

## 質問 { #questions }

[Digiex の Silverdash360 スレッド](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) か、取り組んでいる Issue で質問してください。
