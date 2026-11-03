# Architecture: Inspector (베이스 잔여)

## 개요 (Overview)

*베이스 repo에 남는 Inspector 코드가 없을 때, 패키지 asmdef와 manifest pin만 정리한다.*

공통 Inspector attribute·catch-all Editor는 **`com.monet5379.framework-core`**가 정본이다 ([Architecture_Inspector.md](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Inspector.md)).

`[StringTableKey]` · `StringTableKeyDrawer` · `StringTableKeyCatalog`는 **`Monet5379.Core.Localization`** / **`Monet5379.Core.Localization.Editor`**로 옮겼다. JSON 키 catalog 기본 경로와 binding 계약은 [framework-core Architecture_Localization](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Localization.md) · [Architecture_Localization.md](Architecture_Localization.md)를 본다.

## asmdef

| asmdef | 역할 |
|--------|------|
| `Monet5379.Framework` | Runtime. `Monet5379.Core.Inspector` · `Monet5379.Core.Localization` 등 패키지 참조 |
| `Monet5379.Framework.Editor` | `Monet5379.Framework`만 참조. StringTableKey Editor 스크립트는 패키지에 있음 |

패키지 pin 시 **`Monet5379.Core.Inspector.Editor`**가 `[Button]` drawer·catch-all을 제공한다. 베이스 Editor asmdef는 타이틀 전용 Inspector만 추가하면 된다.

## 관련 문서 (See also)

- [Architecture_Localization.md](Architecture_Localization.md) — 부트·JSON·`GameLocalizationSource`
- [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) — asmdef 트리
