using LastDawn.Core;
using LastDawn.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>
    /// Pausa (Esc: Continuar, Reiniciar nivel, Menú principal) y pantalla de reintento
    /// (Reintentar, Menú principal) de la escena del nivel (Nivel1Bunker.md §13).
    /// </summary>
    public class GameMenus : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] GameObject pausePanel;
        [SerializeField] MenuList pauseMenu;
        [SerializeField] GameObject retryPanel;
        [SerializeField] MenuList retryMenu;
        [SerializeField] OptionsMenu options;

        InputAction _pause;
        LevelFlow _flow;
        GameObject _pauseOptionsRoot;
        MainMenu _pauseOptionsView;
        RawImage[] _pauseLabels;
        RectTransform _pauseMarker;
        RectTransform _retryKey;
        RawImage[] _retryLabels;
        int _retrySelection = -1;
        int _shownSelection = -1;

        static readonly Color SelectedColor = new Color32(238, 164, 91, 255);
        static readonly Color NormalColor = new Color32(247, 244, 234, 255);

        public bool IsPaused { get; private set; }
        public bool IsRetryShown => retryPanel != null && retryPanel.activeSelf;
        public MenuList PauseMenu => pauseMenu;
        public MenuList RetryMenu => retryMenu;

        /// <summary>Bloqueo externo de la pausa (cinemáticas finales, título del capítulo).</summary>
        public bool PauseBlocked { get; set; }

        public void Configure(InputActionAsset asset, GameObject pause, MenuList pauseList, GameObject retry, MenuList retryList, OptionsMenu optionsMenu)
        {
            options = optionsMenu;
            actions = asset;
            pausePanel = pause;
            pauseMenu = pauseList;
            retryPanel = retry;
            retryMenu = retryList;
        }

        void Awake()
        {
            foreach (var bar in FindObjectsByType<HealthBarUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                bar.gameObject.SetActive(true);
            pausePanel.SetActive(false);
            retryPanel.SetActive(false);
            pauseMenu.Bind(Resume, OpenOptions, RestartLevel, GoToMainMenu);
            retryMenu.Bind(RestartLevel, GoToMainMenu);
            BuildPauseVisual();
            BuildRetryVisual();
        }

        void OnEnable()
        {
            if (actions != null)
            {
                var map = actions.FindActionMap("Global", true);
                _pause = map.FindAction("Pause", true);
                map.Enable();
            }
        }

        void Start()
        {
            _flow = LevelFlow.Instance;
            if (_flow != null) _flow.Defeated += ShowRetry;
        }

        void OnDestroy()
        {
            if (_flow != null) _flow.Defeated -= ShowRetry;
            Time.timeScale = 1f; // nunca dejar el juego congelado al salir de la escena
        }

        void Update()
        {
            if (_pause != null && _pause.WasPressedThisFrame() && !ReferenceOptionsOpen) TogglePause();
        }

        bool ReferenceOptionsOpen => _pauseOptionsRoot != null && _pauseOptionsRoot.activeSelf;

        void LateUpdate()
        {
            if (IsPaused && pausePanel.activeSelf) RefreshPauseSelection();
            if (IsRetryShown) RefreshRetrySelection();
        }

        public void TogglePause()
        {
            if (ReferenceOptionsOpen) { _pauseOptionsView.HandleBackFromPause(); return; }
            if (options != null && options.HandleBack()) return;
            if (IsRetryShown || (_flow != null && _flow.IsDefeated)) return;
            if (IsPaused) Resume();
            else if (!PauseBlocked) Pause();
        }

        void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            SetPlayersInput(false);
            pausePanel.SetActive(true);
            pauseMenu.Select(0);
        }

        public void OpenOptions()
        {
            pauseMenu.enabled = false;
            pausePanel.SetActive(false);
            if (_pauseOptionsRoot == null) BuildReferenceOptions();
            _pauseOptionsRoot.SetActive(true);
        }

        void BuildReferenceOptions()
        {
            _pauseOptionsRoot = new GameObject("PauseReferenceOptions", typeof(RectTransform),
                typeof(Canvas), typeof(CanvasScaler));
            _pauseOptionsRoot.SetActive(false);
            _pauseOptionsRoot.transform.SetParent(pausePanel.transform.parent, false);
            // Lienzo anidado: ignora ScreenSpaceOverlay y su escalador y toma el tamaño de su RectTransform (100x100
            // centrado por defecto, de ahí que las opciones salieran en un recuadro). Se estira a toda la pantalla.
            var rootRect = (RectTransform)_pauseOptionsRoot.transform;
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = rootRect.offsetMax = Vector2.zero;
            var canvas = _pauseOptionsRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 1000;
            var scaler = _pauseOptionsRoot.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1376, 768);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            var view = new GameObject("ReferenceOptionsView", typeof(RectTransform));
            view.transform.SetParent(_pauseOptionsRoot.transform, false);
            _pauseOptionsView = view.AddComponent<MainMenu>();
            _pauseOptionsView.ConfigureForPause(actions, pauseMenu, options, options.Rebind, CloseReferenceOptions);
        }

        void CloseReferenceOptions()
        {
            _pauseOptionsRoot.SetActive(false);
            pausePanel.SetActive(true);
            pauseMenu.enabled = true;
            pauseMenu.Select(1);
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
            SetPlayersInput(true);
        }

        /// <summary>Suscriptor de <see cref="LevelFlow.Defeated"/>: muestra la pantalla de reintento.</summary>
        bool ShowRetry()
        {
            if (IsPaused) Resume();
            Time.timeScale = 0f;
            SetPlayersInput(false);
            retryPanel.SetActive(true);
            retryMenu.Select(0);
            return true;
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            if (_flow != null) _flow.Restart();
            else LevelFlow.ReloadActiveScene();
        }

        public void GoToMainMenu()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            MainMenu.OpenMenuOnNextLoad();
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        static void SetPlayersInput(bool enabled)
        {
            foreach (var input in FindObjectsByType<KeyboardPlayerInput>(FindObjectsSortMode.None))
                input.SetInputEnabled(enabled);
        }

        void BuildPauseVisual()
        {
            var names = new[] { "PauseContinue", "PauseOptions", "PauseRestart", "PauseMainMenu" };
            var background = Resources.Load<Texture2D>("PauseMenu/PauseBackground");
            var title = Resources.Load<Texture2D>("PauseMenu/PauseTitle");
            var marker = Resources.Load<Texture2D>("PauseMenu/PauseMarker");
            var labels = new Texture2D[names.Length];
            for (var i = 0; i < labels.Length; i++)
                labels[i] = Resources.Load<Texture2D>("PauseMenu/" + names[i]);
            if (background == null || title == null || marker == null || System.Array.Exists(labels, t => t == null))
                return;

            foreach (var graphic in pausePanel.GetComponentsInChildren<Graphic>(true)) graphic.enabled = false;
            var root = new GameObject("PausePixelArt", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            root.transform.SetParent(pausePanel.transform, false);
            root.transform.SetAsLastSibling();
            var rect = (RectTransform)root.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = root.GetComponent<RawImage>();
            image.texture = background;
            image.raycastTarget = false;
            background.filterMode = FilterMode.Point;

            AddArt(rect, title, 930, 320, 150, 40);
            _pauseMarker = (RectTransform)AddArt(rect, marker, 858, 378, 66, 60).transform;
            _pauseLabels = new RawImage[labels.Length];
            for (var i = 0; i < labels.Length; i++)
                _pauseLabels[i] = AddArt(rect, labels[i], 930, 394 + i * 33,
                    Mathf.RoundToInt(labels[i].width * 1.65f), 26);
            RefreshPauseSelection();
        }

        void BuildRetryVisual()
        {
            var header = Resources.Load<Texture2D>("GameOver/GameOverHeader");
            var restart = Resources.Load<Texture2D>("GameOver/GameOverRestart");
            var main = Resources.Load<Texture2D>("GameOver/GameOverMainMenu");
            var key = Resources.Load<Texture2D>("GameOver/GameOverKey");
            if (header == null || restart == null || main == null || key == null) return;

            foreach (var graphic in retryPanel.GetComponentsInChildren<Graphic>(true)) graphic.enabled = false;
            var shade = new GameObject("GameOverShade", typeof(RectTransform), typeof(Image));
            shade.transform.SetParent(retryPanel.transform, false);
            var shadeRect = (RectTransform)shade.transform;
            shadeRect.anchorMin = Vector2.zero;
            shadeRect.anchorMax = Vector2.one;
            shadeRect.offsetMin = shadeRect.offsetMax = Vector2.zero;
            var shadeImage = shade.GetComponent<Image>();
            shadeImage.color = new Color(0f, 0f, 0f, 0.58f);
            shadeImage.raycastTarget = false;

            var artRoot = new GameObject("GameOverArt", typeof(RectTransform));
            artRoot.transform.SetParent(retryPanel.transform, false);
            var root = (RectTransform)artRoot.transform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = root.offsetMax = Vector2.zero;
            AddArt(root, header, 493, 100, 390, 325);
            _retryLabels = new[]
            {
                AddArt(root, restart, 598, 470, 180, 42),
                AddArt(root, main, 583, 530, 210, 42)
            };
            _retryKey = (RectTransform)AddArt(root, key, 530, 469, 48, 43).transform;
            RefreshRetrySelection();
        }

        void RefreshRetrySelection()
        {
            if (_retryLabels == null || _retrySelection == retryMenu.Selected) return;
            _retrySelection = retryMenu.Selected;
            _retryLabels[0].color = _retrySelection == 0 ? SelectedColor : NormalColor;
            _retryLabels[1].color = _retrySelection == 1 ? SelectedColor : NormalColor;
            Place(_retryKey, 530, _retrySelection == 0 ? 469 : 529, 48, 43);
        }

        void RefreshPauseSelection()
        {
            if (_pauseLabels == null || _shownSelection == pauseMenu.Selected) return;
            _shownSelection = pauseMenu.Selected;
            for (var i = 0; i < _pauseLabels.Length; i++)
                _pauseLabels[i].color = i == _shownSelection ? SelectedColor : NormalColor;
            Place(_pauseMarker, 858, 378 + _shownSelection * 33, 66, 60);
        }

        static RawImage AddArt(RectTransform parent, Texture2D texture, int x, int y, int width, int height)
        {
            texture.filterMode = FilterMode.Point;
            var item = new GameObject(texture.name, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
            item.transform.SetParent(parent, false);
            Place((RectTransform)item.transform, x, y, width, height);
            var image = item.GetComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        static void Place(RectTransform rect, int x, int y, int width, int height)
        {
            rect.anchorMin = new Vector2(x / 1376f, 1f - (y + height) / 768f);
            rect.anchorMax = new Vector2((x + width) / 1376f, 1f - y / 768f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
