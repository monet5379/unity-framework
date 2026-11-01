using AddressableLayout.Resource;
using ConditionalLog;
using System;
using System.Collections;
using UnityEngine;

namespace Monet5379
{
    public sealed class GameLoadingPreloadOrchestrator : MonoBehaviour, IScenePreload
    {
        [Serializable]
        public struct TargetLabels
        {
            public string TargetSceneName;
            public string[] Labels;
        }

        [SerializeField] private TargetLabels[] _targets;
        [SerializeField] private string[] _fallbackLabels;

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

        private IEnumerator CoRun(string targetSceneName)
        {
            IsRunning = true;
            SetProgress(0f);
            yield return null;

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
                        SetProgress((float)(i + 1) / labels.Length);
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

        private void SetProgress(float progress)
        {
            Progress = Mathf.Clamp01(progress);
            ProgressChanged?.Invoke(Progress);
        }

        private string[] ResolveLabels(string targetSceneName)
        {
            if (_targets != null)
            {
                for (int i = 0; i < _targets.Length; i++)
                {
                    if (_targets[i].TargetSceneName == targetSceneName)
                    {
                        return _targets[i].Labels;
                    }
                }
            }

            return _fallbackLabels;
        }
    }
}