using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Ascensor de emergencia de la sección 6 (valores PROVISIONALES).</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Elevator", fileName = "ElevatorConfig")]
    public class ElevatorConfig : ScriptableObject
    {
        [Tooltip("Espera desde que los dos están dentro hasta que arranca (s).")]
        [Min(0f)] public float startDelay = 0.75f;
        [Tooltip("Velocidad de subida (u/s). La subida debe ser breve.")]
        [Min(0.1f)] public float riseSpeed = 2f;
        [Tooltip("Intervalo medio entre sacudidas leves durante la subida (s).")]
        [Min(0.1f)] public float shakeInterval = 1.6f;
        [Tooltip("Fuerza de las sacudidas leves.")]
        [Min(0f)] public float shakeForce = 0.15f;
        [Tooltip("Fuerza de la sacudida final al detenerse.")]
        [Min(0f)] public float arrivalShakeForce = 0.4f;
        [Tooltip("Espera tras la sacudida final antes de abrir las puertas (s).")]
        [Min(0f)] public float doorOpenDelay = 0.6f;
    }
}
