#if UNITY_STANDALONE || (UNITY_EDITOR && !UNITY_ANDROID && !UNITY_IOS)
using ConditionalLog;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Monet5379
{
    public partial class GameVideo
    {
        public int ResolutionX;
        public int ResolutionY;

        public bool IsFullScreen;
        public bool IsBorderless;

        public FullScreenMode ScreenMode { get; private set; }
        public Vector2 ResolutionRate { get; private set; }
        public Vector2Int DefaultResolution { get; private set; }
        public List<Vector2Int> Resolutions { get; private set; } = new();
        public int CurrentResolutionIndex { get; private set; }

        public int LastResolutionIndex
        {
            get
            {
                if (Resolutions != null && Resolutions.Count > 0)
                {
                    return Resolutions.Count - 1;
                }

                return 0;
            }
        }

        public DisplayInfo CurrentDisplay
        {
            get
            {
                if (_displayInfos != null)
                {
                    if (_displayInfos.Count > DisplayCurrentIndex)
                    {
                        return _displayInfos[DisplayCurrentIndex];
                    }

                    if (_displayInfos.Count > 0)
                    {
                        return _displayInfos[0];
                    }
                }

                return default;
            }
        }

        public int DisplayCount => _displayInfos.Count;

        private int DisplayCurrentIndex { get; set; }
        private List<DisplayInfo> _displayInfos = new();

        partial void LoadPlatform()
        {
            LoadFullScreen();
            LoadBorderless();
            RefreshScreenMode();

            LoadDisplay();
            SelectMainDisplay();

            LoadResolutions();
            SetDefaultResolution();
            LoadResolution();
            SetResolutionIndex();
            RefreshResolutionRate();

            ApplyResolution();
        }

        partial void ResetPlatform()
        {
            ResetResolution();
            ResetFullScreen();
            ResetBorderless();

            RefreshResolutionRate();
            RefreshScreenMode();
        }

        partial void ApplyPlatformFrameRate()
        {
        }

        private void LoadFullScreen()
        {
            IsFullScreen = GamePrefs.GetBool(GamePrefTypes.OPTION_USE_FULLSCREEN, GameDefine.DEFAULT_GAME_OPTION_VIDEO_FULL_SCREEN);
        }

        private void LoadBorderless()
        {
            IsBorderless = GamePrefs.GetBool(GamePrefTypes.OPTION_USE_BORDERLESS, GameDefine.DEFAULT_GAME_OPTION_VIDEO_BORDERLESS);
        }

        public void LoadDisplay()
        {
            Screen.GetDisplayLayout(_displayInfos);
        }

        public void LoadResolutions()
        {
            Resolutions.Clear();

            Vector2Int nativeRes = GetDisplaySize(DisplayCurrentIndex);
            if (nativeRes == Vector2Int.zero)
            {
                nativeRes = new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
            }

            Resolution[] supported = Screen.resolutions;

            Vector2Int[] standardResolutions = new Vector2Int[]
            {
                new(640, 360),
                new(854, 480),
                new(1024, 576),
                new(1280, 720),
                new(1600, 900),
                new(1920, 1080),
                new(2560, 1440),
                new(3840, 2160),
            };

            for (int i = 0; i < standardResolutions.Length; i++)
            {
                Vector2Int standardRes = standardResolutions[i];

                if (nativeRes.x >= standardRes.x && nativeRes.y >= standardRes.y)
                {
                    bool isSupported = supported.Length == 0;

                    if (!isSupported)
                    {
                        for (int j = 0; j < supported.Length; j++)
                        {
                            Resolution r = supported[j];
                            if (r.width == standardRes.x && r.height == standardRes.y)
                            {
                                isSupported = true;
                                break;
                            }
                        }
                    }

                    if (isSupported)
                    {
                        Resolutions.Add(standardRes);
                        GameLog.Info(GameLogTags.Video, "지원 해상도: {0}x{1}", standardRes.x, standardRes.y);
                    }
                }
            }
        }

        private void LoadResolution()
        {
            ResolutionX = GamePrefs.GetInt(GamePrefTypes.OPTION_RESOLUTION_X, DefaultResolution.x);
            ResolutionY = GamePrefs.GetInt(GamePrefTypes.OPTION_RESOLUTION_Y, DefaultResolution.y);

            GameLog.Info(GameLogTags.Video, "해상도 불러오기: {0}x{1}", ResolutionX, ResolutionY);
        }

        public void SwitchFullScreen()
        {
            IsFullScreen = !IsFullScreen;
            GamePrefs.SetBool(GamePrefTypes.OPTION_USE_FULLSCREEN, IsFullScreen);
            RefreshScreenMode();
            ApplyResolution();
        }

        public void SwitchBorderless()
        {
            IsBorderless = !IsBorderless;
            GamePrefs.SetBool(GamePrefTypes.OPTION_USE_BORDERLESS, IsBorderless);
            if (IsFullScreen)
            {
                RefreshScreenMode();
                ApplyResolution();
            }
        }

        private void SelectMainDisplay()
        {
            if (_displayInfos != null && _displayInfos.Count > 0)
            {
                DisplayCurrentIndex = 0;
                DisplayInfo mainDisplay = _displayInfos[0];
                Vector2Int center = new(mainDisplay.width / 2, mainDisplay.height / 2);
                Screen.MoveMainWindowTo(mainDisplay, center);
            }
        }

        private void SetDefaultResolution()
        {
            if (Resolutions != null && Resolutions.Count > 0)
            {
                DefaultResolution = Resolutions[Resolutions.Count - 1];
                GameLog.Info(GameLogTags.Video, "기본 해상도: {0}x{1}", DefaultResolution.x, DefaultResolution.y);
            }
        }

        private void SetResolutionIndex()
        {
            for (int i = 0; i < Resolutions.Count; i++)
            {
                if (Resolutions[i].x == ResolutionX && Resolutions[i].y == ResolutionY)
                {
                    CurrentResolutionIndex = i;
                    return;
                }
            }

            CurrentResolutionIndex = LastResolutionIndex;
            SetResolution(CurrentResolutionIndex);
        }

        public void SetResolution(int index)
        {
            if (Resolutions != null && Resolutions.Count > index)
            {
                CurrentResolutionIndex = index;
                ResolutionX = Resolutions[index].x;
                ResolutionY = Resolutions[index].y;

                GamePrefs.SetInt(GamePrefTypes.OPTION_RESOLUTION_X, ResolutionX);
                GamePrefs.SetInt(GamePrefTypes.OPTION_RESOLUTION_Y, ResolutionY);

                ApplyResolution();
                RefreshResolutionRate();
            }
        }

        private void ApplyResolution()
        {
            Screen.SetResolution(ResolutionX, ResolutionY, ScreenMode);
            GameLog.Progress(GameLogTags.Video, "해상도 적용: {0}x{1}, 모드: {2}", ResolutionX, ResolutionY, ScreenMode);
        }

        public void ResetResolution()
        {
            ResolutionX = DefaultResolution.x;
            ResolutionY = DefaultResolution.y;

            GamePrefs.SetInt(GamePrefTypes.OPTION_RESOLUTION_X, ResolutionX);
            GamePrefs.SetInt(GamePrefTypes.OPTION_RESOLUTION_Y, ResolutionY);

            ApplyResolution();
            SetResolutionIndex();
        }

        public void RefreshScreenMode()
        {
            if (IsFullScreen)
            {
                if (IsBorderless)
                {
                    ScreenMode = FullScreenMode.FullScreenWindow;
                }
                else
                {
                    ScreenMode = FullScreenMode.ExclusiveFullScreen;
                }
            }
            else
            {
                ScreenMode = FullScreenMode.Windowed;
            }

            GameLog.Progress(GameLogTags.Video, "스크린 모드 갱신: {0}", ScreenMode);
        }

        public void RefreshResolutionRate()
        {
            float rateX = (float)ResolutionX / Screen.width;
            float rateY = (float)ResolutionY / Screen.height;

            ResolutionRate = new Vector2(rateX, rateY);
        }

        public void ResetFullScreen()
        {
            IsFullScreen = GameDefine.DEFAULT_GAME_OPTION_VIDEO_FULL_SCREEN;
            GamePrefs.SetBool(GamePrefTypes.OPTION_USE_FULLSCREEN, IsFullScreen);
        }

        public void ResetBorderless()
        {
            IsBorderless = GameDefine.DEFAULT_GAME_OPTION_VIDEO_BORDERLESS;
            GamePrefs.SetBool(GamePrefTypes.OPTION_USE_BORDERLESS, IsBorderless);
        }

        public Vector2Int GetDisplaySize(int index)
        {
            if (_displayInfos != null && _displayInfos.Count > index)
            {
                DisplayInfo display = _displayInfos[index];
                return new Vector2Int(display.width, display.height);
            }

            return Vector2Int.zero;
        }

        public bool TryPrevDisplay()
        {
            int newIndex;

            if (DisplayCurrentIndex == 0)
            {
                newIndex = _displayInfos.Count - 1;
            }
            else
            {
                newIndex = DisplayCurrentIndex - 1;
            }

            if (DisplayCurrentIndex != newIndex)
            {
                DisplayCurrentIndex = newIndex;
                return true;
            }

            return false;
        }

        public bool TryNextDisplay()
        {
            int newIndex;

            if (DisplayCurrentIndex >= _displayInfos.Count - 1)
            {
                newIndex = 0;
            }
            else
            {
                newIndex = DisplayCurrentIndex + 1;
            }

            if (DisplayCurrentIndex != newIndex)
            {
                DisplayCurrentIndex = newIndex;
                return true;
            }

            return false;
        }

        public IEnumerator ProcessMoveDisplay()
        {
            Vector2Int center = new Vector2Int(CurrentDisplay.width, CurrentDisplay.height) / 2;
            yield return Screen.MoveMainWindowTo(CurrentDisplay, center);
        }

        public void OnMoveDisplay()
        {
            LoadResolutions();
            SetResolutionIndex();
        }
    }
}
#endif
