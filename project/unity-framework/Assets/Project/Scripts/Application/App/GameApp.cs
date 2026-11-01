using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed partial class GameApp : MonoBehaviour
    {
        private static bool _bootDone;

        public static GameApp Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject go = new(nameof(GameApp));
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<GameApp>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            switch (scene.name)
            {
                case GameSceneNames.Splash:
                    HandleSplash();
                    break;

                case GameSceneNames.Loading:
                    HandleLoading();
                    break;

                case GameSceneNames.Title:
                    NotifyOnEnter<GameTitleScene>();
                    break;

                case GameSceneNames.Main:
                    NotifyOnEnter<GameMainScene>();
                    break;
            }
        }

        [System.Obsolete]
        private static void HandleSplash()
        {
            if (!_bootDone)
            {
                bool succeeded = GameBoot.TryRun(out string errorMessage);
                SetBootPreloadResult(succeeded, errorMessage);
                _bootDone = true;
            }

            GameSplashScene splash = FindAnyObjectByType<GameSplashScene>(FindObjectsInactive.Include);
            if (splash != null)
            {
                splash.OnEnter();
                return;
            }

            Debug.LogWarning("[Monet5379.Framework] GameSplashScene not found; transitioning to Title immediately.");
            GoTo(GameSceneNames.Title);
        }

        private static void HandleLoading()
        {
            NotifyOnEnter<GameLoadingScene>();
        }

        [System.Obsolete]
        private static void NotifyOnEnter<T>() where T : MonoBehaviour, IGameSceneEntry
        {
            T entry = FindAnyObjectByType<T>(FindObjectsInactive.Include);
            entry?.OnEnter();
        }

        public static void GoTo(string sceneName)
        {
            if (sceneName is not GameSceneNames.Title and not GameSceneNames.Main)
            {
                Debug.LogWarning($"[Monet5379.Framework] GoTo supports only Title and Main. Requested: {sceneName}");
                return;
            }

            if (SceneTransition.IsChanging)
            {
                return;
            }

            string current = SceneManager.GetActiveScene().name;
            SceneTransition.Begin(current, sceneName);
        }
    }
}