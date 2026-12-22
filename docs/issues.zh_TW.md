# 問題和建議 { #problems-and-ideas }

問題和功能建議請提交到 [GitHub Issues](https://github.com/Digiex/Silverdash360/issues)，在修正或完成之前都會在那裡追蹤。您需要一個免費的 GitHub 帳戶。若要提問或討論 Silverdash360，請前往 [Digiex 上的 Silverdash360 討論串](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)。

提交之前，請先瀏覽 [未解決的問題](https://github.com/Digiex/Silverdash360/issues)，看看是否已經有人提出。在問題上按 👍 表示您也希望如此，留言則可以補充您的情況有何不同。

## 回報問題 { #reporting-a-problem }

請先參閱 [疑難排解](troubleshooting.md)。如果那裡沒有，請 [回報問題](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml)。表單會詢問：

- **發生了什麼事**，以及您原本預期的結果。
- **如何重現**：區段、頁面或項目，以及您按下的按鈕。
- **版本**：設定中的 **版本**，例如 `1.0.0，組建 700 (提交 3c4fe74)`，以及問題是否在從 0.5.0 或更早版本更新後才出現。值得先更新到 [最新版本](updating.md)，因為問題可能已經修正。
- **主機**：設定中的 **系統版本**，以及它是零售版主機（RGH、JTAG）、開發機還是 xenia 模擬器。
- 您使用的 **儀表板樣式和外掛程式**（如果有）：兩者都在設定中。說明沒有它們時是否仍會發生問題，會很有幫助：請參閱 [疑難排解](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style)。
- **記錄**，如果可以的話：Silverdash360 資料夾中出問題那次執行的 `Data\Logs\silverdash.log.last`，或仍在執行時的 `silverdash.log`。如果 Silverdash360 自行結束或無法啟動，請加上 `default.xex` 旁邊的 `default.log`（或上一次執行的 `default.log.last`）；如果主機顯示了訊息，也請附上照片。用 [FTP 伺服器](settings.md#ftp-server) 將它們複製出來，然後拖曳到表單中。其中包含您的玩家代號以及您的遊戲和應用程式名稱。

螢幕擷取畫面或螢幕的照片也很有幫助。

## 建議功能 { #asking-for-a-feature }

[建議功能](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml)：您希望 Silverdash360 做什麼，以及它能幫助您做什麼。說明 Xbox 設定畫面或其他儀表板是怎麼做的，也很有參考價值。

若要自行修正或實作，請參閱 [參與貢獻](contributing.md)：歡迎提交 Pull Request。
