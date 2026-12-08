# AI_WORK_GUIDE.md — Lilly Developer Tools Position

> 작업을 시작하기 전에 이 문서와 [RimWorldModBase README.MD](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)를 모두 읽는다. 공통 빌드·경로·버전·CHANGELOG 규칙의 원본은 베이스 README다. 공통 규칙을 이 파일에 복사하지 않는다.

## 1. 프로젝트 개요

- 모드 이름: Lilly Developer Tools Position
- PackageId: `Lilly.DeveloperToolsPosition`
- 지원 버전: RimWorld 1.7
- 주요 기능: 바닐라 개발자 모드 상단 도구 모음의 화면 기준 X/Y 오프셋 설정
- 의존성: Harmony (`brrainz.harmony`)
- 기본값: X=0%, Y=0%

## 2. 실제 파일 구조

| 경로 | 역할 |
|---|---|
| `Source/DeveloperToolsPositionMod.cs` | Mod 진입점, Harmony 초기화, 모드 옵션 UI |
| `Source/DeveloperToolsPositionSettings.cs` | X/Y 설정값, 저장/불러오기, 범위 제한 및 초기화 |
| `Source/DebugWindowsOpenerPositionPatch.cs` | `DebugWindowsOpener.DevToolStarterOnGUI()` 실행 중 GUI 행렬에 임시 좌표 변환 적용 |
| `Source/DeveloperToolsPosition.csproj` | net10.0 프로젝트 및 RimWorld/Harmony 참조 |
| `Build.bat` | 모드 루트 기준 상대경로 확인 후 Release 빌드 |
| `About/About.xml` | 모드 메타데이터와 Harmony 의존성 |
| `Languages/` | 한국어/영어 설정 UI 번역 |

## 3. 동작 원리

RimWorld 1.7 소스의 `Verse.DebugWindowsOpener.DevToolStarterOnGUI()`는 개발자 도구 버튼 행을 `UI.screenWidth` 중앙, Y=3 좌표에 그린다. Harmony Prefix에서 기존 `GUI.matrix`를 `__state`에 보관하고, 이 메서드가 실행되는 동안에만 이동 행렬을 곱한다. Harmony Finalizer에서 원래 행렬을 복원하므로 메서드가 예외를 던져도 이후 UI로 좌표 변환이 누출되지 않도록 한다.

- X 이동량: `UI.screenWidth * 0.5 * HorizontalOffsetPercent / 100`
- Y 이동량: `UI.screenHeight * VerticalOffsetPercent / 100`
- X 범위: -50~+50
- Y 범위: 0~100
- 0/0은 바닐라 기본 위치다.

이 패치는 개발자 도구 버튼 행을 그리는 메서드 전체의 GUI 변환을 적용한다. 다른 GUI 영역을 직접 수정하거나 바닐라 버튼을 다시 그리지 않는다.

## 4. 수정 시 주의사항

- X/Y 범위 및 기본값은 사용자가 확정한 설계다. 임의로 바꾸지 않는다.
- 이동 기준은 해상도 픽셀값을 하드코딩하지 않고 `UI.screenWidth`/`UI.screenHeight`를 사용한다.
- Prefix에서 저장한 GUI 행렬은 Finalizer에서 반드시 복원한다. Postfix 단독 복원으로 바꾸지 않는다.
- 패치 타깃은 RimWorld 1.7 `Verse.DebugWindowsOpener.DevToolStarterOnGUI()`다. 다른 GUI 메서드로 넓히기 전에 실제 호출 흐름과 부작용을 조사한다.
- GUI 행렬 변환이 마우스 히트 테스트/드래그와 호환되는지는 게임 내에서 확인해야 한다. 현재 컨테이너에는 RimWorld 실행 환경이 없어 런타임 동작은 미검증이다.
- 옵션 변경 후 설정 저장은 RimWorld의 `ModSettings` 저장 흐름을 사용한다.

## 5. 테스트 항목

1. 개발자 모드가 꺼져 있을 때 바닐라와 동일하게 작동하는지 확인한다.
2. X=-50, 0, +50에서 버튼 행의 좌/중앙/우측 이동을 확인한다.
3. Y=0, 50, 100에서 최상단/중간/하단 이동을 확인한다.
4. 버튼 클릭, 툴팁, God Mode 토글, 디버그 창 열기 등 마우스 상호작용이 이동된 위치에서 정상인지 확인한다.
5. 메뉴 닫기, 창 열기, 다른 UI 표시 후 GUI 전체가 추가 이동되지 않는지 확인한다.
6. 게임 재시작 후 설정값이 유지되는지 확인한다.
7. 해상도 및 UI 배율 변경 후 오프셋이 화면 크기 기준으로 다시 계산되는지 확인한다.

## 6. 작업 상태

- 초기 구현을 작성한 상태다.
- 컴파일 및 게임 내 테스트는 실행 환경이 없어 미검증이다.
- 기능을 추가/제거하거나 코드·설정·문서를 수정할 때는 베이스 README의 About 버전 및 CHANGELOG 규칙을 적용한다.
