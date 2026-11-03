# Architecture: GameApp

## 개요 (Overview)

*Play seam `GameSplash`부터 Title·Main까지의 부트·씬 전환·로딩 프리로드·부트 실패 계약을 정리한다.*

`GameApp`은 DontDestroyOnLoad 엔트리이다. 첫 씬이 `GameSplash`이면 부트 프리로드를 로딩 씬까지 미루고, `SceneTransition`과 `FadeSceneLoader`로 Additive 전환한다. 문자열 시트와 폰트 SO를 부트 `Apply`에서 호출하는 순서는 여기에 두고, 시트·바인딩 계약은 [Architecture_Localization.md](Architecture_Localization.md)를 본다. asmdef·폴더·Prefs는 [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md)를 본다.

## 책임과 경계 (Responsibilities & Boundaries)

*씬 전환과 부트 그룹 로드의 소유 범위를 구분한다.*

### 포함 범위 (In Scope)

- `GameApp` 생성·`sceneLoaded`·`GoTo(Title|Main)`·전환 finalize
- `GameBoot`의 PathMeta 로드와 `BootLabels` 그룹 로드 (`JSON` · `Scriptable` · `Font_Common`)
- `SceneFlow` · `SceneTransition` · `FadeSceneLoader` · `UICanvasGroupFader`
- `GameLoadingPreloadOrchestrator`와 `IScenePreload`
- 공통 씬 4종의 이름·Build Settings·런타임 전환 순서
- 부트 실패 상태와 `SetBootFailureHandler` · `RetryBootPreload` · `EnterBootFallback`

### 제외 범위 (Out of Scope)

- asmdef·pin·네임스페이스·Utility·오디오·`GamePrefs` → [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md)
- `GameJsonData.Load` · `RegisterLocalizedTextAssetsFromLayout`이 적재하는 시트·폰트·TMP 바인딩 → [Architecture_Localization.md](Architecture_Localization.md)
- place·지역 라벨 해석 · 로딩 팁 UI · typed spawn (타이틀 fork)
- 실패 패널·재시도 횟수·종료 (타이틀)
- Addressables **씬** API. 씬 전환은 Build Settings 씬 이름만 쓴다

## 주요 타입과 관계 (Key Types & Relationships)

*부트와 씬 전환에 쓰이는 타입만 적는다.*

```text
GameApp
├── GameBoot                         BootLabels → BootGroupId
├── SceneTransition                  Loading Additive · ISceneLoader
│     └── FadeSceneLoader            페이드 · 언로드 · 프리로드 대기 · 대상 Additive
│           └── UICanvasGroupFader
├── SceneFlow                        PreviousSceneName · TargetSceneName
└── Game*Scene                       OnEnter 훅 (없으면 Splash→Title은 GameApp만으로 동작)

GameLoadingScene.OnEnter
└── IScenePreload.Run(target)
      └── GameLoadingPreloadOrchestrator
```

| 식별자 | 역할 |
|--------|------|
| `GameApp` | DontDestroyOnLoad 엔트리. `RuntimeInitializeOnLoadMethod`로 생성 · `Awake`에서 `GameSetting.Initialize` 한 번 · `sceneLoaded`에서 공통 씬 흐름 · `GoTo(Title\|Main)` · 전환 finalize 코루틴 호스트 |
| `GameBoot` | `PathManager.Load()`와 `BootLabels`를 `BootGroupId`로 `AddressableLabelGroupManager.LoadGroup`. 라벨은 `JSON` · `Scriptable` · `Font_Common`. 첫 씬이 `GameSplash`이면 프리로드를 미루고, 그 외 첫 씬은 `LabelLoadMode.Sync`. 로딩 씬은 `LabelLoadMode.Async`로 시작해 `LoadOperation`을 yield한다. `Apply` 성공 시 `GameJsonData.Load()` → `ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout()` — 실패면 `SetBootPreloadResult(false)`로 부트 실패. 두 호출의 적재 계약은 Localization. 결과는 `IsBootPreloaded` / `IsBootPreloadFailed` |
| `SceneFlow` | 전환 중 `PreviousSceneName` / `TargetSceneName` 보관 (`SceneTransition`이 설정) |
| `SceneTransition` | Loading Additive 로드 · 활성 씬 전환 · `ISceneLoader.Load` 위임 |
| `FadeSceneLoader` | 페이드 인 → 이전 씬 언로드 → 부트 실패 핸들러가 있으면 선택까지 대기 → 로딩 프리로드 대기 → 대상 Additive → 페이드 아웃 → `CoFinalizeSceneTransition` |
| `UICanvasGroupFader` | 로딩 씬의 전체 화면 페이드. `GameLoading.unity` 배선은 에디터 작업 |
| `GameLoadingPreloadOrchestrator` | `IScenePreload`. 부트가 안 끝났으면 `GameApp.PreloadBootIfNeeded(Async)` 후 `BootPreloadOperation`을 yield하고 진행률을 슬라이더 0~0.80에 매핑한다. 이어서 `GameLoadingPreloadLabels` 대상 씬 라벨을 `PreloadTypeLabels`로 로드해 0.80~1로 올린다. `IsSettled` 뒤 로더가 대상 씬을 연다 |
| `IScenePreload` | Loading 씬 `OnEnter`에서 `Run(target)`. 베이스 구현은 위 오케스트레이터. 없으면 프리로드 없이 전환 |
| `Game*Scene` | 씬에 붙이면 `OnEnter` 훅. 베이스는 비어 있음. 전환은 `GameApp`만 호출 |
| 공통 씬 4종 | `GameSceneNames` 상수와 Build Settings 등록 씬 이름 일치 |

