# 安装 { #installing }

Silverdash360 只需从 [GitHub](https://github.com/Digiex/Silverdash360/releases/latest) 下载一个文件：其中是包含所需全部内容的文件夹，把它复制到主机即可。

## 需要的东西 { #what-you-need }

- **能运行自制程序的 Xbox 360**（RGH 或 JTAG）。Silverdash360 没有为零售版主机签名，因此无法在零售版主机上启动。
- **将文件复制到主机的方法**，例如 FTP 客户端或 USB 驱动器。

## 1. 下载 { #1-download-it }

在 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 页面下载 **`Silverdash360-Xbox360-<version>.zip`**，例如 `Silverdash360-Xbox360-1.0.0.zip`，并解压到一个名为 `Silverdash360` 的新文件夹中。

!!! note "该下载哪个文件？"
    每个版本都有几个 zip。无论是在主机上全新安装，还是手动更新，都只需要 `Silverdash360-Xbox360-<version>.zip`。

    - `AutoUpdate.zip` 供仍在运行 Silverdash360 0.5.0 或更早版本的主机使用：它们的更新程序会自行获取它，并迁移到新版本（请参阅 [更新](updating.md#from-050-or-older)）。请不要手动安装它。
    - `Silverdash360-<version>.zip` 包含同样的文件，供旧基础包的 `install_updates` 脚本使用。你不需要它。
    - `Silverdash360-Windows-<version>.zip` 是 PC 版的 Silverdash360：请参阅 [在 PC 上使用](pc.md)。

    不再需要 Digiex 的基础包：zip 中已包含全部内容，其许可证在 `LICENSE.md` 中，所含软件的许可证在 `THIRD-PARTY-NOTICES.md` 和 `licenses` 文件夹中。

## 2. 复制到主机 { #2-copy-it-to-the-console }

通过 FTP 或 USB 驱动器，将 `Silverdash360` 文件夹复制到主机的硬盘，例如 `Hdd1:\Apps\Silverdash360`。

## 3. 启动 { #3-start-it }

用你的文件管理器或启动器启动该文件夹中的 `default.xex`。首次启动时会出现欢迎界面，让你进行几项基本设置，例如随 Silverdash360 启动 FTP 服务器（请参阅 [欢迎界面](settings.md#welcome-screen)），并读取主机上的每个内容包；收藏很多时需要一两分钟。游戏和应用程序会随着读取逐个出现，之后的启动就很快。

Silverdash360 会把设置、读取的收藏库和下载的封面保存在 `default.xex` 旁边的 `Data` 文件夹中。删除 `Data` 就会从头开始。

## 下一步 { #next }

- 只要你同意，新版本会自行安装：请参阅 [更新](updating.md)。
- 如需熟悉操作，请参阅 [基本操作](getting-around.md)。
- 如果出现问题，请参阅 [故障排除](troubleshooting.md)。
- 如需自行构建 Silverdash360，请参阅 [开发](development.md)。
