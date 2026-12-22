# Silverdash360

Silverdash360은 Xbox 360용 대시보드입니다. 본체에 있는 게임과 앱을 박스 아트와 함께 보여 주고 실행합니다. 본체의 드라이브와 네트워크의 미디어 서버에서 음악, 비디오, 사진을 재생하고, 본체의 드라이브를 FTP로 공유하기도 합니다. .NET 10과 Avalonia에서 [Xbox360ADK](https://github.com/Digiex/Xbox360ADK)를 사용해 C#으로 작성되었습니다.

| | |
|---|---|
| ![홈](images/home.webp) | ![표지로 보는 게임](images/games-covers.webp) |
| 홈: 최근 플레이한 항목과 앱 | 표지가 놓인 선반, 글자마다 머리글이 있음 |
| ![목록으로 보는 게임](images/games-list.webp) | ![타이틀 세부 정보](images/title-details.webp) |
| 같은 선반을 목록으로 | 타이틀의 세부 정보와 도전 과제 |
| ![미디어](images/media.webp) | ![프로필](images/profile.webp) |
| 드라이브, 미디어 서버, 다운로드한 비디오 | 내 프로필과 플레이한 타이틀 |
| ![검색](images/search.webp) | ![설정](images/settings.webp) |
| 입력하는 대로 검색 | 설정 |
| ![테마](images/theme.webp) | ![테마 편집기](images/theme-editor.webp) |
| 테마 | 테마 편집기 |

## 기능 { #what-it-does }

- **게임과 앱**: 하드 드라이브와 USB 드라이브에 설치된 모든 것. 주문형 게임, 아케이드, 인디, 데모, Xbox 1 게임, `Apps` 및 `Games` 폴더의 홈브루까지, Xbox 마켓플레이스의 박스 아트와 스토어 세부 정보와 함께 보여 줍니다. [게임과 앱](games-and-apps.md)
- **최근 플레이**: 마지막으로 플레이한 타이틀과 드라이브에 들어 있는 디스크를 홈 페이지에 보여 줍니다.
- **미디어**: 드라이브, 데이터 디스크, Plex 같은 DLNA 미디어 서버의 음악, 비디오, 사진과 Xbox LIVE에서 다운로드한 비디오. [미디어](media.md)
- **내 프로필**: 게이머태그, 게이머 점수, 도전 과제. 프로필마다 저장된 게임, 테마, 플레이한 타이틀이 따로 있고, 가이드에서 로그인하거나 로그아웃하면 Silverdash360도 따라갑니다. 아무도 로그인하지 않아도 작동합니다. [둘러보기](getting-around.md#me)
- **테마**: 본체 대시보드의 테마와 배경 화면, 기본 제공 Spectrum, Day, Night, 첫 대시보드의 블레이드 색, 그리고 직접 조합할 수 있는 테마 편집기. 프로필마다 각자의 테마를 씁니다. [설정](settings.md#themes)
- **FTP 서버, 파일 브라우저, 저장소**: 네트워크를 통한 본체의 드라이브, 그 안의 모든 파일, 그리고 공간을 차지하는 것. [설정](settings.md)
- **업데이트**: 새 버전이 나오면 알려 주고 설치합니다. [업데이트](updating.md)
- **시작 화면**: 처음 시작할 때는 기본 설정을, 업데이트 후에는 새 설정을 보여 줍니다. [설정](settings.md#welcome-screen)

## 시작하기 { #getting-started }

1. [설치합니다](install.md): 홈브루를 실행하는 Xbox 360과 GitHub에서 받는 다운로드 하나가 필요합니다.
2. 사용법을 익힙니다: 조작법은 [둘러보기](getting-around.md)에 있습니다.
3. 무언가 제대로 되지 않으면 [문제 해결](troubleshooting.md)을 보고, 거기에 없으면 GitHub에 [알려 주세요](issues.md). 기능 아이디어도 그곳에 남겨 주세요.

Silverdash360은 [Digiex](https://digiex.net)가 만듭니다. 소스는 [GitHub](https://github.com/Digiex/Silverdash360)에 있으며, 직접 빌드하려면 [개발](development.md)을 참조하세요. 기여와 풀 리퀘스트를 환영합니다: [기여하기](contributing.md)를 참조하세요.
