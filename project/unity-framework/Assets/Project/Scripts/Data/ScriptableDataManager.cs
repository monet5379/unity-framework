using AddressableLayout.Resource;
using System.Collections.Generic;
using TmpFontPipeline;
using UnityEngine;

namespace Monet5379
{
    public class ScriptableDataManager : Singleton<ScriptableDataManager>
    {
        private readonly Dictionary<SoundNames, SoundAsset> _sounds = new();

        FontRoleCatalog _fontRoleCatalog;
        LocalizedTextStyleTable _localizedTextStyleTable;

        public FontRoleCatalog FontRoleCatalog => _fontRoleCatalog;

        public LocalizedTextStyleTable LocalizedTextStyleTable => _localizedTextStyleTable;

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

        public void RegisterFontRoleCatalog(FontRoleCatalog catalog)
        {
            _fontRoleCatalog = catalog;
        }

        public void RegisterLocalizedTextStyleTable(LocalizedTextStyleTable table)
        {
            _localizedTextStyleTable = table;
        }

        /// <summary>
        /// PathMeta에 등록된 FontRoleCatalog·LocalizedTextStyleTable을 부트 Scriptable 적재 이후 로드한다.
        /// </summary>
        public void RegisterLocalizedTextAssetsFromLayout()
        {
            string catalogPath = PathManager.FindAssetPath("FontRoleCatalog");
            if (!string.IsNullOrEmpty(catalogPath))
            {
                FontRoleCatalog catalog = ResourcesManager.LoadResource<FontRoleCatalog>(catalogPath);
                RegisterFontRoleCatalog(catalog);
            }

            string stylePath = PathManager.FindAssetPath("LocalizedTextStyleTable");
            if (!string.IsNullOrEmpty(stylePath))
            {
                LocalizedTextStyleTable table = ResourcesManager.LoadResource<LocalizedTextStyleTable>(stylePath);
                RegisterLocalizedTextStyleTable(table);
            }
        }

        public SoundAsset FindSound(SoundNames key)
        {
            return _sounds.TryGetValue(key, out SoundAsset asset) ? asset : null;
        }
    }
}
