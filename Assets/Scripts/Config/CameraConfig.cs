using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Valores de la cámara cooperativa (PROVISIONALES, Nivel1Bunker.md §5 y §12).</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Camera", fileName = "CameraConfig")]
    public class CameraConfig : ScriptableObject
    {
        [Header("Área visible (640×360 a 32 PPU)")]
        [Min(1f)] public float visibleWidth = 20f;
        [Min(1f)] public float visibleHeight = 11.25f;

        [Header("Separación entre jugadores")]
        [Tooltip("Margen interior a cada lado para que ningún personaje quede cortado por el borde.")]
        [Min(0f)] public float screenEdgeMargin = 1f;

        [Header("Encuadre")]
        [Tooltip("Desplazamiento hacia el jugador que va delante (u), limitado para no sacar a nadie de pantalla.")]
        [Min(0f)] public float leaderBias = 2f;
        [Tooltip("Desplazamiento vertical del punto seguido respecto al punto medio de los pies (u).")]
        public float verticalOffset = 1.5f;
        [Tooltip("Amortiguación del seguimiento (s).")]
        [Min(0f)] public float damping = 0.15f;

        [Header("Eje vertical")]
        [Tooltip("Ignora la altura de los jugadores: la cámara mantiene «fixedY» (saltar no mueve el encuadre).")]
        public bool lockVertical;
        [Tooltip("Altura fija del punto seguido cuando «lockVertical» está activo (u).")]
        public float fixedY = 3f;

        /// <summary>Separación horizontal máxima permitida entre los dos jugadores.</summary>
        public float MaxSeparation => Mathf.Max(0f, visibleWidth - 2f * screenEdgeMargin);

        /// <summary>Mitad del ancho utilizable por el punto seguido.</summary>
        public float UsableHalfWidth => visibleWidth * 0.5f - screenEdgeMargin;
    }
}
