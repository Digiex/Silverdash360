# 參與貢獻 { #contributing }

歡迎各種貢獻：修正、功能、文件、在您的主機上測試，以及詳盡的錯誤回報。Pull Request 請提交到 [GitHub](https://github.com/Digiex/Silverdash360/pulls)。

## 協助的方式 { #ways-to-help }

- 在 [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) 上 **回報問題和建議**：請參閱 [問題和建議](issues.md)。
- **在您的主機上測試**，特別是使用大量收藏、USB 磁碟機、媒體伺服器或其他人可能沒有的主題時，並說明哪些可行、哪些不行。
- 將它 **翻譯** 成您的語言：請參閱 [翻譯](translating.md)。
- **改善文件**：這裡的每個頁面都有編輯連結，可前往其在 `docs` 資料夾中的檔案。
- 透過 Pull Request **修正問題或新增功能**。

## 開始之前 { #before-you-start }

小修正直接提交 Pull Request 即可。若是新功能或較大的變更，請先開一個 [問題](https://github.com/Digiex/Silverdash360/issues)，或在現有的問題上留言，讓我們在您投入時間之前，先就運作方式達成共識。標記為 [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) 和 [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) 的問題很適合作為起點。

## 進行變更 { #making-a-change }

1. Fork 存放庫，並從 `master` 建立分支。
2. 設定組建環境：執行 `.\tools\Configure.ps1`，它會找到或複製 [Silverlight360](https://github.com/Digiex/Silverlight360) SDK 並進行設定，然後自行製作執行階段（請參閱 [開發](development.md#building) 和 [執行階段](development.md#the-runtime)）。
3. 進行變更，並遵循周圍程式碼的風格。
4. 在可執行自製程式的主機上或在 [xenia-edge](development.md#running-in-xenia-edge) 中試用：建立 Debug 組建，用 `tools\deploy.py` 將它放到主機上，並執行 `tests` 中的測試（請參閱 [偵錯伺服器和測試](development.md#debug-server-and-tests)）。
5. 變更使用者看到或執行的內容時，請更新 `docs` 中的文件。
6. 針對 `master` 開啟 Pull Request。

## Pull Request { #pull-requests }

- 每個 Pull Request 只包含一項變更，方便審查；一個修正和一個無關的功能就是兩個 Pull Request。
- 說明它變更了什麼以及原因、修正了哪個問題（`Fixes #12`），以及您如何測試：在哪台主機上或在 xenia 中，以及通過了哪些測試套件。
- 任何畫面上的內容附上螢幕擷取畫面會有幫助：`tools\screenshot.py` 可從執行中的 Debug 組建擷取（請參閱 [tests README](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)）。
- 提交訊息應說明變更的作用，第一行要簡短，例如 "Keep a theme pick for each profile"。
- 必須能以 `tools\Build.ps1 -Release` 建置，且沒有新的警告。

## 不能放入的內容 { #what-cant-go-in }

- **執行階段和捐贈應用程式的檔案**：`default.xex`、`xcoreclr.dll`、框架組件，以及其他任何來自 Plex 應用程式或 Microsoft 的內容。Digiex 無權散布它們，因此它們絕不會放入存放庫或 GitHub 上的版本中。
- **來自 Xbox 360 SDK 的程式碼或檔案**，或來自授權不允許的其他人專案的程式碼或檔案。
- **任何取自主機韌體的內容**，例如其設定畫面的檔案：Silverdash360 改為在主機上讀取它們。

## 授權 { #license }

Silverdash360 依據 [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) 授權，並附加一項條件。開啟 Pull Request 即表示您同意您的貢獻依相同條款授權。

## 問題 { #questions }

請到 [Digiex 上的 Silverdash360 討論串](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 或您正在處理的問題中提問。
