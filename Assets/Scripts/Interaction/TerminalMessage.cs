using LastDawn.UI;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>Terminal que muestra un mensaje breve al interactuar (terminal de práctica de la sala de criostasis).</summary>
    [RequireComponent(typeof(Interactable))]
    public class TerminalMessage : MonoBehaviour
    {
        [SerializeField, TextArea(3, 8)] string message;
        [SerializeField, Min(0.5f)] float duration = 5f;

        public int TimesRead { get; private set; }
        public string Message => message;

        public void Configure(string text, float seconds)
        {
            message = text;
            duration = seconds;
        }

        void OnEnable() => GetComponent<Interactable>().Interacted += OnInteracted;
        void OnDisable() => GetComponent<Interactable>().Interacted -= OnInteracted;

        void OnInteracted(PlayerInteractor _)
        {
            TimesRead++;
            ScreenMessage.Show(message, duration);
        }
    }
}
