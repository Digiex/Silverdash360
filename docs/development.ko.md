# 개발 { #development }

Silverdash360은 Xbox 360의 Silverlight 플랫폼용 C#과 XAML이며, [Silverlight360](https://github.com/Digiex/Silverlight360) SDK로 빌드합니다.

## 빌드 { #building }

Silverlight360에 필요한 것(그 [시작 가이드](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md) 참조)이 필요하며, 런타임 프로필도 포함됩니다([런타임](#the-runtime) 참조). 먼저 복제한 뒤 한 번, PowerShell에서:

```powershell
.\tools\Configure.ps1
```

Silverlight360을 찾습니다. `-Sdk <folder>`, `SILVERLIGHT360` 환경 변수, 마지막 구성, 또는 이 저장소 옆의 `Silverlight360` 복제본 순입니다. 없으면 그곳에 복제할지 묻습니다(`-CloneSdk`는 묻지 않고 복제). 그런 다음 Silverlight360 자체의 `tools\Configure.ps1`을 실행합니다. 이 스크립트는 MSBuild, Silverlight 3 SDK, 런타임 프로필을 확인하고, XboxNGen을 받고, xenia-edge를 찾습니다(또는 다운로드할지 묻습니다). `-MsBuild`, `-Xenia`, `-DonorApp`, `-Tag`, `-DownloadXenia`, `-SkipXboxNGen`, `-NonInteractive`는 그쪽으로 넘어갑니다. 다음으로 패키지가 HTTPS에 쓰는 [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https)의 릴리스를 다운로드해 SHA-256으로 확인하고 `lib\Silverlight360.Https`에 풉니다(git이 무시합니다). 마지막으로 이 저장소의 다른 도구에 필요한 것을 확인합니다. 빌드에는 필요 없으므로 모두 선택 사항입니다. `tools\deploy.py`, `tools\screenshot.py`, 테스트용 Python 3.7 이상, `tools\Release.ps1`용 GitHub CLI, 문서용 MkDocs입니다. 찾은 것은 `config.json`(git이 무시합니다)에 기록되므로 다른 도구에는 `-Sdk`가 필요 없습니다. `.\tools\Configure.ps1 -Show`는 그 내용을 출력합니다. 없다고 알려 준 것을 설치한 뒤나 XboxNGen을 업데이트하려면 다시 실행하세요.

그다음:

```powershell
.\tools\Build.ps1 -Debug
```

빌드는 다음 두 가지 중 하나입니다.

- `-Debug`는 디버그 서버가 켜진 상태로 시작하며(아래 참조), `src\Silverdash360\bin\Debug\xbox\`에 만들어집니다. `tools\deploy.py`, `tools\Run.ps1`, 테스트가 이것을 씁니다.
- `-Release`는 설정 > **디버그 서버**로 켤 때까지 디버그 서버가 꺼진 상태로 시작하며, `src\Silverdash360\bin\Release\xbox\`에 만들어집니다. 다른 사람을 위한 빌드는 이것입니다. `tools\Run.ps1 -Release`가 실행합니다.

둘 다 [XboxNGen](https://github.com/Digiex/Silverlight360-XboxNGen)으로 `Silverdash360.dll`을 네이티브 이미지 `Silverdash360.ni.dll`로 컴파일하므로(SDK의 `Build-XboxApp.ps1`의 기본 동작과 같습니다. 그 [네이티브 이미지](https://github.com/Digiex/Silverlight360/blob/master/docs/native-images.md) 페이지 참조), 대시보드의 코드는 런타임의 IL 인터프리터를 거치지 않고 컴파일된 상태로 실행됩니다. 본체에서 벤치마크는 수십 배에서 수백 배 빠르게 실행됩니다. 이 과정은 `tools\Configure.ps1`이 설정한 [xenia-edge](https://github.com/has207/xenia-edge)(커밋 1198c6b 이후)를 1분쯤 실행하며, 다른 xenia-edge가 실행 중이면 할 수 없습니다. `-NoNGen`은 이미지 없이 더 빨리 빌드하며, 그 패키지는 인터프리터로 실행됩니다. 이미지는 서명되어 있지 않으며, Silverdash360이 실행되는 본체는 이를 허용합니다.

이미지는 만들어진 바로 그 `Silverdash360.dll`에 묶여 있습니다. 더 새로운 `Silverdash360.dll` 옆에 남은 이미지는 런타임이 시작할 때 런타임을 멈춥니다. 빌드에는 항상 맞는 이미지가 있거나 아예 없으며, `tools\deploy.py`, `tools\Run.ps1 -Install`, 앱 내 업데이트는 넣는 것에 이미지가 없으면 설치된 이미지의 이름을 바꾸거나 삭제합니다. XboxNGen의 라이선스가 요구하는 대로, 이미지가 로드되어 있는 동안 설정에 **XboxNGen**이 표시됩니다.

`-AppOnly`는 런타임 없이 네이티브 이미지와 함께 Silverdash360 자체의 파일만 `bin\<Debug|Release>\app\`에 씁니다. 이미지는 먼저 전체 패키지에서 만들어지고, 그 패키지는 `bin\<Debug|Release>\xbox\`에 남습니다. 이미지는 SDK의 프로필과 같은 도너 앱(기본 패키지와 같은 Plex의 것)으로 만든 런타임에만 맞습니다. `-NoNGen`은 이미지를 뺍니다. `-Sdk`는 `SILVERLIGHT360` 환경 변수처럼 `Configure.ps1`이 찾은 것과 다른 SDK를 고릅니다.

패키지는 SDK의 런타임 프로필이 나온 타이틀(기본값은 Plex)로 실행되므로, 그 앱처럼 시작됩니다. 디버그 서버는 암호 없이 포트 4601에서 대기합니다. 그래서 Release 빌드는 디버그 서버를 꺼 둡니다. 켜면 네트워크의 누구나 대시보드를 조작할 수 있기 때문입니다.

## 런타임 { #the-runtime }

Silverdash360은 본체 자체의 앱이 함께 출시된 Silverlight 플랫폼에서 실행됩니다. 런타임(`default.xex`, `xcoreclr.dll`, `agcore.dll` 등)과 그 프레임워크 어셈블리입니다. 이것은 Microsoft와 도너 앱의 것이므로 GitHub 릴리스에는 Silverdash360 자체의 파일만 있고, 사용자는 [Digiex 스레드](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)의 기본 패키지로 런타임을 받습니다([설치](install.md) 참조). Silverdash360을 빌드하거나 기본 패키지를 만들려면, 압축을 푼 Xbox 360용 Plex 앱 버전 0.0.0.7에서 런타임을 직접 만드세요. 어디서 받고 어떻게 푸는지는 [Silverlight360 시작 가이드](https://github.com/Digiex/Silverlight360/blob/master/docs/getting-started.md)에 있습니다. Silverlight360 폴더의 PowerShell에서:

```powershell
.\tools\New-RuntimeProfile.ps1 -DonorApp 'C:\path\to\Plex v0.0.0.7' -Output .\runtime\plex-2015
```

런타임은 이것이 만드는 `runtime\plex-2015\package` 폴더이며, Silverdash360의 모든 버전에 한 번만 만들면 됩니다. 빌드는 이것과 Silverdash360의 파일을 합칩니다. 릴리스 zip의 파일을 그 폴더의 사본 위에 복사해도 마찬가지입니다. 패키지의 `default.xex`는 플랫폼의 것을 도너 앱의 타이틀을 빼도록 바꾼 것이므로, 홈브루를 실행하는 본체에서만 시작됩니다.

## 릴리스 { #releases }

```powershell
.\tools\Release.ps1 -DryRun
.\tools\Release.ps1
```

`Release.ps1`은 Silverdash360 자체의 파일(`Build.ps1 -Release -AppOnly`, SDK의 `XboxAppOnly`가 나열하는 파일)을 Release 빌드로 만들고, `INSTALL.txt`와 함께 zip으로 묶어, 지난 릴리스 이후의 커밋을 노트로 붙여 GitHub Releases에 게시합니다. zip에는 `default.xex`, 런타임, 프레임워크 어셈블리, 그 이미지가 없습니다. 그것은 Microsoft와 도너 앱의 것이며, 하나라도 있으면 스크립트가 멈춥니다. 그래서 설치하는 사람은 기본 패키지나 직접 만든 런타임 프로필 위에 덮어씁니다.

zip에는 항상 그 `Silverdash360.dll`의 네이티브 이미지도 들어 있습니다. 빌드가 전체 Release 패키지에서 만드는 것입니다. 그리고 이미지를 만든 대상 런타임인 `NativeImage.txt`가 있습니다. 런타임의 각 네이티브 이미지와 `xcoreclr.dll`, 그리고 그 크기입니다. 기본 패키지의 런타임이 그것(Plex의 것)입니다. 앱 내 업데이트는 대시보드 폴더의 파일이 그 기록과 일치할 때만 이미지를 설치합니다. 그렇지 않으면 이미지를 빼고, 대시보드는 인터프리터로 실행됩니다. `INSTALL.txt`는 다른 런타임 위에서는 직접 이미지를 빼라고 안내합니다.

모든 릴리스는 지난 릴리스보다 높은 버전이며 `v<version>`으로 태그됩니다. `Silverdash360.csproj`의 `Silverdash360Version`이 지난 릴리스보다 높으면 그 버전이므로, 마이너나 메이저 버전은 직접 정할 수 있습니다. 그렇지 않으면 스크립트가 지난 릴리스의 패치 번호(또는 `-Bump Minor`나 `-Bump Major`가 지정한 부분)를 올립니다. 새 버전은 프로젝트 파일에 커밋되고 그 커밋이 푸시되어, 릴리스는 그 커밋에서 빌드되고 태그됩니다. 그 전의 모든 것은 이미 커밋되고 푸시되어 있어야 합니다. 릴리스 제목에는 설정에 표시되는 빌드 번호가 들어갑니다. 스크립트에는 로그인된 GitHub CLI(`gh`)가 필요합니다. `-DryRun`은 커밋, 푸시, 게시 없이 버전을 보여 주고, zip을 빌드하고, 노트를 보여 줍니다. `-Highlight 'Huge performance improvements'`는 노트 맨 위, 커밋 위에 줄을 넣습니다. 업데이트 화면은 노트의 첫 줄들을 보여 줍니다. `-NotesFile <file>`은 커밋 대신 대시보드 사용자를 위해 쓴 Markdown 노트 파일을 씁니다. 업데이트 화면은 그 처음 12줄을 일반 텍스트로 보여 주므로, 가장 중요한 것을 한 줄에 하나씩 앞에 두세요.

`.\tools\Release.ps1 -Console`은 [Digiex 스레드](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)에서 제공하는 기본 패키지를 만들며, 아무것도 릴리스하지 않습니다. 런타임을 포함한 전체 Release 패키지를 본체에 복사할 `Silverdash360` 폴더(`src\Silverdash360\bin\Release\console\Silverdash360-<version>-console.zip`)에 담습니다. 도너 앱과 Microsoft의 파일이 들어 있으므로 GitHub이 아니라 Digiex에 게시됩니다. 폴더 옆에는 `install_updates.cmd`와 `install_updates.command`(`tools\package`)가 있으며, 최신 GitHub 릴리스를 다운로드해 대시보드 자체의 업데이트와 같은 방식으로 그 파일을 폴더에 넣습니다. GitHub의 SHA-256으로 확인하고, `INSTALL.txt`는 빼고, `NativeImage.txt`에 기록된 것과 다른 런타임 위에서는 네이티브 이미지를 뺍니다.

## 문서 { #the-documentation }

이 사이트는 [MkDocs](https://www.mkdocs.org/)(`mkdocs.yml`)로 빌드한 `docs` 폴더입니다. 이를 바꾸는 `master` 푸시가 GitHub Pages에 게시합니다(`.github/workflows/docs.yml`). 미리 보려면:

```powershell
pip install mkdocs==1.6.1
python -m mkdocs serve
```

## 디버그 서버와 테스트 { #debug-server-and-tests }

디버그 서버가 켜져 있는 동안(Debug 빌드에서는 시작부터, Release 빌드에서는 설정 > **디버그 서버**로 켠 뒤부터) TCP 포트 4601에서 한 줄에 하나씩 명령을 받고, JSON 한 줄로 답합니다. 라이브러리의 내용, 직접 호출하는 본체의 함수, 메모리, 로그, 화면에 있는 것, 버튼 누르기, 프레임 속도, 대시보드 자체 작업의 벤치마크입니다. 설정에 주소가 표시됩니다. 설정은 보관되므로, 켜진 빌드 위에 배포한 빌드는 켜진 상태로 시작합니다. 암호가 없으므로 켜져 있는 동안에는 네트워크의 누구나 대시보드를 조작할 수 있습니다.

```bash
python tests/run_tests.py 192.168.1.20
python tests/debugclient.py 192.168.1.20
```

첫 번째는 본체를 대상으로 API, 기능, 성능 테스트를 실행하며, 이전 실행과 성능을 비교할 수 있습니다. 두 번째는 명령을 입력하는 셸입니다. 명령, 프로토콜, 테스트 추가는 [tests/README.md](../tests/README.md)를 참조하세요.

새 빌드를 대시보드 자체의 FTP 서버와 디버그 서버를 거쳐 본체에 올리고 시작하려면:

```bash
python tools/deploy.py 192.168.1.20 -- --suite functional
```

대시보드가 실행되는 위치(없으면 `/Hdd1/Apps/Silverdash360`)를 찾고, 바뀐 파일만 업로드하고, 실행 중인 파일을 덮어쓰지 않도록 스테이징 폴더를 거쳐 새 빌드를 시작하고, 시작되었는지 확인한 다음 `--` 뒤에 준 테스트를 실행합니다. [빌드 배포](../tests/README.md#deploying-a-build)를 참조하세요.

## xenia-edge에서 실행 { #running-in-xenia-edge }

```powershell
.\tools\Run.ps1 -Steps '16:shot' -Seconds 20
```

`-ContentRoot`는 xenia에 별도의 콘텐츠 폴더를 주므로, xenia의 것을 건드리지 않고 알려진 패키지 모음으로 대시보드를 시험할 수 있습니다([xenia에서 테스트](https://github.com/Digiex/Silverlight360/blob/master/docs/testing.md) 참조). 대시보드에는 아래의 XAM 함수가 필요한데, xenia-edge에는 아직 없습니다. 이 함수들은 `pr-dashboard-content` 브랜치에 있으며, xenia-edge에 제안할 예정입니다.

| 함수 | 대시보드가 쓰는 용도 |
|---|---|
| `XamContentAggregateCreateEnumerator` | 본체의 대시보드처럼 모든 타이틀의 모든 패키지 나열 |
| `XamContentGetMetaDataInternal` | 패키지 헤더의 이름, 설명, 아트 |
| `XamContentLaunchImageInternalEx` | 패키지 시작 |

xenia의 하드 드라이브에는 `Content` 폴더만 있으므로, `bin\Debug\xbox`에서 실행한 빌드는 라이브러리, 아트, 로그를 저장할 수 없습니다. 저장하게 하려면 콘텐츠 폴더 아래에 설치하세요. `-Install`은 빌드를 `<ContentRoot>\Silverdash360`에 복사하고 그곳에서 실행하며, 대시보드는 자신을 `/Hdd1/Content/Silverdash360`으로 인식하고 그 옆의 `Data`에 데이터를 보관합니다. `-Fresh`는 새로 설치한 것처럼 먼저 그 `Data`를 삭제합니다.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -Fresh
```

### 문서용 스크린샷 { #screenshots-for-the-docs }

`tools/docs_screenshots.py`는 실행 중인 대시보드에서 문서의 스크린샷을 찍습니다. `tools/Screenshots.ps1`은 xenia에서 한 번에 한 언어씩, 그 언어로 설정되고 그 언어를 쓰는 나라로 설정된 본체처럼, 테스트 라이브러리의 타이틀로 찍습니다.

```powershell
.\tools\Screenshots.ps1 -Languages en,es,pt
```

영어 스크린샷은 `docs/images/<name>.webp`, 다른 언어는 `<name>.<language>.webp`이며, 그 언어의 문서 페이지에 표시됩니다([문서 번역하기](translating.md#translating-the-docs)).

### 테스트 라이브러리 { #the-test-library }

xenia처럼 설치된 것이 적은 곳에서 어떤 크기의 라이브러리로든 UI를 시험할 수 있도록, Debug 빌드에는 테스트 라이브러리가 있습니다. 실제 타이틀을 위한 가짜 패키지로, 본체 자체의 것과 함께 표시됩니다. 선반, 필터, 검색, 저장소, 타이틀 페이지는 이를 실제 패키지처럼 다루며, 박스 아트와 세부 정보는 다른 타이틀처럼 타이틀 ID로 x360db와 xdb에서 가져옵니다. 드라이브에는 아무것도 없으므로 시작하면 테스트 라이브러리에 있다고만 알려 주고, 라이브러리 캐시에는 보관되지 않습니다.

```powershell
.\tools\Run.ps1 -ContentRoot $env:TEMP\testcontent -Install -TestLibrary 50
python tests/debugclient.py 192.168.1.20 library.test 50
```

`-TestLibrary`(또는 본체에서도 쓸 수 있는 디버그 서버의 `library.test`)는 종류별 타이틀 수를 받습니다. Xbox 360 게임, 아케이드, 인디 및 XNA, Xbox 1 게임, 앱이며, 여기서는 각각 최대 50개, 또는 전부(약 7,000개)인 `all`, 또는 `off`입니다. `library.test`는 바로 라이브러리를 다시 읽습니다. xenia에서는 종류별 300개 정도로 유지하세요. 그보다 많으면 라이브러리를 읽는 동안 xenia가 "Overflowed stackpoints"로 멈춥니다. 본체에서는 그렇지 않습니다(자체 타이틀 옆에 종류별 1,000개, 약 3,800개 타이틀을 보여 줍니다). 처음 12개 게임에는 타이틀 페이지의 콘텐츠용으로 각각 추가 콘텐츠, 타이틀 업데이트, 저장된 게임이 있습니다. 이들은 별도의 저장 장치에 있으며, 선반 옵션의 **테스트 라이브러리**입니다.

타이틀은 `tools/test_library.py`가 만드는 `tests/library/TestLibrary.tsv`입니다. Xbox 360 게임은 x360db의 `games.json`에서, Xbox 1 게임은 xdb에서, 앱은 압축을 푼 앱 덤프(`--apps <folder>`, 각 앱 폴더와 그 `default.xex`, xextool로 읽음)에서 가져옵니다. 타이틀을 최신으로 만들려면 다시 실행하세요.

시작할 때 프로필로 로그인하려면 `-ExtraArgs`에 `--logged_profile_slot_0_xuid=<offline XUID>`를 넘기세요. xenia는 받은 플래그를 구성에 보관하므로, 다시 아무도 로그인하지 않은 상태로 시작하려면 그곳에서 그 줄을 지우세요. 대시보드 실행 중 로그인과 로그아웃은 xenia의 Profile 메뉴에서 합니다.

대시보드는 하는 일을 xenia의 로그에 `(DbgPrint) [Silverdash] ...`로 씁니다. FTP 서버를 쓰려면 `--systemlink_transport=off`로 실행하세요(예: `.\tools\Run.ps1 -ExtraArgs '--systemlink_transport=off'`). 그렇지 않으면 xenia의 System Link 에뮬레이션이 대시보드의 소켓을 가져가서 PC에서 아무것도 대기하지 않습니다. xenia는 포트 21을 10021로 옮기며, 그곳의 하드 드라이브에는 `Content` 폴더만 있습니다.

## 작동 방식 { #how-it-works }

모든 것이 C#입니다. 본체 자체의 함수는 서수로 `DllImport`해 호출하며, 구조체는 고정된 빅 엔디언 버퍼로 넘깁니다. Silverlight360의 공통 라이브러리인 Silverlight360.Common([그 문서](https://digiex.github.io/Silverlight360/common-library/))의 `NativeBuffer`와 `BigEndian`이며, SDK의 빌드가 참조하고 자체 네이티브 이미지와 함께 `Silverdash360.dll` 옆에 패키지로 넣습니다.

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

라이브러리는 본체의 대시보드가 읽는 방식으로 읽습니다.

1. **콘텐츠**: 모든 타이틀에 대해, 공통 콘텐츠와 로그인한 프로필용으로 `XamContentAggregateCreateEnumerator`를 실행해 0x200바이트 `XCONTENT_DATA_INTERNAL` 레코드를 받습니다. 처음 시작하거나 전체 새로 고침을 할 때는 모든 유형의 것을, 그 밖에는 게임과 앱을 시작하는 유형의 것을 받습니다(아래 참조).
2. **메타데이터**: 패키지마다 `XamContentGetMetaDataInternal`로 이름, 설명, 배급사, 버전, 크기, 썸네일을 읽습니다.
3. **프로필**: `XamUserGetSigninInfo`, 게이머 카드용 `XamUserReadProfileSettings`, `XamUserCreateTitlesPlayedEnumerator`와 `XamUserCreateAchievementEnumerator`, 게임 타일과 게이머 사진용 `XamReadTile`.
4. **실행**: 일부만 다운로드되었거나 손상되지 않았는지 확인한 뒤 패키지의 레코드로 `XamContentLaunchImageInternalEx`를 호출합니다. Apps나 Games 폴더의 실행 파일은 `XamLoaderLaunchTitleEx`와 플래그 0으로, 그 폴더를 D: 드라이브로 해서 시작합니다.
5. **FTP**: 별도 스레드에서 본체의 Winsock(`Socket`: `Services/NetSockets.cs`)과, 드라이브의 장치 경로에 대한 커널의 파일 호출을 씁니다.

`LibraryCache`는 레코드와 헤더 메타데이터를 대시보드가 설치된 폴더의 `Data` 폴더에 보관합니다. 누가 로그인하든 같은 본체의 패키지와 Apps 및 Games 실행 파일은 `library.bin`에, 각 프로필 자체의 패키지(저장된 게임과 테마)는 `Profiles\<offline XUID>.bin`에 보관합니다. 패키지는 레코드의 XUID와 상관없이 프로필의 열거가 찾은 것이면 그 프로필의 것입니다. 시작할 때는 저장한 라이브러리, 즉 본체의 패키지와 로그인한 프로필의 패키지를 먼저 보여 줍니다. 그다음 게임과 앱을 시작하는 유형만 디스크 설치와 테마와 함께 다시 나열합니다. 본체에서는 나열하는 유형마다 패키지가 아무리 적어도 2초 넘게 걸리고, 패키지마다 약 16ms가 더 걸리는데, 이 유형들은 수천 개 중 수백 개에 불과합니다. 본체의 나열은 겹쳐서 실행되므로 아홉 유형을 동시에, 각각 스레드 하나로 나열합니다. 하나씩 하면 25초, 동시에 하면 13초입니다(디버그 서버의 `library.types`가 둘 다 측정합니다). 추가 콘텐츠, 저장된 게임, 아바타 아이템, 비디오 등은 저장한 그대로 둡니다. 타이틀의 페이지는 그 타이틀의 패키지를 다시 나열하며(Air Band처럼 앱을 담은 추가 콘텐츠는 그 안에서 찾은 것을 유지합니다), 설정의 **라이브러리 새로 고침**은 모든 것을 나열합니다. 파일이 모르는 패키지만 헤더를 읽습니다. 아무도 로그인하지 않았으면 본체의 것만 보여 줍니다. 가이드에서 프로필이 로그인하거나 로그아웃하면 프로필 부분만 바뀝니다. 새 프로필의 파일과 열거를 읽고, 그 프로필과 이전 프로필이 관련된 타이틀을 다시 만들며(플레이 통계와 저장된 게임만 바뀌면 복사), 본체의 패키지는 그대로 둡니다. 새로 고침 중에 로그인하면 그 프로필이 표시될 때까지 새로 고침이 일시 중지됩니다. 디버그 서버의 `library.profile`은 그 단계를 하나씩 측정하고 전체 빌드와 비교해 확인합니다. 라이브러리, 아트, 마켓플레이스 읽기는 사용자가 움직이는 동안 일시 중지되며(`UiIdle`), 저장은 이전 파일을 바꾸기 전에 새 파일에 쓰므로 도중에 게임을 시작해도 잃지 않습니다.

**테마**: 사용 중인 테마는 프로필마다 `Data\CurrentTheme\<offline XUID>`에 보관됩니다. 배경 화면과 첫 번째 배경 화면에서 계산한 색, 그리고 테마 이름(`package:<title>/<file>` 또는 `builtin:<n>`)을 적은 `theme.txt`입니다. 시작할 때는 프로필의 테마 선택만 읽습니다. 그것이 보관한 테마를 가리키면 패키지를 마운트하거나 배경 화면을 다시 샘플링하지 않고 배경 화면과 색을 그곳에서 가져옵니다. 테마 파일은 바뀌지 않으므로 이름만 비교합니다. 내장 테마 목록은 테마 선택기가 원할 때만 DashPack(본체에서는 `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`)에서 읽습니다. Xbox 대시보드에서 만든 사진 테마는 배경 화면을 JPEG가 아니라 원시 픽셀로 보관합니다. ` RGB`, 빅 엔디언 워드로 된 너비와 높이, 그다음 한 줄씩 빨강, 초록, 파랑 바이트입니다. `WallpaperImage`가 백그라운드에서 이를 `WriteableBitmap`의 픽셀로 바꿉니다. 고른 테마도 프로필마다, 그리고 아무도 로그인하지 않았을 때용으로 `Data\ThemeChoice\<offline XUID or Nobody>.txt`에 있습니다. 고른 것이 없으면 Xbox 대시보드의 테마를 따르며, 아무도 로그인하지 않았을 때 그것은 Silverdash 자체의 모습입니다. 편집기에서 만든 테마는 프로필마다 `Data\CustomTheme`에, 모든 사용자용으로 저장한 것은 `Data\SavedThemes`에 보관됩니다.

**미디어**: 플랫폼의 플레이어는 URI에서만 재생하므로, 대시보드는 드라이브의 파일을 본체 자체에서 HTTP로 제공합니다(포트 4602, 시작할 때마다 만드는 키가 모든 URL에 들어감). 플레이어는 다른 기기에서 재생하지 않으므로, 미디어 서버의 파일도 같은 서버를 거칩니다. 미디어 서버는 SSDP 검색으로 찾고 그 ContentDirectory로 탐색합니다. `tests/dlna_server.py`는 시험용 작은 서버입니다.

**아트**(`Services/MarketplaceArt.cs`): 박스 아트, 배경, 배너, 타일은 마켓플레이스에서 이미 보관한 것이 아니면(그것에서 보관한 아트는 그대로 둡니다) 먼저 [x360db](https://github.com/xenia-manager/x360db)에서, GitHub Pages에 있는 그 자체의 사본(`titles/<title ID>/artwork/`, Xbox 1 게임은 마켓플레이스에 있는 대로 Xbox Originals 릴리스 아래)에서 가져와 `Data\Art\<title ID>\x360db-<file>`로 보관합니다. x360db에 없는 Xbox 1 게임의 박스 아트는 [xdb](https://github.com/xemu-project/xdb)에서, 표지의 256×365 썸네일(`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, 따라서 4D530002는 `MS/002`)을 게임 자체의 ID로 가져와 `xdb-boxartlg.jpg`로 보관합니다. 그것이 없으면, 그리고 스크린샷은 Xbox 마켓플레이스(`download.xbox.com`과 카탈로그, HTTP)에서 가져옵니다. 타이틀의 세부 정보(이름, 설명, 장르, 개발사, 배급사, 출시일)도 x360db의 `info.json`에서 가져와 `x360db-info.json`으로 보관하며, x360db에 없는 타이틀만 카탈로그에서 가져옵니다. GitHub은 HTTPS만 제공합니다. 플랫폼의 `HttpWebRequest`는 HTTPS를 하지만 본체의 오래된 인증 기관으로만(현재 `api.github.com`과 GitHub Pages에는 연결되지만 `github.com`이나 `example.com`에는 안 됩니다), 그리고 UI 스레드에서만 하므로, [Silverlight360.Https](https://github.com/Digiex/Silverlight360.Https)를 거칩니다. TLS 1.2와 1.3을 지원하는 Mbed TLS 기반 libcurl이며, `default.xex` 옆의 `https360.dll`과 Mozilla의 루트 인증서인 `cacert.pem`으로 되어 있고, 프로젝트가 참조하는 `Silverlight360.Https.dll`의 `HttpsClient`를 통해 호출합니다. 앱은 라이브러리의 96MB가 아니라 16MB 힙으로 시작합니다(`App.xaml.cs`). `tools\Configure.ps1`이 그 GitHub 릴리스에서 다운로드해 SHA-256으로 확인하고 `lib/Silverlight360.Https`에 넣습니다(git이 무시합니다). 새 릴리스는 그곳의 `$httpsVersion`과 `$httpsSha256`을 바꾸면 됩니다. 본체의 Silverlight 앱 프로세스에서 비어 있는 주소인 0x8D000000에 로드됩니다. 소스에 없는 파일은 `.missing` 표시를 남기고 7일 뒤에 다시 묻습니다. 연결할 수 없는 소스는 다른 소스를 막지 않고 2분 동안 내버려 둡니다. 디버그 서버의 `net.https <url>`은 Silverlight360.Https로 요청합니다. `net.dropin`은 대시보드가 다시 시작할 때까지 `https://`용으로 Silverlight360.Https의 드롭인(`HttpsRequestCreator`)을 등록하므로, `net.fetch`(`HttpWebRequest`)와 `net.webclient`(`WebClient` GET, 본문이 있으면 POST)가 그것을 거칩니다. 대시보드 자체는 이를 등록하지 않습니다.

**시스템 설정**(`Services/ConsoleSettings.cs`): Xbox 대시보드의 본체 설정(dash 2.0.17559)을 같은 방식으로 읽고 씁니다. `ExGetXConfigSetting`/`ExSetXConfigSetting`을 통한 XConfig 설정(사용자 범주 3, Xbox 범주 7), 비디오 드라이버의 옵션(`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName`, 그리고 리모컨용 시스템 컨트롤러입니다. 네트워크 설정(`Services/NetworkSettings.cs`, `Native/XNet.cs`)은 xam의 네트워크 구성(`XnpLoadConfigParams`/`XnpSaveConfigParams`, 그다음 `XnpConfig`, xam은 이를 XConfig 범주 5에 암호화해 보관합니다)과 무선 어댑터의 옵션(`XNetGetOpt`/`XNetSetOpt`)을 거칩니다. 네트워크 통계는 Xbox 대시보드처럼 본체의 소켓으로 측정합니다. `x1ds.xboxlive.com:3074`로의 UDP 에코, `networktest.xboxlive.com`으로의 업로드, `speedtest.xboxlive.com`에서의 HTTP 다운로드입니다. 시스템 정보(`Services/SystemInfo.cs`)는 `XeKeysGetKey`/`XeKeysGetConsoleID`로 일련 번호와 본체 ID를, 내보내기에서 커널의 버전을 읽고, 지원 코드는 Xbox 대시보드가 만드는 대로 만듭니다. 단 E와 P는 예외입니다. `XamPackageManagerGetAuthoritativeManifestVersion`은 앱이 호출하면 본체를 멈추게 하므로 그 둘은 뺐습니다. HDMI나 DVI 디스플레이에서는 해상도 목록에 `VdEnumerateVideoModes`가 주는 모드를 더하지만, 이 함수는 관리 코드로 콜백하는데 본체의 런타임이 이를 거부합니다(xenia의 디스플레이는 거기까지 가지 않습니다). 그래서 대신 HDTV 목록을 보여 줍니다. 해상도는 디스플레이의 다음 시작을 위해 `VdSetDisplayModeOverride`로 기록됩니다. 그 목록, 즉 83개 표준 시간대, 42개 지역/국가, 언어 목록은 `ConsoleSettingsTables.cs`에 있습니다. Xbox 대시보드는 비디오 설정을 자체 디스플레이를 재설정해서 적용하지만, Silverdash360은 대신 다시 시작하며, 해상도의 경우 새 해상도로의 시작이 10초 안에 확인되지 않으면 되돌리도록 이전 해상도를 `Data\display-trial.txt`에 보관합니다. 설정 페이지에서 다시 시작하면 설정 섹션과 시스템 설정을 거쳐 그 페이지로 돌아가므로(`Data\settings-return.txt`), B로 같은 길을 되돌아옵니다. 시스템 컨트롤러의 설정 명령(리모컨 설정의 0x95)은 응답 버퍼 없이 보냅니다. `HalSendSMCMessage`는 커널을 잡은 채 응답을 기다리는데, 이 명령들은 응답을 보내지 않기 때문입니다. 디버그 서버의 `xconfig.get <category> <setting> <size>`와 `xconfig.av`가 이를 읽습니다.

**업데이트**: 최신 릴리스는 백그라운드 스레드에서 Silverlight360.Https(**아트** 참조)를 통해 HTTPS로 GitHub의 API에서 가져오고, zip은 릴리스의 다운로드에서 GitHub의 파일 저장소로의 리디렉션을 따라 가져옵니다. 0.1.4 이전 버전은 플랫폼의 `HttpWebRequest`로 가져오는데, 이것은 본체 자체의 인증 기관으로 GitHub의 API에 연결됩니다. Silverlight360.Https는 GitHub의 인증서가 본체가 모르는 기관으로 옮겨 가도 업데이트가 계속 작동하게 합니다. zip은 릴리스의 크기와 SHA-256으로 확인하고, 그 파일을 대시보드의 파일 옆에 `.new`로 쓰고, 실행 중인 각 파일의 이름을 `.old`로 바꾼 다음(시스템은 사용 중인 파일에 이를 허용합니다) 새 파일을 그 자리에 둡니다. 실패하면 이전 파일을 되돌립니다. 릴리스의 네이티브 이미지는 그 `NativeImage.txt`에 기록된 런타임 위에서만 들어갑니다. 그렇지 않으면 업데이트는 설치된 `Silverdash360.ni.dll`의 이름도 `.old`로 바꾸고, 대시보드는 인터프리터로 실행됩니다. 대시보드가 다시 시작하고, 다음 시작에서 `.old` 파일을 삭제합니다. Debug 빌드는 스스로 찾지 않습니다. 디버그 서버의 `update.check`, `update.verify`, `update.install`로 테스트합니다.

## 확장하기 { #extending-it }

- **새 허브 섹션**: `IDashboardModule`을 구현하거나(또는 `DashboardModule`에서 파생) `ModuleRegistry`에 추가하거나, 허브가 표시되기 전에 `ModuleRegistry.Register`를 호출합니다. 섹션은 뷰, 머리글, 순서, 안내를 제공하고, `ForwardEdges`로 방향 패드의 왼쪽과 오른쪽 끝을 허브에 넘깁니다.
- **새 기본 설정**: 가장 새로운 것보다 하나 높은 `Since`로 `BasicSettings.All`에 `BasicSetting`을 추가합니다. 설정에 표시되고, 그것을 가져오는 업데이트 후에 시작 화면이 한 번 열리며 신규로 표시됩니다.
- **더 많은 앱을 게임과 구별하기**: `Library.Classifiers`에 `ITitleClassifier`를 추가합니다. 분류기는 순서대로 질문받고 첫 답이 이깁니다.
- **다른 콘텐츠 소스**: `IContentSource`를 구현해서, 예를 들어 네트워크 공유의 패키지를 나열하고, `Library`에 넘깁니다.
- **타이틀의 새 보기**: `TileGrid`는 어떤 `ITileTemplate`이든 받습니다. `RowTemplate`은 `RowData` 설명으로 줄을 만들고, `CoverTileTemplate`은 표지를 만듭니다.
