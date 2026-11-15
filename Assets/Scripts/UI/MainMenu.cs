using LastDawn.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>Menú principal mínimo: Jugar, Nivel 2 (si está desbloqueado), Opciones, Controles y Salir (Nivel1Bunker.md §13).</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] MenuList menu;
        [SerializeField] GameObject controlsPanel;
        [SerializeField] OptionsMenu options;
        [Tooltip("Aviso que aparece si se elige el Nivel 2 sin haberlo desbloqueado.")]
        [SerializeField] Text lockedHint;

        InputAction _back, _confirm;
        int _shownFrame;
        float _hintUntil;

        public bool ControlsShown => controlsPanel != null && controlsPanel.activeSelf;

        public void Configure(InputActionAsset asset, MenuList list, GameObject controls, OptionsMenu optionsMenu, Text level2Hint = null)
        {
            lockedHint = level2Hint;
            options = optionsMenu;
            actions = asset;
            menu = list;
            controlsPanel = controls;
        }

        void Awake()
        {
            Time.timeScale = 1f;
            controlsPanel.SetActive(false);
            if (lockedHint != null) lockedHint.gameObject.SetActive(false);
            menu.Bind(Play, PlayLevel2, OpenOptions, ShowControls, Quit);
        }

        void Start() => LastDawn.Audio.AudioManager.PlayMusic("music_menu");

        void OnEnable()
        {
            var map = actions.FindActionMap("Global", true);
            _back = map.FindAction("Pause", true);
            _confirm = map.FindAction("Confirm", true);
            map.Enable();
        }

        void Update()
        {
            if (lockedHint != null && lockedHint.gameObject.activeSelf && Time.unscaledTime >= _hintUntil) lockedHint.gameObject.SetActive(false);
            if (options != null && options.IsOpen)
            {
                if (_back.WasPressedThisFrame()) options.HandleBack();
                return;
            }
            if (!ControlsShown || Time.frameCount == _shownFrame) return;
            if (_back.WasPressedThisFrame() || _confirm.WasPressedThisFrame()) HideControls();
        }

        public void OpenOptions()
        {
            menu.enabled = false;
            options.Open(() => menu.enabled = true);
        }

        public void Play() => SceneManager.LoadScene(SceneNames.Level1);

        /// <summary>Nivel 2: solo si el guardado lo tiene desbloqueado (se desbloquea al completar el Nivel 1).</summary>
        public void PlayLevel2()
        {
            if (SaveSystem.Load().IsUnlocked(2))
            {
                SceneManager.LoadScene(SceneNames.Level2);
                return;
            }
            LastDawn.Audio.AudioManager.Play("ui_back");
            if (lockedHint == null) return;
            lockedHint.gameObject.SetActive(true);
            _hintUntil = Time.unscaledTime + 2.5f;
        }

        public void ShowControls()
        {
            controlsPanel.SetActive(true);
            _shownFrame = Time.frameCount;
            menu.enabled = false;
        }

        public void HideControls()
        {
            controlsPanel.SetActive(false);
            menu.enabled = true;
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
