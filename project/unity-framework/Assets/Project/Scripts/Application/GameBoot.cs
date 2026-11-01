using AddressableLayout.Resource;
using UnityEngine;

namespace Monet5379
{
    public static class GameBoot
    {
        public static void Run()
        {
            PathManager.Load();
            ResourcesManager.PreloadTypeLabels(AddressableLabels.Boot);
        }

        public static bool TryRun(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                Run();
                return true;
            }
            catch (System.Exception ex)
            {
                errorMessage = ex.Message;
                Debug.LogWarning($"[Monet5379.Framework] Boot preload failed: {ex}");
                return false;
            }
        }
    }
}
