# 전력 부족

정전된 지하 시설을 전력 셀 하나로 빠져나가는 1인칭 퍼즐 게임입니다. 중앙 정비동에서 전력 셀을 들고 시작합니다. 다리를 움직이는 데 쓴 셀을 다음 구역에도 가져가야 합니다.

정비동 전체와 2스테이지 물류 구역의 셔틀 검사실, 화물 분류장, 교차 이송실, 출하 제어실, 연동 교량실, 화물 재배치장, 화물 갑문실을 플레이할 수 있습니다.

## 실행

1. Unity Hub에서 저장소 폴더를 Unity `6000.6.7f1`로 엽니다. 렌더 파이프라인은 Built-in입니다.
2. [Workshop 씬](Assets/Scenes/Workshop.unity)을 열고 Play를 누릅니다. `Tools → Power Shortage → Open Stage 1` 메뉴에서도 씬을 열 수 있습니다.
3. 제목 화면에서 **새 게임**을 누릅니다. 저장한 지점부터 하려면 **이어하기**를 선택합니다.

Windows 실행 파일은 `Tools → Power Shortage → Build Windows`에서 만들 수 있습니다. 기본 경로는 `Builds/Windows/PowerShortage.exe`입니다.

| 조작 | 키 |
| --- | --- |
| 이동 | `WASD` |
| 둘러보기 | 마우스 |
| 셀 집기·장착·회수, 장치 조작 | `E` |
| 현재 퍼즐 리셋 | `R` |
| 마우스 잠금 해제 | `Esc` |

체크포인트마다 진행 상황과 시간을 저장합니다. `R`을 누르면 현재 퍼즐을 처음 상태로 되돌리고 타이머는 이어갑니다. 이전 빌드의 저장도 **이어하기**에서 열 수 있습니다.

메뉴와 퍼즐 안내, 시설 표지판은 한국어로 표시됩니다. Windows에서는 시스템에 설치된 맑은 고딕을 사용합니다.

구역을 마치고 출구 단말에서 E를 누르면 셀을 들고 다음 구역으로 이동합니다. 화면 오른쪽 위에서 현재 구역 이름과 스테이지 시간을 확인할 수 있습니다. 이미 마친 구역으로는 돌아갈 수 없습니다.

## 1스테이지 · 정비동

- **중앙 정비동** 양옆에는 서쪽 전력실과 동쪽 제어실이 있습니다. 위층 다리에서 화물문으로 전력을 돌리면 방금 건너온 길이 사라집니다. 아래층에서 중앙으로 돌아오는 길을 찾아야 합니다.
- **화물 검사실**의 반송대는 인도교 중간에서 동쪽으로 이어지는 관제동의 전원이기도 합니다. 적재장과 관제동 위층에서 같은 레일을 조작할 수 있습니다. 검사실 쪽에서 인도교를 열면 적재장까지 곧장 돌아갈 수 있습니다.
- **배선 정비실**에서는 점검실에 전력을 보내고 릴레이를 연결하면 입구 서쪽 문을 열 수 있습니다. 문 너머의 회전교는 사람이 건너는 다리이자 배선실의 전선을 이어 주는 장치입니다.
- **화물 정비장**의 화물대는 셀을 나르는 운반대이자 사람이 건너는 발판입니다. 셀을 실은 화물대가 중앙에 멈추면 입고장 동쪽의 **균형 조정실**이 켜집니다. 양쪽에서 추를 옮겨 승강교를 건너고 화물 정비장으로 돌아갈 지름길을 엽니다.
- **회로 시험실**에서 서쪽 시험기는 균형 조정실에 남긴 두 추의 무게를 읽습니다. 시험실 동쪽 **회로 중계실**에서 이웃한 두 회선의 상태를 교환해 기준에 맞추면 동쪽 시험실로 가는 다리가 놓입니다.
- **격리 반출실**의 노란 발판은 위층에서 에어록을 가로지르는 다리입니다. 전력을 전환하면 같은 발판이 서쪽 우회로의 빈 바닥을 채웁니다. 셀을 뺀 뒤에도 길이 남을 방법을 찾아보세요.
- **최종 부하 검수실**에서는 5 kW를 세 회로에 나눠 씁니다. 반출실 중앙에 벽이 있어 정문에서는 초록색 승인 버튼만 보입니다. 서쪽 통로를 이용해 뒷문을 열면 노란색 버튼으로 최종 셔터를 열 수 있습니다.

