# Architecture: DeveloperGui

## 개요 (Overview)

*Editor·Development Build에서만 뜨는 IMGUI 디버그 창의 소유, 패널 등록, 열기 조건을 정한다.*

`DeveloperGuiHost`는 씬에 두지 않는다. `[AfterSceneLoad]`에서 DontDestroyOnLoad로 만들고, F1으로 토글한다. 탭 내용은 `IDeveloperGuiPanel`이고, 베이스 패널은 Host `Awake`가 `DeveloperGuiCatalog`에 등록한다. 타이틀 fork는 같은 카탈로그에 `[BeforeSceneLoad]`로 자기 패널만 추가한다. 그리기 프리미티브(`GUIData` · `GUIEx`)는 `com.monet5379.framework-core` Utility가 정본이다. 창이 읽는 설정·부트·씬 전환 계약은 각 Architecture가 정본이다.

## 책임과 경계 (Responsibilities & Boundaries)

*디버그 창 골격과, 창이 건드리기만 하는 베이스 기능을 나눈다.*

### 포함 범위 (In Scope)

- `Assets/Project/Scripts/Develop/DeveloperGui/` — Host · Catalog · `IDeveloperGuiPanel` · 베이스 패널
- 생성 조건, F1 토글, 탭·스크롤 창, 등록 순서·중복 타입 무시
- 베이스 패널이 이미 있는 API를 읽어 그리는 범위 (언어·오디오·비디오·씬·부트)

### 제외 범위 (Out of Scope)

- `GUIData` · `GUIEx` 구현 → framework-core [Architecture_Utility](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Utility.md)
- 언어·오디오·비디오 값의 저장 → [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) (`GameSetting` · `GamePrefs`)
- 씬 전환·부트 플래그 → [Architecture_GameApp.md](Architecture_GameApp.md)
- 문자열 시트·폰트. 베이스 라벨은 `DeveloperGuiLabels` 한글 리터럴(언어 선택 버튼만 자국어 표기)
- 릴리스 플레이어용 UI, 씬·프리팹 배치

## 주요 타입과 관계 (Key Types & Relationships)

*`Monet5379.Framework` 안의 Develop GUI와, 그리는 데 쓰는 패키지 타입만 적는다.*

```text
DeveloperGuiHost (DDOL, 코드 생성)
        │ Awake: 베이스 패널 Register
        │ F1 → Toggle → OnGUI
        ▼
DeveloperGuiCatalog
        │ Order 정렬 · 타입당 1개 · Titles 캐시
        ▼
IDeveloperGuiPanel.Draw(GUIData)
        │
        ├── DeveloperGuiLanguagePanel   Order 0  → GameSetting.Language
        ├── DeveloperGuiAudioPanel      Order 1  → GameSetting.Audio
        ├── DeveloperGuiVideoPanel      Order 2  → GameSetting.Video
        ├── DeveloperGuiScenePanel      Order 3  → SceneManager · GameApp.GoTo
        └── DeveloperGuiBootPanel       Order 4  → GameApp 부트 플래그 · GamePrefs.Flush

GUIData  ← Monet5379.Core.Utility (패키지)
```

| 식별자 | 역할 |
|--------|------|
| `DeveloperGuiHost` | 싱글톤 호스트. 창 크기·탭 인덱스·열림 상태. 베이스 패널 등록 |
| `DeveloperGuiCatalog` | `Register` · `Panels` · `Titles`. 도메인 리로드 때 목록을 비운다 |
| `IDeveloperGuiPanel` | `Title` · `Order` · `Draw(GUIData)` |
| `GUIData` | 스타일·버튼·라벨·스크롤. Host가 `RefreshStyle` · `RefreshSize` |

베이스 패널은 값을 새로 저장하지 않는다. 언어는 `GameLanguage.SetLanguage` · `SwitchLanguage`, 오디오·비디오는 `GameSetting` 모델 setter와 토글, 씬은 `GameApp.GoTo`(`Title` · `Main`), 부트는 `GameApp` 플래그 표시와 `GamePrefs.Flush`만 한다. **Video 패널:** 데스크톱(`UNITY_STANDALONE || (UNITY_EDITOR && !UNITY_ANDROID && !UNITY_IOS)`)은 해상도·FullScreen·Borderless·해상도 목록 버튼과 VSync 토글. 모바일(`UNITY_ANDROID || UNITY_IOS`)은 `TargetFrameRate` 라벨과 `FrameRateOptions` FPS 버튼(현재 값에 ` *`). VSync 토글은 모바일이 아닐 때만 (`GameVideo` partial 조건과 동일).

## 흐름 (Flow)

*Play 이후 호스트가 생기고, 창이 열려 있을 때만 패널을 그린다.*

### 런타임 흐름 (Runtime Flow)

