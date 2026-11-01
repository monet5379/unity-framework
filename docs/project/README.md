# docs/project — 타이틀 문서 자리

이 폴더는 **출시 타이틀** 전용 GDD·Plan·기능 Architecture를 두는 자리다. **unity-framework 베이스** 단계에서는 본문 문서를 두지 않고, fork·구조 복제 후 타이틀 repo에서 채운다. 문서 형식·위키 계약은 Kit [`Documentation.md`](../../unity-studio-kit/docs/game/Documentation.md)를 따르고, fork 후 경로·override는 **그 repo** [`AGENTS.md`](../../AGENTS.md) 표를 정본으로 한다.

## 현재 상태 (베이스)

| 항목 | 베이스 repo |
|------|-------------|
| GDD | 없음 — fork 후 `gdd/` 등 타이틀이 정한 prefix 아래 |
| Plan · Refactoring | 없음 — fork 후 `plan/` |
| 타이틀 `Architecture_*` | 없음 — fork 후 `architecture/` (베이스는 [`docs/studio/`](../studio/README.md)) |
| 티켓 · ADR · Optimization | 타이틀 작업이 생길 때만 — 종류·결정 트리는 Kit Documentation |

베이스 공통(부트 씬·`Monet5379.Framework`·Addressables 경로 등)은 [`docs/studio/README.md`](../studio/README.md)만 본다.

## fork 후 채울 것

1. 타이틀 repo의 `AGENTS.md` override 표에 GDD·설계 정본·Issue tracker·문서 하위 경로를 적는다.
2. 이 `docs/project/` 아래에 Kit 관례대로 목차 README와 본편을 둔다. 예: `architecture/Architecture_<Feature>.md`, `plan/`, `gdd/`(prefix는 타이틀), 필요 시 `optimization/` · `investigations/` · `adr/`.
3. 타이틀 전용 Cursor 규칙은 (선택) `.cursor/rules/<title>/`에 두고, **Kit 저장소는 수정하지 않는다.**

문서 종류·어디에 쓸지·Architecture 골격은 Kit에만 정본이 있다. 여기에 결정 트리나 위키 계약 전문을 복사하지 않는다.

## 경계

| 포함 (fork 후) | 제외 (베이스에 남김) |
|----------------|----------------------|
| 게임 도메인·밸런스·콘텐츠 GDD | `docs/studio/` 베이스 Architecture |
| 타이틀 Plan·티켓 | manifest pin·공통 UPM 소비 정책 |
| 타이틀 기능 `Architecture_*` | `com.monet5379.*` 패키지 구현 문서 |

## 관련 링크

- Repo 루트: [README.md](../../README.md) · [AGENTS.md](../../AGENTS.md)
- 베이스 문서: [docs/studio/README.md](../studio/README.md)
- Kit game: [unity-studio-kit/docs/game/README.md](../../unity-studio-kit/docs/game/README.md)
