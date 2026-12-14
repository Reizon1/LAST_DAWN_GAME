using UnityEngine;

namespace LastDawn.Config
{
    /// <summary>
    /// Valores del Nivel 3 (PROVISIONALES): puente deslizante cooperativo, placa de presión, bloques frágiles y ácido.
    /// </summary>
    [CreateAssetMenu(menuName = "Last Dawn/Config/Forest Mechanisms", fileName = "ForestMechanismConfig")]
    public class ForestMechanismConfig : ScriptableObject
    {
        [Header("Placa de presión")]
        [Tooltip("Mitad del ancho (u) en que los pies de un jugador pulsan la placa.")]
        [Min(0.1f)] public float plateHalfWidth = 0.8f;
        [Tooltip("Distancia vertical máxima (u) entre los pies y la superficie para contar como pisada.")]
        [Min(0.05f)] public float plateSurfaceTolerance = 0.35f;
        [Tooltip("Tiempo (s) del recorrido visual de la placa entre elevada y presionada.")]
        [Min(0.01f)] public float plateTravelTime = 0.15f;

        [Header("Puente deslizante")]
        [Tooltip("Velocidad (u/s) al desplegarse mientras la placa está pulsada.")]
        [Min(0.1f)] public float bridgeExtendSpeed = 2.6f;
        [Tooltip("Velocidad (u/s) al retirarse cuando nadie pulsa la placa y nadie está encima.")]
        [Min(0.1f)] public float bridgeRetractSpeed = 4f;
        [Tooltip("Margen (u) para considerar el puente alineado con el receptor.")]
        [Min(0.001f)] public float bridgeAlignTolerance = 0.04f;

        [Header("Bloques frágiles")]
        [Tooltip("Pausa (s) entre la pisada (ACTIVADO) y el inicio de las grietas (AGRIETÁNDOSE).")]
        [Min(0f)] public float fragileActivationDelay = 0.12f;
        [Tooltip("Duración (s) del aviso con grietas antes de desprenderse.")]
        [Min(0.1f)] public float fragileCrackTime = 0.9f;
        [Tooltip("Amplitud (u) de la vibración durante el aviso.")]
        [Min(0f)] public float fragileShakeAmplitude = 0.05f;
        [Tooltip("Frecuencia (Hz) de la vibración durante el aviso.")]
        [Min(0f)] public float fragileShakeFrequency = 26f;
        [Tooltip("Color de aviso al que parpadea el bloque mientras se agrieta.")]
        public Color fragileWarningColor = new Color(1f, 0.55f, 0.45f);
        [Tooltip("Aceleración (u/s²) de la caída.")]
        [Min(0.1f)] public float fragileFallGravity = 24f;
        [Tooltip("Velocidad máxima de caída (u/s).")]
        [Min(0.1f)] public float fragileMaxFallSpeed = 14f;
        [Tooltip("Distancia (u) que cae antes de hundirse en el ácido y desaparecer (DESTRUIDO).")]
        [Min(0.1f)] public float fragileFallDistance = 4f;
        [Tooltip("Bloques con reaparición: segundos en DESTRUIDO antes de volver a INTACTO.")]
        [Min(0.1f)] public float fragileRespawnTime = 2.5f;
        [Tooltip("Segundos del fundido de entrada al reaparecer.")]
        [Min(0f)] public float fragileRespawnFadeTime = 0.35f;

        [Header("Ácido")]
        [Tooltip("Velocidad de las burbujas (ciclos por segundo).")]
        [Min(0.01f)] public float acidBubbleSpeed = 0.6f;
        [Tooltip("Altura (u) a la que suben las burbujas sobre la superficie.")]
        [Min(0f)] public float acidBubbleRise = 0.45f;
    }
}
