using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Enemies
{
    public enum BatState
    {
        Hanging,
        Waking,
        Flying,
        Diving,
        Recovering,
        Hurt,
        Dead
    }

    /// <summary>
    /// Bat (Nivel 2): cuelga boca abajo de una estructura elevada («fall»), despierta cuando un protagonista se acerca
    /// («fly-to-fall» al revés), planea por encima de su objetivo («fly») y cada cierto tiempo se lanza en picado
    /// («attack»). Mientras planea queda por encima del disparo de pie: se le alcanza en el picado o saltando.
    /// Cuerpo dinámico sin gravedad para que los proyectiles (cinemáticos) y la katana lo detecten.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health))]
    public class BatBrain : MonoBehaviour
    {
        [SerializeField] BatConfig config;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer sprite;

        Rigidbody2D _body;
        Health _health;
        PlayerMotor _target;
        float _stateTime;
        float _nextDive;
        bool _hitDone;
        float _groundY;
        float _wakeDuration = 0.3f;
        float _flashUntil;

        public BatState State { get; private set; } = BatState.Hanging;
        /// <summary>Disponible aunque el Bat siga desactivado (antes de su Awake, mientras espera a su encuentro).</summary>
        public Health Health => _health != null ? _health : _health = GetComponent<Health>();
        public BatConfig Config => config;
        public int Facing { get; private set; } = 1;

        public event System.Action<BatState> StateChanged;
        public event System.Action Struck;

        public void Configure(BatConfig batConfig, Animator anim, SpriteRenderer spriteRenderer)
        {
            config = batConfig;
            animator = anim;
            sprite = spriteRenderer;
        }

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.gravityScale = 0f;
            _body.freezeRotation = true;
            _health = GetComponent<Health>();
            if (config != null) _health.Configure(Team.Enemies, config.maxHealth, 0f);
            if (animator != null && animator.runtimeAnimatorController != null)
                foreach (var clip in animator.runtimeAnimatorController.animationClips)
                    if (clip.name == "bat_fly-to-fall") _wakeDuration = clip.length;
        }

        void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
            Play("fall");
        }

        void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        void Play(string state)
        {
            if (animator != null && animator.runtimeAnimatorController != null) animator.Play(state, 0, 0f);
        }

        void SetState(BatState s)
        {
            if (State == s) return;
            State = s;
            _stateTime = 0f;
            switch (s)
            {
                case BatState.Waking: Play("wake"); break;
                case BatState.Flying: case BatState.Recovering: Play("fly"); break;
                case BatState.Diving: Play("attack"); _hitDone = false; break;
                case BatState.Hurt: Play("hurt"); break;
                case BatState.Dead: Play("death"); break;
            }
            StateChanged?.Invoke(s);
        }

        /// <summary>Despierta ya (encuentros que lo activan desde fuera).</summary>
        public void Wake()
        {
            if (State == BatState.Hanging) SetState(BatState.Waking);
        }

        void FixedUpdate()
        {
            if (config == null) return;
            var dt = Time.fixedDeltaTime;
            _stateTime += dt;
            var v = Vector2.zero;

            switch (State)
            {
                case BatState.Hanging:
                    _target = FindTarget(config.wakeRange);
                    if (_target != null) SetState(BatState.Waking);
                    break;

                case BatState.Waking:
                    if (_stateTime >= _wakeDuration)
                    {
                        _nextDive = Time.time + config.attackInterval * 0.6f;
                        SetState(BatState.Flying);
                    }
                    break;

                case BatState.Flying:
                case BatState.Recovering:
                    if (!IsValid(_target)) _target = FindTarget(float.PositiveInfinity);
                    if (_target == null) break;
                    var side = transform.position.x <= _target.transform.position.x ? -1f : 1f;
                    var hover = (Vector2)_target.transform.position +
                                new Vector2(side * config.hoverOffsetX, config.hoverHeight + Mathf.Sin(Time.time * 4f) * config.bobAmplitude);
                    v = Seek(hover, config.flySpeed);
                    Face(_target.transform.position.x - transform.position.x);
                    if (State == BatState.Recovering && _stateTime > 0.6f) SetState(BatState.Flying);
                    if (State == BatState.Flying && Time.time >= _nextDive && Vector2.Distance(transform.position, hover) < 1.2f)
                        SetState(BatState.Diving);
                    break;

                case BatState.Diving:
                    if (!IsValid(_target)) { SetState(BatState.Recovering); break; }
                    var chest = Chest(_target);
                    v = Seek(chest, config.diveSpeed);
                    Face(chest.x - transform.position.x);
                    if (!_hitDone)
                    {
                        foreach (var player in PlayerMotor.Active)
                        {
                            if (!IsValid(player) || Vector2.Distance(transform.position, Chest(player)) > config.hitRadius) continue;
                            _hitDone = true;
                            player.GetComponent<Health>()?.TakeDamage(
                                new DamageInfo(config.attackDamage, Team.Enemies, transform.position));
                        }
                        if (_hitDone) Struck?.Invoke();
                    }
                    if (_hitDone || _stateTime >= config.diveMaxTime)
                    {
                        _nextDive = Time.time + config.attackInterval;
                        SetState(BatState.Recovering);
                    }
                    break;

                case BatState.Hurt:
                    v = _body.linearVelocity * 0.85f;
                    if (_stateTime >= config.hurtStun)
                    {
                        _nextDive = Mathf.Max(_nextDive, Time.time + config.attackInterval * 0.5f);
                        SetState(BatState.Recovering);
                    }
                    break;

                case BatState.Dead:
                    // El cuerpo cae hasta el suelo y allí desaparece.
                    var y = Mathf.Max(_groundY, _body.position.y - config.deathFallSpeed * dt);
                    _body.MovePosition(new Vector2(_body.position.x, y));
                    return;
            }
            _body.linearVelocity = v;
        }

        void LateUpdate()
        {
            if (sprite == null) return;
            // Los fotogramas originales miran a la derecha.
            sprite.flipX = Facing < 0;
            sprite.color = Time.time < _flashUntil ? new Color(1f, 0.45f, 0.45f) : Color.white;
        }

        Vector2 Seek(Vector2 point, float speed)
        {
            var to = point - (Vector2)transform.position;
            var d = to.magnitude;
            if (d < 0.05f) return Vector2.zero;
            return to / d * Mathf.Min(speed, d / Time.fixedDeltaTime);
        }

        void Face(float dx)
        {
            if (Mathf.Abs(dx) > 0.05f) Facing = dx > 0f ? 1 : -1;
        }

        static Vector2 Chest(PlayerMotor p) => (Vector2)p.transform.position + Vector2.up * 0.9f;

        void OnDamaged(DamageInfo info)
        {
            if (_health.IsDead) return;
            _flashUntil = Time.time + 0.1f;
            if (State == BatState.Hanging || State == BatState.Waking)
            {
                _target ??= FindTarget(float.PositiveInfinity);
                SetState(BatState.Flying);
                return;
            }
            var dir = ((Vector2)transform.position - info.SourcePosition).normalized;
            _body.linearVelocity = dir * config.hurtKnockback;
            SetState(BatState.Hurt);
        }

        void OnDied(Health _)
        {
            foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.linearVelocity = Vector2.zero;
            var hit = Physics2D.Raycast(transform.position, Vector2.down, 30f, Layer.Mask(Layer.Ground));
            _groundY = hit.collider != null ? hit.point.y : transform.position.y - 30f;
            SetState(BatState.Dead);
            Destroy(gameObject, config.corpseTime + 1.5f);
        }

        bool IsValid(PlayerMotor p)
        {
            if (p == null || !p.isActiveAndEnabled) return false;
            var h = p.GetComponent<Health>();
            return h == null || !h.IsDead;
        }

        PlayerMotor FindTarget(float range)
        {
            PlayerMotor best = null;
            var bestDist = range;
            foreach (var p in PlayerMotor.Active)
            {
                if (!IsValid(p)) continue;
                if (Mathf.Abs(p.transform.position.y - transform.position.y) > config.wakeHeight) continue;
                var d = Mathf.Abs(p.transform.position.x - transform.position.x);
                if (d <= bestDist) { best = p; bestDist = d; }
            }
            return best;
        }
    }
}
