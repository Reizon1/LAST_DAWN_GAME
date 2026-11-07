using System.Collections;
using LastDawn.Combat;
using LastDawn.Config;
using UnityEngine;

namespace LastDawn.Player
{
    /// <summary>Retroceso corto, pérdida breve de control y parpadeo de invulnerabilidad al recibir daño.</summary>
    [RequireComponent(typeof(Health), typeof(PlayerMotor))]
    public class PlayerDamageReaction : MonoBehaviour
    {
        [SerializeField] PlayerHealthConfig config;
        [SerializeField] SpriteRenderer visual;

        Health _health;
        PlayerMotor _motor;
        Coroutine _stun;

        public void Configure(PlayerHealthConfig healthConfig, SpriteRenderer sprite)
        {
            config = healthConfig;
            visual = sprite;
        }

        void Awake()
        {
            _health = GetComponent<Health>();
            _motor = GetComponent<PlayerMotor>();
            if (config != null) _health.Configure(Team.Players, config.maxHealth, config.invulnerabilityTime);
        }

        void OnEnable() => _health.Damaged += OnDamaged;
        void OnDisable() => _health.Damaged -= OnDamaged;

        void OnDamaged(DamageInfo info)
        {
            if (_health.IsDead || config == null) return;
            var dir = transform.position.x >= info.SourcePosition.x ? 1f : -1f;
            _motor.ApplyKnockback(new Vector2(config.knockbackVelocity.x * dir, config.knockbackVelocity.y));
            if (_stun != null) { StopCoroutine(_stun); _motor.SetControlLocked(false); }
            _stun = StartCoroutine(Stun());
        }

        IEnumerator Stun()
        {
            _motor.SetControlLocked(true);
            yield return new WaitForSeconds(config.hurtStunTime);
            _motor.SetControlLocked(false);
            _stun = null;
        }

        void LateUpdate()
        {
            if (visual == null || config == null) return;
            visual.enabled = _health.IsDead || !_health.IsInvulnerable ||
                             Mathf.Repeat(Time.time * config.blinkFrequency, 1f) < 0.5f;
        }
    }
}
