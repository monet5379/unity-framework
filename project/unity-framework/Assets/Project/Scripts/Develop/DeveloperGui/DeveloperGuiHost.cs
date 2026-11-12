using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Monet5379
{
    public sealed class DeveloperGuiHost : MonoBehaviour
    {
        private const int WindowId = 0x4D537939;

        private static DeveloperGuiHost _instance;

        private readonly GUIData _data = new GUIData();
        private Rect _windowRect;
        private int _tabIndex;
        private bool _isOpen;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (!GameDefine.IS_EDITOR_OR_DEVELOPMENT_BUILD)
            {
                return;
            }

            if (_instance != null)
            {
                return;
            }

            GameObject go = new GameObject(nameof(DeveloperGuiHost));
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<DeveloperGuiHost>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            _data.RefreshStyle();

            DeveloperGuiCatalog.Register(new DeveloperGuiLanguagePanel());
            DeveloperGuiCatalog.Register(new DeveloperGuiAudioPanel());
            DeveloperGuiCatalog.Register(new DeveloperGuiVideoPanel());
            DeveloperGuiCatalog.Register(new DeveloperGuiScenePanel());
            DeveloperGuiCatalog.Register(new DeveloperGuiBootPanel());

            float width = Screen.width * 0.5f;
            float height = Screen.height * 0.75f;
            _data.RefreshSize(width, height);
            _windowRect = new Rect(
                (Screen.width - width) * 0.5f,
                (Screen.height - height) * 0.5f,
                width,
                height);
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            {
                Toggle();
            }
        }

        private void OnGUI()
        {
            if (!_isOpen)
            {
                return;
            }

            _windowRect = GUILayout.Window(WindowId, _windowRect, DrawWindow, DeveloperGuiLabels.WindowTitle);
        }
#endif

        private void Toggle()
        {
            _isOpen = !_isOpen;
            if (_isOpen)
            {
                float width = Screen.width * 0.5f;
                float height = Screen.height * 0.75f;
                _data.RefreshSize(width, height);
                _windowRect.width = width;
                _windowRect.height = height;
                _windowRect.x = (Screen.width - width) * 0.5f;
                _windowRect.y = (Screen.height - height) * 0.5f;
            }
        }

        private void DrawWindow(int windowId)
        {
            IReadOnlyList<IDeveloperGuiPanel> panels = DeveloperGuiCatalog.Panels;
            string[] titles = DeveloperGuiCatalog.Titles;

            if (panels.Count == 0)
            {
                _data.ContentLabel(DeveloperGuiLabels.NoPanelsRegistered);
                GUI.DragWindow();
                return;
            }

            if (_tabIndex >= panels.Count)
            {
                _tabIndex = 0;
            }

            _tabIndex = _data.SelectionGrid(_tabIndex, titles, 4, false);

            _data.ScrollPosition = GUILayout.BeginScrollView(_data.ScrollPosition);
            panels[_tabIndex].Draw(_data);
            GUILayout.EndScrollView();

            GUI.DragWindow();
        }
    }
}
