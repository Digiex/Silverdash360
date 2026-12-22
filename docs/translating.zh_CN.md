# 翻译 { #translating }

Silverdash360 可以用任何有翻译的语言显示。它保存文字的方式与主机自身的应用程序（例如 Viaplay）相同：英文内置在 `Silverdash360.dll` 中，而每个翻译都是 `default.xex` 旁边的一个 `Strings.<language>.resources` 文件。翻译中还没有的字符串会以英文显示。

它有 Xbox 360 自身的操作面板所具备的每种语言的翻译，另外还有七种：

| | |
|---|---|
| 操作面板具备的 | 中文（简体和繁体）、荷兰语、法语、德语、意大利语、日语、韩语、挪威语、波兰语、葡萄牙语（巴西和葡萄牙）、俄语、西班牙语（拉丁美洲和西班牙）、瑞典语、土耳其语 |
| 其他 | 捷克语、丹麦语、芬兰语、希腊语、匈牙利语、斯洛伐克语、乌克兰语 |

这些翻译是由机器翻译生成的，因此需要母语人士审阅：非常欢迎提供修正（请参阅 [制作翻译](#making-a-translation)）。

## 显示哪种语言 { #which-language-is-shown }

设置和欢迎界面中的 **语言** 用来选择语言。默认的 **与主机相同** 会按主机自身的应用程序的方式选择：

1. 对于瑞典和挪威，以及主机没有该国语言菜单的国家，使用主机区域的语言：主机设为瑞典、挪威、丹麦、芬兰、希腊、匈牙利、斯洛伐克或捷克共和国时，无论其语言为何，都会使用瑞典语、挪威语、丹麦语、芬兰语、希腊语、匈牙利语、斯洛伐克语或捷克语。主机没有乌克兰这个区域，因此乌克兰语要在设置的语言中选择。
2. 主机的语言加上其国家，例如巴西葡萄牙语的 `pt-br`，然后是单独的语言 (`pt`)。
3. 都没有翻译时，使用英文。

选择其他语言会让 Silverdash360 以该语言重新启动。选择的语言会与其他设置一起保存；已不存在的翻译会改回使用主机的语言。

Silverlight 平台附带的控件，例如视频播放器的控制栏，也会使用相同的语言，来自运行时的 `Microsoft.Xbox.Strings.<culture>.resources`。运行时提供 18 种语言：丹麦语、荷兰语、英语、芬兰语、法语（法国和加拿大）、德语、意大利语、日语、韩语、挪威语、波兰语、葡萄牙语（巴西）、俄语、西班牙语（西班牙和墨西哥）、瑞典语和中文（香港）。其他语言请参阅 [平台的字符串](#the-platforms-strings)。

## 制作翻译 { #making-a-translation }

字符串位于 [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings)。`Strings.resx` 是英文。翻译是它的一份副本，以其语言命名：

1. 将 `Strings.resx` 复制为 `Strings.<code>.resx`，例如 `Strings.fi.resx`。代码是该语言的代码，使用小写：`fi`、`de`、`pt-br`。Silverdash360 会查找这些代码：

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    其他代码需要添加到 `src/Silverdash360/Core/Languages.cs` 中的 `Known`。

2. 翻译每个 `<value>`，`name` 则保持不变。每个字符串的 `<comment>` 会在不明显时说明它显示的位置。你省略的字符串会以英文显示，因此翻译可以一次完成一部分。
3. `Language.Name` 是该语言对自己的称呼，即语言列表中显示的名称：`suomi`、`Deutsch`（只在该语言会使用大写字母的地方使用大写）。

### 地区变体 { #regional-variants }

当一种语言在不同国家有差异时，一个文件是完整的语言，另一个以其国家命名的文件则只包含该国说法不同的部分。国家文件中的每个字符串优先于语言的字符串，而语言的字符串优先于英文：

| 文件 | |
|---|---|
| `Strings.es.resx` | 西班牙语，拉丁美洲的写法 |
| `Strings.es-es.resx` | 西班牙说法不同的部分：用 `vídeo` 代替 `video` |
| `Strings.pt.resx` | 葡萄牙语，巴西的写法 |
| `Strings.pt-pt.resx` | 葡萄牙说法不同的部分：用 `ecrã` 代替 `tela`，用 `ficheiro` 代替 `arquivo` |

设为某个国家的主机会选择其文件，因此设在西班牙的西班牙语主机会以 `es-es` 优先于 `es`，而设在墨西哥或阿根廷的主机会使用 `es`。每个文件的 `Language.Name` 会指出其变体，即语言列表中显示的名称：`español (España)`、`español (Latinoamérica)`。国家文件中只放不同的字符串，以及其 `Language.Name`；`tools/strings.py check` 会说明它有多少自己的字符串。

需要保持原样的内容：

- `{0}`、`{1}` 等，即放入的值：名称、大小、数量。它们可以在句子中移动位置。
- 页面底部的按钮说明 (`A select   B back`) 中的按钮名称：`A`、`B`、`X`、`Y`、`LB`、`RB`、`LT`、`RT`、`START` 和 `BACK`，以及会绘制成箭头的 `LEFT`、`RIGHT`、`UP` 和 `DOWN`。按过键盘或遥控器的按钮后，它们会显示为该设备的按钮。每个项目都以其按钮开头，项目之间以三个空格分隔：`A valitse   B takaisin`。提到按钮的句子 (`Press A to ...`) 也出于同样的原因，只保留一次按钮名称，并让它作为独立的词。
- `Controls.Keyboard.Letters` 是搜索键盘的按键，按顺序排列，每行十个：你的语言的字母，然后是数字，例如芬兰语或瑞典语的 `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789`。搜索会忽略重音，因此普通字母也能找到带重音的名称，而在搜索页面上按 Y 会打开主机自身的键盘，可输入其他任何字符。
- `Format.Date` 和 `Format.DateTime` 是日期的写法，使用 .NET 的自定义格式：芬兰语为 `dd.MM.yyyy` 和 `dd.MM.yyyy HH:mm`。保留代表各部分的字母（`dd`、`MM`、`yyyy`、`HH`、`mm`），只更改其顺序和中间的符号。

表示数量的字符串，对数量的每种形式各有一个键：英文为 `.One` 和 `.Other`（`{0} title`、`{0} titles`）。其他语言可能有其他形式：

| 语言 | 形式 |
|---|---|
| 大多数语言，例如德语、芬兰语、瑞典语、西班牙语、欧洲葡萄牙语 | `.One` (1)、`.Other` |
| 法语、巴西葡萄牙语 | `.One` (0 和 1)、`.Other` |
| 日语、韩语、中文、土耳其语 | 只有 `.Other` |
| 波兰语 | `.One` (1)、`.Few` (2 到 4、22 到 24...)、`.Many`（其余） |
| 俄语、乌克兰语 | `.One` (1、21、31...)、`.Few` (2 到 4、22 到 24...)、`.Many`（其余） |
| 捷克语、斯洛伐克语 | `.One` (1)、`.Few` (2 到 4)、`.Other` |

添加你的语言需要的形式，例如 `Shelf.Titles.Few`；语言没有的形式会使用 `.Other`。

## 试用 { #trying-it }

不必构建，`tools/strings.py` 就能制作 Silverdash360 读取的文件：

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

将它写出的 `Strings.fi.resources` 复制到主机上 Silverdash360 的文件夹中，放在 `default.xex` 旁边（例如通过 FTP），重新启动 Silverdash360，然后在 设置 > **语言** 中选择该语言。

构建 (`.\tools\Build.ps1`) 会自动把每个翻译放入包中，版本中也包含它们，因此更新也会带来翻译。

提交翻译前请先检查：

```
python tools/strings.py check
```

它会指出翻译中有英文没有的键，或字符串中的 `{0}` 与英文不同的情况，以及还有多少字符串是英文。对开发人员而言，它还会检查代码使用的每个键都在 `Strings.resx` 中，以及其中的每个键都有被使用。

以 Pull Request 提交翻译（请参阅 [参与贡献](contributing.md)），或将它附加到问题中。

## 平台的字符串 { #the-platforms-strings }

平台的控件有自己的字符串，即运行时的 `Microsoft.Xbox.Strings.<culture>.resources`。它们属于 Microsoft，来自捐赠应用程序，因此不在仓库中，但它们的翻译可以放入：将翻译以 `Microsoft.Xbox.Strings.<culture>.resx` 的名称放在 `src/Silverdash360/Strings/Microsoft.Xbox` 中，并包含语言和国家，例如 `cs-cz` 或 `pt-pt`。构建会把它们放在包中运行时的字符串旁边，而运行时已有的区域性，会以这里的翻译优先。

如需从运行时的英文开始，请在构建好运行时配置文件后运行：

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

它会将 `Microsoft.Xbox.Strings.en-us.resx` 写入 `src/Silverdash360/Strings/Microsoft.Xbox/base`，git 会忽略这个文件夹。把它从 `base` 中复制出来，按区域性重命名，然后翻译。以 `Runes` 结尾的键，即平台自身的键盘控件提供的字母，请保留为字母：在其中加入你的语言的字母 (`abcdefghijklmnopqrstuvwxyzåäö`)。

控件会先选择显示的语言加上主机国家的区域性（巴西主机上为 `pt-br`），然后是该语言常用的区域性 (`fi-fi`)，最后是 `en-us`。

平台的调试字符串，即其控件抛出的异常消息，会保持英文。运行时只会从 `Microsoft.Xbox.DebugStrings.resources` 读取它们，且不允许应用程序为它们选择其他语言。它们只会出现在日志中。`tools/strings.py sdk` 也会将它们以 `Microsoft.Xbox.DebugStrings.resx` 的名称写入 `base`，供你阅读。

## 测试是否全部都已翻译 { #testing-that-everything-is-translated }

`tools/strings.py pseudo` 会写出一种测试语言 `qps`：每个字符串都是英文，加上括号和重音。页面上没有这些标记的文字，就是还没有移入字符串中的文字。在 Debug 构建之后：

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

会将它写入包中，平台的控件也包含在内，因此 `.\tools\Run.ps1 -Install` 和 `tools\deploy.py` 会一并带上它；在 设置 > **语言** 中选择 **Pseudo [qps]**。调试服务器的 `lang.state` 会说明显示的是哪种语言以及它有多少字符串，而 `lang.pick <code>` 会为下次启动选择一种语言。

## 审阅翻译 { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review` 会在 xenia 中截取翻译的屏幕，排列中放的是测试收藏库，并检查每个屏幕中是否有放不下的文字：比可用空间更宽，因此在边缘被截断。在 Debug 构建之后：

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

它会把屏幕并排放在其文件夹 (`%TEMP%\silverdash-screenshots\review`) 中的 `index.html` 里，英文在前，每个放不下的文字都会列在其屏幕下方，附上其字符串的键，例如 `Settings.FileBrowser.Detail`，并在顶部列出全部。请将这类字符串缩短。调试服务器的 `ui.clipped` 会对屏幕上当前的内容进行相同的检查，也可以在主机上使用，适用于 xenia 无法显示的屏幕，例如系统设置。

## 中文、日文和韩文 { #chinese-japanese-and-korean }

主机的 Silverlight 运行时有日文和韩文 (Xbox JK) 以及繁体中文 (Xbox TC) 的字体，但没有简体中文的字体。Silverdash360 用 Noto Sans SC (SIL Open Font License) 显示简体中文，只保留其字符串使用的字符，位于 `src/Silverdash360/Assets/Fonts`。简体中文字符串更改后，请从 Noto Sans SC（[Google Fonts](https://github.com/google/fonts) 中的 `ofl/notosanssc`）重新制作：

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

字符串中有字体没有的字符时，`tools/strings.py check` 会指出来。

## 翻译文档 { #translating-the-docs }

这些页面也可以使用其他语言：页面的翻译放在它旁边，以其语言命名，例如 `docs/install.es.md` 是西班牙语的 `docs/install.md`，发布于 `/es/install/`。主页、安装和更新已翻译成应用程序支持的每种语言，西班牙语和葡萄牙语各只有一种（中文在这里是 `zh_TW` 和 `zh_CN`：网站的主题只接受字母和 `_` 作为语言名称）。翻译页面的链接请与英文页面保持一致（`install.md`、`images/home.webp`）：有相同语言的页面时会链接到该页面，没有时则链接到英文页面。屏幕上的名称请使用应用程序翻译中的名称。网站还没有的语言，要添加到 `mkdocs.yml` 中 `i18n` 插件的 `languages`，并附上其导航名称；如果主题没有该语言的全部用语 (Search docs、Previous、Next...)，则将主题的用语添加到 `tools/docs_theme_words.json`。

翻译页面上的屏幕截图使用其语言：用 `images/home.es.webp` 代替 `images/home.webp`。`tools/Screenshots.ps1` 会在 Debug 构建之后，在 xenia 中截取它们，排列中放的是测试收藏库：

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
