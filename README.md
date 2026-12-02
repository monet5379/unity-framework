# unity-framework

> 새 Unity 게임을 바로 시작할 수 있게 만든 **게임 베이스 프로젝트**. 부트 · 씬 전환 · Addressables 프리로드 · 로컬라이즈 · 오디오 · 기기 설정 · 개발자 GUI를 갖추고 있습니다.

![Unity](https://img.shields.io/badge/Unity-6000.6.6f1-black)

## 왜 만들었나

진행하던 게임 프로젝트에서 매번 다시 만들던 공통 기능을 떼어 내, **다른 프로젝트에 바로 적용할 수 있는 베이스**로 만들었습니다. 옮기는 김에 기존 코드에서 미숙했던 부분(씬 전환 순서, 부트 실패 처리, 게임 코드와의 결합)도 다시 설계했습니다.

새 타이틀은 이 저장소를 fork하거나 구조를 복제해서 시작합니다. 여러 프로젝트에서 공유할 만큼 안정된 기능은 별도 UPM 패키지로 분리했습니다.

## 들어 있는 것

| 기능 | 하는 일 | 대표 타입 |
|------|---------|-----------|
| **부트 · 씬 전환** | Splash → Loading → Title → Main. 로딩 씬을 Additive로 겹쳐 페이드와 프리로드를 처리 | `GameApp` `SceneTransition` `FadeSceneLoader` |
| **Addressables 프리로드** | 부트 라벨 그룹 로드, 대상 씬별 라벨 프리로드, 진행률 표시 | `GameBoot` `GameLoadingPreloadOrchestrator` |
| **로컬라이즈** | JSON 문자열 시트, 언어별 폰트 라벨 on-demand 적재, TMP 갱신 | `GameJsonData` `FontLanguageLabelLoader` `GameLocalizationSource` |
| **오디오** | BGM · 앰비언스 · SFX 재생, 크로스페이드 | `AudioManager` `AudioCrossFader` |
| **기기 설정** | 언어 · 오디오 · 비디오 설정 저장. 데스크톱(해상도 · 전체화면 · VSync)과 모바일(목표 FPS) 분리 | `GameSetting` `GamePrefs` `GameVideo` |
| **개발자 GUI** | F1로 여는 디버그 창. 언어 · 오디오 · 비디오 · 씬 · 부트 상태 패널 | `DeveloperGuiHost` `IDeveloperGuiPanel` |

## 패키지 구성

공유 기능은 각자 저장소에 있는 UPM 패키지로 설치합니다. 버전은 [`manifest.json`](project/unity-framework/Packages/manifest.json)에서 git 태그로 고정합니다.

| 패키지 | 역할 |
|--------|------|
| [framework-core](https://github.com/monet5379/unity-framework-core) | Inspector attribute · Utility · 전역 이벤트 버스 · 로컬라이즈 UI |
| [addressable-layout](https://github.com/monet5379/unity-addressable) | 파일명 Lookup · 라벨 preload · 캐시 소유권 |
| [fixed-data](https://github.com/monet5379/unity-fixed-data) | JSON 시트 · ScriptableObject 고정 데이터 로드 |
| [save-layout](https://github.com/monet5379/unity-save-layout) | 슬롯 · Side · Meta 세이브 레이아웃 |
| [tmp-font-pipeline](https://github.com/monet5379/unity-tmp-font) | 로컬라이즈 문자 추출 · Static atlas · 폰트 워밍업 |
| [conditional-log](https://github.com/monet5379/unity-conditional-log) | 에디터 전용 레벨 · 태그 필터 로그 |

```text
Monet5379.Framework (이 프로젝트, asmdef 하나)
        │ 참조만 함 (패키지는 이 프로젝트를 모름)
        ▼
framework-core · addressable-layout · fixed-data · tmp-font-pipeline · conditional-log
```

## 부트 흐름

```text
GameSplash (첫 씬)
  → GameApp 생성 · 기기 설정 로드 · PathMeta 로드 (부트 프리로드는 미룸)
  → GameLoading을 Additive로 겹침 + 페이드 인
      · 부트 라벨 그룹(JSON · Scriptable · Font_Common) 비동기 로드  ── 진행률 0 ~ 0.8
      · 성공 시 문자열 시트 · 폰트 카탈로그 등록
      · 대상 씬 라벨 프리로드                                      ── 진행률 0.8 ~ 1
  → GameTitle을 Additive로 열고 활성 씬 전환 → 로딩 씬 언로드 + 페이드 아웃
GameApp.GoTo(Main)
  → 같은 경로. 부트가 끝났으면 부트 단계는 건너뜀
```

## 설계에서 신경 쓴 점

**1. 로딩 씬은 Single로 바꾸지 않고 Additive로 겹침**
이전 씬 언로드, 부트 완료, 프리로드 완료를 모두 기다린 뒤에 대상 씬을 엽니다. 그래서 첫 프레임에 리소스가 없어 생기는 빈 화면이나 동기 로드 스파이크가 없습니다. Play를 `GameSplash`가 아닌 씬에서 시작하면 같은 프레임에 동기 부트로 처리해 어떤 씬에서든 바로 테스트할 수 있습니다.

**2. 부트 실패는 훅만 제공**
베이스는 실패 상태와 `SetBootFailureHandler` · `RetryBootPreload` · `EnterBootFallback`만 제공합니다. 실패 패널, 재시도 횟수, 제한 모드 범위는 타이틀마다 다르므로 타이틀이 정합니다. 핸들러가 없으면 오류를 남기고 진행합니다.

**3. 패키지와 베이스의 경계**
패키지로 옮기는 기본값은 **옮기지 않음**입니다. 두 프로젝트 이상에서 같은 코드를 손으로 맞춘 적이 있고, 게임 의존을 싸게 끊을 수 있고, API가 안정적일 때만 옮깁니다. 예를 들어 이벤트 버스는 키를 제네릭으로 바꿔 패키지로 옮겼고, 게임별 `GlobalEventType` enum과 얇은 facade만 여기에 남겼습니다. DOTween · LeanPool에 의존하는 코드(오디오, 페이드)는 베이스에 둡니다.

**4. 개발자 GUI는 릴리스에서 아예 생성하지 않음**
Editor · Development Build에서만 코드로 생성하고 씬에는 두지 않습니다. 타이틀은 `[BeforeSceneLoad]`에 자기 패널을 등록하기만 하면 되고, 베이스 코드는 고치지 않습니다.

## 시작하기

1. 이 저장소를 clone하거나 fork합니다.
2. Unity Hub에서 **`project/unity-framework/`** 폴더를 엽니다 (Unity 6000.6.6f1).
3. `Assets/Project/Scenes/GameSplash.unity`에서 Play합니다. **F1**로 개발자 GUI를 엽니다.

## 사용할 때 주의할 점

- **패키지 버전은 `manifest.json`에서만** 올립니다. 패키지 코드는 이 저장소에서 고치지 않고 각 패키지 저장소에서 고칩니다.
- **문자열 시트와 폰트 카탈로그는 부트가 끝난 뒤에만** 읽을 수 있습니다. Addressables 캐시에 있는 것만 동기로 읽기 때문에, 부트 전에 조회하면 비어 있습니다.
- **언어를 바꾸면 폰트 → 타이포그래피 → 문자열 순서로** 갱신합니다. 지역 폰트(`Font_*`)는 언어를 바꿀 때 필요한 것만 로드합니다.
- **기기 설정과 세이브는 분리**되어 있습니다. 설정은 `PlayerPrefs`(`GamePrefs`), 게임 진행은 save-layout을 씁니다.
- **`Assets/Plugins/`는 수정하지 않습니다.** 서드파티 연동은 `Assets/Project/Scripts/ThirdPartyAdapters/`에 둡니다.

## Third-party

- DOTween (Demigiant) — `Assets/Plugins/Demigiant`
- Lean Pool · Lean Common (Carlos Wilkes) — `Assets/Plugins/CW`
- Noto Sans 폰트 (SIL Open Font License) — `Assets/Project/Content/Font`

각 에셋의 라이선스는 해당 폴더와 배포처를 따릅니다.

## 개발 방식

설계 결정과 리뷰는 직접 하고, 구현의 일부는 AI 코딩 에이전트(Claude Code · Cursor)와 함께 진행했습니다. 에이전트 작업 규칙은 [AGENTS.md](AGENTS.md)에 있습니다.
