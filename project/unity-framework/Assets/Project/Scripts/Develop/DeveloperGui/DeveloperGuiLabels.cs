using UnityEngine;

namespace Monet5379
{
    internal static class DeveloperGuiLabels
    {
        public const string WindowTitle = "개발자 GUI";
        public const string NoPanelsRegistered = "등록된 패널이 없습니다.";

        public const string TabLanguage = "언어";
        public const string TabAudio = "오디오";
        public const string TabVideo = "영상";
        public const string TabScene = "씬";
        public const string TabBoot = "부트";

        public static string LanguageCurrent(LanguageNames language)
        {
            return "현재: " + LanguageNativeName(language);
        }

        public const string LanguageSwitchNext = "다음 언어로 전환";

        public const string AudioMaster = "마스터";
        public const string AudioMusic = "배경음";
        public const string AudioAmbience = "앰비언스";
        public const string AudioSfx = "효과음";
        public const string AudioMuteMusic = "배경음 음소거";
        public const string AudioMuteSfx = "효과음 음소거";
        public const string AudioDefaults = "기본값";

        public static string VideoResolution(int x, int y) => $"해상도: {x}x{y}";

        public static string VideoScreenMode(FullScreenMode mode) =>
            "화면 모드: " + ScreenModeName(mode);

        public const string VideoToggleFullScreen = "전체 화면 전환";
        public const string VideoToggleBorderless = "테두리 없음 전환";
        public const string VideoToggleVSync = "VSync 전환";
        public static string VideoTargetFrameRate(int frameRate) => $"목표 프레임: {frameRate}";
        public static string VideoFrameRateOption(int frameRate) => $"{frameRate} FPS";

        public static string SceneActive(string sceneName) => "활성 씬: " + sceneName;

        public static string SceneTransition(bool isChanging) =>
            "전환 중: " + YesNo(isChanging);

        public const string SceneGoToTitle = "타이틀로 이동";
        public const string SceneGoToMain = "메인으로 이동";

        public static string BootPreloaded(bool value) => "부트 사전로드 완료: " + YesNo(value);
        public static string BootPreloading(bool value) => "부트 사전로드 중: " + YesNo(value);
        public static string BootPreloadFailed(bool value) => "부트 사전로드 실패: " + YesNo(value);
        public static string BootFallback(bool value) => "부트 폴백: " + YesNo(value);
        public static string BootError(string error) => "오류: " + error;
        public const string BootFlushPrefs = "설정 저장";

        public static string YesNo(bool value) => value ? "예" : "아니오";

        public static string LanguageNativeName(LanguageNames language)
        {
            switch (language)
            {
                case LanguageNames.English:
                    return "English";
                case LanguageNames.Korean:
                    return "한국어";
                case LanguageNames.SimplifiedChinese:
                    return "简体中文";
                case LanguageNames.TraditionalChinese:
                    return "繁體中文";
                case LanguageNames.French:
                    return "Français";
                case LanguageNames.German:
                    return "Deutsch";
                case LanguageNames.Italian:
                    return "Italiano";
                case LanguageNames.Spanish:
                    return "Español";
                case LanguageNames.Japanese:
                    return "日本語";
                default:
                    return language.ToString();
            }
        }

        private static string ScreenModeName(FullScreenMode mode)
        {
            switch (mode)
            {
                case FullScreenMode.ExclusiveFullScreen:
                    return "독점 전체 화면";
                case FullScreenMode.FullScreenWindow:
                    return "전체 화면 창";
                case FullScreenMode.MaximizedWindow:
                    return "최대화 창";
                case FullScreenMode.Windowed:
                    return "창 모드";
                default:
                    return mode.ToString();
            }
        }
    }
}
