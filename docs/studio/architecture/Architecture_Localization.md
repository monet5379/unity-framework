# Architecture: Localization

## 개요 (Overview)

*부트 이후 UI 문자열·지역 폰트·로컬 TMP가 어떤 라벨과 PathMeta로 붙는지 정리한다.*

부트 resident 폰트는 `Font_Common`만이다. `StringUI` · `StringDialogue`는 Addressables `JSON` 라벨 프리로드가 끝난 뒤 `GameJsonData`로 읽고, `FontRoleCatalog`와 선택 `LocalizedTextStyleTable`은 PathMeta로 로드한다. 지역 `Font_*`는 언어 전환 때 on-demand로 적재한다. 호출 시점(`GameBoot.Apply`)은 [Architecture_GameApp.md](Architecture_GameApp.md)를 본다.

## 구조도 (Structure)

*부트 적재·PathMeta SO·`UILocalizedText` binding·언어 전환을 한눈에 본다. `Apply` 호출 시점은 [Architecture_GameApp.md](Architecture_GameApp.md)가 정본이다.*

### 부트·데이터 적재

```mermaid
flowchart TD
  BL["GameBoot.BootLabels<br/>JSON · Scriptable · Font_Common"]
  BL --> GRP["AddressableLabelGroupManager<br/>BootGroupId 로드"]
  GRP --> APPLY["GameBoot.Apply"]

  APPLY --> GJ["GameJsonData.Load<br/>StringUI · StringDialogue"]
  APPLY --> REG["RegisterLocalizedTextAssetsFromLayout"]

  GJ --> SRC["AddressableJsonSheetSource"]
  SRC --> RM["ResourcesManager.LoadResourceByName<br/>sync hit-only"]

  REG --> CAT["PathMeta FontRoleCatalog"]
  REG --> STY["PathMeta LocalizedTextStyleTable<br/>(있을 때)"]
```

### UILocalizedText·언어 전환

```mermaid
flowchart TB
  subgraph ULT["UILocalizedText → TextMeshProUGUI"]
    direction TB
    C["Content binding<br/>StringKey · 런타임 · 스프라이트 접두"]
    F["Font binding<br/>FontRoleCatalog · FontUsageRole"]
    T["Typography binding<br/>LocalizedTextUsage · StyleTable"]
  end

  GJ2["GameJsonData"] --> C
  CAT2["FontRoleCatalog"] --> F
  IDS["LocalizedTextFontCatalogLanguageIds"] --> F
  FLL["Font_* 라벨 on-demand<br/>FontLanguageLabelLoader"] --> F
  STY2["LocalizedTextStyleTable"] --> T

  SET["GameLanguage.SetLanguage"] --> EVT["GAME_LANGUAGE_CHANGED"]
  EVT --> ULT
  SET --> ALIGN["FontLanguageLabelLoader<br/>CoAlignGameLanguage 등"]
  ALIGN --> FLL
  GS["GameSetting.Language"] --> ULT
```

## 책임과 경계 (Responsibilities & Boundaries)

*문자열 시트·폰트 라벨·TMP 바인딩의 소유 범위를 구분한다.*

### 포함 범위 (In Scope)

- `GameJsonData`와 `AddressableJsonSheetSource`의 시트 등록·조회 (`StringData` 행)
- `AddressableLabels`의 `Font.*` · `GetFontLabel`
- `FontLanguageLabelLoader`의 언어별 폰트 라벨 acquire·release
- `UILocalizedText`와 `LocalizedTextContentBinding` · `LocalizedTextFontBinding` · `LocalizedTextTypographyBinding`
- `LocalizedTextFontCatalogLanguageIds` (`LanguageNames` → catalog 언어 id)
- PathMeta 키 `FontRoleCatalog` · `LocalizedTextStyleTable`과 `ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout`
- 프리팹 `StringKey` 선택: `[StringTableKey]` · `StringTableKeyCatalog` · Editor drawer (`Assets/Addressables/JSON/`의 `StringUI.json` · `StringDialogue.json` 키 목록)

### 제외 범위 (Out of Scope)

