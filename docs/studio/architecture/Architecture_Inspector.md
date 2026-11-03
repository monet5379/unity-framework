# Architecture: Inspector

## 개요 (Overview)

Odin-compat 인스펙터 attribute · UI Toolkit catch-all · `[Button]` 파이프라인의 **실행 계약 정본**은 UPM repo [unity-framework-core — Architecture_Inspector.md](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Inspector.md)이다. Utility 경계는 동 repo [Architecture_Utility.md](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Utility.md)를 본다.

## 베이스 repo에 남는 것

Localization 전용 Inspector는 JSON 경로가 베이스 Addressables에 묶여 있어 **`Monet5379.Framework`** · **`Monet5379.Framework.Editor`**에 둔다. 상세는 [Architecture_Localization.md](Architecture_Localization.md) §StringTableKey · 변경 가이드 표.

| 구분 | 경로 |
|------|------|
| Runtime | `Assets/Project/Scripts/Inspector/StringTableKeyAttribute.cs` |
| Editor | `Assets/Project/Editor/Scripts/Inspector/StringTableKeyDrawer.cs` · `StringTableKeyDropdown.cs` · `Internal/StringTableKeyCatalog.cs` |

패키지 `com.monet5379.framework-core`를 manifest에 pin하면 catch-all Inspector(`MonoBehaviourInspector` 등)는 **패키지** `Monet5379.Core.Inspector.Editor`에서 제공한다. 베이스 Editor asmdef는 StringTableKey만 추가로 유지하면 된다.

## 관련 문서 (See also)

- [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) — asmdef references · pin
- [Architecture_Localization.md](Architecture_Localization.md) — `[StringTableKey]` · catalog
- [unity-framework-core Architecture_Inspector](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Inspector.md)
- [`docs/studio/architecture/README.md`](README.md)
