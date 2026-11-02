using AddressableLayout.Resource;
using FixedData.Json;
using UnityEngine;

namespace Monet5379
{
    public sealed class AddressableJsonSheetSource : IJsonSheetSource
    {
        public bool TryGetJson(string sheetFileName, out string jsonText)
        {
            jsonText = null;
            TextAsset asset = ResourcesManager.LoadResourceByName<TextAsset>(sheetFileName);
            if (asset == null)
            {
                return false;
            }

            jsonText = asset.text;
            return true;
        }
    }
}
