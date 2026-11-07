using UnityEngine;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>Caja de mensaje en pantalla (terminales, avisos). Una instancia por escena.</summary>
    public class ScreenMessage : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [SerializeField] Text label;

        static ScreenMessage _instance;
        float _hideAt;

        public static string LastMessage { get; private set; }
        public static bool IsVisible => _instance != null && _instance.panel != null && _instance.panel.activeSelf;

        public void Configure(GameObject panelObject, Text text)
        {
            panel = panelObject;
            label = text;
        }

        void Awake()
        {
            _instance = this;
            if (panel != null) panel.SetActive(false);
        }

        void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        public static void Show(string text, float seconds)
        {
            LastMessage = text;
            if (_instance == null) { Debug.Log("[Mensaje] " + text); return; }
            _instance.label.text = text;
            _instance.panel.SetActive(true);
            _instance._hideAt = Time.unscaledTime + seconds;
        }

        public static void Hide()
        {
            if (_instance != null && _instance.panel != null) _instance.panel.SetActive(false);
        }

        void Update()
        {
            if (panel != null && panel.activeSelf && Time.unscaledTime >= _hideAt) panel.SetActive(false);
        }
    }
}