`AddressableLabels`의 부트 상수(`JSON`, `Scriptable`, `Font_Common`)는 `GameBoot.BootLabels`가 소비한다. `Font.*`와 `GetFontLabel`은 Localization이 정본이다.

## 흐름 (Flow)

*Play seam은 `GameSplash`부터다 (`AGENTS.md` behavioral seam).*

### 런타임 흐름 (Runtime Flow)

```text
1. GameSplash (Build Settings 첫 씬)
   → GameApp 생성 · GameSetting.Initialize · PathMeta 로드 · 부트 프리로드는 미룸
   → SceneTransition: GameLoading Additive + FadeSceneLoader
   → 로딩 씬에서 boot 그룹 Async yield (슬라이더 0~0.80) · Apply에서 GameJsonData.Load · RegisterLocalizedTextAssetsFromLayout · 대상 씬 라벨 프리로드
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

*전환·부트 순서가 깨지면 이후 타이틀의 Play seam이 깨진다.*

- **부트 실패:** 베이스는 상태와 `SetBootFailureHandler` · `RetryBootPreload` · `EnterBootFallback`만 제공한다. 핸들러 없이 `IsBootFallback`을 기다리지 않는다. 제한 모드의 플레이 가능 범위는 타이틀이 정한다.
- **JSON·폰트 SO 시점:** `GameJsonData.Load`와 `RegisterLocalizedTextAssetsFromLayout`은 부트 그룹 `Apply` 성공 뒤에만 호출한다. 시트·PathMeta 키·hit-only 읽기 계약은 Localization.
- **첫 씬:** Play 첫 씬은 `GameSplash`이다. 그 외 첫 씬은 같은 프레임 Sync 부트이다.
- **Loading:** Single 로드로 대상 씬을 바꾸지 않는다. Additive와 `IsSettled` 뒤를 유지한다.

## 변경 가이드 (Change Guidelines)

*부트·씬 전환을 수정할 때 확인할 경로이다.*

| 변경 | 확인 |
|------|------|
| 공통 씬·부트 흐름 | `Application/App/` · `Application/Boot/` · `Application/SceneTransition/` · `FadeSceneLoader` · `Scene/` · 이 문서 흐름 절 |
| 로딩 프리로드 라벨 | `GameLoadingPreloadLabels.Resolve` · `GameLoadingPreloadOrchestrator` |
| 부트 라벨 집합 | `GameBoot.BootLabels` · `AddressableLabels`의 `JSON` · `Scriptable` · `Font_Common` |
| 부트 실패 핸들러 | `GameApp.SetBootFailureHandler` · `RetryBootPreload` · `EnterBootFallback` |
| Build Settings 씬 목록 | `EditorBuildSettings.asset` · `GameSceneNames` · Play 첫 씬 `GameSplash` |
| Apply에서 시트·폰트 SO | 호출 순서만 여기. 적재 계약은 [Architecture_Localization.md](Architecture_Localization.md) |

구조·계약이 바뀌면 이 파일 해당 절만 갱신한다. 페이드·씬 컴포넌트 배선은 [`docs/studio/README.md`](../README.md) 체크리스트를 본다.

## 관련 문서 (See also)

- [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) — asmdef·Prefs·`GameSetting.Initialize` 시점
- [Architecture_Localization.md](Architecture_Localization.md) — `Apply`가 호출하는 시트·폰트 적재
- [`docs/studio/README.md`](../README.md) — 에디터 체크리스트
- [`AGENTS.md`](../../../AGENTS.md) — behavioral seam
