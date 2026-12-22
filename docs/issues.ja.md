# 問題とアイデア { #problems-and-ideas }

問題と機能のリクエストは [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) へどうぞ。修正または実現されるまでそこで管理されます。無料の GitHub アカウントが必要です。Silverdash360 についての質問や話題は、[Digiex の Silverdash360 スレッド](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) へどうぞ。

新しく作る前に、すでにないか [オープンな Issue](https://github.com/Digiex/Silverdash360/issues) を見てください。Issue に 👍 を付けると自分もそれを望んでいることを示せ、コメントで自分の場合に違う点を書き加えられます。

## 問題を報告する { #reporting-a-problem }

まず [トラブルシューティング](troubleshooting.md) を見てください。そこになければ、[問題を報告してください](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml)。フォームでは次のことを尋ねます:

- **何が起きたか**、そして代わりにどうなると思っていたか。
- **再現する方法**: セクション、ページ、タイトルと、押したボタン。
- **バージョン**: 設定の **バージョン**。`1.0.0、ビルド 700 (コミット 3c4fe74)` など。0.5.0 以前からアップデートした後に始まったかどうかも書いてください。すでに直っているかもしれないので、先に [最新バージョン](updating.md) にアップデートしてみる価値があります。
- **本体**: 設定の **システム バージョン** と、製品版の本体 (RGH、JTAG)、開発機、xenia エミュレーターのどれか。
- 使っている **ダッシュボードのスタイルとプラグイン** (あれば): どちらも設定にあります。それらがなくても起きるかどうかがわかると、とても助かります: [トラブルシューティング](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style) を参照してください。
- **ログ** (できれば): Silverdash360 のフォルダーの `Data\Logs\silverdash.log.last` (うまくいかなかった実行のもの)、または実行中なら `silverdash.log`。Silverdash360 が予期せず終了した、または起動しない場合は、`default.xex` の隣の `default.log` (または前回の実行の `default.log.last`) と、本体にメッセージが表示されたならその写真も添えてください。[FTP サーバー](settings.md#ftp-server) でコピーし、フォームにドラッグします。ログにはゲーマータグと、ゲームやアプリの名前が含まれます。

スクリーンショットや画面の写真もあると助かります。

## 機能をリクエストする { #asking-for-a-feature }

[機能をリクエストしてください](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): Silverdash360 に何をしてほしいか、それが何に役立つか。Xbox ダッシュボードやほかのダッシュボードでどうなっているかも参考になります。

自分で直したり作ったりするには、[コントリビュート](contributing.md) を参照してください: プル リクエストを歓迎します。
