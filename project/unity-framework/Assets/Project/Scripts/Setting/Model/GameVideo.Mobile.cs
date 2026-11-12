#if UNITY_ANDROID || UNITY_IOS
using System.Collections.Generic;
using UnityEngine;

namespace Monet5379
{
    public partial class GameVideo
    {
        public int TargetFrameRate { get; private set; }

        public List<int> FrameRateOptions { get; } = new();

        partial void LoadPlatform()
        {
            BuildFrameRateOptions();
            LoadTargetFrameRate();
        }

        partial void ResetPlatform()
        {
            ResetTargetFrameRate();
        }

        partial void ApplyPlatformFrameRate()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFrameRate;
        }

        public void SetTargetFrameRate(int frameRate)
        {
            if (!FrameRateOptions.Contains(frameRate))
            {
                return;
            }

            TargetFrameRate = frameRate;
            GamePrefs.SetInt(GamePrefTypes.OPTION_TARGET_FRAME_RATE, TargetFrameRate);
            ApplyFrameRate();
        }

        public void ResetTargetFrameRate()
        {
            TargetFrameRate = GameDefine.DEFAULT_GAME_OPTION_VIDEO_TARGET_FRAME_RATE;
            if (!FrameRateOptions.Contains(TargetFrameRate) && FrameRateOptions.Count > 0)
            {
                TargetFrameRate = FrameRateOptions[FrameRateOptions.Count - 1];
            }

            GamePrefs.SetInt(GamePrefTypes.OPTION_TARGET_FRAME_RATE, TargetFrameRate);
            ApplyFrameRate();
        }

        private void BuildFrameRateOptions()
        {
            FrameRateOptions.Clear();

            int deviceMax = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
            if (deviceMax <= 0)
            {
                deviceMax = GameDefine.DEFAULT_GAME_OPTION_VIDEO_TARGET_FRAME_RATE;
            }

            foreach (int rate in new[] { 30, 60, deviceMax })
            {
                if (rate > 0 && rate <= deviceMax && !FrameRateOptions.Contains(rate))
                {
                    FrameRateOptions.Add(rate);
                }
            }

            FrameRateOptions.Sort();
        }

        private void LoadTargetFrameRate()
        {
            int saved = GamePrefs.GetInt(
                GamePrefTypes.OPTION_TARGET_FRAME_RATE,
                GameDefine.DEFAULT_GAME_OPTION_VIDEO_TARGET_FRAME_RATE);

            if (FrameRateOptions.Contains(saved))
            {
                TargetFrameRate = saved;
                return;
            }

            TargetFrameRate = GameDefine.DEFAULT_GAME_OPTION_VIDEO_TARGET_FRAME_RATE;
            if (!FrameRateOptions.Contains(TargetFrameRate) && FrameRateOptions.Count > 0)
            {
                TargetFrameRate = FrameRateOptions[FrameRateOptions.Count - 1];
            }
        }
    }
}
#endif
