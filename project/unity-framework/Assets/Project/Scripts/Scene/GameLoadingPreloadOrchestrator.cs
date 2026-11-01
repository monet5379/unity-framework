using AddressableLayout.Resource;
using ConditionalLog;
using System;
using System.Collections;
using UnityEngine;

namespace Monet5379
{
    public sealed class GameLoadingPreloadOrchestrator : MonoBehaviour, IScenePreload
    {
        private const float BootProgressEnd = 0.80f;

        public bool IsSettled { get; private set; }

        public bool IsRunning { get; private set; }

        public float Progress { get; private set; }

        public event Action<float> ProgressChanged;

        public void Run(string targetSceneName)
        {
            if (IsRunning)
            {
                return;
            }

            IsSettled = false;
            StartCoroutine(CoRun(targetSceneName));
        }

        private void OnDestroy()
        {
            LoadOperation operation = GameApp.BootPreloadOperation;
            if (operation != null)
            {
                operation.ProgressChanged -= OnBootProgress;
            }
        }

        private IEnumerator CoRun(string targetSceneName)
        {
            IsRunning = true;
            SetProgress(0f);
            yield return null;

            yield return CoBoot();

            if (GameApp.IsBootFallback)
            {
                SetProgress(1f);
                IsRunning = false;
                IsSettled = true;
                yield break;
            }

            string[] labels = ResolveLabels(targetSceneName);
            try
            {
                if (labels != null && labels.Length > 0)
                {
                    GameLog.Progress(GameLogTags.Resource, "로딩 프리로드 시작. 대상: {0}", targetSceneName);
                    for (int i = 0; i < labels.Length; i++)
                    {
                        string label = labels[i];
                        if (string.IsNullOrEmpty(label))
                        {
                            continue;
                        }

                        ResourcesManager.PreloadTypeLabels(label);
                        SetProgress(Mathf.Lerp(BootProgressEnd, 1f, (float)(i + 1) / labels.Length));
                    }
                }
                else
                {
                    SetProgress(1f);
                }
            }
            catch (Exception ex)
            {
                GameLog.Error("로딩 프리로드 실패. 대상: {0}, {1}", targetSceneName, ex.Message);
                SetProgress(1f);
            }

            IsRunning = false;
            IsSettled = true;
        }

        private IEnumerator CoBoot()
        {
            if (GameApp.IsBootPreloaded || GameApp.IsBootFallback)
            {
                SetProgress(BootProgressEnd);
                yield break;
            }

            if (!GameApp.IsBootPreloading)
            {
                GameApp.PreloadBootIfNeeded(LabelLoadMode.Async);
            }

            LoadOperation operation = GameApp.BootPreloadOperation;
            if (operation != null)
            {
                operation.ProgressChanged += OnBootProgress;
                OnBootProgress(operation.Progress);
                if (!operation.IsDone)
                {
                    yield return operation;
                }

                operation.ProgressChanged -= OnBootProgress;
                GameBoot.Apply(operation);
            }

            if (!GameApp.IsBootPreloaded && !GameApp.IsBootFallback)
            {
                yield return GameApp.WaitForBootPreloadSettled();
            }

            if (GameApp.IsBootPreloadFailed && !GameApp.IsBootFallback && GameApp.HasBootFailureHandler)
            {
                yield return new WaitUntil(
                    () => GameApp.IsBootPreloaded
                        || GameApp.IsBootFallback
                        || !GameApp.HasBootFailureHandler);
            }

            if (!GameApp.IsBootFallback)
            {
                SetProgress(Mathf.Max(Progress, BootProgressEnd));
            }
        }

        private void OnBootProgress(float progress)
        {
            SetProgress(Mathf.Lerp(0f, BootProgressEnd, Mathf.Clamp01(progress)));
        }

        private void SetProgress(float progress)
        {
            Progress = Mathf.Clamp01(progress);
            ProgressChanged?.Invoke(Progress);
        }

        private static string[] ResolveLabels(string targetSceneName)
        {
            return GameLoadingPreloadLabels.Resolve(targetSceneName);
        }
    }
}
