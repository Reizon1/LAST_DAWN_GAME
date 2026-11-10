using System.Collections;
using System.Collections.Generic;
using LastDawn.Config;
using LastDawn.Input;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Combat
{
    /// <summary>
    /// Tajo horizontal de Eva (suelo y aire). En el suelo se detiene un instante al cortar.
    /// Tajo ascendente y ataque fuerte: PENDIENTES, no se implementan.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor))]
    public class KatanaAttack : MonoBehaviour, IInputSourceUser
    {
        [SerializeField] KatanaConfig config;
        [SerializeField] LayerMask targetMask = 1 << 7;

        PlayerMotor _motor;
        IPlayerInputSource _input;
        readonly Collider2D[] _hits = new Collider2D[16];
        readonly HashSet<IDamageable> _struck = new HashSet<IDamageable>();

        public bool IsAttacking { get; private set; }
        public bool LastAttackWasAirborne { get; private set; }
        /// <summary>Impacto del tajo (después de la anticipación): sonido y efectos.</summary>
        public System.Action<bool> Slashed;
        /// <summary>Empieza el tajo: la animación arranca aquí para que su anticipación coincida con la lógica.</summary>
        public System.Action<bool> SlashStarted;

        public void Configure(KatanaConfig katanaConfig, LayerMask mask)
        {
            config = katanaConfig;
            targetMask = mask;
        }

        public void SetInputSource(IPlayerInputSource source) => _input = source;

        void Awake()
        {
            _motor = GetComponent<PlayerMotor>();
            _input ??= GetComponent<IPlayerInputSource>();
        }

        void Update()
        {
            if (_input == null || config == null) return;
            var pressed = _input.ConsumeAttack();
            if (pressed && !IsAttacking && _motor.ControlEnabled) StartCoroutine(Slash());
        }

        /// <summary>Inicia un tajo si es posible (también usado por tests).</summary>
        public bool TrySlash()
        {
            if (IsAttacking || config == null || !_motor.ControlEnabled) return false;
            StartCoroutine(Slash());
            return true;
        }

        IEnumerator Slash()
        {
            IsAttacking = true;
            LastAttackWasAirborne = !_motor.IsGrounded;
            // La animación empieza aquí: su anticipación coincide con windup y el impacto con Slashed.
            SlashStarted?.Invoke(LastAttackWasAirborne);
            var paused = !LastAttackWasAirborne && config.groundPause > 0f;
            if (paused) _motor.SetMovementLocked(true);

            if (config.windup > 0f) yield return new WaitForSeconds(config.windup);
            Strike();
            Slashed?.Invoke(LastAttackWasAirborne);

            var remainingPause = Mathf.Max(0f, config.groundPause - config.windup);
            var wait = Mathf.Max(config.recovery, paused ? remainingPause : 0f);
            var t = 0f;
            while (t < wait)
            {
                t += Time.deltaTime;
                if (paused && t >= remainingPause) { _motor.SetMovementLocked(false); paused = false; }
                yield return null;
            }
            if (paused) _motor.SetMovementLocked(false);
            IsAttacking = false;
        }

        /// <summary>Área de corte delante de Eva.</summary>
        public (Vector2 center, Vector2 size) HitBox()
        {
            var dir = _motor != null ? _motor.Facing : 1;
            var center = (Vector2)transform.position + new Vector2(config.range * 0.5f * dir, config.hitboxCenterY);
            return (center, new Vector2(config.range, config.hitboxHeight));
        }

        int Strike()
        {
            _struck.Clear();
            var (center, size) = HitBox();
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = targetMask, useTriggers = true };
            var count = Physics2D.OverlapBox(center, size, 0f, filter, _hits);
            var hits = 0;
            for (var i = 0; i < count; i++)
            {
                var target = _hits[i].GetComponentInParent<IDamageable>();
                if (target == null || target.Team == Team.Players || !_struck.Add(target)) continue;
                if (target.TakeDamage(new DamageInfo(config.damage, Team.Players, transform.position))) hits++;
            }
            return hits;
        }

        void OnDisable()
        {
            if (IsAttacking) _motor.SetMovementLocked(false);
            IsAttacking = false;
        }

        void OnDrawGizmosSelected()
        {
            if (config == null) return;
            _motor ??= GetComponent<PlayerMotor>();
            var (center, size) = HitBox();
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(center, size);
        }
    }
}
