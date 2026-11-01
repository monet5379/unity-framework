using System.Collections.Generic;
using UnityEngine;

namespace Monet5379
{
    [CreateAssetMenu(fileName = "Sound", menuName = "Monet5379/Scriptable/Sound")]
    public class SoundAsset : ScriptableObject
    {
        public enum MinimumProgressType
        {
            None,
            Rate,
            Seconds,
        }

        public SoundNames Name;

        public float VolumeScale = 1f;

        public int MaxPlayCount = 1;

        public float MinTimeToPlay = 0.02f;

        public MinimumProgressType MinProgressType = MinimumProgressType.Rate;

        public float MinProgressRateToPlayNext = 0.3f;

        public float MinProgressSecondsToPlayNext;

        public bool UseCheckDistance;

        public List<AudioClip> SoundClips = new();
    }
}
