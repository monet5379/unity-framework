# Architecture: FrameworkBase

## 개요 (Overview)

*게임 베이스 repo의 asmdef·폴더·pin·네임스페이스와, 부트·로컬라이즈 밖으로 남는 공통 코드를 정리한다.*

unity-framework는 출시 타이틀이 아니라 **스튜디오 공통 베이스**이다. Unity 루트는 `project/unity-framework/`이고, 게임 런타임 코드는 `Assets/Project/Scripts/` 아래 **`Monet5379.Framework`** asmdef 한 덩어리로 시작한다. 공유 Core는 Git UPM으로 `Packages/manifest.json`에 pin한다. **Inspector attribute·장르 중립 Utility·Event·Localization UI**는 `com.monet5379.framework-core` 패키지가 정본이다(문서는 [unity-framework-core `docs/architecture/`](https://github.com/monet5379/unity-framework-core/tree/main/docs/architecture)). 부트·씬 전환은 [Architecture_GameApp.md](Architecture_GameApp.md), 문자열·폰트·`GameLocalizationSource`는 [Architecture_Localization.md](Architecture_Localization.md), 베이스 Inspector 잔여는 [Architecture_Inspector.md](Architecture_Inspector.md). 타이틀 fork 후 도메인·GDD는 `docs/project/`와 타이틀 repo Architecture에 둔다.

## 책임과 경계 (Responsibilities & Boundaries)

*베이스 골격과 여기에 남는 공통 코드의 소유 범위를 구분한다.*

### 포함 범위 (In Scope)

- `Monet5379.Framework` asmdef와 공통 스크립트 폴더 배치 (ConditionalLog 태그 · 패키지 Utility 소비 · Framework 전용 extension · 오디오 · 기기 로컬 설정)
- `Assets/Project/Scenes/`의 공통 씬 에셋 위치 (`GameSplash`, `GameLoading`, `GameTitle`, `GameMain`). 전환 계약은 GameApp
- Addressables용 **폴더 경로** (`Addressables/Scriptable/Config/`, `Addressables/JSON/`)
- manifest pin과 `ThirdPartyAdapters/` 등 Game 쪽 연동 자리

### 제외 범위 (Out of Scope)

- `com.monet5379.*` 패키지 **구현** (각 패키지 repo; 여기서는 pin·호출만)
- 타이틀 GDD·도메인 로직·출시 Player 설정
- 부트·씬 전환·로딩 프리로드·부트 실패 → [Architecture_GameApp.md](Architecture_GameApp.md)
- JSON 문자열 시트·폰트 라벨·`UILocalizedText` → [Architecture_Localization.md](Architecture_Localization.md)
- place·지역 라벨 해석 · 로딩 팁·슬라이더 UI · typed spawn (타이틀 fork)
- `Assets/Welcome/` 2D 템플릿 잔재 (삭제는 에디터 체크리스트 — [`docs/studio/README.md`](../README.md))

## 주요 타입과 관계 (Key Types & Relationships)

*골격 경로와, 이 문서가 소유하는 타입만 적는다.*

```text
Packages/manifest.json          ← Core·Unity 패키지 pin (버전 정본)
        │
        ├── com.monet5379.framework-core (UPM)
        │       Monet5379.Core.Inspector
        │       Monet5379.Core.Utility        → Core.Inspector · ConditionalLog.Runtime
        │       Monet5379.Core.Event            → ConditionalLog.Runtime
        │       Monet5379.Core.Localization       → Core.Inspector · Core.Utility · TMP · TmpFontPipeline
        │       Monet5379.Core.Inspector.Editor (Editor only → Core.Inspector)
        │       Monet5379.Core.Localization.Editor (Editor → Core.Localization)
        │
        ▼
Monet5379.Framework (asmdef)    ← rootNamespace: Monet5379
        │ references: Monet5379.Core.Utility · Monet5379.Core.Inspector · Monet5379.Core.Event
        │             · Monet5379.Core.Localization
        │             · AddressableLayout.Runtime · FixedData.Runtime · ConditionalLog.Runtime
        │             · Unity.TextMeshPro · TmpFontPipeline.Runtime · LeanPool · DOTween.dll (precompiled)
        ├── Application/          ← GameApp
        ├── Scene/                ← GameApp
        ├── UI/
        │       Canvas/              UICanvasGroupFader   ← 페이드 배선은 GameApp
        ├── Audio/
        │       AudioManager · AudioObject · AudioCrossFader
        │       Enums/              AudioTypes · AudioMixerParameters
        ├── Data/
        │       ScriptableDataManager   ← SoundAsset. 로컬 텍스트 SO 등록은 Localization
        │       Json/                   ← Localization
        │       Sound/              SoundAsset · SoundNames · SoundAssetEx (IsValid)
        ├── Setting/
        │       GameSetting · GameDefine
        │       Model/              GameAudio · GameLanguage · GameVideo (+ Desktop · Mobile partial) · GameLocalizationSource
        ├── Prefs/
        │       GamePrefs · GamePrefTypes
        ├── Global/
        │       GlobalEventSystem · GlobalEventType
        ├── Resource/             ← 부트 라벨 소비는 GameApp, 폰트 라벨은 Localization
        ├── Utility/
        │       Extension/          UITextEx only (DOTween·TMP; 나머지 Utility → framework-core)
        └── Develop/
                ├── GameLogTags   ← [LogTagCatalog] static tags
                └── DeveloperGui/ ← [Architecture_DeveloperGui.md](Architecture_DeveloperGui.md)

Assets/Project/
├── Scripts/          ← Monet5379.Framework
├── Scenes/           ← GameSplash · GameLoading · GameTitle · GameMain
├── Editor/Scripts/   ← Monet5379.Framework.Editor (타이틀 전용 Inspector만 추가)
├── Tests/            ← 폴더만
├── Content/          ← 폴더만
└── Scripts/ThirdPartyAdapters/  ← 폴더만 (.meta)

Assets/Addressables/
├── Scriptable/Config/   ← ② Config SO 층 (폴더만)
└── JSON/                ← ③ JSON 층 (폴더만)
```

| 식별자 | 역할 |
|--------|------|
| `Monet5379.Framework` | Game(Runtime) 층 asmdef. Kit game 프로필의 Game 역할을 이 repo 이름으로 둔다 |
| `GameLogTags` | `com.monet5379.conditional-log`용 태그 카탈로그. 대표 태그: Addressables·Resource·Font(Assets), Json·Scriptable(Data), Scene(Flow) |
| `GamePrefs` | 언어·오디오·비디오 기기 로컬 설정. 비디오 Prefs: **데스크톱**(STANDALONE 또는 Editor에서 Android·iOS 빌드 타깃이 아닐 때)은 해상도·전체화면·보더리스·VSync, **모바일**(Android·iOS)은 목표 FPS(`OPTION_TARGET_FRAME_RATE`)만. **그 외**(WebGL 등)는 VSync만. **`GamePrefTypes` enum만** Set/Get·Delete. PlayerPrefs 키 = 접두어 + `type.ToString()`. 디스크 기록은 `Flush` → `PlayerPrefs.Save`. 포커스 상실·`GameApp` 일시정지·종료에 호출. 세이브 레이아웃과 분리 |
| `GameSetting` | `GameApp.Awake`에서 `Initialize()` 한 번. `GameAudio` · `GameLanguage` · `GameVideo`만 `Load()`. `GameVideo`는 공통 VSync·`ApplyFrameRate` 후 partial로 분기: 데스크톱은 창·해상도·디스플레이, 모바일은 목표 FPS(`Application.targetFrameRate`, VSync 무시), 그 외는 공통 프레임레이트만. **`LanguageNames`** enum은 패키지 `Monet5379.Core.Localization`. 부트·JSON과 무관. 타이틀 플레이 옵션·치트 키는 베이스에 없음 |
| `GameLocalizationSource` | `ILocalizationSource` 구현. `[BeforeSceneLoad]` `LocalizationContext.Register`. `GameJsonData` · `ScriptableDataManager` · `FontLanguageLabelLoader` 위임 |
| `ScriptableDataManager` | 런타임 `SoundAsset` 등록·조회(`SoundNames`). `FontRoleCatalog` · `LocalizedTextStyleTable` 등록은 Localization |
| `AudioManager` | BGM·앰비언스·SFX 재생. `ScriptableDataManager`·`GameSetting.Audio`와 연동 |
| `GlobalEventSystem` | Framework facade → 패키지 `GlobalEventBus<GlobalEventType>` ([framework-core Architecture_Event](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Event.md)) |
| `CollectionEx` | 패키지 `Monet5379.Core.Utility` — `T[]`·`List<>`(인덱스 포함)용 `IsValid`. `AudioManager`·`Deck` 등 |
| `SoundAssetEx` | `Data/Sound/SoundAssetEx.cs` — `SoundAsset`용 `IsValid` (`SoundNames.None` 제외). 패키지 Utility에는 두지 않음 |
| `DataConverter` · `BitConvert` | 패키지 Utility `Convert/`. enum·문자열·비트 변환. **`Scripts/Data/`(SO·매니저)와 경로·역할 구분** |
| `Deck<T>` · `ArrayBuilder<T>` | 패키지 Utility 컬렉션. 베이스에서는 오디오 SFX 풀(`AudioManager`) 등 장르 중립 용도 |
| `XBehaviour` | 패키지 Utility. `MonoBehaviour` 베이스 · 전역 이벤트 · `[FoldoutGroup]`/`[Button]` attribute |
| `InfiniteLoopDetector` | 패키지 Utility. 에디터 `#if UNITY_EDITOR` 루프 감지 |
| `UITextEx` | `Utility/Extension/UITextEx.cs` — DOTween·TMP 결합. 프리팹·로컬라이즈는 `UILocalizedText` 우선 (Localization) |
| `DeveloperGui*` | Editor·Development Build IMGUI 창. 계약은 [Architecture_DeveloperGui.md](Architecture_DeveloperGui.md) |

공유 Core 패키지 id( pin은 manifest만 본다): `com.monet5379.addressable-layout`, `com.monet5379.conditional-log`, `com.monet5379.fixed-data`, `com.monet5379.framework-core`, `com.monet5379.save-layout`, `com.monet5379.tmp-font-pipeline`.

## 흐름 (Flow)

*이 문서의 런타임 순서는 형제 Architecture가 정본이다.*

### 런타임 흐름 (Runtime Flow)

Play seam과 Splash→Title→Main, 부트 프리로드·실패 대기는 [Architecture_GameApp.md](Architecture_GameApp.md)를 본다. 문자열 시트·폰트 라벨·`UILocalizedText` 적용 순서는 [Architecture_Localization.md](Architecture_Localization.md)를 본다.

`GameSetting.Initialize`는 `GameApp.Awake`에서 한 번 호출되고, 부트·JSON 로드와 별개이다.

## 불변조건과 주의점 (Invariants & Gotchas)

*베이스 repo에서 깨지면 이후 타이틀 전부에 파급되는 골격 계약이다.*

- **참조 방향:** Game(`Monet5379.Framework`) → Core UPM(`Monet5379.Core.*` 포함)만. Core·패키지가 Game asmdef를 참조하지 않는다.
- **framework-core:** Inspector·Utility·Event·**Localization UI** **구현**은 `com.monet5379.framework-core` repo에서만 수정한다. 베이스는 manifest pin과 Framework 전용 잔여(`UITextEx`, `SoundAssetEx`, `GameLocalizationSource`)만.
- **패키지:** `Library/PackageCache`와 패키지 **소스**를 이 repo에서 수정하지 않는다. 올릴 때는 `manifest.json`만 고친다.
- **ThirdParty / Plugins:** 벤더 원본 수정 금지. SDK 연동은 `Project/Scripts/ThirdPartyAdapters/` 등 Game 쪽만.
- **Runtime / Editor:** Runtime asmdef는 Editor asmdef를 references에 넣지 않는다. `Monet5379.Framework.Editor`는 `Assets/Project/Editor/Scripts/`에 두고 `Monet5379.Framework`만 참조한다.
- **Addressables 경로:** Scriptable Config는 `Addressables/Scriptable/Config/`, JSON 표·스트링은 `Addressables/JSON/`. `Resources/`와 동일 키 이중 등록 금지 ([AssetsLayout.md](../../../unity-studio-kit/docs/game/AssetsLayout.md)).
- **문서 vs manifest:** 패키지 **버전 숫자**는 README·Architecture에 복사하지 않고 `Packages/manifest.json`만 본다.
- **네임스페이스:** `Monet5379.Framework` asmdef의 `rootNamespace`와 동일하게 런타임 타입은 **`Monet5379` 하나**만 쓴다. 하위 네임스페이스(`Monet5379.Setting` 등)는 두지 않는다. 폴더(`Setting/` · `Data/` 등)는 배치·탐색용이다.
- **TMP extension:** 범용 TMP helper는 Framework `Utility/Extension/UITextEx.cs` (`SetText`, `FadeOut` 등). 나머지 Utility는 패키지 소비. 프리팹·로컬라이즈는 `UILocalizedText`를 우선한다 (Localization).
- **Utility vs Data 경로:** `Scripts/Data/`는 Scriptable·사운드 SO·`ScriptableDataManager`와 **`Data/Json/`**(FixedData 연동, 계약은 Localization) 도메인이다. enum·문자열·비트 변환은 패키지 **`Utility/Convert/`**(`DataConverter`, `BitConvert`)에 둔다. **`Utility/Data/`는 쓰지 않는다** (과거 `DataValidator` 등 JSON 행 검증은 베이스에서 제거·`CollectionEx`로 대체). `SoundAsset.IsValid`는 **`Data/Sound/SoundAssetEx.cs`**.
- **Utility 범위:** 장르 중립 extension·컬렉션·패턴은 **패키지** `Monet5379.Core.Utility`. 베이스 `Utility/`에는 DOTween·TMP 결합(`UITextEx`)만 남긴다. 타이틀 전용 규칙(`StatEx`, `Gacha`, 도메인 `*Ex` 등)은 fork repo에 둔다. 패키지 Utility 규칙 정본: [unity-framework-core Architecture_Utility](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Utility.md).
- **Developer GUI:** 생성 조건·등록 시점·패널 경계는 [Architecture_DeveloperGui.md](Architecture_DeveloperGui.md). 릴리스 플레이어에서는 Host를 만들지 않는다.
- **기기 로컬 설정:** 베이스 `GamePrefTypes`는 **언어·오디오·비디오**만 다룬다. 플레이 옵션·치트·동적 `string` 키는 타이틀 fork에서 enum 확장 또는 fork 전용 `GamePrefs`로 추가한다. 베이스 `GamePrefs`는 **`GamePrefTypes`만** 노출한다. 읽기/쓰기는 `GameSetting` 모델과 `GamePrefs`만 쓰고, `com.monet5379.save-layout`에 설정 슬롯을 두지 않는다. PlayerPrefs 키 = `GameDefine.IS_EDITOR_OR_DEVELOPMENT_BUILD`이면 `DEV_MONET5379_`, 아니면 `MONET5379_`, 뒤에 enum 멤버 이름(`ToString()`). 값은 Set 직후 메모리에 있고, `Flush`가 디스크에 쓴다. 모바일·콘솔 일시정지와 PC 포커스 상실·종료가 그 기록 시점이다.

## 변경 가이드 (Change Guidelines)

*베이스 골격을 바꿀 때 확인할 항목과 경로이다.*

| 변경 | 확인 |
|------|------|
| Game asmdef 이름·references | `Assets/Project/Scripts/Monet5379.Framework.asmdef` · `AGENTS.md` override 표 · 패키지 README asmdef 표 |
| framework-core 버전·API | `Packages/manifest.json` · [unity-framework-core CHANGELOG](https://github.com/monet5379/unity-framework-core/blob/main/Packages/com.monet5379.framework-core/CHANGELOG.md) |
| ConditionalLog 태그 추가 | `Develop/GameLogTags.cs` · 패키지 카탈로그 규약 |
| Dev GUI 패널 추가 | [Architecture_DeveloperGui.md](Architecture_DeveloperGui.md) |
| Core 버전 올리기 | `Packages/manifest.json`만 · breaking은 패키지 repo 릴리스 노트 |
| 공통 씬·부트 흐름 | [Architecture_GameApp.md](Architecture_GameApp.md) |
| 기기 로컬 설정 키 | `Prefs/GamePrefTypes.cs`(언어·오디오·비디오만) · 읽기/쓰기는 `Setting/` · 디스크는 `GamePrefs.Flush` |
| Addressables 폴더 경로 | 3층 경로(AssetsLayout) · Addressables 그룹 설정(`AddressableAssetsData/` — GUID 수동 편집 금지). 라벨·시트·TMP 계약은 Localization |
| Editor 툴 | `Assets/Project/Editor/Scripts/` · `Monet5379.Framework.Editor.asmdef` (Runtime references 금지). `[StringTableKey]` · `UILocalizedText`는 패키지 Localization asmdef · [Architecture_Inspector.md](Architecture_Inspector.md) |
| Utility 배치 | 패키지: [Architecture_Utility](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Utility.md). Framework: `Data/Sound/SoundAssetEx.cs` · `Utility/Extension/UITextEx.cs` |
| 오디오 재생 | `Audio/` · `ScriptableDataManager`의 `SoundAsset` · `GameSetting.Audio` |

구조·계약이 바뀌면 이 파일 해당 절만 갱신한다. 부트·로컬라이즈 계약은 해당 Architecture를 갱신한다. 에디터 전용 작업 목록은 [`docs/studio/README.md`](../README.md) 체크리스트를 본다.

## 관련 문서 (See also)

- [Architecture_GameApp.md](Architecture_GameApp.md) — 부트·씬 전환·로딩 프리로드
- [Architecture_Localization.md](Architecture_Localization.md) — 문자열 시트·폰트·로컬 TMP
- [Architecture_Inspector.md](Architecture_Inspector.md) — 베이스 잔여 Inspector · 패키지 정본 링크
- [Architecture_DeveloperGui.md](Architecture_DeveloperGui.md) — 디버그 IMGUI 창 · 패널 등록
- [unity-framework-core Architecture](https://github.com/monet5379/unity-framework-core/tree/main/docs/architecture) — Inspector · Utility · Event · Localization UPM 정본
- [`docs/studio/architecture/README.md`](README.md) — 목차
- [`docs/studio/README.md`](../README.md) — 에디터 체크리스트
- [`AGENTS.md`](../../../AGENTS.md) — override·behavioral seam
- [`README.md`](../../../README.md) — clone·pin 정책·불변조건 요약
- Kit [`AssetsLayout.md`](../../../unity-studio-kit/docs/game/AssetsLayout.md) · [`ProjectSeparation.md`](../../../unity-studio-kit/docs/game/ProjectSeparation.md)
