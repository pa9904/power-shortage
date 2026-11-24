# 전력 부족

정전된 지하 시설에서 전력 셀 하나로 장치를 번갈아 작동시키는 1인칭 3D 퍼즐 어드벤처입니다. 이 데모의 첫 목표는 전력 셀을 들고 정비 구역 첫 방의 초록색 출구 패널에 도착하는 것입니다.

## 데모 열기

1. Unity Hub에서 이 폴더를 추가하고 Unity `6000.6.7f1`로 엽니다. 렌더 파이프라인은 Built-in입니다.
2. `Assets/Scenes/MaintenanceDemo.unity`를 열어 Play를 누릅니다. 씬 파일이 없다면 `Tools → Power Shortage → Create Maintenance Demo`를 한 번 실행해 생성합니다.
3. Game 뷰를 클릭한 뒤 WASD로 이동하고 마우스로 조준합니다. 노란 셀을 보고 E로 집은 뒤 파란 소켓을 보고 E로 꽂습니다. 같은 소켓에 E를 다시 누르면 셀이 손으로 돌아오고 문이 닫힙니다. Esc로 마우스를 풉니다.

**풀이**　열린 셔터를 지나 왼쪽 점검 통로의 초록색 걸쇠를 E로 풉니다. 점검 통로로 돌아와 셀을 회수한 다음, 같은 통로로 재진입해 출구 패널을 E로 조작합니다. 셔터가 닫힌 뒤에도 점검 통로는 열려 있습니다.

## 씬과 코드

- `Player`의 `CharacterController`와 `PrototypeWalk`가 이동과 카메라를 처리합니다. `PlayerInteraction`이 화면 중앙에서 2.25m 안의 첫 콜라이더를 검사합니다.
- `Cell`의 `PowerCell`은 같은 오브젝트를 `Camera/Hand`와 `Socket/Mount` 사이에서 이동시킵니다. 손이나 소켓에 붙은 셀의 콜라이더는 꺼지고, 소켓은 자체 콜라이더로 조준합니다.
- `PowerSocket`이 장착과 회수를 결정합니다. `SlidingDoor`는 전력 변경에 따라 콜라이더가 달린 문짝을 한 번에 이동시킵니다. 문턱에서 소켓에 손이 닿지 않도록 서로 떨어뜨렸습니다.
- `ManualLatch`는 셔터 너머에 있으며 점검 통로의 문을 엽니다. `MaintenanceExit`는 통로가 열려 있고 플레이어가 셀을 들고 있는지 확인합니다.
- Play를 중지했다가 다시 켜면 받침대의 셀 하나, 닫힌 셔터와 점검 통로로 시작합니다. 리프트, 게임 안에서의 구역 리셋, 디스크 저장은 후속 작업입니다.

Unity `6000.6.7f1`의 배치 Play 모드에서 셔터 통과, 바깥쪽에서 걸쇠 조작 차단, 점검 통로 양방향 통과, 같은 셀 회수, 출구 판정과 씬 재로딩 후 초기 상태를 확인했습니다.

## 두 컴퓨터에서 작업하기

`Assets`와 각 `.meta`, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings`를 전용 저장소에 함께 커밋합니다. 양쪽 Unity Hub에 같은 패치 버전을 설치합니다. Windows 빌드용 모듈이 설치된 환경에서는 File → Build Profiles에서 Windows x86-64를 선택하고 씬 목록에 `MaintenanceDemo`가 있는지 확인합니다.

에셋 설치와 코드 참고 자료는 [외부 자료 기록](THIRD_PARTY.md)에 있습니다.
