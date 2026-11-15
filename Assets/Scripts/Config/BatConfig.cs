using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// Bat (Nivel 2): enemigo aéreo que cuelga de estructuras elevadas, despierta al acercarse un protagonista,
    /// vuela por encima de él y se lanza en picado para atacar. Valores PROVISIONALES (el documento no fija cifras).
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Bat", fileName = "BatConfig")]
    public class BatConfig : ScriptableObject
    {
        [Header("Vida")]
        [Min(1f)] public float maxHealth = 20f;

        [Header("Detección")]
        [Tooltip("Distancia horizontal a la que despierta (u).")]
        [Min(0f)] public float wakeRange = 7f;
        [Tooltip("Diferencia de altura máxima para despertar (u).")]
        [Min(0f)] public float wakeHeight = 9f;

        [Header("Vuelo")]
        [Min(0f)] public float flySpeed = 4f;
        [Tooltip("Altura sobre los pies del objetivo a la que planea entre ataques (u). Más alto que el disparo de pie.")]
        [Min(0f)] public float hoverHeight = 2.6f;
        [Tooltip("Separación horizontal respecto al objetivo mientras planea (u).")]
        [Min(0f)] public float hoverOffsetX = 1.6f;
        [Tooltip("Oscilación vertical del planeo (u).")]
        [Min(0f)] public float bobAmplitude = 0.15f;

        [Header("Picado")]
        [Tooltip("Tiempo entre picados (s).")]
        [Min(0.2f)] public float attackInterval = 1.8f;
        [Min(0f)] public float diveSpeed = 7f;
        [Tooltip("Duración máxima del picado antes de remontar (s).")]
        [Min(0.1f)] public float diveMaxTime = 1.1f;
        [Tooltip("Distancia al pecho del objetivo a la que conecta el golpe (u).")]
        [Min(0.1f)] public float hitRadius = 0.75f;
        [Min(0f)] public float attackDamage = 10f;

        [Header("Reacción y muerte")]
        [Min(0f)] public float hurtStun = 0.25f;
        [Min(0f)] public float hurtKnockback = 3f;
        [Tooltip("Velocidad de caída del cuerpo (u/s).")]
        [Min(0f)] public float deathFallSpeed = 8f;
        [Tooltip("Tiempo que permanece el cuerpo en el suelo (s).")]
        [Min(0f)] public float corpseTime = 1.2f;

        [Header("Cuerpo")]
        public Vector2 colliderSize = new Vector2(1.1f, 0.8f);
    }
}
