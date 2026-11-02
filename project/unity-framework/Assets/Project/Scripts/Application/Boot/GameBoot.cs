using AddressableLayout.Resource;
using ConditionalLog;
using System.Collections;
using UnityEngine;

namespace Monet5379
{
    public static class GameBoot
    {
        public const string BootGroupId = "Boot";

        private static readonly string[] BootLabels =
        {
            AddressableLabels.Json,
            AddressableLabels.Scriptable,
            AddressableLabels.Font.Common,
        };

        private static LoadOperation _operation;

        public static bool IsPreloading =>
            _operation != null && !GameApp.IsBootPreloaded && !GameApp.IsBootPreloadFailed;

        public static LoadOperation Operation => _operation;

        public static void LoadPaths()
        {
            PathManager.Load();
        }

        public static void PreloadIfNeeded(LabelLoadMode mode)
        {
            if (GameApp.IsBootPreloaded || GameApp.IsBootPreloadFailed || _operation != null)
            {
                return;
            }

            LoadPaths();
            LoadRequest request = new LoadRequest(BootGroupId, BootLabels, mode)
            {
                KeepResident = true,
            };

            GameLog.Progress(GameLogTags.Resource, "[PreloadBoot] 부트 그룹 적재를 시작합니다. mode={0}", mode);
            _operation = AddressableLabelGroupManager.Shared.LoadGroup(request);
            if (_operation.IsDone)
            {
                Apply(_operation);
                return;
            }

            if (GameApp.Instance != null)
            {
                GameApp.Instance.StartCoroutine(CoWait(_operation));
            }
        }

        public static void Retry()
        {
            AddressableLabelGroupManager.Shared.Release(BootGroupId, force: true);
            _operation = null;
            GameLog.Progress(GameLogTags.Resource, "[PreloadBoot] 부트 프리로드를 다시 시도합니다.");
            PreloadIfNeeded(LabelLoadMode.Async);
        }

        public static void Apply(LoadOperation operation)
        {
            if (operation == null || operation != _operation || !operation.IsDone)
            {
                return;
            }

            if (GameApp.IsBootPreloaded || GameApp.IsBootPreloadFailed || GameApp.IsBootFallback)
            {
                return;
            }

            if (operation.HasFailed)
            {
                string message = operation.Error != null ? operation.Error.Message : "boot preload failed";
                GameLog.Error("[PreloadBoot] 부트 프리로드 실패: {0}", message);
                GameApp.SetBootPreloadResult(false, message);
                return;
            }

            GameLog.Progress(
                GameLogTags.Resource,
                "[PreloadBoot] 부트 그룹 적재 완료. labels={0} totalAssets={1}",
                operation.Labels.Count,
                operation.TotalAssetCount);

            if (!GameJsonData.Load())
            {
                GameLog.Error("[PreloadBoot] JSON 데이터 로드 실패");
                GameApp.SetBootPreloadResult(false, "json data load failed");
                return;
            }

            ScriptableDataManager.Instance.RegisterLocalizedTextAssetsFromLayout();

            GameApp.SetBootPreloadResult(true, null);
        }

        private static IEnumerator CoWait(LoadOperation operation)
        {
            if (!operation.IsDone)
            {
                yield return operation;
            }

            Apply(operation);
        }
    }
}
