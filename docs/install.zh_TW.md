# 安裝

Silverdash360 分成兩部分：一個包含執行所需一切內容的基本套件，來自 [Digiex 上的 Silverdash360 討論串](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)；以及覆蓋在其上的最新更新檔案，來自 [GitHub](https://github.com/Digiex/Silverdash360/releases/latest)。

## 需要的東西

- **可執行自製程式的 Xbox 360**（RGH 或 JTAG）。Silverdash360 沒有為零售版主機簽署，因此無法在零售版主機上啟動。
- **將檔案複製到主機的方法**，例如 FTP 用戶端或 USB 磁碟機。

## 1. 下載基本套件

從 [Digiex 上的 Silverdash360 討論串](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 的第一篇文章下載基本套件，例如 `Silverdash360-0.5.0-console.zip`，然後解壓縮。其中有一個 `Silverdash360` 資料夾，包含 Silverdash360 所需的一切。

<a id="2-add-the-latest-update"></a>
## 2. 加入最新更新

基本套件不會隨每個版本更新，因此要將最新版本的檔案加入其中。在 `Silverdash360` 資料夾旁邊有兩個指令碼可以完成這件事：它們會從 GitHub 下載最新版本、檢查它，並將檔案放入資料夾：

- **Windows 10 或更新版本**：按兩下 `install_updates.cmd`。
- **macOS 12 或更新版本**：按兩下 `install_updates.command`。如果 macOS 表示無法檢查它是否含有惡意軟體，請按右鍵，選擇 **打開**，然後再選一次 **打開**；或在終端機中執行 `bash install_updates.command`。

當套件的執行階段不是原生映像所針對的版本時，它們會像主機本身的更新一樣，不放入原生映像。每當有更新的版本時，請在將資料夾複製到主機之前再執行一次。

或者手動進行：

1. 從 GitHub 下載 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 的 zip，例如 `Silverdash360-0.5.0.zip`。
2. 將其中的所有內容解壓縮到基本套件的 `Silverdash360` 資料夾中，取代原有的檔案。`LICENSE.md`、`INSTALL.txt` 和 `NativeImage.txt` 可以省略。

如果最新版本與基本套件的版本相同，就沒有東西需要加入。

## 3. 複製到主機

透過 FTP 或 USB 磁碟機，將 `Silverdash360` 資料夾複製到主機的硬碟，例如 `Hdd1:\Apps\Silverdash360`。

## 4. 啟動

用您的檔案管理員或啟動器啟動該資料夾中的 `default.xex`。第一次啟動時會出現歡迎畫面，讓您進行幾項基本設定，例如隨 Silverdash360 啟動 FTP 伺服器（請參閱 [歡迎畫面](settings.md#welcome-screen)），並讀取主機上的每個套件；收藏很多時需要一兩分鐘。遊戲和應用程式會隨著讀取逐一出現，之後的啟動就很快。

Silverdash360 會將設定、讀取的媒體庫和下載的封面保存在 `default.xex` 旁邊的 `Data` 資料夾中。刪除 `Data` 就會從頭開始。

## 下一步

- 只要您同意，新版本就會自行安裝：請參閱 [更新](updating.md)。
- 若要熟悉操作，請參閱 [基本操作](getting-around.md)。
- 若要自行建置 Silverdash360，或從它所執行的應用程式製作基本套件，請參閱 [開發](development.md)。
