# 開發 { #development }

Silverdash360 是以 .NET 10 和 Avalonia 為基礎的 C# 和 XAML，並以 [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) 為 Xbox 360 建置。

## 建置 { #building }

您需要 Windows、[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) 和 Xbox360ADK。請將 Xbox360ADK 放在此存放庫旁邊名為 `Xbox360ADK` 的資料夾中，或放在任何位置，並以 `ADK360` 環境變數指明其資料夾。套件組 [版本頁面](https://github.com/Digiex/Xbox360ADK/releases) 上的 zip 已包含建置好的主機執行階段；如果是複製其存放庫，則需要 [從原始碼建置](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md) 執行階段。預先編譯還需要 [xenia-edge](https://github.com/has207/xenia-edge)，只需在套件組的資料夾中以 PowerShell 告訴套件組一次它的位置：

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

然後，在同一個資料夾中：

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

套件位於 `src\Silverdash360\bin\Release\xbox\`：Silverdash360 執行所需的一切都在其中，因此只需將該資料夾複製到主機上，並啟動其中的 `default.xex`。

- `-Aot` 會預先將程式碼編譯為原生映像，即 `.ni.dll` 檔案。編譯器是主機本身的，因此它在 xenia 中執行，或以 `-CompileOn Devkit` 在開發機上執行。`aot-assemblies.txt` 列出要編譯的組件，`app.aotprofile` 則列出方法。請參閱套件組的 [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) 頁面。
- 不使用它時，建置更快，也不需要 xenia，但主機會在執行時才編譯程式碼：Silverdash360 這樣啟動需要 18 秒，而預先編譯後約為 5 秒。
- 偵錯伺服器預設關閉，直到在 設定 > **偵錯伺服器** 開啟它。在 `default.xex` 旁邊放一個名為 `debug-server` 的檔案，只要檔案還在，每次執行都會開啟它，供測試使用。它沒有密碼，因此給其他人的組建中不要包含這個檔案。

PC 版本是一個獨立的專案：請參閱 [在 PC 上使用](pc.md#building-it)。[AVALONIA.md](../AVALONIA.md) 記錄了主機版本的由來和測量結果，[PLUGINS.md](../PLUGINS.md) 則介紹如何製作外掛程式和儀表板樣式。

## 發行 { #releasing }

1. 以即將發行的組建在主機上執行測試 (`tests/run_tests.py`)，包括零售版主機，並且全部通過。
2. `docs` 及其圖片符合新版本的行為，並且專案檔中的 `Silverdash360Version` 是新版本。提交。
3. `AutoUpdate.zip` 來自 `silverlight-autoupdate` 分支（請參閱其 `AUTOUPDATE.md`），是 Silverlight 的最後一個版本，會將 0.5.0 或更早版本的主機移轉到這個版本；每次發行中它都相同。
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` 會將各個 zip 建置到 `dist` 中並進行檢查：所有內容都已提交、版本高於上次發行的版本、套件來自這次提交、原生映像和授權都在其中，並且沒有留下任何測試內容。`-Trial` 會將發現的問題改為警告，用於只留在您自己 PC 上的 zip。`.\tools\Release-Windows.ps1` 會以相同的檢查建置 PC 版的 `Silverdash360-Windows-<version>.zip`（64 位元 Windows，自帶 .NET，並以 `files.txt` 列出每個檔案）；PC 版的更新程式只接受這一個。
5. 填寫 `dist\release-notes.md`。0.5.0 的更新畫面會以純文字顯示前 12 行，因此要先寫更新如何進行。
6. 執行更新測試，每次發行都必須通過它：`.\tools\Test-ReleaseUpdate.ps1 -Console <address>`。對於 `dist` 中的 Xbox 360 zip 和 Windows zip，它會讓上次發行的版本自行更新到新版本，再讓新版本自行更新到更高的版本（同一次提交重新建置為 999.0.0），兩者都透過各自的更新程式，從 PC 上一個像 GitHub 那樣回應的伺服器進行更新。Windows zip 在 PC 上測試，不顯示視窗；Xbox 360 zip 在一台正在執行儀表板並已開啟偵錯伺服器的主機上測試，使用測試專用的資料夾 (`-Folder`)。通過的結果會連同每個 zip 的 SHA-256 一起寫入 `dist\Silverdash360-<version>-update-test.json`，因此重新建置的 zip 需要重新測試。詳細資訊請參閱 `tests/README.md`。
7. 為提交加上 `v<version>` 標籤，推送標籤，並以 `.\tools\Publish-Release.ps1` 發布：一個預先發行版本，附上四個 zip 及其 `.sha256` 檔案。除非兩個 zip 都以目前的狀態通過了更新測試，否則它什麼都不會發布（`-Check` 只做檢查）。檢查依名稱排序時 `AutoUpdate.zip` 是否排在第一個：0.5.0 會使用它遇到的第一個 zip。
8. 在提供給所有儀表板之前，先以 GitHub 上的實際檔案試用：在主機上執行 `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>`（0.5.2 上為 `update.url`，請參閱 `AUTOUPDATE.md`）。然後將它設為最新版本：`gh release edit v<version> --prerelease=false --latest`。請保留 `Silverdash360-<version>-build.txt`：其中記錄了建置此版本所用的提交和執行階段。

## 文件 { #the-documentation }

這個網站就是 `docs` 資料夾，以 [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) 建置。推送到 `master` 且變更了它時，會將它發布到 GitHub Pages (`.github/workflows/docs.yml`)。若要預覽：

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## 偵錯伺服器和測試 { #debug-server-and-tests }

偵錯伺服器開啟時（在 設定 > **偵錯伺服器** 開啟它之後；如果 `default.xex` 旁邊有 `debug-server` 檔案，則從啟動起就開啟），它會在 TCP 連接埠 4601 上接受命令，每個命令一行，並以一行 JSON 回應：收藏庫的內容、直接呼叫的主機函式、記憶體、記錄、畫面上的內容、按鈕按壓、畫面播放速率，以及儀表板本身工作的效能測試。設定中會顯示其位址。此設定會被保存，因此部署在已開啟它的組建上的新組建，啟動時也會開啟它；它沒有密碼，因此開啟時網路上的任何人都能控制儀表板。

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

完成建置後，在套件組的資料夾中執行：

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

它會在儀表板寫入記錄時隨即顯示，並在指定的秒數後停止 xenia。儀表板讀取套件時使用的主機函式，在較舊版本的 xenia-edge 中並不存在，因此請使用最新版本。在那裡，系統設定無法讀取主機的設定。

xenia 會為它啟動的項目提供專屬的磁碟機，因此儀表板無法得知自己從哪裡執行，而 xenia 的硬碟只有其 `Content` 資料夾。若要讓它保存設定、收藏庫和圖片，請將套件複製到 xenia 內容資料夾中的 `Content\Silverdash360`，並從那裡執行：儀表板會發現自己位於 `/Hdd1/Content/Silverdash360`，並將資料保存在旁邊的 `Data` 中。刪除 `Data` 即可像全新安裝一樣啟動。

### 文件的螢幕擷取畫面 { #screenshots-for-the-docs }

`tools/docs_screenshots.py` 會從主機上或 xenia 中執行且已開啟偵錯伺服器的儀表板擷取文件的螢幕擷取畫面，一次一種語言。`--test-library` 會為此以測試收藏庫的項目填滿排列：

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

英文的是 `docs/images/<name>.webp`，其他語言的是 `<name>.<language>.webp`，由該語言的文件頁面顯示（[翻譯文件](translating.md#translating-the-docs)）。

### 測試收藏庫 { #the-test-library }

為了在安裝內容很少的地方（例如 xenia）以任意大小的收藏庫試用 UI，這裡提供測試收藏庫：為真實項目虛構的套件，與主機本身的套件一起列出。排列、篩選、搜尋、儲存和項目頁面會將它們當作真實的套件，其封面和詳細資料也會依 Title ID 從 x360db 和 xdb 取得，與任何項目相同。它們並不存在於任何磁碟機上，因此啟動其中一個只會說明它在測試收藏庫中，而且它們不會保存在收藏庫快取中。

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

它需要將 `tests/library/TestLibrary.tsv` 複製到 `default.xex` 旁邊，因為套件中沒有這個檔案。偵錯伺服器的 `library.test` 接受每種類型的項目數量：Xbox 360 遊戲、Arcade、獨立製作和 XNA、Xbox 第一代遊戲和應用程式，這裡每種最多 50 個，或 `all` 表示全部，約 7,000 個，或 `off`。`library.test` 會立即重新讀取收藏庫。在 xenia 中，每種類型請保持在 300 個左右：超過時，xenia 會在讀取收藏庫期間以 "Overflowed stackpoints" 停止，主機則不會（主機上每種類型顯示 1,000 個，約 3,800 個項目，與其本身的項目並列）。前 12 款遊戲各有一個附加功能、一個遊戲更新和一個存檔，供項目頁面的內容使用。它們位於專屬的儲存裝置上，即排列選項中的 **測試收藏庫**。

這些項目位於 `tests/library/TestLibrary.tsv`，由 `tools/test_library.py` 製作：Xbox 360 遊戲來自 x360db 的 `games.json`，Xbox 第一代遊戲來自 xdb，應用程式則來自已解壓縮的應用程式傾印（`--apps <folder>`，每個應用程式的資料夾及其 `default.xex`，以 xextool 讀取）。再執行一次即可更新這些項目。

若要在啟動時登入設定檔，請以 `--logged_profile_slot_0_xuid=<offline XUID>` 啟動 xenia；xenia 會將收到的旗標保存在其設定中，因此要清除那一行，才能再次以沒有人登入的狀態啟動。儀表板執行時的登入和登出，使用 xenia 的 Profile 選單。

若要使用偵錯伺服器和 FTP 伺服器，請以 `--systemlink_transport=off` 啟動 xenia（如果它有這個選項）：否則 xenia 的 System Link 模擬會承載儀表板的通訊端，PC 上就不會有任何東西在接聽。xenia 會將連接埠 21 移到 10021，而那裡的硬碟只有其 `Content` 資料夾。

## 運作方式 { #how-it-works }

一切都是 C#。主機本身的函式透過依序數的 `DllImport` 呼叫，結構以固定的大端序緩衝區傳遞：`Common/` 中的 `NativeBuffer` 和 `BigEndian`。主機上任何應用程式都通用的部分，即畫面、控制器、指南、圖磚格線、螢幕小鍵盤和媒體播放器，則來自 Xbox360ADK。

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

收藏庫的讀取方式與主機的設定畫面相同：

1. **內容**：對每個項目使用 `XamContentAggregateCreateEnumerator`，分別針對共用內容和已登入的設定檔，傳回 0x200 位元組的 `XCONTENT_DATA_INTERNAL` 記錄：第一次啟動或完整重新整理時讀取所有類型，否則只讀取會啟動遊戲和應用程式的類型（請參閱下文）。
2. **中繼資料**：對每個套件使用 `XamContentGetMetaDataInternal`，取得名稱、說明、發行商、版本、大小和縮圖。
3. **設定檔**：`XamUserGetSigninInfo`、用於玩家卡的 `XamUserReadProfileSettings`、`XamUserCreateTitlesPlayedEnumerator` 和 `XamUserCreateAchievementEnumerator`，以及用於遊戲圖示和玩家圖示的 `XamReadTile`。
4. **啟動**：在確認套件沒有部分下載或損毀後，以套件的記錄呼叫 `XamContentLaunchImageInternalEx`。來自 Apps 或 Games 資料夾的執行檔，以 `XamLoaderLaunchTitleEx` 和旗標 0 啟動，並以其資料夾作為 D: 磁碟機。
5. **FTP**：在專屬的執行緒上使用 .NET 的封鎖式 `Socket`（`Services/NetSockets.cs`，經由 xsdk 在主機 Winsock 上的通訊端），每次等待都是最多 250 毫秒的 `Poll`，因此關閉通訊端就能讓它停止；並在磁碟機的裝置路徑上使用核心的檔案呼叫。

`LibraryCache` 會將記錄和標頭中繼資料保存在儀表板安裝資料夾的 `Data` 資料夾中：主機的套件以及 Apps 和 Games 的執行檔，不論誰登入都相同，保存在 `library.bin` 中；每個設定檔自己的套件（其存檔和主題）則保存在 `Profiles\<offline XUID>.bin` 中。只要設定檔的列舉找到了某個套件，它就屬於該設定檔，不論其記錄中的 XUID 為何。啟動時會先顯示已儲存的收藏庫，即主機的套件加上已登入設定檔的套件。接著只重新列出會啟動遊戲和應用程式的類型，以及光碟安裝和主題：在主機上，每列出一種類型就要花費超過 2 秒，不論它有多少套件，另外每個套件約 16 毫秒，而這些類型的套件只佔數千個中的幾百個。這九種類型會同時列出，每種一個執行緒，因為主機的列舉可以重疊：依序進行要 25 秒，同時進行只要 13 秒（偵錯伺服器的 `library.types` 會為兩者計時）。附加功能、存檔、虛擬人偶項目、影片等則維持已儲存的狀態；項目的頁面會重新列出該項目的套件（包含應用程式的附加功能，例如 Air Band，會保留在其中找到的內容），而設定中的 **重新整理收藏庫** 會列出所有內容。只有檔案中沒有記錄的套件才會讀取其標頭。沒有人登入時，只會顯示主機的套件。從指南登入或登出設定檔時，只會變更設定檔的部分：讀取新設定檔的檔案和列舉，重新建立它和舊設定檔涉及的項目（只有遊玩統計和存檔變更時則複製），主機的套件則保持不變。在重新整理期間登入，會暫停重新整理，直到顯示設定檔為止。偵錯伺服器的 `library.profile` 會逐步為該過程計時，並與完整建立的結果比對。讀取收藏庫、圖片和 Marketplace 會在使用者移動時暫停 (`UiIdle`)，而儲存時會先寫入新檔案再取代舊檔案，因此在中途啟動遊戲也不會遺失資料。

**主題**：使用中的主題會依設定檔保存在 `Data\CurrentTheme\<offline XUID>` 中：其桌布和從第一張桌布算出的色彩，並以 `theme.txt` 指出主題的名稱（`package:<title>/<file>` 或 `builtin:<n>`）。啟動時只會讀取設定檔的主題選擇；當它指向保存的主題時，桌布和色彩會從那裡取得，不必掛載套件或重新取樣桌布。主題檔案不會變更，因此只需比對名稱。內建主題的清單只有在主題選擇器需要時，才會從 DashPack（主機上為 `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`）讀取。在 Xbox 設定畫面中製作的圖片主題，會以原始像素而不是 JPEG 保存其桌布：` RGB`、以大端序字組表示的寬度和高度，然後是逐列的紅、綠、藍位元組；`WallpaperImage` 會在背景將它們轉換為 `WriteableBitmap` 的像素。選擇的主題也是每個設定檔各自的，沒有人登入時也有自己的，保存在 `Data\ThemeChoice\<offline XUID or Nobody>.txt` 中；沒有選擇的設定檔會跟隨 Xbox 設定畫面的主題，而沒有人登入時則是 Silverdash 本身的外觀。編輯器中的主題依設定檔保存在 `Data\CustomTheme` 中，為所有人儲存的則保存在 `Data\SavedThemes` 中。

**媒體**：音樂和影片透過套件組的 `MediaPlayer`（FFmpeg，位於 `adkmedia.dll`，首次播放內容時載入）播放，它以裝置路徑開啟磁碟機上的檔案，以 URL 開啟媒體伺服器的檔案。`LocalMediaServer` 是主機本身上的 HTTP 伺服器（連接埠 4602，每個 URL 中都有每次啟動時產生的金鑰），用來提供圖片和外掛程式轉送的串流。媒體伺服器以 SSDP 搜尋找到，並透過其 ContentDirectory 瀏覽；`tests/dlna_server.py` 是一個用來試用的小型伺服器。

**圖片** (`Services/MarketplaceArt.cs`)：封面、背景、橫幅和圖示優先來自 [x360db](https://github.com/xenia-manager/x360db)，即其在 GitHub Pages 上的副本（`titles/<title ID>/artwork/`；Xbox 第一代遊戲的圖片位於其 Xbox Originals 版本之下，與 Marketplace 相同），保存為 `Data\Art\<title ID>\x360db-<file>`，用於尚未保存來自 Marketplace 版本的內容（已保存的 Marketplace 圖片會保留）。x360db 沒有的 Xbox 第一代遊戲封面來自 [xdb](https://github.com/xemu-project/xdb)，即其封面的 256 x 365 縮圖（`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`，因此 4D530002 是 `MS/002`），使用遊戲本身的 ID，保存為 `xdb-boxartlg.jpg`；兩者都沒有時，以及螢幕擷取畫面，則來自 Xbox Marketplace（`download.xbox.com` 和目錄，透過 HTTP）。項目的詳細資料（其名稱、說明、類型、開發商、發行商和發行日期）也來自 x360db 的 `info.json`，保存為 `x360db-info.json`，只有 x360db 沒有的項目才來自目錄。HTTPS 透過 .NET 的 `HttpClient` (`Compat/Https.cs`) 進行，TLS 來自 `default.xex` 中的 OpenSSL，根憑證則是 `ssl\cert.pem` 中 Mozilla 的根憑證。來源沒有的檔案會留下 `.missing` 標記，7 天後再次查詢，而無法連線的來源會暫停 2 分鐘，不會拖慢另一個來源。偵錯伺服器的 `net.https <url>` 會以相同的方式發出要求。

**系統設定** (`Services/ConsoleSettings.cs`)：以 Xbox 設定畫面的主機設定（dash 2.0.17559）的方式讀取和寫入：透過 `ExGetXConfigSetting`/`ExSetXConfigSetting` 存取 XConfig 設定（使用者類別 3、Xbox 類別 7）、視訊驅動程式的選項 (`VdSetOption`)、`XAudioSetSpeakerConfig`、`XamSetCountry`、`NtSetSystemTime`、`XamSetConsoleFriendlyName`，以及用於遙控器的系統控制器。網路設定（`Services/NetworkSettings.cs`、`Native/XNet.cs`）透過 xam 的網路組態（`XnpLoadConfigParams`/`XnpSaveConfigParams`，然後是 `XnpConfig`；xam 將它以加密形式保存在 XConfig 類別 5 中）以及無線網路卡的選項（`XNetGetOpt`/`XNetSetOpt`）進行；網路統計資料以主機的通訊端進行測量，即對 `x1ds.xboxlive.com:3074` 的 UDP 回應、對 `networktest.xboxlive.com` 的上傳，以及從 `speedtest.xboxlive.com` 的 HTTP 下載，與 Xbox 設定畫面相同。系統資訊 (`Services/SystemInfo.cs`) 以 `XeKeysGetKey`/`XeKeysGetConsoleID` 讀取序號和主機 ID，從核心的匯出讀取其版本，並以 Xbox 設定畫面的方式組成客服代碼，但 E 和 P 除外：應用程式呼叫 `XamPackageManagerGetAuthoritativeManifestVersion` 時會讓主機當機，因此省略這兩個代碼。對於 HDMI 或 DVI 顯示器，解析度清單會加入 `VdEnumerateVideoModes` 提供的模式，無法列出這些模式時，則改為顯示 HDTV 清單。解析度會以 `VdSetDisplayModeOverride` 記錄，然後 `VdSetDisplayMode` 會將輸出切換到由設定和覆寫值決定的模式。項目結束時，核心會忘記覆寫值，只根據設定來決定模式，而在 HDMI 上，這樣只會得到 60 Hz 的模式；因此設定無法得到的模式（50 Hz 的 576p、720p 或 1080p，或試用中的時序）會保存在 `Data\display-mode.txt` 中，每次啟動時在開啟顯示之前重新設定 (`Services/DisplayModes.cs`)，並在更換纜線時捨棄。其清單，即 83 個時區、42 個地區設定和語言清單，位於 `ConsoleSettingsTables.cs` 中。然後 Silverdash360 會重新啟動，以新的大小開啟顯示，而對於解析度，會將舊的解析度保存在 `Data\display-trial.txt` 中，除非在 10 秒內確認以新解析度啟動，否則就恢復舊的解析度。從設定頁面重新啟動時，它會經由設定區段和系統設定 (`Data\settings-return.txt`) 回到該頁面，因此 B 會沿原路返回。系統控制器的設定命令（遙控的 0x95）不使用回覆緩衝區：`HalSendSMCMessage` 會在佔用核心的情況下等待回覆，而這些命令不會傳送回覆。偵錯伺服器的 `xconfig.get <category> <setting> <size>` 和 `xconfig.av` 會讀取它們。`display.state` 會提供輸出的模式、纜線、視訊旗標和顯示器接受的模式；`display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` 會設定核心在該更新率下有時序的任何模式，方式與顯示設定相同（解析度設定和纜線的時序，0x2B），說明僅憑設定能否得到該模式，套用它並重新啟動（加上 `test` 時只查詢）；`display.state` 會顯示生效中的覆寫值；`display.regs <index> [count]` 會讀取顯示控制器的暫存器；`display.clear` 會清除覆寫值和已儲存的模式。

**更新**：最新版本是在背景執行緒上，以 HTTPS 從 GitHub 的 API 取得，其 `Silverdash360-Xbox360-<version>.zip` 會下載到儀表板資料夾中的 `_release`，以版本的大小和 SHA-256 檢查，並在那裡解壓縮。接著每個檔案透過重新命名放到其位置，被它取代的檔案則移入 `bak`（系統允許對使用中的檔案這樣做）；新版本的 `files.txt` 中沒有列出的 DLL 也會一併移入，因為主機的執行階段會載入資料夾中的每個 DLL。失敗時會將舊檔案放回。然後儀表板會重新啟動。偵錯伺服器的 `update.check`、`update.verify` 和 `update.install` 可用來測試。

## 擴充 { #extending-it }

- **其他外觀**：實作 `IDashboardShell`，並以 `ShellRegistry.Register` 用一個 ID 加入它；`Shell` 設定會選擇下次啟動時使用的外觀（如果不是它認得的 ID，則啟動中樞）。殼層有自己的首頁和任意數量的自有頁面，並以 ID 命名其區段，供偵錯伺服器和 `ShellFlows` 使用；它以自己的方式繪製 `Lists/` 中的清單，並透過 `DashboardContext` 開啟共用頁面。建立一個 `ShellFlows`，並告知何時顯示和離開首頁，這樣歡迎畫面、顯示試用和更新就會像在中樞裡一樣提供。殼層也可以作為外掛程式個別建置：在 `default.xex` 旁邊的 `Shells\` 中放一個組件，帶有 `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`，並參考 Silverdash 的組建而不複製它（Silverdash360-Blades 存放庫就是一例）。這時設定中會出現「儀表板樣式」；`default.xex` 旁邊有名為 `shell-hub` 的檔案時，不論設定為何都會啟動中樞。
- **新的中樞區段**：實作 `IDashboardModule`（或衍生自 `DashboardModule`）並將它加入 `ModuleRegistry`，或在顯示中樞之前呼叫 `ModuleRegistry.Register`。區段要提供檢視、標題、順序和按鈕說明，並以 `ForwardEdges` 將方向鍵的左右邊緣交給中樞。
- **新的基本設定**：將 `BasicSetting` 加入 `BasicSettings.All`，並將 `Since` 設為比最新的高一。設定會列出它，而歡迎畫面會在帶來它的更新之後開啟一次，並將它標示為新。
- **區分更多應用程式和遊戲**：將 `ITitleClassifier` 加入 `Library.Classifiers`。分類器會依序詢問，第一個答案為準。
- **其他內容來源**：實作 `IContentSource`，例如列出網路共用上的套件，並將它傳給 `Library`。
- **新的項目檢視**：套件組的 `TileGrid` 接受任何 `ITileTemplate`。套件組的 `RowTemplate` 會從 `RowData` 描述製作列，而這裡的 `CoverTileTemplate` 會製作封面。
