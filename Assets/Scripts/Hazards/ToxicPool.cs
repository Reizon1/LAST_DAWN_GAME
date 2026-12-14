using LastDawn.Combat;
using System.Collections.Generic;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>Residuo químico en un socavón. El daño solo se aplica cuando un jugador toca la superficie.</summary>
    public sealed class ToxicPool : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] float width = 3f;
        [SerializeField, Min(0.1f)] float damage = 8f;
        [SerializeField, Min(0.1f)] float tickSeconds = 0.75f;
        [SerializeField] SpriteRenderer[] bubbles;

        readonly Collider2D[] _hits = new Collider2D[8];
        readonly HashSet<Health> _damagedThisTick = new HashSet<Health>();
        float _nextTick;
        float _phase;

        public float Width => width;
        public float Damage => damage;

        public void Configure(float poolWidth, float damagePerTick, float interval, SpriteRenderer[] bubbleRenderers)
        {
            width = poolWidth;
            damage = damagePerTick;
            tickSeconds = interval;
            bubbles = bubbleRenderers;
        }

        void Update()
        {
            _phase += Time.deltaTime;
            AnimateBubbles();
            if (Time.time < _nextTick) return;
            _nextTick = Time.time + tickSeconds;

            var filter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = Layer.Mask(Layer.Player),
                useTriggers = false
            };
            var count = Physics2D.OverlapBox((Vector2)transform.position + Vector2.up * 0.1f,
                new Vector2(width, 0.55f), 0f, filter, _hits);
            _damagedThisTick.Clear();
            for (var i = 0; i < count; i++)
            {
                var health = _hits[i].GetComponentInParent<Health>();
                if (health != null && !health.IsDead && _damagedThisTick.Add(health))
                    health.TakeDamage(new DamageInfo(damage, Team.Environment, transform.position));
            }
        }

        void AnimateBubbles()
        {
            if (bubbles == null) return;
            for (var i = 0; i < bubbles.Length; i++)
            {
                var bubble = bubbles[i];
                if (bubble == null) continue;
                var cycle = Mathf.Repeat(_phase * (0.55f + i * 0.09f) + i * 0.31f, 1f);
                bubble.enabled = cycle < 0.86f;
                var pop = Mathf.Clamp01((cycle - 0.74f) / 0.12f);
                var size = (0.13f + 0.07f * (i % 3)) * (0.7f + cycle * 0.7f) * (1f + pop * 1.8f);
                bubble.transform.localScale = new Vector3(size, size, 1f);
                bubble.transform.localPosition = new Vector3(
                    width * (-0.38f + (i + 0.5f) / bubbles.Length * 0.76f),
                    0.06f + cycle * (width > 8f ? 2.35f : 0.5f), 0f);
                var color = bubble.color;
                color.a = 0.85f * (1f - pop);
                bubble.color = color;
            }
        }
    }
}
