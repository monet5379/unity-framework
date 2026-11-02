using System;
using FixedData;
using UnityEngine.Scripting;

namespace Monet5379
{
    [Preserve]
    [Serializable]
    public sealed class StringData : IData<string>
    {
        public string Key { get; private set; }
        public string Korean { get; private set; }
        public string English { get; private set; }
        public string SimplifiedChinese { get; private set; }
        public string TraditionalChinese { get; private set; }
        public string French { get; private set; }
        public string German { get; private set; }
        public string Italian { get; private set; }
        public string Spanish { get; private set; }
        public string Japanese { get; private set; }

        public string GetKey()
        {
            return Key;
        }

        public void ParseData()
        {
        }

        public void OnLoadData()
        {
        }

        public string GetString(LanguageNames languageName)
        {
            switch (languageName)
            {
                case LanguageNames.Korean:
                    return Korean;
                case LanguageNames.English:
                    return English;
                case LanguageNames.SimplifiedChinese:
                    return SimplifiedChinese;
                case LanguageNames.TraditionalChinese:
                    return TraditionalChinese;
                case LanguageNames.French:
                    return French;
                case LanguageNames.German:
                    return German;
                case LanguageNames.Italian:
                    return Italian;
                case LanguageNames.Spanish:
                    return Spanish;
                case LanguageNames.Japanese:
                    return Japanese;
                default:
                    return English;
            }
        }
    }
}
