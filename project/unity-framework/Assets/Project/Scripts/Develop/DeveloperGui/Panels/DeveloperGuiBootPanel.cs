namespace Monet5379
{
    public sealed class DeveloperGuiBootPanel : IDeveloperGuiPanel
    {
        public string Title => DeveloperGuiLabels.TabBoot;

        public int Order => 4;

        public void Draw(GUIData data)
        {
            data.ContentLabel(DeveloperGuiLabels.BootPreloaded(GameApp.IsBootPreloaded));
            data.ContentLabel(DeveloperGuiLabels.BootPreloading(GameApp.IsBootPreloading));
            data.ContentLabel(DeveloperGuiLabels.BootPreloadFailed(GameApp.IsBootPreloadFailed));
            data.ContentLabel(DeveloperGuiLabels.BootFallback(GameApp.IsBootFallback));

            string error = GameApp.BootPreloadError;
            if (!string.IsNullOrEmpty(error))
            {
                data.ContentLabel(DeveloperGuiLabels.BootError(error));
            }

            data.Button(DeveloperGuiLabels.BootFlushPrefs, GamePrefs.Flush);
        }
    }
}
