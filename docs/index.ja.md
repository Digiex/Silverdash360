# Silverdash360

Silverdash360 は Xbox 360 用のダッシュボードです。本体にあるゲームとアプリをボックスアート付きで一覧にし、起動します。本体のドライブやネットワーク上のメディア サーバーから音楽、ビデオ、画像を再生し、本体のドライブを FTP で共有することもできます。.NET 10 と Avalonia 上で、[Xbox360ADK](https://github.com/Digiex/Xbox360ADK) を使って C# で書かれています。

| | |
|---|---|
| ![ホーム](images/home.webp) | ![カバー表示のゲーム](images/games-covers.webp) |
| ホーム: 最近プレイしたものとアプリ | カバーの棚。頭文字ごとに見出し付き |
| ![リスト表示のゲーム](images/games-list.webp) | ![タイトルの詳細](images/title-details.webp) |
| 同じ棚をリストで表示 | タイトルの詳細と実績 |
| ![メディア](images/media.webp) | ![プロフィール](images/profile.webp) |
| ドライブ、メディア サーバー、ダウンロードしたビデオ | プロフィールとプレイしたタイトル |
| ![検索](images/search.webp) | ![設定](images/settings.webp) |
| 入力しながら検索 | 設定 |
| ![テーマ](images/theme.webp) | ![テーマ エディター](images/theme-editor.webp) |
| テーマ | テーマ エディター |

## できること { #what-it-does }

- **ゲームとアプリ**: ハード ドライブと USB ドライブにインストールされているものすべて。ゲーム オン デマンド、アーケード、インディーズ、体験版、初代 Xbox のゲーム、`Apps` フォルダーと `Games` フォルダーの Homebrew も含み、Xbox マーケットプレースのボックスアートとストアの詳細付きです。[ゲームとアプリ](games-and-apps.md)
- **最近プレイしたもの**: 最後にプレイしたタイトルと、ドライブに入っているディスクをホーム ページに表示します。
- **メディア**: ドライブ、データ ディスク、Plex などの DLNA メディア サーバーの音楽、ビデオ、画像と、Xbox LIVE からダウンロードしたビデオ。[メディア](media.md)
- **プロフィール**: ゲーマータグ、ゲーマースコア、実績。プロフィールごとにセーブ データ、テーマ、プレイしたタイトルが分かれていて、ガイドからのサインインとサインアウトにも Silverdash360 が追従します。誰もサインインしていなくても使えます。[操作方法](getting-around.md#me)
- **テーマ**: 本体のダッシュボードのテーマとその壁紙、組み込みの Spectrum、Day、Night、初代ダッシュボードのブレードの色、自分で組み合わせるためのテーマ エディター。テーマはプロフィールごとに設定できます。[設定](settings.md#themes)
- **FTP サーバー、ファイル ブラウザー、ストレージ**: ネットワーク経由での本体のドライブ、その中のすべてのファイル、そして何が容量を使っているか。[設定](settings.md)
- **アップデート**: 新しいバージョンが出ると知らせ、インストールします。[アップデート](updating.md)
- **ようこそ画面**: 最初の起動時には基本的な設定を、アップデート後には新しい設定を表示します。[設定](settings.md#welcome-screen)

## はじめに { #getting-started }

1. [インストールします](install.md): Homebrew を実行できる Xbox 360 と、GitHub からのダウンロード 1 つが必要です。
2. 使い方を覚えます: 操作は [操作方法](getting-around.md) にあります。
3. うまくいかないことがあれば [トラブルシューティング](troubleshooting.md) を見て、そこになければ GitHub で [報告してください](issues.md)。機能のアイデアもそこへどうぞ。

Silverdash360 は [Digiex](https://digiex.net) が作っています。ソースは [GitHub](https://github.com/Digiex/Silverdash360) にあります。自分でビルドするには [開発](development.md) を参照してください。コントリビューションとプル リクエストを歓迎します: [コントリビュート](contributing.md) を参照してください。
