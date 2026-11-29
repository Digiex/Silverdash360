# 설치

Silverdash360은 두 부분으로 되어 있습니다. 실행에 필요한 모든 것이 들어 있는 기본 패키지([Digiex의 Silverdash360 스레드](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)에서 받음)와, 그 위에 덮어쓰는 최신 업데이트의 파일([GitHub](https://github.com/Digiex/Silverdash360/releases/latest)에서 받음)입니다.

## 필요한 것

- **홈브루를 실행하는 Xbox 360**(RGH 또는 JTAG). Silverdash360은 정품 본체용으로 서명되어 있지 않으므로 정품 본체에서는 시작되지 않습니다.
- **본체로 파일을 복사할 방법**. FTP 클라이언트나 USB 드라이브 등.

## 1. 기본 패키지 다운로드

[Digiex의 Silverdash360 스레드](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/) 첫 게시물에서 `Silverdash360-0.1.2-console.zip` 같은 기본 패키지를 다운로드하고 압축을 풉니다. Silverdash360에 필요한 모든 것이 들어 있는 `Silverdash360` 폴더가 있습니다.

<a id="2-add-the-latest-update"></a>
## 2. 최신 업데이트 추가

기본 패키지는 버전마다 업데이트되지 않으므로, 가장 최신 버전의 파일을 추가합니다. `Silverdash360` 폴더 옆에 이 작업을 하는 스크립트 두 개가 있습니다. GitHub에서 최신 릴리스를 다운로드하고 확인한 다음, 그 파일을 폴더에 넣습니다.

- **Windows 10 이상**: `install_updates.cmd`를 두 번 클릭합니다.
- **macOS 12 이상**: `install_updates.command`를 두 번 클릭합니다. macOS가 악성 소프트웨어인지 확인할 수 없다고 하면, 마우스 오른쪽 버튼으로 클릭하고 **열기**를 선택한 다음 다시 **열기**를 선택합니다. 또는 터미널에서 `bash install_updates.command`를 실행합니다.

패키지의 런타임이 네이티브 이미지가 만들어진 대상과 다르면, 스크립트는 본체 자체의 업데이트와 마찬가지로 네이티브 이미지는 넣지 않습니다. 더 새로운 릴리스가 나올 때마다 폴더를 본체에 복사하기 전에 다시 실행하세요.

또는 직접:

1. GitHub에서 [최신 릴리스](https://github.com/Digiex/Silverdash360/releases/latest)의 zip(`Silverdash360-0.1.2.zip` 등)을 다운로드합니다.
2. 그 안의 모든 것을 기본 패키지의 `Silverdash360` 폴더에 압축 해제하여 기존 파일을 바꿉니다. `LICENSE.md`, `INSTALL.txt`, `NativeImage.txt`는 빼도 됩니다.

최신 릴리스가 기본 패키지와 같은 버전이면 추가할 것이 없습니다.

## 3. 본체에 복사

`Silverdash360` 폴더를 FTP나 USB 드라이브로 본체의 하드 드라이브(예: `Hdd1:\Apps\Silverdash360`)에 복사합니다.

## 4. 시작

파일 관리자나 런처로 그 폴더의 `default.xex`를 시작합니다. 처음 시작하면 Silverdash360과 함께 FTP 서버를 시작할지 등 몇 가지 기본 설정이 있는 시작 화면이 나오고([시작 화면](settings.md#welcome-screen) 참조), 본체의 모든 패키지를 읽습니다. 컬렉션이 크면 1~2분 걸립니다. 읽는 동안 게임과 앱이 차례로 채워지고, 그 다음부터는 빨리 시작됩니다.

Silverdash360은 설정, 읽어 온 라이브러리, 다운로드한 박스 아트를 `default.xex` 옆의 `Data` 폴더에 보관합니다. `Data`를 삭제하면 처음부터 다시 시작합니다.

## 다음 단계

- 새 버전은 원할 때 알아서 설치됩니다: [업데이트](updating.md)를 참조하세요.
- 사용법을 익히려면 [둘러보기](getting-around.md)를 참조하세요.
- Silverdash360을 직접 빌드하거나, 실행 기반이 되는 앱에서 기본 패키지를 만들려면 [개발](development.md)을 참조하세요.
