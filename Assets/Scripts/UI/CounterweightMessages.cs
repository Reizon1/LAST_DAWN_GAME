using LastDawn.Interaction;
using UnityEngine;

namespace LastDawn.UI
{
    /// <summary>
    /// Avisos en pantalla del puzle del contrapeso (con el cuadro de mensajes de siempre): palanca bloqueada,
    /// contrapeso enclavado, aviso de cierre y puerta cerrada. Solo escucha eventos; no cambia la lógica.
    /// </summary>
    public class CounterweightMessages : MonoBehaviour
    {
        [SerializeField] CounterweightPuzzle puzzle;
        [Tooltip("Segundos que se muestra cada aviso.")]
        [SerializeField, Min(0.5f)] float seconds = 2.5f;

        public void Configure(CounterweightPuzzle source) => puzzle = source;

        void OnEnable()
        {
            if (puzzle == null) return;
            puzzle.LeverDenied += OnDenied;
            puzzle.StateChanged += OnState;
            puzzle.CloseWarningStarted += OnWarning;
        }

        void OnDisable()
        {
            if (puzzle == null) return;
            puzzle.LeverDenied -= OnDenied;
            puzzle.StateChanged -= OnState;
            puzzle.CloseWarningStarted -= OnWarning;
        }

        void OnDenied() => ScreenMessage.Show(TerminalTexts.LeverLocked, seconds);

        void OnWarning() => ScreenMessage.Show(TerminalTexts.DoorClosingWarning, seconds);

        void OnState(CounterweightState next)
        {
            if (next == CounterweightState.LeverPulled) ScreenMessage.Show(TerminalTexts.CounterweightLatched, seconds);
            if (next == CounterweightState.DoorClosing)
            {
                // La ventana de escape se ha agotado.
                ScreenMessage.Show(TerminalTexts.DoorClosed, seconds);
            }
            if (next == CounterweightState.Completed) ScreenMessage.Hide();
        }
    }
}
