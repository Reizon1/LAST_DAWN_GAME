using LastDawn.Core;
using LastDawn.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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
            pausePanel.SetActive(false);
            retryPanel.SetActive(false);
            pauseMenu.Bind(Resume, OpenOptions, RestartLevel, GoToMainMenu);
            retryMenu.Bind(RestartLevel, GoToMainMenu);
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
            if (_pause != null && _pause.WasPressedThisFrame()) TogglePause();
        }

        public void TogglePause()
        {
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
            options.Open(() => pauseMenu.enabled = true);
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
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        static void SetPlayersInput(bool enabled)
        {
            foreach (var input in FindObjectsByType<KeyboardPlayerInput>(FindObjectsSortMode.None))
                input.SetInputEnabled(enabled);
        }
    }
}
