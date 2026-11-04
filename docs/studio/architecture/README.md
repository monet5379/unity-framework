# docs/studio/architecture

unity-framework 베이스의 **현재** 구조·경계·흐름·불변조건이다. 형식·골격은 Kit [Documentation.md](../../../unity-studio-kit/docs/game/Documentation.md) Architecture 작성 규약을 따른다. 출시 타이틀 기능 문서는 fork 후 `docs/project/`에 둔다.

## 목차

| 문서 | 내용 |
|------|------|
| [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) | asmdef·폴더 맵·pin·네임스페이스·패키지 Utility 소비·오디오·기기 로컬 설정 |
| [Architecture_GameApp.md](Architecture_GameApp.md) | 부트·씬 전환·로딩 프리로드·부트 실패 |
| [Architecture_Localization.md](Architecture_Localization.md) | JSON 문자열 시트·폰트 라벨·`UILocalizedText` |
| [Architecture_Inspector.md](Architecture_Inspector.md) | 베이스 StringTableKey · [framework-core Inspector 정본](https://github.com/monet5379/unity-framework-core/blob/main/docs/architecture/Architecture_Inspector.md) 링크 |
| [Architecture_DeveloperGui.md](Architecture_DeveloperGui.md) | Editor·Development Build IMGUI 디버그 창 · 패널 등록 |

오디오·`GamePrefs`·`GameSetting`은 FrameworkBase에 둔다. Developer GUI는 [Architecture_DeveloperGui.md](Architecture_DeveloperGui.md)가 정본이다. Odin-compat catch-all·장르 중립 Utility는 `com.monet5379.framework-core` UPM 문서가 정본이다. 에디터에서 사람이 하는 배선은 [docs/studio/README.md](../README.md) 체크리스트를 본다.

## 관련 링크

- [docs/studio/README.md](../README.md)
- [AGENTS.md](../../../AGENTS.md)
- [README.md](../../../README.md)
