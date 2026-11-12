using System.Collections.Generic;
using UnityEngine;

namespace Monet5379
{
    public sealed class DeveloperGuiVideoPanel : IDeveloperGuiPanel
    {
        public string Title => DeveloperGuiLabels.TabVideo;

        public int Order => 2;

        public void Draw(GUIData data)
        {
            GameVideo video = GameSetting.Instance.Video;

#if UNITY_STANDALONE || (UNITY_EDITOR && !UNITY_ANDROID && !UNITY_IOS)
            data.ContentLabel(DeveloperGuiLabels.VideoResolution(video.ResolutionX, video.ResolutionY));
            data.ContentLabel(DeveloperGuiLabels.VideoScreenMode(video.ScreenMode));

            data.Button(DeveloperGuiLabels.VideoToggleFullScreen, video.SwitchFullScreen);
            data.Button(DeveloperGuiLabels.VideoToggleBorderless, video.SwitchBorderless);

            List<Vector2Int> resolutions = video.Resolutions;
            for (int i = 0; i < resolutions.Count; i++)
            {
                int index = i;
                Vector2Int resolution = resolutions[i];
                string label = resolution.x + "x" + resolution.y;
                if (i == video.CurrentResolutionIndex)
                {
                    label += " *";
                }

                data.Button(label, () => video.SetResolution(index));
            }
#endif

#if !(UNITY_ANDROID || UNITY_IOS)
            data.Button(DeveloperGuiLabels.VideoToggleVSync, video.SwitchVSync);
#endif

#if UNITY_ANDROID || UNITY_IOS
            data.ContentLabel(DeveloperGuiLabels.VideoTargetFrameRate(video.TargetFrameRate));

            List<int> frameRateOptions = video.FrameRateOptions;
            for (int i = 0; i < frameRateOptions.Count; i++)
            {
                int frameRate = frameRateOptions[i];
                string label = DeveloperGuiLabels.VideoFrameRateOption(frameRate);
                if (frameRate == video.TargetFrameRate)
                {
                    label += " *";
                }

                data.Button(label, () => video.SetTargetFrameRate(frameRate));
            }
#endif
        }
    }
}
