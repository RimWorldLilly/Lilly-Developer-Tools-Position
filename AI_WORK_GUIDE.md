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
| `Source/DebugWindowsOpenerPositionPatch.cs` | `WindowStack.ImmediateWindow()` 호출에서 개발자 도구 전용 Rect 이동 |
| `Source/DeveloperToolsPosition.csproj` | net10.0 프로젝트 및 RimWorld/Harmony 참조 |
| `Build.bat` | 모드 루트 기준 상대경로 확인 후 Release 빌드 |
| `About/About.xml` | 모드 메타데이터와 Harmony 의존성 |
| `Languages/` | 한국어/영어 설정 UI 번역 |

## 3. 동작 원리

RimWorld 1.7의 `Verse.DebugWindowsOpener.DevToolStarterOnGUI()`는 개발자 도구 버튼 행을 다음 ID의 ImmediateWindow로 요청한다.

- 전용 Window ID: `1593759361`
- 기본 위치: 화면 가로 중앙, Y=3
- 호출 API: `Verse.WindowStack.ImmediateWindow(int ID, Rect rect, WindowLayer layer, Action doWindowFunc, ...)`

중요한 점은 `DevToolStarterOnGUI()` 안에서 `ImmediateWindow()`를 호출해도 버튼 행 자체가 그 자리에서 그려지는 것은 아니라는 것이다. `ImmediateWindow()`는 창 표시 요청과 Rect를 WindowStack에 등록하며, 실제 렌더링과 입력 처리는 이후 WindowStack 단계에서 이루어진다. 따라서 `DevToolStarterOnGUI()` 실행 동안 `GUI.matrix`를 바꿨다가 복원하는 방식은 실제 창이 그려질 때 이미 복원되어 있어 이동 효과를 적용하지 못한다.

현재 구현은 `WindowStack.ImmediateWindow()`의 Harmony Prefix에서 전달받은 `ref Rect rect`를 수정한다. 개발자 도구 전용 ID와 일치할 때에만 위치를 바꾸므로 다른 ImmediateWindow에는 영향을 주지 않는다. WindowStack이 같은 Rect를 창 위치와 입력/히트 테스트에 사용하므로 표시와 클릭 영역이 함께 이동한다.

- X 이동량: `UI.screenWidth * HorizontalOffsetPercent / 100`
- Y 이동량: `UI.screenHeight * VerticalOffsetPercent / 100`
- X 범위: -50~+50 (화면 너비의 절반까지 양방향)
- Y 범위: 0~100 (최상단에서 화면 높이 한 번까지 아래 방향)
- 0/0은 바닐라 기본 위치다.

설정값은 모드 설정 객체에서 직접 읽는다. 슬라이더가 값을 변경하면 다음 GUI repaint에서 새로운 Rect 오프셋이 사용되므로 별도 적용 버튼이나 게임 재시작이 필요하지 않다.

## 4. 수정 시 주의사항

- X/Y 범위 및 기본값은 사용자가 확정한 설계다. 임의로 바꾸지 않는다.
- X축 수식에 추가적인 0.5를 곱하지 않는다. 슬라이더 +50은 화면 너비의 정확히 절반 이동을 뜻한다.
- Y축 이동은 음수 범위가 없으며, 기본 0에서 아래 방향으로만 이동한다.
- 이동 기준은 해상도 픽셀값을 하드코딩하지 않고 `UI.screenWidth`/`UI.screenHeight`를 사용한다.
- 패치 대상은 `WindowStack.ImmediateWindow()`이고, `ID == 1593759361`인 요청만 수정한다.
- `ref Rect rect` 수정은 실제 표시 위치와 입력 영역이 일치하도록 유지하는 핵심이다. GUI 행렬 변경 방식으로 되돌리지 않는다.
- 패치 대상의 API 및 매개변수는 RimWorld 1.7 게임 소스에서 다시 확인한다.
- 현재 코드 변경은 정적 소스 분석을 기준으로 했으며, 빌드 및 게임 내 런타임 상호작용 테스트는 별도로 수행해야 한다.

## 5. 테스트 항목

1. 개발자 모드가 꺼져 있을 때 바닐라와 동일하게 작동하는지 확인한다.
2. X=-50, 0, +50에서 버튼 행이 각각 화면 너비의 절반만큼 왼쪽, 기본, 화면 너비의 절반만큼 오른쪽으로 이동하는지 확인한다.
3. Y=0, 50, 100에서 최상단, 화면 높이 절반 아래, 화면 높이만큼 아래로 이동하는지 확인한다.
4. 이동된 버튼 위치에서 클릭, 툴팁, God Mode 토글, 디버그 창 열기 등이 정상인지 확인한다.
5. 설정 슬라이더를 움직일 때 다음 GUI 갱신부터 즉시 반영되고, 별도 적용이나 게임 재시작이 필요 없는지 확인한다.
6. 메뉴 닫기, 창 열기, 다른 UI 표시 후 다른 창들의 위치와 입력 영역이 영향을 받지 않는지 확인한다.
7. 게임 재시작 후 설정값이 유지되는지 확인한다.
8. 해상도 및 UI 배율 변경 후 오프셋이 현재 화면 크기를 기준으로 다시 계산되는지 확인한다.

## 6. 작업 상태

- 초기 GUI 행렬 패치는 실제 ImmediateWindow의 렌더링 단계보다 먼저 복원되므로 효과가 없었던 것으로 확인했다.
- 현재 패치는 전용 ImmediateWindow 요청의 Rect를 직접 이동하도록 수정했다.
- X축 계산을 화면 너비의 절반까지 양방향으로 이동하도록 수정했다.
- 실제 컴파일 및 게임 내 테스트 결과는 별도 확인이 필요하다.
