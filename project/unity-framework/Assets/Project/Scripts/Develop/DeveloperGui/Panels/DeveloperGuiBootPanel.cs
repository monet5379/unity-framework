namespace Monet5379
{
    public sealed class DeveloperGuiBootPanel : IDeveloperGuiPanel
    {
        public string Title => "Boot";

        public int Order => 4;

        public void Draw(GUIData data)
        {
            data.ContentLabel("BootPreloaded: " + GameApp.IsBootPreloaded);
            data.ContentLabel("BootPreloading: " + GameApp.IsBootPreloading);
            data.ContentLabel("BootPreloadFailed: " + GameApp.IsBootPreloadFailed);
            data.ContentLabel("BootFallback: " + GameApp.IsBootFallback);

            string error = GameApp.BootPreloadError;
            if (!string.IsNullOrEmpty(error))
            {
                data.ContentLabel("Error: " + error);
            }

            data.Button("Flush Prefs", GamePrefs.Flush);
        }
    }
}
