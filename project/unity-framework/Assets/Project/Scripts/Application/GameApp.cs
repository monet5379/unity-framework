using UnityEngine;
using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed class GameApp : MonoBehaviour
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
                GameBoot.TryRun(out _);
                _bootDone = true;
            }

            GoTo(GameSceneNames.Title);
        }

        static void HandleLoading()
        {
            NotifyOnEnter<GameLoadingScene>();

            string target = SceneFlow.TargetSceneName;
            if (string.IsNullOrEmpty(target))
            {
                Debug.LogError("[Monet5379.Framework] GameLoading entered without TargetSceneName.");
                return;
            }

            RunScenePreload(target);
            SceneManager.LoadScene(target, LoadSceneMode.Single);
        }

        static void RunScenePreload(string targetSceneName)
        {
            MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IScenePreload preload)
                {
                    preload.Run(targetSceneName);
                    return;
                }
            }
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

            string current = SceneManager.GetActiveScene().name;
            SceneFlow.GoThroughLoading(current, sceneName);
        }
    }
}
