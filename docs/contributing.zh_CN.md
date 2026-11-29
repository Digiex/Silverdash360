# 参与贡献 { #contributing }

欢迎各种贡献：修复、功能、文档、在你的主机上测试，以及详尽的错误报告。Pull Request 请提交到 [GitHub](https://github.com/Digiex/Silverdash360/pulls)。

## 帮助的方式 { #ways-to-help }

- 在 [GitHub Issues](https://github.com/Digiex/Silverdash360/issues) 上 **报告问题和建议**：请参阅 [问题和建议](issues.md)。
- **在你的主机上测试**，特别是使用大量收藏、USB 驱动器、媒体服务器或其他人可能没有的主题时，并说明哪些可行、哪些不行。
- 把它 **翻译** 成你的语言：请参阅 [翻译](translating.md)。
- **改进文档**：这里的每个页面都有编辑链接，可前往其在 `docs` 文件夹中的文件。
- 通过 Pull Request **修复问题或添加功能**。

## 开始之前 { #before-you-start }

小修复直接提交 Pull Request 即可。如果是新功能或较大的更改，请先创建一个 [问题](https://github.com/Digiex/Silverdash360/issues)，或在现有的问题下评论，让我们在你投入时间之前，先就工作方式达成一致。标记为 [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue) 和 [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) 的问题很适合作为起点。

## 进行更改 { #making-a-change }

1. Fork 仓库，并从 `master` 创建分支。
2. 设置构建环境：运行 `.\tools\Configure.ps1`，它会找到或克隆 [Silverlight360](https://github.com/Digiex/Silverlight360) SDK 并进行设置，然后自行制作运行时（请参阅 [开发](development.md#building) 和 [运行时](development.md#the-runtime)）。
3. 进行更改，并遵循周围代码的风格。
4. 在能运行自制程序的主机上或在 [xenia-edge](development.md#running-in-xenia-edge) 中试用：创建 Debug 构建，用 `tools\deploy.py` 把它放到主机上，并运行 `tests` 中的测试（请参阅 [调试服务器和测试](development.md#debug-server-and-tests)）。
5. 更改用户看到或执行的内容时，请更新 `docs` 中的文档。
6. 针对 `master` 创建 Pull Request。

## Pull Request { #pull-requests }

- 每个 Pull Request 只包含一项更改，方便审查；一个修复和一个无关的功能就是两个 Pull Request。
- 说明它更改了什么以及原因、修复了哪个问题（`Fixes #12`），以及你如何测试：在哪台主机上或在 xenia 中，以及通过了哪些测试套件。
- 任何屏幕上的内容附上屏幕截图会有帮助：`tools\screenshot.py` 可从运行中的 Debug 构建截取（请参阅 [tests README](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md)）。
- 提交信息应说明更改的作用，第一行要简短，例如 "Keep a theme pick for each profile"。
- 必须能用 `tools\Build.ps1 -Release` 构建，且没有新的警告。

## 不能放入的内容 { #what-cant-go-in }

- **运行时和捐赠应用程序的文件**：`default.xex`、`xcoreclr.dll`、框架程序集，以及其他任何来自 Plex 应用程序或 Microsoft 的内容。Digiex 无权分发它们，因此它们绝不会放入仓库或 GitHub 上的版本中。
- **来自 Xbox 360 SDK 的代码或文件**，或来自许可证不允许的其他人项目的代码或文件。
- **任何取自主机固件的内容**，例如其操作面板的文件：Silverdash360 改为在主机上读取它们。

## 许可证 { #license }

Silverdash360 依据 [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md) 授权，并附加一项条件。创建 Pull Request 即表示你同意你的贡献按相同条款授权。

## 问题 { #questions }

请到 [Digiex 上的 Silverdash360 帖子](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 或你正在处理的问题中提问。
