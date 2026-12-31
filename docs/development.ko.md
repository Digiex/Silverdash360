# 개발 { #development }

Silverdash360은 .NET 10과 Avalonia 기반의 C#과 XAML이며, [Xbox360ADK](https://github.com/Digiex/Xbox360ADK)로 Xbox 360용으로 빌드합니다.

## 빌드 { #building }

Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), 그리고 Xbox360ADK가 필요합니다. Xbox360ADK는 이 저장소 옆의 `Xbox360ADK`라는 폴더에 두거나, 다른 곳에 두고 `ADK360` 환경 변수로 그 폴더를 지정합니다. 키트의 [릴리스](https://github.com/Digiex/Xbox360ADK/releases)에 있는 zip에는 본체용 런타임이 이미 빌드되어 들어 있습니다. 키트의 저장소를 복제했다면 런타임을 [소스에서 빌드](https://github.com/Digiex/Xbox360ADK/blob/main/docs/building-from-source.md)해야 합니다. 사전 컴파일에는 [xenia-edge](https://github.com/has207/xenia-edge)도 필요하며, 그 위치는 키트의 폴더에서 PowerShell로 한 번만 알려 주면 됩니다.

```powershell
.\tools\Configure.ps1 -Xenia C:\xenia\xenia_edge.exe
```

그다음 같은 폴더에서:

```powershell
.\tools\Build-XboxApp.ps1 -Project ..\Silverdash360\src\Silverdash360\Silverdash360.csproj -Aot
```

패키지는 `src\Silverdash360\bin\Release\xbox\`에 있습니다. Silverdash360 실행에 필요한 모든 것이 들어 있으므로, 폴더를 본체에 복사하고 그 `default.xex`를 시작하면 됩니다.

- `-Aot`는 코드를 미리 네이티브 이미지, 즉 `.ni.dll` 파일로 컴파일합니다. 컴파일러는 본체 자체의 것이므로 xenia에서, 또는 `-CompileOn Devkit`을 붙이면 개발 키트에서 실행됩니다. `aot-assemblies.txt`에는 컴파일할 어셈블리가, `app.aotprofile`에는 메서드가 나열되어 있습니다. 키트의 [사전 컴파일](https://github.com/Digiex/Xbox360ADK/blob/main/docs/aot.md) 페이지를 참조하세요.
- 이 옵션이 없으면 빌드가 더 빠르고 xenia도 필요 없지만, 본체가 실행하면서 코드를 컴파일합니다. 그렇게 하면 Silverdash360이 시작하는 데 약 5초가 아니라 18초가 걸렸습니다.
- 디버그 서버는 설정 > **디버그 서버**로 켤 때까지 꺼져 있습니다. `default.xex` 옆에 `debug-server`라는 파일을 두면 파일이 있는 동안 실행할 때마다 켜지며, 테스트용입니다. 암호가 없으므로 다른 사람에게 줄 빌드에는 이 파일을 넣지 마세요.

PC용 버전은 별도의 프로젝트입니다. [PC에서 사용](pc.md#building-it)을 참조하세요. [AVALONIA.md](../AVALONIA.md)에는 본체용 버전이 만들어진 과정과 측정한 결과에 대한 메모가 있고, [PLUGINS.md](../PLUGINS.md)는 플러그인과 대시보드 스타일을 만드는 방법을 다룹니다.

## 릴리스 { #releasing }

1. 내보낼 빌드로 본체에서, 정품 본체에서도 테스트(`tests/run_tests.py`)가 통과해야 합니다.
2. `docs`와 그 그림이 새 버전의 동작과 맞고, 프로젝트 파일의 `Silverdash360Version`이 새 버전이어야 합니다. 커밋합니다.
3. `AutoUpdate.zip`은 `silverlight-autoupdate` 브랜치의 것입니다(그 브랜치의 `AUTOUPDATE.md` 참조). Silverlight용 마지막 버전이며, 0.5.0 이하인 본체를 이 버전으로 옮겨 줍니다. 모든 릴리스에서 같은 파일입니다.
4. `.\tools\Release-Xbox360.ps1 -AutoUpdate <AutoUpdate.zip>`은 zip을 `dist`에 빌드하고 확인합니다. 모든 것이 커밋되었는지, 버전이 이전 릴리스보다 높은지, 패키지가 이 커밋의 것인지, 네이티브 이미지와 라이선스가 있는지, 테스트에서 남은 것이 없는지입니다. `-Trial`은 찾아낸 문제를 경고로 바꾸며, 자신의 PC에만 둘 zip에 씁니다. `.\tools\Release-Windows.ps1`은 같은 확인을 거쳐 PC용 `Silverdash360-Windows-<version>.zip`(자체 .NET이 포함된 64비트 Windows용이며, `files.txt`에 모든 파일의 이름이 있음)을 빌드합니다. PC 빌드의 업데이트 기능은 그 zip만 받습니다.
5. `dist\release-notes.md`를 작성합니다. 0.5.0의 업데이트 화면은 처음 12줄을 일반 텍스트로 보여 주므로, 업데이트가 어떻게 진행되는지를 맨 앞에 씁니다.
6. 모든 릴리스가 통과해야 하는 업데이트 테스트를 실행합니다. `.\tools\Test-ReleaseUpdate.ps1 -Console <address>`. `dist`에 있는 Xbox 360용 zip과 Windows용 zip 각각에 대해, 이전 릴리스가 스스로 새 버전으로 업데이트하고 새 버전이 스스로 더 나중 버전(같은 커밋을 999.0.0으로 다시 빌드한 것)으로 업데이트하게 합니다. 둘 다 GitHub처럼 응답하는 PC의 서버에서 각자의 업데이트 기능으로 진행합니다. Windows용 zip은 PC에서 창 없이 시험하고, Xbox 360용 zip은 대시보드가 실행 중이고 디버그 서버가 켜진 본체에서 테스트 전용 폴더(`-Folder`)에 넣어 시험합니다. 통과한 내용은 각 zip의 SHA-256과 함께 `dist\Silverdash360-<version>-update-test.json`에 기록되므로, zip을 다시 빌드하면 테스트도 다시 해야 합니다. 자세한 내용은 `tests/README.md`에 있습니다.
7. 커밋에 `v<version>` 태그를 붙여 푸시하고, `.\tools\Publish-Release.ps1`으로 게시합니다. zip 네 개와 그 `.sha256` 파일이 들어간 사전 릴리스(pre-release)가 됩니다. 두 zip이 지금 상태 그대로 업데이트 테스트를 통과하지 않았다면 아무것도 게시하지 않습니다(`-Check`는 확인만 합니다). 이름순으로 `AutoUpdate.zip`이 첫 번째인지 확인하세요. 0.5.0은 처음 나오는 zip을 받습니다.
8. 모든 대시보드에 제공되기 전에 GitHub의 실제 파일로 시험합니다. 본체에서 `update.check <an older version> https://api.github.com/repos/Digiex/Silverdash360/releases/tags/v<version>`을 실행합니다(0.5.2에서는 `update.url`, `AUTOUPDATE.md` 참조). 그런 다음 최신 릴리스로 만듭니다. `gh release edit v<version> --prerelease=false --latest`. `Silverdash360-<version>-build.txt`는 보관하세요. 릴리스를 빌드한 커밋과 런타임이 적혀 있습니다.

## 문서 { #the-documentation }

이 사이트는 [MkDocs](https://www.mkdocs.org/)(`mkdocs.yml`)로 빌드한 `docs` 폴더입니다. 이를 바꾸는 `master` 푸시가 GitHub Pages에 게시합니다(`.github/workflows/docs.yml`). 미리 보려면:

```powershell
pip install mkdocs==1.6.1 mkdocs-static-i18n==1.3.1 mkdocs-glightbox==0.5.3
python -m mkdocs serve
```

## 디버그 서버와 테스트 { #debug-server-and-tests }

디버그 서버가 켜져 있는 동안(설정 > **디버그 서버**로 켠 뒤부터, 또는 `default.xex` 옆에 `debug-server` 파일이 있으면 시작부터) TCP 포트 4601에서 한 줄에 하나씩 명령을 받고, JSON 한 줄로 답합니다. 라이브러리의 내용, 직접 호출하는 본체의 함수, 메모리, 로그, 화면에 있는 것, 버튼 누르기, 프레임 속도, 대시보드 자체 작업의 벤치마크입니다. 설정에 주소가 표시됩니다. 설정은 보관되므로, 켜진 빌드 위에 배포한 빌드는 켜진 상태로 시작합니다. 암호가 없으므로 켜져 있는 동안에는 네트워크의 누구나 대시보드를 조작할 수 있습니다.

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

빌드가 준비되면 키트의 폴더에서:

```powershell
.\tools\Test-XboxApp.ps1 -Package ..\Silverdash360\src\Silverdash360\bin\Release\xbox -Seconds 600
```

대시보드의 로그를 기록되는 대로 출력하고, 지정한 초가 지나면 xenia를 멈춥니다. 대시보드는 이전 버전의 xenia-edge에 없는 본체 함수로 패키지를 읽으므로 최신 버전을 쓰세요. 그곳에서는 시스템 설정이 본체의 설정을 읽을 수 없습니다.

xenia는 시작하는 타이틀에 별도의 드라이브를 주므로 대시보드가 자신이 어디에서 실행되는지 알 수 없고, xenia의 하드 드라이브에는 `Content` 폴더만 있습니다. 설정, 라이브러리, 아트를 보관하게 하려면 패키지를 xenia 콘텐츠 폴더의 `Content\Silverdash360`에 복사하고 그곳에서 실행하세요. 대시보드는 자신을 `/Hdd1/Content/Silverdash360`으로 인식하고 그 옆의 `Data`에 데이터를 보관합니다. 새로 설치한 것처럼 시작하려면 `Data`를 삭제하세요.

### 문서용 스크린샷 { #screenshots-for-the-docs }

`tools/docs_screenshots.py`는 본체나 xenia에서 디버그 서버를 켜고 실행 중인 대시보드에서 문서의 스크린샷을 한 번에 한 언어씩 찍습니다. `--test-library`는 이를 위해 선반을 테스트 라이브러리의 타이틀로 채웁니다.

```powershell
python tools/docs_screenshots.py 192.168.1.20 --language es --test-library 30
```

영어 스크린샷은 `docs/images/<name>.webp`, 다른 언어는 `<name>.<language>.webp`이며, 그 언어의 문서 페이지에 표시됩니다([문서 번역하기](translating.md#translating-the-docs)).

### 테스트 라이브러리 { #the-test-library }

xenia처럼 설치된 것이 적은 곳에서 어떤 크기의 라이브러리로든 UI를 시험할 수 있도록 테스트 라이브러리가 있습니다. 실제 타이틀을 위한 가짜 패키지로, 본체 자체의 것과 함께 표시됩니다. 선반, 필터, 검색, 저장소, 타이틀 페이지는 이를 실제 패키지처럼 다루며, 박스 아트와 세부 정보는 다른 타이틀처럼 타이틀 ID로 x360db와 xdb에서 가져옵니다. 드라이브에는 아무것도 없으므로 시작하면 테스트 라이브러리에 있다고만 알려 주고, 라이브러리 캐시에는 보관되지 않습니다.

```powershell
python tests/debugclient.py 192.168.1.20 library.test 50
```

패키지에는 `tests/library/TestLibrary.tsv`가 들어 있지 않으므로 `default.xex` 옆에 복사해 두어야 합니다. 디버그 서버의 `library.test`는 종류별 타이틀 수를 받습니다. Xbox 360 게임, 아케이드, 인디 및 XNA, Xbox 1 게임, 앱이며, 여기서는 각각 최대 50개, 또는 전부(약 7,000개)인 `all`, 또는 `off`입니다. `library.test`는 바로 라이브러리를 다시 읽습니다. xenia에서는 종류별 300개 정도로 유지하세요. 그보다 많으면 라이브러리를 읽는 동안 xenia가 "Overflowed stackpoints"로 멈춥니다. 본체에서는 그렇지 않습니다(자체 타이틀 옆에 종류별 1,000개, 약 3,800개 타이틀을 보여 줍니다). 처음 12개 게임에는 타이틀 페이지의 콘텐츠용으로 각각 추가 콘텐츠, 타이틀 업데이트, 저장된 게임이 있습니다. 이들은 별도의 저장 장치에 있으며, 선반 옵션의 **테스트 라이브러리**입니다.

타이틀은 `tools/test_library.py`가 만드는 `tests/library/TestLibrary.tsv`입니다. Xbox 360 게임은 x360db의 `games.json`에서, Xbox 1 게임은 xdb에서, 앱은 압축을 푼 앱 덤프(`--apps <folder>`, 각 앱 폴더와 그 `default.xex`, xextool로 읽음)에서 가져옵니다. 타이틀을 최신으로 만들려면 다시 실행하세요.

시작할 때 프로필로 로그인하려면 `--logged_profile_slot_0_xuid=<offline XUID>`로 xenia를 시작하세요. xenia는 받은 플래그를 구성에 보관하므로, 다시 아무도 로그인하지 않은 상태로 시작하려면 그곳에서 그 줄을 지우세요. 대시보드 실행 중 로그인과 로그아웃은 xenia의 Profile 메뉴에서 합니다.

디버그 서버와 FTP 서버를 쓰려면, 그 옵션이 있는 경우 `--systemlink_transport=off`로 xenia를 시작하세요. 그렇지 않으면 xenia의 System Link 에뮬레이션이 대시보드의 소켓을 가져가서 PC에서 아무것도 대기하지 않습니다. xenia는 포트 21을 10021로 옮기며, 그곳의 하드 드라이브에는 `Content` 폴더만 있습니다.

## 작동 방식 { #how-it-works }

모든 것이 C#입니다. 본체 자체의 함수는 서수로 `DllImport`해 호출하며, 구조체는 고정된 빅 엔디언 버퍼로 넘깁니다. `Common/`에 있는 `NativeBuffer`와 `BigEndian`입니다. 화면, 컨트롤러, 가이드, 타일 그리드, 화상 키보드, 미디어 플레이어처럼 어떤 앱에나 공통인 본체의 기능은 Xbox360ADK의 것입니다.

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

라이브러리는 본체의 대시보드가 읽는 방식으로 읽습니다.

1. **콘텐츠**: 모든 타이틀에 대해, 공통 콘텐츠와 로그인한 프로필용으로 `XamContentAggregateCreateEnumerator`를 실행해 0x200바이트 `XCONTENT_DATA_INTERNAL` 레코드를 받습니다. 처음 시작하거나 전체 새로 고침을 할 때는 모든 유형의 것을, 그 밖에는 게임과 앱을 시작하는 유형의 것을 받습니다(아래 참조).
2. **메타데이터**: 패키지마다 `XamContentGetMetaDataInternal`로 이름, 설명, 배급사, 버전, 크기, 썸네일을 읽습니다.
3. **프로필**: `XamUserGetSigninInfo`, 게이머 카드용 `XamUserReadProfileSettings`, `XamUserCreateTitlesPlayedEnumerator`와 `XamUserCreateAchievementEnumerator`, 게임 타일과 게이머 사진용 `XamReadTile`.
4. **실행**: 일부만 다운로드되었거나 손상되지 않았는지 확인한 뒤 패키지의 레코드로 `XamContentLaunchImageInternalEx`를 호출합니다. Apps나 Games 폴더의 실행 파일은 `XamLoaderLaunchTitleEx`와 플래그 0으로, 그 폴더를 D: 드라이브로 해서 시작합니다.
5. **FTP**: 별도 스레드에서 .NET의 블로킹 `Socket`(`Services/NetSockets.cs`, 본체의 Winsock 위에 있는 xsdk의 소켓을 거침)을 쓰며, 소켓을 닫으면 멈추도록 기다릴 때마다 최대 250ms의 `Poll`을 씁니다. 파일에는 드라이브의 장치 경로에 대한 커널의 파일 호출을 씁니다.

`LibraryCache`는 레코드와 헤더 메타데이터를 대시보드가 설치된 폴더의 `Data` 폴더에 보관합니다. 누가 로그인하든 같은 본체의 패키지와 Apps 및 Games 실행 파일은 `library.bin`에, 각 프로필 자체의 패키지(저장된 게임과 테마)는 `Profiles\<offline XUID>.bin`에 보관합니다. 패키지는 레코드의 XUID와 상관없이 프로필의 열거가 찾은 것이면 그 프로필의 것입니다. 시작할 때는 저장한 라이브러리, 즉 본체의 패키지와 로그인한 프로필의 패키지를 먼저 보여 줍니다. 그다음 게임과 앱을 시작하는 유형만 디스크 설치와 테마와 함께 다시 나열합니다. 본체에서는 나열하는 유형마다 패키지가 아무리 적어도 2초 넘게 걸리고, 패키지마다 약 16ms가 더 걸리는데, 이 유형들은 수천 개 중 수백 개에 불과합니다. 본체의 나열은 겹쳐서 실행되므로 아홉 유형을 동시에, 각각 스레드 하나로 나열합니다. 하나씩 하면 25초, 동시에 하면 13초입니다(디버그 서버의 `library.types`가 둘 다 측정합니다). 추가 콘텐츠, 저장된 게임, 아바타 아이템, 비디오 등은 저장한 그대로 둡니다. 타이틀의 페이지는 그 타이틀의 패키지를 다시 나열하며(Air Band처럼 앱을 담은 추가 콘텐츠는 그 안에서 찾은 것을 유지합니다), 설정의 **라이브러리 새로 고침**은 모든 것을 나열합니다. 파일이 모르는 패키지만 헤더를 읽습니다. 아무도 로그인하지 않았으면 본체의 것만 보여 줍니다. 가이드에서 프로필이 로그인하거나 로그아웃하면 프로필 부분만 바뀝니다. 새 프로필의 파일과 열거를 읽고, 그 프로필과 이전 프로필이 관련된 타이틀을 다시 만들며(플레이 통계와 저장된 게임만 바뀌면 복사), 본체의 패키지는 그대로 둡니다. 새로 고침 중에 로그인하면 그 프로필이 표시될 때까지 새로 고침이 일시 중지됩니다. 디버그 서버의 `library.profile`은 그 단계를 하나씩 측정하고 전체 빌드와 비교해 확인합니다. 라이브러리, 아트, 마켓플레이스 읽기는 사용자가 움직이는 동안 일시 중지되며(`UiIdle`), 저장은 이전 파일을 바꾸기 전에 새 파일에 쓰므로 도중에 게임을 시작해도 잃지 않습니다.

**테마**: 사용 중인 테마는 프로필마다 `Data\CurrentTheme\<offline XUID>`에 보관됩니다. 배경 화면과 첫 번째 배경 화면에서 계산한 색, 그리고 테마 이름(`package:<title>/<file>` 또는 `builtin:<n>`)을 적은 `theme.txt`입니다. 시작할 때는 프로필의 테마 선택만 읽습니다. 그것이 보관한 테마를 가리키면 패키지를 마운트하거나 배경 화면을 다시 샘플링하지 않고 배경 화면과 색을 그곳에서 가져옵니다. 테마 파일은 바뀌지 않으므로 이름만 비교합니다. 내장 테마 목록은 테마 선택기가 원할 때만 DashPack(본체에서는 `\Device\Harddisk0\SystemExtPartition\Content\0000000000000000\FFFE07DF\00008000\FFFE07DF00000006`)에서 읽습니다. Xbox 대시보드에서 만든 사진 테마는 배경 화면을 JPEG가 아니라 원시 픽셀로 보관합니다. ` RGB`, 빅 엔디언 워드로 된 너비와 높이, 그다음 한 줄씩 빨강, 초록, 파랑 바이트입니다. `WallpaperImage`가 백그라운드에서 이를 `WriteableBitmap`의 픽셀로 바꿉니다. 고른 테마도 프로필마다, 그리고 아무도 로그인하지 않았을 때용으로 `Data\ThemeChoice\<offline XUID or Nobody>.txt`에 있습니다. 고른 것이 없으면 Xbox 대시보드의 테마를 따르며, 아무도 로그인하지 않았을 때 그것은 Silverdash 자체의 모습입니다. 편집기에서 만든 테마는 프로필마다 `Data\CustomTheme`에, 모든 사용자용으로 저장한 것은 `Data\SavedThemes`에 보관됩니다.

**미디어**: 음악과 비디오는 키트의 `MediaPlayer`(`adkmedia.dll`에 있는 FFmpeg, 무언가를 처음 재생할 때 로드됨)로 재생하며, 드라이브의 파일은 장치 경로로, 미디어 서버의 파일은 URL로 엽니다. 본체 자체에서 실행되는 HTTP 서버인 `LocalMediaServer`(포트 4602, 시작할 때마다 만드는 키가 모든 URL에 들어감)는 사진과 플러그인이 중계하는 스트림을 제공합니다. 미디어 서버는 SSDP 검색으로 찾고 그 ContentDirectory로 탐색합니다. `tests/dlna_server.py`는 시험용 작은 서버입니다.

**아트**(`Services/MarketplaceArt.cs`): 박스 아트, 배경, 배너, 타일은 마켓플레이스에서 이미 보관한 것이 아니면(그것에서 보관한 아트는 그대로 둡니다) 먼저 [x360db](https://github.com/xenia-manager/x360db)에서, GitHub Pages에 있는 그 자체의 사본(`titles/<title ID>/artwork/`, Xbox 1 게임은 마켓플레이스에 있는 대로 Xbox Originals 릴리스 아래)에서 가져와 `Data\Art\<title ID>\x360db-<file>`로 보관합니다. x360db에 없는 Xbox 1 게임의 박스 아트는 [xdb](https://github.com/xemu-project/xdb)에서, 표지의 256×365 썸네일(`titles/<publisher letters>/<game number>/cover_front_thumbnail.jpg`, 따라서 4D530002는 `MS/002`)을 게임 자체의 ID로 가져와 `xdb-boxartlg.jpg`로 보관합니다. 그것이 없으면, 그리고 스크린샷은 Xbox 마켓플레이스(`download.xbox.com`과 카탈로그, HTTP)에서 가져옵니다. 타이틀의 세부 정보(이름, 설명, 장르, 개발사, 배급사, 출시일)도 x360db의 `info.json`에서 가져와 `x360db-info.json`으로 보관하며, x360db에 없는 타이틀만 카탈로그에서 가져옵니다. HTTPS는 .NET의 `HttpClient`(`Compat/Https.cs`)를 거치며, TLS는 `default.xex`에 들어 있는 OpenSSL을, 루트 인증서는 `ssl\cert.pem`에 있는 Mozilla의 것을 씁니다. 소스에 없는 파일은 `.missing` 표시를 남기고 7일 뒤에 다시 묻습니다. 연결할 수 없는 소스는 다른 소스를 막지 않고 2분 동안 내버려 둡니다. 디버그 서버의 `net.https <url>`은 같은 방식으로 요청합니다.

**시스템 설정**(`Services/ConsoleSettings.cs`): Xbox 대시보드의 본체 설정(dash 2.0.17559)을 같은 방식으로 읽고 씁니다. `ExGetXConfigSetting`/`ExSetXConfigSetting`을 통한 XConfig 설정(사용자 범주 3, Xbox 범주 7), 비디오 드라이버의 옵션(`VdSetOption`), `XAudioSetSpeakerConfig`, `XamSetCountry`, `NtSetSystemTime`, `XamSetConsoleFriendlyName`, 그리고 리모컨용 시스템 컨트롤러입니다. 네트워크 설정(`Services/NetworkSettings.cs`, `Native/XNet.cs`)은 xam의 네트워크 구성(`XnpLoadConfigParams`/`XnpSaveConfigParams`, 그다음 `XnpConfig`, xam은 이를 XConfig 범주 5에 암호화해 보관합니다)과 무선 어댑터의 옵션(`XNetGetOpt`/`XNetSetOpt`)을 거칩니다. 네트워크 통계는 Xbox 대시보드처럼 본체의 소켓으로 측정합니다. `x1ds.xboxlive.com:3074`로의 UDP 에코, `networktest.xboxlive.com`으로의 업로드, `speedtest.xboxlive.com`에서의 HTTP 다운로드입니다. 시스템 정보(`Services/SystemInfo.cs`)는 `XeKeysGetKey`/`XeKeysGetConsoleID`로 일련 번호와 본체 ID를, 내보내기에서 커널의 버전을 읽고, 지원 코드는 Xbox 대시보드가 만드는 대로 만듭니다. 단 E와 P는 예외입니다. `XamPackageManagerGetAuthoritativeManifestVersion`은 앱이 호출하면 본체를 멈추게 하므로 그 둘은 뺐습니다. HDMI나 DVI 디스플레이에서는 해상도 목록에 `VdEnumerateVideoModes`가 주는 모드를 더하고, 모드를 나열할 수 없으면 대신 HDTV 목록을 보여 줍니다. 해상도는 `VdSetDisplayModeOverride`로 기록하고, 그다음 `VdSetDisplayMode`가 설정과 재정의에서 나오는 모드로 출력을 바꿉니다. 커널은 타이틀이 끝나면 재정의를 잊고 설정만으로 모드를 정하는데, HDMI에서는 그렇게 해서 60Hz 모드만 나옵니다. 그래서 설정만으로 나오지 않는 모드(50Hz의 576p, 720p, 1080p 또는 시험 중인 타이밍)는 `Data\display-mode.txt`에 보관했다가 시작할 때마다 디스플레이를 열기 전에 다시 설정하고(`Services/DisplayModes.cs`), 케이블이 바뀌면 버립니다. 그 목록, 즉 83개 표준 시간대, 42개 지역/국가, 언어 목록은 `ConsoleSettingsTables.cs`에 있습니다. 그런 다음 Silverdash360은 새 크기로 디스플레이를 열기 위해 다시 시작하며, 해상도의 경우 새 해상도로의 시작이 10초 안에 확인되지 않으면 되돌리도록 이전 해상도를 `Data\display-trial.txt`에 보관합니다. 설정 페이지에서 다시 시작하면 설정 섹션과 시스템 설정을 거쳐 그 페이지로 돌아가므로(`Data\settings-return.txt`), B로 같은 길을 되돌아옵니다. 시스템 컨트롤러의 설정 명령(리모컨 설정의 0x95)은 응답 버퍼 없이 보냅니다. `HalSendSMCMessage`는 커널을 잡은 채 응답을 기다리는데, 이 명령들은 응답을 보내지 않기 때문입니다. 디버그 서버의 `xconfig.get <category> <setting> <size>`와 `xconfig.av`가 이를 읽습니다. `display.state`는 출력의 모드, 케이블, 비디오 플래그, 디스플레이가 받는 모드를 알려 줍니다. `display.set <width>x<height>[i] [wide|normal] [pal60|pal50] [test]`는 커널에 그 주사율의 타이밍이 있는 모드라면 무엇이든 디스플레이 설정과 같은 방식(해상도 설정과 케이블의 타이밍, 0x2B)으로 설정하고, 설정만으로 그 모드가 나오는지 알려 주고, 적용한 뒤 다시 시작합니다(`test`를 붙이면 묻기만 합니다). `display.state`는 적용 중인 재정의를 보여 주고, `display.regs <index> [count]`는 디스플레이 컨트롤러의 레지스터를 읽으며, `display.clear`는 재정의와 저장한 모드를 지웁니다.

**업데이트**: 최신 릴리스는 백그라운드 스레드에서 HTTPS로 GitHub의 API에서 가져옵니다. 그 `Silverdash360-Xbox360-<version>.zip`을 대시보드 폴더의 `_release`에 다운로드하고, 릴리스의 크기와 SHA-256으로 확인한 다음 그곳에 압축을 풉니다. 그다음 각 파일을 이름을 바꿔 제자리에 넣고, 그것이 대체하는 파일은 `bak`으로 옮깁니다(시스템은 사용 중인 파일에 이를 허용합니다). 본체의 런타임이 폴더의 모든 DLL을 로드하므로, 새 버전의 `files.txt`에 없는 DLL도 함께 옮깁니다. 실패하면 이전 파일을 되돌립니다. 그런 다음 대시보드가 다시 시작합니다. 디버그 서버의 `update.check`, `update.verify`, `update.install`로 테스트합니다.

## 확장하기 { #extending-it }

- **다른 모습**: `IDashboardShell`을 구현하고 `ShellRegistry.Register`로 ID를 붙여 추가합니다. `Shell` 설정이 다음 시작에 쓸 것을 고릅니다(아는 ID가 아니면 허브가 시작됩니다). 셸은 자체 홈 페이지와 자체 페이지를 가지며, 디버그 서버와 `ShellFlows`를 위해 섹션에 ID로 이름을 붙입니다. `Lists/`의 목록은 자기 방식으로 그리고, 공유 페이지는 `DashboardContext`를 통해 엽니다. `ShellFlows`를 만들고 홈 페이지가 표시될 때와 떠날 때를 알려 주면, 시작 화면, 디스플레이 시험, 업데이트가 허브에서처럼 제공됩니다. 셸은 플러그인으로 따로 빌드할 수도 있습니다. `default.xex` 옆의 `Shells\`에 두는 어셈블리 하나로, `[assembly: DashboardShell(id, typeof(TheShell), ShellRegistry.ApiVersion)]`이 있고 Silverdash의 빌드를 복사하지 않고 참조합니다(Silverdash360-Blades 저장소가 그 예입니다). 그러면 설정에 "대시보드 스타일"이 나옵니다. `default.xex` 옆에 `shell-hub`라는 파일이 있으면 설정과 상관없이 허브가 시작됩니다.
- **새 허브 섹션**: `IDashboardModule`을 구현하거나(또는 `DashboardModule`에서 파생) `ModuleRegistry`에 추가하거나, 허브가 표시되기 전에 `ModuleRegistry.Register`를 호출합니다. 섹션은 뷰, 머리글, 순서, 안내를 제공하고, `ForwardEdges`로 방향 패드의 왼쪽과 오른쪽 끝을 허브에 넘깁니다.
- **새 기본 설정**: 가장 새로운 것보다 하나 높은 `Since`로 `BasicSettings.All`에 `BasicSetting`을 추가합니다. 설정에 표시되고, 그것을 가져오는 업데이트 후에 시작 화면이 한 번 열리며 신규로 표시됩니다.
- **더 많은 앱을 게임과 구별하기**: `Library.Classifiers`에 `ITitleClassifier`를 추가합니다. 분류기는 순서대로 질문받고 첫 답이 이깁니다.
- **다른 콘텐츠 소스**: `IContentSource`를 구현해서, 예를 들어 네트워크 공유의 패키지를 나열하고, `Library`에 넘깁니다.
- **타이틀의 새 보기**: 키트의 `TileGrid`는 어떤 `ITileTemplate`이든 받습니다. 키트의 `RowTemplate`은 `RowData` 설명으로 줄을 만들고, 이 저장소의 `CoverTileTemplate`은 표지를 만듭니다.
