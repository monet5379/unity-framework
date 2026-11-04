using UnityEngine.SceneManagement;

namespace Monet5379
{
    public sealed class DeveloperGuiScenePanel : IDeveloperGuiPanel
    {
        public string Title => "Scene";

        public int Order => 3;

        public void Draw(GUIData data)
        {
            data.ContentLabel("Active: " + SceneManager.GetActiveScene().name);
            data.ContentLabel("Transition: " + SceneTransition.IsChanging);

            data.Button("Go To Title", () => GameApp.GoTo(GameSceneNames.Title));
            data.Button("Go To Main", () => GameApp.GoTo(GameSceneNames.Main));
        }
    }
}
