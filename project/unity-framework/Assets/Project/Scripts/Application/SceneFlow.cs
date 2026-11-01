namespace Monet5379
{
    public static class SceneFlow
    {
        public static string PreviousSceneName { get; private set; }

        public static string TargetSceneName { get; private set; }

        public static void SetTransition(string previousSceneName, string targetSceneName)
        {
            PreviousSceneName = previousSceneName;
            TargetSceneName = targetSceneName;
        }

        public static void ClearTarget()
        {
            PreviousSceneName = null;
            TargetSceneName = null;
        }
    }
}
