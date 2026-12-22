# Silverdash360

Silverdash360 是 Xbox 360 的仪表板：它列出主机上的游戏和应用程序，附带封面，并启动它们。它还能播放主机驱动器和网络上媒体服务器中的音乐、视频和图片，并通过 FTP 共享主机的驱动器。它用 C# 编写，借助 [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) 运行在 .NET 10 和 Avalonia 上。

| | |
|---|---|
| ![主页](images/home.webp) | ![以封面显示的游戏](images/games-covers.webp) |
| 主页：最近玩过的内容和应用程序 | 一排封面，每个字母都有标题 |
| ![以列表显示的游戏](images/games-list.webp) | ![项目详细信息](images/title-details.webp) |
| 同一排以列表显示 | 项目的详细信息和成就 |
| ![媒体](images/media.webp) | ![档案](images/profile.webp) |
| 驱动器、媒体服务器和下载的视频 | 你的档案和玩过的项目 |
| ![搜索](images/search.webp) | ![设置](images/settings.webp) |
| 边输入边搜索 | 设置 |
| ![主题](images/theme.webp) | ![主题编辑器](images/theme-editor.webp) |
| 主题 | 主题编辑器 |

## 功能 { #what-it-does }

- **游戏和应用程序**：硬盘和 USB 驱动器上安装的所有内容，包括点播游戏、Arcade、特色游戏和演示、第一代 Xbox 游戏，以及 `Apps` 和 `Games` 文件夹中的自制内容，并附带 Xbox Marketplace 的封面和商店详细信息。[游戏和应用程序](games-and-apps.md)
- **继续游玩**：主页上显示你最近玩过的项目，以及光驱中的光盘。
- **媒体**：驱动器、数据光盘和 Plex 等 DLNA 媒体服务器上的音乐、视频和图片，以及你从 Xbox LIVE 下载的视频。[媒体](media.md)
- **你的档案**：玩家代号、玩家分数和成就。每个档案都有自己的存档、主题和玩过的项目，你从指南登录或注销时，Silverdash360 也会随之切换。没有人登录时也能使用。[基本操作](getting-around.md#me)
- **主题**：主机操作面板的主题及其壁纸、内置的 Spectrum、Day 和 Night、第一代操作面板的 Blades 色彩，以及用来调配自己主题的主题编辑器，每个档案各有自己的主题。[设置](settings.md#themes)
- **FTP 服务器、文件浏览器和存储**：通过网络访问主机的驱动器、其中的每个文件，以及哪些内容占用了空间。[设置](settings.md)
- **更新**：有新版本时会通知你并安装。[更新](updating.md)
- **欢迎界面**：首次启动时的基本设置，以及更新后的新设置。[设置](settings.md#welcome-screen)

## 开始使用 { #getting-started }

1. [安装](install.md)：需要能运行自制程序的 Xbox 360，以及从 GitHub 下载的一个文件。
2. 熟悉操作：[基本操作](getting-around.md) 介绍了控制方式。
3. 如果出现问题，请参阅 [故障排除](troubleshooting.md)；如果那里没有，请到 GitHub 上 [报告](issues.md)。功能建议也请提交到那里。

Silverdash360 由 [Digiex](https://digiex.net) 制作。源代码位于 [GitHub](https://github.com/Digiex/Silverdash360)；如需自行构建，请参阅 [开发](development.md)。欢迎贡献和提交 Pull Request：请参阅 [参与贡献](contributing.md)。
