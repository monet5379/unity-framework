# Architecture: Localization

## 개요 (Overview)

*부트 이후 UI 문자열·지역 폰트·로컬 TMP가 어떤 라벨과 PathMeta로 붙는지 정리한다.*

부트 resident 폰트는 `Font_Common`만이다. `StringUI` · `StringDialogue`는 Addressables `JSON` 라벨 프리로드가 끝난 뒤 `GameJsonData`로 읽고, `FontRoleCatalog`와 선택 `LocalizedTextStyleTable`은 PathMeta로 로드한다. 지역 `Font_*`는 언어 전환 때 on-demand로 적재한다. 호출 시점(`GameBoot.Apply`)은 [Architecture_GameApp.md](Architecture_GameApp.md)를 본다.

## 책임과 경계 (Responsibilities & Boundaries)

*문자열 시트·폰트 라벨·TMP 바인딩의 소유 범위를 구분한다.*

### 포함 범위 (In Scope)

- `GameJsonData`와 `AddressableJsonSheetSource`의 시트 등록·조회
- `AddressableLabels`의 `Font.*` · `GetFontLabel`
- `FontLanguageLabelLoader`의 언어별 폰트 라벨 acquire·release
- `UILocalizedText`와 Content·Font·Typography·Layout binding
- PathMeta 키 `FontRoleCatalog` · `LocalizedTextStyleTable`과 `ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout`

### 제외 범위 (Out of Scope)

- 부트 그룹을 언제 로드하고 `Apply`를 언제 호출하는지 → [Architecture_GameApp.md](Architecture_GameApp.md)
- `GameLanguage`의 PlayerPrefs 저장·`GameSetting.Initialize` → [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md)
- `com.monet5379.fixed-data` · `com.monet5379.tmp-font-pipeline` **구현** (패키지 repo). 여기서는 pin·호출만
- 범용 TMP helper `UITextEx`의 위치 (FrameworkBase). 프리팹 로컬라이즈는 이 문서의 `UILocalizedText`를 우선한다
- 타이틀 카피·번역 본문·지역 라벨 목록의 구체 값 (에셋·코드가 정본)

## 주요 타입과 관계 (Key Types & Relationships)

*로컬 문자열과 폰트에 쓰이는 타입만 적는다.*

```text
GameBoot.Apply
├── GameJsonData.Load
│     └── AddressableJsonSheetSource
│           └── ResourcesManager.LoadResourceByName<TextAsset>   sync hit-only
└── ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout
      ├── PathMeta FontRoleCatalog
      └── PathMeta LocalizedTextStyleTable (있을 때)

UILocalizedText
├── Content binding          StringKey · 런타임 텍스트
├── Font binding             FontRoleCatalog · FontLanguageLabelLoader
├── Typography binding       LocalizedTextStyleTable · LocalizedTextUsage
└── Layout binding           preferred size

GameLanguage.SetLanguage → GAME_LANGUAGE_CHANGED
└── UILocalizedText (XBehaviour 구독, _ignoreLanguageChangedEvent로 차단 가능)
```

| 식별자 | 역할 |
|--------|------|
| `GameJsonData` | `com.monet5379.fixed-data`의 `JsonDataManager`로 `StringUI` · `StringDialogue` 시트를 등록·로드한다. `TryGetString` · `FindStringClone`으로 UI·대사 문자열을 조회한다. 시트 본문은 `AddressableJsonSheetSource`가 `ResourcesManager.LoadResourceByName<TextAsset>`(sync hit-only)로 읽는다 |
| `AddressableLabels` | `Font.*`는 지역별 폰트 묶음. `GetFontLabel(languageNameToken)`으로 `LanguageNames` 문자열 토큰 → Addressables 라벨. 부트 상수 `JSON` · `Scriptable` · `Font_Common`의 로드 시점은 GameApp |
| `FontLanguageLabelLoader` | 게임·커스텀 언어용 폰트 라벨의 sync/async 적재·해제. `CoAlignGameLanguage` 등으로 언어 전환 시 라벨 ref를 정렬한다. `LocalizedTextFontBinding`의 커스텀 언어는 `OnEnabled`/`OnDisabled`에서 acquire·release |
| `UILocalizedText` | TMP UI 한 컴포넌트. Content·Font·Typography·Layout binding으로 StringKey·`FontRoleCatalog`·스타일 SO·preferred size를 갱신한다. `XBehaviour`로 `GAME_LANGUAGE_CHANGED` 구독(`_ignoreLanguageChangedEvent`로 차단 가능). 런타임 텍스트·스프라이트 접두는 Content binding |
| `LocalizedTextStyleTable` | (선택) PathMeta `LocalizedTextStyleTable` 키로 부트 후 로드. `LocalizedTextTypographyBinding`의 `LocalizedTextUsage` → 크기·Bold/Italic |
| `ScriptableDataManager.RegisterLocalizedTextAssetsFromLayout` | PathMeta 키 `FontRoleCatalog` · (있을 때) `LocalizedTextStyleTable`을 `ResourcesManager.LoadResource`로 적재. `SoundAsset` 등록은 FrameworkBase |

