# 更新

Silverdash360 启动几秒后，在你暂时没有操作控制器时，会到 GitHub 查找新版本。主机需要连接互联网，但不需要 Xbox LIVE。

有新版本时，它会显示新版本的新内容并询问：

| 选项 | |
|---|---|
| **立即更新** | 下载新版本、安装并启动它。只需要几秒。 |
| **稍后**（或 B） | 下次启动 Silverdash360 时再询问。 |
| **跳过此版本** | 不再询问此版本。更新的版本仍会照常提供。 |

设置中的 **检查更新** 可以随时检查，也会提供你跳过的版本。

## 更新如何安装

在更改任何内容之前，会先将更新与 GitHub 上的版本核对：大小和 SHA-256 都必须一致。然后 Silverdash360 会把每个新文件放在要替换的文件旁边，将两者互换，然后重新启动。版本的原生映像 `Silverdash360.ni.dll`（用 [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen) 编译的 Silverdash360 代码，运行速度快得多）只有在主机具有其编译时所针对的运行时（即基础包的运行时）时才会放入；否则 Silverdash360 会将它省略，在没有它的情况下运行，速度较慢。如果某个步骤失败，会恢复旧文件，并照原样继续运行。`Data` 文件夹中的设置和媒体库保持不变。

## 手动更新

如果主机没有连接互联网，或要让 PC 上的 Silverdash360 副本保持最新，请在 PC 上更新基础包，再把它复制到主机。并非每个版本都有新的基础包，因此刚下载的基础包也需要更新。

使用基础包的脚本自动完成：其 `Silverdash360` 文件夹旁边有 `install_updates.cmd` 和 `install_updates.command`，它们会从 GitHub 下载最新版本、检查它，并把文件放入文件夹。

- **Windows 10 或更高版本**：双击 `install_updates.cmd`。
- **macOS 12 或更高版本**：双击 `install_updates.command`。如果 macOS 提示无法检查它是否包含恶意软件，请右键点按它，选择 **打开**，然后再选一次 **打开**；或在终端中运行 `bash install_updates.command`。

或者手动操作：

1. 从 GitHub 下载 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 的 zip，例如 `Silverdash360-0.5.0.zip`。
2. 将其中的所有内容解压到 `Silverdash360` 文件夹中，替换原有的文件。`LICENSE.md`、`INSTALL.txt` 和 `NativeImage.txt` 可以不放。

然后把 `Silverdash360` 文件夹复制到主机上，覆盖旧的文件夹，替换其中的文件。其 `Data` 文件夹中的设置和媒体库保持不变。每个基础包的运行时文件都相同，因此用这种方式更新的旧基础包和新的一样好用。

如果你是在自己制作的运行时上安装 Silverdash360，而不是基础包，且该运行时与 `NativeImage.txt` 所列的不同，请不要放入 `Silverdash360.ni.dll`：在其他运行时上有了它，Silverdash360 就无法启动。脚本会自动将它省略。

0.1.0 版不会查找更新，因此从它更新到 0.1.1 或更高版本时，需要手动进行一次。

## 你的版本

设置中的 **版本** 会显示版本，例如 `0.1.1，构建 50 (提交 80c3ccc)`。
