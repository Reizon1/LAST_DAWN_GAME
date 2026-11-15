using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// Peligros ambientales del Nivel 2: derrumbes por proximidad y por peso, fragmentos que caen y el gran derrumbe de la
    /// autopista. Todos avisan antes (grietas, piedras, temblor y crujidos) con un tiempo de reacción moderado.
    /// Valores PROVISIONALES.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/City Hazards", fileName = "CityHazardConfig")]
    public class CityHazardConfig : ScriptableObject
    {
        [Header("Avisos")]
        [Tooltip("Amplitud del temblor de la estructura (u).")]
        [Min(0f)] public float shakeAmplitude = 0.05f;
        [Tooltip("Piedrecitas que se desprenden por segundo durante el aviso.")]
        [Min(0f)] public float pebblesPerSecond = 6f;

        [Header("Derrumbe por proximidad (no hace daño)")]
        [Tooltip("Distancia horizontal que lo activa (u).")]
        [Min(0f)] public float proximityRange = 3f;
        [Tooltip("Aviso antes de caer (s).")]
        [Min(0f)] public float proximityWarning = 1.6f;
        [Tooltip("Duración de la caída de la estructura (s).")]
        [Min(0.05f)] public float proximityFallTime = 0.6f;

        [Header("Derrumbe por peso")]
        [Tooltip("Tiempo encima antes de empezar a ceder (s).")]
        [Min(0f)] public float weightDelay = 0.6f;
        [Tooltip("Aviso desde que cede hasta que cae (s).")]
        [Min(0f)] public float weightWarning = 1f;
        [Tooltip("Daño de los restos a quien esté debajo cuando caen.")]
        [Min(0f)] public float weightDebrisDamage = 15f;
        [Tooltip("Tiempo hasta que vuelve a estar en su sitio (s): nunca deja el camino cortado.")]
        [Min(0.5f)] public float weightRespawnTime = 6f;

        [Header("Fragmentos que caen (sectores 4 y 5)")]
        [Min(0f)] public float debrisWarning = 1.2f;
        [Min(0f)] public float debrisFallSpeed = 12f;
        [Min(0f)] public float debrisDamage = 15f;

        [Header("Gran derrumbe de la autopista (sector 5)")]
        [Tooltip("Aviso inicial (crujidos y grietas) antes de que empiece a caer la carretera (s).")]
        [Min(0f)] public float chaseWarning = 2f;
        [Tooltip("Tiempo entre la caída de un tramo y el siguiente (s).")]
        [Min(0.1f)] public float chaseSegmentInterval = 0.9f;
        [Tooltip("Aviso de cada tramo antes de caer (s).")]
        [Min(0f)] public float chaseSegmentWarning = 0.8f;
    }
}
