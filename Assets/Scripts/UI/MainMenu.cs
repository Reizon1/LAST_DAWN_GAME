using LastDawn.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace LastDawn.UI
{
    /// <summary>Menú principal mínimo: Jugar, Controles y Salir (Nivel1Bunker.md §13).</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] MenuList menu;
        [SerializeField] GameObject controlsPanel;
        [SerializeField] OptionsMenu options;

        InputAction _back, _confirm;
        int _shownFrame;

        public bool ControlsShown => controlsPanel != null && controlsPanel.activeSelf;

        public void Configure(InputActionAsset asset, MenuList list, GameObject controls, OptionsMenu optionsMenu)
        {
            options = optionsMenu;
            actions = asset;
            menu = list;
            controlsPanel = controls;
        }

        void Awake()
        {
            Time.timeScale = 1f;
            controlsPanel.SetActive(false);
            menu.Bind(Play, OpenOptions, ShowControls, Quit);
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
