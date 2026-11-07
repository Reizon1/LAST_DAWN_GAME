using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Katana de Eva: solo tajo horizontal, en suelo y aire (§14, decisión 3).</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Katana", fileName = "KatanaConfig")]
    public class KatanaConfig : ScriptableObject
    {
        [Min(0f)] public float damage = 25f;
        [Tooltip("Alcance horizontal del corte desde el centro del cuerpo (u).")]
        [Min(0.1f)] public float range = 1.5f;
        [Tooltip("Altura del área de corte (u).")]
        [Min(0.1f)] public float hitboxHeight = 1.2f;
        [Tooltip("Altura del centro del área de corte sobre los pies (u).")]
        public float hitboxCenterY = 0.9f;
        [Tooltip("Anticipación antes del impacto (s).")]
        [Min(0f)] public float windup = 0.08f;
        [Tooltip("Recuperación tras el impacto (s).")]
        [Min(0f)] public float recovery = 0.2f;
        [Tooltip("Breve pausa del movimiento al cortar en el suelo (s).")]
        [Min(0f)] public float groundPause = 0.25f;
    }
}
