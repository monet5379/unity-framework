# unity-framework — Agent Guide

```text
profile: game
```

스튜디오 공통 **게임 베이스**다. 출시 타이틀은 이 repo를 fork하거나 구조를 복제한 뒤 별도 저장소에서 진행한다. Cursor는 **이 repo + unity-studio-kit** 멀티 루트로 연다.

| Kit | 경로 |
|-----|------|
| 공통 | `unity-studio-kit/docs/common/` · `unity-studio-kit/.cursor/rules/common/` |
| 글쓰기 | `unity-studio-kit/docs/common/WritingGuide.md` |
| 프로필 | `unity-studio-kit/docs/game/` · `unity-studio-kit/.cursor/rules/game/` |

타이틀 전용 규칙·경로는 fork 후 **그 repo의** `AGENTS.md`와 (있으면) `.cursor/rules/<title>/`에 둔다. Kit를 수정하지 않는다.

## 프로젝트 개요

- **한 줄:** UPM 패키지를 설치하고 게임 공통 기능(부트 씬, 로드, Addressables, 어댑터, 디버그)을 모은 스튜디오 게임 베이스.
- **Git 루트:** 이 저장소 최상단
- **Unity 프로젝트:** `project/unity-framework/` (에셋·씬·스크립트는 여기만)

## 저장소 레이아웃

| 경로 | 용도 |
|------|------|
| `AGENTS.md` | 이 파일 |
| `README.md` | 소개 · 부트 흐름 · 설계 요약 · 주의점 |
| `project/unity-framework/Assets/` | 에셋 |
| `.cursor/rules/<title>/` | (fork 타이틀) 전용 Cursor 규칙 (선택) |

Kit Assets 관례: `unity-studio-kit/docs/game/AssetsLayout.md` · 진행: `DevelopmentProcess.md`

## 에이전트가 지킬 것

### Unity / 에셋

- `.meta` 생성·수정·삭제 금지.
- 공유 Core UPM **소스·PackageCache** 직접 수정 금지 — manifest pin·소비 코드만.
- **패키지 구현 변경**은 해당 패키지 repo에서만 한다. 이 repo에서는 manifest pin과 호출·어댑터 코드만 바꾼다.
- `ThirdParty/` · `Plugins/` 직접 수정 금지 (어댑터만 `Project/Scripts/ThirdPartyAdapters/`).
- 설계 `.md`는 Assets 밖.

### 프로세스 · 문서

- 진행·닫기: `unity-studio-kit/docs/game/DevelopmentProcess.md`. 스킬이 있으면 그 체인으로 진행하고, 없으면 같은 닫기 조건을 대화로 수행한다.
- 착수·DoD·Status: `unity-studio-kit/templates/docs/agents/triage-labels.md`. 착수는 `ready-for-agent`. 완료는 Verify(구조가 바뀌었으면 Record)와 `done`.
- 산출물은 규모에 비례한다. 작은 수정은 대화 한 줄로 Define한다.
- **문서는 README와 AGENTS.md만** 둔다. Architecture·Plan·Overview 문서는 만들지 않는다 (Kit game `Documentation.md` 대비 override). 용어가 늘면 `GLOSSARY.md`, 되돌리기 어려운 결정은 `docs/adr/` — 사용자가 요청할 때만.
- 사용자 계약·주의점은 README, 코드를 고칠 때 지킬 규칙은 이 파일 «베이스 코드 규칙»에 둔다. 구조·계약이 바뀌면 둘 중 해당 절만 고친다.
- 외부 사이트 링크와 회사·타이틀 이름을 문서에 쓰지 않는다.
- 글쓰기는 Kit WritingGuide.
- 스모크·QA **제안·실행**은 사용자 요청 전 금지. behavioral SC는 코드 리뷰만으로 pass 금지.
- 커밋은 사용자 **명시 요청** 시에만. Kit CommitMessages (`unity-studio-kit/docs/common/CommitMessages.md`) — `type(scope): 한글 제목` + **본문(why) 필수**

### 베이스 코드 규칙

