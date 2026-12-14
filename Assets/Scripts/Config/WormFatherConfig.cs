using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// El Padre de los Gusanos, jefe final del Nivel 3. Valores PROVISIONALES de partida para el equilibrio.
    /// Referencias: gusano pequeño 27 de vida y 8 de daño; Alfa (jefe del Nivel 2) 800 de vida; pistola 10 y katana 25
    /// de daño por golpe.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Worm Father", fileName = "WormFatherConfig")]
    public class WormFatherConfig : ScriptableObject
    {
        [System.Serializable]
        public struct Phase
        {
            [Tooltip("Velocidad al arrastrarse (u/s).")]
            [Min(0f)] public float moveSpeed;
            [Tooltip("Espera entre ataques (s).")]
            [Min(0f)] public float attackCooldown;
            [Tooltip("Reposo observando antes de decidir (s).")]
            [Min(0f)] public float idleTime;
            [Tooltip("Velocidad de reproducción de ATTACK (1 = original).")]
            [Min(0.1f)] public float attackAnimSpeed;
            [Tooltip("Duración de la ventana de vulnerabilidad tras caer (s).")]
            [Min(0f)] public float vulnerabilityDuration;
            [Tooltip("Pesos de elección: mordida (x), embestida (y), golpe al suelo (z), ácido (w).")]
            public Vector4 attackWeights;
            [Tooltip("Ataques seguidos sin volver a reposo (combinaciones).")]
            [Min(1)] public int comboLength;
        }

        [Header("Vida")]
        [Min(1f)] public float maxHealth = 1200f;
        [Tooltip("Daño acumulado que le hace caer (HURT) y abre una ventana de vulnerabilidad.")]
        [Min(1f)] public float staggerDamage = 140f;
        [Tooltip("Tiempo mínimo entre dos caídas (s).")]
        [Min(0f)] public float staggerCooldown = 5f;

        [Header("Daño recibido")]
        [Tooltip("Multiplicador en el punto débil (cabeza y mandíbula).")]
        [Min(0f)] public float weakPointMultiplier = 1.5f;
        [Tooltip("Multiplicador en el punto débil durante la ventana de vulnerabilidad.")]
        [Min(0f)] public float vulnerableWeakPointMultiplier = 3f;
        [Tooltip("Multiplicador en el cuerpo durante la ventana de vulnerabilidad.")]
        [Min(0f)] public float vulnerableBodyMultiplier = 1.5f;

        [Header("Ritmo de combate (una sola fase por ahora; las tres fases quedan pendientes)")]
        public Phase combat = new Phase
        {
            moveSpeed = 1.8f, attackCooldown = 1.3f, idleTime = 0.8f, attackAnimSpeed = 1.1f, vulnerabilityDuration = 2.8f,
            attackWeights = new Vector4(0.3f, 0.25f, 0.25f, 0.2f), comboLength = 2
        };

        [Header("Mordida frontal")]
        [Min(0f)] public float biteDamage = 18f;
        [Tooltip("Distancia a la que prefiere morder (u, desde el centro del cuerpo).")]
        [Min(0f)] public float biteRange = 3.4f;
        [Tooltip("Caja del golpe, delante de la cabeza (ancho, alto, u).")]
        public Vector2 biteBox = new Vector2(2.4f, 2.2f);
        [Tooltip("Momento del golpe dentro de ATTACK (0–1).")]
        [Range(0f, 1f)] public float biteHitTime = 0.62f;

        [Header("Embestida horizontal")]
        [Min(0f)] public float chargeDamage = 22f;
        [Tooltip("Anticipación (se encoge) antes de lanzarse (s).")]
        [Min(0f)] public float chargeWindup = 0.55f;
        [Min(0f)] public float chargeSpeed = 9f;
        [Min(0f)] public float chargeDuration = 0.9f;

        [Header("Golpe corporal contra el suelo")]
        [Min(0f)] public float slamDamage = 20f;
        [Tooltip("Alcance de la onda a cada lado del centro (u). Se esquiva saltando.")]
        [Min(0f)] public float slamRadius = 5.5f;
        [Tooltip("Altura sobre el suelo por debajo de la cual la onda golpea (u).")]
        [Min(0f)] public float slamHeight = 0.6f;
        [Range(0f, 1f)] public float slamHitTime = 0.85f;
        [Tooltip("Tras el golpe queda aturdido un momento: ventana corta para castigarle (s).")]
        [Min(0f)] public float slamRecovery = 1.1f;

        [Header("Ácido")]
        [Min(0f)] public float acidDamage = 12f;
        [Min(1)] public int acidGlobs = 3;
        [Tooltip("Tiempo de vuelo de cada proyectil (s).")]
        [Min(0.1f)] public float acidFlightTime = 1.1f;
        [Tooltip("Separación entre los impactos alrededor del objetivo (u).")]
        [Min(0f)] public float acidSpread = 2.2f;
        [Range(0f, 1f)] public float acidSpitTime = 0.55f;
        [Tooltip("Gravedad de los proyectiles (u/s²).")]
        [Min(0.1f)] public float acidGravity = 18f;

        [Header("Contacto y cuerpo")]
        [Tooltip("Daño al tocar el cuerpo (cada jugador como mucho una vez por intervalo).")]
        [Min(0f)] public float contactDamage = 8f;
        [Min(0.1f)] public float contactInterval = 1f;
        [Tooltip("Distancia horizontal que se mantiene con el objetivo al acercarse (u).")]
        [Min(0f)] public float preferredDistance = 3f;

        [Header("Aparición y retirada")]
        [Tooltip("Segundos tras emerger antes del primer ataque.")]
        [Min(0f)] public float introDelay = 1f;
        [Tooltip("Velocidad horizontal al retirarse hacia la derecha (u/s).")]
        [Min(0f)] public float retreatSpeed = 2.5f;
    }
}
