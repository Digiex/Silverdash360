# 번역하기 { #translating }

Silverdash360은 번역이 있는 어떤 언어로도 표시할 수 있습니다. 텍스트는 본체 자체의 앱(예: Viaplay)과 같은 방식으로 보관합니다. 영어는 `Silverdash360.dll`에 들어 있고, 각 번역은 `default.xex` 옆의 `Strings.<language>.resources` 파일입니다. 번역에 아직 없는 문자열은 영어로 표시됩니다.

Xbox 360 자체의 대시보드에 있는 모든 언어와 일곱 개 언어의 번역이 더 있습니다.

| | |
|---|---|
| 대시보드의 언어 | 중국어(간체와 번체), 네덜란드어, 프랑스어, 독일어, 이탈리아어, 일본어, 한국어, 노르웨이어, 폴란드어, 포르투갈어(브라질과 포르투갈), 러시아어, 스페인어(라틴 아메리카와 스페인), 스웨덴어, 터키어 |
| 추가 | 체코어, 덴마크어, 핀란드어, 그리스어, 헝가리어, 슬로바키아어, 우크라이나어 |

기계 번역으로 만들었으므로 원어민의 검토가 필요합니다. 수정을 매우 환영합니다([번역 만들기](#making-a-translation) 참조).

## 표시되는 언어 { #which-language-is-shown }

설정과 시작 화면의 **언어**에서 고릅니다. 기본값인 **본체와 같음**은 본체 자체의 앱과 같은 방식으로 고릅니다.

1. 스웨덴과 노르웨이, 그리고 본체에 메뉴 언어가 없는 나라에서는 본체의 지역/국가의 언어: 본체가 스웨덴, 노르웨이, 덴마크, 핀란드, 그리스, 헝가리, 슬로바키아, 체코로 설정되어 있으면, 언어와 상관없이 스웨덴어, 노르웨이어, 덴마크어, 핀란드어, 그리스어, 헝가리어, 슬로바키아어, 체코어. 본체에는 우크라이나가 없으므로, 우크라이나어는 설정의 언어에서 고릅니다.
2. 본체의 언어와 나라(예: 브라질의 포르투갈어는 `pt-br`), 다음으로 언어만(`pt`).
3. 어느 번역도 없으면 영어.

다른 언어를 고르면 Silverdash360이 그 언어로 다시 시작합니다. 고른 언어는 다른 설정과 함께 보관되며, 더 이상 없는 번역은 본체의 언어로 돌아갑니다.

동영상 플레이어의 막대처럼 Silverlight 플랫폼에 딸린 컨트롤도 같은 언어를 따르며, 런타임의 `Microsoft.Xbox.Strings.<culture>.resources`에서 가져옵니다. 런타임에는 18개 언어가 있습니다. 덴마크어, 네덜란드어, 영어, 핀란드어, 프랑스어(프랑스와 캐나다), 독일어, 이탈리아어, 일본어, 한국어, 노르웨이어, 폴란드어, 포르투갈어(브라질), 러시아어, 스페인어(스페인과 멕시코), 스웨덴어, 중국어(홍콩)입니다. 다른 언어는 [플랫폼의 문자열](#the-platforms-strings)을 참조하세요.

## 번역 만들기 { #making-a-translation }

문자열은 [`src/Silverdash360/Strings`](https://github.com/Digiex/Silverdash360/tree/master/src/Silverdash360/Strings)에 있습니다. `Strings.resx`가 영어입니다. 번역은 그 사본에 언어 이름을 붙인 것입니다.

1. `Strings.resx`를 `Strings.<code>.resx`(예: `Strings.fi.resx`)로 복사합니다. 코드는 언어의 코드이며 소문자입니다: `fi`, `de`, `pt-br`. Silverdash360은 다음을 찾습니다.

    `ar` `bg` `ca` `cs` `da` `de` `el` `en-gb` `es` `es-es` `es-mx` `et` `fi` `fr` `fr-ca` `he` `hr` `hu` `id` `is` `it` `ja` `ko` `lt` `lv` `nb` `nl` `pl` `pt` `pt-br` `pt-pt` `ro` `ru` `sk` `sl` `sr` `sv` `th` `tr` `uk` `vi` `zh-hans` `zh-hant` `zh`

    다른 언어는 `src/Silverdash360/Core/Languages.cs`의 `Known`에 추가해야 합니다.

2. 각 `<value>`를 번역하고, `name`은 그대로 둡니다. 각 문자열의 `<comment>`에는 분명하지 않을 때 그 문자열이 어디에 표시되는지 적혀 있습니다. 빼놓은 문자열은 영어로 표시되므로, 번역은 조금씩 해도 됩니다.
3. `Language.Name`은 언어 목록에 표시되는 그 언어 자체의 이름입니다: `suomi`, `Deutsch`(그 언어가 대문자로 쓰는 경우에만 대문자).

### 지역별 변형 { #regional-variants }

언어가 나라마다 다른 경우, 한 파일은 언어 전체이고, 나라 이름을 붙인 다른 파일에는 그 나라에서 다르게 말하는 것만 들어 있습니다. 나라 파일의 각 문자열이 언어 파일보다 앞서고, 언어 파일이 영어보다 앞섭니다.

| 파일 | |
|---|---|
| `Strings.es.resx` | 라틴 아메리카에서 쓰는 스페인어 |
| `Strings.es-es.resx` | 스페인에서 다르게 말하는 것: `video` 대신 `vídeo` |
| `Strings.pt.resx` | 브라질에서 쓰는 포르투갈어 |
| `Strings.pt-pt.resx` | 포르투갈에서 다르게 말하는 것: `tela` 대신 `ecrã`, `arquivo` 대신 `ficheiro` |

나라로 설정된 본체는 그 나라의 파일을 고르므로, 스페인의 스페인어 본체는 `es` 위에 `es-es`를, 멕시코나 아르헨티나의 본체는 `es`를 보여 줍니다. 각 파일의 `Language.Name`은 언어 목록에 표시되는 대로 그 변형의 이름을 붙입니다: `español (España)`, `español (Latinoamérica)`. 나라 파일에는 다른 문자열과 그 `Language.Name`만 넣으세요. `tools/strings.py check`는 그 파일 자체의 문자열이 몇 개인지 알려 줍니다.

그대로 둘 것:

- `{0}`, `{1}` 등, 들어가는 값: 이름, 크기, 개수. 문장 안에서 위치는 옮길 수 있습니다.
- 페이지 아래쪽의 버튼 안내(`A select   B back`)에서 버튼 이름: `A`, `B`, `X`, `Y`, `LB`, `RB`, `LT`, `RT`, `START`, `BACK`, 그리고 화살표로 그려지는 `LEFT`, `RIGHT`, `UP`, `DOWN`. 키나 리모컨의 버튼을 누른 뒤에는 그 장치의 버튼으로 표시됩니다. 각 항목은 버튼으로 시작하고, 항목 사이는 공백 세 개로 구분합니다: `A valitse   B takaisin`. 버튼 이름이 나오는 문장(`Press A to ...`)도 같은 이유로 이름을 한 번만, 독립된 단어로 둡니다.
- `Controls.Keyboard.Letters`는 검색 키보드의 키이며, 순서대로 한 줄에 열 개씩입니다. 그 언어의 글자 다음에 숫자가 옵니다. 핀란드어나 스웨덴어라면 `ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789`입니다. 검색은 악센트를 무시하므로 악센트 없는 글자로도 악센트가 있는 이름을 찾으며, 그 밖의 글자는 검색 페이지에서 Y를 눌러 본체 자체의 키보드로 입력합니다.
- `Format.Date`와 `Format.DateTime`은 .NET 사용자 지정 형식으로 쓴 날짜 표기 방식입니다. 핀란드어는 `dd.MM.yyyy`와 `dd.MM.yyyy HH:mm`입니다. 각 부분의 글자(`dd`, `MM`, `yyyy`, `HH`, `mm`)는 그대로 두고, 순서와 그 사이의 문자를 바꿉니다.

개수를 나타내는 문자열에는 개수가 취하는 형태마다 키가 있습니다. 영어에서는 `.One`과 `.Other`입니다(`{0} title`, `{0} titles`). 다른 형태가 있는 언어도 있습니다.

| 언어 | 형태 |
|---|---|
| 대부분(독일어, 핀란드어, 스웨덴어, 스페인어, 유럽 포르투갈어 등) | `.One`(1), `.Other` |
| 프랑스어, 브라질 포르투갈어 | `.One`(0과 1), `.Other` |
| 일본어, 한국어, 중국어, 터키어 | `.Other`만 |
| 폴란드어 | `.One`(1), `.Few`(2~4, 22~24...), `.Many`(나머지) |
| 러시아어, 우크라이나어 | `.One`(1, 21, 31...), `.Few`(2~4, 22~24...), `.Many`(나머지) |
| 체코어, 슬로바키아어 | `.One`(1), `.Few`(2~4), `.Other` |

`Shelf.Titles.Few`처럼 언어에 필요한 형태를 추가하세요. 없는 형태에는 `.Other`가 쓰입니다.

## 시험해 보기 { #trying-it }

빌드하지 않아도 `tools/strings.py`가 Silverdash360이 읽는 파일을 만듭니다.

```
python tools/strings.py compile src/Silverdash360/Strings/Strings.fi.resx
```

만들어진 `Strings.fi.resources`를 본체의 Silverdash360 폴더, `default.xex` 옆에 복사하고(예: FTP로), Silverdash360을 다시 시작한 다음 설정 > **언어**에서 그 언어를 고르세요.

빌드(`.\tools\Build.ps1`)는 모든 번역을 자동으로 패키지에 넣고, 릴리스에도 들어 있으므로 업데이트로도 함께 옵니다.

보내기 전에 번역을 확인하세요.

```
python tools/strings.py check
```

번역에 영어에 없는 키가 있거나, 영어와 다른 `{0}`이 있는 문자열이 있을 때 알려 주고, 아직 영어인 문자열이 몇 개인지도 알려 줍니다. 개발자를 위해 코드가 쓰는 모든 키가 `Strings.resx`에 있는지, 거기 있는 모든 키가 쓰이는지도 확인합니다.

번역은 풀 리퀘스트로 보내거나([기여하기](contributing.md) 참조) 이슈에 첨부해 주세요.

## 플랫폼의 문자열 { #the-platforms-strings }

플랫폼의 컨트롤에는 자체 문자열인 런타임의 `Microsoft.Xbox.Strings.<culture>.resources`가 있습니다. 이것은 도너 앱에서 나온 Microsoft의 것이므로 저장소에 없지만, 그 번역은 넣을 수 있습니다. `src/Silverdash360/Strings/Microsoft.Xbox`에 `Microsoft.Xbox.Strings.<culture>.resx`로, `cs-cz`나 `pt-pt`처럼 언어와 나라를 붙여 넣으세요. 빌드는 이를 런타임의 파일 옆에 패키지로 넣으며, 런타임에 있는 컬처의 번역은 런타임의 것보다 앞섭니다.

런타임의 영어에서 시작하려면, 런타임 프로필을 빌드한 상태에서:

```
python tools/strings.py sdk <Silverlight360>\runtime\plex-2015\package
```

git이 무시하는 `src/Silverdash360/Strings/Microsoft.Xbox/base`에 `Microsoft.Xbox.Strings.en-us.resx`를 씁니다. 그것을 `base` 밖으로 복사해 컬처 이름으로 바꾸고 번역하세요. 플랫폼 자체의 키보드 컨트롤이 제공하는 글자인 `Runes`로 끝나는 키는 글자로 두고, 그 언어의 글자를 추가하세요(`abcdefghijklmnopqrstuvwxyzåäö`).

컨트롤은 먼저 표시되는 언어와 본체의 나라의 컬처(브라질 본체에서는 `pt-br`)를, 다음으로 그 언어의 일반적인 컬처(`fi-fi`)를, 그다음 `en-us`를 고릅니다.

플랫폼의 디버그 문자열, 즉 컨트롤이 던지는 예외의 메시지는 영어로 남습니다. 런타임은 그것을 `Microsoft.Xbox.DebugStrings.resources`에서만 읽고, 앱이 다른 언어를 고르게 하지 않습니다. 로그에만 표시됩니다. `tools/strings.py sdk`는 읽어 볼 수 있도록 그것도 `base`에 `Microsoft.Xbox.DebugStrings.resx`로 씁니다.

## 모든 것이 번역되었는지 테스트하기 { #testing-that-everything-is-translated }

`tools/strings.py pseudo`는 테스트 언어 `qps`를 씁니다. 모든 문자열이 영어이며, 괄호로 감싸고 악센트를 붙인 것입니다. 페이지에 그것 없이 표시되는 텍스트는 문자열로 옮겨지지 않은 것입니다. Debug 빌드 후에:

```
python tools/strings.py pseudo src/Silverdash360/bin/Debug/xbox
```

플랫폼의 컨트롤까지 포함해 패키지에 쓰므로, `.\tools\Run.ps1 -Install`과 `tools\deploy.py`가 함께 가져갑니다. 설정 > **언어**에서 **Pseudo [qps]**를 고르세요. 디버그 서버의 `lang.state`는 표시되는 언어와 그 문자열 수를 알려 주고, `lang.pick <code>`는 다음 시작에 쓸 언어를 고릅니다.

## 번역 검토하기 { #reviewing-a-translation }

`tools/Screenshots.ps1 -Review`는 선반에 테스트 라이브러리를 두고 xenia에서 번역의 화면을 찍고, 각 화면에서 들어가지 않는 텍스트를 확인합니다. 주어진 공간보다 넓어서 가장자리에서 잘리는 텍스트입니다. Debug 빌드 후에:

```powershell
.\tools\Screenshots.ps1 -Languages en,fi -Review
```

화면을 영어부터 나란히 그 폴더(`%TEMP%\silverdash-screenshots\review`)의 `index.html`에 넣고, 들어가지 않는 텍스트를 각 화면 아래에 문자열의 키(예: `Settings.FileBrowser.Detail`)와 함께, 맨 위에는 전부를 표시합니다. 그런 문자열은 짧게 줄이세요. 디버그 서버의 `ui.clipped`는 화면에 있는 것에 대해 같은 확인을 하며, 본체에서도 쓸 수 있으므로 시스템 설정처럼 xenia가 보여 줄 수 없는 화면에 씁니다.

## 중국어, 일본어, 한국어 { #chinese-japanese-and-korean }

본체의 Silverlight 런타임에는 일본어와 한국어(Xbox JK), 번체 중국어(Xbox TC) 글꼴은 있지만 간체 중국어 글꼴은 없습니다. Silverdash360은 간체 중국어를 `src/Silverdash360/Assets/Fonts`에 있는, 문자열이 쓰는 글자만 남긴 Noto Sans SC(SIL Open Font License)로 표시합니다. 간체 중국어 문자열이 바뀌면 Noto Sans SC([Google Fonts](https://github.com/google/fonts)의 `ofl/notosanssc`)에서 다시 만드세요.

```
python tools/cjk_font.py NotoSansSC[wght].ttf
```

`tools/strings.py check`는 문자열에 글꼴에 없는 글자가 있을 때 알려 줍니다.

## 문서 번역하기 { #translating-the-docs }

이 페이지들도 다른 언어로 만들 수 있습니다. 페이지의 번역은 그 옆에 언어 이름을 붙여 둡니다. `docs/install.es.md`가 스페인어로 된 `docs/install.md`이고, `/es/install/`에 게시되는 식입니다. 홈, 설치, 업데이트는 앱이 지원하는 모든 언어로 있으며, 스페인어와 포르투갈어는 각각 하나입니다(여기서 중국어는 `zh_TW`와 `zh_CN`입니다. 사이트의 테마가 언어 이름에 글자와 `_`만 받기 때문입니다). 번역한 페이지의 링크는 영어 페이지의 링크(`install.md`, `images/home.webp`)와 같게 두세요. 같은 언어의 페이지가 있으면 그 페이지로, 없으면 영어 페이지로 갑니다. 화면에 나오는 것은 앱의 번역대로 부르세요. 사이트에 아직 없는 언어는 `mkdocs.yml`의 `i18n` 플러그인의 `languages`에 내비게이션 이름과 함께 추가하고, 테마에 그 언어의 단어(Search docs, Previous, Next...)가 다 없으면 `tools/docs_theme_words.json`에 추가합니다.

번역한 페이지의 스크린샷은 그 언어로 되어 있습니다: `images/home.webp` 대신 `images/home.es.webp`. `tools/Screenshots.ps1`이 Debug 빌드 후에 선반에 테스트 라이브러리를 두고 xenia에서 찍습니다.

```powershell
.\tools\Build.ps1 -Debug
.\tools\Screenshots.ps1 -Languages es,pt
```
