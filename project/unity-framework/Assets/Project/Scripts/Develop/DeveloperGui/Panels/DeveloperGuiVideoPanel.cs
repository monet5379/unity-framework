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

            data.ContentLabel("Resolution: " + video.ResolutionX + "x" + video.ResolutionY);
            data.ContentLabel("ScreenMode: " + video.ScreenMode);

            data.Button("Toggle FullScreen", video.SwitchFullScreen);
            data.Button("Toggle Borderless", video.SwitchBorderless);
            data.Button("Toggle VSync", video.SwitchVSync);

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
        }
    }
}
