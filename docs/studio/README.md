# docs/studio — 베이스 문서 허브

이 폴더는 **unity-framework 게임 베이스**의 공통 문서를 둔다. 출시 타이틀 전용 GDD·Plan은 fork 후 [`docs/project/README.md`](../project/README.md)에 둔다. 문서 형식·위키 계약은 Kit [`Documentation.md`](../../unity-studio-kit/docs/game/Documentation.md)를 따르고, 경로·override는 repo [`AGENTS.md`](../../AGENTS.md)가 정본이다.

## 목차

| 문서 | 내용 |
|------|------|
| [architecture/README.md](architecture/README.md) | Architecture 목차 |
| [architecture/Architecture_FrameworkBase.md](architecture/Architecture_FrameworkBase.md) | asmdef·폴더·pin·Utility·오디오·기기 로컬 설정 |
| [architecture/Architecture_GameApp.md](architecture/Architecture_GameApp.md) | 부트·씬 전환·로딩 프리로드·부트 실패 |
| [architecture/Architecture_Localization.md](architecture/Architecture_Localization.md) | JSON 문자열·폰트 라벨·`UILocalizedText` |
| [architecture/Architecture_Inspector.md](architecture/Architecture_Inspector.md) | 인스펙터 attribute stub · catch-all Editor · `[Button]` |
| [architecture/Architecture_DeveloperGui.md](architecture/Architecture_DeveloperGui.md) | Editor·Development Build 디버그 창 · 패널 등록 |

Optimization·Plan·ADR은 베이스 단계에서 필수가 아니다. 구조 변경이 크거나 성능 회귀를 장기 추적할 때만 [`Documentation.md`](../../unity-studio-kit/docs/game/Documentation.md) 결정 트리에 따라 추가한다.

## 경계

| 포함 | 제외 |
|------|------|
| `project/unity-framework/` 공통 씬·`Assets/Project/` 프레임워크 코드 | 타이틀 도메인·GDD·밸런스 |
| manifest pin 정책(숫자는 manifest만) | `com.monet5379.*` 패키지 **구현** (각 패키지 repo) |
| Core UPM 소비·어댑터 배치 | `ThirdParty/` · `Plugins/` 원본 수정 |

베이스 코드를 `com.monet5379.framework-core`로 옮길지는 코어 repo [CorePromotion.md](https://github.com/monet5379/unity-framework-core/blob/main/docs/CorePromotion.md)의 승격 조건으로 판단한다. 기본값은 베이스에 남기는 것이다.

코드와 문서가 다르면 **코드가 이긴다**. 불일치는 Architecture에 맞추거나 「확인 필요」로 남긴다.

## Unity 에디터 체크리스트 (에이전트 비대상)

아래는 Unity 에디터에서 사람이 직접 한다. `.meta`·asmdef·씬 Build Settings 배선은 에이전트가 하지 않는다.

- `Assets/Welcome/` 삭제 (2D 템플릿 잔재, `Unity.2D.Welcome.asmdef` 포함). `ProjectSettings/Packages/com.unity.learn.iet-framework/` 정리 여부 검토
- `Assets/Project/Editor/Scripts/`에 **`Monet5379.Framework.Editor`** asmdef (`includePlatforms: Editor`, `Monet5379.Framework` 참조). 에디터 전용 C#은 여기에 둔다
- `Assets/Project/Tests/`에 테스트를 쓸 때 EditMode/PlayMode asmdef 추가
- **File → Build Settings** 씬 목록: 네 씬 등록·활성 여부와 Play 첫 씬이 `GameSplash`인지 확인. 런타임 전환 순서는 [Architecture_GameApp.md](architecture/Architecture_GameApp.md) 흐름 절을 본다
- Addressables: 부트 `Font_Common` · 지역 `Font_*` 라벨, `Assets/Addressables/Scriptable/FontRoleCatalog.asset` 및 PathMeta 키 `FontRoleCatalog`. 타이포 SO를 쓰면 `LocalizedTextStyleTable` 에셋·PathMeta 등록. 계약은 [Architecture_Localization.md](architecture/Architecture_Localization.md)
- UI 프리팹: 로컬 문자열·폰트는 `UILocalizedText` + 같은 GameObject의 `TextMeshProUGUI` 배선
- (나중에) asmdef 이름을 Kit 표준 `Game` 계열로 바꾸면 `AGENTS.md` override 표도 같이 고친다

## 관련 링크

- Repo 루트: [README.md](../../README.md) · [AGENTS.md](../../AGENTS.md)
- Kit game: [unity-studio-kit/docs/game/README.md](../../unity-studio-kit/docs/game/README.md)
- Assets 폴더 관례: [AssetsLayout.md](../../unity-studio-kit/docs/game/AssetsLayout.md)
