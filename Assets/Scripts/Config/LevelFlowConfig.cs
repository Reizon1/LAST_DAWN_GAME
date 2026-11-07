using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Flujo de derrota y reinicio.</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Level Flow", fileName = "LevelFlowConfig")]
    public class LevelFlowConfig : ScriptableObject
    {
        [Tooltip("Espera tras la muerte antes de mostrar el reintento o reiniciar (s).")]
        [Min(0f)] public float defeatDelay = 1.5f;
    }
}
