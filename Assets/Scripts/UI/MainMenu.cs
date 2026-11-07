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

        InputAction _back, _confirm;
        int _shownFrame;

        public bool ControlsShown => controlsPanel != null && controlsPanel.activeSelf;

        public void Configure(InputActionAsset asset, MenuList list, GameObject controls)
        {
            actions = asset;
            menu = list;
            controlsPanel = controls;
        }

        void Awake()
        {
            Time.timeScale = 1f;
            controlsPanel.SetActive(false);
            menu.Bind(Play, ShowControls, Quit);
        }

        void OnEnable()
        {
            var map = actions.FindActionMap("Global", true);
            _back = map.FindAction("Pause", true);
            _confirm = map.FindAction("Confirm", true);
            map.Enable();
        }

        void Update()
        {
            if (!ControlsShown || Time.frameCount == _shownFrame) return;
            if (_back.WasPressedThisFrame() || _confirm.WasPressedThisFrame()) HideControls();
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
