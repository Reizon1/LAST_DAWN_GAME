using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.Environment
{
    /// <summary>Luz de emergencia parpadeante (iluminación 2D URP).</summary>
    [RequireComponent(typeof(Light2D))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField, Min(0f)] float minIntensity = 0.2f;
        [SerializeField, Min(0f)] float maxIntensity = 1f;
        [SerializeField, Min(0.01f)] float speed = 6f;
        [Tooltip("0 = pulso suave; 1 = parpadeo brusco aleatorio.")]
        [SerializeField, Range(0f, 1f)] float erratic = 0.5f;

        Light2D _light;
        float _seed;

        public void Configure(float min, float max, float flickerSpeed, float erraticness)
        {
            minIntensity = min;
            maxIntensity = max;
            speed = flickerSpeed;
            erratic = erraticness;
        }

        void Awake()
        {
            _light = GetComponent<Light2D>();
            _seed = Random.value * 100f;
        }

        void Update()
        {
            var t = Time.time * speed + _seed;
            var smooth = (Mathf.Sin(t) + 1f) * 0.5f;
            var noise = Mathf.PerlinNoise(t, _seed) > 0.35f ? 1f : 0f;
            _light.intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.Lerp(smooth, noise, erratic));
        }
    }
}