1. `SubsystemRegistration` — `DeveloperGuiCatalog`가 패널 목록과 `Titles`를 비운다.
2. `BeforeSceneLoad` — 타이틀 fork가 자기 `IDeveloperGuiPanel`을 `Register`한다. 베이스는 이 시점에 등록하지 않는다.
3. `AfterSceneLoad` — `GameDefine.IS_EDITOR_OR_DEVELOPMENT_BUILD`가 false면 Host를 만들지 않고 끝난다. true이고 인스턴스가 없으면 `DeveloperGuiHost` GameObject를 만들어 `DontDestroyOnLoad`한다.
4. `Awake` — 중복 인스턴스는 파괴한다. `GUIData.RefreshStyle` 후 베이스 패널 다섯 개를 `Register`하고, 화면의 50% × 75% 크기로 가운데에 둔다.
5. `Update` (`UNITY_EDITOR` 또는 `DEVELOPMENT_BUILD`) — `Keyboard.current`의 F1이 이 프레임에 눌리면 토글한다. 열 때는 창 크기를 다시 잡는다.
6. `OnGUI` — 닫혀 있으면 return. `DeveloperGuiCatalog`가 비어 있으면 안내 라벨만 그린다. 아니면 `SelectionGrid`(한 줄 4열)로 탭을 고르고, 스크롤 뷰 안에서 `panels[tab].Draw`를 호출한다. 창은 드래그할 수 있다.

## 불변조건과 주의점 (Invariants & Gotchas)

*릴리스에 창이 생기거나, 등록 순서가 바뀌면 깨지는 계약이다.*

- **릴리스 플레이어:** `IS_EDITOR_OR_DEVELOPMENT_BUILD`가 false면 Bootstrap이 return한다. Host를 씬 YAML에 넣지 않는다.
- **등록 시점:** 타이틀 패널은 `[BeforeSceneLoad]`. 베이스 패널은 Host `Awake`(`AfterSceneLoad` 이후). 같은 구체 타입의 두 번째 `Register`는 무시하므로, 타이틀이 베이스와 같은 타입을 먼저 등록하면 베이스 인스턴스는 들어가지 않는다.
- **정렬:** `Order`가 작은 패널이 왼쪽 탭이다. 같으면 먼저 등록한 쪽이 앞이다.
- **도메인 리로드:** Catalog는 `SubsystemRegistration`에서 비워진다. Host는 다음 `AfterSceneLoad`에서 다시 만들고 `Awake`에서 베이스 패널을 다시 넣는다.
- **입력:** F1은 Input System `Keyboard.current`만 본다. 키보드가 없으면 토글되지 않는다. `Update` · `OnGUI`는 `UNITY_EDITOR || DEVELOPMENT_BUILD` 안에서만 컴파일된다.
- **문자열:** 탭 제목·버튼은 `DeveloperGuiLabels`의 한글 리터럴이다. 언어 패널의 언어 버튼만 `LanguageNativeName`으로 자국어 표기한다. `UILocalizedText`나 JSON 시트를 쓰지 않는다.
- **참조 방향:** 패널이 `GameApp` · `GameSetting` · `GamePrefs`를 호출한다. 그 타입들이 DeveloperGui를 참조하지 않는다.

## 변경 가이드 (Change Guidelines)

*패널을 넣거나 호스트 조건을 바꿀 때 볼 경로이다.*

| 변경 | 확인 |
|------|------|
| 베이스 패널 추가 | `IDeveloperGuiPanel` 구현 · Host `Awake`의 `Register` · `Order`가 기존 0–4와 겹치는지 |
| 타이틀 패널 추가 | fork에서 `[BeforeSceneLoad]` `DeveloperGuiCatalog.Register`만. 씬 배치·Host 수정 없음 |
| 열기 조건·토글 키 | `DeveloperGuiHost.Bootstrap` · `Update`. 릴리스에서 Host를 만들지 않는지 |
| 그리기 위젯 | 패키지 `GUIData` / `GUIEx`. 베이스에 IMGUI 스타일을 복제하지 않음 |
| 패널이 읽는 값 | 해당 기능 Architecture. 저장 키·부트 순서를 이 문서에 복사하지 않음 |

## 관련 문서 (See also)

- [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) — asmdef · `GameSetting` · `GamePrefs` · `GameDefine`
- [Architecture_GameApp.md](Architecture_GameApp.md) — 부트 플래그 · `GameApp.GoTo`
- [Architecture_Localization.md](Architecture_Localization.md) — `GameLanguage`가 바꾸는 문자열·폰트
- [framework-core Architecture_Utility](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Utility.md) — `GUIData` · `GUIEx`
- [CorePromotion.md](https://github.com/monet5379/unity-framework-core/blob/main/docs/CorePromotion.md) — `Develop/`를 코어로 올리지 않는 현재 판정
