using UnityEngine;

namespace Monet5379
{
    public sealed class DeveloperGuiAudioPanel : IDeveloperGuiPanel
    {
        public string Title => "Audio";

        public int Order => 1;

        public void Draw(GUIData data)
        {
            GameAudio audio = GameSetting.Instance.Audio;

            data.TitleLabel("Master");
            float master = GUILayout.HorizontalSlider(audio.MasterVolume, 0f, 1f);
            if (!Mathf.Approximately(master, audio.MasterVolume))
            {
                audio.MasterVolume = master;
            }

            data.TitleLabel("Music");
            float music = GUILayout.HorizontalSlider(audio.MusicVolume, 0f, 1f);
            if (!Mathf.Approximately(music, audio.MusicVolume))
            {
                audio.MusicVolume = music;
            }

            data.TitleLabel("Ambience");
            float ambience = GUILayout.HorizontalSlider(audio.AmbienceVolume, 0f, 1f);
            if (!Mathf.Approximately(ambience, audio.AmbienceVolume))
            {
                audio.AmbienceVolume = ambience;
            }

            data.TitleLabel("SFX");
            float sfx = GUILayout.HorizontalSlider(audio.SFXVolume, 0f, 1f);
            if (!Mathf.Approximately(sfx, audio.SFXVolume))
            {
                audio.SFXVolume = sfx;
            }

            data.TitleLabel("Mute Music");
            bool muteMusic = data.ToggleButton(audio.MuteMusic);
            if (muteMusic != audio.MuteMusic)
            {
                audio.MuteMusic = muteMusic;
            }

            data.TitleLabel("Mute SFX");
            bool muteSfx = data.ToggleButton(audio.MuteSFX);
            if (muteSfx != audio.MuteSFX)
            {
                audio.MuteSFX = muteSfx;
            }

            data.Button("Defaults", audio.SetDefaultValues);
        }
    }
}
