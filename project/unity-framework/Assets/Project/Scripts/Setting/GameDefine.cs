namespace Monet5379
{
    public class GameDefine
    {
        public static bool IS_DEVELOPMENT_BUILD => UnityEngine.Debug.isDebugBuild;

        public static bool IS_EDITOR_OR_DEVELOPMENT_BUILD
        {
            get
            {
#if UNITY_EDITOR
                return true;
#else
                return UnityEngine.Debug.isDebugBuild;
#endif
            }
        }

        public const float DEFAULT_SCREEN_WIDTH = 1920;
        public const float DEFAULT_SCREEN_HEIGHT = 1080;

        public const bool DEFAULT_GAME_OPTION_VIDEO_FULL_SCREEN = true;
        public const bool DEFAULT_GAME_OPTION_VIDEO_BORDERLESS = false;
        public const bool DEFAULT_GAME_OPTION_VIDEO_V_SYNC = true;
        public const int DEFAULT_GAME_OPTION_VIDEO_TARGET_FRAME_RATE = 60;

        public const float DEFAULT_FADE_IN_UI = 0.3f;
        public const float DEFAULT_FADE_IN_START_DELAY = 0.1f;

        public const float INPUT_WAIT_TIME = 0.3f;
    }
}