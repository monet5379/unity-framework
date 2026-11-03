# docs/studio/architecture

unity-framework 베이스의 **현재** 구조·경계·흐름·불변조건이다. 형식·골격은 Kit [Documentation.md](../../../unity-studio-kit/docs/game/Documentation.md) Architecture 작성 규약을 따른다. 출시 타이틀 기능 문서는 fork 후 `docs/project/`에 둔다.

## 목차

| 문서 | 내용 |
|------|------|
| [Architecture_FrameworkBase.md](Architecture_FrameworkBase.md) | asmdef·폴더 맵·pin·네임스페이스·Utility·오디오·기기 로컬 설정 |
| [Architecture_GameApp.md](Architecture_GameApp.md) | 부트·씬 전환·로딩 프리로드·부트 실패 |
| [Architecture_Localization.md](Architecture_Localization.md) | JSON 문자열 시트·폰트 라벨·`UILocalizedText` |
| [Architecture_Inspector.md](Architecture_Inspector.md) | Odin-compat 인스펙터 attribute · UI Toolkit catch-all · `[Button]` |

오디오·`GamePrefs`·`GameSetting`은 FrameworkBase에 둔다. Editor 전용 Inspector 파이프라인은 Inspector 문서가 정본이다. 에디터에서 사람이 하는 배선은 [docs/studio/README.md](../README.md) 체크리스트를 본다.

## 관련 링크

- [docs/studio/README.md](../README.md)
- [AGENTS.md](../../../AGENTS.md)
- [README.md](../../../README.md)
