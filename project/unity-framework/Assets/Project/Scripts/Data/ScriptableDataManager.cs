using System.Collections.Generic;

namespace Monet5379
{
    public class ScriptableDataManager : Singleton<ScriptableDataManager>
    {
        private readonly Dictionary<SoundNames, SoundAsset> _sounds = new();

        public void RegisterSound(SoundAsset asset)
        {
            if (asset == null || asset.Name == SoundNames.None)
            {
                return;
            }

            _sounds[asset.Name] = asset;
        }

        public void ClearSounds()
        {
            _sounds.Clear();
        }

        public SoundAsset FindSound(SoundNames key)
        {
            return _sounds.TryGetValue(key, out SoundAsset asset) ? asset : null;
        }
    }
}
