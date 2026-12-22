# 翻譯 { #translating }

Silverdash360 可以用任何有翻譯的語言顯示。它保存文字的方式與主機本身的應用程式（例如 Viaplay）相同：英文內建在 `Silverdash360.dll` 中，而每個翻譯都是 `default.xex` 旁邊的一個 `Strings.<language>.resources` 檔案。翻譯中還沒有的字串會以英文顯示。

它有 Xbox 360 本身的設定畫面所具備的每種語言的翻譯，另外還有七種：

| | |
|---|---|
| 設定畫面具備的 | 中文（簡體和繁體）、荷蘭文、法文、德文、義大利文、日文、韓文、挪威文、波蘭文、葡萄牙文（巴西和葡萄牙）、俄文、西班牙文（拉丁美洲和西班牙）、瑞典文、土耳其文 |
| 其他 | 捷克文、丹麥文、芬蘭文、希臘文、匈牙利文、斯洛伐克文、烏克蘭文 |

這些翻譯是由機器翻譯產生的，因此需要母語人士檢閱：非常歡迎提供修正（請參閱 [製作翻譯](#making-a-translation)）。

## 顯示哪種語言 { #which-language-is-shown }

設定和歡迎畫面中的 **語言** 用來選擇語言。預設的 **與主機相同** 會依主機本身的應用程式的方式選擇：

1. 對於瑞典和挪威，以及主機沒有該國語言選單的國家，使用主機地區設定的語言：主機設為瑞典、挪威、丹麥、芬蘭、希臘、匈牙利、斯洛伐克或捷克共和國時，不論其語言為何，都會使用瑞典文、挪威文、丹麥文、芬蘭文、希臘文、匈牙利文、斯洛伐克文或捷克文。主機沒有烏克蘭這個地區，因此烏克蘭文要在設定的語言中選擇。
2. 主機的語言加上其國家，例如巴西葡萄牙文的 `pt-br`，然後是單獨的語言 (`pt`)。
3. 都沒有翻譯時，使用英文。

選擇其他語言會讓 Silverdash360 以該語言重新啟動。選擇的語言會與其他設定一起保存；已不存在的翻譯會改回使用主機的語言。

Silverlight 平台附帶的控制項，例如影片播放器的控制列，也會使用相同的語言，來自執行階段的 `Microsoft.Xbox.Strings.<culture>.resources`。執行階段提供 18 種語言：丹麥文、荷蘭文、英文、芬蘭文、法文（法國和加拿大）、德文、義大利文、日文、韓文、挪威文、波蘭文、葡萄牙文（巴西）、俄文、西班牙文（西班牙和墨西哥）、瑞典文和中文（香港）。其他語言請參閱 [平台的字串](#the-platforms-strings)。

## 製作翻譯 { #making-a-translation }

字串位於 [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings)。`Strings.resx` 是英文。翻譯是它的一份副本，以其語言命名：

1. 將 `Strings.resx` 複製為 `Strings.<code>.resx`，例如 `Strings.fi.resx`。代碼是該語言的代碼，使用小寫：`fi`、`de`、`pt-br`。Silverdash360 會尋找這些代碼：

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    其他代碼需要加入 `src/Silverdash360/Core/Languages.cs` 中的 `Known`。

2. 翻譯每個 `<value>`，`name` 則保持不變。每個字串的 `<comment>` 會在不明顯時說明它顯示的位置。您省略的字串會以英文顯示，因此翻譯可以一次完成一部分。
3. `Language.Name` 是該語言對自己的稱呼，即語言清單中顯示的名稱：`suomi`、`Deutsch`（只在該語言會使用大寫字母的地方使用大寫）。

### 地區變體 { #regional-variants }

當一種語言在不同國家有差異時，一個檔案是完整的語言，另一個以其國家命名的檔案則只包含該國說法不同的部分。國家檔案中的每個字串優先於語言的字串，而語言的字串優先於英文：

| 檔案 | |
|---|---|
| `Strings.es.resx` | 西班牙文，拉丁美洲的寫法 |
| `Strings.es-es.resx` | 西班牙說法不同的部分：以 `vídeo` 代替 `video` |
| `Strings.pt.resx` | 葡萄牙文，巴西的寫法 |
| `Strings.pt-pt.resx` | 葡萄牙說法不同的部分：以 `ecrã` 代替 `tela`，以 `ficheiro` 代替 `arquivo` |

設為某個國家的主機會選擇其檔案，因此設在西班牙的西班牙文主機會以 `es-es` 優先於 `es`，而設在墨西哥或阿根廷的主機會使用 `es`。每個檔案的 `Language.Name` 會指出其變體，即語言清單中顯示的名稱：`español (España)`、`español (Latinoamérica)`。國家檔案中只放不同的字串，以及其 `Language.Name`；`tools/strings.py check` 會說明它有多少自己的字串。

需要保持原樣的內容：

- `{0}`、`{1}` 等，即放入的值：名稱、大小、數量。它們可以在句子中移動位置。
- 頁面底部的按鈕說明 (`A select   B back`) 中的按鈕名稱：`A`、`B`、`X`、`Y`、`LB`、`RB`、`LT`、`RT`、`START` 和 `BACK`，以及會繪製成箭號的 `LEFT`、`RIGHT`、`UP` 和 `DOWN`。按過鍵盤或遙控器的按鈕後，它們會顯示為該裝置的按鈕。每個項目都以其按鈕開頭，項目之間以三個空格分隔：`A valitse   B takaisin`。提到按鈕的句子 (`Press A to ...`) 也出於同樣的原因，只保留一次按鈕名稱，並讓它作為獨立的詞。
- `Controls.Keyboard.Letters` 是搜尋鍵盤的按鍵，依序排列，每列十個：您的語言的字母，然後是數字，例如芬蘭文或瑞典文的 `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789`。搜尋會忽略重音，因此一般字母也能找到帶重音的名稱，而在搜尋頁面上按 Y 會開啟主機本身的鍵盤，可輸入其他任何字元。
- `Format.Date` 和 `Format.DateTime` 是日期的寫法，使用 .NET 的自訂格式：芬蘭文為 `dd.MM.yyyy` 和 `dd.MM.yyyy HH:mm`。保留代表各部分的字母（`dd`、`MM`、`yyyy`、`HH`、`mm`），只變更其順序和中間的符號。

表示數量的字串，對數量的每種形式各有一個鍵：英文為 `.One` 和 `.Other`（`{0} title`、`{0} titles`）。其他語言可能有其他形式：

| 語言 | 形式 |
|---|---|
| 大多數語言，例如德文、芬蘭文、瑞典文、西班牙文、歐洲葡萄牙文 | `.One` (1)、`.Other` |
| 法文、巴西葡萄牙文 | `.One` (0 和 1)、`.Other` |
| 日文、韓文、中文、土耳其文 | 只有 `.Other` |
| 波蘭文 | `.One` (1)、`.Few` (2 到 4、22 到 24...)、`.Many`（其餘） |
| 俄文、烏克蘭文 | `.One` (1、21、31...)、`.Few` (2 到 4、22 到 24...)、`.Many`（其餘） |
| 捷克文、斯洛伐克文 | `.One` (1)、`.Few` (2 到 4)、`.Other` |

加入您的語言需要的形式，例如 `Shelf.Titles.Few`；語言沒有的形式會使用 `.Other`。

## 試用 { #trying-it }

不必建置，`tools/strings.py` 就能製作 Silverdash360 讀取的檔案：

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

將它寫出的 `Strings.fi.resources` 複製到主機上 Silverdash360 的資料夾中，放在 `default.xex` 旁邊（例如透過 FTP），重新啟動 Silverdash360，然後在 設定 > **語言** 中選擇該語言。

建置 (`.\tools\Build.ps1`) 會自動將每個翻譯放入套件中，版本中也包含它們，因此更新也會帶來翻譯。

提交翻譯前請先檢查：

```
python tools/strings.py check
```

它會指出翻譯中有英文沒有的鍵，或字串中的 `{0}` 與英文不同的情況，以及還有多少字串是英文。對開發人員而言，它也會檢查程式碼使用的每個鍵都在 `Strings.resx` 中，以及其中的每個鍵都有被使用。

以 Pull Request 提交翻譯（請參閱 [參與貢獻](contributing.md)），或將它附加到問題中。

## 平台的字串 { #the-platforms-strings }

平台的控制項有自己的字串，即執行階段的 `Microsoft.Xbox.Strings.<culture>.resources`。它們屬於 Microsoft，來自捐贈應用程式，因此不在存放庫中，但它們的翻譯可以放入：將翻譯以 `Microsoft.Xbox.Strings.<culture>.resx` 的名稱放在 `src/Silverdash360/Strings/Microsoft.Xbox` 中，並包含語言和國家，例如 `cs-cz` 或 `pt-pt`。建置會將它們放在套件中執行階段的字串旁邊，而執行階段已有的文化特性，會以這裡的翻譯優先。

若要從執行階段的英文開始，請在建置好執行階段設定檔後執行：

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

它會將 `Microsoft.Xbox.Strings.en-us.resx` 寫入 `src/Silverdash360/Strings/Microsoft.Xbox/base`，git 會忽略這個資料夾。將它從 `base` 中複製出來，依文化特性重新命名，然後翻譯。以 `Runes` 結尾的鍵，即平台本身的鍵盤控制項提供的字母，請保留為字母：在其中加入您的語言的字母 (`abcdefghijklmnopqrstuvwxyzåäö`)。

控制項會先選擇顯示的語言加上主機國家的文化特性（巴西主機上為 `pt-br`），然後是該語言常用的文化特性 (`fi-fi`)，最後是 `en-us`。

平台的偵錯字串，即其控制項擲回的例外狀況訊息，會保持英文。執行階段只會從 `Microsoft.Xbox.DebugStrings.resources` 讀取它們，且不允許應用程式為它們選擇其他語言。它們只會出現在記錄中。`tools/strings.py sdk` 也會將它們以 `Microsoft.Xbox.DebugStrings.resx` 的名稱寫入 `base`，供您閱讀。

## 測試是否全部都已翻譯 { #testing-that-everything-is-translated }

`tools/strings.py pseudo` 會寫出一種測試語言 `qps`：每個字串都是英文，加上括號和重音。頁面上沒有這些標記的文字，就是還沒有移入字串中的文字。在 Debug 組建之後：

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

會將它寫入套件中，平台的控制項也包含在內，因此 `.\tools\Run.ps1 -Install` 和 `tools\deploy.py` 會一併帶上它；在 設定 > **語言** 中選擇 **Pseudo [qps]**。偵錯伺服器的 `lang.state` 會說明顯示的是哪種語言以及它有多少字串，而 `lang.pick <code>` 會為下次啟動選擇一種語言。

## 檢閱翻譯 { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` 會在 xenia 中擷取翻譯的畫面，排列中放的是測試收藏庫，並檢查每個畫面中是否有放不下的文字：比可用空間更寬，因此在邊緣被截斷。在 Debug 組建之後：

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

它會將畫面並排放在其資料夾 (`%TEMP%\silverdash-screenshots\review`) 中的 `index.html` 裡，英文在前，每個放不下的文字都會列在其畫面下方，附上其字串的鍵，例如 `Settings.FileBrowser.Detail`，並在頂端列出全部。請將這類字串縮短。偵錯伺服器的 `ui.clipped` 會對畫面上目前的內容進行相同的檢查，也可以在主機上使用，適用於 xenia 無法顯示的畫面，例如系統設定。

## 中文、日文和韓文 { #chinese-japanese-and-korean }

主機的 Silverlight 執行階段有日文和韓文 (Xbox JK) 以及繁體中文 (Xbox TC) 的字型，但沒有簡體中文的字型。Silverdash360 以 Noto Sans SC (SIL Open Font License) 顯示簡體中文，只保留其字串使用的字元，位於 `src/Silverdash360/Assets/Fonts`。簡體中文字串變更後，請從 Noto Sans SC（[Google Fonts](https://github.com/google/fonts) 中的 `ofl/notosanssc`）重新製作：

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

字串中有字型沒有的字元時，`tools/strings.py check` 會指出來。

## 翻譯文件 { #translating-the-docs }

這些頁面也可以使用其他語言：頁面的翻譯放在它旁邊，以其語言命名，例如 `docs/install.es.md` 是西班牙文的 `docs/install.md`，發布於 `/es/install/`。首頁、安裝和更新已翻譯成應用程式支援的每種語言，西班牙文和葡萄牙文各只有一種（中文在這裡是 `zh_TW` 和 `zh_CN`：網站的主題只接受字母和 `_` 作為語言名稱）。翻譯頁面的連結請與英文頁面保持一致（`install.md`、`images/home.webp`）：有相同語言的頁面時會連到該頁面，沒有時則連到英文頁面。畫面上的名稱請使用應用程式翻譯中的名稱。網站還沒有的語言，要加入 `mkdocs.yml` 中 `i18n` 外掛程式的 `languages`，並附上其導覽名稱；如果主題沒有該語言的全部用語 (Search docs、Previous、Next...)，則將主題的用語加入 `tools/docs_theme_words.json`。

翻譯頁面上的螢幕擷取畫面使用其語言：以 `images/home.es.webp` 代替 `images/home.webp`。`tools/Screenshots.ps1` 會在 Debug 組建之後，於 xenia 中擷取它們，排列中放的是測試收藏庫：

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
