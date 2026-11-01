using AddressableLayout.Resource;
using ConditionalLog;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public class FadeSceneLoader : ISceneLoader
    {
        public UICanvasGroupFader Fader;
        public float FadeInDuration;
        public float FadeOutDuration;
        public float FadeDelayTime;

        public class WaitForFadeIn : CustomYieldInstruction
        {
            private bool _keepWaiting = true;

            public override bool keepWaiting => _keepWaiting;

            public WaitForFadeIn(float duration, UICanvasGroupFader fader)
            {
                if (fader != null)
                {
                    fader.FadeInDuration = duration;
                    fader.SetCompleteCallback(StopKeepWaiting);
                    fader.FadeIn();
                }
            }

            private void StopKeepWaiting()
            {
                _keepWaiting = false;
            }
        }

        public class WaitForFadeOut : CustomYieldInstruction
        {
            private bool _keepWaiting = true;

            public override bool keepWaiting => _keepWaiting;

            public WaitForFadeOut(float duration, UICanvasGroupFader fader)
            {
                if (fader != null)
                {
                    fader.FadeOutDuration = duration;
                    fader.SetCompleteCallback(StopKeepWaiting);
                    fader.FadeOut();
                }
            }

            private void StopKeepWaiting()
            {
                _keepWaiting = false;
            }
        }

        protected override IEnumerator OnAsyncLoad(string prevSceneName, string targetSceneName)
        {
            GameLog.Progress(
                GameLogTags.Scene,
                "OnAsyncSceneLoad::시작. 이전: {0}, 대상: {1}",
                prevSceneName,
                targetSceneName);

            GameInputGate.Block();

            CustomYieldInstruction fadeIn = FadeIn(prevSceneName, FadeInDuration);
            if (fadeIn != null)
            {
                yield return fadeIn;
            }

            AsyncOperation unloadAsync = UnloadSceneAsync(prevSceneName);
            while (!unloadAsync.isDone)
            {
                yield return null;
            }

            if (!GameApp.IsBootPreloaded && !GameApp.IsBootFallback)
            {
                if (!GameApp.IsBootPreloadFailed && !GameApp.IsBootPreloading)
                {
                    GameApp.PreloadBootIfNeeded(LabelLoadMode.Async);
                }

                GameLog.Progress(
                    GameLogTags.Scene,
                    "OnAsyncSceneLoad::부트 프리로드 완료를 기다립니다. 대상: {0}",
                    targetSceneName);
                yield return GameApp.WaitForBootPreloadSettled();
                yield return CoResolveBootFailure(targetSceneName);

                if (!GameApp.IsBootPreloaded && !GameApp.IsBootFallback && !SceneTransition.IsChanging)
                {
                    GameInputGate.Reset();
                    yield break;
                }
            }

            yield return CoWaitForPreloadSettled();
            yield return CoClearResourceCache();

            AsyncOperation loadAsync = LoadSceneAsync(targetSceneName);
            while (!loadAsync.isDone)
            {
                yield return null;
            }

            yield return CoPrepareGameMainPlayableGate(targetSceneName);
            yield return CoFallbackGameMainSpawnWithoutOrchestrator(targetSceneName);
            yield return CoRunActivator(targetSceneName);

            ActiveTargetScene(targetSceneName);

            CustomYieldInstruction delay = Delay(FadeDelayTime);
            if (delay != null)
            {
                yield return delay;
            }

            CustomYieldInstruction fadeOut = FadeOut(targetSceneName, FadeOutDuration);
            if (fadeOut != null)
            {
                yield return fadeOut;
            }

            GameInputGate.Reset();

            GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::완료. 대상: {0}", targetSceneName);

            SceneTransitionFinalizeRequest finalizeRequest = new SceneTransitionFinalizeRequest(
                GameSceneNames.Loading,
                targetSceneName);

            if (GameApp.Instance != null)
            {
                GameApp.Instance.StartCoroutine(GameApp.Instance.CoFinalizeSceneTransition(finalizeRequest));
            }
            else
            {
                GameLog.Error("GameApp 인스턴스를 찾을 수 없어 씬 전환 후처리를 수행할 수 없습니다.");
                SceneTransition.CompleteFailure();
            }
        }

        private static IEnumerator CoResolveBootFailure(string targetSceneName)
        {
            if (GameApp.IsBootPreloaded || GameApp.IsBootFallback || !GameApp.IsBootPreloadFailed)
            {
                yield break;
            }

            if (!GameApp.HasBootFailureHandler)
            {
                GameLog.Error(
                    "OnAsyncSceneLoad::부트 프리로드 실패. 핸들러가 없어 전환을 계속합니다. 대상: {0}, {1}",
                    targetSceneName,
                    GameApp.BootPreloadError);
                yield break;
            }

            GameLog.Error(
                "OnAsyncSceneLoad::부트 프리로드 실패. 핸들러 선택을 기다립니다. 대상: {0}",
                targetSceneName);
            GameApp.RaiseBootPreloadFailed();
            yield return new WaitUntil(
                () => GameApp.IsBootPreloaded
                    || GameApp.IsBootFallback
                    || !SceneTransition.IsChanging
                    || !GameApp.HasBootFailureHandler);
        }

        private IEnumerator CoWaitForPreloadSettled()
        {
            GameLoadingPreloadOrchestrator orchestrator = FindPreloadOrchestrator();
            if (orchestrator == null || orchestrator.IsSettled)
            {
                yield break;
            }

            GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::로딩 프리로드 완료를 기다립니다.");
            yield return new WaitUntil(
                () => orchestrator == null || orchestrator.IsSettled || GameApp.IsBootFallback);
        }

        private GameLoadingPreloadOrchestrator FindPreloadOrchestrator()
        {
            GameObject[] roots = gameObject.scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameLoadingPreloadOrchestrator orchestrator =
                    roots[i].GetComponentInChildren<GameLoadingPreloadOrchestrator>(true);
                if (orchestrator != null)
                {
                    return orchestrator;
                }
            }

            return null;
        }

        private static IEnumerator CoClearResourceCache()
        {
            yield break;
        }

        private static IEnumerator CoPrepareGameMainPlayableGate(string targetSceneName)
        {
            yield break;
        }

        private static IEnumerator CoFallbackGameMainSpawnWithoutOrchestrator(string targetSceneName)
        {
            yield break;
        }

        private static IEnumerator CoRunActivator(string targetSceneName)
        {
            yield break;
        }

        private CustomYieldInstruction FadeIn(string sceneName, float duration)
        {
            if (!Mathf.Approximately(0f, duration))
            {
                GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::페이드 인. 씬: {0}, 시간: {1}", sceneName, duration);
                return new WaitForFadeIn(duration, Fader);
            }

            return null;
        }

        private CustomYieldInstruction FadeOut(string sceneName, float duration)
        {
            if (!Mathf.Approximately(0f, duration))
            {
                GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::페이드 아웃. 씬: {0}, 시간: {1}", sceneName, duration);
                return new WaitForFadeOut(duration, Fader);
            }

            return null;
        }

        private CustomYieldInstruction Delay(float delayTime)
        {
            if (delayTime > 0f)
            {
                GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::로딩 대기 시간: {0}", delayTime);
                return new WaitForSecondsRealtime(delayTime);
            }

            return null;
        }

        private AsyncOperation LoadSceneAsync(string sceneName)
        {
            GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::씬 비동기 로드. 씬 이름: {0}", sceneName);
            return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        private AsyncOperation UnloadSceneAsync(string sceneName)
        {
            GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::씬 비동기 언로드. 씬 이름: {0}", sceneName);
            return SceneManager.UnloadSceneAsync(sceneName);
        }

        private void ActiveTargetScene(string sceneName)
        {
            GameLog.Progress(GameLogTags.Scene, "OnAsyncSceneLoad::대상 씬 활성화. 씬 이름: {0}", sceneName);
            Scene targetScene = SceneManager.GetSceneByName(sceneName);

            _ = SceneManager.SetActiveScene(targetScene);
        }
    }
}