- 부트 그룹을 언제 로드하고 `Apply`를 언제 호출하는지 → [Architecture_GameApp.md](Architecture_GameApp.md)
- `GameLanguage`의 PlayerPrefs 저장·`GameSetting.Initialize` → [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md)
- `com.monet5379.fixed-data` · `com.monet5379.tmp-font-pipeline` **구현** (패키지 repo). 여기서는 pin·호출만
- 범용 TMP helper `UITextEx`의 위치 (FrameworkBase). 프리팹 로컬라이즈는 이 문서의 `UILocalizedText`를 우선한다
- 타이틀 카피·번역 본문·지역 라벨 목록의 구체 값 (에셋·코드가 정본)
- 인스펙터 공통 attribute·catch-all Editor 배선 → [Architecture_Inspector.md](Architecture_Inspector.md)

## 주요 타입과 관계 (Key Types & Relationships)

*로컬 문자열과 폰트에 쓰이는 타입만 적는다.*

```text
GameBoot.Apply
├── GameJsonData.Load
│     └── AddressableJsonSheetSource
│           └── ResourcesManager.LoadResourceByName<TextAsset>   sync hit-only
│                 └── StringData ([Preserve] 행)
└── ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout
      ├── PathMeta FontRoleCatalog
      └── PathMeta LocalizedTextStyleTable (있을 때)

UILocalizedText (partial: Editor OnValidate · AutoSetting)
├── LocalizedTextContentBinding     [StringTableKey] StringKey · ReloadFromTable(FindStringClone)
├── LocalizedTextFontBinding        FontUsageRole · ApplyFontFromPipeline · UseCustomLanguage label hold
└── LocalizedTextTypographyBinding  LocalizedTextUsage · CustomAdditionalFontSize · OverrideFontSize( owner )

RefreshForLanguage(displayLanguage)
  1. Font binding Apply        (TMP font 교체 전 text 비움)
  2. Typography binding Apply
  3. Content ReloadFromTable
  4. Content WriteTo

GameLanguage.SetLanguage → GAME_LANGUAGE_CHANGED
└── UILocalizedText (XBehaviour 구독, _ignoreLanguageChangedEvent로 차단 가능)
```

| 식별자 | 역할 |
|--------|------|
| `GameJsonData` | `com.monet5379.fixed-data`의 `JsonDataManager`로 `StringUI` · `StringDialogue` 시트를 등록·로드한다. `TryGetString` · `FindStringClone`으로 UI·대사 문자열을 조회한다. 시트 본문은 `AddressableJsonSheetSource`가 `ResourcesManager.LoadResourceByName<TextAsset>`(sync hit-only)로 읽는다 |
| `StringData` | JSON 행 타입. `[Preserve]`로 stripping을 막는다. `GetString(LanguageNames)`가 언어별 컬럼을 반환한다 |
| `AddressableLabels` | `Font.*`는 지역별 폰트 묶음. `GetFontLabel(languageNameToken)`으로 `LanguageNames.ToString()` → Addressables 라벨. 부트 상수 `JSON` · `Scriptable` · `Font_Common`의 로드 시점은 GameApp |
| `FontLanguageLabelLoader` | 게임·커스텀 언어용 폰트 라벨의 sync/async 적재·해제. `GetLabel`은 `GetFontLabel(language.ToString())`. `CoAlignGameLanguage` 등으로 언어 전환 시 게임 언어 라벨 ref를 정렬한다. `LocalizedTextFontBinding`의 `UseCustomLanguage`는 `OnEnabled`/`OnDisabled`에서 acquire·release |
| `LocalizedTextFontCatalogLanguageIds` | `LanguageNames` → `FontRoleCatalog` 조회 id (`KO`, `EN`, `SC`, …). `None`·미지원은 `null` |
| `UILocalizedText` | TMP UI 한 컴포넌트. 직렬화 binding 세 필드와 같은 GameObject의 `TextMeshProUGUI`. `RefreshIfLanguageChanged`는 `GameSetting.Language`와 `_lastAppliedLanguage`를 비교한다. `OverrideFontSize` · `SetRuntimeText` · `SetSpritePrefix` 등은 Content/Typography를 경유한다 |
| `LocalizedTextContentBinding` | `StringKey`로 `GameJsonData.FindStringClone`. 런타임 `_content`·스프라이트 접두 `_spriteContent`를 `WriteTo`에서 우선순위 합성한다. 키·런타임·스프라이트가 모두 비면 `ResetText` |
| `LocalizedTextFontBinding` | `ScriptableDataManager.FontRoleCatalog`에서 `PipelineRole`(`FontUsageRole`) 폰트를 가져온다. `ApplyFontFromPipeline`이 false면 폰트를 바꾸지 않는다 |
| `LocalizedTextStyleTable` | (선택) PathMeta `LocalizedTextStyleTable` 키로 부트 후 로드. `LocalizedTextTypographyBinding`의 `LocalizedTextUsage` → 크기·Bold/Italic |
| `StringTableKeyAttribute` | `LocalizedTextContentBinding.StringKey`에 붙는 마커. Editor `StringTableKeyDrawer`가 `StringTableKeyCatalog` 키 목록 드롭다운을 연다 |
| `ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout` | PathMeta 키 `FontRoleCatalog` · (있을 때) `LocalizedTextStyleTable`을 `ResourcesManager.LoadResource`로 적재. `SoundAsset` 등록은 FrameworkBase |

