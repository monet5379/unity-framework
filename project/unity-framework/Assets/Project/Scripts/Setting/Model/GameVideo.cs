using UnityEngine;

namespace Monet5379
{
    public partial class GameVideo
    {
        public bool UseVSync;

        public const int MAX_FPS = 120;

        partial void LoadPlatform();
        partial void ResetPlatform();
        partial void ApplyPlatformFrameRate();

        public void Load()
        {
            LoadVSync();
            LoadPlatform();
            ApplyFrameRate();
        }

        private void LoadVSync()
        {
            UseVSync = GamePrefs.GetBool(GamePrefTypes.OPTION_USE_VSYNC, GameDefine.DEFAULT_GAME_OPTION_VIDEO_V_SYNC);
        }

        public void ResetVSync()
        {
            UseVSync = GameDefine.DEFAULT_GAME_OPTION_VIDEO_V_SYNC;
            GamePrefs.SetBool(GamePrefTypes.OPTION_USE_VSYNC, UseVSync);
            ApplyFrameRate();
        }

        public void SwitchVSync()
        {
            UseVSync = !UseVSync;
            GamePrefs.SetBool(GamePrefTypes.OPTION_USE_VSYNC, UseVSync);
            ApplyFrameRate();
        }

        private void ApplyFrameRate()
        {
            QualitySettings.vSyncCount = UseVSync ? 1 : 0;
            Application.targetFrameRate = UseVSync ? -1 : MAX_FPS;
            ApplyPlatformFrameRate();
        }

        public void SetDefaultValues()
        {
            ResetPlatform();
            ResetVSync();
        }
    }
}