정비동의 목표는 처음 플레이할 때 10~15분입니다. 중앙 정비동을 확장하기 전 개발자 기록은 3분 30초입니다. 확장 후 시간은 아직 측정하지 않았습니다. [퍼즐 설계와 플레이테스트 기록](Docs/MAINTENANCE_EXPANSION.md)

## 2스테이지 · 물류 구역

정비동 결과 화면에서 **2스테이지 물류 구역 시작**을 누르면 물류 구역에 들어갑니다. 정비동 기록은 저장되고 물류 구역 시간은 0부터 시작합니다.

**셔틀 검사실**에서는 아래층 셔틀이 멈춘 위치에 따라 위층에서 건널 수 있는 다리가 바뀝니다. 서쪽 검사대의 두 조절기는 A와 B를 함께 움직입니다. 노란 표식에 맞추고 셀을 검사하세요. 미리 발송했다면 같은 버튼으로 반송할 수 있습니다.

**화물 분류장**에서는 서쪽 연결기가 다리를 고정하고 위층 크레인에 전원을 보냅니다. 임시 적재대를 활용해 화물 세 개를 동쪽으로 옮기면 동쪽 다리도 고정됩니다. 서쪽 다리로 입구에 돌아와 셀을 동쪽으로 보내고, 오른쪽 다리로 건너가 셀을 회수합니다.

**교차 이송실**에서는 입구와 양쪽 검수대 중 셀이 없는 두 곳에만 다리가 놓입니다. 각 검수대는 맞은편에 정차한 셀을 읽습니다. 검수를 마치고 셀을 입구로 보내면 서쪽 경사로가 열립니다. 위층에서 두 색의 발판을 맞바꾸면 방금 움직인 발판을 밟고 출고 버튼까지 건너갈 수 있습니다.

**출하 제어실**에서 쓸 수 있는 전력은 5 kW입니다. 교량에 3 kW, 고정 장치에 2 kW, 셔틀 선로에 4 kW가 필요합니다. 셔틀을 보내기 전에 전원을 꺼도 남아 있어야 하는 길을 찾아보세요. 중앙에서 검사를 마치면 동쪽 경사로가 열립니다. 위층에서는 수조 사이로 물을 옮길 때마다 창가의 고가 선로가 움직입니다. 노란 선에 두 수위를 맞추고 셔틀을 출하하세요.

**연동 교량실**에서는 A 정비선 끝에서 상층을 열고 두 배전판의 모든 칸을 한 번씩 연결합니다. 바닥의 노란 선에 서서 칸을 조준하고 E를 누르세요. **1↔ 2↔** 칸에서는 1번과 2번 교량이 각각 반대편 선으로 옮겨갑니다. 조준하면 두 교량의 전환 전후 위치가 보입니다. A1은 1번 교량이 A 정비선에, B2는 2번 교량이 B 출하선에 접속했을 때 통과할 수 있습니다. 바로 전 칸을 다시 누르면 한 칸 되돌립니다.

**화물 재배치장**에서 조작대 오른쪽 소켓에 셀을 넣으면 노란 1번 화물대에 실립니다. 바닥의 노란 선에서 빈칸과 맞닿은 화물을 조준하고 E를 누르세요. 번호가 붙은 화물대 세 개를 정렬하면 직접 건널 수 있습니다. A 정비선 끝에서 승인을 받고 입구 조작대로 돌아와 B 출하선으로 전환하세요.

**화물 갑문실**에서는 셀을 실은 바지선을 네 선착장으로 보냅니다. 오른쪽 소켓에 셀을 꽂고 노란 선에서 조작대를 보세요. A→B를 누르면 A에서 B로 물이 한 칸 이동합니다. 두 수로를 목표 높이에 맞추고 수문을 여세요. 바지선이 도착하면 옆 통로로 따라갈 수 있습니다. 마지막에는 바지선을 고정해 걸어 건너고 셀을 회수합니다.

이전 버전에서 화물 재배치장까지 마쳤다면 **이어하기**로 화물 갑문실 입구에서 시작합니다. 두 스테이지의 시간 기록은 각각 유지됩니다.

[물류 구역 설계와 테스트 항목](Docs/LOGISTICS.md)

## 씬과 코드