## 흐름 (Flow)

*부트 Apply 이후와 언어 전환 때의 적재·갱신 순서이다. Apply를 호출하는 씬 전환은 GameApp이 정본이다.*

### 런타임 흐름 (Runtime Flow)

```text
1. GameBoot 그룹 로드 (GameApp)
   BootLabels: JSON · Scriptable · Font_Common
2. Apply 성공
   → GameJsonData.Load (StringUI · StringDialogue)
   → RegisterLocalizedTextAssetsFromLayout (FontRoleCatalog · 있을 때 LocalizedTextStyleTable)
3. OnEnabled / 언어 변경
   UILocalizedText: Font binding OnEnabled(커스텀 언어 라벨) → RefreshIfLanguageChanged
4. RefreshForLanguage
   Font → Typography → Content ReloadFromTable → WriteTo
5. 언어 변경 (전역)
   GameLanguage.SetLanguage → GAME_LANGUAGE_CHANGED
   지역 Font_* 는 FontLanguageLabelLoader(CoAlignGameLanguage 등)가 on-demand로 정렬
```

- 부트 resident는 `Font_Common`만이다. 지역별 `Font_*`는 `AddressableLabels.GetFontLabel` · `FontLanguageLabelLoader`로 적재한다.
- `GameLanguage.SetLanguage`는 `GAME_LANGUAGE_CHANGED`만 보낸다. 전역 폰트 라벨 정렬은 타이틀·로더 호출(`CoAlignGameLanguage` 등)이 담당한다.
- 시트 본문 읽기는 **`ResourcesManager.LoadResourceByName` sync hit-only**이다. 부트 전·Addressables miss에서 조회하지 않는다.
- Font binding `Apply`는 폰트 asset을 바꾸기 전에 TMP `text`를 비운다. 언어 갱신은 **폰트 → 타이포 → 문자열** 순서로 맞춘다.

### 에디터 흐름 (Editor Flow)

```text
1. StringTableKeyCatalog
   AssetDatabase로 StringUI.json · StringDialogue.json의 Key 필드를 읽어 정렬 목록을 만든다 (런타임 GameJsonData와 별 경로, edit-time 전용).
2. [StringTableKey] 필드
   StringTableKeyDrawer / StringTableKeyDropdown으로 키를 고른다. 목록에 없는 기존 값은 "(None)" 아래에 유지 표시한다.
3. UILocalizedText OnValidate
   Font · Typography binding의 enum 백업 문자열(PipelineRoleString, TextUsageString 등)을 검증한다.
4. AutoSetting (에디터 유틸)
   StringKey 공백 제거, enum 백업 문자열 동기화.
```

## 불변조건과 주의점 (Invariants & Gotchas)

*문자열·폰트 계약을 깨면 로컬 UI가 빈 글자이거나 폰트 라벨이 남는다.*

