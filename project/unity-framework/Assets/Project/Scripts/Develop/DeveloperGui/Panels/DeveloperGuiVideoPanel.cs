using System.Collections.Generic;
using UnityEngine;

namespace Monet5379
{
    public sealed class DeveloperGuiVideoPanel : IDeveloperGuiPanel
    {
        public string Title => "Video";

        public int Order => 2;

        public void Draw(GUIData data)
        {
            GameVideo video = GameSetting.Instance.Video;

#if UNITY_STANDALONE || (UNITY_EDITOR && !UNITY_ANDROID && !UNITY_IOS)
            data.ContentLabel("Resolution: " + video.ResolutionX + "x" + video.ResolutionY);
            data.ContentLabel("ScreenMode: " + video.ScreenMode);

            data.Button("Toggle FullScreen", video.SwitchFullScreen);
            data.Button("Toggle Borderless", video.SwitchBorderless);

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
            data.Button("Toggle VSync", video.SwitchVSync);
#endif

#if UNITY_ANDROID || UNITY_IOS
            data.ContentLabel("TargetFrameRate: " + video.TargetFrameRate);

            List<int> frameRateOptions = video.FrameRateOptions;
            for (int i = 0; i < frameRateOptions.Count; i++)
            {
                int frameRate = frameRateOptions[i];
                string label = frameRate + " FPS";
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
