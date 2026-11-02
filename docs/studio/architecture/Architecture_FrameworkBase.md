# Architecture: FrameworkBase

## 개요 (Overview)

*게임 베이스 repo가 **지금** 제공하는 Unity 프로젝트 골격·코드·에셋 경계를 한곳에 정리한다.*

unity-framework는 출시 타이틀이 아니라 **스튜디오 공통 베이스**이다. Unity 루트는 `project/unity-framework/`이고, 게임 런타임 코드는 `Assets/Project/Scripts/` 아래 **`Monet5379.Framework`** asmdef 한 덩어리로 시작한다. 공유 Core는 Git UPM으로 `Packages/manifest.json`에 pin한다. 타이틀 fork 후 도메인·GDD·부트 구현 상세는 `docs/project/`와 타이틀 repo Architecture에 둔다.

## 책임과 경계 (Responsibilities & Boundaries)

*베이스 **소유 범위**와 패키지·타이틀 repo로 넘기는 것을 구분한다.*

### 포함 범위 (In Scope)

- `Monet5379.Framework` asmdef와 그 안의 공통 스크립트(ConditionalLog 태그 · 엔트리·씬 부트)
- `Assets/Project/Scenes/`의 공통 씬 에셋 (`GameSplash`, `GameLoading`, `GameTitle`, `GameMain`)
- Addressables용 **폴더 경로** (`Addressables/Scriptable/Config/`, `Addressables/JSON/`)
- manifest pin과 `ThirdPartyAdapters/` 등 Game 쪽 연동 자리

### 제외 범위 (Out of Scope)

- `com.monet5379.*` 패키지 **구현** (각 패키지 repo; 여기서는 pin·호출만)
- 타이틀 GDD·도메인 로직·출시 Player 설정
- place·지역 라벨 해석 · 로딩 팁·슬라이더 UI · typed spawn (타이틀 fork). 베이스 **씬 전환 페이드**와, 로딩 씬에 지정한 Addressables 라벨 preload(`GameLoadingPreloadOrchestrator`)는 포함
- `Assets/Welcome/` 2D 템플릿 잔재 (삭제는 에디터 체크리스트 — [`docs/studio/README.md`](../README.md))

## 주요 타입과 관계 (Key Types & Relationships)

*지금 존재하는 asmdef·타입·에셋 경로만 적는다.*

