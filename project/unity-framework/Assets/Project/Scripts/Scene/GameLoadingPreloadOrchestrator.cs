using System;
using System.Collections;

using AddressableLayout.Resource;
using ConditionalLog;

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

        [SerializeField] TargetLabels[] _targets;
        [SerializeField] string[] _fallbackLabels;

        public bool IsSettled { get; private set; }

        public bool IsRunning { get; private set; }

        public void Run(string targetSceneName)
        {
            if (IsRunning)
            {
                return;
            }

            IsSettled = false;
            StartCoroutine(CoRun(targetSceneName));
        }

        IEnumerator CoRun(string targetSceneName)
        {
            IsRunning = true;
            yield return null;

            string[] labels = ResolveLabels(targetSceneName);
            try
            {
                if (labels != null && labels.Length > 0)
                {
                    GameLog.Progress(GameLogTags.Resource, "로딩 프리로드 시작. 대상: {0}", targetSceneName);
                    ResourcesManager.PreloadTypeLabels(labels);
                }
            }
            catch (Exception ex)
            {
                GameLog.Error("로딩 프리로드 실패. 대상: {0}, {1}", targetSceneName, ex.Message);
            }

            IsRunning = false;
            IsSettled = true;
        }

        string[] ResolveLabels(string targetSceneName)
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
