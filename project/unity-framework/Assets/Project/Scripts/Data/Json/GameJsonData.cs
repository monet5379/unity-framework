using FixedData.Json;

namespace Monet5379
{
    public static class GameJsonData
    {
        private static readonly JsonDataManager Data = new JsonDataManager();
        private static readonly AddressableJsonSheetSource SheetSource = new AddressableJsonSheetSource();
        private static bool _registered;

        public static bool Load()
        {
            EnsureRegistered();
            return Data.Load(SheetSource);
        }

        public static bool TryGetString(string key, LanguageNames language, out string text)
        {
            text = null;
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            if (!Data.TryGet<string, StringData>(key, out StringData row))
            {
                return false;
            }

            text = row.GetString(language);
            return true;
        }

        private static void EnsureRegistered()
        {
            if (_registered)
            {
                return;
            }

            Data.Register<string, StringData>("StringUI");
            Data.Register<string, StringData>("StringDialogue");
            _registered = true;
        }
    }
}