```text
Packages/manifest.json          ← Core·Unity 패키지 pin (버전 정본)
        │
        ▼
Monet5379.Framework (asmdef)    ← rootNamespace: Monet5379
        │ references: AddressableLayout.Runtime · FixedData.Runtime · ConditionalLog.Runtime
        │             · Unity.TextMeshPro · TmpFontPipeline.Runtime · LeanPool · DOTween.dll (precompiled)
        ├── Application/
        │       App/              GameApp (+ Boot · SceneTransition partial)
        │       Boot/             GameBoot
        │       SceneTransition/  SceneFlow · SceneTransition
        │       Contracts/        GameSceneNames · IGameSceneEntry · IScenePreload
        │       Input/            GameInputGate
        ├── Scene/
        │       ISceneLoader · FadeSceneLoader · GameLoadingPreloadOrchestrator
        │       GameSplashScene · GameLoadingScene · GameTitleScene · GameMainScene
        ├── UI/
        │       Canvas/              UICanvasGroupFader
        │       Localized/             UILocalizedText · Binding/* · Style/*
        ├── Audio/
        │       AudioManager · AudioObject · AudioCrossFader
        │       Enums/              AudioTypes · AudioMixerParameters
        ├── Data/
        │       ScriptableDataManager
        │       Json/               StringData · AddressableJsonSheetSource · GameJsonData
        │       Sound/              SoundAsset · SoundNames
        ├── Setting/
        │       GameSetting · GameDefine
        │       Model/              GameAudio · GameLanguage · GameVideo
        ├── Prefs/
        │       GamePrefs · GamePrefTypes   ← 언어·오디오·비디오 (PlayerPrefs)
        ├── Global/
        │       GlobalEventSystem · GlobalEventType
        ├── Resource/
        │       AddressableLabels · FontLanguageLabelLoader · GamePrefabSpawn
        ├── Utility/
        │       Behaviour/          XBehaviour
        │       Collections/        Deck · ArrayBuilder · ListMultiMap · SetMultiMap · Order
        │       Convert/            DataConverter · BitConvert
        │       Extension/          *Ex (MathEx · StringEx · …) · CollectionEx (`IsValid`)
        │       Pattern/            Singleton · SingletonMonoBehaviour
        │       InfiniteLoopDetector
        └── Develop/
                └── GameLogTags   ← [LogTagCatalog] static tags

Assets/Project/
├── Scripts/          ← Monet5379.Framework
├── Scenes/           ← GameSplash · GameLoading · GameTitle · GameMain
├── Editor/Scripts/   ← Monet5379.Framework.Editor (Editor 전용)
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
| `GameApp` | DontDestroyOnLoad 엔트리. `RuntimeInitializeOnLoadMethod`로 생성 · `Awake`에서 `GameSetting.Initialize` 한 번 · `sceneLoaded`에서 공통 씬 흐름 · `GoTo(Title\|Main)` · 전환 finalize 코루틴 호스트 |
| `GameBoot` | `PathManager.Load()`와 `BootLabels`를 `BootGroupId`로 `AddressableLabelGroupManager.LoadGroup`. 라벨은 `JSON` · `Scriptable` · `Font_Common`. 첫 씬이 `GameSplash`이면 프리로드를 미루고, 그 외 첫 씬은 `LabelLoadMode.Sync`. 로딩 씬은 `LabelLoadMode.Async`로 시작해 `LoadOperation`을 yield한다. `Apply` 성공 시 `GameJsonData.Load()` → `ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout()` — 실패면 `SetBootPreloadResult(false)`로 부트 실패. 결과는 `IsBootPreloaded` / `IsBootPreloadFailed` |
| `GameJsonData` | `com.monet5379.fixed-data`의 `JsonDataManager`로 `StringUI` · `StringDialogue` 시트를 등록·로드한다. `TryGetString` · `FindStringClone`으로 UI·대사 문자열을 조회한다. 시트 본문은 `AddressableJsonSheetSource`가 `ResourcesManager.LoadResourceByName<TextAsset>`(sync hit-only)로 읽는다 |
| `AddressableLabels` | 부트·데이터 라벨 상수(`JSON`, `Scriptable`, `Font_Common` 등). `Font.*`는 지역별 폰트 묶음. `GetFontLabel(languageNameToken)`으로 `LanguageNames` 문자열 토큰 → Addressables 라벨 |
| `FontLanguageLabelLoader` | 게임·커스텀 언어용 폰트 라벨의 sync/async 적재·해제. `CoAlignGameLanguage` 등으로 언어 전환 시 라벨 ref를 정렬한다. `LocalizedTextFontBinding`의 커스텀 언어는 `OnEnabled`/`OnDisabled`에서 acquire·release |
| `UILocalizedText` | TMP UI 한 컴포넌트. Content·Font·Typography·Layout binding으로 StringKey·`FontRoleCatalog`·스타일 SO·preferred size를 갱신한다. `XBehaviour`로 `GAME_LANGUAGE_CHANGED` 구독(`_isBlockRefreshOnGlobalEvent`로 차단 가능). 런타임 텍스트·스프라이트 접두는 Content binding |
| `LocalizedTextStyleTable` | (선택) PathMeta `LocalizedTextStyleTable` 키로 부트 후 로드. `LocalizedTextTypographyBinding`의 `LocalizedTextUsage` → 크기·Bold/Italic |
| `SceneFlow` | 전환 중 `PreviousSceneName` / `TargetSceneName` 보관 (`SceneTransition`이 설정) |
| `SceneTransition` | Loading Additive 로드 · 활성 씬 전환 · `ISceneLoader.Load` 위임 |
| `FadeSceneLoader` | 페이드 인 → 이전 씬 언로드 → 부트 실패 핸들러가 있으면 선택까지 대기 → 로딩 프리로드 대기 → 대상 Additive → 페이드 아웃 → `CoFinalizeSceneTransition` |
| `GameLoadingPreloadOrchestrator` | `IScenePreload`. 부트가 안 끝났으면 `GameApp.PreloadBootIfNeeded(Async)` 후 `BootPreloadOperation`을 yield하고 진행률을 슬라이더 0~0.80에 매핑한다. 이어서 `GameLoadingPreloadLabels` 대상 씬 라벨을 `PreloadTypeLabels`로 로드해 0.80~1로 올린다. `IsSettled` 뒤 로더가 대상 씬을 연다 |
| `IScenePreload` | Loading 씬 `OnEnter`에서 `Run(target)`. 베이스 구현은 위 오케스트레이터. 없으면 프리로드 없이 전환 |
| `Game*Scene` | 씬에 붙이면 `OnEnter` 훅. 베이스는 비어 있음. 전환은 `GameApp`만 호출 |
| `GamePrefs` | 언어·오디오·비디오(해상도·전체화면 등) 기기 로컬 설정. **`GamePrefTypes` enum만** Set/Get·Delete. PlayerPrefs 키 = 접두어 + `type.ToString()`. 디스크 기록은 `Flush` → `PlayerPrefs.Save`. 포커스 상실·`GameApp` 일시정지·종료에 호출. 세이브 레이아웃과 분리 |
| `GameSetting` | `GameApp.Awake`에서 `Initialize()` 한 번. `GameAudio` · `GameLanguage` · `GameVideo`만 `Load()`. 부트·JSON과 무관. 타이틀 플레이 옵션·치트 키는 베이스에 없음 |
| `ScriptableDataManager` | 런타임 `SoundAsset` 등록·조회(`SoundNames`). `FontRoleCatalog` · `LocalizedTextStyleTable` 등록. `RegisterLocalizedTextAssetsFromLayout()`은 PathMeta 키 `FontRoleCatalog` · (있을 때) `LocalizedTextStyleTable`을 `ResourcesManager.LoadResource`로 적재 |
| `AudioManager` | BGM·앰비언스·SFX 재생. `ScriptableDataManager`·`GameSetting.Audio`와 연동 |
| `GlobalEventSystem` | 전역 이벤트 디스패치 (`GlobalEventType`) |
| `CollectionEx` | `Extension/CollectionEx.cs`. `T[]`·`List<>`(인덱스 포함)·`SoundAsset`용 `IsValid` extension. `AudioManager`·`Deck` 등 |
| `DataConverter` · `BitConvert` | `Utility/Convert/`. enum·문자열·비트 변환. **`Scripts/Data/`(SO·매니저)와 경로·역할 구분** |
| `Deck<T>` · `ArrayBuilder<T>` | 컬렉션 유틸. 베이스에서는 오디오 SFX 풀(`AudioManager`) 등 장르 중립 용도 |
| `XBehaviour` | `MonoBehaviour` 베이스. `OnStart`·활성화(`IsStarted` 이후)에 `RegisterGlobalEvent`, 비활성·파괴 시 `UnregisterGlobalEvent`. `StartXCoroutine`은 hierarchy 비활성이면 null |
| `InfiniteLoopDetector` | 에디터 `#if UNITY_EDITOR` 루프 감지. Runtime asmdef에 두어 `ComponentEx` 등에서 참조 |
| 공통 씬 4종 | `GameSceneNames` 상수와 Build Settings 등록 씬 이름 일치 |

