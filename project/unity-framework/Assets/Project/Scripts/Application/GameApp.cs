using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed partial class GameApp : MonoBehaviour
    {
        static GameApp _instance;
        static bool _bootDone;

        public static GameApp Instance => _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if (_instance != null)
            {
                return;
            }

            var go = new GameObject(nameof(GameApp));
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<GameApp>();
        }

        void Awake()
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

        void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (_instance == this)
            {
                _instance = null;
            }
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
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

        static void HandleSplash()
        {
            NotifyOnEnter<GameSplashScene>();

            if (!_bootDone)
            {
                bool succeeded = GameBoot.TryRun(out _);
                SetBootPreloadResult(succeeded);
                _bootDone = true;
            }

            GoTo(GameSceneNames.Title);
        }

        static void HandleLoading()
        {
            NotifyOnEnter<GameLoadingScene>();
        }

        static void NotifyOnEnter<T>() where T : MonoBehaviour, IGameSceneEntry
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
