using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Plano de niebla ambiental: una banda semitransparente que deriva despacio en horizontal y respira
    /// (oscila su opacidad). Va junto a un <see cref="ParallaxLayer"/> con repetición horizontal, que la
    /// mantiene siempre cubriendo la vista. Sirve para separar las capas sin tapar a los personajes.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(ParallaxLayer))]
    public class FogLayer : MonoBehaviour
    {
        [Tooltip("Color de la niebla (el alfa se controla con Opacidad).")]
        [SerializeField] Color color = new Color(0.62f, 0.7f, 0.85f, 1f);
        [Tooltip("Opacidad media (0-1). Fog_Back ≈ 0,3; Fog_Front muy tenue ≈ 0,08.")]
        [SerializeField, Range(0f, 1f)] float opacity = 0.3f;
        [Tooltip("Deriva horizontal en unidades por segundo (negativo = hacia la izquierda).")]
        [SerializeField] float driftSpeed = 0.15f;
        [Tooltip("Variación de la opacidad (0 = constante).")]
        [SerializeField, Range(0f, 1f)] float pulse = 0.25f;
        [Tooltip("Duración de un ciclo de la variación de opacidad (s).")]
        [SerializeField, Min(0.1f)] float pulsePeriod = 9f;

        SpriteRenderer _renderer;
        ParallaxLayer _parallax;
        float _drift;

        public void Configure(Color fogColor, float fogOpacity, float speed, float pulseAmount)
        {
            color = fogColor;
            opacity = fogOpacity;
            driftSpeed = speed;
            pulse = pulseAmount;
        }

        void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _parallax = GetComponent<ParallaxLayer>();
        }

        void Update()
        {
            _drift += driftSpeed * Time.deltaTime;
            _parallax.ExtraOffset = new Vector2(_drift, 0f);
            var k = 1f + pulse * Mathf.Sin(Time.time * Mathf.PI * 2f / pulsePeriod);
            var c = color;
            c.a = Mathf.Clamp01(opacity * k);
            _renderer.color = c;
        }
    }
}