- **JSON 시트:** Addressables `JSON` 라벨 프리로드가 끝난 뒤(`GameBoot.Apply`)에만 `GameJsonData.Load`를 호출한다. 행 타입은 `StringData`이며 `[Preserve]`로 stripping을 막는다. 시트 본문 읽기는 **`ResourcesManager.LoadResourceByName` sync hit-only** — 부트 전·Addressables miss에서 조회하지 않는다.
- **로컬 UI 문자열·폰트:** 부트 resident는 `Font_Common`만(`BootLabels`). 지역별 `Font_*` 라벨은 `AddressableLabels.GetFontLabel` · `FontLanguageLabelLoader`로 on-demand 적재한다. `FontRoleCatalog`는 Scriptable 부트 적재 뒤 PathMeta로 sync 로드한다. catalog 폰트 조회는 `LocalizedTextFontCatalogLanguageIds.ToCatalogId`를 거친다. `GameLanguage.SetLanguage`는 `GAME_LANGUAGE_CHANGED`만 보낸다 — 전역 폰트 라벨 정렬은 타이틀·로더 호출(`CoAlignGameLanguage` 등)이 담당한다. `UILocalizedText`는 표시 언어(`GameSetting.Language`) 기준으로 `RefreshForLanguage`를 탄다.
- **갱신 순서:** `RefreshForLanguage`에서 Font binding이 TMP 텍스트를 비운 뒤 폰트를 바꾸므로, Content `ReloadFromTable`/`WriteTo`는 Font·Typography **이후**에 실행한다.
- **Addressables 경로:** Scriptable Config는 `Addressables/Scriptable/Config/`, JSON 표·스트링은 `Addressables/JSON/` (폴더 계약 전문은 FrameworkBase). `FontRoleCatalog.asset`의 PathMeta 키는 `FontRoleCatalog`이다. StringTableKey catalog는 동일 JSON 경로의 `StringUI.json` · `StringDialogue.json`을 Editor에서 직접 읽는다.
- **프리팹:** 로컬 문자열·폰트는 `UILocalizedText`와 같은 GameObject의 `TextMeshProUGUI`를 쓴다. `StringKey`는 `[StringTableKey]` 드롭다운으로 고르고, 런타임 전용 카피는 `SetRuntimeText` 등 API로 넣는다.

## 변경 가이드 (Change Guidelines)

*문자열·폰트·로컬 TMP를 수정할 때 확인할 경로이다.*

| 변경 | 확인 |
|------|------|
| JSON 스트링 시트 | `Data/Json/` · manifest `com.monet5379.fixed-data` pin · `StringUI` / `StringDialogue` PathMeta · 부트 `JSON` 라벨 · `StringData` · 호출 시점은 GameApp `Apply` |
| StringKey 인스펙터 | `Inspector/StringTableKeyAttribute.cs` · `Editor/Scripts/Inspector/StringTableKeyCatalog.cs` · drawer/dropdown · JSON `Assets/Addressables/JSON/StringUI.json` · `StringDialogue.json` |
| 로컬 UI TMP | `UI/Localized/` · `UILocalizedText` · binding 세 클래스 · manifest `com.monet5379.tmp-font-pipeline` pin · PathMeta `FontRoleCatalog` · (선택) `LocalizedTextStyleTable` |
| 언어별 폰트 Addressables | `Resource/AddressableLabels.cs` · `FontLanguageLabelLoader` · `LocalizedTextFontCatalogLanguageIds` · Addressables `Font_*` 라벨 그룹 · 부트 `Font_Common` |
| 언어 변경 이벤트 | `GameLanguage.SetLanguage` · `GAME_LANGUAGE_CHANGED` · `UILocalizedText` 구독 · `_ignoreLanguageChangedEvent` |

구조·계약이 바뀌면 이 파일 해당 절만 갱신한다. 부트 그룹에 라벨을 넣거나 빼는 일은 [Architecture_GameApp.md](Architecture_GameApp.md) 변경 가이드를 같이 본다.

## 관련 문서 (See also)

- [Architecture_GameApp.md](Architecture_GameApp.md) — `BootLabels`와 `Apply` 호출 순서
- [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) — Addressables 폴더 경로·`GameSetting`·`UITextEx`
- [Architecture_Inspector.md](Architecture_Inspector.md) — 인스펙터 attribute·Editor asmdef
- [`docs/studio/README.md`](../README.md) — 폰트 라벨·`UILocalizedText` 에디터 체크리스트
- Kit [`AssetsLayout.md`](../../../unity-studio-kit/docs/game/AssetsLayout.md)
