# 기여하기 { #contributing }

기여를 환영합니다. 수정, 기능, 문서, 내 본체에서의 테스트, 좋은 버그 보고 모두 좋습니다. 풀 리퀘스트는 [GitHub](https://github.com/Digiex/Silverdash360/pulls)로 보내 주세요.

## 도울 수 있는 방법 { #ways-to-help }

- **문제와 아이디어 알리기**: [GitHub Issues](https://github.com/Digiex/Silverdash360/issues)에. [문제와 아이디어](issues.md)를 참조하세요.
- **내 본체에서 테스트하기**: 특히 큰 컬렉션, USB 드라이브, 미디어 서버, 다른 사람에게는 없을 수 있는 테마로. 무엇이 되고 무엇이 안 되는지 알려 주세요.
- **내 언어로 번역하기**: [번역하기](translating.md)를 참조하세요.
- **문서 개선하기**: 여기 있는 모든 페이지에는 `docs` 폴더의 해당 파일로 가는 편집 링크가 있습니다.
- **무언가 고치거나 기능 추가하기**: 풀 리퀘스트로.

## 시작하기 전에 { #before-you-start }

작은 수정은 풀 리퀘스트만으로 충분합니다. 새 기능이나 큰 변경은 시간을 들이기 전에 어떻게 작동해야 할지 합의할 수 있도록, 먼저 [이슈](https://github.com/Digiex/Silverdash360/issues)를 열거나 이미 있는 이슈에 댓글을 남겨 주세요. [good first issue](https://github.com/Digiex/Silverdash360/labels/good%20first%20issue)와 [help wanted](https://github.com/Digiex/Silverdash360/labels/help%20wanted) 레이블이 붙은 이슈가 시작하기 좋습니다.

## 변경하기 { #making-a-change }

1. 저장소를 포크하고 `master`에서 브랜치를 만듭니다.
2. 빌드를 설정합니다. `.\tools\Configure.ps1`을 실행하면 [Silverlight360](https://github.com/Digiex/Silverlight360) SDK를 찾거나 복제해서 설정합니다. 그리고 런타임을 직접 만듭니다([개발](development.md#building)과 [런타임](development.md#the-runtime) 참조).
3. 주변 코드의 스타일에 맞춰 변경합니다.
4. 홈브루를 실행하는 본체나 [xenia-edge](development.md#running-in-xenia-edge)에서 시험합니다. Debug 빌드, 본체에 올리는 `tools\deploy.py`, `tests`의 테스트를 씁니다([디버그 서버와 테스트](development.md#debug-server-and-tests) 참조).
5. 사용자가 보거나 하는 것을 바꾸면 `docs`의 문서를 업데이트합니다.
6. `master`를 대상으로 풀 리퀘스트를 엽니다.

## 풀 리퀘스트 { #pull-requests }

- 검토하기 쉽도록 하나에 변경 하나만 담으세요. 수정과 관계없는 기능은 풀 리퀘스트 두 개입니다.
- 무엇을 왜 바꾸는지, 어떤 이슈를 고치는지(`Fixes #12`), 어떻게 테스트했는지 적어 주세요. 어떤 본체에서 또는 xenia에서, 어떤 테스트 모음이 통과했는지입니다.
- 화면에 나오는 것은 스크린샷이 도움이 됩니다. `tools\screenshot.py`가 실행 중인 Debug 빌드에서 찍습니다([tests README](https://github.com/Digiex/Silverdash360/blob/master/tests/README.md) 참조).
- 커밋 메시지는 변경이 하는 일을 짧은 첫 줄로 말합니다. 예: "Keep a theme pick for each profile".
- `tools\Build.ps1 -Release`로 새 경고 없이 빌드되어야 합니다.

## 넣을 수 없는 것 { #what-cant-go-in }

- **런타임과 도너 앱의 파일**: `default.xex`, `xcoreclr.dll`, 프레임워크 어셈블리, 그 밖에 Plex 앱이나 Microsoft에서 나온 모든 것. Digiex가 배포할 수 있는 것이 아니므로, 저장소나 GitHub 릴리스에는 절대 들어가지 않습니다.
- **Xbox 360 SDK의 코드나 파일**, 또는 라이선스가 허락하지 않는 다른 사람의 프로젝트에서 나온 것.
- **본체 펌웨어에서 가져온 것**, 예를 들어 대시보드의 파일. Silverdash360은 대신 본체에서 그것을 읽습니다.

## 라이선스 { #license }

Silverdash360은 추가 조건이 있는 [PolyForm Noncommercial License 1.0.0](https://github.com/Digiex/Silverdash360/blob/master/LICENSE.md)으로 라이선스됩니다. 풀 리퀘스트를 열면 기여한 내용이 같은 조건으로 라이선스되는 데 동의하는 것입니다.

## 질문 { #questions }

[Digiex의 Silverdash360 스레드](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)나 작업 중인 이슈에서 물어보세요.
