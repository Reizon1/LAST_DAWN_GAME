using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// Valores de un tipo de enemigo (Nivel1Bunker.md §14). Hay un asset por tipo:
    /// rata mutada (30 vida, 4,5 u/s, mordida 10 cada 1 s) y cucaracha gigante (80 vida, 2 u/s, embestida 15 cada 1,5 s).
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Enemy", fileName = "EnemyConfig")]
    public class EnemyConfig : ScriptableObject
    {
        public string displayName = "Enemigo";

        [Header("Vida y movimiento")]
        [Min(1f)] public float maxHealth = 30f;
        [Min(0f)] public float moveSpeed = 4.5f;
        [Min(0f)] public float acceleration = 30f;

        [Header("Detección")]
        [Tooltip("Distancia horizontal a la que detecta a un protagonista (u).")]
        [Min(0f)] public float detectionRange = 9f;
        [Tooltip("Diferencia de altura máxima para detectar o atacar (u).")]
        [Min(0f)] public float verticalTolerance = 1.5f;

        [Header("Ataque")]
        [Min(0f)] public float attackDamage = 10f;
        [Tooltip("Tiempo entre el inicio de dos ataques (s).")]
        [Min(0.1f)] public float attackInterval = 1f;
        [Tooltip("Distancia horizontal centro a centro a la que inicia y conecta el ataque (u).")]
        [Min(0.1f)] public float attackRange = 1f;
        [Tooltip("Anticipación antes del golpe (s).")]
        [Min(0f)] public float attackWindup = 0.2f;
        [Tooltip("Velocidad de la embestida corta durante el ataque (0 = mordida sin desplazamiento) (u/s).")]
        [Min(0f)] public float lungeSpeed;
        [Min(0f)] public float lungeDuration;

        [Header("Reacción y muerte")]
        [Tooltip("Tiempo aturdido al recibir daño (s).")]
        [Min(0f)] public float hurtStun = 0.15f;
        [Tooltip("Retroceso al recibir daño (u/s).")]
        [Min(0f)] public float hurtKnockback = 2f;
        [Tooltip("Tiempo que permanece el cuerpo antes de desaparecer (s).")]
        [Min(0f)] public float corpseTime = 0.6f;

        [Header("Cuerpo (lienzo del sprite: rata 48×32 px, cucaracha 64×40 px)")]
        public Vector2 colliderSize = new Vector2(1.3f, 0.7f);

        [Header("Sonidos propios (vacío = los de la rata o la cucaracha según la embestida)")]
        [Tooltip("Al empezar el ataque.")]
        public string attackSound = "";
        [Tooltip("Al conectar el golpe.")]
        public string strikeSound = "";
    }
}
