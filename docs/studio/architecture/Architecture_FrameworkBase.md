# Architecture: FrameworkBase

## 개요 (Overview)

*게임 베이스 repo가 **지금** 제공하는 Unity 프로젝트 골격·코드·에셋 경계를 한곳에 정리한다.*

unity-framework는 출시 타이틀이 아니라 **스튜디오 공통 베이스**이다. Unity 루트는 `project/unity-framework/`이고, 게임 런타임 코드는 `Assets/Project/Scripts/` 아래 **`Monet5379.Framework`** asmdef 한 덩어리로 시작한다. 공유 Core는 Git UPM으로 `Packages/manifest.json`에 pin한다. 타이틀 fork 후 도메인·GDD·부트 구현 상세는 `docs/project/`와 타이틀 repo Architecture에 둔다.

## 책임과 경계 (Responsibilities & Boundaries)

*베이스 **소유 범위**와 패키지·타이틀 repo로 넘기는 것을 구분한다.*

### 포함 범위 (In Scope)

- `Monet5379.Framework` asmdef와 그 안의 공통 스크립트(현재는 ConditionalLog 태그 카탈로그)
- `Assets/Project/Scenes/`의 공통 씬 에셋 (`GameSplash`, `GameLoading`, `GameTitle`, `GameMain`)
- Addressables용 **폴더 경로** (`Addressables/Scriptable/Config/`, `Addressables/JSON/`)
- manifest pin과 `ThirdPartyAdapters/` 등 Game 쪽 연동 자리

### 제외 범위 (Out of Scope)

- `com.monet5379.*` 패키지 **구현** (각 패키지 repo; 여기서는 pin·호출만)
- 타이틀 GDD·도메인 로직·출시 Player 설정
- 씬 전환·로딩·Addressables **런타임 파이프라인** (아직 코드 없음 — 아래 흐름 절)
- `Assets/Welcome/` 2D 템플릿 잔재 (삭제는 에디터 체크리스트 — [`docs/studio/README.md`](../README.md))

## 주요 타입과 관계 (Key Types & Relationships)

*지금 존재하는 asmdef·타입·에셋 경로만 적는다.*

```text
Packages/manifest.json          ← Core·Unity 패키지 pin (버전 정본)
        │
        ▼
Monet5379.Framework (asmdef)    ← rootNamespace: Monet5379
        │ references: ConditionalLog.Runtime
        └── Develop/
                └── GameLogTags   ← [LogTagCatalog] static tags

Assets/Project/
├── Scripts/          ← Monet5379.Framework
├── Scenes/           ← GameSplash · GameLoading · GameTitle · GameMain
├── Editor/           ← 폴더만 (Editor asmdef 없음)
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
| `GameLogTags` | `com.monet5379.conditional-log`용 태그 카탈로그. 대표 태그: Addressables·Resource(Assets), Json·Scriptable(Data) |
| 공통 씬 4종 | 부트·로딩·타이틀·메인 **씬 에셋**만 존재. 전환 스크립트는 없음 |

공유 Core 패키지 id( pin은 manifest만 본다): `com.monet5379.addressable-layout`, `com.monet5379.conditional-log`, `com.monet5379.save-layout`, `com.monet5379.tmp-font-pipeline`.

## 흐름 (Flow)

*런타임에서 **어떤 순서로 동작하는지** — 구현이 없으면 확인 필요로 남긴다.*

### 런타임 흐름 (Runtime Flow)

1. **확인 필요** — `Assets/Project/Scripts/`에 `SceneManager`·씬 로드 호출이 없다. 씬 간 전환·로딩 파이프라인은 미구현이다.
2. **확인 필요** — 의도된 Play seam은 `GameSplash.unity`부터다 (`AGENTS.md` behavioral seam). 에디터 Play 시 실제 첫 씬은 Build Settings·에디터 설정에 따른다.
3. **Build Settings (현재)** — `ProjectSettings/EditorBuildSettings.asset`에 **등록·활성**된 씬은 `Assets/Project/Scenes/GameTitle.unity` 하나뿐이다. `GameSplash` · `GameLoading` · `GameMain`은 에셋으로만 있고 Build 목록에는 없다. 부트 순서를 맞출 때 Build Settings를 갱신한다 (에디터 작업).

씬 파일 이름만으로 부트 순서를 단정하지 않는다. 순서가 정해지면 이 절을 갱신한다.

## 불변조건과 주의점 (Invariants & Gotchas)

*베이스 repo에서 깨지면 이후 타이틀 전부에 파급되는 계약이다.*

- **참조 방향:** Game(`Monet5379.Framework`) → Core UPM만. Core가 Game asmdef를 참조하지 않는다.
- **패키지:** `Library/PackageCache`와 패키지 **소스**를 이 repo에서 수정하지 않는다. 올릴 때는 `manifest.json`만 고친다.
- **ThirdParty / Plugins:** 벤더 원본 수정 금지. SDK 연동은 `Project/Scripts/ThirdPartyAdapters/` 등 Game 쪽만.
- **Runtime / Editor:** Runtime asmdef는 Editor asmdef를 references에 넣지 않는다. Editor asmdef는 아직 없다.
- **Addressables 경로:** Scriptable Config는 `Addressables/Scriptable/Config/`, JSON 표·스트링은 `Addressables/JSON/`. `Resources/`와 동일 키 이중 등록 금지 ([AssetsLayout.md](../../../unity-studio-kit/docs/game/AssetsLayout.md)).
- **문서 vs manifest:** 패키지 **버전 숫자**는 README·Architecture에 복사하지 않고 `Packages/manifest.json`만 본다.

## 변경 가이드 (Change Guidelines)

*베이스 구조를 바꿀 때 확인할 항목과 경로이다.*

| 변경 | 확인 |
|------|------|
| Game asmdef 이름·references | `Assets/Project/Scripts/Monet5379.Framework.asmdef` · `AGENTS.md` override 표 |
| ConditionalLog 태그 추가 | `Develop/GameLogTags.cs` · 패키지 카탈로그 규약 |
| Core 버전 올리기 | `Packages/manifest.json`만 · breaking은 패키지 repo 릴리스 노트 |
| 공통 씬 추가·이름 변경 | `Assets/Project/Scenes/` · Build Settings · behavioral seam 문구 |
| Addressables 데이터 | 3층 경로(AssetsLayout) · Addressables 그룹 설정(`AddressableAssetsData/` — GUID 수동 편집 금지) |
| Editor 툴 | `Assets/Project/Editor/` + Editor asmdef 추가 (Runtime references 금지) |

구조·계약이 바뀌면 이 파일 해당 절만 갱신한다. 에디터 전용 작업 목록은 [`docs/studio/README.md`](../README.md) 체크리스트를 본다.

## 관련 문서 (See also)

- [`docs/studio/README.md`](../README.md) — 목차·에디터 체크리스트
- [`AGENTS.md`](../../../AGENTS.md) — override·behavioral seam
- [`README.md`](../../../README.md) — clone·pin 정책·불변조건 요약
- Kit [`AssetsLayout.md`](../../../unity-studio-kit/docs/game/AssetsLayout.md) · [`ProjectSeparation.md`](../../../unity-studio-kit/docs/game/ProjectSeparation.md)
