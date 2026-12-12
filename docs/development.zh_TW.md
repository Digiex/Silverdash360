# 開發 { #development }

Silverdash360 是以 C# 和 XAML 為 Xbox 360 的 Silverlight 平台撰寫，並以 [Silverlight360](https://github.com/Digiex/Silverlight360) SDK 建置。

## 建置 { #building }

您需要 Silverlight360 所需的一切（請參閱其 [入門指南](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)），包括執行階段設定檔（請參閱 [執行階段](#the-runtime)）。首先，在複製存放庫後，於 PowerShell 中執行一次：

```powershell
.\tools\Configure.ps1
```

它會尋找 Silverlight360：`-Sdk <folder>`、`SILVERLIGHT360` 環境變數、上次的設定，或此存放庫旁邊的 `Silverlight360` 複本；都沒有時，它會提議將它複製到那裡（`-CloneSdk` 則不詢問）。接著它會執行 Silverlight360 本身的 `tools\Configure.ps1`，檢查 MSBuild、Silverlight 3 SDK 和執行階段設定檔，取得 XboxNGen 並尋找 xenia-edge（或提議下載它）；`-MsBuild`、`-Xenia`、`-DonorApp`、`-Tag`、`-DownloadXenia`、`-SkipXboxNGen` 和 `-NonInteractive` 會傳給它。然後它會下載 [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) 的版本（套件需要它才能使用 HTTPS），以其 SHA-256 檢查，並解壓縮到 `lib\Silverlight360.Https`（git 會忽略它）。最後它會檢查此存放庫其他工具需要的東西，這些全都是選用的，建置完全不需要：`tools\deploy.py`、`tools\screenshot.py` 和測試需要 Python 3.7 或更新版本，`tools\Release.ps1` 需要 GitHub CLI，文件需要 MkDocs。它找到的內容會寫入 `config.json`（git 會忽略它），因此其他工具不需要 `-Sdk`；`.\tools\Configure.ps1 -Show` 會將它印出。安裝了它回報缺少的東西後，或要更新 XboxNGen 時，請再執行一次。

然後：

```powershell
.\tools\Build.ps1 -Debug
```

每個組建都是以下兩種之一：

- `-Debug` 啟動時偵錯伺服器為開啟（請參閱下文），輸出到 `src\Silverdash360\bin\Debug\xbox\`。`tools\deploy.py`、`tools\Run.ps1` 和測試會使用它。
- `-Release` 啟動時偵錯伺服器為關閉，直到 設定 > **偵錯伺服器** 開啟它，輸出到 `src\Silverdash360\bin\Release\xbox\`。提供給他人的組建就是這種。`tools\Run.ps1 -Release` 會執行它。

兩者都會以 [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) 將 `Silverdash360.dll` 編譯為原生映像 `Silverdash360.ni.dll`（與 SDK 的 `Build-XboxApp.ps1` 預設的做法相同；請參閱其 [原生映像](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) 頁面），讓儀表板的程式碼以編譯後的形式執行，而不是透過執行階段的 IL 直譯器：在主機上，其效能測試的速度快了數十到數百倍。這會執行 `tools\Configure.ps1` 設定的 [xenia-edge](https://github.com/has207/xenia-edge)（提交 1198c6b 或更新版本）一分鐘左右，且在另一個 xenia-edge 執行時無法進行。`-NoNGen` 會在不製作映像的情況下建置，速度較快；該套件會以直譯方式執行。映像未經簽署，而 Silverdash360 執行的主機允許這樣做。

映像與製作它的 `Silverdash360.dll` 完全綁定：留在較新的 `Silverdash360.dll` 旁邊的舊映像，會讓執行階段在啟動時停止。組建一定會有相符的映像，或者完全沒有，而當 `tools\deploy.py`、`tools\Run.ps1 -Install` 和應用程式內的更新所放入的內容沒有映像時，它們會將已安裝的映像重新命名或刪除。載入映像時，設定中會列出 **XboxNGen**，這是 XboxNGen 的授權所要求的。

`-AppOnly` 只會將 Silverdash360 本身的檔案寫入 `bin\<Debug|Release>\app\`，不含執行階段，但包含原生映像。映像會先在整個套件中製作，該套件會留在 `bin\<Debug|Release>\xbox\` 中，且只適用於從與 SDK 設定檔相同的捐贈應用程式所製作的執行階段（Plex 的，與基本套件相同）；`-NoNGen` 會將它省略。`-Sdk` 可選擇 `Configure.ps1` 找到的 SDK 以外的其他 SDK，與 `SILVERLIGHT360` 環境變數的作用相同。

套件會以 SDK 執行階段設定檔來源的項目（預設為 Plex）的身分執行，因此啟動方式與該應用程式相同。偵錯伺服器在連接埠 4601 上接聽，沒有密碼，這就是 Release 組建將它關閉的原因：開啟它會讓網路上的任何人都能控制儀表板。

## 執行階段 { #the-runtime }

Silverdash360 在主機本身的應用程式所附帶的 Silverlight 平台上執行：執行階段（`default.xex`、`xcoreclr.dll`、`agcore.dll` 等）及其框架組件。它們屬於 Microsoft 和捐贈應用程式，因此 GitHub 上的版本只包含 Silverdash360 本身的檔案，使用者則從 [Digiex 討論串](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 的基本套件取得執行階段（請參閱 [安裝](install.md)）。若要建置 Silverdash360 或製作基本套件，請從已解壓縮的 Xbox 360 版 Plex 應用程式 0.0.0.7 版自行製作執行階段；[Silverlight360 入門指南](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) 說明了從哪裡取得以及如何解壓縮。在 Silverlight360 資料夾中的 PowerShell 執行：

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

執行階段就是它製作的 `runtime\plex-2015\package` 資料夾，只需製作一次，適用於 Silverdash360 的每個版本。建置會將它與 Silverdash360 的檔案放在一起；將版本 zip 中的檔案複製到該資料夾的副本上也一樣。套件的 `default.xex` 是平台的，經過修改以移除捐贈應用程式的項目，因此只能在可執行自製程式的主機上啟動。

## 版本 { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` 會製作 Silverdash360 本身檔案的 Release 組建（`Build.ps1 -Release -AppOnly`，即 SDK 的 `XboxAppOnly` 列出的檔案），將它們連同 `INSTALL.txt` 壓縮成 zip，並在 GitHub Releases 上發布，以上個版本之後的提交作為說明。zip 中沒有 `default.xex`、執行階段或框架組件，也沒有它們的映像：這些屬於 Microsoft 和捐贈應用程式，若其中有任何一個，指令碼就會停止，因此安裝的人要將它覆蓋在基本套件或自己的執行階段設定檔上。

zip 中也一定會有其 `Silverdash360.dll` 的原生映像（由建置在整個 Release 套件中製作），以及 `NativeImage.txt`，即製作映像時所針對的執行階段：執行階段的每個原生映像和 `xcoreclr.dll`，以及各自的大小。基本套件的執行階段就是這個（Plex 的）。應用程式內的更新只有在儀表板資料夾中的檔案與記錄相符時，才會安裝映像；否則會將映像省略，儀表板會以直譯方式執行。`INSTALL.txt` 會說明在其他執行階段上要手動將它省略。

每個版本的版本號碼都比上一個高，並標記為 `v<version>`。當 `Silverdash360.csproj` 中的 `Silverdash360Version` 高於上一個版本時，就使用它，因此可以手動設定次要或主要版本；否則指令碼會將上一個版本的修補編號加一（或加在 `-Bump Minor` 或 `-Bump Major` 指定的部分）。新版本會提交到專案檔並推送該提交，讓版本從它建置和標記；在此之前的所有內容都必須已提交並推送。版本的標題包含設定中顯示的組建編號。指令碼需要已登入的 GitHub CLI (`gh`)。`-DryRun` 會顯示版本、建置 zip 並顯示說明，但不會提交、推送或發布。`-Highlight 'Huge performance improvements'` 會在說明頂端、提交的上方加入幾行文字；更新畫面會顯示說明的前幾行。`-NotesFile <file>` 會使用為儀表板使用者撰寫的 Markdown 說明檔，而不是提交；更新畫面會以純文字顯示其前 12 行，因此請將最重要的內容放在最前面，每項一行。

`.\tools\Release.ps1 -Console` 會製作 [Digiex 討論串](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 提供的基本套件，不會發布任何版本：整個 Release 套件，包括執行階段，放在一個 `Silverdash360` 資料夾中（`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`），用來複製到主機。它包含捐贈應用程式和 Microsoft 的檔案，因此發布在 Digiex 上，而不是 GitHub 上。在資料夾旁邊有 `install_updates.cmd` 和 `install_updates.command` (`tools\package`)，它們會下載最新的 GitHub 版本，並像儀表板本身的更新一樣將其檔案放入資料夾：以 GitHub 的 SHA-256 檢查，不含 `INSTALL.txt`，並且在執行階段與 `NativeImage.txt` 所列的不同時不放入原生映像。

## 文件 { #the-documentation }

這個網站就是 `docs` 資料夾，以 [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) 建置。推送到 `master` 且變更了它時，會將它發布到 GitHub Pages (`.github/workflows/docs.yml`)。若要預覽：

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## 偵錯伺服器和測試 { #debug-server-and-tests }

偵錯伺服器開啟時（Debug 組建從啟動起就開啟；Release 組建則在 設定 > **偵錯伺服器** 開啟它之後），它會在 TCP 連接埠 4601 上接受命令，每個命令一行，並以一行 JSON 回應：收藏庫的內容、直接呼叫的主機函式、記憶體、記錄、畫面上的內容、按鈕按壓、畫面播放速率，以及儀表板本身工作的效能測試。設定中會顯示其位址。此設定會被保存，因此部署在已開啟它的組建上的新組建，啟動時也會開啟它；它沒有密碼，因此開啟時網路上的任何人都能控制儀表板。

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

第一個會對主機執行 API、功能和效能測試，並可與先前的執行比較效能；第二個是用來輸入命令的殼層。命令、通訊協定和新增測試的方法，請參閱 [tests/README.md](../tests/README.md)。

若要透過儀表板本身的 FTP 伺服器和偵錯伺服器，將新組建放到主機上並啟動它：

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

它會找出儀表板的執行位置（否則為 `/Hdd1/Apps/Silverdash360`），只上傳有變更的檔案，透過暫存資料夾啟動新組建，以免覆寫執行中的檔案，檢查它是否已啟動，然後執行 `--` 之後指定的測試。請參閱 [Deploying a build](../tests/README.md#deploying-a-build)。

## 在 xenia-edge 中執行 { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` 會為 xenia 提供專屬的內容資料夾，讓儀表板可以在一組已知的套件上試用，而不影響 xenia 自己的內容（請參閱 [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)）。儀表板需要下列 XAM 函式，xenia-edge 目前還沒有；它們位於 `pr-dashboard-content` 分支，準備向 xenia-edge 提出。

| 函式 | 儀表板的用途 |
|---|---|
| `XamContentAggregateCreateEnumerator` | 每個項目的每個套件，與主機的設定畫面列出的相同 |
| `XamContentGetMetaDataInternal` | 套件標頭中的名稱、說明和圖片 |
| `XamContentLaunchImageInternalEx` | 啟動套件 |

xenia 的硬碟只有其 `Content` 資料夾，因此從 `bin\Debug\xbox` 執行的組建無法儲存其收藏庫、圖片或記錄。若要讓它儲存，請將它安裝在內容資料夾下：`-Install` 會將組建複製到 `<ContentRoot>\Silverdash360` 並從那裡執行，儀表板會發現自己位於 `/Hdd1/Content/Silverdash360`，並將資料保存在旁邊的 `Data` 中。`-Fresh` 會先刪除那個 `Data`，就像全新安裝一樣。

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### 文件的螢幕擷取畫面 { #screenshots-for-the-docs }

`tools/docs_screenshots.py` 會從執行中的儀表板擷取文件的螢幕擷取畫面；`tools/Screenshots.ps1` 會在 xenia 中進行，一次一種語言，就像主機設為該語言和使用該語言的國家一樣，並使用測試收藏庫的項目：

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

英文的是 `docs/images/<name>.webp`，其他語言的是 `<name>.<language>.webp`，由該語言的文件頁面顯示（[翻譯文件](translating.md#translating-the-docs)）。

### 測試收藏庫 { #the-test-library }

為了在安裝內容很少的地方（例如 xenia）以任意大小的收藏庫試用 UI，Debug 組建提供測試收藏庫：為真實項目虛構的套件，與主機本身的套件一起列出。排列、篩選、搜尋、儲存和項目頁面會將它們當作真實的套件，其封面和詳細資料也會依 Title ID 從 x360db 和 xdb 取得，與任何項目相同。它們並不存在於任何磁碟機上，因此啟動其中一個只會說明它在測試收藏庫中，而且它們不會保存在收藏庫快取中。

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary`（或偵錯伺服器的 `library.test`，在主機上也可使用）接受每種類型的項目數量：Xbox 360 遊戲、Arcade、獨立製作和 XNA、Xbox 第一代遊戲和應用程式，這裡每種最多 50 個，或 `all` 表示全部，約 7,000 個，或 `off`。`library.test` 會立即重新讀取收藏庫。在 xenia 中，每種類型請保持在 300 個左右：超過時，xenia 會在讀取收藏庫期間以 "Overflowed stackpoints" 停止，主機則不會（主機上每種類型顯示 1,000 個，約 3,800 個項目，與其本身的項目並列）。前 12 款遊戲各有一個附加功能、一個遊戲更新和一個存檔，供項目頁面的內容使用。它們位於專屬的儲存裝置上，即排列選項中的 **測試收藏庫**。

這些項目位於 `tests/library/TestLibrary.tsv`，由 `tools/test_library.py` 製作：Xbox 360 遊戲來自 x360db 的 `games.json`，Xbox 第一代遊戲來自 xdb，應用程式則來自已解壓縮的應用程式傾印（`--apps <folder>`，每個應用程式的資料夾及其 `default.xex`，以 xextool 讀取）。再執行一次即可更新這些項目。

若要在啟動時登入設定檔，請在 `-ExtraArgs` 中傳入 `--logged_profile_slot_0_xuid=<offline XUID>`；xenia 會將收到的旗標保存在其設定中，因此要清除那一行，才能再次以沒有人登入的狀態啟動。儀表板執行時的登入和登出，使用 xenia 的 Profile 選單。

儀表板會將它所做的事以 `(DbgPrint) [Silverdash] ...` 寫入 xenia 的記錄。若要使用 FTP 伺服器，請以 `--systemlink_transport=off` 執行（例如 `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`）：否則 xenia 的 System Link 模擬會承載儀表板的通訊端，PC 上就不會有任何東西在接聽。xenia 會將連接埠 21 移到 10021，而那裡的硬碟只有其 `Content` 資料夾。

## 運作方式 { #how-it-works }

一切都是 C#。主機本身的函式透過依序數的 `DllImport` 呼叫，結構以固定的大端序緩衝區傳遞：`NativeBuffer` 和 `BigEndian`，來自 Silverlight360 的通用程式庫 Silverlight360.Common（[其文件](https://digiex.github.io/Silverlight360/common-library/)），SDK 的建置會參考它，並將它與其自己的原生映像一起封裝在 `Silverdash360.dll` 旁邊。

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

收藏庫的讀取方式與主機的設定畫面相同：

1. **內容**：對每個項目使用 `XamContentAggregateCreateEnumerator`，分別針對共用內容和已登入的設定檔，傳回 0x200 位元組的 `XCONTENT_DATA_INTERNAL` 記錄：第一次啟動或完整重新整理時讀取所有類型，否則只讀取會啟動遊戲和應用程式的類型（請參閱下文）。
2. **中繼資料**：對每個套件使用 `XamContentGetMetaDataInternal`，取得名稱、說明、發行商、版本、大小和縮圖。
3. **設定檔**：`XamUserGetSigninInfo`、用於玩家卡的 `XamUserReadProfileSettings`、`XamUserCreateTitlesPlayedEnumerator` 和 `XamUserCreateAchievementEnumerator`，以及用於遊戲圖示和玩家圖示的 `XamReadTile`。
4. **啟動**：在確認套件沒有部分下載或損毀後，以套件的記錄呼叫 `XamContentLaunchImageInternalEx`。來自 Apps 或 Games 資料夾的執行檔，以 `XamLoaderLaunchTitleEx` 和旗標 0 啟動，並以其資料夾作為 D: 磁碟機。
5. **FTP**：主機的 Winsock（`Socket`: `Services/NetSockets.cs`）在專屬的執行緒上執行，並在磁碟機的裝置路徑上使用核心的檔案呼叫。

`LibraryCache` 會將記錄和標頭中繼資料保存在儀表板安裝資料夾的 `Data` 資料夾中：主機的套件以及 Apps 和 Games 的執行檔，不論誰登入都相同，保存在 `library.bin` 中；每個設定檔自己的套件（其存檔和主題）則保存在 `Profiles\<offline XUID>.bin` 中。只要設定檔的列舉找到了某個套件，它就屬於該設定檔，不論其記錄中的 XUID 為何。啟動時會先顯示已儲存的收藏庫，即主機的套件加上已登入設定檔的套件。接著只重新列出會啟動遊戲和應用程式的類型，以及光碟安裝和主題：在主機上，每列出一種類型就要花費超過 2 秒，不論它有多少套件，另外每個套件約 16 毫秒，而這些類型的套件只佔數千個中的幾百個。這九種類型會同時列出，每種一個執行緒，因為主機的列舉可以重疊：依序進行要 25 秒，同時進行只要 13 秒（偵錯伺服器的 `library.types` 會為兩者計時）。附加功能、存檔、虛擬人偶項目、影片等則維持已儲存的狀態；項目的頁面會重新列出該項目的套件（包含應用程式的附加功能，例如 Air Band，會保留在其中找到的內容），而設定中的 **重新整理收藏庫** 會列出所有內容。只有檔案中沒有記錄的套件才會讀取其標頭。沒有人登入時，只會顯示主機的套件。從指南登入或登出設定檔時，只會變更設定檔的部分：讀取新設定檔的檔案和列舉，重新建立它和舊設定檔涉及的項目（只有遊玩統計和存檔變更時則複製），主機的套件則保持不變。在重新整理期間登入，會暫停重新整理，直到顯示設定檔為止。偵錯伺服器的 `library.profile` 會逐步為該過程計時，並與完整建立的結果比對。讀取收藏庫、圖片和 Marketplace 會在使用者移動時暫停 (`UiIdle`)，而儲存時會先寫入新檔案再取代舊檔案，因此在中途啟動遊戲也不會遺失資料。

**主題**：使用中的主題會依設定檔保存在 `Data\CurrentTheme\<offline XUID>` 中：其桌布和從第一張桌布算出的色彩，並以 `theme.txt` 指出主題的名稱（`package:<title>/<file>` 或 `builtin:<n>`）。啟動時只會讀取設定檔的主題選擇；當它指向保存的主題時，桌布和色彩會從那裡取得，不必掛載套件或重新取樣桌布。主題檔案不會變更，因此只需比對名稱。內建主題的清單只有在主題選擇器需要時，才會從 DashPack（主機上為 `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`）讀取。在 Xbox 設定畫面中製作的圖片主題，會以原始像素而不是 JPEG 保存其桌布：` RGB`、以大端序字組表示的寬度和高度，然後是逐列的紅、綠、藍位元組；`WallpaperImage` 會在背景將它們轉換為 `WriteableBitmap` 的像素。選擇的主題也是每個設定檔各自的，沒有人登入時也有自己的，保存在 `Data\ThemeChoice\<offline XUID or Nobody>.txt` 中；沒有選擇的設定檔會跟隨 Xbox 設定畫面的主題，而沒有人登入時則是 Silverdash 本身的外觀。編輯器中的主題依設定檔保存在 `Data\CustomTheme` 中，為所有人儲存的則保存在 `Data\SavedThemes` 中。

**媒體**：平台的播放器只能從 URI 播放，因此儀表板會在主機本身透過 HTTP 將磁碟機上的檔案提供給它（連接埠 4602，每個 URL 中都有每次啟動時產生的金鑰）。媒體伺服器的檔案也會經過同一個伺服器，因為播放器不會從其他機器播放。媒體伺服器以 SSDP 搜尋找到，並透過其 ContentDirectory 瀏覽；`tests/dlna_server.py` 是一個用來試用的小型伺服器。

**圖片** (`Services/MarketplaceArt.cs`)：封面、背景、橫幅和圖示優先來自 [x360db](https://github.com/xenia-manager/x360db)，即其在 GitHub Pages 上的副本（`titles/<title ID>/artwork/`；Xbox 第一代遊戲的圖片位於其 Xbox Originals 版本之下，與 Marketplace 相同），保存為 `Data\Art\<title ID>\x360db-<file>`，用於尚未保存來自 Marketplace 版本的內容（已保存的 Marketplace 圖片會保留）。x360db 沒有的 Xbox 第一代遊戲封面來自 [xdb](https://github.com/xemu-project/xdb)，即其封面的 256 x 365 縮圖（`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`，因此 4D530002 是 `MS/002`），使用遊戲本身的 ID，保存為 `xdb-boxartlg.jpg`；兩者都沒有時，以及螢幕擷取畫面，則來自 Xbox Marketplace（`download.xbox.com` 和目錄，透過 HTTP）。項目的詳細資料（其名稱、說明、類型、開發商、發行商和發行日期）也來自 x360db 的 `info.json`，保存為 `x360db-info.json`，只有 x360db 沒有的項目才來自目錄。GitHub 只提供 HTTPS。平台的 `HttpWebRequest` 支援 HTTPS，但只能使用主機舊有的憑證授權單位（目前可連到 `api.github.com` 和 GitHub Pages，但連不到 `github.com` 或 `example.com`），而且只能在 UI 執行緒上使用，因此改為透過 [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https)：以 Mbed TLS 為基礎、支援 TLS 1.2 和 1.3 的 libcurl，以 `https360.dll` 的形式與 `cacert.pem`（Mozilla 的根憑證）一起放在 `default.xex` 旁邊，透過專案參考的 `Silverlight360.Https.dll` 中的 `HttpsClient` 呼叫。應用程式以 16 MB 的堆積啟動它 (`App.xaml.cs`)，而不是程式庫的 96 MB。`tools\Configure.ps1` 會從其 GitHub 版本下載它們，以其 SHA-256 檢查，放入 `lib/Silverlight360.Https`（git 會忽略它）；較新的版本只需變更那裡的 `$httpsVersion` 和 `$httpsSha256`。它載入於 0x8D000000，這是主機上 Silverlight 應用程式處理序中空閒的基底位址。來源沒有的檔案會留下 `.missing` 標記，7 天後再次查詢，而無法連線的來源會暫停 2 分鐘，不會拖慢另一個來源。偵錯伺服器的 `net.https <url>` 會透過 Silverlight360.Https 發出要求。`net.dropin` 會為 `https://` 註冊 Silverlight360.Https 的替代元件 (`HttpsRequestCreator`)，直到儀表板重新啟動，讓 `net.fetch`（`HttpWebRequest`）和 `net.webclient`（`WebClient` GET，有內容時則為 POST）透過它進行；儀表板本身不會註冊它。

**系統設定** (`Services/ConsoleSettings.cs`)：以 Xbox 設定畫面的主機設定（dash 2.0.17559）的方式讀取和寫入：透過 `ExGetXConfigSetting`/`ExSetXConfigSetting` 存取 XConfig 設定（使用者類別 3、Xbox 類別 7）、視訊驅動程式的選項 (`VdSetOption`)、`XAudioSetSpeakerConfig`、`XamSetCountry`、`NtSetSystemTime`、`XamSetConsoleFriendlyName`，以及用於遙控器的系統控制器。網路設定（`Services/NetworkSettings.cs`、`Native/XNet.cs`）透過 xam 的網路組態（`XnpLoadConfigParams`/`XnpSaveConfigParams`，然後是 `XnpConfig`；xam 將它以加密形式保存在 XConfig 類別 5 中）以及無線網路卡的選項（`XNetGetOpt`/`XNetSetOpt`）進行；網路統計資料以主機的通訊端進行測量，即對 `x1ds.xboxlive.com:3074` 的 UDP 回應、對 `networktest.xboxlive.com` 的上傳，以及從 `speedtest.xboxlive.com` 的 HTTP 下載，與 Xbox 設定畫面相同。系統資訊 (`Services/SystemInfo.cs`) 以 `XeKeysGetKey`/`XeKeysGetConsoleID` 讀取序號和主機 ID，從核心的匯出讀取其版本，並以 Xbox 設定畫面的方式組成客服代碼，但 E 和 P 除外：應用程式呼叫 `XamPackageManagerGetAuthoritativeManifestVersion` 時會讓主機當機，因此省略這兩個代碼。對於 HDMI 或 DVI 顯示器，解析度清單會加入 `VdEnumerateVideoModes` 提供的模式，但它會回呼受控程式碼，而主機的執行階段拒絕這樣做（xenia 的顯示器根本走不到這一步）；因此改為顯示 HDTV 清單。解析度會以 `VdSetDisplayModeOverride` 記錄，供顯示器下次啟動時使用。其清單，即 83 個時區、42 個地區設定和語言清單，位於 `ConsoleSettingsTables.cs` 中。Xbox 設定畫面會重設自己的顯示來套用視訊設定；Silverdash360 則改為重新啟動，而對於解析度，會將舊的解析度保存在 `Data\display-trial.txt` 中，除非在 10 秒內確認以新解析度啟動，否則就恢復舊的解析度。從設定頁面重新啟動時，它會經由設定區段和系統設定 (`Data\settings-return.txt`) 回到該頁面，因此 B 會沿原路返回。系統控制器的設定命令（遙控的 0x95）不使用回覆緩衝區：`HalSendSMCMessage` 會在佔用核心的情況下等待回覆，而這些命令不會傳送回覆。偵錯伺服器的 `xconfig.get <category> <setting> <size>` 和 `xconfig.av` 會讀取它們。

**更新**：最新版本是在背景執行緒上，透過 Silverlight360.Https（請參閱 **圖片**）以 HTTPS 從 GitHub 的 API 取得，zip 則從版本的下載位置取得，並跟隨其重新導向到 GitHub 的檔案儲存空間。0.1.4 和更早的版本透過平台的 `HttpWebRequest` 取得，它能以主機本身的憑證授權單位連到 GitHub 的 API；如果 GitHub 的憑證改用主機不認得的授權單位，Silverlight360.Https 仍能讓更新正常運作。zip 會以版本的大小和 SHA-256 檢查，其檔案以 `.new` 的名稱寫在儀表板的檔案旁邊，每個執行中的檔案重新命名為 `.old`（系統允許對使用中的檔案這樣做），再將新檔案放到其位置；失敗時會將舊檔案放回。版本的原生映像只有在其 `NativeImage.txt` 記錄的執行階段上才會放入；沒有映像時，更新也會將已安裝的 `Silverdash360.ni.dll` 重新命名為 `.old`，儀表板會以直譯方式執行。儀表板會重新啟動，下次啟動時會刪除 `.old` 檔案。Debug 組建不會自行檢查更新；偵錯伺服器的 `update.check`、`update.verify` 和 `update.install` 可用來測試。

## 擴充 { #extending-it }

- **新的中樞區段**：實作 `IDashboardModule`（或衍生自 `DashboardModule`）並將它加入 `ModuleRegistry`，或在顯示中樞之前呼叫 `ModuleRegistry.Register`。區段要提供檢視、標題、順序和按鈕說明，並以 `ForwardEdges` 將方向鍵的左右邊緣交給中樞。
- **新的基本設定**：將 `BasicSetting` 加入 `BasicSettings.All`，並將 `Since` 設為比最新的高一。設定會列出它，而歡迎畫面會在帶來它的更新之後開啟一次，並將它標示為新。
- **區分更多應用程式和遊戲**：將 `ITitleClassifier` 加入 `Library.Classifiers`。分類器會依序詢問，第一個答案為準。
- **其他內容來源**：實作 `IContentSource`，例如列出網路共用上的套件，並將它傳給 `Library`。
- **新的項目檢視**：`TileGrid` 接受任何 `ITileTemplate`。`RowTemplate` 會從 `RowData` 描述製作列，而 `CoverTileTemplate` 會製作封面。
