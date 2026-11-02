using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Monet5379
{
    public partial class UILocalizedText : XBehaviour
    {
        [SerializeField] private LocalizedTextContentBinding _content = new();
        [SerializeField] private LocalizedTextFontBinding _font = new();
        [SerializeField] private LocalizedTextTypographyBinding _typography = new();
        [SerializeField] private LocalizedTextLayoutBinding _layout = new();

        [FormerlySerializedAs("TextPro")]
        [SerializeField] private TextMeshProUGUI _textPro;

        [FormerlySerializedAs("IsBlockRefreshOnGlobalEvent")]
        [SerializeField] private bool _isBlockRefreshOnGlobalEvent;

        public float CustomFontSize { get; set; }

        private LanguageNames _languageName;
        private float _defaultFontSize;

        public TextMeshProUGUI TextPro => _textPro;

        public Color DefaultTextColor { get; private set; }

        public int FontSize => _textPro != null ? (int)_textPro.fontSize : 0;

        public LocalizedTextContentBinding Content => _content;

        public LocalizedTextFontBinding Font => _font;

        public LocalizedTextTypographyBinding Typography => _typography;

        public LocalizedTextLayoutBinding Layout => _layout;

        public string StringKey
        {
            get => _content.StringKey;
            set => _content.StringKey = value;
        }

        protected void Awake()
        {
            AssignTextComponents();

            if (_textPro != null)
            {
                DefaultTextColor = _textPro.color;
                _defaultFontSize = _textPro.fontSize;
            }
        }

        protected override void RegisterGlobalEvent()
        {
            base.RegisterGlobalEvent();
            GlobalEvent.Register(GlobalEventType.GAME_LANGUAGE_CHANGED, OnGameLanguageChanged);
        }

        protected override void UnregisterGlobalEvent()
        {
            base.UnregisterGlobalEvent();
            GlobalEvent.Unregister(GlobalEventType.GAME_LANGUAGE_CHANGED, OnGameLanguageChanged);
        }

        private void OnGameLanguageChanged()
        {
            if (_isBlockRefreshOnGlobalEvent)
            {
                return;
            }

            RefreshIfLanguageChanged();
        }

        protected override void OnEnabled()
        {
            _font.OnEnabled();

            base.OnEnabled();

            RefreshIfLanguageChanged();
        }

        protected override void OnDisabled()
        {
            _font.OnDisabled();
            base.OnDisabled();
        }

        private void RefreshIfLanguageChanged()
        {
            LanguageNames current = GameSetting.Instance.Language.Name;
            if (_languageName == current)
            {
                return;
            }

            _languageName = current;
            Refresh(current);
        }

        public void ResetText()
        {
            _content.ClearRuntimeText();
            PushContentAndLayout();
        }

        public void SetText(string content)
        {
            if (_textPro == null)
            {
                return;
            }

            _content.SetRuntimeText(content);
            PushContentAndLayout();
        }

        public void SetStringKey(string stringKey)
        {
            if (_content.StringKey == stringKey)
            {
                return;
            }

            _content.StringKey = stringKey;
            _content.ReloadFromTable(GameSetting.Instance.Language.Name);
            PushContentAndLayout();
        }

        public void ResetStringKey()
        {
            if (string.IsNullOrEmpty(_content.StringKey))
            {
                return;
            }

            _content.StringKey = string.Empty;
            _content.ClearRuntimeText();
            PushContentAndLayout();
        }

        public void SetSpriteText(string spriteContent)
        {
            if (_textPro == null)
            {
                return;
            }

            if (!_content.TrySetSpriteText(spriteContent))
            {
                return;
            }

            PushContentAndLayout();
        }

        public void ResetSpriteText()
        {
            if (_textPro == null || !_content.HasSpriteContent())
            {
                return;
            }

            _content.ClearSpriteText();
            PushContentAndLayout();
        }

        private void PushContentAndLayout()
        {
            _content.WriteTo(_textPro);
            _layout.Refresh(_textPro, this);
        }

        public void SetDefaultFontSize(float fontSize)
        {
            _defaultFontSize = fontSize;
            ApplyTypography();
        }

        public void ApplyTypography()
        {
            _typography.Apply(_textPro, _defaultFontSize, CustomFontSize, this);
        }

        public void ResetTextColor()
        {
            if (_textPro != null)
            {
                _textPro.color = DefaultTextColor;
            }
        }

        public void Refresh(LanguageNames languageName)
        {
            if (_textPro == null)
            {
                return;
            }

            _font.Apply(_textPro, languageName);
            _typography.Apply(_textPro, _defaultFontSize, CustomFontSize, this);
            _content.ReloadFromTable(languageName);
            PushContentAndLayout();
        }
    }
}