using ConditionalLog;

namespace Monet5379
{
    public enum LanguageNames
    {
        None,
        English,
        Korean,
        SimplifiedChinese,
        TraditionalChinese,
        French,
        German,
        Italian,
        Spanish,
        Japanese,
    }

    public class GameLanguage
    {
        public LanguageNames Name { get; private set; }

        public GameLanguage()
        {
            SetDefaultLanguage();
        }

        public void Load()
        {
            if (GamePrefs.HasKey(GamePrefTypes.OPTION_LANGUAGE))
            {
                int tid = GamePrefs.GetInt(GamePrefTypes.OPTION_LANGUAGE);
                LanguageNames loaded = tid.ToEnum<LanguageNames>();
                if (loaded != LanguageNames.None)
                {
                    Name = loaded;
                }
            }

            GameLog.Info(GameLogTags.Setting, "게임 언어 불러오기: ", Name.ToString());
        }

        public void SetLanguage(int index)
        {
            SetLanguage((index + 1).ToEnum<LanguageNames>());
        }

        public void SetLanguage(LanguageNames newLanguage)
        {
            if (newLanguage == LanguageNames.None)
            {
                return;
            }

            Name = newLanguage;
            GamePrefs.SetInt(GamePrefTypes.OPTION_LANGUAGE, (int)newLanguage);

            GlobalEvent.Send(GlobalEventType.GAME_LANGUAGE_CHANGED);

            GameLog.Info(GameLogTags.Setting, $"게임 언어 설정: {Name.ToString()}");
            GameLog.Info(GameLogTags.Font, "언어 변경에 따른 폰트 워밍업 요청됨: {0}", newLanguage.ToString());
        }

        public void SwitchLanguage()
        {
            int count = System.Enum.GetValues(typeof(LanguageNames)).Length;
            int next = ((int)Name + 1) % count;
            if (next == (int)LanguageNames.None)     // None 건너뛰기
            {
                next = (next + 1) % count;
            }

            SetLanguage((LanguageNames)next);
        }

        private void SetDefaultLanguage()
        {
#if UNITY_EDITOR
            Name = LanguageNames.Korean;
#else
            Name = LanguageNames.English;
#endif
        }
    }
}