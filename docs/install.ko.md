# 설치 { #installing }

Silverdash360은 [GitHub](https://github.com/Digiex/Silverdash360/releases/latest)에서 받는 다운로드 하나입니다. 필요한 모든 것이 들어 있는 폴더이며, 이 폴더를 본체에 복사합니다.

## 필요한 것 { #what-you-need }

- **홈브루를 실행하는 Xbox 360**(RGH 또는 JTAG). Silverdash360은 정품 본체용으로 서명되어 있지 않으므로 정품 본체에서는 시작되지 않습니다.
- **본체로 파일을 복사할 방법**. FTP 클라이언트나 USB 드라이브 등.

## 1. 다운로드 { #1-download-it }

[최신 릴리스](https://github.com/Digiex/Silverdash360/releases/latest)에서 **`Silverdash360-Xbox360-<version>.zip`**(`Silverdash360-Xbox360-1.0.0.zip` 등)을 다운로드하고, `Silverdash360`이라는 새 폴더에 압축을 풉니다.

!!! note "어떤 파일인가요?"
    릴리스에는 zip이 여러 개 있습니다. 본체에 새로 설치하거나 직접 업데이트할 때는 `Silverdash360-Xbox360-<version>.zip`만 있으면 됩니다.

    - `AutoUpdate.zip`은 아직 Silverdash360 0.5.0 이하를 실행하는 본체용입니다. 그 버전의 업데이트 기능이 알아서 받아 새 버전으로 넘어갑니다([업데이트](updating.md#from-050-or-older) 참조). 직접 설치하지 마세요.
    - `Silverdash360-<version>.zip`은 예전 기본 패키지의 `install_updates` 스크립트용이며 같은 파일이 들어 있습니다. 필요 없습니다.
    - `Silverdash360-Windows-<version>.zip`은 PC용 Silverdash360입니다: [PC에서 사용](pc.md)을 참조하세요.

    Digiex의 기본 패키지는 이제 필요 없습니다. zip에 모든 것이 들어 있습니다. 라이선스는 `LICENSE.md`에, 포함된 소프트웨어의 라이선스는 `THIRD-PARTY-NOTICES.md`와 `licenses` 폴더에 있습니다.

## 2. 본체에 복사 { #2-copy-it-to-the-console }

`Silverdash360` 폴더를 FTP나 USB 드라이브로 본체의 하드 드라이브(예: `Hdd1:\Apps\Silverdash360`)에 복사합니다.

## 3. 시작 { #3-start-it }

파일 관리자나 런처로 그 폴더의 `default.xex`를 시작합니다. 처음 시작하면 Silverdash360과 함께 FTP 서버를 시작할지 등 몇 가지 기본 설정이 있는 시작 화면이 나오고([시작 화면](settings.md#welcome-screen) 참조), 본체의 모든 패키지를 읽습니다. 컬렉션이 크면 1~2분 걸립니다. 읽는 동안 게임과 앱이 차례로 채워지고, 그 다음부터는 빨리 시작됩니다.

Silverdash360은 설정, 읽어 온 라이브러리, 다운로드한 박스 아트를 `default.xex` 옆의 `Data` 폴더에 보관합니다. `Data`를 삭제하면 처음부터 다시 시작합니다.

## 다음 단계 { #next }

- 새 버전은 원할 때 알아서 설치됩니다: [업데이트](updating.md)를 참조하세요.
- 사용법을 익히려면 [둘러보기](getting-around.md)를 참조하세요.
- 무언가 제대로 되지 않으면 [문제 해결](troubleshooting.md)을 참조하세요.
- Silverdash360을 직접 빌드하려면 [개발](development.md)을 참조하세요.
