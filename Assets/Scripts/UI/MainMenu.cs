using System.Collections.Generic;
using LastDawn.Core;
using LastDawn.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>The six reference screens, with live settings and keyboard bindings.</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] MenuList menu;
        [SerializeField] GameObject controlsPanel;
        [SerializeField] OptionsMenu options;
        [SerializeField] Text lockedHint;

        enum Page { Start, Menu, Options, Controls, Keys, Credits, Levels }
        static readonly string[] Art = { "Start", "Menu", "Options", "Controls", "ConfigureKeys", "Credits", "LevelSelect" };
        static readonly int[] OptionSourceRows = { 0, 2, 3, 4, 5 };
        static readonly string[] ActionsEn = { "MOVE LEFT", "MOVE RIGHT", "JUMP", "ATTACK / SHOOT", "INTERACT (HOLD)", "CROUCH (HOLD)" };
        static readonly Color White = new Color32(247, 244, 234, 255);
        static readonly Color Amber = new Color32(238, 164, 91, 255);

        static bool _openMenuOnNextLoad;
        bool _embeddedInPause;
        System.Action _returnToPause;

        InputAction _up, _down, _left, _right, _confirm, _back;
        RebindMenu _rebind;
        Page _page;
        int _selected;
        int _player;
        int _shownFrame;
        Font _font;
        Texture2D[] _screens;
        Texture2D _menuClean;
        Texture2D _optionsClean;
        Texture2D _controlsClean;
        Texture2D _keysClean;
        Texture2D _keySmall;
        Texture2D _keyMedium;
        Texture2D _keyLong;
        Texture2D[] _keyActions;
        Texture2D[] _playerTabs;
        readonly Dictionary<string, Texture2D> _pixelTextCache = new Dictionary<string, Texture2D>();
        Texture2D _menuMarker;
        Texture2D[] _menuLabels;
        Texture2D[] _optionRows;
        Texture2D _vibrationOn;
        Texture2D _volumeNumbers;
        RectTransform _visualRoot;
        RectTransform _overlay;
        RawImage _image;
        string _visualState;
        string _hint;
        float _hintUntil;

        public bool ControlsShown => _page == Page.Controls;
        public bool StartScreenVisible => _page == Page.Start;

        public static void OpenMenuOnNextLoad() => _openMenuOnNextLoad = true;

        public void ConfigureForPause(InputActionAsset asset, MenuList list, OptionsMenu optionsMenu,
            RebindMenu rebindMenu, System.Action returnToPause)
        {
            actions = asset;
            menu = list;
            options = optionsMenu;
            _rebind = rebindMenu;
            _embeddedInPause = true;
            _returnToPause = returnToPause;
        }

        public void HandleBackFromPause() => Back();

        public void Configure(InputActionAsset asset, MenuList list, GameObject controls, OptionsMenu optionsMenu, Text level2Hint = null)
        {
            actions = asset;
            menu = list;
            controlsPanel = controls;
            options = optionsMenu;
            lockedHint = level2Hint;
        }

        void Awake()
        {
            if (!_embeddedInPause) Time.timeScale = 1f;
            var canvas = GetComponentInParent<Canvas>();
            foreach (var graphic in canvas.GetComponentsInChildren<Graphic>(true)) graphic.enabled = false;
            if (controlsPanel != null) controlsPanel.SetActive(false);
            if (lockedHint != null) lockedHint.gameObject.SetActive(false);
            _rebind ??= GetComponentInChildren<RebindMenu>(true);
            KeyboardPlayerInput.ApplySavedBindings(actions);
            _screens = new Texture2D[Art.Length];
            for (var i = 0; i < Art.Length; i++)
            {
                _screens[i] = Resources.Load<Texture2D>("MenuReference/" + Art[i]);
                if (_screens[i] != null) _screens[i].filterMode = FilterMode.Point;
            }
            _volumeNumbers = Resources.Load<Texture2D>("MenuReference/VolumeNumbers");
            if (_volumeNumbers != null) _volumeNumbers.filterMode = FilterMode.Point;
            PrepareReferenceArt();
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) _font = Font.CreateDynamicFontFromOSFont("Arial", 24);
            _page = _embeddedInPause ? Page.Options : _openMenuOnNextLoad ? Page.Menu : Page.Start;
            if (!_embeddedInPause) _openMenuOnNextLoad = false;
            if (_embeddedInPause) _shownFrame = Time.frameCount;
            var visual = new GameObject("ReferenceMenu", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            visual.transform.SetParent(canvas.transform, false);
            visual.transform.SetAsLastSibling();
            _visualRoot = (RectTransform)visual.transform;
            Stretch(_visualRoot);
            _image = visual.GetComponent<RawImage>();
            _image.raycastTarget = false;
            RebuildVisual();
        }

        void Start()
        {
            menu.enabled = false;
            options.Menu.enabled = false;
            if (_rebind != null) _rebind.Menu.enabled = false;
            if (!_embeddedInPause) LastDawn.Audio.AudioManager.PlayMusic("music_menu");
        }

        void OnEnable()
        {
            if (actions == null) return;
            var map = actions.FindActionMap("Global", true);
            _up = map.FindAction("Up", true);
            _down = map.FindAction("Down", true);
            _left = map.FindAction("Left", true);
            _right = map.FindAction("Right", true);
            _confirm = map.FindAction("Confirm", true);
            _back = map.FindAction("Pause", true);
            map.Enable();
        }

        void Update()
        {
            if (menu.enabled) menu.enabled = false;
            if (options.Menu.enabled) options.Menu.enabled = false;
            if (_rebind != null && _rebind.Menu.enabled) _rebind.Menu.enabled = false;
            if (_page == Page.Keys && _rebind != null && (_rebind.IsWaitingForKey || _rebind.JustFinished)) return;
            if (Time.frameCount == _shownFrame) return;
            if (_page == Page.Start)
            {
                if (_confirm.WasPressedThisFrame() || Clicked()) SetPage(Page.Menu);
                return;
            }
            if (_back.WasPressedThisFrame()) { Back(); return; }
            if (_up.WasPressedThisFrame()) Move(-1);
            if (_down.WasPressedThisFrame()) Move(1);
            if (_left.WasPressedThisFrame()) Adjust(-1);
            if (_right.WasPressedThisFrame()) Adjust(1);
            if (_confirm.WasPressedThisFrame()) Confirm();
            if (Clicked()) PointerClick();
            if (_hint != null && Time.unscaledTime > _hintUntil) _hint = null;
        }

        static bool Clicked() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        void PointerClick()
        {
            var point = Mouse.current.position.ReadValue();
            var x = point.x * 1376f / Screen.width;
            var y = (Screen.height - point.y) * 768f / Screen.height;
            if (y > 690) { Back(); return; }
            switch (_page)
            {
                case Page.Menu:
                    if (x < 850 || y < 388 || y > 590) return;
                    _selected = Mathf.Clamp(Mathf.FloorToInt((y - 392) / 33), 0, 5);
                    Confirm();
                    break;
                case Page.Levels:
                    if (x < 850 || y < 388 || y > 525) return;
                    _selected = Mathf.Clamp(Mathf.FloorToInt((y - 392) / 44), 0, 2);
                    Confirm();
                    break;
                case Page.Options:
                    if (x < 270 || x > 1110 || y < 341 || y > 575) return;
                    _selected = Mathf.Clamp(Mathf.RoundToInt((y - 366) / 46), 0, 4);
                    if (_selected == 0 || _selected == 4) Confirm();
                    else Adjust(x < 985 ? -1 : 1);
                    break;
                case Page.Controls:
                    if (x > 1240 && y > 610 && y < 690) OpenConfigure();
                    break;
                case Page.Keys:
                    if (y > 155 && y < 225) { _player = x < 680 ? 0 : 1; return; }
                    if (y > 630 && y < 690)
                    {
                        _selected = x < 690 ? 6 : 7;
                        Confirm();
                        return;
                    }
                    if (x > 840 && y > 250 && y < 620)
                    {
                        _selected = Mathf.Clamp(Mathf.RoundToInt((y - 285) / 60), 0, 5);
                        Confirm();
                    }
                    break;
            }
        }

        void Move(int direction)
        {
            if (_page != Page.Menu && _page != Page.Options && _page != Page.Keys && _page != Page.Levels) return;
            var count = _page == Page.Options ? 5 : _page == Page.Keys ? 8 : _page == Page.Levels ? 3 : 6;
            _selected = (_selected + direction + count) % count;
            LastDawn.Audio.AudioManager.Play("ui_move");
        }

        void Adjust(int direction)
        {
            if (_page == Page.Keys) { _player = 1 - _player; _selected = 0; return; }
            if (_page != Page.Options) return;
            switch (_selected)
            {
                case 1: options.OnAdjust(1, direction); return;
                case 2: options.OnAdjust(2, direction); return;
                case 3:
                    var settings = GameSettings.Current;
                    settings.vibration = direction > 0;
                    settings.Save();
                    return;
                default: return;
            }
        }

        void Confirm()
        {
            LastDawn.Audio.AudioManager.Play("ui_confirm");
            switch (_page)
            {
                case Page.Menu:
                    switch (_selected)
                    {
                        case 0: Play(); break;
                        case 1: OpenOptions(); break;
                        case 2: break; // INTRO
                        case 3: SetPage(Page.Credits); break;
                        case 4: Quit(); break;
                        case 5: _selected = 0; SetPage(Page.Levels); break;
                    }
                    break;
                case Page.Levels:
                    SceneManager.LoadScene(_selected == 0 ? SceneNames.Level1 :
                        _selected == 1 ? SceneNames.Level2 : SceneNames.Level3);
                    break;
                case Page.Options:
                    if (_selected == 0) ShowControls();
                    else if (_selected == 4) OpenConfigure();
                    else Adjust(_selected == 3 && GameSettings.Current.vibration ? -1 : 1);
                    break;
                case Page.Controls:
                    OpenConfigure();
                    break;
                case Page.Keys:
                    if (_selected == 6) { _rebind.ApplyChanges(); Back(); }
                    else if (_selected == 7) _rebind.ResetAll();
                    else _rebind.StartRebind(_player * 6 + _selected);
                    break;
            }
        }

        public void OpenOptions()
        {
            if (!options.IsOpen) options.Open(() => { });
            _selected = 3;
            SetPage(Page.Options);
        }

        public void Play() => SceneManager.LoadScene(SceneNames.Level1);

        public void PlayLevel2()
        {
            if (SaveSystem.Load().IsUnlocked(2)) SceneManager.LoadScene(SceneNames.Level2);
            else { _hint = "COMPLETE LEVEL 1"; _hintUntil = Time.unscaledTime + 2.5f; }
        }

        public void ShowControls() => SetPage(Page.Controls);
        public void HideControls() => SetPage(_embeddedInPause || options.IsOpen ? Page.Options : Page.Menu);

        void OpenConfigure()
        {
            if (!_embeddedInPause && !options.IsOpen) options.Open(() => { });
            if (!_rebind.IsOpen)
            {
                if (_embeddedInPause) _rebind.Open(() => { }, true);
                else options.OpenControls(true);
            }
            _player = 0;
            _selected = 0;
            SetPage(Page.Keys);
        }

        void Back()
        {
            LastDawn.Audio.AudioManager.Play("ui_back");
            switch (_page)
            {
                case Page.Menu: SetPage(Page.Start); break;
                case Page.Levels: _selected = 5; SetPage(Page.Menu); break;
                case Page.Options:
                    if (_embeddedInPause) _returnToPause?.Invoke();
                    else { options.Close(); SetPage(Page.Menu); }
                    break;
                case Page.Controls: HideControls(); break;
                case Page.Keys: _rebind.Close(); _selected = 4; SetPage(Page.Options); break;
                case Page.Credits: SetPage(Page.Menu); break;
            }
        }

        void SetPage(Page page)
        {
            _page = page;
            _shownFrame = Time.frameCount;
        }

        void LateUpdate()
        {
            var settings = GameSettings.Current;
            var state = _page + ":" + _selected + ":" + _player + ":" +
                settings.musicVolume + ":" + settings.sfxVolume + ":" +
                settings.bindingOverrides + ":" + settings.vibration + ":" +
                (_page == Page.Keys ? CurrentBindings() : "") + ":" +
                (_rebind != null && _rebind.IsWaitingForKey) + ":" + _hint;
            if (state == _visualState) return;
            _visualState = state;
            RebuildVisual();
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void OnDestroy()
        {
            if (_menuClean != null) Destroy(_menuClean);
            if (_optionsClean != null) Destroy(_optionsClean);
            if (_vibrationOn != null) Destroy(_vibrationOn);
            if (_controlsClean != null) Destroy(_controlsClean);
            if (_keysClean != null) Destroy(_keysClean);
            if (_keySmall != null) Destroy(_keySmall);
            if (_keyMedium != null) Destroy(_keyMedium);
            if (_keyLong != null) Destroy(_keyLong);
            if (_keyActions != null)
                foreach (var texture in _keyActions) if (texture != null) Destroy(texture);
            if (_playerTabs != null)
                foreach (var texture in _playerTabs) if (texture != null) Destroy(texture);
            foreach (var texture in _pixelTextCache.Values) if (texture != null) Destroy(texture);
            if (_menuMarker != null) Destroy(_menuMarker);
            if (_menuLabels != null)
                foreach (var texture in _menuLabels) if (texture != null) Destroy(texture);
            if (_optionRows != null)
                foreach (var texture in _optionRows) if (texture != null) Destroy(texture);
        }

        void RebuildVisual()
        {
            if (_screens == null || _screens[(int)_page] == null) return;
            _image.texture = _page == Page.Menu && _selected != 0 ? _menuClean :
                _page == Page.Options ? _optionsClean :
                _page == Page.Controls && !DefaultBindings() ? _controlsClean :
                _page == Page.Keys ? _keysClean : _screens[(int)_page];
            if (_overlay != null)
            {
                _overlay.gameObject.SetActive(false);
                Destroy(_overlay.gameObject);
            }
            var layer = new GameObject("LiveLabels", typeof(RectTransform));
            layer.transform.SetParent(_visualRoot, false);
            _overlay = (RectTransform)layer.transform;
            Stretch(_overlay);
            void Label(string text, float x, float y, float w, float h, int size, Color color, bool center = false)
            {
                var obj = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
                obj.transform.SetParent(_overlay, false);
                Place((RectTransform)obj.transform, x, y, w, h);
                var label = obj.GetComponent<Text>();
                label.font = _font;
                label.fontSize = Mathf.Max(8, Mathf.RoundToInt(size * 360f / 768f));
                label.fontStyle = FontStyle.Bold;
                label.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
                label.color = color;
                label.text = text;
                label.horizontalOverflow = HorizontalWrapMode.Overflow;
                label.raycastTarget = false;
            }
            void Sprite(Texture2D texture, float x, float y, float w, float h, Color tint)
            {
                if (texture == null) return;
                var obj = new GameObject("PixelArt", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
                obj.transform.SetParent(_overlay, false);
                Place((RectTransform)obj.transform, x, y, w, h);
                var image = obj.GetComponent<RawImage>();
                image.texture = texture;
                image.color = tint;
                image.raycastTarget = false;
            }
            void PixelText(string value, float centerX, float centerY, float maxWidth, Color tint, int scale = 3)
            {
                var texture = PixelLetters(value);
                var width = Mathf.Min(maxWidth, texture.width * scale);
                Sprite(texture, centerX - width / 2f, centerY - texture.height * scale / 2f,
                    width, texture.height * scale, tint);
            }
            void MenuText(string value, float centerX, float centerY, Color tint)
            {
                // Same dark offset outline and warm highlight as the reference menu labels.
                PixelText(value, centerX + 2, centerY + 2, 190, new Color32(8, 13, 19, 255), 3);
                PixelText(value, centerX, centerY, 190, tint, 3);
            }
            void Key(string value, float x, float y, bool selected = false)
            {
                var wide = value.Length > 7;
                var medium = value.Length > 2 && !wide;
                var texture = wide ? _keyLong : medium ? _keyMedium : _keySmall;
                var width = wide ? 168 : medium ? 108 : 68;
                Sprite(texture, x, y, width, 42, Color.white);
                PixelText(value, x + width / 2f, y + 18, width - 13,
                    selected ? Amber : White, wide || medium ? 2 : 3);
            }
            void Volume(float volume, float y)
            {
                if (_volumeNumbers == null) return;
                var index = 10 - Mathf.Clamp(Mathf.RoundToInt(volume * 10f), 0, 10);
                var obj = new GameObject("VolumeNumber", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
                obj.transform.SetParent(_overlay, false);
                Place((RectTransform)obj.transform, 965, y, 64, 26);
                var image = obj.GetComponent<RawImage>();
                image.texture = _volumeNumbers;
                image.uvRect = new Rect(0, 1f - (index + 1) / 11f, 1, 1f / 11f);
                image.raycastTarget = false;
            }
            if (_page == Page.Menu)
            {
                if (_selected == 0)
                {
                    MenuText("LEVEL SELECT", 1025, 574, White);
                    return;
                }
                Sprite(_menuLabels[0], 930, 392, 220, 32, White);
                if (_selected < 5)
                    Sprite(_menuLabels[_selected], 930, 392 + _selected * 33, 220, 32, Amber);
                MenuText("LEVEL SELECT", 1025, 574, _selected == 5 ? Amber : White);
                Sprite(_menuMarker, 858, 378 + _selected * 33, 66, 60, Color.white);
            }
            else if (_page == Page.Levels)
            {
                PixelText("LEVEL SELECT", 1025, 342, 190, White, 3);
                for (var i = 0; i < 3; i++)
                    PixelText("LEVEL " + (i + 1), 1025, 410 + i * 44, 150,
                        i == _selected ? Amber : White, 3);
                Sprite(_menuMarker, 878, 388 + _selected * 44, 48, 44, Color.white);
            }
            else if (_page == Page.Options)
            {
                for (var i = 0; i < _optionRows.Length; i++)
                    Sprite(_optionRows[i], 282, 346 + i * 46, 820, 40, i == _selected ? Amber : White);
                Volume(GameSettings.Current.musicVolume, 401);
                Volume(GameSettings.Current.sfxVolume, 447);
                if (GameSettings.Current.vibration)
                    Sprite(_vibrationOn, 940, 484, 125, 40, _selected == 3 ? Amber : White);
                else PixelText("< OFF >", 1000, 502, 130, _selected == 3 ? Amber : White);
            }
            else if (_page == Page.Controls)
            {
                if (DefaultBindings()) return;
                for (var p = 0; p < 2; p++)
                for (var i = 0; i < 6; i++)
                {
                    Key(Binding(p * 6 + i), p == 0 ? 558 : 1027, 308 + i * 45);
                }
            }
            else if (_page == Page.Keys)
            {
                Sprite(_playerTabs[0], 440, 170, 125, 44, _player == 0 ? Amber : White);
                Sprite(_playerTabs[1], 775, 170, 125, 44, _player == 1 ? Amber : White);
                for (var i = 0; i < 6; i++)
                {
                    Sprite(_keyActions[i], 278, 265 + i * 60, 340, 40,
                        i == _selected ? Amber : White);
                    Key(_rebind != null && _rebind.IsWaitingForKey && i == _selected ? "..." : Binding(_player * 6 + i),
                        938, 262 + i * 60, i == _selected);
                }
                PixelText("APPLY", 550, 664, 150, _selected == 6 ? Amber : White);
                PixelText("DEFAULT", 800, 664, 180, _selected == 7 ? Amber : White);
            }
            if (_hint != null) Label(_hint, 700, 610, 450, 40, 23, Amber);
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(x / 1376f, 1f - (y + height) / 768f);
            rect.anchorMax = new Vector2((x + width) / 1376f, 1f - y / 768f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        void PrepareReferenceArt()
        {
            var menuArt = Readable(_screens[(int)Page.Menu]);
            var menuPixels = menuArt.GetPixels32();
            var menuClean = (Color32[])menuPixels.Clone();
            for (var y = 378; y < 438; y++)
            for (var x = 858; x < 924; x++)
                menuClean[PixelIndex(x, y, menuArt.width, menuArt.height)] =
                    menuPixels[PixelIndex(x + 340, y, menuArt.width, menuArt.height)];
            _menuClean = TextureFromPixels(menuClean, menuArt.width, menuArt.height);
            _menuMarker = Crop(menuPixels, menuArt.width, menuArt.height, 858, 378, 66, 60);
            _menuLabels = new Texture2D[5];
            for (var i = 0; i < _menuLabels.Length; i++)
                _menuLabels[i] = ExtractLetters(menuPixels, menuArt.width, menuArt.height, 930, 392 + i * 33, 220, 32, false);

            var optionsArt = Readable(_screens[(int)Page.Options]);
            var optionsPixels = optionsArt.GetPixels32();
            var clean = (Color32[])optionsPixels.Clone();
            for (var row = 0; row < 7; row++)
            for (var y = 300 + row * 46; y < 340 + row * 46; y++)
            {
                for (var x = 278; x < 575; x++)
                    clean[PixelIndex(x, y, optionsArt.width, optionsArt.height)] =
                        BackgroundSample(optionsPixels, optionsArt.width, optionsArt.height, x, y);
                for (var x = 790; x < 1080; x++)
                    clean[PixelIndex(x, y, optionsArt.width, optionsArt.height)] =
                        BackgroundSample(optionsPixels, optionsArt.width, optionsArt.height, x, y);
            }
            _optionsClean = TextureFromPixels(clean, optionsArt.width, optionsArt.height);
            _optionRows = new Texture2D[OptionSourceRows.Length];
            for (var i = 0; i < _optionRows.Length; i++)
            {
                var sourceRow = OptionSourceRows[i];
                _optionRows[i] = ExtractLetters(optionsPixels, optionsArt.width, optionsArt.height,
                    282, 300 + sourceRow * 46, 820, 40, i == 1 || i == 2, true, i >= 3);
            }
            _vibrationOn = ExtractLetters(optionsPixels, optionsArt.width, optionsArt.height,
                940, 484, 125, 40, false);

            var controlsArt = Readable(_screens[(int)Page.Controls]);
            var controlsPixels = controlsArt.GetPixels32();
            var controlsClean = (Color32[])controlsPixels.Clone();
            for (var i = 0; i < 6; i++)
            {
                EraseArea(controlsClean, controlsPixels, controlsArt.width, controlsArt.height,
                    540, 304 + i * 45, 124, 44);
                EraseArea(controlsClean, controlsPixels, controlsArt.width, controlsArt.height,
                    1020, 304 + i * 45, 188, 44);
            }
            _controlsClean = TextureFromPixels(controlsClean, controlsArt.width, controlsArt.height);
            _keySmall = BlankKey(controlsPixels, controlsArt.width, controlsArt.height, 558, 308, 70, 40);
            _keyMedium = BlankKey(controlsPixels, controlsArt.width, controlsArt.height, 546, 399, 106, 40);
            _keyLong = BlankKey(controlsPixels, controlsArt.width, controlsArt.height, 1027, 308, 165, 40);

            var keysArt = Readable(_screens[(int)Page.Keys]);
            var keysPixels = keysArt.GetPixels32();
            var keysClean = (Color32[])keysPixels.Clone();
            EraseArea(keysClean, keysPixels, keysArt.width, keysArt.height, 425, 160, 505, 56);
            _playerTabs = new[]
            {
                ExtractLetters(keysPixels, keysArt.width, keysArt.height, 440, 170, 125, 44, false),
                ExtractLetters(keysPixels, keysArt.width, keysArt.height, 775, 170, 125, 44, false)
            };
            _keyActions = new Texture2D[6];
            for (var i = 0; i < 6; i++)
            {
                _keyActions[i] = ExtractLetters(keysPixels, keysArt.width, keysArt.height,
                    278, 265 + i * 60, 340, 40, false, false);
                EraseArea(keysClean, keysPixels, keysArt.width, keysArt.height,
                    270, 258 + i * 60, 355, 52);
                EraseArea(keysClean, keysPixels, keysArt.width, keysArt.height,
                    885, 258 + i * 60, 165, 52);
            }
            _keysClean = TextureFromPixels(keysClean, keysArt.width, keysArt.height);
            Destroy(menuArt);
            Destroy(optionsArt);
            Destroy(controlsArt);
            Destroy(keysArt);
        }

        static void EraseArea(Color32[] result, Color32[] original, int width, int height,
            int left, int top, int areaWidth, int areaHeight)
        {
            for (var y = top; y < top + areaHeight; y++)
            for (var x = left; x < left + areaWidth; x++)
                result[PixelIndex(x, y, width, height)] =
                    original[PixelIndex(20 + (x - left) % 230, y, width, height)];
        }

        static Texture2D BlankKey(Color32[] source, int sourceWidth, int sourceHeight,
            int left, int top, int width, int height)
        {
            var pixels = new Color32[width * height];
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                pixels[PixelIndex(x, y, width, height)] =
                    source[PixelIndex(left + x, top + y, sourceWidth, sourceHeight)];
            for (var y = 7; y < height - 10; y++)
            for (var x = 7; x < width - 7; x++)
                pixels[PixelIndex(x, y, width, height)] = new Color32(78, 78, 78, 255);
            return TextureFromPixels(pixels, width, height);
        }

        Texture2D PixelLetters(string value)
        {
            value = value.ToUpperInvariant();
            if (_pixelTextCache.TryGetValue(value, out var cached)) return cached;
            var width = Mathf.Max(1, value.Length * 6 - 1);
            var pixels = new Color32[width * 7];
            for (var i = 0; i < value.Length; i++)
            {
                var glyph = Glyph(value[i]);
                for (var y = 0; y < 7; y++)
                for (var x = 0; x < 5; x++)
                    if (glyph[y * 5 + x] == '1')
                        pixels[PixelIndex(i * 6 + x, y, width, 7)] = Color.white;
            }
            var texture = TextureFromPixels(pixels, width, 7);
            _pixelTextCache.Add(value, texture);
            return texture;
        }

        static string Glyph(char c)
        {
            switch (c)
            {
                case 'A': return "01110100011000111111100011000110001";
                case 'B': return "11110100011000111110100011000111110";
                case 'C': return "01111100001000010000100001000001111";
                case 'D': return "11110100011000110001100011000111110";
                case 'E': return "11111100001000011110100001000011111";
                case 'F': return "11111100001000011110100001000010000";
                case 'G': return "01111100001000010111100011000101111";
                case 'H': return "10001100011000111111100011000110001";
                case 'I': return "11111001000010000100001000010011111";
                case 'J': return "00111000100001000010100101001001100";
                case 'K': return "10001100101010011000101001001010001";
                case 'L': return "10000100001000010000100001000011111";
                case 'M': return "10001110111010110101100011000110001";
                case 'N': return "10001110011010110011100011000110001";
                case 'O': return "01110100011000110001100011000101110";
                case 'P': return "11110100011000111110100001000010000";
                case 'Q': return "01110100011000110001101011001001101";
                case 'R': return "11110100011000111110101001001010001";
                case 'S': return "01111100001000001110000010000111110";
                case 'T': return "11111001000010000100001000010000100";
                case 'U': return "10001100011000110001100011000101110";
                case 'V': return "10001100011000110001100010101000100";
                case 'W': return "10001100011000110101101011101110001";
                case 'X': return "10001100010101000100010101000110001";
                case 'Y': return "10001100010101000100001000010000100";
                case 'Z': return "11111000010001000100010001000011111";
                case '0': return "01110100011001110101110011000101110";
                case '1': return "00100011000010000100001000010001110";
                case '2': return "01110100010000100010001000100011111";
                case '3': return "11110000010000101110000010000111110";
                case '4': return "00010001100101010010111110001000010";
                case '5': return "11111100001000011110000010000111110";
                case '6': return "01111100001000011110100011000101110";
                case '7': return "11111000010001000100010000100001000";
                case '8': return "01110100011000101110100011000101110";
                case '9': return "01110100011000101111000010000111110";
                case '<': return "00010001000100010000010000010000010";
                case '>': return "01000001000001000001000100010001000";
                case '-': return "00000000000000011111000000000000000";
                case '.': return "00000000000000000000000000110001100";
                case '/': return "00001000010001000100010001000010000";
                case ' ': return "00000000000000000000000000000000000";
                default: return "01110100010001000100001000000000100";
            }
        }

        string CurrentBindings()
        {
            var value = "";
            for (var i = 0; i < 12; i++) value += Binding(i) + ";";
            return value;
        }

        static Texture2D Readable(Texture2D source)
        {
            var previous = RenderTexture.active;
            var temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(source, temporary);
                RenderTexture.active = temporary;
                var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
                copy.Apply();
                return copy;
            }
            finally
            {
                RenderTexture.active = previous == temporary ? null : previous;
                RenderTexture.ReleaseTemporary(temporary);
            }
        }

        static int PixelIndex(int x, int y, int width, int height) => (height - 1 - y) * width + x;

        static Texture2D TextureFromPixels(Color32[] pixels, int width, int height)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.filterMode = FilterMode.Point;
            texture.Apply();
            return texture;
        }

        static Texture2D Crop(Color32[] source, int sourceWidth, int sourceHeight, int left, int top, int width, int height)
        {
            var result = new Color32[width * height];
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                result[PixelIndex(x, y, width, height)] = source[PixelIndex(left + x, top + y, sourceWidth, sourceHeight)];
            return TextureFromPixels(result, width, height);
        }

        static bool LetterPixel(Color32 pixel) =>
            pixel.r > 145 && pixel.g > 140 && pixel.b > 135 ||
            pixel.r > 135 && pixel.g > 75 && pixel.b < 165 && pixel.r > pixel.g * 1.18f;

        static Color32 BackgroundSample(Color32[] pixels, int width, int height, int x, int y)
        {
            var sample = pixels[PixelIndex(575 + (x * 37 + y * 17) % 210, y, width, height)];
            return sample.r > 75 || sample.g > 75 || sample.b > 75
                ? new Color32(35, 35, 35, 255) : sample;
        }

        static Texture2D ExtractLetters(Color32[] source, int sourceWidth, int sourceHeight,
            int left, int top, int width, int height, bool omitVolumeDigits,
            bool skipMiddle = true, bool omitRight = false)
        {
            var result = new Color32[width * height];
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var globalX = left + x;
                if (skipMiddle && width > 300 && x > 270 && x < 500) continue;
                if (omitRight && globalX >= 790) continue;
                if (omitVolumeDigits && globalX >= 980 && globalX <= 1030) continue;
                var pixel = source[PixelIndex(globalX, top + y, sourceWidth, sourceHeight)];
                if (!LetterPixel(pixel)) continue;
                if (x + 2 < width && y + 2 < height)
                    result[PixelIndex(x + 2, y + 2, width, height)] = new Color32(5, 8, 12, 255);
            }
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var globalX = left + x;
                if (skipMiddle && width > 300 && x > 270 && x < 500) continue;
                if (omitRight && globalX >= 790) continue;
                if (omitVolumeDigits && globalX >= 980 && globalX <= 1030) continue;
                var pixel = source[PixelIndex(globalX, top + y, sourceWidth, sourceHeight)];
                if (LetterPixel(pixel)) result[PixelIndex(x, y, width, height)] = new Color32(255, 255, 246, 255);
            }
            return TextureFromPixels(result, width, height);
        }

        string Binding(int index)
        {
            if (_rebind == null || index >= _rebind.Entries.Count) return "?";
            var entry = _rebind.Entries[index];
            var action = actions.FindActionMap(entry.Map, true).FindAction(entry.Action, true);
            return RebindMenu.KeyName(action, entry.BindingIndex).ToUpperInvariant();
        }

        bool DefaultBindings()
        {
            var expected = new[] { "A", "D", "SPACE", "F", "E", "S", "LEFT ARROW", "RIGHT ARROW", "ENTER", "L", "RIGHT SHIFT", "DOWN ARROW" };
            for (var i = 0; i < expected.Length; i++)
                if (Binding(i) != expected[i]) return false;
            return true;
        }
    }
}
