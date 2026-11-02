# unity-framework

스튜디오 공통 **게임 베이스** 저장소이다. 단일 UPM 패키지가 아니라, Git UPM으로 공유 Core를 pin하고 `Assets/Project/`에 부트 씬·로드·Addressables·어댑터·디버그 같은 게임 공통 기능을 모아 둔다. 출시 타이틀은 이 repo를 **fork**하거나 **구조를 복제**한 뒤 별도 저장소에서 진행한다.

## 역할과 경계

| 구분 | 설명 |
|------|------|
| **이 repo** | 베이스: 공통 씬·프레임워크 코드·manifest pin |
| **패키지 repo** (`com.monet5379.*`) | Core UPM 구현의 정본 |
| **타이틀 repo** | GDD·도메인 로직·출시 설정 (fork 후 `docs/project/` 등) |

Unity 프로젝트 루트는 `project/unity-framework/`이다 (Unity **6000.6.6f1**). 에셋·씬·스크립트는 그 아래 `Assets/`만 본다.

## 새 게임 시작하기

1. 이 저장소를 **clone**하거나 **fork**한다.
2. Unity Hub에서 **`project/unity-framework/`** 폴더를 프로젝트로 연다.
3. Cursor에서는 **`unity-framework`** 와 **`unity-studio-kit`** 을 **멀티 루트** 워크스페이스로 연다. 에이전트 규칙·문서는 Kit `docs/game/` · `.cursor/rules/game/` 과 이 repo의 `AGENTS.md`를 함께 본다.
4. 타이틀 전용 규칙·GDD·Plan은 fork한 repo의 `AGENTS.md` · `docs/project/` · (선택) `.cursor/rules/<title>/`에 둔다. **Kit 저장소는 수정하지 않는다.**

Play·스모크의 behavioral seam은 **`GameSplash.unity`** 부터다.

## 설치된 패키지와 pin 정책

**버전·태그의 정본은 `project/unity-framework/Packages/manifest.json`만**이다. README나 Architecture에 pin 숫자를 복사해 두지 않는다.

공유 Core(`com.monet5379.conditional-log` · `com.monet5379.fixed-data` · `com.monet5379.save-layout` · `com.monet5379.tmp-font-pipeline` 등)는 manifest에 **Git URL + 릴리스 태그**로 고정한다. 올릴 때는 **manifest만** 수정하고, 구현 변경은 해당 패키지 repo에서 한다. Unity Registry 패키지(Addressables, URP, Input System 등)도 동일하게 manifest만 본다.

`Library/PackageCache`나 패키지 소스를 이 repo에서 직접 고치지 않는다.

## 불변조건

- **참조 방향:** Game(Runtime) → Core UPM만 허용한다. Core가 Game asmdef를 참조하지 않는다.
- **패키지:** 공유 UPM **소스·PackageCache** 직접 수정 금지 — manifest pin과 호출·어댑터 코드만 이 repo에서 바꾼다.
- **ThirdParty / Plugins:** 벤더 원본 수정 금지. 연동은 `Assets/Project/Scripts/ThirdPartyAdapters/` 등 Game 쪽 어댑터만 수정한다.
- **Runtime / Editor:** Runtime asmdef(`Monet5379.Framework` 등)는 Editor 전용 asmdef를 **references에 넣지 않는다.** 에디터 툴은 Editor asmdef에만 둔다.

게임 스크립트 asmdef: **`Monet5379.Framework`** (`rootNamespace`: `Monet5379`). Kit game 프로필의 Game 층 역할을 이 repo에서 맡는다.

## 문서

- **베이스 문서 허브:** [docs/studio/README.md](docs/studio/README.md) — Architecture·에디터 체크리스트 목차
- **타이틀 fork 후:** [docs/project/README.md](docs/project/README.md) — GDD·Plan 안내
- **에이전트:** [AGENTS.md](AGENTS.md)
- **Kit (game 프로필):** [unity-studio-kit/docs/game/README.md](../unity-studio-kit/docs/game/README.md) (멀티 루트 기준)
