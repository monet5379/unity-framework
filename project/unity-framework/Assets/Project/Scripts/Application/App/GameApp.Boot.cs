using AddressableLayout.Resource;
using System;
using UnityEngine;

namespace Monet5379
{
    public sealed partial class GameApp
    {
        private static bool _bootPreloaded;
        private static bool _bootPreloadFailed;
        private static bool _bootFallback;
        private static string _bootPreloadError;
        private static Action<string> _bootFailureHandler;

        public static bool IsBootPreloaded => _bootPreloaded;

        public static bool IsBootPreloading => GameBoot.IsPreloading;

        public static LoadOperation BootPreloadOperation => GameBoot.Operation;

        public static bool IsBootPreloadFailed => _bootPreloadFailed;

        public static bool IsBootFallback => _bootFallback;

        public static string BootPreloadError => _bootPreloadError;

        public static bool HasBootFailureHandler => _bootFailureHandler != null;

        public static void SetBootFailureHandler(Action<string> handler)
        {
            _bootFailureHandler = handler;
        }

        public static void PreloadBootIfNeeded(LabelLoadMode mode)
        {
            GameBoot.PreloadIfNeeded(mode);
        }

        public static bool RetryBootPreload()
        {
            if (!_bootPreloadFailed || _bootFallback)
            {
                return _bootPreloaded;
            }

            _bootPreloaded = false;
            _bootPreloadFailed = false;
            _bootPreloadError = null;
            GameBoot.Retry();
            return _bootPreloaded;
        }

        public static void EnterBootFallback()
        {
            if (!_bootPreloadFailed || _bootFallback)
            {
                return;
            }

            _bootFallback = true;
        }

        public static CustomYieldInstruction WaitForBootPreloadSettled()
        {
            return new WaitUntil(() => IsBootPreloaded || IsBootPreloadFailed);
        }

        internal static void RaiseBootPreloadFailed()
        {
            _bootFailureHandler?.Invoke(_bootPreloadError);
        }

        internal static void SetBootPreloadResult(bool succeeded, string errorMessage)
        {
            _bootPreloaded = succeeded;
            _bootPreloadFailed = !succeeded;
            _bootPreloadError = succeeded ? null : errorMessage;
            if (succeeded)
            {
                _bootFallback = false;
            }
        }
    }
}
