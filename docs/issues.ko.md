# 문제와 아이디어 { #problems-and-ideas }

문제와 기능 요청은 [GitHub Issues](https://github.com/Digiex/Silverdash360/issues)에 남겨 주세요. 해결되거나 완료될 때까지 그곳에서 관리됩니다. 무료 GitHub 계정이 필요합니다. Silverdash360에 관한 질문과 이야기는 [Digiex의 Silverdash360 스레드](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/)에서 하세요.

새로 열기 전에 [열린 이슈](https://github.com/Digiex/Silverdash360/issues)를 훑어보고 이미 있는지 확인하세요. 이슈에 👍를 누르면 나도 원한다는 뜻이 되고, 댓글로 내 경우에 다른 점을 덧붙일 수 있습니다.

## 문제 알리기 { #reporting-a-problem }

먼저 [문제 해결](troubleshooting.md)을 보세요. 거기에 없으면 [문제를 알려 주세요](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). 양식은 다음을 묻습니다.

- **일어난 일**, 그리고 대신 기대한 일.
- **재현 방법**: 섹션, 페이지 또는 타이틀, 그리고 누른 버튼.
- **버전**: 설정의 **버전**, 예: `1.0.0, 빌드 700(커밋 3c4fe74)`. 그리고 0.5.0 이하에서 업데이트한 뒤에 시작된 문제인지. 이미 고쳐졌을 수도 있으니 먼저 [최신 버전](updating.md)으로 업데이트해 볼 만합니다.
- **본체**: 설정의 **시스템 버전**, 그리고 정품 본체(RGH, JTAG)인지, 개발 키트인지, xenia 에뮬레이터인지.
- 사용 중인 **대시보드 스타일과 플러그인**, 있다면: 둘 다 설정에 있습니다. 그것 없이도 문제가 생기는지 알려 주면 큰 도움이 됩니다: [문제 해결](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style)을 참조하세요.
- **로그**, 가능하면: Silverdash360 폴더의 `Data\Logs\silverdash.log.last`(문제가 생긴 실행의 것), 또는 아직 실행 중이면 `silverdash.log`. Silverdash360이 저절로 종료되었거나 시작되지 않으면 `default.xex` 옆의 `default.log`(또는 그 전 실행의 `default.log.last`)와, 본체에 메시지가 표시되었다면 그 사진도 추가하세요. [FTP 서버](settings.md#ftp-server)로 복사해 와서 양식에 끌어다 놓으세요. 로그에는 게이머태그와 게임 및 앱의 이름이 들어 있습니다.

스크린샷이나 화면 사진도 도움이 됩니다.

## 기능 요청 { #asking-for-a-feature }

[기능을 요청하세요](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): Silverdash360이 했으면 하는 일과, 그것이 무엇에 도움이 되는지. Xbox 대시보드나 다른 대시보드에서 어떻게 하는지 알려 주면 유용합니다.

직접 고치거나 만들려면 [기여하기](contributing.md)를 참조하세요. 풀 리퀘스트를 환영합니다.
