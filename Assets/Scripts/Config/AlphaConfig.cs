using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// Alfa, jefe final del Nivel 2. El documento deja PENDIENTES vida, daño, alcance, velocidad, tiempos y la condición
    /// de transformación: todos estos valores son PROVISIONALES para las pruebas de equilibrio.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Alpha", fileName = "AlphaConfig")]
    public class AlphaConfig : ScriptableObject
    {
        [Header("Vida y transformación")]
        [Min(1f)] public float maxHealth = 800f;
        [Tooltip("Se transforma al bajar de esta fracción de vida.")]
        [Range(0.05f, 0.95f)] public float transformAtHealth = 0.5f;

        [Header("Aparición desde el cofre")]
        [Tooltip("Distancia horizontal del protagonista más cercano que inicia la apertura (u).")]
        [Min(0f)] public float activationRange = 6f;
        [Tooltip("Tiempo con el cofre abierto (IDLE OPEN) antes de empezar el combate (s).")]
        [Min(0f)] public float revealHold = 0.8f;

        [Header("Movimiento (forma inicial / transformada)")]
        [Min(0f)] public float walkSpeed = 1.6f;
        [Min(0f)] public float transformedWalkSpeed = 2.6f;
        [Tooltip("Reposo entre acciones (s).")]
        [Min(0f)] public float idleTime = 0.9f;
        [Min(0f)] public float transformedIdleTime = 0.45f;

        [Header("ATACK1: lengüetazo de alcance medio")]
        [Min(0.1f)] public float attack1Range = 3f;
        [Min(0f)] public float attack1Damage = 18f;
        [Tooltip("Momento del golpe dentro de la animación (s).")]
        [Min(0f)] public float attack1HitTime = 0.5f;

        [Header("ATTACK2: embestida")]
        [Tooltip("Distancia a la que prefiere embestir (u): más lejos que ATACK1.")]
        [Min(0.1f)] public float attack2PreferredRange = 6f;
        [Min(0f)] public float attack2Damage = 25f;
        [Tooltip("Anticipación antes de la embestida (s).")]
        [Min(0f)] public float attack2Windup = 0.35f;
        [Min(0f)] public float chargeSpeed = 7.5f;
        [Min(0f)] public float chargeDuration = 0.55f;
        [Tooltip("Radio del golpe de la embestida desde el centro del cuerpo (u).")]
        [Min(0.1f)] public float chargeHitRadius = 1.6f;

        [Header("Ritmo de ataque (forma inicial / transformada)")]
        [Min(0f)] public float attackCooldown = 1.4f;
        [Min(0f)] public float transformedAttackCooldown = 0.7f;
        [Tooltip("Probabilidad de elegir ATTACK2 cuando ambos ataques son posibles.")]
        [Range(0f, 1f)] public float attack2Chance = 0.35f;
        [Range(0f, 1f)] public float transformedAttack2Chance = 0.55f;

        [Header("Reacción al daño")]
        [Tooltip("HURT solo interrumpe si no ataca y como mucho una vez cada este tiempo (s): evita bloquearlo con golpes seguidos.")]
        [Min(0f)] public float hurtCooldown = 2.5f;
        [Tooltip("Daño acumulado necesario para que reaccione con HURT.")]
        [Min(0f)] public float hurtThreshold = 40f;

        [Header("Cuerpo (u)")]
        public Vector2 colliderSize = new Vector2(2.6f, 2.6f);
        [Tooltip("Altura máxima sobre el suelo de la arena a la que alcanzan sus golpes (u).")]
        [Min(0f)] public float hitHeight = 2.6f;
    }
}
