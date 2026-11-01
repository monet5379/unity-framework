using ConditionalLog;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public static class SceneTransition
    {
        private static bool _isChanging;

        public static bool IsChanging => _isChanging;

        public static void Begin(string previousSceneName, string targetSceneName)
        {
            if (_isChanging || GameApp.Instance == null)
            {
                return;
            }

            SceneFlow.SetTransition(previousSceneName, targetSceneName);
            _isChanging = true;
            GameApp.Instance.StartCoroutine(CoChangeSceneImpl(previousSceneName, targetSceneName));
        }

        public static void CompleteFailure()
        {
            Application.backgroundLoadingPriority = ThreadPriority.Normal;
            Reset();
        }

        public static void Reset()
        {
            _isChanging = false;
            SceneFlow.ClearTarget();
        }

        private static IEnumerator CoChangeSceneImpl(string previousSceneName, string targetSceneName)
        {
            yield return null;

            Application.backgroundLoadingPriority = ThreadPriority.High;

            GameLog.Progress(GameLogTags.Scene, "로딩 씬을 불러옵니다.");

            AsyncOperation loadSceneOp = SceneManager.LoadSceneAsync(GameSceneNames.Loading, LoadSceneMode.Additive);

            while (!loadSceneOp.isDone)
            {
                yield return null;
            }

            GameLog.Progress(GameLogTags.Scene, "로딩 씬을 활성화합니다.");

            Scene loadingScene = SceneManager.GetSceneByName(GameSceneNames.Loading);
            if (loadingScene.isLoaded)
            {
                SceneManager.SetActiveScene(loadingScene);
            }
            else
            {
                GameLog.Error("로딩 씬을 활성화할 수 없습니다. 씬이 제대로 로드되지 않았습니다: {0}", GameSceneNames.Loading);
                CompleteFailure();
                yield break;
            }

            ISceneLoader sceneLoader = Object.FindAnyObjectByType<ISceneLoader>();
            if (sceneLoader == null)
            {
                GameLog.Error("ISceneLoader를 구현하는 객체를 찾을 수 없습니다.");
                CompleteFailure();
                yield break;
            }

            GameLog.Progress(GameLogTags.Scene, "{0} 씬을 SceneLoader를 통해 불러옵니다.", targetSceneName);
            yield return sceneLoader.Load(previousSceneName, targetSceneName);
        }
    }
}