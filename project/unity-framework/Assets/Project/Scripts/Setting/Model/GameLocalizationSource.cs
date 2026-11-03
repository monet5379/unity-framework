using TmpFontPipeline;
using UnityEngine;

namespace Monet5379
{
    internal sealed class GameLocalizationSource : ILocalizationSource
    {
        public LanguageNames CurrentLanguage => GameSetting.Instance.Language.Name;

        public FontRoleCatalog FontRoleCatalog => ScriptableDataManager.Instance.FontRoleCatalog;

        public LocalizedTextStyleTable StyleTable => ScriptableDataManager.Instance.LocalizedTextStyleTable;

        public bool TryGetString(string key, LanguageNames language, out string text)
        {
            return GameJsonData.TryGetString(key, language, out text);
        }

        public void AcquireFontLanguage(LanguageNames language)
        {
            FontLanguageLabelLoader.AcquireSyncForLanguage(language);
        }

        public void ReleaseFontLanguage(LanguageNames language)
        {
            FontLanguageLabelLoader.ReleaseForLanguage(language);
        }
    }

    internal static class GameLocalizationSourceBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            LocalizationContext.Register(new GameLocalizationSource());
        }
    }
}
