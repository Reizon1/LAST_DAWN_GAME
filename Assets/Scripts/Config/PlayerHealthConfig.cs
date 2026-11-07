using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Vida y reacción al daño de los protagonistas (Nivel1Bunker.md §5 y §14).</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Player Health", fileName = "PlayerHealthConfig")]
    public class PlayerHealthConfig : ScriptableObject
    {
        [Tooltip("DEFINIDO: 100.")]
        [Min(1f)] public float maxHealth = 100f;
        [Tooltip("Invulnerabilidad tras recibir daño (s).")]
        [Min(0f)] public float invulnerabilityTime = 1f;
        [Tooltip("Velocidad del retroceso corto: x alejándose del golpe, y hacia arriba (u/s).")]
        public Vector2 knockbackVelocity = new Vector2(4f, 4f);
        [Tooltip("Tiempo sin control durante la reacción al daño (s).")]
        [Min(0f)] public float hurtStunTime = 0.25f;
        [Tooltip("Frecuencia del parpadeo durante la invulnerabilidad (Hz).")]
        [Min(0f)] public float blinkFrequency = 12f;
    }
}
