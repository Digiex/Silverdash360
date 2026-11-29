# 游戏和应用程序 { #games-and-apps }

**游戏** 和 **应用程序** 版块是主机硬盘和 USB 驱动器上所有已安装内容的排列。每个项目都有封面，来自 Xbox Marketplace 图片的存档库 [x360db](https://github.com/xenia-manager/x360db)，否则来自主机自身的操作面板获取图片的 Xbox Marketplace，或者使用内容包自身的图片。

**Xbox Dashboard** 始终会出现在应用程序中：它会从闪存启动主机自身的操作面板。即使 Silverdash360 被设为默认的操作面板（例如通过 DashLaunch），它也会启动那个操作面板，而直接退出到默认操作面板则做不到。

| | |
|---|---|
| ![以封面显示的游戏](images/games-covers.webp) | ![以列表显示的游戏](images/games-list.webp) |
| ![以封面显示的应用程序](images/apps-covers.webp) | ![以列表显示的应用程序](images/apps-list.webp) |

## 列出的内容 { #whats-listed }

- **Xbox 360 游戏**：已安装的光盘、点播游戏和 Arcade、特色游戏和 XNA 游戏，以及演示。
- **第一代 Xbox 游戏**，每款都是独立的项目：已安装的游戏，以及以文件夹形式存放、其中含有 `default.xbe` 的游戏，位于 `Games` 或 [扫描文件夹](settings.md#scan-folders) 中，例如 `Games\OG\Halo`。文件夹游戏以其 `default.xbe` 命名，并在主机自身的第一代 Xbox 模拟器中启动，就像 Xbox 操作面板启动光盘一样：需要安装模拟器，且只能运行模拟器支持的游戏。
- **应用程序**，例如媒体应用程序，按 Title ID 与游戏区分。
- **自制程序**：驱动器（`Hdd1`、`Usb0` 到 `Usb2`）的 `Apps` 和 `Games` 文件夹中，每个文件夹里的 `default.xex`，以及直接位于 `Apps` 中的 `.xex` 文件。`Apps` 中没有 `default.xex` 的文件夹，会从以该文件夹命名的 `.xex` 启动，例如 `Aurora\Aurora.xex`，否则从其中唯一的 `.xex` 启动；有多个 `.xex` 且没有一个以文件夹命名的，则不会列出。每个项目都以其文件夹命名，除非内容包或你的档案为它命名，或你用 [自己的图片](#your-own-art-and-details) 为它命名。
- **你在 [扫描文件夹](settings.md#scan-folders) 中选择要扫描的文件夹**，例如 `Games\360`，会像 `Games` 和 `Apps` 一样查找。
- **你在 [文件浏览器](settings.md#file-browser) 中用 Y 添加的可执行文件**，无论位于何处，都会出现在你选择的排列中：**游戏** 或 **应用程序**。已经位于 `Apps` 或 `Games` 中的可执行文件，会移到你选择的排列。`default.xex` 以其文件夹命名，其他 `.xex` 以其自身命名，两者旁边都可以放 [你自己的图片](#your-own-art-and-details)。
- **QuickBoot 快捷方式** 会显示为其启动的应用程序或游戏；快捷方式和它启动的文件夹只会列出一次。
- **没有可启动内容的项目**，例如只剩下存档或附加内容的游戏，会先隐藏，直到你用该排的选项显示它们。

Silverdash360 会保存读取的内容，因此启动很快。启动时，它会显示已保存的收藏库，并只查找会启动游戏和应用程序的内容，以及主题的添加和移除；打开项目的页面时，才会重新列出其附加内容、更新和存档。设置中的 **刷新收藏库** 会重新读取所有内容。

封面和商店详细信息会在后台下载，并保存在 `Data\Art` 文件夹中，因此之后没有互联网也能显示。封面、背景、横幅和图标优先来自 x360db，除非已经保存了来自 Marketplace 的版本；x360db 没有的第一代 Xbox 游戏封面则来自 [xdb](https://github.com/xemu-project/xdb)。商店详细信息，即说明、类型、开发商、发行商和发行日期，也来自 x360db，x360db 没有的项目则来自 Marketplace；屏幕截图来自 Marketplace。两者都不认识的项目，会得到其类型的封面，附上其图标或名称缩写。

## 你自己的图片和详细信息 { #your-own-art-and-details }

以文件夹形式存放的游戏或应用程序，即 `Apps` 或 `Games` 中某个文件夹里的 `default.xex`（或应用程序自身的 `.xex`，例如 `Aurora.xex`），可以使用你自己的图片、名称和说明。在其 `.xex` 旁边创建名为 `Silverdash360Art` 的文件夹，结构与 [x360db](https://github.com/xenia-manager/x360db/tree/main/titles) 中项目的文件夹相同：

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

| 文件 | 用途 | 大小 |
|---|---|---|
| `artwork\boxart.jpg` | 项目页面上的封面正面 | 219 x 300（或同样比例） |
| `artwork\background.jpg` | 项目页面后方的背景 | 1280 x 720 |
| `artwork\icon.png` | 排列中的图标 | 64 x 64 或更大，正方形 |
| `info.json` | 名称、说明、发行商、开发商、类型和发行日期 | |

每个文件都是可选的，图片也可以直接放在 `Silverdash360Art` 中，而不是 `artwork` 中。图片为 JPEG 或 PNG，每张最大 8 MB。x360db 中项目的文件夹可以直接原样复制进来：Silverdash360 读取的就是其中的 `info.json` 和 `artwork` 文件夹。

`info.json` 采用 x360db 的格式：只有 `title` 是必需的，其他都可以省略。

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

`Silverdash360Art` 中的内容优先于任何下载的内容，也优先于游戏文件提供的名称和说明。Silverdash360 只会读取这个文件夹，游戏本身也从不查看它，因此不会干扰游戏自己的文件。新名称会在重新读取收藏库后显示，即下次启动时或使用 **刷新收藏库** 后；图片会在下次显示该项目时出现。

## 封面和列表 { #covers-and-lists }

Y 会将排列切换为封面（两行可横向滚动）或列表（附上大小和成就进度）。LT 和 RT 一次移动一个屏幕。

按名称排序且足够长的排列，会在每个字母的项目前加上字母磁贴。在字母上按 A 只会显示字母，方便在排列中跳转；在字母上再按一次 A 会显示全部内容，并停在原来那个字母的位置。

## 排列的选项 { #the-shelfs-options }

在排列上按 BACK 会打开其选项。A 更改设置，X 退回上一步，B 完成；排列会立即随之改变并保留这些选项：

| 选项 | |
|---|---|
| **显示** | 已安装的项目（默认）、某一类型（Xbox 360 游戏、Arcade、特色游戏和 XNA、演示、第一代 Xbox、自制）、未安装的项目，或全部 |
| **存储位置** | 某个驱动器，或全部 |
| **排序根据** | 名称、大小或上次游玩 |
| **视图** | 封面或列表 |
| **A 按钮** | A 是游玩项目还是显示其详细信息；START 则执行另一项 |

## 项目的详细信息 { #a-titles-details }

项目的页面有其背景、商店的说明、开发商、类型和发行日期，以及两个可用 LB 和 RB 切换的列表：**成就**，即你登录并玩过该项目时的进度；以及 **内容**，即为它存储的内容（游戏、游戏更新、附加内容、存档）及其大小。**游玩** 会启动它；光盘在光驱中时还有 **从光盘游玩**，有多张光盘的游戏每张光盘各有一个 **游玩光盘**，而与最新版本并存的每个旧版本（Arcade 游戏可能会有）各有一个 **游玩版本**；**成就** 和 **存储的内容** 会前往对应的列表。没有成就的项目，例如第一代 Xbox 游戏或应用程序，没有成就列表。

**重命名** 会用主机的键盘为项目取一个你自己的名称，之后排列、搜索和其页面都会显示这个名称，取代其他任何名称。**使用原来的名称** 会恢复它原有的名称。这些名称保存在 `Data\names.txt` 中。

| | |
|---|---|
| ![成就](images/title-details.webp) | ![存储的内容](images/title-content.webp) |

## 光盘 { #discs }

光驱中的光盘会排在继续游玩的最前面，其封面上有一个小光盘。游戏光盘会启动；数据光盘会在媒体中打开；DVD 电影、音乐 CD 或第一代 Xbox 光盘会在主机自身的播放器中播放。有多张光盘的游戏，其页面上每张光盘各有一个 **游玩光盘**。在主页上按 Y 会打开和关闭光盘托盘。
