# 更新

Silverdash360 啟動幾秒後，當您暫時沒有操作控制器時，會到 GitHub 尋找新版本。主機需要連上網際網路，但不需要 Xbox LIVE。

有新版本時，它會顯示新版本的新內容並詢問：

| 選項 | |
|---|---|
| **立即更新** | 下載新版本、安裝並啟動它。只需要幾秒。 |
| **稍後**（或 B） | 下次啟動 Silverdash360 時再詢問。 |
| **略過此版本** | 不再詢問此版本。更新的版本仍會照常提供。 |

設定中的 **檢查更新** 可以隨時檢查，也會提供您略過的版本。

## 更新如何安裝

在變更任何內容之前，會先將更新與 GitHub 上的版本比對：大小和 SHA-256 都必須相符。接著 Silverdash360 會將每個新檔案放在要取代的檔案旁邊，將兩者互換，然後重新啟動。版本的原生映像 `Silverdash360.ni.dll`（以 [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) 編譯的 Silverdash360 程式碼，執行速度快得多）只有在主機具有其編譯時所針對的執行階段（即基本套件的執行階段）時才會放入；否則 Silverdash360 會將它省略，在沒有它的情況下執行，速度較慢。如果某個步驟失敗，會還原舊檔案，並照原樣繼續執行。`Data` 資料夾中的設定和媒體庫保持不變。

## 手動更新

在 PC 上，基本套件的 `install_updates.cmd`（Windows）或 `install_updates.command`（macOS）會將最新版本放入其 `Silverdash360` 資料夾，再複製到主機：請參閱 [加入最新更新](install.md#2-add-the-latest-update)。若要完全手動，請下載 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 的 zip，並將其中的內容複製到主機上 Silverdash360 資料夾中的檔案上，取代它們。執行階段檔案保持不變。如果您是在自己製作的執行階段上安裝 Silverdash360，而不是基本套件，且該執行階段與 `NativeImage.txt` 所列的不同，請不要放入 `Silverdash360.ni.dll`：在其他執行階段上有了它，Silverdash360 就無法啟動。

0.1.0 版不會尋找更新，因此從它更新到 0.1.1 或更新版本時，需要手動進行一次。

## 您的版本

設定中的 **版本** 會顯示版本，例如 `0.1.1，組建 50 (提交 80c3ccc)`。
