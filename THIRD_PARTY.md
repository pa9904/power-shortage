# 외부 자료 기록

2026-11-24 기준 후보입니다. 데모는 Unity 기본 도형과 직접 작성한 C#을 사용합니다.

## Unity Asset Store

- 정비 복도 후보 [Sci-Fi Styled Modular Pack](https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913)
- 물류 탱크 및 작업등 후보 [Industrial Props Kit](https://assetstore.unity.com/packages/3d/props/industrial/industrial-props-kit-84745)
- 소켓·제어반 후보 [Low Poly Sci-Fi Computers Demo](https://assetstore.unity.com/packages/3d/environments/sci-fi/free-low-poly-sci-fi-computers-demo-4-retro-sample-props-322860)
- 장착·잠금음 후보 [Latches](https://assetstore.unity.com/packages/audio/sound-fx/foley/latches-mechanical-locking-unlocking-sfx-pack1-288178)
- 배경음 후보 [Sci-Industrial Ambience](https://assetstore.unity.com/packages/audio/ambient/sci-fi/sci-industrial-ambience-19010)

모두 상품 페이지에 [표준 Unity Asset Store EULA](https://unity.com/legal/as-terms)가 표시됩니다. 검증 단계에서 사용할 계정으로 상품을 My Assets에 추가하고, Unity Package Manager의 My Assets에서 다운로드 후 필요한 파일을 가져옵니다. 가져오기 전에 상품 페이지와 패키지 내 별도 약관, 버전, 렌더 파이프라인을 확인합니다. 테스트 프로젝트 또는 로컬 전용 작업본에 가져와 검사한 뒤 실제 임포트 경로를 저장소의 무시 목록에 등록합니다.

공개 소스에는 기본 도형 씬과 자체 스크립트를 올립니다. 상용 또는 무료 게임 빌드에 넣을 때는 EULA의 제품 내장 조건과 개별 약관을 확인합니다. 공개 소스 및 릴리스 첨부 파일에서 원본 모델, 텍스처, 오디오, 재배포 가능한 형태의 패키지를 제외합니다.

## GitHub 설계 참고

- [demagnetized](https://github.com/omercimsit/demagnetized)의 [GameEvents.cs](https://github.com/omercimsit/demagnetized/blob/main/Assets/Scripts/Core/GameEvents.cs)와 [MIT LICENSE](https://github.com/omercimsit/demagnetized/blob/main/LICENSE). 구역 완료 이벤트의 발행과 구독을 분리하는 예시입니다.
- [UnitySaveSystem](https://github.com/JoshuaLetessier/UnitySaveSystem)의 [JsonSaveSystem.cs](https://github.com/JoshuaLetessier/UnitySaveSystem/blob/main/Packages/com.faolline.savesystem.json/Runtime/JsonSaveSystem.cs)와 [MIT LICENSE](https://raw.githubusercontent.com/JoshuaLetessier/UnitySaveSystem/main/LICENSE). 게임 데이터와 저장 형식 버전을 구분하는 예시입니다.
- [PuzzleGameUnity](https://github.com/dgkanatsios/PuzzleGameUnity)의 [Game.cs](https://github.com/dgkanatsios/PuzzleGameUnity/blob/master/Assets/Scripts/Game.cs)와 [MIT LICENSE](https://github.com/dgkanatsios/PuzzleGameUnity/blob/master/LICENSE). 보드 상태와 오브젝트 위치를 한 상태 전이에서 갱신하는 예시입니다.

후보는 설계 참고용입니다. 향후 코드를 복사할 경우 이 문서에 원본 커밋, 파일과 변경 범위를 적고 해당 저작권 및 MIT 라이선스 문구를 배포물에 보존합니다.