공유 Core 패키지 id( pin은 manifest만 본다): `com.monet5379.addressable-layout`, `com.monet5379.conditional-log`, `com.monet5379.fixed-data`, `com.monet5379.save-layout`, `com.monet5379.tmp-font-pipeline`.

## 흐름 (Flow)

*Play seam은 `GameSplash`부터다 (`AGENTS.md` behavioral seam).*

### 런타임 흐름 (Runtime Flow)

```text
1. GameSplash (Build Settings 첫 씬)
   → GameApp 생성 · GameSetting.Initialize · PathMeta 로드 · 부트 프리로드는 미룸
   → SceneTransition: GameLoading Additive + FadeSceneLoader
   → 로딩 씬에서 boot 그룹 Async yield (슬라이더 0~0.80) · `Apply`에서 `GameJsonData.Load` · `RegisterLocalizedTextAssetsFromLayout` · 대상 씬 라벨 프리로드
   → GameTitle (Additive, 활성 씬) · Loading 언로드 (finalize)
2. GameApp.GoTo(GameMain) (타이틀에서 호출)
   → 동일 additive 전환 경로. 부트는 이미 끝났으면 생략
   → GameMain
```

- `GoTo`는 `SceneTransition.Begin`만 호출한다. Loading Single 로드는 쓰지 않는다.
- 첫 씬이 `GameSplash`가 아니면 `OnSceneLoaded`에서 `PreloadBootIfNeeded(Sync)`로 그 프레임에 부트를 끝낸다.
- 부트 실패 대기는 `GameApp.SetBootFailureHandler`가 있을 때만 한다. 등록은 `GameLoadingScene.OnEnter` 이전(그 호출 포함)이어야 한다. 대기는 `RetryBootPreload` 성공, `EnterBootFallback`, `SceneTransition.CompleteFailure`, 핸들러 해제 중 하나로 끝난다. 재시도는 boot 그룹을 해제한 뒤 Async로 다시 시작한다. 핸들러가 없으면 오류를 남기고 대상 씬으로 진행한다. `EnterBootFallback` 이후 전환은 부트 실패와 로딩 프리로드 `IsSettled`를 다시 기다리지 않는다. 실패 패널·재시도 횟수·종료는 타이틀이 둔다.
- `GameLoading`은 Additive로 겹친 뒤 `GameLoadingScene.OnEnter`에서 `IScenePreload.Run(target)` (있을 때). `FadeSceneLoader`는 부트 정착과 `GameLoadingPreloadOrchestrator.IsSettled` 뒤에 대상 씬을 Additive로 연다. 오케스트레이터가 없으면 로더가 Async 부트를 직접 시작한다.
- 오케스트레이터 라벨은 `GameLoadingPreloadLabels.Resolve(target)` 코드 정본(타이틀 fork에서 편집). 컴포넌트가 없으면 프리로드 대기를 건너뛴다. `GameLoading` 씬에는 오케스트레이터 컴포넌트만 두고 라벨은 인스펙터에 넣지 않는다.
- `sceneLoaded`(Loading)는 `HandleLoading`에서 대상 씬을 다시 열지 않는다 (Single 로드 제거).
- `GameLoading.unity`에 `FadeSceneLoader` + 전체 화면 `UICanvasGroupFader` 배선은 에디터 작업 ([`docs/studio/README.md`](../README.md)).
- Addressables **씬** API는 쓰지 않는다. 부트 적재는 `GameBoot.BootLabels`를 `GameBoot.BootGroupId`로 로드한다. `boot` 라벨은 쓰지 않는다. 전환 중 추가 라벨은 `GameLoadingPreloadOrchestrator`가 `ResourcesManager.PreloadTypeLabels`로 로드한다.
- 씬 YAML에 `Game*Scene` 컴포넌트를 붙이지 않아도 Splash→Title 자동 전환은 동작한다. 훅만 선택 사항이다.

