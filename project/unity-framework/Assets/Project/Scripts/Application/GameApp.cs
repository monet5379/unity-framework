using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed partial class GameApp : MonoBehaviour
    {
        private static GameApp _instance;
        private static bool _bootDone;

        public static GameApp Instance => _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (_instance != null)
            {
                return;
            }

            var go = new GameObject(nameof(GameApp));
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<GameApp>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (_instance == this)
            {
                _instance = null;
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

        private static void HandleSplash()
        {
            if (!_bootDone)
            {
                bool succeeded = GameBoot.TryRun(out _);
                SetBootPreloadResult(succeeded);
                _bootDone = true;
            }

            GameSplashScene splash = FindFirstObjectByType<GameSplashScene>(FindObjectsInactive.Include);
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

        private static void NotifyOnEnter<T>() where T : MonoBehaviour, IGameSceneEntry
        {
            T entry = FindFirstObjectByType<T>(FindObjectsInactive.Include);
            entry?.OnEnter();
        }

        public static void GoTo(string sceneName)
        {
            if (sceneName != GameSceneNames.Title && sceneName != GameSceneNames.Main)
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