- 방과 장치의 배치는 [WorkshopSceneBuilder.cs](Assets/Editor/WorkshopSceneBuilder.cs)에서 시작합니다. 나머지 구역 배치도 같은 폴더의 씬 빌더에 있습니다.
- [WorkshopHub.cs](Assets/Scripts/WorkshopHub.cs)는 전력의 목적지와 복귀로 개방, 화물문 고정 상태를 따로 관리합니다. [WorkshopHubBuilder.cs](Assets/Editor/WorkshopHubBuilder.cs)에서 두 층의 배치를 조절합니다.
- [InspectionWingBuilder.cs](Assets/Editor/InspectionWingBuilder.cs)에서 검사실 인도교와 동쪽 관제동을 연결합니다. 두 분기기의 공통 동작과 인도교 상태는 WorkshopStage의 `UpdateRouteDisplay`와 `UpdateInspection`에서 확인할 수 있습니다.
- [SwingBridge.cs](Assets/Scripts/SwingBridge.cs)는 다리의 방향과 접점 연결을 관리합니다. [ServiceWing.cs](Assets/Scripts/ServiceWing.cs)는 이 연결 상태와 전력 전환기 위치를 확인해 기존 교량에 전력을 보냅니다.
- [BalanceBay.cs](Assets/Scripts/BalanceBay.cs)는 각 추가 어느 쪽에 있는지 기록하고 하중에 따라 승강교를 움직입니다. [FreightMaintenance.cs](Assets/Scripts/FreightMaintenance.cs)는 화물대의 위치와 셀 장착 여부에 따라 조정실에 전력을 공급합니다.
- [CircuitRelay.cs](Assets/Scripts/CircuitRelay.cs)는 균형 조정실의 서쪽 추 조합을 기준으로 두 회선이 맞는지 확인합니다. [MaintenanceTesting.cs](Assets/Scripts/MaintenanceTesting.cs)는 기준 측정과 동쪽 전원 상태에 따라 중계실 입구를 엽니다.
- [BypassDeck.cs](Assets/Scripts/BypassDeck.cs)는 격리 반출실 발판의 높이와 상층 잠금, 하층 고정을 관리합니다. [BypassDeckBuilder.cs](Assets/Editor/BypassDeckBuilder.cs)에서 경사로와 발판 위치를 조정할 수 있습니다.
- 저장, 재개, 리셋은 [WorkshopStage.cs](Assets/Scripts/WorkshopStage.cs)에서 관리합니다. [WorkshopPlayer.cs](Assets/Scripts/WorkshopPlayer.cs)는 이동과 조준을, [WorkshopCell.cs](Assets/Scripts/WorkshopCell.cs)는 하나의 셀을 손과 장치 사이에서 옮기는 일을 맡습니다.
- 구역별 장치 동작은 [ServiceWing.cs](Assets/Scripts/ServiceWing.cs), [FreightMaintenance.cs](Assets/Scripts/FreightMaintenance.cs), [MaintenanceTesting.cs](Assets/Scripts/MaintenanceTesting.cs), [LoadTesting.cs](Assets/Scripts/LoadTesting.cs), [LogisticsRail.cs](Assets/Scripts/LogisticsRail.cs)에서 볼 수 있습니다.

[SortingYard.cs](Assets/Scripts/SortingYard.cs)는 셀과 다리의 상태를 관리합니다. [SortingCrane.cs](Assets/Scripts/SortingCrane.cs)는 적재대마다 화물 순서를 기록하고 마지막 화물이 도착하면 분류장에 알립니다.

[CrossTransfer.cs](Assets/Scripts/CrossTransfer.cs)에서는 셀이 이동하는 동안 다리를 걷고, 정차한 위치에 따라 통로를 다시 연결합니다. 양쪽 검수 기록은 셀을 옮겨도 남습니다.

[ShippingControl.cs](Assets/Scripts/ShippingControl.cs)는 회로별 전력과 교량의 기계식 고정을 따로 관리합니다. 셔틀이 중앙에 정차하면 적재대가 두 검수 구역 사이의 발판이 됩니다.

[LinkedBridges.cs](Assets/Scripts/LinkedBridges.cs)는 교량 세 줄의 동서 위치를 비트 세 개로 기록합니다. 스위치를 누르면 XOR 연산으로 해당하는 두 비트만 뒤집습니다. 고정 전에 셀을 빼면 다리가 접히지만, 셀을 다시 꽂으면 같은 배치로 펼쳐집니다.

씬은 Unity 기본 도형과 프로젝트에서 만든 머티리얼로 구성했습니다. 저장소를 받은 상태에서 바로 열 수 있습니다.
