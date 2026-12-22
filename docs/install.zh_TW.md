# 安裝 { #installing }

Silverdash360 只需從 [GitHub](https://github.com/Digiex/Silverdash360/releases/latest) 下載一個檔案：其中是包含所需一切內容的資料夾，將它複製到主機即可。

## 需要的東西 { #what-you-need }

- **可執行自製程式的 Xbox 360**（RGH 或 JTAG）。Silverdash360 沒有為零售版主機簽署，因此無法在零售版主機上啟動。
- **將檔案複製到主機的方法**，例如 FTP 用戶端或 USB 磁碟機。

## 1. 下載 { #1-download-it }

在 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 頁面下載 **`Silverdash360-Xbox360-<version>.zip`**，例如 `Silverdash360-Xbox360-1.0.0.zip`，並解壓縮到一個名為 `Silverdash360` 的新資料夾中。

!!! note "該下載哪個檔案？"
    每個版本都有幾個 zip。不論是在主機上全新安裝，還是手動更新，都只需要 `Silverdash360-Xbox360-<version>.zip`。

    - `AutoUpdate.zip` 供仍在執行 Silverdash360 0.5.0 或更早版本的主機使用：它們的更新程式會自行取得它，並移轉到新版本（請參閱 [更新](updating.md#from-050-or-older)）。請不要手動安裝它。
    - `Silverdash360-<version>.zip` 包含相同的檔案，供舊基本套件的 `install_updates` 指令碼使用。您不需要它。
    - `Silverdash360-Windows-<version>.zip` 是 PC 版的 Silverdash360：請參閱 [在 PC 上使用](pc.md)。

    不再需要 Digiex 的基本套件：zip 中已包含一切內容，其授權在 `LICENSE.md` 中，所含軟體的授權在 `THIRD-PARTY-NOTICES.md` 和 `licenses` 資料夾中。

## 2. 複製到主機 { #2-copy-it-to-the-console }

透過 FTP 或 USB 磁碟機，將 `Silverdash360` 資料夾複製到主機的硬碟，例如 `Hdd1:\Apps\Silverdash360`。

## 3. 啟動 { #3-start-it }

用您的檔案管理員或啟動器啟動該資料夾中的 `default.xex`。第一次啟動時會出現歡迎畫面，讓您進行幾項基本設定，例如隨 Silverdash360 啟動 FTP 伺服器（請參閱 [歡迎畫面](settings.md#welcome-screen)），並讀取主機上的每個套件；收藏很多時需要一兩分鐘。遊戲和應用程式會隨著讀取逐一出現，之後的啟動就很快。

Silverdash360 會將設定、讀取的收藏庫和下載的封面保存在 `default.xex` 旁邊的 `Data` 資料夾中。刪除 `Data` 就會從頭開始。

## 下一步 { #next }

- 只要您同意，新版本就會自行安裝：請參閱 [更新](updating.md)。
- 若要熟悉操作，請參閱 [基本操作](getting-around.md)。
- 如果有問題，請參閱 [疑難排解](troubleshooting.md)。
- 若要自行建置 Silverdash360，請參閱 [開發](development.md)。
