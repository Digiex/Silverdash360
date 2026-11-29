# 遊戲和應用程式 { #games-and-apps }

**遊戲** 和 **應用程式** 區段是主機硬碟和 USB 磁碟機上所有已安裝內容的排列。每個項目都有封面，來自 Xbox Marketplace 圖片的封存庫 [x360db](https://github.com/xenia-manager/x360db)，否則來自主機本身的設定畫面取得圖片的 Xbox Marketplace，或者使用套件本身的圖片。

**Xbox Dashboard** 一定會出現在應用程式中：它會從快閃記憶體啟動主機本身的設定畫面。即使 Silverdash360 被設為預設的設定畫面（例如透過 DashLaunch），它也會啟動那個設定畫面，而直接離開到預設設定畫面則做不到。

| | |
|---|---|
| ![以封面顯示的遊戲](images/games-covers.webp) | ![以清單顯示的遊戲](images/games-list.webp) |
| ![以封面顯示的應用程式](images/apps-covers.webp) | ![以清單顯示的應用程式](images/apps-list.webp) |

## 列出的內容 { #whats-listed }

- **Xbox 360 遊戲**：已安裝的光碟、隨選遊戲和 Arcade、獨立製作和 XNA 遊戲，以及試玩版。
- **Xbox 第一代遊戲**，每款都是獨立的項目：已安裝的遊戲，以及以資料夾形式存放、其中含有 `default.xbe` 的遊戲，位於 `Games` 或 [掃描資料夾](settings.md#scan-folders) 中，例如 `Games\OG\Halo`。資料夾遊戲以其 `default.xbe` 命名，並在主機本身的 Xbox 第一代模擬器中啟動，就像 Xbox 設定畫面啟動光碟一樣：需要安裝模擬器，且只能執行模擬器支援的遊戲。
- **應用程式**，例如媒體應用程式，依 Title ID 與遊戲區分。
- **自製程式**：磁碟機（`Hdd1`、`Usb0` 到 `Usb2`）的 `Apps` 和 `Games` 資料夾中，每個資料夾裡的 `default.xex`，以及直接位於 `Apps` 中的 `.xex` 檔案。`Apps` 中沒有 `default.xex` 的資料夾，會從以該資料夾命名的 `.xex` 啟動，例如 `Aurora\Aurora.xex`，否則從其中唯一的 `.xex` 啟動；有多個 `.xex` 且沒有一個以資料夾命名的，則不會列出。每個項目都以其資料夾命名，除非套件或您的設定檔為它命名，或您以 [自己的圖片](#your-own-art-and-details) 為它命名。
- **您在 [掃描資料夾](settings.md#scan-folders) 中選擇要掃描的資料夾**，例如 `Games\360`，會像 `Games` 和 `Apps` 一樣搜尋。
- **您在 [檔案瀏覽器](settings.md#file-browser) 中用 Y 加入的執行檔**，不論位於何處，都會出現在您選擇的排列中：**遊戲** 或 **應用程式**。已經位於 `Apps` 或 `Games` 中的執行檔，會移到您選擇的排列。`default.xex` 以其資料夾命名，其他 `.xex` 以其本身命名，兩者旁邊都可以放 [您自己的圖片](#your-own-art-and-details)。
- **QuickBoot 捷徑** 會顯示為其啟動的應用程式或遊戲；捷徑和它啟動的資料夾只會列出一次。
- **沒有可啟動內容的項目**，例如只剩下存檔或附加功能的遊戲，會先隱藏，直到您用該排的選項顯示它們。

Silverdash360 會保存讀取的內容，因此啟動很快。啟動時，它會顯示已儲存的收藏庫，並只尋找會啟動遊戲和應用程式的內容，以及主題的新增和移除；開啟項目的頁面時，才會重新列出其附加功能、更新和存檔。設定中的 **重新整理收藏庫** 會重新讀取所有內容。

封面和商店詳細資料會在背景下載，並保存在 `Data\Art` 資料夾中，因此之後沒有網際網路也能顯示。封面、背景、橫幅和圖示優先來自 x360db，除非已經保存了來自 Marketplace 的版本；x360db 沒有的 Xbox 第一代遊戲封面則來自 [xdb](https://github.com/xemu-project/xdb)。商店詳細資料，即說明、類型、開發商、發行商和發行日期，也來自 x360db，x360db 沒有的項目則來自 Marketplace；螢幕擷取畫面來自 Marketplace。兩者都不認得的項目，會得到其類型的封面，附上其圖示或名稱縮寫。

## 您自己的圖片和詳細資料 { #your-own-art-and-details }

以資料夾形式存放的遊戲或應用程式，即 `Apps` 或 `Games` 中某個資料夾裡的 `default.xex`（或應用程式本身的 `.xex`，例如 `Aurora.xex`），可以使用您自己的圖片、名稱和說明。在其 `.xex` 旁邊建立名為 `Silverdash360Art` 的資料夾，結構與 [x360db](https://github.com/xenia-manager/x360db/tree/main/titles) 中項目的資料夾相同：

```
Hdd1\Games\Some Game\
    default.xex
    Silverdash360Art\
        info.json
        artwork\
            boxart.jpg
            background.jpg
            icon.png
```

| 檔案 | 用途 | 大小 |
|---|---|---|
| `artwork\boxart.jpg` | 項目頁面上的封面正面 | 219 x 300（或同樣比例） |
| `artwork\background.jpg` | 項目頁面後方的背景 | 1280 x 720 |
| `artwork\icon.png` | 排列中的圖示 | 64 x 64 或更大，正方形 |
| `info.json` | 名稱、說明、發行商、開發商、類型和發行日期 | |

每個檔案都是選用的，圖片也可以直接放在 `Silverdash360Art` 中，而不是 `artwork` 中。圖片為 JPEG 或 PNG，每張最大 8 MB。x360db 中項目的資料夾可以直接原樣複製進來：Silverdash360 讀取的就是其中的 `info.json` 和 `artwork` 資料夾。

`info.json` 採用 x360db 的格式：只有 `title` 是必要的，其他都可以省略。

```json
{
    "title": { "full": "Some Game" },
    "description": { "full": "What the game is about." },
    "publisher": "Someone",
    "developer": "Someone",
    "genre": [ "Platformer" ],
    "release_date": "2024-05-01"
}
```

`Silverdash360Art` 中的內容優先於任何下載的內容，也優先於遊戲檔案提供的名稱和說明。Silverdash360 只會讀取這個資料夾，遊戲本身也從不查看它，因此不會干擾遊戲自己的檔案。新名稱會在重新讀取收藏庫後顯示，即下次啟動時或使用 **重新整理收藏庫** 後；圖片會在下次顯示該項目時出現。

## 封面和清單 { #covers-and-lists }

Y 會將排列切換為封面（兩列可橫向捲動）或清單（附上大小和成就進度）。LT 和 RT 一次移動一個畫面。

依名稱排序且夠長的排列，會在每個字母的項目前加上字母圖格。在字母上按 A 只會顯示字母，方便在排列中跳轉；在字母上再按一次 A 會顯示全部內容，並停在原本那個字母的位置。

## 排列的選項 { #the-shelfs-options }

在排列上按 BACK 會開啟其選項。A 變更設定，X 退回上一步，B 完成；排列會立即跟著改變並保留這些選項：

| 選項 | |
|---|---|
| **顯示** | 已安裝的項目（預設）、某一類型（Xbox 360 遊戲、Arcade、獨立製作和 XNA、試玩版、Xbox 第一代、自製）、未安裝的項目，或全部 |
| **儲存位置** | 某個磁碟機，或全部 |
| **排序** | 名稱、大小或上次遊玩 |
| **檢視** | 封面或清單 |
| **A 按鈕** | A 是遊玩項目還是顯示其詳細資料；START 則執行另一項 |

## 項目的詳細資料 { #a-titles-details }

項目的頁面有其背景、商店的說明、開發商、類型和發行日期，以及兩份可用 LB 和 RB 切換的清單：**成就**，即您登入並玩過該項目時的進度；以及 **內容**，即為它儲存的內容（遊戲、遊戲更新、附加功能、存檔）及其大小。**遊玩** 會啟動它；光碟在光碟機中時還有 **從光碟遊玩**，有多張光碟的遊戲每張光碟各有一個 **遊玩光碟**，而與最新版本並存的每個舊版本（Arcade 遊戲可能會有）各有一個 **遊玩版本**；**成就** 和 **儲存的內容** 會前往對應的清單。沒有成就的項目，例如 Xbox 第一代遊戲或應用程式，沒有成就清單。

**重新命名** 會用主機的鍵盤為項目取一個您自己的名稱，之後排列、搜尋和其頁面都會顯示這個名稱，取代其他任何名稱。**使用原本的名稱** 會恢復它原有的名稱。這些名稱保存在 `Data\names.txt` 中。

| | |
|---|---|
| ![成就](images/title-details.webp) | ![儲存的內容](images/title-content.webp) |

## 光碟 { #discs }

光碟機中的光碟會排在繼續遊玩的最前面，其封面上有一個小光碟。遊戲光碟會啟動；資料光碟會在媒體中開啟；DVD 電影、音樂 CD 或 Xbox 第一代光碟會在主機本身的播放器中播放。有多張光碟的遊戲，其頁面上每張光碟各有一個 **遊玩光碟**。在首頁上按 Y 會開啟和關閉光碟托盤。
