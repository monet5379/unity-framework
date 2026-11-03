namespace Monet5379
{
    public static class SoundAssetEx
    {
        public static bool IsValid(this SoundAsset asset)
        {
            if (asset == null)
            {
                return false;
            }

            return asset.Name != SoundNames.None;
        }
    }
}
