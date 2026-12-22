# 疑難排解 { #troubleshooting }

## 無法啟動，或返回主機的設定畫面 { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- 確認資料夾中有 `Silverdash360-Xbox360-<version>.zip` 的所有檔案，例如 `default.xex`、`Silverdash360.dll`、以 `.ni.dll` 結尾的檔案，以及 `Fonts` 和 `ssl` 資料夾。如果有檔案遺失，將 zip 的全部內容重新複製到該資料夾即可修復。請參閱 [安裝](install.md)。
- 主機必須能執行自製程式。
- 如果在加入外掛程式或變更儀表板樣式之前可以啟動，請參閱下一節。如果只是沒有畫面，請參閱 [沒有畫面](#no-picture-after-changing-the-display-mode)。
- `default.xex` 旁邊的 `default.log` 會說明它執行到了哪一步：請參閱 [記錄](#logs)。

## 加入外掛程式或變更儀表板樣式後無法啟動 { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

透過 FTP 或在 PC 上，將一個使用下列名稱之一的空白檔案放在 `default.xex` 旁邊，然後重新啟動：

| 檔案 | |
|---|---|
| `plugins-off` | 啟動時不載入任何外掛程式 |
| `shell-hub` | 不論 **儀表板樣式** 如何設定，都以 Silverdash360 自己的中心畫面啟動 |

接著在設定中關閉該外掛程式或選擇其他樣式，或在商店中移除該外掛程式，然後刪除這個檔案。在刪除之前，每次啟動都不會載入它們。

這些名稱沒有副檔名：Windows 可能會為新檔案加上 `.txt`，因此請在檔案總管中開啟 **副檔名** 來查看。

## 加入外掛程式後會啟動兩次 { #it-starts-twice-after-adding-a-plugin }

新的和更新過的外掛程式及儀表板樣式，會在第一次使用時針對主機進行編譯。Silverdash360 會說明正在編譯哪一個，全部編譯完後自動重新啟動。在此之前請不要關閉主機。外掛程式的每個版本會編譯一次，Silverdash360 本身更新後，所有外掛程式也會重新編譯一次。

每個最多嘗試兩次。無法編譯的仍然可以執行，但速度較慢。

## 變更顯示模式後沒有畫面 { #no-picture-after-changing-the-display-mode }

變更解析度後，除非您確認能看到畫面，否則 10 秒後會恢復原本的解析度，因此請先等待。

您保留的顯示模式會在 Silverdash360 每次啟動時使用，將主機換到另一台電視後也一樣。如果那台電視無法顯示該模式，Silverdash360 啟動時畫面就會消失，在其他應用程式中又會恢復。刪除 `Data` 資料夾中的 `display-mode.txt`，即可恢復主機本身的設定。如果 [偵錯伺服器](settings.md#debug-server) 已開啟，在 PC 上用 `display.clear` 也能達到同樣的效果。

## 缺少遊戲或應用程式 { #a-game-or-app-is-missing }

- 排列只會顯示已安裝的項目。在排列上按 BACK，選擇 **顯示**、**全部**，就會連其他項目一起顯示。
- 設定中的 **重新整理收藏庫** 會重新讀取所有套件。
- 自製程式會在 `Hdd1` 和 `Usb0` 到 `Usb2` 的 `Apps` 和 `Games` 資料夾中尋找，每個資料夾裡都要有一個 `default.xex`。`Apps` 中沒有 `default.xex` 的應用程式資料夾，需要有一個以該資料夾命名的 `.xex`（`Aurora\Aurora.xex`），或只有一個 `.xex`。

## 缺少附加功能、存檔或已下載的影片 { #an-add-on-save-or-downloaded-video-is-missing }

啟動時只會尋找新的遊戲、應用程式和主題。項目的附加功能、更新和存檔會在您開啟其頁面時重新讀取；設定中的 **重新整理收藏庫** 會讀取所有內容，包括已下載的影片。

## 封面、商店或更新無法載入 { #art-the-store-or-updates-dont-load }

- 檢查主機的日期和時間。時鐘相差數年時，安全連線會被拒絕；主機斷電一段時間後就會發生這種情況。設定中的 **從網際網路設定時鐘** 預設為開啟，會在時鐘早於您的 Silverdash360 版本時設定時鐘；如果錯誤的時鐘晚於該版本，則不會被發現，請在主機的設定中調整。
- 主機需要連上網際網路。它不需要 Xbox LIVE，Xbox LIVE 可以保持封鎖。

## 缺少封面或主題 { #the-box-art-or-the-theme-is-missing }

- 封面會在項目第一次顯示時，從 x360db 取得，否則從 Xbox Marketplace 取得，因此主機需要連上網際網路一次。兩者都沒有的項目，會得到其類型的封面。
- 使用中的主題會被保存，因此啟動時會立即顯示。第一次使用，或選擇其他主題後，會在找到其套件後才顯示。
- 每個設定檔都有自己的主題，沒有人登入時也有自己的主題：請參閱 [主題](settings.md#themes)。

## 影片無法播放 { #a-video-doesnt-play }

- **此影片受複製保護**：在 Xbox LIVE 上購買的部分影片經過加密，只有主機本身的設定畫面才能播放。
- 關於格式，請參閱 [媒體](media.md#formats)。以灰色列出的檔案，是 Silverdash360 無法播放的格式，例如 RealMedia。
- 主機解碼影片時沒有圖形晶片的協助，因此高位元速率的 1080p 檔案可能會不流暢。該檔案的 720p 版本播放起來更順暢。

## 媒體伺服器沒有列出 { #a-media-server-isnt-listed }

請參閱 [媒體伺服器](media.md#media-servers)。

## 從頭開始 { #starting-afresh }

Silverdash360 會將其設定、讀取的收藏庫、封面和記錄保存在其 `default.xex` 旁邊的 `Data` 資料夾中。刪除這個資料夾或其中的某個檔案，即可在沒有它的情況下啟動：

| 在 `Data` 中 | |
|---|---|
| `settings.txt` | 您的排列選項和其他設定 |
| `library.bin` | 讀取到的主機遊戲、應用程式和其他套件，每個設定檔都相同，讓啟動更快 |
| `Profiles` | 每個設定檔自己的套件，例如其存檔和主題，每個設定檔一個檔案 |
| `recent.txt` | 您最近從 Silverdash360 玩過的內容 |
| `Plugins` | 每個外掛程式保存的內容，每個外掛程式一個資料夾 |
| `store-index.json` | 上次下載的商店應用程式清單 |
| `display-mode.txt` | 您保留的、主機本身的設定無法儲存的顯示模式 |
| `ThemeChoice` | 每個設定檔選擇的主題，以及沒有人登入時的主題 |
| `CurrentTheme` | 每個設定檔使用中的主題，讓它能立即顯示 |
| `CustomTheme` | 在主題編輯器中製作的主題，包括每個設定檔的和沒有人登入時的 |
| `SavedThemes` | 用 **另存新檔...** 儲存、供所有人使用的主題 |
| `Art` | 它下載的封面和商店詳細資料 |
| `Screenshots` | 透過偵錯伺服器擷取的螢幕畫面 |
| `Logs` | 它做了什麼：請參閱 [記錄](#logs) |

## 記錄 { #logs }

- `Data\Logs\silverdash.log` 記錄 Silverdash360 在這次執行中做了什麼，`silverdash.log.last` 則是上一次執行的。記錄會邊執行邊寫入，因此即使當機，在那之前的內容也都完整保留。
- `default.xex` 旁邊的 `default.log` 包含相同的內容，以及執行階段自己的記錄，從 Silverdash360 本身開始執行之前就有。無法啟動時，應查看這個記錄。上一次執行的是 `default.log.last`。
- 當 Silverdash360 因錯誤自行結束時，主機會顯示一則訊息，說明出了什麼問題、結束代碼，以及應查看哪個記錄：可能立即顯示，也可能在下次啟動 Silverdash360 時顯示。回報問題時，附上這則訊息的照片會很有幫助。有些當機不會顯示訊息，只會留下記錄。

## 資料夾中的內容 { #whats-in-the-folder }

該資料夾包含 Silverdash360 及其執行所需的一切。除了 zip 中的檔案，還可能有：

| 在資料夾中 | | 可以安全刪除 |
|---|---|---|
| `Data` | 您的設定、收藏庫和封面：請參閱 [從頭開始](#starting-afresh) | 可以，但會從頭開始 |
| `bak` | 上次更新之前的版本：請參閱 [恢復到之前的版本](#going-back-to-the-version-before) | 可以 |
| `last-exit.txt` | 上次執行自行結束的原因，供下次啟動時顯示訊息，屆時會將它刪除 | 可以 |
| `default.log.last` | 上一次執行的 `default.log` | 可以 |
| `_release` | 正在解壓縮的更新 | 沒有更新正在進行時可以。每次啟動都會刪除它 |
| `_update` | 開發人員工具傳送的組建 | 可以 |
| `aot` | 針對這台主機編譯的外掛程式 | 可以。下次使用時會重新編譯 |
| `Plugins`、`Shells` | 外掛程式和儀表板樣式 | 只有要移除它們時才刪除。由商店安裝的，商店會替您移除 |

請保留其餘內容：`.dll` 檔案（包括 `.ni.dll` 檔案）、`Assets`、`Fonts`、`ssl`（用於驗證安全連線的憑證），以及更新時所依據的清單 `files.txt` 和 `ni.txt`。

## 恢復到之前的版本 { #going-back-to-the-version-before }

更新會將被取代的版本放入 `default.xex` 旁邊的 `bak` 資料夾。若要恢復到該版本，請在 Silverdash360 沒有執行時，從 PC 透過 FTP，或用主機上的檔案管理員進行以下操作：

1. 在 `Silverdash360` 資料夾中，刪除 `default.xex` 以及它旁邊的所有 `.dll` 檔案。
2. 將 `bak` 中的所有內容複製到 `Silverdash360` 資料夾，取代原有的檔案。
3. 啟動 `default.xex`。

`Data` 中的設定會保留。`bak` 只保存上一個版本，而且只到下次更新為止。如果透過從 PC 複製檔案來更新，其中只會放入不再使用的程式庫檔案，因此如果之後可能想恢復，請先將主機上的資料夾複製出來。

### 恢復到 Silverlight 版本 0.5.0 { #going-back-to-050 }

從 0.5.0 或更早版本移轉後，`bak` 中有完整的 0.5.1，即最後一個 Silverlight 版本：按照上面的步驟就能再次啟動它。它會在更新畫面上提供新版本，在那裡選擇 **略過此版本**，它就不會再詢問。新版本自身第一次更新後，`bak` 中就不再有 0.5.1。在那之後，請將舊基本套件連同 [版本清單](https://github.com/Digiex/Silverdash360/releases) 中的 `Silverdash360-0.5.0.zip` 複製到一個單獨的資料夾，而不要覆蓋新版本。

## 在 xenia 中 { #in-xenia }

xenia 模擬器可以執行 Silverdash360 供您隨意看看，但並非所有功能都能使用：沒有人登入，商店沒有可安裝的磁碟機，主機的鍵盤不會開啟，而 **系統設定** 中的「顯示」頁面可能會使執行中斷。

## 仍未解決 { #still-stuck }

如果這裡的方法都無效，請到 GitHub 上 [回報問題](issues.md#reporting-a-problem)；附上出問題那次執行的 `Logs\silverdash.log.last` 會很有幫助。
