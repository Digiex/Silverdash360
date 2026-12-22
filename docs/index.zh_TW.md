# Silverdash360

Silverdash360 是 Xbox 360 的儀表板：它列出主機上的遊戲和應用程式，附上封面，並啟動它們。它也能播放主機磁碟機和網路上媒體伺服器中的音樂、影片和圖片，並透過 FTP 分享主機的磁碟機。它以 C# 撰寫，透過 [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) 在 .NET 10 和 Avalonia 上執行。

| | |
|---|---|
| ![首頁](images/home.webp) | ![以封面顯示的遊戲](images/games-covers.webp) |
| 首頁：最近遊玩的項目和應用程式 | 一排封面，每個字母都有標題 |
| ![以清單顯示的遊戲](images/games-list.webp) | ![項目詳細資料](images/title-details.webp) |
| 同一排以清單顯示 | 項目的詳細資料和成就 |
| ![媒體](images/media.webp) | ![設定檔](images/profile.webp) |
| 磁碟機、媒體伺服器和下載的影片 | 您的設定檔和玩過的項目 |
| ![搜尋](images/search.webp) | ![設定](images/settings.webp) |
| 邊輸入邊搜尋 | 設定 |
| ![主題](images/theme.webp) | ![主題編輯器](images/theme-editor.webp) |
| 主題 | 主題編輯器 |

## 功能 { #what-it-does }

- **遊戲和應用程式**：硬碟和 USB 磁碟機上安裝的所有內容，包括隨選遊戲、Arcade、獨立製作遊戲和試玩版、Xbox 第一代遊戲，以及 `Apps` 和 `Games` 資料夾中的自製內容，並附上 Xbox Marketplace 的封面和商店詳細資料。[遊戲和應用程式](games-and-apps.md)
- **繼續遊玩**：首頁上顯示您最近玩過的項目，以及光碟機中的光碟。
- **媒體**：磁碟機、資料光碟和 Plex 等 DLNA 媒體伺服器上的音樂、影片和圖片，以及您從 Xbox LIVE 下載的影片。[媒體](media.md)
- **您的設定檔**：玩家代號、玩家分數和成就。每個設定檔都有自己的存檔、主題和玩過的項目，而且您從指南登入或登出時，Silverdash360 也會跟著切換。沒有人登入時也能使用。[基本操作](getting-around.md#me)
- **主題**：主機設定畫面的主題及其桌布、內建的 Spectrum、Day 和 Night、第一代設定畫面的 Blades 色彩，以及可調配自己主題的主題編輯器，每個設定檔各有自己的主題。[設定](settings.md#themes)
- **FTP 伺服器、檔案瀏覽器和儲存**：透過網路存取主機的磁碟機、其中的每個檔案，以及哪些內容佔用了空間。[設定](settings.md)
- **更新**：有新版本時會通知您並安裝。[更新](updating.md)
- **歡迎畫面**：第一次啟動時的基本設定，以及更新後的新設定。[設定](settings.md#welcome-screen)

## 開始使用 { #getting-started }

1. [安裝](install.md)：需要可執行自製程式的 Xbox 360，以及從 GitHub 下載的一個檔案。
2. 熟悉操作：[基本操作](getting-around.md) 介紹了控制方式。
3. 如果有問題，請參閱 [疑難排解](troubleshooting.md)；如果那裡沒有，請到 GitHub 上 [回報](issues.md)。功能建議也請提交到那裡。

Silverdash360 由 [Digiex](https://digiex.net) 製作。原始碼位於 [GitHub](https://github.com/Digiex/Silverdash360)；若要自行建置，請參閱 [開發](development.md)。歡迎貢獻和提交 Pull Request：請參閱 [參與貢獻](contributing.md)。
