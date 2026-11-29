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

在 PC 上，基础包的 `install_updates.cmd`（Windows）或 `install_updates.command`（macOS）会把最新版本放入其 `Silverdash360` 文件夹，再复制到主机：请参阅 [添加最新更新](install.md#2-add-the-latest-update)。如需完全手动，请下载 [最新版本](https://github.com/Digiex/Silverdash360/releases/latest) 的 zip，将其中的内容复制到主机上 Silverdash360 文件夹中的文件上，替换它们。运行时文件保持不变。如果你是在自己制作的运行时上安装 Silverdash360，而不是基础包，且该运行时与 `NativeImage.txt` 所列的不同，请不要放入 `Silverdash360.ni.dll`：在其他运行时上有了它，Silverdash360 就无法启动。

0.1.0 版不会查找更新，因此从它更新到 0.1.1 或更高版本时，需要手动进行一次。

## 你的版本

设置中的 **版本** 会显示版本，例如 `0.1.1，构建 50 (提交 80c3ccc)`。
