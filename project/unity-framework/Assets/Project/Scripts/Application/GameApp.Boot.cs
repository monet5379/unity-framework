using UnityEngine;

namespace Monet5379
{
    public sealed partial class GameApp
    {
        static bool _bootPreloaded;
        static bool _bootPreloadFailed;

        public static bool IsBootPreloaded => _bootPreloaded;

        public static bool IsBootPreloadFailed => _bootPreloadFailed;

        public static bool IsBootFallback => false;

        public static CustomYieldInstruction WaitForBootPreloadSettled()
        {
            return new WaitUntil(() => IsBootPreloaded || IsBootPreloadFailed);
        }

        static void SetBootPreloadResult(bool succeeded)
        {
            _bootPreloaded = succeeded;
            _bootPreloadFailed = !succeeded;
        }
    }
}
