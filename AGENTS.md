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
| `docs/studio/` | 베이스 공통 문서 (Architecture 등) |
| `docs/project/` | 타이틀 fork 후 GDD·Plan (초기에는 안내만) |
| `project/unity-framework/Assets/` | 에셋 |
| `.cursor/rules/<title>/` | (fork 타이틀) 전용 Cursor 규칙 (선택) |

Kit Assets·문서 관례: `unity-studio-kit/docs/game/AssetsLayout.md` · `Documentation.md` · `DevelopmentProcess.md`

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
- 작업 종류별 읽기: `unity-studio-kit/docs/game/Documentation.md` §작업 유형별 읽기. 이 repo는 경로만 채운다.
- 산출물은 규모에 비례한다. 작은 수정은 대화 한 줄로 Define한다. Plan·Architecture는 구조가 바뀔 때만 갱신한다.
- 글쓰기 WritingGuide · 형식 Documentation(Architecture 골격·ADR·설계 정본).
- 구조·계약 변경 시 해당 Architecture · 설계 정본 · (크면) Plan. Optimization은 추적 필요할 때만. 티켓 Record는 바뀐 페이지만.
- 스모크·QA **제안·실행**은 사용자 요청 전 금지. behavioral SC는 코드 리뷰만으로 pass 금지.
- 커밋은 사용자 **명시 요청** 시에만. Kit CommitMessages (`unity-studio-kit/docs/common/CommitMessages.md`) — `type(scope): 한글 제목` + **본문(why) 필수**

### 코딩

- Kit common C#·네이밍. 최소 diff는 프로젝트 `/ponytail`(있을 때).
- 네임스페이스: 주변·아래 override에 맞춤.

## 이 repo override (Kit 대비)

Kit 규약과 다른 값은 반드시 이 표(또는 아래 커밋 표)에 적는다. 표에 없는 값은 Kit를 따른다.

| 항목 | 값 |
|------|-----|
| Unity 루트 | `project/unity-framework/` |
| 게임 스크립트 | `Assets/Project/Scripts/` (Unity 루트 기준) |
| 문서 루트 | `docs/studio/` (베이스 공통) · `docs/project/` (타이틀 fork 후) |
| Kit 글쓰기 | `unity-studio-kit/docs/common/WritingGuide.md` |
| Kit 문서 정책 | `unity-studio-kit/docs/game/Documentation.md` |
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
| `docs` | `docs/` · 루트 `README.md` |
| `ci` | `.github/` · Git 루트 `scripts/`(CI·Unity CLI 래퍼) |

애매하면 가장 좁은 scope 하나. 한 커밋에 서로 다른 scope의 대형 변경을 섞지 않는다. scope 생략은 Kit CommitMessages와 같다.

### 자주 쓰는 경로

- Addressables Scriptable / Config: `project/unity-framework/Assets/Addressables/Scriptable/Config/`
- Addressables JSON: `project/unity-framework/Assets/Addressables/JSON/`

## 링크

- Kit game: `unity-studio-kit/docs/game/README.md`
- 베이스 문서 허브: `docs/studio/README.md`
