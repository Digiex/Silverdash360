# 开发 { #development }

Silverdash360 是用 C# 和 XAML 为 Xbox 360 的 Silverlight 平台编写的，并用 [Silverlight360](https://github.com/Digiex/Silverlight360) SDK 构建。

## 构建 { #building }

你需要 Silverlight360 所需的一切（请参阅其 [入门指南](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)），包括运行时配置文件（请参阅 [运行时](#the-runtime)）。首先，在克隆仓库后，在 PowerShell 中运行一次：

```powershell
.\tools\Configure.ps1
```

它会查找 Silverlight360：`-Sdk <folder>`、`SILVERLIGHT360` 环境变量、上次的配置，或此仓库旁边的 `Silverlight360` 克隆；都没有时，它会提议把它克隆到那里（`-CloneSdk` 则不询问）。接着它会运行 Silverlight360 自身的 `tools\Configure.ps1`，检查 MSBuild、Silverlight 3 SDK 和运行时配置文件，获取 XboxNGen 并查找 xenia-edge（或提议下载它）；`-MsBuild`、`-Xenia`、`-DonorApp`、`-Tag`、`-DownloadXenia`、`-SkipXboxNGen` 和 `-NonInteractive` 会传给它。然后它会下载 [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https) 的版本（包需要它才能使用 HTTPS），用其 SHA-256 校验，并解压到 `lib\Silverlight360.Https`（git 会忽略它）。最后它会检查此仓库其他工具需要的东西，这些全都是可选的，构建完全不需要：`tools\deploy.py`、`tools\screenshot.py` 和测试需要 Python 3.7 或更高版本，`tools\Release.ps1` 需要 GitHub CLI，文档需要 MkDocs。它找到的内容会写入 `config.json`（git 会忽略它），因此其他工具不需要 `-Sdk`；`.\tools\Configure.ps1 -Show` 会把它打印出来。安装了它报告缺少的东西后，或要更新 XboxNGen 时，请再运行一次。

然后：

```powershell
.\tools\Build.ps1 -Debug
```

每个构建都是以下两种之一：

- `-Debug` 启动时调试服务器为开启（请参阅下文），输出到 `src\Silverdash360\bin\Debug\xbox\`。`tools\deploy.py`、`tools\Run.ps1` 和测试会使用它。
- `-Release` 启动时调试服务器为关闭，直到 设置 > **调试服务器** 开启它，输出到 `src\Silverdash360\bin\Release\xbox\`。提供给他人的构建就是这种。`tools\Run.ps1 -Release` 会运行它。

两者都会用 [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) 将 `Silverdash360.dll` 编译为原生映像 `Silverdash360.ni.dll`（与 SDK 的 `Build-XboxApp.ps1` 默认的做法相同；请参阅其 [原生映像](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) 页面），让仪表板的代码以编译后的形式运行，而不是通过运行时的 IL 解释器：在主机上，其基准测试的速度快了数十到数百倍。这会运行 `tools\Configure.ps1` 设置的 [xenia-edge](https://github.com/has207/xenia-edge)（提交 1198c6b 或更高版本）一分钟左右，且在另一个 xenia-edge 运行时无法进行。`-NoNGen` 会在不制作映像的情况下构建，速度更快；该包会以解释方式运行。映像未经签名，而 Silverdash360 运行的主机允许这样做。

映像与制作它的 `Silverdash360.dll` 完全绑定：留在较新的 `Silverdash360.dll` 旁边的旧映像，会让运行时在启动时停止。构建一定会有匹配的映像，或者完全没有，而当 `tools\deploy.py`、`tools\Run.ps1 -Install` 和应用内更新所放入的内容没有映像时，它们会将已安装的映像重命名或删除。加载映像时，设置中会列出 **XboxNGen**，这是 XboxNGen 的许可证所要求的。

`-AppOnly` 只会将 Silverdash360 自身的文件写入 `bin\<Debug|Release>\app\`，不含运行时，但包含原生映像。映像会先在整个包中制作，该包会留在 `bin\<Debug|Release>\xbox\` 中，且只适用于从与 SDK 配置文件相同的捐赠应用程序所制作的运行时（Plex 的，与基础包相同）；`-NoNGen` 会将它省略。`-Sdk` 可选择 `Configure.ps1` 找到的 SDK 以外的其他 SDK，与 `SILVERLIGHT360` 环境变量的作用相同。

包会以 SDK 运行时配置文件来源的项目（默认为 Plex）的身份运行，因此启动方式与该应用程序相同。调试服务器在端口 4601 上监听，没有密码，这就是 Release 构建将它关闭的原因：开启它会让网络上的任何人都能控制仪表板。

## 运行时 { #the-runtime }

Silverdash360 在主机自身的应用程序所附带的 Silverlight 平台上运行：运行时（`default.xex`、`xcoreclr.dll`、`agcore.dll` 等）及其框架程序集。它们属于 Microsoft 和捐赠应用程序，因此 GitHub 上的版本只包含 Silverdash360 自身的文件，用户则从 [Digiex 帖子](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 的基础包获取运行时（请参阅 [安装](install.md)）。如需构建 Silverdash360 或制作基础包，请从已解压的 Xbox 360 版 Plex 应用程序 0.0.0.7 版自行制作运行时；[Silverlight360 入门指南](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) 说明了从哪里获取以及如何解压。在 Silverlight360 文件夹中的 PowerShell 运行：

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

运行时就是它制作的 `runtime\plex-2015\package` 文件夹，只需制作一次，适用于 Silverdash360 的每个版本。构建会把它与 Silverdash360 的文件放在一起；把版本 zip 中的文件复制到该文件夹的副本上也一样。包的 `default.xex` 是平台的，经过修改以去掉捐赠应用程序的项目，因此只能在能运行自制程序的主机上启动。

## 版本 { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1` 会制作 Silverdash360 自身文件的 Release 构建（`Build.ps1 -Release -AppOnly`，即 SDK 的 `XboxAppOnly` 列出的文件），将它们连同 `INSTALL.txt` 压缩成 zip，并在 GitHub Releases 上发布，以上个版本之后的提交作为说明。zip 中没有 `default.xex`、运行时或框架程序集，也没有它们的映像：这些属于 Microsoft 和捐赠应用程序，若其中有任何一个，脚本就会停止，因此安装的人要把它覆盖在基础包或自己的运行时配置文件上。

zip 中也一定会有其 `Silverdash360.dll` 的原生映像（由构建在整个 Release 包中制作），以及 `NativeImage.txt`，即制作映像时所针对的运行时：运行时的每个原生映像和 `xcoreclr.dll`，以及各自的大小。基础包的运行时就是这个（Plex 的）。应用内更新只有在仪表板文件夹中的文件与记录一致时，才会安装映像；否则会将映像省略，仪表板会以解释方式运行。`INSTALL.txt` 会说明在其他运行时上要手动将它省略。

每个版本的版本号都比上一个高，并标记为 `v<version>`。当 `Silverdash360.csproj` 中的 `Silverdash360Version` 高于上一个版本时，就使用它，因此可以手动设置次版本或主版本；否则脚本会将上一个版本的修订号加一（或加在 `-Bump Minor` 或 `-Bump Major` 指定的部分）。新版本会提交到项目文件并推送该提交，让版本从它构建和标记；在此之前的所有内容都必须已提交并推送。版本的标题包含设置中显示的构建号。脚本需要已登录的 GitHub CLI (`gh`)。`-DryRun` 会显示版本、构建 zip 并显示说明，但不会提交、推送或发布。`-Highlight 'Huge performance improvements'` 会在说明顶部、提交的上方加入几行文字；更新界面会显示说明的前几行。`-NotesFile <file>` 会使用为仪表板用户编写的 Markdown 说明文件，而不是提交；更新界面会以纯文本显示其前 12 行，因此请把最重要的内容放在最前面，每项一行。

`.\tools\Release.ps1 -Console` 会制作 [Digiex 帖子](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 提供的基础包，不会发布任何版本：整个 Release 包，包括运行时，放在一个 `Silverdash360` 文件夹中（`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`），用来复制到主机。它包含捐赠应用程序和 Microsoft 的文件，因此发布在 Digiex 上，而不是 GitHub 上。在文件夹旁边有 `install_updates.cmd` 和 `install_updates.command` (`tools\package`)，它们会下载最新的 GitHub 版本，并像仪表板自身的更新一样把其文件放入文件夹：用 GitHub 的 SHA-256 校验，不含 `INSTALL.txt`，并且在运行时与 `NativeImage.txt` 所列的不同时不放入原生映像。

## 文档 { #the-documentation }

这个网站就是 `docs` 文件夹，用 [MkDocs](https://www.mkdocs.org/) (`mkdocs.yml`) 构建。推送到 `master` 且更改了它时，会将它发布到 GitHub Pages (`.github/workflows/docs.yml`)。如需预览：

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## 调试服务器和测试 { #debug-server-and-tests }

调试服务器开启时（Debug 构建从启动起就开启；Release 构建则在 设置 > **调试服务器** 开启它之后），它会在 TCP 端口 4601 上接受命令，每个命令一行，并以一行 JSON 响应：收藏库的内容、直接调用的主机函数、内存、日志、屏幕上的内容、按钮按下、帧率，以及仪表板自身工作的基准测试。设置中会显示其地址。此设置会被保存，因此部署在已开启它的构建上的新构建，启动时也会开启它；它没有密码，因此开启时网络上的任何人都能控制仪表板。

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

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot` 会为 xenia 提供专用的内容文件夹，让仪表板可以在一组已知的内容包上试用，而不影响 xenia 自己的内容（请参阅 [Testing in xenia](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md)）。仪表板需要下列 XAM 函数，xenia-edge 目前还没有；它们位于 `pr-dashboard-content` 分支，准备向 xenia-edge 提出。

| 函数 | 仪表板的用途 |
|---|---|
| `XamContentAggregateCreateEnumerator` | 每个项目的每个内容包，与主机的操作面板列出的相同 |
| `XamContentGetMetaDataInternal` | 内容包标头中的名称、说明和图片 |
| `XamContentLaunchImageInternalEx` | 启动内容包 |

xenia 的硬盘只有其 `Content` 文件夹，因此从 `bin\Debug\xbox` 运行的构建无法保存其收藏库、图片或日志。如需让它保存，请将它安装在内容文件夹下：`-Install` 会把构建复制到 `<ContentRoot>\Silverdash360` 并从那里运行，仪表板会发现自己位于 `/Hdd1/Content/Silverdash360`，并把数据保存在旁边的 `Data` 中。`-Fresh` 会先删除那个 `Data`，就像全新安装一样。

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### 文档的屏幕截图 { #screenshots-for-the-docs }

`tools/docs_screenshots.py` 会从运行中的仪表板截取文档的屏幕截图；`tools/Screenshots.ps1` 会在 xenia 中进行，一次一种语言，就像主机设为该语言和使用该语言的国家一样，并使用测试收藏库的项目：

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

英文的是 `docs/images/<name>.webp`，其他语言的是 `<name>.<language>.webp`，由该语言的文档页面显示（[翻译文档](translating.md#translating-the-docs)）。

### 测试收藏库 { #the-test-library }

为了在安装内容很少的地方（例如 xenia）用任意大小的收藏库试用 UI，Debug 构建提供测试收藏库：为真实项目虚构的内容包，与主机自身的内容包一起列出。排列、筛选、搜索、存储和项目页面会把它们当作真实的内容包，其封面和详细信息也会按 Title ID 从 x360db 和 xdb 获取，与任何项目相同。它们并不存在于任何驱动器上，因此启动其中一个只会说明它在测试收藏库中，而且它们不会保存在收藏库缓存中。

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary`（或调试服务器的 `library.test`，在主机上也可使用）接受每种类型的项目数量：Xbox 360 游戏、Arcade、特色游戏和 XNA、第一代 Xbox 游戏和应用程序，这里每种最多 50 个，或 `all` 表示全部，约 7,000 个，或 `off`。`library.test` 会立即重新读取收藏库。在 xenia 中，每种类型请保持在 300 个左右：超过时，xenia 会在读取收藏库期间以 "Overflowed stackpoints" 停止，主机则不会（主机上每种类型显示 1,000 个，约 3,800 个项目，与其自身的项目并列）。前 12 款游戏各有一个附加内容、一个游戏更新和一个存档，供项目页面的内容使用。它们位于专用的存储设备上，即排列选项中的 **测试收藏库**。

这些项目位于 `tests/library/TestLibrary.tsv`，由 `tools/test_library.py` 制作：Xbox 360 游戏来自 x360db 的 `games.json`，第一代 Xbox 游戏来自 xdb，应用程序则来自已解压的应用程序转储（`--apps <folder>`，每个应用程序的文件夹及其 `default.xex`，用 xextool 读取）。再运行一次即可更新这些项目。

如需在启动时登录档案，请在 `-ExtraArgs` 中传入 `--logged_profile_slot_0_xuid=<offline XUID>`；xenia 会把收到的标志保存在其配置中，因此要清除那一行，才能再次以没有人登录的状态启动。仪表板运行时的登录和注销，使用 xenia 的 Profile 菜单。

仪表板会把它所做的事以 `(DbgPrint) [Silverdash] ...` 写入 xenia 的日志。如需使用 FTP 服务器，请用 `--systemlink_transport=off` 运行（例如 `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`）：否则 xenia 的 System Link 模拟会承载仪表板的套接字，PC 上就不会有任何东西在监听。xenia 会把端口 21 移到 10021，而那里的硬盘只有其 `Content` 文件夹。

## 工作原理 { #how-it-works }

一切都是 C#。主机自身的函数通过按序号的 `DllImport` 调用，结构以固定的大端缓冲区传递：`NativeBuffer` 和 `BigEndian`，来自 Silverlight360 的通用库 Silverlight360.Common（[其文档](https://digiex.github.io/Silverlight360/common-library/)），SDK 的构建会引用它，并把它与其自己的原生映像一起打包在 `Silverdash360.dll` 旁边。

```
src/Silverdash360/
  Native/     DllImports into xam.xex and xboxkrnl.exe
  Model/      ContentItem (one package), ContentMetadata (its header), TitleEntry, Gamer, ...
  Core/       Logging, background work, UiIdle (work that waits for the user), a JSON reader
  Services/   Library, LibraryCache, ProfileService, ImageService, ThemeService, UpdateService, ...
    Files/    XboxFileSystem: the drives as one tree of paths
    Ftp/      FtpServer and FtpSession (the sockets: Services/NetSockets.cs)
    Media/    MediaService, the drive, DLNA and downloaded video sources, the local media server, an HTTP client
  Controls/   TileGrid (the virtualized grid), tile templates, OnScreenKeyboard, Theme
  Modules/    The hub's sections and the registry they're listed in
  Pages/      Hub, title details, search, storage, media, the player, pictures, files, themes, updates
  Debugging/  The debug server and its commands, on by default in Debug builds
tests/        The tests that run over the debug server, and a client for it
```

收藏库的读取方式与主机的操作面板相同：

1. **内容**：对每个项目使用 `XamContentAggregateCreateEnumerator`，分别针对公共内容和已登录的档案，返回 0x200 字节的 `XCONTENT_DATA_INTERNAL` 记录：首次启动或完整刷新时读取所有类型，否则只读取会启动游戏和应用程序的类型（请参阅下文）。
2. **元数据**：对每个内容包使用 `XamContentGetMetaDataInternal`，获取名称、说明、发行商、版本、大小和缩略图。
3. **档案**：`XamUserGetSigninInfo`、用于玩家名片的 `XamUserReadProfileSettings`、`XamUserCreateTitlesPlayedEnumerator` 和 `XamUserCreateAchievementEnumerator`，以及用于游戏图标和玩家图片的 `XamReadTile`。
4. **启动**：在确认内容包没有部分下载或损坏后，用内容包的记录调用 `XamContentLaunchImageInternalEx`。来自 Apps 或 Games 文件夹的可执行文件，用 `XamLoaderLaunchTitleEx` 和标志 0 启动，并以其文件夹作为 D: 驱动器。
5. **FTP**：主机的 Winsock（`Socket`: `Services/NetSockets.cs`）在专用的线程上运行，并在驱动器的设备路径上使用内核的文件调用。

`LibraryCache` 会把记录和标头元数据保存在仪表板安装文件夹的 `Data` 文件夹中：主机的内容包以及 Apps 和 Games 的可执行文件，无论谁登录都相同，保存在 `library.bin` 中；每个档案自己的内容包（其存档和主题）则保存在 `Profiles\<offline XUID>.bin` 中。只要档案的枚举找到了某个内容包，它就属于该档案，无论其记录中的 XUID 是什么。启动时会先显示已保存的收藏库，即主机的内容包加上已登录档案的内容包。接着只重新列出会启动游戏和应用程序的类型，以及光盘安装和主题：在主机上，每列出一种类型就要花费超过 2 秒，无论它有多少内容包，另外每个内容包约 16 毫秒，而这些类型的内容包只占数千个中的几百个。这九种类型会同时列出，每种一个线程，因为主机的枚举可以重叠：依次进行要 25 秒，同时进行只要 13 秒（调试服务器的 `library.types` 会为两者计时）。附加内容、存档、虚拟形象物品、视频等则保持已保存的状态；项目的页面会重新列出该项目的内容包（包含应用程序的附加内容，例如 Air Band，会保留在其中找到的内容），而设置中的 **刷新收藏库** 会列出所有内容。只有文件中没有记录的内容包才会读取其标头。没有人登录时，只会显示主机的内容包。从指南登录或注销档案时，只会更改档案的部分：读取新档案的文件和枚举，重新构建它和旧档案涉及的项目（只有游玩统计和存档更改时则复制），主机的内容包则保持不变。在刷新期间登录，会暂停刷新，直到显示档案为止。调试服务器的 `library.profile` 会逐步为该过程计时，并与完整构建的结果比对。读取收藏库、图片和 Marketplace 会在用户移动时暂停 (`UiIdle`)，而保存时会先写入新文件再替换旧文件，因此在中途启动游戏也不会丢失数据。

**主题**：正在使用的主题会按档案保存在 `Data\CurrentTheme\<offline XUID>` 中：其壁纸和从第一张壁纸算出的色彩，并用 `theme.txt` 指出主题的名称（`package:<title>/<file>` 或 `builtin:<n>`）。启动时只会读取档案的主题选择；当它指向保存的主题时，壁纸和色彩会从那里获取，不必挂载内容包或重新采样壁纸。主题文件不会更改，因此只需比对名称。内置主题的列表只有在主题选择器需要时，才会从 DashPack（主机上为 `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`）读取。在 Xbox 操作面板中制作的图片主题，会以原始像素而不是 JPEG 保存其壁纸：` RGB`、以大端字表示的宽度和高度，然后是逐行的红、绿、蓝字节；`WallpaperImage` 会在后台把它们转换为 `WriteableBitmap` 的像素。选择的主题也是每个档案各自的，没有人登录时也有自己的，保存在 `Data\ThemeChoice\<offline XUID or Nobody>.txt` 中；没有选择的档案会跟随 Xbox 操作面板的主题，而没有人登录时则是 Silverdash 自身的外观。编辑器中的主题按档案保存在 `Data\CustomTheme` 中，为所有人保存的则保存在 `Data\SavedThemes` 中。

**媒体**：平台的播放器只能从 URI 播放，因此仪表板会在主机自身通过 HTTP 将驱动器上的文件提供给它（端口 4602，每个 URL 中都有每次启动时生成的密钥）。媒体服务器的文件也会经过同一个服务器，因为播放器不会从其他机器播放。媒体服务器通过 SSDP 搜索找到，并通过其 ContentDirectory 浏览；`tests/dlna_server.py` 是一个用来试用的小型服务器。

**图片** (`Services/MarketplaceArt.cs`)：封面、背景、横幅和图标优先来自 [x360db](https://github.com/xenia-manager/x360db)，即其在 GitHub Pages 上的副本（`titles/<title ID>/artwork/`；第一代 Xbox 游戏的图片位于其 Xbox Originals 版本之下，与 Marketplace 相同），保存为 `Data\Art\<title ID>\x360db-<file>`，用于尚未保存来自 Marketplace 版本的内容（已保存的 Marketplace 图片会保留）。x360db 没有的第一代 Xbox 游戏封面来自 [xdb](https://github.com/xemu-project/xdb)，即其封面的 256 x 365 缩略图（`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`，因此 4D530002 是 `MS/002`），使用游戏自身的 ID，保存为 `xdb-boxartlg.jpg`；两者都没有时，以及屏幕截图，则来自 Xbox Marketplace（`download.xbox.com` 和目录，通过 HTTP）。项目的详细信息（其名称、说明、类型、开发商、发行商和发行日期）也来自 x360db 的 `info.json`，保存为 `x360db-info.json`，只有 x360db 没有的项目才来自目录。GitHub 只提供 HTTPS。平台的 `HttpWebRequest` 支持 HTTPS，但只能使用主机旧有的证书颁发机构（目前可连接到 `api.github.com` 和 GitHub Pages，但连接不到 `github.com` 或 `example.com`），而且只能在 UI 线程上使用，因此改为通过 [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https)：基于 Mbed TLS、支持 TLS 1.2 和 1.3 的 libcurl，以 `https360.dll` 的形式与 `cacert.pem`（Mozilla 的根证书）一起放在 `default.xex` 旁边，通过项目引用的 `Silverlight360.Https.dll` 中的 `HttpsClient` 调用。应用程序以 16 MB 的堆启动它 (`App.xaml.cs`)，而不是库的 96 MB。`tools\Configure.ps1` 会从其 GitHub 版本下载它们，用其 SHA-256 校验，放入 `lib/Silverlight360.Https`（git 会忽略它）；更新的版本只需更改那里的 `$httpsVersion` 和 `$httpsSha256`。它加载于 0x8D000000，这是主机上 Silverlight 应用程序进程中空闲的基址。来源没有的文件会留下 `.missing` 标记，7 天后再次查询，而无法连接的来源会暂停 2 分钟，不会拖慢另一个来源。调试服务器的 `net.https <url>` 会通过 Silverlight360.Https 发出请求。`net.dropin` 会为 `https://` 注册 Silverlight360.Https 的替代组件 (`HttpsRequestCreator`)，直到仪表板重新启动，让 `net.fetch`（`HttpWebRequest`）和 `net.webclient`（`WebClient` GET，有正文时则为 POST）通过它进行；仪表板本身不会注册它。

**系统设置** (`Services/ConsoleSettings.cs`)：以 Xbox 操作面板的主机设置（dash 2.0.17559）的方式读取和写入：通过 `ExGetXConfigSetting`/`ExSetXConfigSetting` 访问 XConfig 设置（用户类别 3、Xbox 类别 7）、视频驱动程序的选项 (`VdSetOption`)、`XAudioSetSpeakerConfig`、`XamSetCountry`、`NtSetSystemTime`、`XamSetConsoleFriendlyName`，以及用于遥控器的系统控制器。网络设置（`Services/NetworkSettings.cs`、`Native/XNet.cs`）通过 xam 的网络配置（`XnpLoadConfigParams`/`XnpSaveConfigParams`，然后是 `XnpConfig`；xam 把它以加密形式保存在 XConfig 类别 5 中）以及无线网卡的选项（`XNetGetOpt`/`XNetSetOpt`）进行；网络统计用主机的套接字进行测量，即对 `x1ds.xboxlive.com:3074` 的 UDP 回显、对 `networktest.xboxlive.com` 的上传，以及从 `speedtest.xboxlive.com` 的 HTTP 下载，与 Xbox 操作面板相同。系统信息 (`Services/SystemInfo.cs`) 用 `XeKeysGetKey`/`XeKeysGetConsoleID` 读取序列号和主机 ID，从内核的导出读取其版本，并以 Xbox 操作面板的方式组成客服代码，但 E 和 P 除外：应用程序调用 `XamPackageManagerGetAuthoritativeManifestVersion` 时会让主机崩溃，因此省略这两个代码。对于 HDMI 或 DVI 显示器，分辨率列表会加入 `VdEnumerateVideoModes` 提供的模式，但它会回调托管代码，而主机的运行时拒绝这样做（xenia 的显示器根本走不到这一步）；因此改为显示 HDTV 列表。分辨率会用 `VdSetDisplayModeOverride` 记录，供显示器下次启动时使用。其列表，即 83 个时区、42 个区域和语言列表，位于 `ConsoleSettingsTables.cs` 中。Xbox 操作面板会重置自己的显示来应用视频设置；Silverdash360 则改为重新启动，而对于分辨率，会把旧的分辨率保存在 `Data\display-trial.txt` 中，除非在 10 秒内确认以新分辨率启动，否则就恢复旧的分辨率。从设置页面重新启动时，它会经由设置版块和系统设置 (`Data\settings-return.txt`) 回到该页面，因此 B 会沿原路返回。系统控制器的设置命令（遥控的 0x95）不使用回复缓冲区：`HalSendSMCMessage` 会在占用内核的情况下等待回复，而这些命令不会发送回复。调试服务器的 `xconfig.get <category> <setting> <size>` 和 `xconfig.av` 会读取它们。

**更新**：最新版本是在后台线程上，通过 Silverlight360.Https（请参阅 **图片**）以 HTTPS 从 GitHub 的 API 获取，zip 则从版本的下载地址获取，并跟随其重定向到 GitHub 的文件存储。0.1.4 和更早的版本通过平台的 `HttpWebRequest` 获取，它能用主机自身的证书颁发机构连接到 GitHub 的 API；如果 GitHub 的证书改用主机不认识的颁发机构，Silverlight360.Https 仍能让更新正常工作。zip 会用版本的大小和 SHA-256 校验，其文件以 `.new` 的名称写在仪表板的文件旁边，每个运行中的文件重命名为 `.old`（系统允许对使用中的文件这样做），再把新文件放到其位置；失败时会把旧文件放回。版本的原生映像只有在其 `NativeImage.txt` 记录的运行时上才会放入；没有映像时，更新也会把已安装的 `Silverdash360.ni.dll` 重命名为 `.old`，仪表板会以解释方式运行。仪表板会重新启动，下次启动时会删除 `.old` 文件。Debug 构建不会自行检查更新；调试服务器的 `update.check`、`update.verify` 和 `update.install` 可用来测试。

## 扩展 { #extending-it }

- **新的中心版块**：实现 `IDashboardModule`（或派生自 `DashboardModule`）并把它添加到 `ModuleRegistry`，或在显示中心之前调用 `ModuleRegistry.Register`。版块要提供视图、标题、顺序和按钮说明，并用 `ForwardEdges` 把方向键的左右边缘交给中心。
- **新的基本设置**：将 `BasicSetting` 添加到 `BasicSettings.All`，并将 `Since` 设为比最新的高一。设置会列出它，而欢迎界面会在带来它的更新之后打开一次，并将它标记为新。
- **区分更多应用程序和游戏**：将 `ITitleClassifier` 添加到 `Library.Classifiers`。分类器会按顺序询问，第一个答案为准。
- **其他内容来源**：实现 `IContentSource`，例如列出网络共享上的内容包，并把它传给 `Library`。
- **新的项目视图**：`TileGrid` 接受任何 `ITileTemplate`。`RowTemplate` 会根据 `RowData` 描述制作行，而 `CoverTileTemplate` 会制作封面。
