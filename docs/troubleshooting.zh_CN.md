# 故障排除 { #troubleshooting }

## 无法启动，或返回主机的操作面板 { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- 确认文件夹中有基础包的所有内容（`default.xex`、`xcoreclr.dll`、`agcore.dll` 等），以及覆盖在其上的更新文件（`Silverdash360.dll`、`AppManifest.xaml`、`XboxAppManifest.xml`）。请参阅 [安装](install.md)。
- 自行制作的运行时必须来自 Plex v0.0.0.7：请参阅 [运行时](development.md#the-runtime)。
- 主机必须能运行自制程序。

## 缺少游戏或应用程序 { #a-game-or-app-is-missing }

- 排列只会显示已安装的项目。在排列上按 BACK，选择 **显示**、**全部**，就会连其他项目一起显示。
- 设置中的 **刷新收藏库** 会重新读取所有内容包。
- 自制程序会在 `Hdd1` 和 `Usb0` 到 `Usb2` 的 `Apps` 和 `Games` 文件夹中查找，每个文件夹里都要有一个 `default.xex`。`Apps` 中没有 `default.xex` 的应用程序文件夹，需要有一个以该文件夹命名的 `.xex`（`Aurora\Aurora.xex`），或只有一个 `.xex`。

## 缺少附加内容、存档或下载的视频 { #an-add-on-save-or-downloaded-video-is-missing }

启动时只会查找新的游戏、应用程序和主题。项目的附加内容、更新和存档会在你打开其页面时重新读取；设置中的 **刷新收藏库** 会读取所有内容，包括下载的视频。

## 缺少封面或主题 { #the-box-art-or-the-theme-is-missing }

- 封面会在项目首次显示时，从 x360db 获取，否则从 Xbox Marketplace 获取，因此主机需要连接互联网一次。两者都没有的项目，会得到其类型的封面。
- 正在使用的主题会被保存，因此启动时会立即显示。首次使用，或选择其他主题后，会在找到其内容包后才显示。
- 每个档案都有自己的主题，没有人登录时也有自己的主题：请参阅 [主题](settings.md#themes)。

## 视频无法播放 { #a-video-doesnt-play }

主机可播放的格式请参阅 [媒体](media.md#formats)。MKV 和 AVI 文件会列出，但无法播放。

## 媒体服务器没有列出 { #a-media-server-isnt-listed }

请参阅 [媒体服务器](media.md#media-servers)。

## 从头开始 { #starting-afresh }

Silverdash360 会把其设置、读取的收藏库、封面和日志保存在其 `default.xex` 旁边的 `Data` 文件夹中。删除这个文件夹或其中的某个文件，即可在没有它的情况下启动：

| 在 `Data` 中 | |
|---|---|
| `settings.txt` | 你的排列选项和其他设置 |
| `library.bin` | 读取到的主机游戏、应用程序和其他内容包，每个档案都相同，让启动更快 |
| `Profiles` | 每个档案自己的内容包，例如其存档和主题，每个档案一个文件 |
| `ThemeChoice` | 每个档案选择的主题，以及没有人登录时的主题 |
| `CurrentTheme` | 每个档案正在使用的主题，让它能立即显示 |
| `CustomTheme` | 在主题编辑器中制作的主题，包括每个档案的和没有人登录时的 |
| `SavedThemes` | 用 **另存为...** 保存、供所有人使用的主题 |
| `Art` | 它下载的封面和商店详细信息 |
| `Logs` | 它做了什么：`silverdash.log` 是这次运行的日志，`silverdash.log.last` 是上一次的 |

如果这里的方法都无效，请到 GitHub 上 [报告问题](issues.md#reporting-a-problem)；附上出问题那次运行的 `Logs\silverdash.log.last` 会很有帮助。
