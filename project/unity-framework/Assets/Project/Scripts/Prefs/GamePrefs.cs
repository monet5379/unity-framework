using ConditionalLog;
using UnityEngine;

namespace Monet5379
{
    public static class GamePrefs
    {
        private static bool _isDirty;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void UnbindPersistence()
        {
            Application.quitting -= Flush;
            Application.focusChanged -= OnFocusChanged;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BindPersistence()
        {
            Application.quitting -= Flush;
            Application.quitting += Flush;
            Application.focusChanged -= OnFocusChanged;
            Application.focusChanged += OnFocusChanged;
        }

        private static void OnFocusChanged(bool focused)
        {
            if (!focused)
            {
                Flush();
            }
        }

        private static string GAME_NAME
        {
            get
            {
                if (GameDefine.IS_DEVELOPMENT_BUILD)
                {
                    return "DEV_MONET5379_";
                }
                else
                {
                    return "MONET5379_";
                }
            }
        }

        private static string KeyOf(GamePrefTypes type)
        {
            return GAME_NAME + type.ToString();
        }

        private static string KeyOf(string name)
        {
            return GAME_NAME + name.ToUpperString();
        }

        public static void Flush()
        {
            if (!_isDirty)
            {
                return;
            }

            PlayerPrefs.Save();
            _isDirty = false;
        }

        public static bool HasKey(string type)
        {
            return PlayerPrefs.HasKey(KeyOf(type));
        }

        public static bool HasKey(GamePrefTypes type)
        {
            return PlayerPrefs.HasKey(KeyOf(type));
        }

        public static bool GetBool(GamePrefTypes type, bool defaultValue = false)
        {
            string key = KeyOf(type);
            return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
        }

        public static int GetInt(GamePrefTypes type, int defaultValue = 0)
        {
            return PlayerPrefs.GetInt(KeyOf(type), defaultValue);
        }

        public static int GetIntOrDefault(string prefTypeName, int defaultValue)
        {
            return PlayerPrefs.GetInt(KeyOf(prefTypeName), defaultValue);
        }

        public static float GetFloat(GamePrefTypes type, float defaultValue = 0f)
        {
            return PlayerPrefs.GetFloat(KeyOf(type), defaultValue);
        }

        public static string GetString(GamePrefTypes type, string defaultValue = "")
        {
            return PlayerPrefs.GetString(KeyOf(type), defaultValue);
        }

        public static string GetString(string type, string defaultValue = "")
        {
            return PlayerPrefs.GetString(KeyOf(type), defaultValue);
        }

        public static void SetString(string type, string value)
        {
            string key = KeyOf(type);
            GameLog.Info(GameLogTags.GamePref, $"Set String. key:({key}), value:({value}).");

            PlayerPrefs.SetString(key, value);
            _isDirty = true;
        }

        public static void SetString(GamePrefTypes type, string value)
        {
            string key = KeyOf(type);
            GameLog.Info(GameLogTags.GamePref, $"Set String. key:({key}), value:({value}).");

            PlayerPrefs.SetString(key, value);
            _isDirty = true;
        }

        public static void SetBool(GamePrefTypes type, bool value)
        {
            string key = KeyOf(type);
            int valueToInt = value ? 1 : 0;

            GameLog.Info(GameLogTags.GamePref, $"Set Bool. key:({key}), value:({value}).");

            PlayerPrefs.SetInt(key, valueToInt);
            _isDirty = true;
        }

        public static void SetInt(GamePrefTypes type, int value)
        {
            string key = KeyOf(type);
            GameLog.Info(GameLogTags.GamePref, $"Set Int. key:({key}), value:({value}).");

            PlayerPrefs.SetInt(key, value);
            _isDirty = true;
        }

        public static void SetFloat(GamePrefTypes type, float value)
        {
            string key = KeyOf(type);
            GameLog.Info(GameLogTags.GamePref, $"Set Float. key:({key}), value:({value}).");

            PlayerPrefs.SetFloat(key, value);
            _isDirty = true;
        }

        public static void Delete(GamePrefTypes type)
        {
            string key = KeyOf(type);
            if (PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.DeleteKey(key);
                _isDirty = true;
            }
        }

        public static void Delete(string type)
        {
            string key = KeyOf(type);
            if (PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.DeleteKey(key);
                _isDirty = true;
            }
        }
    }
}