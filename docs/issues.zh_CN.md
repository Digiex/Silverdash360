# 问题和建议 { #problems-and-ideas }

问题和功能建议请提交到 [GitHub Issues](https://github.com/Digiex/Silverdash360/issues)，在修复或完成之前都会在那里跟踪。你需要一个免费的 GitHub 账户。如需提问或讨论 Silverdash360，请前往 [Digiex 上的 Silverdash360 帖子](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)。

提交之前，请先浏览 [未解决的问题](https://github.com/Digiex/Silverdash360/issues)，看看是否已经有人提出。在问题上点 👍 表示你也希望如此，评论则可以补充你的情况有何不同。

## 报告问题 { #reporting-a-problem }

请先参阅 [故障排除](troubleshooting.md)。如果那里没有，请 [报告问题](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml)。表单会询问：

- **发生了什么**，以及你原本预期的结果。
- **如何重现**：版块、页面或项目，以及你按下的按钮。
- **版本**：设置中的 **版本**，例如 `1.0.0，构建 700 (提交 3c4fe74)`，以及问题是否在从 0.5.0 或更早版本更新后才出现。值得先更新到 [最新版本](updating.md)，因为问题可能已经修复。
- **主机**：设置中的 **系统版本**，以及它是零售版主机（RGH、JTAG）、开发机还是 xenia 模拟器。
- 你使用的 **仪表板样式和插件**（如果有）：两者都在设置中。说明没有它们时是否仍会出现问题，会很有帮助：请参阅 [故障排除](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style)。
- **日志**，如果可以的话：Silverdash360 文件夹中出问题那次运行的 `Data\Logs\silverdash.log.last`，或仍在运行时的 `silverdash.log`。如果 Silverdash360 自行退出或无法启动，请加上 `default.xex` 旁边的 `default.log`（或上一次运行的 `default.log.last`）；如果主机显示了消息，也请附上照片。用 [FTP 服务器](settings.md#ftp-server) 把它们复制出来，然后拖到表单中。其中包含你的玩家代号以及你的游戏和应用程序名称。

屏幕截图或屏幕的照片也很有帮助。

## 建议功能 { #asking-for-a-feature }

[建议功能](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml)：你希望 Silverdash360 做什么，以及它能帮你做什么。说明 Xbox 操作面板或其他仪表板是怎么做的，也很有参考价值。

如需自行修复或实现，请参阅 [参与贡献](contributing.md)：欢迎提交 Pull Request。
