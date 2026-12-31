# 开发 { #development }

Silverdash360 是基于 .NET 10 和 Avalonia 的 C# 和 XAML，用 [Xbox360ADK](https://github.com/Digiex/Xbox360ADK) 为 Xbox 360 构建。

## 构建 { #building }

你需要 Windows、[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) 和 Xbox360ADK。请把 Xbox360ADK 放在此仓库旁边名为 `Xbox360ADK` 的文件夹中，或放在任意位置，并用 `ADK360` 环境变量指明其文件夹。套件 [版本页面](https://github.com/Digiex/Xbox360ADK/releases) 上的 zip 已包含构建好的主机运行时；如果是克隆其仓库，则需要 [从源代码构建](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md) 运行时。预先编译还需要 [xenia-edge](https://github.com/has207/xenia-edge)，只需在套件的文件夹中用 PowerShell 告诉套件一次它的位置：

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

然后，在同一个文件夹中：

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

包位于 `src\Silverdash360\bin\Release\xbox\`：Silverdash360 运行所需的一切都在其中，因此只需把该文件夹复制到主机上，并启动其中的 `default.xex`。

- `-Aot` 会预先把代码编译为原生映像，即 `.ni.dll` 文件。编译器是主机自身的，因此它在 xenia 中运行，或用 `-CompileOn Devkit` 在开发机上运行。`aot-assemblies.txt` 列出要编译的程序集，`app.aotprofile` 则列出方法。请参阅套件的 [Ahead of time](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) 页面。
- 不使用它时，构建更快，也不需要 xenia，但主机会在运行时才编译代码：Silverdash360 这样启动需要 18 秒，而预先编译后约为 5 秒。
- 调试服务器默认关闭，直到在 设置 > **调试服务器** 开启它。在 `default.xex` 旁边放一个名为 `debug-server` 的文件，只要文件还在，每次运行都会开启它，供测试使用。它没有密码，因此给其他人的构建中不要包含这个文件。

PC 版本是一个单独的项目：请参阅 [在 PC 上使用](pc.md#building-it)。[AVALONIA.md](../AVALONIA.md) 记录了主机版本的由来和测量结果，[PLUGINS.md](../PLUGINS.md) 则介绍如何制作插件和仪表板样式。

## 发布 { #releasing }

1. 用即将发布的构建在主机上运行测试 (`tests/run_tests.py`)，包括零售版主机，并且全部通过。
2. `docs` 及其图片符合新版本的行为，并且项目文件中的 `Silverdash360Version` 是新版本。提交。
3. `AutoUpdate.zip` 来自 `silverlight-autoupdate` 分支（请参阅其 `AUTOUPDATE.md`），是 Silverlight 的最后一个版本，会把 0.5.0 或更早版本的主机迁移到这个版本；每次发布中它都相同。
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>` 会把各个 zip 构建到 `dist` 中并进行检查：所有内容都已提交、版本高于上次发布的版本、包来自这次提交、原生映像和许可证都在其中，并且没有留下任何测试内容。`-Trial` 会把发现的问题改为警告，用于只留在你自己 PC 上的 zip。`.\tools\Release-Windows.ps1` 会以相同的检查构建 PC 版的 `Silverdash360-Windows-<version>.zip`（64 位 Windows，自带 .NET，并用 `files.txt` 列出每个文件）；PC 版的更新程序只接受这一个。
5. 填写 `dist\release-notes.md`。0.5.0 的更新界面会以纯文本显示前 12 行，因此要先写更新如何进行。
6. 运行更新测试，每次发布都必须通过它：`.\tools\Test-ReleaseUpdate.ps1 -Console <address>`。对于 `dist` 中的 Xbox 360 zip 和 Windows zip，它会让上次发布的版本自行更新到新版本，再让新版本自行更新到更高的版本（同一次提交重新构建为 999.0.0），两者都通过各自的更新程序，从 PC 上一个像 GitHub 那样响应的服务器进行更新。Windows zip 在 PC 上测试，不显示窗口；Xbox 360 zip 在一台正在运行仪表板并已开启调试服务器的主机上测试，使用测试专用的文件夹 (`-Folder`)。通过的结果会连同每个 zip 的 SHA-256 一起写入 `dist\Silverdash360-<version>-update-test.json`，因此重新构建的 zip 需要重新测试。详细信息请参阅 `tests/README.md`。
7. 为提交添加 `v<version>` 标签，推送标签，并用 `.\tools\Publish-Release.ps1` 发布：一个预发布版本，附上四个 zip 及其 `.sha256` 文件。除非两个 zip 都以当前的状态通过了更新测试，否则它什么都不会发布（`-Check` 只做检查）。检查按名称排序时 `AutoUpdate.zip` 是否排在第一个：0.5.0 会使用它遇到的第一个 zip。
8. 在提供给所有仪表板之前，先用 GitHub 上的实际文件试用：在主机上执行 `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>`（0.5.2 上为 `update.url`，请参阅 `AUTOUPDATE.md`）。然后把它设为最新版本：`gh release edit v<version> --prerelease=false --latest`。请保留 `Silverdash360-<version>-build.txt`：其中记录了构建此版本所用的提交和运行时。

## 文档 { #the-documentation }

这个网站就是 `docs` 文件夹，用 [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) 构建。推送到 `master` 且更改了它时，会将它发布到 GitHub Pages (`.github/workflows/docs.yml`)。如需预览：

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## 调试服务器和测试 { #debug-server-and-tests }

调试服务器开启时（在 设置 > **调试服务器** 开启它之后；如果 `default.xex` 旁边有 `debug-server` 文件，则从启动起就开启），它会在 TCP 端口 4601 上接受命令，每个命令一行，并以一行 JSON 响应：收藏库的内容、直接调用的主机函数、内存、日志、屏幕上的内容、按钮按下、帧率，以及仪表板自身工作的基准测试。设置中会显示其地址。此设置会被保存，因此部署在已开启它的构建上的新构建，启动时也会开启它；它没有密码，因此开启时网络上的任何人都能控制仪表板。

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

第一个会对主机运行 API、功能和性能测试，并可与之前的运行比较性能；第二个是用来输入命令的 shell。命令、协议和添加测试的方法，请参阅 [tests/README.md](../tests/README.md)。

如需通过仪表板自身的 FTP 服务器和调试服务器，把新构建放到主机上并启动它：

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

它会找出仪表板的运行位置（否则为 `/Hdd1/Apps/Silverdash360`），只上传有更改的文件，通过暂存文件夹启动新构建，以免覆盖运行中的文件，检查它是否已启动，然后运行 `--` 之后指定的测试。请参阅 [Deploying a build](../tests/README.md#deploying-a-build)。

## 在 xenia-edge 中运行 { #running-in-xenia-edge }

完成构建后，在套件的文件夹中运行：

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

它会在仪表板写入日志时随即显示，并在指定的秒数后停止 xenia。仪表板读取内容包时使用的主机函数，在较旧版本的 xenia-edge 中并不存在，因此请使用最新版本。在那里，系统设置无法读取主机的设置。

xenia 会为它启动的项目提供单独的驱动器，因此仪表板无法得知自己从哪里运行，而 xenia 的硬盘只有其 `Content` 文件夹。如需让它保存设置、收藏库和图片，请把包复制到 xenia 内容文件夹中的 `Content\Silverdash360`，并从那里运行：仪表板会发现自己位于 `/Hdd1/Content/Silverdash360`，并把数据保存在旁边的 `Data` 中。删除 `Data` 即可像全新安装一样启动。

### 文档的屏幕截图 { #screenshots-for-the-docs }

`tools/docs_screenshots.py` 会从主机上或 xenia 中运行且已开启调试服务器的仪表板截取文档的屏幕截图，一次一种语言。`--test-library` 会为此用测试收藏库的项目填满排列：

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

英文的是 `docs/images/<name>.webp`，其他语言的是 `<name>.<language>.webp`，由该语言的文档页面显示（[翻译文档](translating.md#translating-the-docs)）。

### 测试收藏库 { #the-test-library }

为了在安装内容很少的地方（例如 xenia）用任意大小的收藏库试用 UI，这里提供测试收藏库：为真实项目虚构的内容包，与主机自身的内容包一起列出。排列、筛选、搜索、存储和项目页面会把它们当作真实的内容包，其封面和详细信息也会按 Title ID 从 x360db 和 xdb 获取，与任何项目相同。它们并不存在于任何驱动器上，因此启动其中一个只会说明它在测试收藏库中，而且它们不会保存在收藏库缓存中。

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

它需要把 `tests/library/TestLibrary.tsv` 复制到 `default.xex` 旁边，因为包中没有这个文件。调试服务器的 `library.test` 接受每种类型的项目数量：Xbox 360 游戏、Arcade、特色游戏和 XNA、第一代 Xbox 游戏和应用程序，这里每种最多 50 个，或 `all` 表示全部，约 7,000 个，或 `off`。`library.test` 会立即重新读取收藏库。在 xenia 中，每种类型请保持在 300 个左右：超过时，xenia 会在读取收藏库期间以 "Overflowed stackpoints" 停止，主机则不会（主机上每种类型显示 1,000 个，约 3,800 个项目，与其自身的项目并列）。前 12 款游戏各有一个附加内容、一个游戏更新和一个存档，供项目页面的内容使用。它们位于专用的存储设备上，即排列选项中的 **测试收藏库**。

这些项目位于 `tests/library/TestLibrary.tsv`，由 `tools/test_library.py` 制作：Xbox 360 游戏来自 x360db 的 `games.json`，第一代 Xbox 游戏来自 xdb，应用程序则来自已解压的应用程序转储（`--apps <folder>`，每个应用程序的文件夹及其 `default.xex`，用 xextool 读取）。再运行一次即可更新这些项目。

如需在启动时登录档案，请用 `--logged_profile_slot_0_xuid=<offline XUID>` 启动 xenia；xenia 会把收到的标志保存在其配置中，因此要清除那一行，才能再次以没有人登录的状态启动。仪表板运行时的登录和注销，使用 xenia 的 Profile 菜单。

如需使用调试服务器和 FTP 服务器，请用 `--systemlink_transport=off` 启动 xenia（如果它有这个选项）：否则 xenia 的 System Link 模拟会承载仪表板的套接字，PC 上就不会有任何东西在监听。xenia 会把端口 21 移到 10021，而那里的硬盘只有其 `Content` 文件夹。

## 工作原理 { #how-it-works }

一切都是 C#。主机自身的函数通过按序号的 `DllImport` 调用，结构以固定的大端缓冲区传递：`Common/` 中的 `NativeBuffer` 和 `BigEndian`。主机上任何应用程序都通用的部分，即屏幕、手柄、指南、图块网格、屏幕键盘和媒体播放器，则来自 Xbox360ADK。

```
src/Silverdash360/
  Common/     Buffers for the console's functions, and its debug output
  Compat/     HTTPS, images, timers and threads, as the services use them
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
    Store/    The store's list, downloads and installs
  Controls/   The cover tiles, Theme
  Shells/     The dashboard's look: IDashboardShell, the hub (HubShell), and ShellFlows (welcome, update, display trial)
  Lists/      What the sections list, with no UI: shelves of titles, home, the settings and media menus, the profile card
  Modules/    The hub's sections and the registry they're listed in
  Plugins/    Loading plugins, and what they can use
  Strings/    The texts, a file per language
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands
src/Silverdash360.Pc/  The version for a PC, from the same sources
tests/        The tests that run over the debug server, and a client for it
```

收藏库的读取方式与主机的操作面板相同：

1. **内容**：对每个项目使用 `XamContentAggregateCreateEnumerator`，分别针对公共内容和已登录的档案，返回 0x200 字节的 `XCONTENT_DATA_INTERNAL` 记录：首次启动或完整刷新时读取所有类型，否则只读取会启动游戏和应用程序的类型（请参阅下文）。
2. **元数据**：对每个内容包使用 `XamContentGetMetaDataInternal`，获取名称、说明、发行商、版本、大小和缩略图。
3. **档案**：`XamUserGetSigninInfo`、用于玩家名片的 `XamUserReadProfileSettings`、`XamUserCreateTitlesPlayedEnumerator` 和 `XamUserCreateAchievementEnumerator`，以及用于游戏图标和玩家图片的 `XamReadTile`。
4. **启动**：在确认内容包没有部分下载或损坏后，用内容包的记录调用 `XamContentLaunchImageInternalEx`。来自 Apps 或 Games 文件夹的可执行文件，用 `XamLoaderLaunchTitleEx` 和标志 0 启动，并以其文件夹作为 D: 驱动器。
5. **FTP**：在专用的线程上使用 .NET 的阻塞式 `Socket`（`Services/NetSockets.cs`，经由 xsdk 在主机 Winsock 上的套接字），每次等待都是最多 250 毫秒的 `Poll`，因此关闭套接字就能让它停止；并在驱动器的设备路径上使用内核的文件调用。

`LibraryCache` 会把记录和标头元数据保存在仪表板安装文件夹的 `Data` 文件夹中：主机的内容包以及 Apps 和 Games 的可执行文件，无论谁登录都相同，保存在 `library.bin` 中；每个档案自己的内容包（其存档和主题）则保存在 `Profiles\<offline XUID>.bin` 中。只要档案的枚举找到了某个内容包，它就属于该档案，无论其记录中的 XUID 是什么。启动时会先显示已保存的收藏库，即主机的内容包加上已登录档案的内容包。接着只重新列出会启动游戏和应用程序的类型，以及光盘安装和主题：在主机上，每列出一种类型就要花费超过 2 秒，无论它有多少内容包，另外每个内容包约 16 毫秒，而这些类型的内容包只占数千个中的几百个。这九种类型会同时列出，每种一个线程，因为主机的枚举可以重叠：依次进行要 25 秒，同时进行只要 13 秒（调试服务器的 `library.types` 会为两者计时）。附加内容、存档、虚拟形象物品、视频等则保持已保存的状态；项目的页面会重新列出该项目的内容包（包含应用程序的附加内容，例如 Air Band，会保留在其中找到的内容），而设置中的 **刷新收藏库** 会列出所有内容。只有文件中没有记录的内容包才会读取其标头。没有人登录时，只会显示主机的内容包。从指南登录或注销档案时，只会更改档案的部分：读取新档案的文件和枚举，重新构建它和旧档案涉及的项目（只有游玩统计和存档更改时则复制），主机的内容包则保持不变。在刷新期间登录，会暂停刷新，直到显示档案为止。调试服务器的 `library.profile` 会逐步为该过程计时，并与完整构建的结果比对。读取收藏库、图片和 Marketplace 会在用户移动时暂停 (`UiIdle`)，而保存时会先写入新文件再替换旧文件，因此在中途启动游戏也不会丢失数据。

**主题**：正在使用的主题会按档案保存在 `Data\CurrentTheme\<offline XUID>` 中：其壁纸和从第一张壁纸算出的色彩，并用 `theme.txt` 指出主题的名称（`package:<title>/<file>` 或 `builtin:<n>`）。启动时只会读取档案的主题选择；当它指向保存的主题时，壁纸和色彩会从那里获取，不必挂载内容包或重新采样壁纸。主题文件不会更改，因此只需比对名称。内置主题的列表只有在主题选择器需要时，才会从 DashPack（主机上为 `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`）读取。在 Xbox 操作面板中制作的图片主题，会以原始像素而不是 JPEG 保存其壁纸：` RGB`、以大端字表示的宽度和高度，然后是逐行的红、绿、蓝字节；`WallpaperImage` 会在后台把它们转换为 `WriteableBitmap` 的像素。选择的主题也是每个档案各自的，没有人登录时也有自己的，保存在 `Data\ThemeChoice\<offline XUID or Nobody>.txt` 中；没有选择的档案会跟随 Xbox 操作面板的主题，而没有人登录时则是 Silverdash 自身的外观。编辑器中的主题按档案保存在 `Data\CustomTheme` 中，为所有人保存的则保存在 `Data\SavedThemes` 中。

**媒体**：音乐和视频通过套件的 `MediaPlayer`（FFmpeg，位于 `adkmedia.dll`，首次播放内容时加载）播放，它用设备路径打开驱动器上的文件，用 URL 打开媒体服务器的文件。`LocalMediaServer` 是主机自身上的 HTTP 服务器（端口 4602，每个 URL 中都有每次启动时生成的密钥），用来提供图片和插件中转的流。媒体服务器通过 SSDP 搜索找到，并通过其 ContentDirectory 浏览；`tests/dlna_server.py` 是一个用来试用的小型服务器。

**图片** (`Services/MarketplaceArt.cs`)：封面、背景、横幅和图标优先来自 [x360db](https://github.com/xenia-manager/x360db)，即其在 GitHub Pages 上的副本（`titles/<title ID>/artwork/`；第一代 Xbox 游戏的图片位于其 Xbox Originals 版本之下，与 Marketplace 相同），保存为 `Data\Art\<title ID>\x360db-<file>`，用于尚未保存来自 Marketplace 版本的内容（已保存的 Marketplace 图片会保留）。x360db 没有的第一代 Xbox 游戏封面来自 [xdb](https://github.com/xemu-project/xdb)，即其封面的 256 x 365 缩略图（`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`，因此 4D530002 是 `MS/002`），使用游戏自身的 ID，保存为 `xdb-boxartlg.jpg`；两者都没有时，以及屏幕截图，则来自 Xbox Marketplace（`download.xbox.com` 和目录，通过 HTTP）。项目的详细信息（其名称、说明、类型、开发商、发行商和发行日期）也来自 x360db 的 `info.json`，保存为 `x360db-info.json`，只有 x360db 没有的项目才来自目录。HTTPS 通过 .NET 的 `HttpClient` (`Compat/Https.cs`) 进行，TLS 来自 `default.xex` 中的 OpenSSL，根证书则是 `ssl\cert.pem` 中 Mozilla 的根证书。来源没有的文件会留下 `.missing` 标记，7 天后再次查询，而无法连接的来源会暂停 2 分钟，不会拖慢另一个来源。调试服务器的 `net.https <url>` 会以相同的方式发出请求。

**系统设置** (`Services/ConsoleSettings.cs`)：以 Xbox 操作面板的主机设置（dash 2.0.17559）的方式读取和写入：通过 `ExGetXConfigSetting`/`ExSetXConfigSetting` 访问 XConfig 设置（用户类别 3、Xbox 类别 7）、视频驱动程序的选项 (`VdSetOption`)、`XAudioSetSpeakerConfig`、`XamSetCountry`、`NtSetSystemTime`、`XamSetConsoleFriendlyName`，以及用于遥控器的系统控制器。网络设置（`Services/NetworkSettings.cs`、`Native/XNet.cs`）通过 xam 的网络配置（`XnpLoadConfigParams`/`XnpSaveConfigParams`，然后是 `XnpConfig`；xam 把它以加密形式保存在 XConfig 类别 5 中）以及无线网卡的选项（`XNetGetOpt`/`XNetSetOpt`）进行；网络统计用主机的套接字进行测量，即对 `x1ds.xboxlive.com:3074` 的 UDP 回显、对 `networktest.xboxlive.com` 的上传，以及从 `speedtest.xboxlive.com` 的 HTTP 下载，与 Xbox 操作面板相同。系统信息 (`Services/SystemInfo.cs`) 用 `XeKeysGetKey`/`XeKeysGetConsoleID` 读取序列号和主机 ID，从内核的导出读取其版本，并以 Xbox 操作面板的方式组成客服代码，但 E 和 P 除外：应用程序调用 `XamPackageManagerGetAuthoritativeManifestVersion` 时会让主机崩溃，因此省略这两个代码。对于 HDMI 或 DVI 显示器，分辨率列表会加入 `VdEnumerateVideoModes` 提供的模式，无法列出这些模式时，则改为显示 HDTV 列表。分辨率会用 `VdSetDisplayModeOverride` 记录，然后 `VdSetDisplayMode` 会把输出切换到由设置和覆盖值决定的模式。项目结束时，内核会忘记覆盖值，只根据设置来决定模式，而在 HDMI 上，这样只会得到 60 Hz 的模式；因此设置无法得到的模式（50 Hz 的 576p、720p 或 1080p，或试用中的时序）会保存在 `Data\display-mode.txt` 中，每次启动时在打开显示之前重新设置 (`Services/DisplayModes.cs`)，并在更换线缆时丢弃。其列表，即 83 个时区、42 个区域和语言列表，位于 `ConsoleSettingsTables.cs` 中。然后 Silverdash360 会重新启动，以新的大小打开显示，而对于分辨率，会把旧的分辨率保存在 `Data\display-trial.txt` 中，除非在 10 秒内确认以新分辨率启动，否则就恢复旧的分辨率。从设置页面重新启动时，它会经由设置版块和系统设置 (`Data\settings-return.txt`) 回到该页面，因此 B 会沿原路返回。系统控制器的设置命令（遥控的 0x95）不使用回复缓冲区：`HalSendSMCMessage` 会在占用内核的情况下等待回复，而这些命令不会发送回复。调试服务器的 `xconfig.get <category> <setting> <size>` 和 `xconfig.av` 会读取它们。`display.state` 会给出输出的模式、线缆、视频标志和显示器接受的模式；`display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]` 会设置内核在该刷新率下有时序的任何模式，方式与显示设置相同（分辨率设置和线缆的时序，0x2B），说明仅凭设置能否得到该模式，应用它并重新启动（加上 `test` 时只查询）；`display.state` 会显示生效中的覆盖值；`display.regs <index> [count]` 会读取显示控制器的寄存器；`display.clear` 会清除覆盖值和已保存的模式。

**更新**：最新版本是在后台线程上，以 HTTPS 从 GitHub 的 API 获取，其 `Silverdash360-Xbox360-<version>.zip` 会下载到仪表板文件夹中的 `_release`，用版本的大小和 SHA-256 校验，并在那里解压。接着每个文件通过重命名放到其位置，被它替换的文件则移入 `bak`（系统允许对使用中的文件这样做）；新版本的 `files.txt` 中没有列出的 DLL 也会一并移入，因为主机的运行时会加载文件夹中的每个 DLL。失败时会把旧文件放回。然后仪表板会重新启动。调试服务器的 `update.check`、`update.verify` 和 `update.install` 可用来测试。

## 扩展 { #extending-it }

- **其他外观**：实现 `IDashboardShell`，并用 `ShellRegistry.Register` 以一个 ID 添加它；`Shell` 设置会选择下次启动时使用的外观（如果不是它认识的 ID，则启动中心）。外壳有自己的主页和任意数量的自有页面，并用 ID 命名其版块，供调试服务器和 `ShellFlows` 使用；它以自己的方式绘制 `Lists/` 中的列表，并通过 `DashboardContext` 打开共用页面。创建一个 `ShellFlows`，并告知何时显示和离开主页，这样欢迎界面、显示试用和更新就会像在中心里一样提供。外壳也可以作为插件单独构建：在 `default.xex` 旁边的 `Shells\` 中放一个程序集，带有 `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`，并引用 Silverdash 的构建而不复制它（Silverdash360-Blades 仓库就是一例）。这时设置中会出现“仪表板样式”；`default.xex` 旁边有名为 `shell-hub` 的文件时，无论设置为何都会启动中心。
- **新的中心版块**：实现 `IDashboardModule`（或派生自 `DashboardModule`）并把它添加到 `ModuleRegistry`，或在显示中心之前调用 `ModuleRegistry.Register`。版块要提供视图、标题、顺序和按钮说明，并用 `ForwardEdges` 把方向键的左右边缘交给中心。
- **新的基本设置**：将 `BasicSetting` 添加到 `BasicSettings.All`，并将 `Since` 设为比最新的高一。设置会列出它，而欢迎界面会在带来它的更新之后打开一次，并将它标记为新。
- **区分更多应用程序和游戏**：将 `ITitleClassifier` 添加到 `Library.Classifiers`。分类器会按顺序询问，第一个答案为准。
- **其他内容来源**：实现 `IContentSource`，例如列出网络共享上的内容包，并把它传给 `Library`。
- **新的项目视图**：套件的 `TileGrid` 接受任何 `ITileTemplate`。套件的 `RowTemplate` 会根据 `RowData` 描述制作行，而这里的 `CoverTileTemplate` 会制作封面。
