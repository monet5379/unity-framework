using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed class GameLoadingScene : MonoBehaviour, IGameSceneEntry
    {
        public void OnEnter()
        {
            string target = SceneFlow.TargetSceneName;
            if (string.IsNullOrEmpty(target))
            {
                Debug.LogError("[Monet5379.Framework] GameLoading entered without TargetSceneName.");
                return;
            }

            RunScenePreload(target);
        }

        void RunScenePreload(string targetSceneName)
        {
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
    }
}
