using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Interacción cooperativa mantenida (Nivel1Bunker.md, decisión 1).</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Coop Interaction", fileName = "CoopInteractionConfig")]
    public class CoopInteractionConfig : ScriptableObject
    {
        [Tooltip("Segundos que ambos deben mantener «interactuar» a la vez (PROVISIONAL: 3).")]
        [Min(0.1f)] public float holdDuration = 3f;
        [Tooltip("Duración de la apertura de la compuerta (s). Lenta y mecánica.")]
        [Min(0.1f)] public float doorOpenDuration = 3f;
    }
}
