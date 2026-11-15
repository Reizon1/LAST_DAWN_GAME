using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// Mecanismos cooperativos opcionales del Nivel 2 (el documento deja PENDIENTES tiempos y distancias: valores
    /// PROVISIONALES). Todos tienen una alternativa individual en el escenario.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/City Mechanisms", fileName = "CityMechanismConfig")]
    public class CityMechanismConfig : ScriptableObject
    {
        [Header("Sector 1: ayudar al compañero a subir")]
        [Tooltip("Altura del apoyo sobre los pies del que ayuda (u): sus hombros. Desde ahí un salto normal llega a ~4,1 u.")]
        [Min(0.1f)] public float boostHeight = 1.6f;
        [Tooltip("Altura que alcanza quien salta desde el apoyo, medida desde el apoyo (u): el compañero lo aúpa.")]
        [Min(0.1f)] public float boostJumpHeight = 3.2f;

        [Header("Sector 2: empujar el automóvil (los dos a la vez)")]
        [Tooltip("Tiempo empujando los dos para completar el recorrido (s).")]
        [Min(0.1f)] public float carPushDuration = 3f;

        [Header("Sector 3: viga del pasillo")]
        [Tooltip("Velocidad de subida y bajada de la viga (fracción del recorrido por segundo).")]
        [Min(0.1f)] public float beamLiftSpeed = 2.5f;
        [Tooltip("Paso rápido individual: segundos con la viga arriba tras pulsar una vez.")]
        [Min(0.5f)] public float beamQuickPassTime = 2.6f;
        [Tooltip("Aviso antes de que caiga la viga (crujidos, temblor) (s).")]
        [Min(0f)] public float beamWarningTime = 0.9f;
        [Min(0f)] public float beamDamage = 15f;

        [Header("Sector 4: rampa metálica (los dos a la vez)")]
        [Tooltip("Tiempo manteniendo los dos para desplegarla del todo (s).")]
        [Min(0.1f)] public float rampDeployDuration = 2.5f;
    }
}
