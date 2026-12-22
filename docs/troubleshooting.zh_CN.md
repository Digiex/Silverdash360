# 故障排除 { #troubleshooting }

## 无法启动，或返回主机的操作面板 { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- 确认文件夹中有 `Silverdash360-Xbox360-<version>.zip` 的所有文件，例如 `default.xex`、`Silverdash360.dll`、以 `.ni.dll` 结尾的文件，以及 `Fonts` 和 `ssl` 文件夹。如果有文件丢失，把 zip 的全部内容重新复制到该文件夹即可修复。请参阅 [安装](install.md)。
- 主机必须能运行自制程序。
- 如果在添加插件或更改仪表板样式之前可以启动，请参阅下一节。如果只是没有画面，请参阅 [没有画面](#no-picture-after-changing-the-display-mode)。
- `default.xex` 旁边的 `default.log` 会说明它运行到了哪一步：请参阅 [日志](#logs)。

## 添加插件或更改仪表板样式后无法启动 { #it-stopped-starting-after-a-plugin-or-a-dashboard-style }

通过 FTP 或在 PC 上，将一个使用下列名称之一的空文件放在 `default.xex` 旁边，然后重新启动：

| 文件 | |
|---|---|
| `plugins-off` | 启动时不加载任何插件 |
| `shell-hub` | 无论 **仪表板样式** 如何设置，都以 Silverdash360 自己的中心界面启动 |

接着在设置中关闭该插件或选择其他样式，或在商店中移除该插件，然后删除这个文件。在删除之前，每次启动都不会加载它们。

这些名称没有扩展名：Windows 可能会给新文件加上 `.txt`，因此请在文件资源管理器中开启 **文件扩展名** 来查看。

## 添加插件后会启动两次 { #it-starts-twice-after-adding-a-plugin }

新的和更新过的插件及仪表板样式，会在首次使用时针对主机进行编译。Silverdash360 会说明正在编译哪一个，全部编译完后自动重新启动。在此之前请不要关闭主机。插件的每个版本会编译一次，Silverdash360 本身更新后，所有插件也会重新编译一次。

每个最多尝试两次。无法编译的仍然可以运行，但速度较慢。

## 更改显示模式后没有画面 { #no-picture-after-changing-the-display-mode }

更改分辨率后，除非你确认能看到画面，否则 10 秒后会恢复原来的分辨率，因此请先等待。

你保留的显示模式会在 Silverdash360 每次启动时使用，把主机换到另一台电视后也一样。如果那台电视无法显示该模式，Silverdash360 启动时画面就会消失，在其他应用程序中又会恢复。删除 `Data` 文件夹中的 `display-mode.txt`，即可恢复主机自身的设置。如果 [调试服务器](settings.md#debug-server) 已开启，在 PC 上用 `display.clear` 也能达到同样的效果。

## 缺少游戏或应用程序 { #a-game-or-app-is-missing }

- 排列只会显示已安装的项目。在排列上按 BACK，选择 **显示**、**全部**，就会连其他项目一起显示。
- 设置中的 **刷新收藏库** 会重新读取所有内容包。
- 自制程序会在 `Hdd1` 和 `Usb0` 到 `Usb2` 的 `Apps` 和 `Games` 文件夹中查找，每个文件夹里都要有一个 `default.xex`。`Apps` 中没有 `default.xex` 的应用程序文件夹，需要有一个以该文件夹命名的 `.xex`（`Aurora\Aurora.xex`），或只有一个 `.xex`。

## 缺少附加内容、存档或下载的视频 { #an-add-on-save-or-downloaded-video-is-missing }

启动时只会查找新的游戏、应用程序和主题。项目的附加内容、更新和存档会在你打开其页面时重新读取；设置中的 **刷新收藏库** 会读取所有内容，包括下载的视频。

## 封面、商店或更新无法加载 { #art-the-store-or-updates-dont-load }

- 检查主机的日期和时间。时钟相差数年时，安全连接会被拒绝；主机断电一段时间后就会出现这种情况。设置中的 **从 Internet 设置时钟** 默认开启，会在时钟早于你的 Silverdash360 版本时设置时钟；如果错误的时钟晚于该版本，则不会被发现，请在主机的设置中调整。
- 主机需要连接互联网。它不需要 Xbox LIVE，Xbox LIVE 可以保持屏蔽。

## 缺少封面或主题 { #the-box-art-or-the-theme-is-missing }

- 封面会在项目首次显示时，从 x360db 获取，否则从 Xbox Marketplace 获取，因此主机需要连接互联网一次。两者都没有的项目，会得到其类型的封面。
- 正在使用的主题会被保存，因此启动时会立即显示。首次使用，或选择其他主题后，会在找到其内容包后才显示。
- 每个档案都有自己的主题，没有人登录时也有自己的主题：请参阅 [主题](settings.md#themes)。

## 视频无法播放 { #a-video-doesnt-play }

- **此视频受复制保护**：在 Xbox LIVE 上购买的部分视频经过加密，只有主机自身的操作面板才能播放。
- 有关格式，请参阅 [媒体](media.md#formats)。以灰色列出的文件，是 Silverdash360 无法播放的格式，例如 RealMedia。
- 主机解码视频时没有图形芯片的协助，因此高比特率的 1080p 文件可能会卡顿。该文件的 720p 版本播放起来更流畅。

## 媒体服务器没有列出 { #a-media-server-isnt-listed }

请参阅 [媒体服务器](media.md#media-servers)。

## 从头开始 { #starting-afresh }

Silverdash360 会把其设置、读取的收藏库、封面和日志保存在其 `default.xex` 旁边的 `Data` 文件夹中。删除这个文件夹或其中的某个文件，即可在没有它的情况下启动：

| 在 `Data` 中 | |
|---|---|
| `settings.txt` | 你的排列选项和其他设置 |
| `library.bin` | 读取到的主机游戏、应用程序和其他内容包，每个档案都相同，让启动更快 |
| `Profiles` | 每个档案自己的内容包，例如其存档和主题，每个档案一个文件 |
| `recent.txt` | 你最近从 Silverdash360 玩过的内容 |
| `Plugins` | 每个插件保存的内容，每个插件一个文件夹 |
| `store-index.json` | 上次下载的商店应用程序列表 |
| `display-mode.txt` | 你保留的、主机自身的设置无法保存的显示模式 |
| `ThemeChoice` | 每个档案选择的主题，以及没有人登录时的主题 |
| `CurrentTheme` | 每个档案正在使用的主题，让它能立即显示 |
| `CustomTheme` | 在主题编辑器中制作的主题，包括每个档案的和没有人登录时的 |
| `SavedThemes` | 用 **另存为...** 保存、供所有人使用的主题 |
| `Art` | 它下载的封面和商店详细信息 |
| `Screenshots` | 通过调试服务器截取的屏幕截图 |
| `Logs` | 它做了什么：请参阅 [日志](#logs) |

## 日志 { #logs }

- `Data\Logs\silverdash.log` 记录 Silverdash360 在这次运行中做了什么，`silverdash.log.last` 则是上一次运行的。日志会边运行边写入，因此即使崩溃，在那之前的内容也都完整保留。
- `default.xex` 旁边的 `default.log` 包含相同的内容，以及运行时自己的记录，从 Silverdash360 本身开始运行之前就有。无法启动时，应查看这个日志。上一次运行的是 `default.log.last`。
- 当 Silverdash360 因错误自行退出时，主机会显示一条消息，说明出了什么问题、退出代码，以及应查看哪个日志：可能立即显示，也可能在下次启动 Silverdash360 时显示。报告问题时，附上这条消息的照片会很有帮助。有些崩溃不会显示消息，只会留下日志。

## 文件夹中的内容 { #whats-in-the-folder }

该文件夹包含 Silverdash360 及其运行所需的一切。除了 zip 中的文件，还可能有：

| 在文件夹中 | | 可以安全删除 |
|---|---|---|
| `Data` | 你的设置、收藏库和封面：请参阅 [从头开始](#starting-afresh) | 可以，但会从头开始 |
| `bak` | 上次更新之前的版本：请参阅 [恢复到之前的版本](#going-back-to-the-version-before) | 可以 |
| `last-exit.txt` | 上次运行自行退出的原因，供下次启动时显示消息，届时会将它删除 | 可以 |
| `default.log.last` | 上一次运行的 `default.log` | 可以 |
| `_release` | 正在解压的更新 | 没有更新正在进行时可以。每次启动都会删除它 |
| `_update` | 开发者工具发送的构建 | 可以 |
| `aot` | 针对这台主机编译的插件 | 可以。下次使用时会重新编译 |
| `Plugins`、`Shells` | 插件和仪表板样式 | 只有要移除它们时才删除。由商店安装的，商店会替你移除 |

请保留其余内容：`.dll` 文件（包括 `.ni.dll` 文件）、`Assets`、`Fonts`、`ssl`（用于验证安全连接的证书），以及更新时所依据的列表 `files.txt` 和 `ni.txt`。

## 恢复到之前的版本 { #going-back-to-the-version-before }

更新会把被替换的版本放入 `default.xex` 旁边的 `bak` 文件夹。如需恢复到该版本，请在 Silverdash360 没有运行时，从 PC 通过 FTP，或用主机上的文件管理器进行以下操作：

1. 在 `Silverdash360` 文件夹中，删除 `default.xex` 以及它旁边的所有 `.dll` 文件。
2. 将 `bak` 中的所有内容复制到 `Silverdash360` 文件夹，替换原有的文件。
3. 启动 `default.xex`。

`Data` 中的设置会保留。`bak` 只保存上一个版本，而且只到下次更新为止。如果通过从 PC 复制文件来更新，其中只会放入不再使用的库文件，因此如果之后可能想恢复，请先把主机上的文件夹复制出来。

### 恢复到 Silverlight 版本 0.5.0 { #going-back-to-050 }

从 0.5.0 或更早版本迁移后，`bak` 中有完整的 0.5.2，即最后一个 Silverlight 版本：按上面的步骤就能再次启动它。它会在更新界面上提供新版本，在那里选择 **跳过此版本**，它就不会再询问。新版本自身首次更新后，`bak` 中就不再有 0.5.2。在那之后，请把旧基础包连同 [版本列表](https://github.com/Digiex/Silverdash360/releases) 中的 `Silverdash360-0.5.0.zip` 复制到一个单独的文件夹，而不要覆盖新版本。

## 在 xenia 中 { #in-xenia }

xenia 模拟器可以运行 Silverdash360 供你随意看看，但并非所有功能都能使用：没有人登录，商店没有可安装的驱动器，主机的键盘不会打开，而 **系统设置** 中的“显示”页面可能会使运行中断。

## 仍未解决 { #still-stuck }

如果这里的方法都无效，请到 GitHub 上 [报告问题](issues.md#reporting-a-problem)；附上出问题那次运行的 `Logs\silverdash.log.last` 会很有帮助。
