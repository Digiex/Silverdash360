# 문제 해결 { #troubleshooting }

## 시작되지 않거나 본체의 대시보드로 돌아감 { #it-doesnt-start-or-goes-back-to-the-consoles-dashboard }

- 폴더에 기본 패키지의 모든 것(`default.xex`, `xcoreclr.dll`, `agcore.dll` 등)과 그 위에 업데이트의 파일(`Silverdash360.dll`, `AppManifest.xaml`, `XboxAppManifest.xml`)이 있는지 확인하세요. [설치](install.md)를 참조하세요.
- 직접 만든 런타임은 Plex v0.0.0.7에서 만들어야 합니다: [런타임](development.md#the-runtime)을 참조하세요.
- 본체가 홈브루를 실행해야 합니다.

## 게임이나 앱이 없음 { #a-game-or-app-is-missing }

- 선반에는 설치된 타이틀만 표시됩니다. 선반에서 BACK, **표시**, **전체**를 고르면 나머지도 보여 줍니다.
- 설정의 **라이브러리 새로 고침**은 모든 패키지를 다시 읽습니다.
- 홈브루는 `Hdd1`과 `Usb0`~`Usb2`의 `Apps` 및 `Games` 폴더에서, 안에 `default.xex`가 있는 폴더마다 찾습니다. `Apps`에 있는 앱 폴더에 그것이 없으면 폴더 이름과 같은 `.xex`(`Aurora\Aurora.xex`)나 `.xex` 하나만 있어야 합니다.

## 추가 콘텐츠, 저장된 게임, 다운로드한 비디오가 없음 { #an-add-on-save-or-downloaded-video-is-missing }

시작할 때는 새 게임, 앱, 테마만 찾습니다. 타이틀의 추가 콘텐츠, 업데이트, 저장된 게임은 그 페이지를 열 때 다시 읽으며, 설정의 **라이브러리 새로 고침**은 다운로드한 비디오까지 모든 것을 읽습니다.

## 박스 아트나 테마가 없음 { #the-box-art-or-the-theme-is-missing }

- 박스 아트는 타이틀이 처음 표시될 때 x360db에서, 없으면 Xbox 마켓플레이스에서 가져오므로, 본체가 한 번은 인터넷에 연결되어야 합니다. 어느 쪽에도 없는 타이틀은 종류별 표지를 받습니다.
- 사용 중인 테마는 보관되므로 시작할 때 바로 표시됩니다. 처음이나 다른 테마를 고른 뒤에는 그 패키지를 찾은 다음에 표시됩니다.
- 프로필마다 각자의 테마가 있고, 아무도 로그인하지 않았을 때도 마찬가지입니다: [테마](settings.md#themes)를 참조하세요.

## 비디오가 재생되지 않음 { #a-video-doesnt-play }

본체가 재생하는 형식은 [미디어](media.md#formats)를 참조하세요. MKV와 AVI 파일은 표시되지만 재생할 수 없습니다.

## 미디어 서버가 표시되지 않음 { #a-media-server-isnt-listed }

[미디어 서버](media.md#media-servers)를 참조하세요.

## 처음부터 다시 시작 { #starting-afresh }

Silverdash360은 설정, 읽은 라이브러리, 박스 아트, 로그를 `default.xex` 옆의 `Data` 폴더에 보관합니다. 폴더나 그 안의 파일을 삭제하면 그것 없이 시작합니다.

| `Data` 안 | |
|---|---|
| `settings.txt` | 선반 옵션과 그 밖의 설정 |
| `library.bin` | 읽은 본체의 게임, 앱, 그 밖의 패키지. 모든 프로필에 공통이며, 빨리 시작하기 위한 것 |
| `Profiles` | 저장된 게임과 테마 같은 각 프로필 자체의 패키지. 프로필마다 파일 하나 |
| `ThemeChoice` | 각 프로필이 고른 테마와 아무도 로그인하지 않았을 때의 테마 |
| `CurrentTheme` | 각 프로필이 사용 중인 테마. 바로 표시하기 위한 것 |
| `CustomTheme` | 테마 편집기에서 만든 테마. 각 프로필의 것과 로그인하지 않았을 때의 것 |
| `SavedThemes` | **다른 이름으로 저장...**으로 저장한 모든 사용자용 테마 |
| `Art` | 다운로드한 박스 아트와 스토어 세부 정보 |
| `Logs` | 한 일의 기록: 이번 실행은 `silverdash.log`, 그 전 실행은 `silverdash.log.last` |

여기 있는 방법으로 해결되지 않으면 GitHub에 [문제를 알려 주세요](issues.md#reporting-a-problem). 문제가 생긴 실행의 `Logs\silverdash.log.last`가 도움이 됩니다.
