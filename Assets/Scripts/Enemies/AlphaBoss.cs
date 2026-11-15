using System.Collections.Generic;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Enemies
{
    public enum AlphaState
    {
        Dormant,       // IDLE CLOSED: un cofre entre los restos
        Opening,       // OPENINIG
        Revealed,      // IDLE OPEN: se muestra desde el interior
        Idle,          // IDLE OPEN o IDLE TRANSFORMED según la fase
        Walk,          // WALK
        Attack1,       // ATACK1: lengüetazo de alcance medio
        Attack2,       // ATTACK2: embestida
        Hurt,          // HURT
        Transforming,  // TRANSFORM
        Dead           // DEATH
    }

    /// <summary>
    /// Alfa, jefe final del Nivel 2 (Docs/NIVEL2/nivel2jefe.md). Máquina de estados con las diez animaciones originales:
    /// aparece desde el cofre cuando un protagonista se acerca, combate en su forma inicial, se transforma al bajar de
    /// <see cref="AlphaConfig.transformAtHealth"/> (más rápido y agresivo) y muere con DEATH. Muerto no ataca nunca más.
    /// Cerrado y durante la transformación no recibe daño (el cuerpo no tiene colisionador activo).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health))]
    public class AlphaBoss : MonoBehaviour
    {
        [SerializeField] AlphaConfig config;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] BoxCollider2D body;
        [Tooltip("Límites horizontales de la arena (u).")]
        [SerializeField] float arenaMinX, arenaMaxX;
        [Tooltip("Color base del sprite (el arte original es muy claro para la luz del atardecer).")]
        [SerializeField] Color baseColor = Color.white;

        Rigidbody2D _rb;
        Health _health;
        PlayerMotor _target;
        float _stateTime;
        float _nextAttack;
        float _lastHurt = float.NegativeInfinity;
        float _damageSinceHurt;
        float _flashUntil;
        bool _hitDone;
        readonly Dictionary<string, float> _clipLength = new Dictionary<string, float>();
        readonly HashSet<Health> _chargeHits = new HashSet<Health>();

        public AlphaState State { get; private set; } = AlphaState.Dormant;
        public bool Transformed { get; private set; }
        public bool FightStarted { get; private set; }
        public int Facing { get; private set; } = -1;
        public Health Health => _health != null ? _health : _health = GetComponent<Health>();
        public AlphaConfig Config => config;
        public string CurrentAnimation { get; private set; } = "IDLE CLOSED";

        public event System.Action<AlphaState> StateChanged;
        /// <summary>Empieza la apertura del cofre (las cinemáticas bloquean el control y encuadran la escena).</summary>
        public event System.Action OpeningStarted;
        public event System.Action FightBegan;
        public event System.Action TransformStarted;
        public event System.Action Defeated;
        public event System.Action<float> Attacked;

        public void Configure(AlphaConfig alphaConfig, Animator anim, SpriteRenderer spriteRenderer, BoxCollider2D bodyCollider, float minX, float maxX,
            Color? tint = null)
        {
            baseColor = tint ?? Color.white;
            config = alphaConfig;
            animator = anim;
            sprite = spriteRenderer;
            body = bodyCollider;
            arenaMinX = minX;
            arenaMaxX = maxX;
        }

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.freezeRotation = true;
            _health = GetComponent<Health>();
            if (config != null) _health.Configure(Team.Enemies, config.maxHealth, 0f);
            if (animator != null && animator.runtimeAnimatorController != null)
                foreach (var clip in animator.runtimeAnimatorController.animationClips)
                    _clipLength[clip.name] = clip.length;
            if (body != null) body.enabled = false;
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

        float Length(string anim) => _clipLength.TryGetValue(anim, out var l) ? l : 0.6f;

        void Play(string anim)
        {
            CurrentAnimation = anim;
            if (animator != null && animator.runtimeAnimatorController != null) animator.Play(anim, 0, 0f);
        }

        string IdleAnim => Transformed ? "IDLE TRANSFORMED" : "IDLE OPEN";

        void SetState(AlphaState s)
        {
            State = s;
            _stateTime = 0f;
            _hitDone = false;
            switch (s)
            {
                case AlphaState.Dormant: Play("IDLE CLOSED"); break;
                case AlphaState.Opening: Play("OPENINIG"); break;
                case AlphaState.Revealed: Play("IDLE OPEN"); break;
                case AlphaState.Idle: Play(IdleAnim); break;
                case AlphaState.Walk: Play("WALK"); break;
                case AlphaState.Attack1: Play("ATACK1"); break;
                case AlphaState.Attack2: Play("ATTACK2"); _chargeHits.Clear(); break;
                case AlphaState.Hurt: Play("HURT"); break;
                case AlphaState.Transforming: Play("TRANSFORM"); break;
                case AlphaState.Dead: Play("DEATH"); break;
            }
            StateChanged?.Invoke(s);
        }

        /// <summary>Abre el cofre (lo llama la propia detección o una cinemática).</summary>
        public void BeginOpening()
        {
            if (State != AlphaState.Dormant) return;
            SetState(AlphaState.Opening);
            OpeningStarted?.Invoke();
        }

        void FixedUpdate()
        {
            if (config == null) return;
            _stateTime += Time.fixedDeltaTime;
            var vx = 0f;

            switch (State)
            {
                case AlphaState.Dormant:
                    var near = Nearest();
                    if (near != null && Mathf.Abs(near.transform.position.x - transform.position.x) <= config.activationRange) BeginOpening();
                    break;

                case AlphaState.Opening:
                    if (_stateTime >= Length("OPENINIG")) SetState(AlphaState.Revealed);
                    break;

                case AlphaState.Revealed:
                    if (_stateTime >= config.revealHold)
                    {
                        FightStarted = true;
                        if (body != null) body.enabled = true;
                        _nextAttack = Time.time + 0.6f;
                        SetState(AlphaState.Idle);
                        FightBegan?.Invoke();
                    }
                    break;

                case AlphaState.Idle:
                    _target = Nearest();
                    if (_target != null) FaceTarget();
                    if (_stateTime >= (Transformed ? config.transformedIdleTime : config.idleTime)) Decide();
                    break;

                case AlphaState.Walk:
                    _target = Nearest();
                    if (_target == null) { SetState(AlphaState.Idle); break; }
                    FaceTarget();
                    var dist = Mathf.Abs(_target.transform.position.x - transform.position.x);
                    vx = Facing * (Transformed ? config.transformedWalkSpeed : config.walkSpeed);
                    if (Time.time >= _nextAttack && dist <= config.attack1Range) StartAttack(false);
                    else if (Time.time >= _nextAttack && dist >= config.attack2PreferredRange * 0.8f && Random.value < Chance2() * Time.fixedDeltaTime * 2f)
                        StartAttack(true);
                    else if (_stateTime > 2.5f) SetState(AlphaState.Idle);
                    break;

                case AlphaState.Attack1:
                    if (!_hitDone && _stateTime >= config.attack1HitTime)
                    {
                        _hitDone = true;
                        HitInFront(config.attack1Range + 0.3f, config.attack1Damage);
                    }
                    if (_stateTime >= Length("ATACK1")) EndAttack();
                    break;

                case AlphaState.Attack2:
                    if (_stateTime >= config.attack2Windup && _stateTime < config.attack2Windup + config.chargeDuration)
                    {
                        vx = Facing * config.chargeSpeed;
                        HitAround(config.chargeHitRadius, config.attack2Damage);
                    }
                    if (_stateTime >= Mathf.Max(Length("ATTACK2"), config.attack2Windup + config.chargeDuration)) EndAttack();
                    break;

                case AlphaState.Hurt:
                    if (_stateTime >= Length("HURT")) SetState(AlphaState.Idle);
                    break;

                case AlphaState.Transforming:
                    if (_stateTime >= Length("TRANSFORM"))
                    {
                        Transformed = true;
                        if (body != null) body.enabled = true;
                        _nextAttack = Time.time + 0.4f;
                        SetState(AlphaState.Idle);
                    }
                    break;

                case AlphaState.Dead:
                    break;
            }

            // Dentro de la arena.
            var x = _rb.position.x;
            if ((x <= arenaMinX && vx < 0f) || (x >= arenaMaxX && vx > 0f)) vx = 0f;
            _rb.linearVelocity = new Vector2(vx, _rb.linearVelocity.y);
        }

        void LateUpdate()
        {
            if (sprite == null) return;
            // Los fotogramas originales miran a la derecha.
            sprite.flipX = Facing < 0;
            sprite.color = Time.time < _flashUntil ? new Color(1f, 0.5f, 0.5f) : baseColor;
        }

        float Chance2() => Transformed ? config.transformedAttack2Chance : config.attack2Chance;

        void Decide()
        {
            _target = Nearest();
            if (_target == null) { _stateTime = 0f; return; }
            FaceTarget();
            var dist = Mathf.Abs(_target.transform.position.x - transform.position.x);
            if (Time.time < _nextAttack) { SetState(AlphaState.Walk); return; }
            if (dist <= config.attack1Range) StartAttack(Random.value < Chance2() * 0.5f);
            else if (dist >= config.attack2PreferredRange * 0.8f && Random.value < Chance2()) StartAttack(true);
            else SetState(AlphaState.Walk);
        }

        void StartAttack(bool charge)
        {
            FaceTarget();
            SetState(charge ? AlphaState.Attack2 : AlphaState.Attack1);
            Attacked?.Invoke(charge ? 2f : 1f);
        }

        void EndAttack()
        {
            _nextAttack = Time.time + (Transformed ? config.transformedAttackCooldown : config.attackCooldown);
            SetState(AlphaState.Idle);
        }

        void FaceTarget()
        {
            if (_target == null) return;
            var dx = _target.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.2f) Facing = dx > 0f ? 1 : -1;
        }

        void HitInFront(float reach, float damage)
        {
            foreach (var p in PlayerMotor.Active)
            {
                var d = p.transform.position - transform.position;
                if (d.x * Facing < -0.4f || Mathf.Abs(d.x) > reach || d.y > config.hitHeight || d.y < -1f) continue;
                Damage(p, damage);
            }
        }

        void HitAround(float radius, float damage)
        {
            foreach (var p in PlayerMotor.Active)
            {
                var d = p.transform.position - transform.position;
                if (Mathf.Abs(d.x) > radius || d.y > config.hitHeight || d.y < -1f) continue;
                var h = p.GetComponent<Health>();
                if (h == null || _chargeHits.Contains(h)) continue;
                _chargeHits.Add(h);
                Damage(p, damage);
            }
        }

        void Damage(PlayerMotor p, float amount)
        {
            var h = p.GetComponent<Health>();
            if (h != null) h.TakeDamage(new DamageInfo(amount, Team.Enemies, transform.position));
        }

        void OnDamaged(DamageInfo info)
        {
            if (_health.IsDead) return;
            _flashUntil = Time.time + 0.08f;
            _damageSinceHurt += info.Amount;
            if (!Transformed && _health.Normalized <= config.transformAtHealth)
            {
                // Transformación: invulnerable mientras dura.
                if (body != null) body.enabled = false;
                SetState(AlphaState.Transforming);
                TransformStarted?.Invoke();
                return;
            }
            var busy = State == AlphaState.Attack1 || State == AlphaState.Attack2 || State == AlphaState.Transforming;
            if (!busy && Time.time - _lastHurt >= config.hurtCooldown && _damageSinceHurt >= config.hurtThreshold)
            {
                _lastHurt = Time.time;
                _damageSinceHurt = 0f;
                SetState(AlphaState.Hurt);
            }
        }

        void OnDied(Health _)
        {
            if (body != null) body.enabled = false;
            _rb.linearVelocity = Vector2.zero;
            SetState(AlphaState.Dead);
            Defeated?.Invoke();
        }

        PlayerMotor Nearest()
        {
            PlayerMotor best = null;
            var bestDist = float.PositiveInfinity;
            foreach (var p in PlayerMotor.Active)
            {
                var h = p.GetComponent<Health>();
                if (h != null && h.IsDead) continue;
                var d = Mathf.Abs(p.transform.position.x - transform.position.x);
                if (d < bestDist) { best = p; bestDist = d; }
            }
            return best;
        }
    }
}
