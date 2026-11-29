# 安装

Silverdash360 分为两部分：一个包含运行所需全部内容的基础包，来自 [Digiex 上的 Silverdash360 帖子](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)；以及覆盖在其上的最新更新文件，来自 [GitHub](https://github.com/Digiex/Silverdash360/releases/latest)。

## 需要的东西

- **能运行自制程序的 Xbox 360**（RGH 或 JTAG）。Silverdash360 没有为零售版主机签名，因此无法在零售版主机上启动。
- **将文件复制到主机的方法**，例如 FTP 客户端或 USB 驱动器。

## 1. 下载基础包

从 [Digiex 上的 Silverdash360 帖子](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 的第一楼下载基础包，例如 `Silverdash360-0.5.0-console.zip`，然后解压。其中有一个 `Silverdash360` 文件夹，包含 Silverdash360 所需的全部内容。

<a id="2-add-the-latest-update"></a>
## 2. 添加最新更新

基础包不会随每个版本更新，因此要把最新版本的文件添加进去。`Silverdash360` 文件夹旁边有两个脚本可以完成这件事：它们会从 GitHub 下载最新版本、检查它，并把文件放入文件夹：

- **Windows 10 或更高版本**：双击 `install_updates.cmd`。
- **macOS 12 或更高版本**：双击 `install_updates.command`。如果 macOS 提示无法检查它是否包含恶意软件，请右键点按它，选择 **打开**，然后再选一次 **打开**；或在终端中运行 `bash install_updates.command`。

当基础包的运行时不是原生映像所针对的那个时，它们会像主机自身的更新一样，不放入原生映像。每当有更新的版本时，请在把文件夹复制到主机之前再运行一次。

或者手动操作：

1. 从 GitHub 下载 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 的 zip，例如 `Silverdash360-0.5.0.zip`。
2. 将其中的所有内容解压到基础包的 `Silverdash360` 文件夹中，替换原有的文件。`LICENSE.md`、`INSTALL.txt` 和 `NativeImage.txt` 可以不放。

如果最新版本与基础包的版本相同，就没有需要添加的内容。

## 3. 复制到主机

通过 FTP 或 USB 驱动器，将 `Silverdash360` 文件夹复制到主机的硬盘，例如 `Hdd1:\Apps\Silverdash360`。

## 4. 启动

用你的文件管理器或启动器启动该文件夹中的 `default.xex`。首次启动时会出现欢迎界面，让你进行几项基本设置，例如随 Silverdash360 启动 FTP 服务器（请参阅 [欢迎界面](settings.md#welcome-screen)），并读取主机上的每个内容包；收藏很多时需要一两分钟。游戏和应用程序会随着读取逐个出现，之后的启动就很快。

Silverdash360 会把设置、读取的媒体库和下载的封面保存在 `default.xex` 旁边的 `Data` 文件夹中。删除 `Data` 就会从头开始。

## 下一步

- 只要你同意，新版本会自行安装：请参阅 [更新](updating.md)。
- 如需熟悉操作，请参阅 [基本操作](getting-around.md)。
- 如需自行构建 Silverdash360，或从它所运行的应用程序制作基础包，请参阅 [开发](development.md)。
