using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Enemies
{
    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Hurt,
        Dead
    }

    /// <summary>
    /// IA básica compartida por rata y cucaracha: detecta, se acerca, ataca (mordida o embestida corta),
    /// reacciona al daño y muere. Los valores vienen de <see cref="EnemyConfig"/>.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health))]
    public class EnemyBrain : MonoBehaviour
    {
        [SerializeField] EnemyConfig config;

        Rigidbody2D _body;
        Health _health;
        PlayerMotor _target;
        float _stateTime;
        float _nextAttack;
        bool _strikeDone;

        public EnemyConfig Config => config;
        public EnemyState State { get; private set; } = EnemyState.Idle;
        public int Facing { get; private set; } = -1;
        /// <summary>Disponible aunque el enemigo siga desactivado (antes de su Awake, mientras espera a su encuentro).</summary>
        public Health Health => _health != null ? _health : _health = GetComponent<Health>();

        public System.Action<EnemyState> StateChanged;
        public System.Action Struck;

        public void Configure(EnemyConfig enemyConfig) => config = enemyConfig;

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.freezeRotation = true;
            _health = GetComponent<Health>();
            if (config != null) _health.Configure(Team.Enemies, config.maxHealth, 0f);
        }

        void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
        }

        void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        void SetState(EnemyState s)
        {
            if (State == s) return;
            State = s;
            _stateTime = 0f;
            _strikeDone = false;
            StateChanged?.Invoke(s);
        }

        void FixedUpdate()
        {
            if (config == null) return;
            _stateTime += Time.fixedDeltaTime;
            var v = _body.linearVelocity;

            switch (State)
            {
                case EnemyState.Idle:
                    v.x = Mathf.MoveTowards(v.x, 0f, config.acceleration * Time.fixedDeltaTime);
                    _target = FindTarget(config.detectionRange);
                    if (_target != null) SetState(EnemyState.Chase);
                    break;

                case EnemyState.Chase:
                    if (!IsValid(_target)) _target = FindTarget(config.detectionRange * 1.5f);
                    if (_target == null) { SetState(EnemyState.Idle); break; }
                    var dx = _target.transform.position.x - transform.position.x;
                    Facing = dx >= 0f ? 1 : -1;
                    if (Mathf.Abs(dx) <= config.attackRange && InVerticalRange(_target))
                    {
                        v.x = 0f;
                        if (Time.time >= _nextAttack) SetState(EnemyState.Attack);
                    }
                    else
                    {
                        v.x = Mathf.MoveTowards(v.x, Facing * config.moveSpeed, config.acceleration * Time.fixedDeltaTime);
                    }
                    break;

                case EnemyState.Attack:
                    if (_stateTime < config.attackWindup)
                    {
                        v.x = 0f;
                    }
                    else if (_stateTime < config.attackWindup + config.lungeDuration)
                    {
                        v.x = Facing * config.lungeSpeed;
                        TryStrike();
                    }
                    else
                    {
                        TryStrike();
                        v.x = 0f;
                        _nextAttack = Time.time + config.attackInterval - (config.attackWindup + config.lungeDuration);
                        SetState(EnemyState.Chase);
                    }
                    break;

                case EnemyState.Hurt:
                    if (_stateTime >= config.hurtStun) SetState(_target != null ? EnemyState.Chase : EnemyState.Idle);
                    break;

                case EnemyState.Dead:
                    v.x = 0f;
                    break;
            }
            _body.linearVelocity = v;
        }

        void TryStrike()
        {
            if (_strikeDone) return;
            foreach (var player in PlayerMotor.Active)
            {
                if (!IsValid(player) || !InVerticalRange(player)) continue;
                var dx = player.transform.position.x - transform.position.x;
                if (dx * Facing < -0.2f || Mathf.Abs(dx) > config.attackRange + 0.1f) continue;
                _strikeDone = true;
                player.GetComponent<Health>()?.TakeDamage(
                    new DamageInfo(config.attackDamage, Team.Enemies, transform.position));
            }
            if (_strikeDone) Struck?.Invoke();
        }

        void OnDamaged(DamageInfo info)
        {
            if (_health.IsDead || config == null) return;
            var dir = transform.position.x >= info.SourcePosition.x ? 1f : -1f;
            _body.linearVelocity = new Vector2(dir * config.hurtKnockback, _body.linearVelocity.y);
            _target ??= FindTarget(float.PositiveInfinity);
            if (config.hurtStun > 0f) SetState(EnemyState.Hurt);
        }

        void OnDied(Health _)
        {
            SetState(EnemyState.Dead);
            foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.linearVelocity = Vector2.zero;
            Destroy(gameObject, config != null ? config.corpseTime : 0.5f);
        }

        bool IsValid(PlayerMotor p)
        {
            if (p == null || !p.isActiveAndEnabled) return false;
            var h = p.GetComponent<Health>();
            return h == null || !h.IsDead;
        }

        bool InVerticalRange(PlayerMotor p) =>
            Mathf.Abs(p.transform.position.y - transform.position.y) <= config.verticalTolerance;

        PlayerMotor FindTarget(float range)
        {
            PlayerMotor best = null;
            var bestDist = range;
            foreach (var p in PlayerMotor.Active)
            {
                if (!IsValid(p) || !InVerticalRange(p)) continue;
                var d = Mathf.Abs(p.transform.position.x - transform.position.x);
                if (d <= bestDist) { best = p; bestDist = d; }
            }
            return best;
        }
    }
}