## 흐름 (Flow)

*부트 Apply 이후와 언어 전환 때의 적재 순서이다. Apply를 호출하는 씬 전환은 GameApp이 정본이다.*

### 런타임 흐름 (Runtime Flow)

```text
1. GameBoot 그룹 로드 (GameApp)
   BootLabels: JSON · Scriptable · Font_Common
2. Apply 성공
   → GameJsonData.Load (StringUI · StringDialogue)
   → RegisterLocalizedTextAssetsFromLayout (FontRoleCatalog · 있을 때 LocalizedTextStyleTable)
3. 표시
   UILocalizedText가 GameSetting.Language 기준으로 catalog·JSON을 적용
4. 언어 변경
   GameLanguage.SetLanguage → GAME_LANGUAGE_CHANGED
   지역 Font_* 는 FontLanguageLabelLoader가 on-demand로 정렬
```

- 부트 resident는 `Font_Common`만이다. 지역별 `Font_*`는 `AddressableLabels.GetFontLabel` · `FontLanguageLabelLoader`로 적재한다.
- `GameLanguage.SetLanguage`는 `GAME_LANGUAGE_CHANGED`만 보낸다. 전역 폰트 라벨 정렬은 타이틀·로더 호출(`CoAlignGameLanguage` 등)이 담당한다.
- 시트 본문 읽기는 **`ResourcesManager.LoadResourceByName` sync hit-only**이다. 부트 전·Addressables miss에서 조회하지 않는다.

## 불변조건과 주의점 (Invariants & Gotchas)

*문자열·폰트 계약을 깨면 로컬 UI가 빈 글자이거나 폰트 라벨이 남는다.*

- **JSON 시트:** Addressables `JSON` 라벨 프리로드가 끝난 뒤(`GameBoot.Apply`)에만 `GameJsonData.Load`를 호출한다. 행 타입(`StringData` 등)은 `[Preserve]`로 stripping을 막는다. 시트 본문 읽기는 **`ResourcesManager.LoadResourceByName` sync hit-only** — 부트 전·Addressables miss에서 조회하지 않는다.
- **로컬 UI 문자열·폰트:** 부트 resident는 `Font_Common`만(`BootLabels`). 지역별 `Font_*` 라벨은 `AddressableLabels.GetFontLabel` · `FontLanguageLabelLoader`로 on-demand 적재한다. `FontRoleCatalog`는 Scriptable 부트 적재 뒤 PathMeta로 sync 로드한다. `GameLanguage.SetLanguage`는 `GAME_LANGUAGE_CHANGED`만 보낸다 — 전역 폰트 라벨 정렬은 타이틀·로더 호출(`CoAlignGameLanguage` 등)이 담당한다. `UILocalizedText`는 표시 언어(`GameSetting.Language`) 기준으로 catalog·JSON을 다시 적용한다.
- **Addressables 경로:** Scriptable Config는 `Addressables/Scriptable/Config/`, JSON 표·스트링은 `Addressables/JSON/` (폴더 계약 전문은 FrameworkBase). `FontRoleCatalog.asset`의 PathMeta 키는 `FontRoleCatalog`이다.
- **프리팹:** 로컬 문자열·폰트는 `UILocalizedText`와 같은 GameObject의 `TextMeshProUGUI`를 쓴다.

## 변경 가이드 (Change Guidelines)

*문자열·폰트·로컬 TMP를 수정할 때 확인할 경로이다.*

| 변경 | 확인 |
|------|------|
| JSON 스트링 시트 | `Data/Json/` · manifest `com.monet5379.fixed-data` pin · `StringUI` / `StringDialogue` PathMeta · 부트 `JSON` 라벨 · 호출 시점은 GameApp `Apply` |
| 로컬 UI TMP | `UI/Localized/` · `UILocalizedText` · manifest `com.monet5379.tmp-font-pipeline` pin · PathMeta `FontRoleCatalog` · (선택) `LocalizedTextStyleTable` |
| 언어별 폰트 Addressables | `Resource/AddressableLabels.cs` · `FontLanguageLabelLoader` · Addressables `Font_*` 라벨 그룹 · 부트 `Font_Common` |
| 언어 변경 이벤트 | `GameLanguage.SetLanguage` · `GAME_LANGUAGE_CHANGED` · `UILocalizedText` 구독 |

구조·계약이 바뀌면 이 파일 해당 절만 갱신한다. 부트 그룹에 라벨을 넣거나 빼는 일은 [Architecture_GameApp.md](Architecture_GameApp.md) 변경 가이드를 같이 본다.

## 관련 문서 (See also)

- [Architecture_GameApp.md](Architecture_GameApp.md) — `BootLabels`와 `Apply` 호출 순서
- [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) — Addressables 폴더 경로·`GameSetting`·`UITextEx`
- [`docs/studio/README.md`](../README.md) — 폰트 라벨·`UILocalizedText` 에디터 체크리스트
- Kit [`AssetsLayout.md`](../../../unity-studio-kit/docs/game/AssetsLayout.md)
