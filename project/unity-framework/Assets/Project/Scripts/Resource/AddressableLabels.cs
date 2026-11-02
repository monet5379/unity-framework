namespace Monet5379
{
    public static class AddressableLabels
    {
        public const string Default = "default";
        public const string Scriptable = "Scriptable";
        public const string Json = "JSON";

        public static class Font
        {
            public const string Common = "Font_Common";
            public const string European = "Font_European";
            public const string Korean = "Font_Korean";
            public const string SimplifiedChinese = "Font_SimplifiedChinese";
            public const string TraditionalChinese = "Font_TraditionalChinese";
            public const string Japanese = "Font_Japanese";
        }

        public static string GetFontLabel(string languageNameToken)
        {
            if (string.IsNullOrEmpty(languageNameToken) || languageNameToken == "None")
            {
                return null;
            }

            switch (languageNameToken)
            {
                case "English":
                case "French":
                case "German":
                case "Italian":
                case "Spanish":
                    return Font.European;
                case "Korean":
                    return Font.Korean;
                case "SimplifiedChinese":
                    return Font.SimplifiedChinese;
                case "TraditionalChinese":
                    return Font.TraditionalChinese;
                case "Japanese":
                    return Font.Japanese;
                default:
                    return null;
            }
        }
    }
}