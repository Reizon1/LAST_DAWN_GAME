using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>Peligros del colapso del búnker (sección 5). Valores PROVISIONALES: los documentos no fijan daños ni tiempos.</summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Collapse", fileName = "CollapseConfig")]
    public class CollapseConfig : ScriptableObject
    {
        [Header("Fragmentos del techo y tuberías")]
        [Tooltip("Tiempo de aviso (polvo y marca en el suelo) antes de la caída (s).")]
        [Min(0f)] public float fallWarningTime = 0.9f;
        [Tooltip("Variación aleatoria adicional del aviso antes de caer (s).")]
        [Min(0f)] public float fallWarningJitter = 0.5f;
        [Tooltip("Separación mínima entre el inicio de dos caídas del mismo derrumbe (s).")]
        [Min(0f)] public float fallMinSpacing = 0.8f;
        [Tooltip("Separación máxima aleatoria entre caídas (s).")]
        [Min(0f)] public float fallMaxSpacing = 1.4f;
        [Tooltip("Distancia después del fragmento a la que aún puede activarse (u).")]
        [Min(0f)] public float fallActivationRange = 3f;
        [Min(0.1f)] public float fallSpeed = 12f;
        [Min(0f)] public float debrisDamage = 20f;
        [Min(0f)] public float pipeDamage = 15f;
        [Tooltip("Sacudida de cámara al caer.")]
        [Min(0f)] public float impactShake = 0.3f;

        [Header("Plataformas que se rompen")]
        [Tooltip("Tiempo sobre la plataforma antes de que se rompa (s).")]
        [Min(0.05f)] public float platformBreakDelay = 0.6f;
        [Tooltip("Tiempo hasta que la plataforma vuelve a estar disponible (s), para que el compañero también pueda cruzar.")]
        [Min(0.1f)] public float platformRespawnTime = 3f;

        [Header("Vapor intermitente")]
        [Min(0f)] public float steamDamage = 10f;
        [Min(0.1f)] public float steamOnTime = 1.5f;
        [Min(0.1f)] public float steamOffTime = 2f;
        [Tooltip("Aviso (silbido/goteo de vapor) antes de cada chorro (s).")]
        [Min(0f)] public float steamWarningTime = 0.4f;
    }
}