### Build Settings (현재)

`EditorBuildSettings.asset`에 네 씬 모두 **enabled**: `GameSplash` · `GameTitle` · `GameMain` · `GameLoading`. Play 첫 씬은 목록 **맨 위** `GameSplash`로 둔다. 목록 순서와 런타임 전환 순서는 별개이다.

## 불변조건과 주의점 (Invariants & Gotchas)

*베이스 repo에서 깨지면 이후 타이틀 전부에 파급되는 계약이다.*

- **참조 방향:** Game(`Monet5379.Framework`) → Core UPM만. Core가 Game asmdef를 참조하지 않는다.
- **패키지:** `Library/PackageCache`와 패키지 **소스**를 이 repo에서 수정하지 않는다. 올릴 때는 `manifest.json`만 고친다.
- **ThirdParty / Plugins:** 벤더 원본 수정 금지. SDK 연동은 `Project/Scripts/ThirdPartyAdapters/` 등 Game 쪽만.
- **Runtime / Editor:** Runtime asmdef는 Editor asmdef를 references에 넣지 않는다. `Monet5379.Framework.Editor`는 `Assets/Project/Editor/Scripts/`에 두고 `Monet5379.Framework`만 참조한다.
- **Addressables 경로:** Scriptable Config는 `Addressables/Scriptable/Config/`, JSON 표·스트링은 `Addressables/JSON/`. `Resources/`와 동일 키 이중 등록 금지 ([AssetsLayout.md](../../../unity-studio-kit/docs/game/AssetsLayout.md)).
- **문서 vs manifest:** 패키지 **버전 숫자**는 README·Architecture에 복사하지 않고 `Packages/manifest.json`만 본다.
- **부트 실패:** 베이스는 상태와 `SetBootFailureHandler` · `RetryBootPreload` · `EnterBootFallback`만 제공한다. 핸들러 없이 `IsBootFallback`을 기다리지 않는다. 제한 모드의 플레이 가능 범위는 타이틀이 정한다.
- **네임스페이스:** `Monet5379.Framework` asmdef의 `rootNamespace`와 동일하게 런타임 타입은 **`Monet5379` 하나**만 쓴다. 하위 네임스페이스(`Monet5379.Setting` 등)는 두지 않는다. 폴더(`Setting/` · `Data/` 등)는 배치·탐색용이다.
- **JSON 시트:** Addressables `JSON` 라벨 프리로드가 끝난 뒤(`GameBoot.Apply`)에만 `GameJsonData.Load`를 호출한다. 행 타입(`StringData` 등)은 `[Preserve]`로 stripping을 막는다. 시트 본문 읽기는 **`ResourcesManager.LoadResourceByName` sync hit-only** — 부트 전·Addressables miss에서 조회하지 않는다.
- **로컬 UI 문자열·폰트:** 부트 resident는 `Font_Common`만(`BootLabels`). 지역별 `Font_*` 라벨은 `AddressableLabels.GetFontLabel` · `FontLanguageLabelLoader`로 on-demand 적재한다. `FontRoleCatalog`는 Scriptable 부트 적재 뒤 PathMeta로 sync 로드한다. `GameLanguage.SetLanguage`는 `GAME_LANGUAGE_CHANGED`만 보낸다 — 전역 폰트 라벨 정렬은 타이틀·로더 호출(`CoAlignGameLanguage` 등)이 담당한다. `UILocalizedText`는 표시 언어(`GameSetting.Language`) 기준으로 catalog·JSON을 다시 적용한다.
- **TMP extension:** 범용 TMP helper는 `Utility/Extension/UITextEx.cs` (`SetText`, `FadeOut` 등). 프리팹·로컬라이즈는 `UILocalizedText`를 우선한다.
- **Utility vs Data 경로:** `Scripts/Data/`는 Scriptable·사운드 SO·`ScriptableDataManager`와 **`Data/Json/`**(FixedData 연동) 도메인이다. enum·문자열·비트 변환은 **`Utility/Convert/`**(`DataConverter`, `BitConvert`)에 둔다. **`Utility/Data/`는 쓰지 않는다** (과거 `DataValidator` 등 JSON 행 검증은 베이스에서 제거·`CollectionEx`로 대체).
- **Utility 범위:** 베이스 `Utility/`는 장르 중립 extension·컬렉션·패턴만. 타이틀 전용 규칙(`StatEx`, `Gacha`, 도메인 `*Ex` 등)은 fork repo에 둔다.
- **기기 로컬 설정:** 베이스 `GamePrefTypes`는 **언어·오디오·비디오**만 다룬다. 플레이 옵션·치트·동적 `string` 키는 타이틀 fork에서 enum 확장 또는 fork 전용 `GamePrefs`로 추가한다. 베이스 `GamePrefs`는 **`GamePrefTypes`만** 노출한다. 읽기/쓰기는 `GameSetting` 모델과 `GamePrefs`만 쓰고, `com.monet5379.save-layout`에 설정 슬롯을 두지 않는다. PlayerPrefs 키 = `GameDefine.IS_EDITOR_OR_DEVELOPMENT_BUILD`이면 `DEV_MONET5379_`, 아니면 `MONET5379_`, 뒤에 enum 멤버 이름(`ToString()`). 값은 Set 직후 메모리에 있고, `Flush`가 디스크에 쓴다. 모바일·콘솔 일시정지와 PC 포커스 상실·종료가 그 기록 시점이다.

