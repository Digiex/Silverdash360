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

如果主機沒有連上網際網路，或要讓 PC 上的 Silverdash360 副本保持最新，請在 PC 上更新基本套件，再將它複製到主機。並非每個版本都有新的基本套件，因此剛下載的基本套件也需要更新。

使用基本套件的指令碼自動進行：在其 `Silverdash360` 資料夾旁邊有 `install_updates.cmd` 和 `install_updates.command`，它們會從 GitHub 下載最新版本、檢查它，並將檔案放入資料夾。

- **Windows 10 或更新版本**：按兩下 `install_updates.cmd`。
- **macOS 12 或更新版本**：按兩下 `install_updates.command`。如果 macOS 表示無法檢查它是否含有惡意軟體，請按右鍵，選擇 **打開**，然後再選一次 **打開**；或在終端機中執行 `bash install_updates.command`。

或者手動進行：

1. 從 GitHub 下載 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 的 zip，例如 `Silverdash360-0.5.0.zip`。
2. 將其中的所有內容解壓縮到 `Silverdash360` 資料夾中，取代原有的檔案。`LICENSE.md`、`INSTALL.txt` 和 `NativeImage.txt` 可以省略。

然後將 `Silverdash360` 資料夾複製到主機上，覆蓋舊的資料夾，取代其中的檔案。其 `Data` 資料夾中的設定和媒體庫保持不變。每個基本套件的執行階段檔案都相同，因此以這種方式更新的舊基本套件和新的一樣好。

如果您是在自己製作的執行階段上安裝 Silverdash360，而不是基本套件，且該執行階段與 `NativeImage.txt` 所列的不同，請不要放入 `Silverdash360.ni.dll`：在其他執行階段上有了它，Silverdash360 就無法啟動。指令碼會自動將它省略。

0.1.0 版不會尋找更新，因此從它更新到 0.1.1 或更新版本時，需要手動進行一次。

## 您的版本

設定中的 **版本** 會顯示版本，例如 `0.1.1，組建 50 (提交 80c3ccc)`。
