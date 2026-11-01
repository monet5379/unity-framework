using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Monet5379
{
    public sealed class GameLoadingScene : MonoBehaviour, IGameSceneEntry
    {
        public Slider LoadingSlider;

        private GameLoadingPreloadOrchestrator _preloadOrchestrator;

        private void Awake()
        {
            _preloadOrchestrator = GetComponent<GameLoadingPreloadOrchestrator>();
            if (_preloadOrchestrator == null)
            {
                _preloadOrchestrator = GetComponentInChildren<GameLoadingPreloadOrchestrator>(true);
            }

            if (LoadingSlider == null)
            {
                LoadingSlider = FindLoadingSliderInScene();
            }

            if (_preloadOrchestrator != null)
            {
                _preloadOrchestrator.ProgressChanged += RefreshLoadingSlider;
                RefreshLoadingSlider(_preloadOrchestrator.Progress);
            }
        }

        private void OnDestroy()
        {
            if (_preloadOrchestrator != null)
            {
                _preloadOrchestrator.ProgressChanged -= RefreshLoadingSlider;
            }
        }

        public void OnEnter()
        {
            string target = SceneFlow.TargetSceneName;
            if (string.IsNullOrEmpty(target))
            {
                Debug.LogError("[Monet5379.Framework] GameLoading entered without TargetSceneName.");
                return;
            }

            RefreshLoadingSlider(0f);
            RunScenePreload(target);
        }

        private void RunScenePreload(string targetSceneName)
        {
            if (_preloadOrchestrator != null)
            {
                _preloadOrchestrator.Run(targetSceneName);
                return;
            }

            Scene loadingScene = gameObject.scene;
            GameObject[] roots = loadingScene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                MonoBehaviour[] behaviours = roots[r].GetComponentsInChildren<MonoBehaviour>(true);
                for (int i = 0; i < behaviours.Length; i++)
                {
                    if (behaviours[i] is IScenePreload preload)
                    {
                        preload.Run(targetSceneName);
                        return;
                    }
                }
            }
        }

        private Slider FindLoadingSliderInScene()
        {
            GameObject[] roots = gameObject.scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                Slider slider = roots[i].GetComponentInChildren<Slider>(true);
                if (slider != null)
                {
                    return slider;
                }
            }

            return null;
        }

        private void RefreshLoadingSlider(float progress)
        {
            if (LoadingSlider != null)
            {
                LoadingSlider.value = progress;
            }
        }
    }
}