namespace Monet5379
{
    public sealed class DeveloperGuiLanguagePanel : IDeveloperGuiPanel
    {
        private static readonly LanguageNames[] _languages =
        {
            LanguageNames.English,
            LanguageNames.Korean,
            LanguageNames.SimplifiedChinese,
            LanguageNames.TraditionalChinese,
            LanguageNames.French,
            LanguageNames.German,
            LanguageNames.Italian,
            LanguageNames.Spanish,
            LanguageNames.Japanese,
        };

        public string Title => "Language";

        public int Order => 0;

        public void Draw(GUIData data)
        {
            GameLanguage language = GameSetting.Instance.Language;
            data.ContentLabel("Current: " + language.Name);

            for (int i = 0; i < _languages.Length; i++)
            {
                LanguageNames target = _languages[i];
                data.Button(target.ToString(), () => language.SetLanguage(target));
            }

            data.Button("Switch Language", language.SwitchLanguage);
        }
    }
}
