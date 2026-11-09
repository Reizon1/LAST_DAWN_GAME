using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// Puzle del contrapeso de la puerta blindada (sección 6). Valores PROVISIONALES: equilibrados para que los dos
    /// jugadores tengan tiempo de reaccionar. Eva mantiene la placa de presión, Alex acciona la palanca, la puerta
    /// sube y queda abierta una ventana de tiempo para escapar.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Counterweight Puzzle", fileName = "CounterweightPuzzleConfig")]
    public class CounterweightPuzzleConfig : ScriptableObject
    {
        [Header("Placa de presión (Eva)")]
        [Tooltip("Margen (s) antes de dar la placa por abandonada: un salto o un paso en falso no rompe el mecanismo.")]
        [Min(0f)] public float plateReleaseGrace = 0.3f;
        [Tooltip("Tiempo (s) que tarda el contrapeso en alinearse con la placa pulsada. Hasta entonces la palanca no cede.")]
        [Min(0f)] public float alignDuration = 1.2f;
        [Tooltip("Media anchura (u) de la zona de la placa: los pies deben quedar dentro.")]
        [Min(0.1f)] public float plateHalfWidth = 0.65f;
        [Tooltip("Altura (u) sobre el suelo hasta la que se considera que el personaje está sobre la placa.")]
        [Min(0.1f)] public float plateHeight = 0.6f;

        [Header("Palanca (Alex)")]
        [Tooltip("Segundos manteniendo «interactuar» para bajar la palanca. 0 = basta una pulsación.")]
        [Min(0f)] public float leverPullDuration = 1f;
        [Tooltip("Espera (s) desde que la palanca baja hasta que la puerta empieza a subir (las cadenas se tensan).")]
        [Min(0f)] public float engageDelay = 0.6f;

        [Header("Puerta blindada")]
        [Tooltip("Duración de la subida de la puerta (s). Eva debe mantener la placa durante toda la subida.")]
        [Min(0.1f)] public float doorOpenDuration = 3f;
        [Tooltip("Ventana de escape (s) con la puerta totalmente abierta. La puerta queda bloqueada abierta: Eva ya puede soltar la placa.")]
        [Min(1f)] public float escapeWindow = 10f;
        [Tooltip("Segundos finales de la ventana en los que se avisa del cierre (luz y pitidos).")]
        [Min(0f)] public float closeWarningTime = 3f;
        [Tooltip("Intervalo (s) entre pitidos del aviso de cierre.")]
        [Min(0.05f)] public float warningBeepInterval = 0.5f;
        [Tooltip("Duración del cierre de la puerta (s).")]
        [Min(0.1f)] public float doorCloseDuration = 1.5f;
        [Tooltip("Pausa (s) con la puerta cerrada antes de que el mecanismo vuelva al estado inicial.")]
        [Min(0f)] public float resetDelay = 1f;

        [Header("Escape")]
        [Tooltip("Distancia (u) desde el borde derecho de la puerta hacia dentro a partir de la cual un personaje ya la ha atravesado.")]
        [Min(0f)] public float escapeDepth = 0.9f;
    }
}
