using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed class DeveloperGuiScenePanel : IDeveloperGuiPanel
    {
        public string Title => DeveloperGuiLabels.TabScene;

        public int Order => 3;

        public void Draw(GUIData data)
        {
            data.ContentLabel(DeveloperGuiLabels.SceneActive(SceneManager.GetActiveScene().name));
            data.ContentLabel(DeveloperGuiLabels.SceneTransition(SceneTransition.IsChanging));

            data.Button(DeveloperGuiLabels.SceneGoToTitle, () => GameApp.GoTo(GameSceneNames.Title));
            data.Button(DeveloperGuiLabels.SceneGoToMain, () => GameApp.GoTo(GameSceneNames.Main));
        }
    }
}