- **참조 방향:** `Monet5379.Framework` → Core UPM만. 패키지가 Game asmdef를 참조하지 않는다. `Monet5379.Framework.Editor`(`Assets/Project/Editor/Scripts/`)는 `Monet5379.Framework`만 참조하고, Runtime asmdef는 Editor asmdef를 references에 넣지 않는다.
- **네임스페이스:** 런타임 타입은 `Monet5379` 하나. 폴더(`Setting/` · `Data/` 등)는 배치용이다.
- **패키지로 옮기는 기준:** 기본값은 옮기지 않음. 두 프로젝트 이상에서 손으로 맞춘 적이 있고, 게임 의존을 싸게 끊을 수 있고, API가 안정적일 때만 framework-core 등 패키지 repo로 옮긴다. 타이틀이 확장하는 enum(`GlobalEventType` · `GamePrefTypes` · `SoundNames` · `GameSceneNames`), 데이터 등록처, 부트·씬 골격, DOTween·LeanPool 의존 코드(`UITextEx` · `UICanvasGroupFader` · `AudioObject`)는 베이스에 남긴다.
- **Utility 배치:** 장르 중립 Utility는 패키지 `Monet5379.Core.Utility`. 베이스 `Utility/`에는 DOTween·TMP 결합(`UITextEx`)만. `Utility/Data/`는 만들지 않는다. `SoundAsset.IsValid`는 `Data/Sound/SoundAssetEx.cs`.
- **부트·씬 전환:**
  - Play 첫 씬은 `GameSplash`. 그 외 첫 씬은 `OnSceneLoaded`에서 같은 프레임 Sync 부트.
  - `GameApp.GoTo`는 `SceneTransition.Begin`만 호출한다. Loading을 Single로 로드하지 않고 Additive + `IsSettled` 뒤 대상 씬을 연다.
  - 부트 라벨은 `GameBoot.BootLabels`(`JSON` · `Scriptable` · `Font_Common`). `boot` 라벨과 Addressables 씬 API는 쓰지 않는다. 씬별 프리로드 라벨은 `GameLoadingPreloadLabels.Resolve` 코드가 정본이다.
  - `GameJsonData.Load` · `RegisterLocalizedTextAssetsFromLayout`은 부트 그룹 `Apply` 성공 뒤에만 호출한다. 실패면 `SetBootPreloadResult(false)`.
  - 부트 실패 대기는 `SetBootFailureHandler`가 있을 때만. 등록은 `GameLoadingScene.OnEnter` 이전. 실패 UI·재시도 횟수는 타이틀 몫.
  - 공통 씬 이름은 `GameSceneNames` 상수와 Build Settings가 일치해야 한다.
- **로컬라이즈:**
  - `GameLocalizationSource`는 `[BeforeSceneLoad]`에 `LocalizationContext.Register`.
  - 시트 읽기는 `ResourcesManager.LoadResourceByName` sync hit-only. 부트 전 조회 금지. 행 타입 `StringData`는 `[Preserve]`.
  - 부트 resident 폰트는 `Font_Common`만. 지역 `Font_*`는 `FontLanguageLabelLoader`로 on-demand. catalog 조회는 `LocalizedTextFontCatalogLanguageIds.ToCatalogId`.
  - `GameLanguage.SetLanguage`는 `GAME_LANGUAGE_CHANGED`와 `LocalizationContext.RaiseLanguageChanged`를 둘 다 보낸다. 갱신 순서는 Font → Typography → Content.
  - PathMeta 키: `FontRoleCatalog` · (있을 때) `LocalizedTextStyleTable`.
- **기기 설정:** `GamePrefTypes`는 언어·오디오·비디오만. 읽기/쓰기는 `GameSetting` 모델과 `GamePrefs`만, save-layout에 설정을 두지 않는다. 키 접두어는 Dev면 `DEV_MONET5379_`, 아니면 `MONET5379_`. 디스크 기록은 `GamePrefs.Flush`(포커스 상실·일시정지·종료). `GameSetting.Initialize`는 `GameApp.Awake`에서 한 번.
- **개발자 GUI:**
  - `IS_EDITOR_OR_DEVELOPMENT_BUILD`가 false면 Host를 만들지 않는다. Host를 씬에 넣지 않는다.
  - 베이스 패널은 Host `Awake`에서 등록(Order 0–4), 타이틀 패널은 `[BeforeSceneLoad]`. 같은 타입의 두 번째 `Register`는 무시된다.
  - 패널은 값을 새로 저장하지 않고 기존 API(`GameSetting` · `GameApp.GoTo` · `GamePrefs.Flush`)만 호출한다. 그 타입들이 DeveloperGui를 참조하지 않는다.
  - 라벨은 `DeveloperGuiLabels` 한글 리터럴. 그리기는 패키지 `GUIData` · `GUIEx`.

