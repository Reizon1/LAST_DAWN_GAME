using System;
using UnityEngine;

namespace LastDawn.Combat
{
    public enum Team
    {
        Players = 0,
        Enemies = 1,
        Environment = 2
    }

    /// <summary>Datos de un golpe.</summary>
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly Team SourceTeam;
        public readonly Vector2 SourcePosition;
        /// <summary>Ignora la invulnerabilidad (abismos).</summary>
        public readonly bool IsLethal;

        public DamageInfo(float amount, Team sourceTeam, Vector2 sourcePosition, bool isLethal = false)
        {
            Amount = amount;
            SourceTeam = sourceTeam;
            SourcePosition = sourcePosition;
            IsLethal = isLethal;
        }
    }

    public interface IDamageable
    {
        Team Team { get; }
        bool IsDead { get; }
        /// <summary>Devuelve true si el golpe se aplicó.</summary>
        bool TakeDamage(in DamageInfo info);
    }

    /// <summary>Vida genérica para jugadores y enemigos. Nunca recibe daño de su propio equipo.</summary>
    public class Health : MonoBehaviour, IDamageable, IHealthReport
    {
        [SerializeField] Team team;
        [SerializeField, Min(1f)] float maxHealth = 100f;
        [SerializeField, Min(0f)] float invulnerabilityTime;

        float _current;
        float _invulnerableUntil;

        public event Action<DamageInfo> Damaged;
        public event Action<Health> Died;
        /// <summary>Allows a player life to absorb depletion before the final death event.</summary>
        public event Func<DamageInfo, bool> Depleted;

        public Team Team => team;
        public float Max => maxHealth;
        public float Current => _current;
        public float Normalized => _current / maxHealth;
        public bool IsDead { get; private set; }
        public bool IsInvulnerable => Time.time < _invulnerableUntil;

        public void Configure(Team healthTeam, float max, float invulnerability)
        {
            team = healthTeam;
            maxHealth = max;
            invulnerabilityTime = invulnerability;
            _current = maxHealth;
            IsDead = false;
        }

        void Awake() => _current = maxHealth;

        public bool TakeDamage(in DamageInfo info)
        {
            if (IsDead || info.SourceTeam == team) return false;
            if (!info.IsLethal && (IsInvulnerable || info.Amount <= 0f)) return false;

            _current = info.IsLethal ? 0f : Mathf.Max(0f, _current - info.Amount);
            if (invulnerabilityTime > 0f) _invulnerableUntil = Time.time + invulnerabilityTime;
            Damaged?.Invoke(info);

            if (_current <= 0f)
            {
                if (Depleted != null)
                    foreach (Func<DamageInfo, bool> handler in Depleted.GetInvocationList())
                        if (handler(info))
                        {
                            _current = maxHealth;
                            _invulnerableUntil = Time.time + 1f;
                            return true;
                        }
                IsDead = true;
                Died?.Invoke(this);
            }
            return true;
        }

        /// <summary>Muerte inmediata (caída a un abismo).</summary>
        public void Kill() => TakeDamage(new DamageInfo(maxHealth, Team.Environment, transform.position, true));

        public string Report() => $"{name} health={_current:F0}/{maxHealth:F0} dead={IsDead} invulnerable={IsInvulnerable}";
    }
}
