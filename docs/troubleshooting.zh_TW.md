# 疑難排解 { #troubleshooting }

## 無法啟動，或返回主機的設定畫面 { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- 確認資料夾中有基本套件的所有內容（`default.xex`、`xcoreclr.dll`、`agcore.dll` 等），以及覆蓋在其上的更新檔案（`Silverdash360.dll`、`AppManifest.xaml`、`XboxAppManifest.xml`）。請參閱 [安裝](install.md)。
- 自行製作的執行階段必須來自 Plex v0.0.0.7：請參閱 [執行階段](development.md#the-runtime)。
- 主機必須能執行自製程式。

## 缺少遊戲或應用程式 { #a-game-or-app-is-missing }

- 排列只會顯示已安裝的項目。在排列上按 BACK，選擇 **顯示**、**全部**，就會連其他項目一起顯示。
- 設定中的 **重新整理收藏庫** 會重新讀取所有套件。
- 自製程式會在 `Hdd1` 和 `Usb0` 到 `Usb2` 的 `Apps` 和 `Games` 資料夾中尋找，每個資料夾裡都要有一個 `default.xex`。`Apps` 中沒有 `default.xex` 的應用程式資料夾，需要有一個以該資料夾命名的 `.xex`（`Aurora\Aurora.xex`），或只有一個 `.xex`。

## 缺少附加功能、存檔或已下載的影片 { #an-add-on-save-or-downloaded-video-is-missing }

啟動時只會尋找新的遊戲、應用程式和主題。項目的附加功能、更新和存檔會在您開啟其頁面時重新讀取；設定中的 **重新整理收藏庫** 會讀取所有內容，包括已下載的影片。

## 缺少封面或主題 { #the-box-art-or-the-theme-is-missing }

- 封面會在項目第一次顯示時，從 x360db 取得，否則從 Xbox Marketplace 取得，因此主機需要連上網際網路一次。兩者都沒有的項目，會得到其類型的封面。
- 使用中的主題會被保存，因此啟動時會立即顯示。第一次使用，或選擇其他主題後，會在找到其套件後才顯示。
- 每個設定檔都有自己的主題，沒有人登入時也有自己的主題：請參閱 [主題](settings.md#themes)。

## 影片無法播放 { #a-video-doesnt-play }

主機可播放的格式請參閱 [媒體](media.md#formats)。MKV 和 AVI 檔案會列出，但無法播放。

## 媒體伺服器沒有列出 { #a-media-server-isnt-listed }

請參閱 [媒體伺服器](media.md#media-servers)。

## 從頭開始 { #starting-afresh }

Silverdash360 會將其設定、讀取的收藏庫、封面和記錄保存在其 `default.xex` 旁邊的 `Data` 資料夾中。刪除這個資料夾或其中的某個檔案，即可在沒有它的情況下啟動：

| 在 `Data` 中 | |
|---|---|
| `settings.txt` | 您的排列選項和其他設定 |
| `library.bin` | 讀取到的主機遊戲、應用程式和其他套件，每個設定檔都相同，讓啟動更快 |
| `Profiles` | 每個設定檔自己的套件，例如其存檔和主題，每個設定檔一個檔案 |
| `ThemeChoice` | 每個設定檔選擇的主題，以及沒有人登入時的主題 |
| `CurrentTheme` | 每個設定檔使用中的主題，讓它能立即顯示 |
| `CustomTheme` | 在主題編輯器中製作的主題，包括每個設定檔的和沒有人登入時的 |
| `SavedThemes` | 用 **另存新檔...** 儲存、供所有人使用的主題 |
| `Art` | 它下載的封面和商店詳細資料 |
| `Logs` | 它做了什麼：`silverdash.log` 是這次執行的記錄，`silverdash.log.last` 是上一次的 |

如果這裡的方法都無效，請到 GitHub 上 [回報問題](issues.md#reporting-a-problem)；附上出問題那次執行的 `Logs\silverdash.log.last` 會很有幫助。