### 사람이 에디터에서 할 일 (에이전트 비대상)

- Build Settings: 네 씬 등록, 맨 위 `GameSplash`.
- `GameLoading.unity`에 `FadeSceneLoader` + 전체 화면 `UICanvasGroupFader`, `GameLoadingPreloadOrchestrator` 배선.
- Addressables 라벨(`Font_Common` · `Font_*`)과 `FontRoleCatalog.asset` PathMeta 등록.
- UI 프리팹은 `UILocalizedText` + 같은 GameObject의 `TextMeshProUGUI`.
- 테스트 asmdef 추가는 `Assets/Project/Tests/` 아래.

### 코딩

- Kit common C#·네이밍. 최소 diff는 프로젝트 `/ponytail`(있을 때).
- 네임스페이스: 주변·아래 override에 맞춤.

## 이 repo override (Kit 대비)

Kit 규약과 다른 값은 반드시 이 표(또는 아래 커밋 표)에 적는다. 표에 없는 값은 Kit를 따른다.

| 항목 | 값 |
|------|-----|
| Unity 루트 | `project/unity-framework/` |
| 게임 스크립트 | `Assets/Project/Scripts/` (Unity 루트 기준) |
| 문서 | `README.md` · `AGENTS.md`만 (Architecture·Plan 없음) |
| Kit 글쓰기 | `unity-studio-kit/docs/common/WritingGuide.md` |
| 톤 예외 경로 | — |
| GDD 경로 | — |
| 설계 정본 (Technical Design) | — |
| Issue tracker | — |
| Issue tracker 모드 | — |
| Status 어휘 | triage 5종 오른쪽 열만. 수명주기 `in-progress`·`done`은 Kit 고정 |
| Optimization | — |
| behavioral seam | `GameSplash.unity`부터 Play |
| 측정·「완료」제약 | — |
| asmdef (Game) | `Monet5379.Framework` (`rootNamespace`: `Monet5379`) — Kit의 Game 층 역할 |
| 공유 Core 패키지 id | `com.monet5379.addressable-layout` · `com.monet5379.conditional-log` · `com.monet5379.fixed-data` · `com.monet5379.framework-core` · `com.monet5379.save-layout` · `com.monet5379.tmp-font-pipeline` |
| 네임스페이스 루트 | `Monet5379` |
| Unity CLI 진입점 | — (에디터만). 정본 `unity-studio-kit/docs/common/UnityCliAgent.md` |
| Unity CLI 정본 문서 | — |

### 커밋 (이 repo)

Kit CommitMessages (`unity-studio-kit/docs/common/CommitMessages.md`)를 따르고, 아래만 이 repo에서 정한다.

| 항목 | 값 |
|------|-----|
| 언어 | 한글 (Kit 기본) |
| scope (정본) | 아래 Scope 표 |
| 패치노트·버전 경로 | (선택) — |
| 제목 이슈 번호 | 없음 (footer만) |

| Scope | 해당 |
|-------|------|
| `framework` | `project/unity-framework/Assets/Project/Scripts/` · `Assets/Project/Editor/` · `ProjectSettings/`(스크립팅·품질 등 게임 공통) · `Assets/Settings/`(URP 등 프로젝트 설정) |
| `scenes` | `Assets/Project/Scenes/` · 씬 전환·로딩 배선(`Scripts/Scene/` 등) |
| `addressables` | `Assets/Addressables/` · `Assets/AddressableAssetsData/` · `Assets/Resources/Data/PathMetaData.json` · Addressables·preload·라벨(`Scripts/Resource/` 등) |
| `packages` | Git 루트 `Packages/manifest.json` · `packages-lock.json` · UPM pin·로컬 패키지 경로 |
| `docs` | 루트 `README.md` · `AGENTS.md` |
| `ci` | `.github/` · Git 루트 `scripts/`(CI·Unity CLI 래퍼) |

애매하면 가장 좁은 scope 하나. 한 커밋에 서로 다른 scope의 대형 변경을 섞지 않는다. scope 생략은 Kit CommitMessages와 같다.

### 자주 쓰는 경로

- Addressables Scriptable / Config: `project/unity-framework/Assets/Addressables/Scriptable/Config/`
- Addressables JSON: `project/unity-framework/Assets/Addressables/JSON/`

## 링크

- Kit game: `unity-studio-kit/docs/game/README.md`
