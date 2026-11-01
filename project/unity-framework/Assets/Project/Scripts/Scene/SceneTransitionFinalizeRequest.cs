namespace Monet5379
{
    public readonly struct SceneTransitionFinalizeRequest
    {
        public SceneTransitionFinalizeRequest(
            string loadingSceneName,
            string targetSceneName)
        {
            LoadingSceneName = loadingSceneName;
            TargetSceneName = targetSceneName;
        }

        public string LoadingSceneName { get; }

        public string TargetSceneName { get; }
    }
}
