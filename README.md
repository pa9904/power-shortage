# 전력 부족

정전된 지하 시설을 전력 셀 하나로 빠져나가는 1인칭 퍼즐 게임입니다. 첫 방에서는 셀을 꽂아 셔터를 엽니다. 셀을 빼면 셔터가 다시 닫히지만, 다음 방에도 그 셀이 필요합니다. 셀을 챙겨 나갈 길까지 찾아야 합니다.

정비동 전체와 2스테이지 물류 구역의 첫 퍼즐을 플레이할 수 있습니다.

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

## 1스테이지 · 정비동

- **정비실**에서 셔터를 열고, 전원을 끊은 뒤에도 셀을 들고 지나갈 길을 찾습니다.
- **화물 검사실**에서는 셀을 분기 레일로 보내고, 사람은 옆 다리로 건너갑니다.
- **배선 정비실**에서는 점검실과 교량이 한 소켓을 공유합니다. 셀을 빼기 전에 교량을 어떻게 고정할지 생각해야 합니다.
- **화물 정비장**의 화물대는 셀을 나르는 운반대이자 사람이 건너는 발판입니다. 화물대가 떠나기 전에 따라갈 길을 확보해야 합니다.
- **회로 시험실**에서는 서쪽에서 기준값을 기록하고, 그 값을 바탕으로 동쪽 부하를 시험합니다.
- **격리 반출실**의 에어록은 셀을 빼면 입구 쪽으로 돌아갑니다. 출구 쪽에서 돌아올 길을 미리 열어야 합니다.
- **최종 부하 검수실**에서는 5 kW를 세 회로에 나눠 씁니다. 앞에서 열어 둔 서쪽 통로를 마지막 회로 검증에 다시 사용합니다.

정비동의 목표는 처음 플레이할 때 10~15분입니다. 격리 반출실에서 끝나던 이전 빌드의 개발자 기록은 5~6분이었고, 최종 부하 검수실이 들어간 빌드의 전체 시간은 아직 재지 않았습니다. [퍼즐 설계와 플레이테스트 기록](Docs/MAINTENANCE_EXPANSION.md)

## 2스테이지 · 물류 구역

정비동 결과 화면에서 **2스테이지 물류 구역 시작**을 누르면 물류 구역에 들어갑니다. 정비동 기록은 저장되고 물류 구역 시간은 0부터 시작합니다.

첫 방의 셔틀은 적재대, 검사 지점, 인도대에 섭니다. 셀을 먼저 보내도 되지만, 검사를 거치지 않은 셀은 인도대에서 풀어주지 않습니다. 플레이어는 옆 통로에서 셔틀을 다시 불러 검사할 수 있습니다.

## 씬과 코드

- 방과 장치의 배치는 [WorkshopSceneBuilder.cs](Assets/Editor/WorkshopSceneBuilder.cs)에서 시작합니다. 나머지 구역 배치도 같은 폴더의 씬 빌더에 있습니다.
- 저장, 재개, 리셋은 [WorkshopStage.cs](Assets/Scripts/WorkshopStage.cs)에서 관리합니다. [WorkshopPlayer.cs](Assets/Scripts/WorkshopPlayer.cs)는 이동과 조준을, [WorkshopCell.cs](Assets/Scripts/WorkshopCell.cs)는 하나의 셀을 손과 장치 사이에서 옮기는 일을 맡습니다.
- 구역별 장치 동작은 [ServiceWing.cs](Assets/Scripts/ServiceWing.cs), [FreightMaintenance.cs](Assets/Scripts/FreightMaintenance.cs), [MaintenanceTesting.cs](Assets/Scripts/MaintenanceTesting.cs), [LoadTesting.cs](Assets/Scripts/LoadTesting.cs), [LogisticsRail.cs](Assets/Scripts/LogisticsRail.cs)에서 볼 수 있습니다.

씬은 Unity 기본 도형과 프로젝트에서 만든 머티리얼로 구성했습니다. 저장소를 받은 상태에서 바로 열 수 있습니다.
