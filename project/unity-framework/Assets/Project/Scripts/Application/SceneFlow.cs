using UnityEngine.SceneManagement;

namespace Monet5379
{
    public static class SceneFlow
    {
        public static string PreviousSceneName { get; private set; }

        public static string TargetSceneName { get; private set; }

        public static void GoThroughLoading(string previousSceneName, string targetSceneName)
        {
            PreviousSceneName = previousSceneName;
            TargetSceneName = targetSceneName;
            SceneManager.LoadScene(GameSceneNames.Loading, LoadSceneMode.Single);
        }
    }
}
