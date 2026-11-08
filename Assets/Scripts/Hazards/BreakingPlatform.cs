using System.Collections;
using LastDawn.Config;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>
    /// Plataforma dañada: si un protagonista permanece encima demasiado tiempo, tiembla y se rompe.
    /// Reaparece al cabo de un tiempo para que el compañero también pueda cruzar (no hay bloqueos sin salida).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class BreakingPlatform : MonoBehaviour
    {
        [SerializeField] CollapseConfig config;
        [SerializeField] SpriteRenderer visual;

        BoxCollider2D _collider;
        Vector3 _visualOrigin;
        float _standTime;
        readonly Collider2D[] _hits = new Collider2D[4];

        public bool IsBroken { get; private set; }
        public int TimesBroken { get; private set; }
        public event System.Action<BreakingPlatform> Broke;

        public void Configure(CollapseConfig collapseConfig, SpriteRenderer sprite)
        {
            config = collapseConfig;
            visual = sprite;
        }

        void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            if (visual != null) _visualOrigin = visual.transform.localPosition;
        }

        bool PlayerOnTop()
        {
            var b = _collider.bounds;
            var center = new Vector2(b.center.x, b.max.y + 0.1f);
            var size = new Vector2(b.size.x - 0.05f, 0.2f);
            return Physics2D.OverlapBox(center, size, 0f,
                new ContactFilter2D { useLayerMask = true, layerMask = Layer.Mask(Layer.Player), useTriggers = false }, _hits) > 0;
        }

        void FixedUpdate()
        {
            if (IsBroken || config == null) return;
            if (PlayerOnTop()) _standTime += Time.fixedDeltaTime;
            else _standTime = Mathf.Max(0f, _standTime - Time.fixedDeltaTime * 0.5f);

            if (visual != null)
            {
                // Temblor de aviso de 1 píxel.
                var shaking = _standTime > 0f;
                var dx = shaking && Mathf.Repeat(Time.time * 30f, 1f) < 0.5f ? 1f / 32f : 0f;
                visual.transform.localPosition = _visualOrigin + new Vector3(dx, 0f, 0f);
            }
            if (_standTime >= config.platformBreakDelay) StartCoroutine(Break());
        }

        IEnumerator Break()
        {
            IsBroken = true;
            TimesBroken++;
            Broke?.Invoke(this);
            _standTime = 0f;
            _collider.enabled = false;
            if (visual != null)
            {
                for (var t = 0f; t < 0.5f; t += Time.deltaTime)
                {
                    visual.transform.localPosition = _visualOrigin + Vector3.down * (t * t * 20f);
                    yield return null;
                }
                visual.enabled = false;
            }
            yield return new WaitForSeconds(config.platformRespawnTime);
            if (visual != null)
            {
                visual.transform.localPosition = _visualOrigin;
                visual.enabled = true;
            }
            _collider.enabled = true;
            IsBroken = false;
        }
    }
}
