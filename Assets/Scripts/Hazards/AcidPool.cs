using LastDawn.Combat;
using LastDawn.Config;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>
    /// Ácido mortal del Nivel 3: un disparador que mata al instante a quien lo toque (Alex, Eva o un enemigo).
    /// La muerte de un jugador sigue las reglas de siempre (<see cref="LastDawn.Core.LevelFlow"/> reinicia el nivel
    /// para los dos). Las burbujas son solo visuales.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class AcidPool : MonoBehaviour
    {
        [SerializeField] ForestMechanismConfig config;
        [SerializeField] SpriteRenderer[] bubbles;

        float _width = 1f;
        float _phase;

        public void Configure(ForestMechanismConfig mechanismConfig, SpriteRenderer[] bubbleRenderers)
        {
            config = mechanismConfig;
            bubbles = bubbleRenderers;
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        void Awake()
        {
            var box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            _width = box.size.x;
        }

        void OnTriggerEnter2D(Collider2D other) => Kill(other);
        void OnTriggerStay2D(Collider2D other) => Kill(other);

        static void Kill(Collider2D other)
        {
            var health = other.GetComponentInParent<Health>();
            if (health != null && !health.IsDead) health.Kill();
        }

        void Update()
        {
            if (bubbles == null || bubbles.Length == 0) return;
            var speed = config != null ? config.acidBubbleSpeed : 0.6f;
            var rise = config != null ? config.acidBubbleRise : 0.45f;
            _phase += Time.deltaTime * speed;
            for (var i = 0; i < bubbles.Length; i++)
            {
                var bubble = bubbles[i];
                if (bubble == null) continue;
                var cycle = Mathf.Repeat(_phase * (0.8f + (i % 4) * 0.15f) + i * 0.37f, 1f);
                bubble.enabled = cycle < 0.9f;
                var x = _width * (-0.45f + Mathf.Repeat(i * 0.618f, 1f) * 0.9f);
                var y = Mathf.Round(cycle * rise * 32f) / 32f;
                bubble.transform.localPosition = new Vector3(Mathf.Round(x * 32f) / 32f, y, 0f);
                var c = bubble.color;
                c.a = 0.9f * (1f - cycle);
                bubble.color = c;
            }
        }
    }
}
