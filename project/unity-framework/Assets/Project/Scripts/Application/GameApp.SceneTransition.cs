using System.Collections;

using ConditionalLog;

using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed partial class GameApp
    {
        public IEnumerator CoFinalizeSceneTransition(SceneTransitionFinalizeRequest request)
        {
            try
            {
                GameLog.Progress(
                    GameLogTags.Scene,
                    "SceneTransitionFinalize::Start. Loading: {0}, Target: {1}",
                    request.LoadingSceneName,
                    request.TargetSceneName);

                Scene loadingScene = SceneManager.GetSceneByName(request.LoadingSceneName);

                if (!loadingScene.isLoaded)
                {
                    GameLog.Warning(
                        GameLogTags.Scene,
                        "SceneTransitionFinalize::Loading scene is not loaded. SceneName: {0}",
                        request.LoadingSceneName);
                }
                else
                {
                    AsyncOperation unloadLoadingSceneAsync = SceneManager.UnloadSceneAsync(request.LoadingSceneName);

                    if (unloadLoadingSceneAsync == null)
                    {
                        GameLog.Warning(
                            GameLogTags.Scene,
                            "SceneTransitionFinalize::UnloadSceneAsync returned null. SceneName: {0}",
                            request.LoadingSceneName);
                    }
                    else
                    {
                        yield return unloadLoadingSceneAsync;
                    }

                    GameLog.Progress(
                        GameLogTags.Scene,
                        "로딩 씬 언로드 완료. 씬 이름: {0}",
                        request.LoadingSceneName);
                }

                yield return Resources.UnloadUnusedAssets();

                SceneTransition.Reset();

                GameLog.Progress(
                    GameLogTags.Scene,
                    "SceneTransitionFinalize::Complete. Target: {0}",
                    request.TargetSceneName);
            }
            finally
            {
                Application.backgroundLoadingPriority = ThreadPriority.Normal;
            }
        }
    }
}
