using AddressableLayout.Resource;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Monet5379
{
    public static class FontLanguageLabelLoader
    {
        private const int MaxPendingReleaseLabels = 4;

        private static LanguageNames _gameLanguage = LanguageNames.None;
        private static string _gameLanguageLabel;
        private static readonly List<string> _pendingReleaseGameLanguageLabels = new(MaxPendingReleaseLabels);

        public static string GameLanguageLabel => _gameLanguageLabel;

        public static string GetLabel(LanguageNames language)
        {
            if (language == LanguageNames.None)
            {
                return null;
            }

            return AddressableLabels.GetFontLabel(language.ToString());
        }

        public static bool IsLabelLoaded(string label)
        {
            return !string.IsNullOrEmpty(label) && ResourcesManager.AssetManager.IsLabelLoaded(label);
        }

        public static void AcquireSync(string label)
        {
            if (string.IsNullOrEmpty(label))
            {
                return;
            }

            ResourcesManager.AssetManager.PreloadLabelSync<UnityEngine.Object>(label);
        }

        public static IEnumerator CoAcquire(string label, Action<float> onProgress = null)
        {
            if (string.IsNullOrEmpty(label))
            {
                yield break;
            }

            if (IsLabelLoaded(label))
            {
                AcquireSync(label);
                onProgress?.Invoke(1f);
                yield break;
            }

            yield return ResourcesManager.AssetManager.PreloadLabelAsync<UnityEngine.Object>(label, onProgress);
        }

        public static void Release(string label)
        {
            if (string.IsNullOrEmpty(label))
            {
                return;
            }

            ResourcesManager.AssetManager.ReleaseLabelRef(label);
        }

        public static void AcquireSyncForLanguage(LanguageNames language)
        {
            AcquireSync(GetLabel(language));
        }

        public static void ReleaseForLanguage(LanguageNames language)
        {
            Release(GetLabel(language));
        }

        public static IEnumerator CoAcquireGameLanguage(LanguageNames language, Action<float> onProgress = null)
        {
            string label = GetLabel(language);
            if (string.IsNullOrEmpty(label))
            {
                yield break;
            }

            if (label == _gameLanguageLabel && IsLabelLoaded(label))
            {
                _gameLanguage = language;
                onProgress?.Invoke(1f);
                yield break;
            }

            if (!string.IsNullOrEmpty(_gameLanguageLabel) && _gameLanguageLabel != label)
            {
                AddPendingRelease(_gameLanguageLabel);
            }

            if (TryRemovePendingRelease(label))
            {
                _gameLanguage = language;
                _gameLanguageLabel = label;
                onProgress?.Invoke(1f);
                yield break;
            }

            yield return CoAcquire(label, onProgress);
            _gameLanguage = language;
            _gameLanguageLabel = label;
        }

        public static void ReleasePendingGameLanguageLabel()
        {
            ReleaseAllPendingGameLanguageLabels();
        }

        public static IEnumerator CoAlignGameLanguage(LanguageNames language, Action<float> onProgress = null)
        {
            string label = GetLabel(language);
            if (string.IsNullOrEmpty(label))
            {
                yield break;
            }

            ReleaseAllPendingGameLanguageLabels();

            if (!string.IsNullOrEmpty(_gameLanguageLabel) && _gameLanguageLabel != label)
            {
                Release(_gameLanguageLabel);
                _gameLanguageLabel = null;
                _gameLanguage = LanguageNames.None;
            }

            if (_gameLanguageLabel != label || !IsLabelLoaded(label))
            {
                yield return CoAcquireGameLanguage(language, onProgress);
                yield break;
            }

            _gameLanguage = language;
            onProgress?.Invoke(1f);
        }

        private static void AddPendingRelease(string label)
        {
            if (string.IsNullOrEmpty(label))
            {
                return;
            }

            for (int i = 0; i < _pendingReleaseGameLanguageLabels.Count; i++)
            {
                if (_pendingReleaseGameLanguageLabels[i] == label)
                {
                    return;
                }
            }

            _pendingReleaseGameLanguageLabels.Add(label);
        }

        private static bool TryRemovePendingRelease(string label)
        {
            for (int i = 0; i < _pendingReleaseGameLanguageLabels.Count; i++)
            {
                if (_pendingReleaseGameLanguageLabels[i] != label)
                {
                    continue;
                }

                _pendingReleaseGameLanguageLabels.RemoveAt(i);
                return true;
            }

            return false;
        }

        private static void ReleaseAllPendingGameLanguageLabels()
        {
            for (int i = 0; i < _pendingReleaseGameLanguageLabels.Count; i++)
            {
                Release(_pendingReleaseGameLanguageLabels[i]);
            }

            _pendingReleaseGameLanguageLabels.Clear();
        }
    }
}