## 변경 가이드 (Change Guidelines)

*베이스 구조를 바꿀 때 확인할 항목과 경로이다.*

| 변경 | 확인 |
|------|------|
| Game asmdef 이름·references | `Assets/Project/Scripts/Monet5379.Framework.asmdef` · `AGENTS.md` override 표 |
| ConditionalLog 태그 추가 | `Develop/GameLogTags.cs` · 패키지 카탈로그 규약 |
| Core 버전 올리기 | `Packages/manifest.json`만 · breaking은 패키지 repo 릴리스 노트 |
| 공통 씬·부트 흐름 | `Application/App/` · `Application/Boot/` · `Application/SceneTransition/` · `FadeSceneLoader` · `Scene/` · `Architecture_FrameworkBase` 흐름 절 |
| 기기 로컬 설정 키 | `Prefs/GamePrefTypes.cs`(언어·오디오·비디오만) · 읽기/쓰기는 `Setting/` · 디스크는 `GamePrefs.Flush` |
| Addressables 데이터 | 3층 경로(AssetsLayout) · Addressables 그룹 설정(`AddressableAssetsData/` — GUID 수동 편집 금지) |
| JSON 스트링 시트 | `Data/Json/` · manifest `com.monet5379.fixed-data` pin · `StringUI` / `StringDialogue` PathMeta · 부트 `JSON` 라벨 |
| 로컬 UI TMP | `UI/Localized/` · `UILocalizedText` · manifest `com.monet5379.tmp-font-pipeline` pin · PathMeta `FontRoleCatalog` · (선택) `LocalizedTextStyleTable` |
| 언어별 폰트 Addressables | `Resource/AddressableLabels.cs` · `FontLanguageLabelLoader` · Addressables `Font_*` 라벨 그룹 · 부트 `Font_Common` |
| Editor 툴 | `Assets/Project/Editor/Scripts/` · `Monet5379.Framework.Editor.asmdef` (Runtime references 금지) |
| Utility 배치 | SO·매니저는 `Data/` · 변환은 `Utility/Convert/` · `IsValid` extension은 `Utility/Extension/CollectionEx.cs` · PascalCase 하위 폴더(`Collections/`, `Convert/`) |

구조·계약이 바뀌면 이 파일 해당 절만 갱신한다. 에디터 전용 작업 목록은 [`docs/studio/README.md`](../README.md) 체크리스트를 본다.

## 관련 문서 (See also)

- [`docs/studio/README.md`](../README.md) — 목차·에디터 체크리스트
- [`AGENTS.md`](../../../AGENTS.md) — override·behavioral seam
- [`README.md`](../../../README.md) — clone·pin 정책·불변조건 요약
- Kit [`AssetsLayout.md`](../../../unity-studio-kit/docs/game/AssetsLayout.md) · [`ProjectSeparation.md`](../../../unity-studio-kit/docs/game/ProjectSeparation.md)
