using LastDawn.Interaction;
using UnityEngine;

namespace LastDawn.UI
{
    /// <summary>
    /// Avisos en pantalla del puzle del contrapeso (con el cuadro de mensajes de siempre): palanca bloqueada,
    /// contrapeso que cede, aviso de cierre y puerta cerrada. Solo escucha eventos; no cambia la lógica.
    /// </summary>
    public class CounterweightMessages : MonoBehaviour
    {
        [SerializeField] CounterweightPuzzle puzzle;
        [Tooltip("Segundos que se muestra cada aviso.")]
        [SerializeField, Min(0.5f)] float seconds = 2.5f;

        CounterweightState _previous;

        public void Configure(CounterweightPuzzle source) => puzzle = source;

        void OnEnable()
        {
            if (puzzle == null) return;
            _previous = puzzle.State;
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
            if (next == CounterweightState.DoorClosing)
            {
                // Si se cierra antes de abrirse del todo, es que Eva soltó la placa; si no, se acabó el tiempo.
                var gaveWay = _previous == CounterweightState.LeverPulled || _previous == CounterweightState.DoorOpening;
                ScreenMessage.Show(gaveWay ? TerminalTexts.CounterweightGaveWay : TerminalTexts.DoorClosed, seconds);
            }
            if (next == CounterweightState.Completed) ScreenMessage.Hide();
            _previous = next;
        }
    }
}
