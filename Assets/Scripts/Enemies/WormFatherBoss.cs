using System.Collections.Generic;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Enemies
{
    public enum WormFatherState
    {
        Hidden,      // bajo tierra, antes del combate
        Emerging,    // sale del suelo (primera mitad de la fila RETREAT)
        Idle,        // IDLE: observa a los jugadores
        Crawl,       // CRAWL: se arrastra hacia su objetivo
        Bite,        // ATTACK: mordida frontal
        ChargeWindup,// ATTACK (anticipación) antes de la embestida
        Charge,      // CRAWL acelerado: embestida horizontal
        Slam,        // ATTACK: golpe corporal contra el suelo
        Spit,        // ATTACK: escupe ácido
        Stunned,     // tras el golpe al suelo: ventana corta de vulnerabilidad
        Hurt,        // HURT: cae al acumular daño
        Vulnerable,  // HURT (último fotograma): tumbado, punto débil expuesto
        Recovering,  // HURT al revés: se levanta
        Retreating,  // RETREAT: derrotado, se entierra y se va
        Gone
    }

    /// <summary>
    /// El Padre de los Gusanos, jefe final del Nivel 3. Máquina de estados con las animaciones IDLE, CRAWL, ATTACK,
    /// HURT y RETREAT. Ataques: mordida frontal, embestida horizontal, golpe contra el suelo (onda que se esquiva
    /// saltando) y escupitajo de ácido. Al acumular daño cae y deja expuesta la cabeza (punto débil, daño
    /// multiplicado). Derrotado, deja de atacar, se retira enterrándose y se desactiva.
    /// Las cifras viven en <see cref="WormFatherConfig"/>; la geometría del arte, en el prefab.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health))]
    public sealed class WormFatherBoss : MonoBehaviour
    {
        public const string ParamMoving = "IsMoving";
        public const string ParamAttacking = "IsAttacking";
        public const string ParamHurt = "IsHurt";
        public const string ParamRetreating = "IsRetreating";
        public const string ParamEmerging = "IsEmerging";
        public const string ParamAttackSpeed = "AttackSpeed";
        public const string ParamMoveSpeed = "MoveSpeed";

        [SerializeField] WormFatherConfig config;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer visual;
        [Tooltip("Zona del cuerpo que recibe golpes y hace daño por contacto.")]
        [SerializeField] BoxCollider2D body;
        [Tooltip("Punto débil (cabeza y mandíbula).")]
        [SerializeField] BoxCollider2D weakPoint;
        [Tooltip("Marca visual del punto débil durante la ventana de vulnerabilidad.")]
        [SerializeField] SpriteRenderer weakPointMarker;
        [Header("Geometría (u, mirando a la derecha, desde el apoyo)")]
        [SerializeField] Vector2 bodyCenter = new Vector2(0.6f, 2.1f);
        [SerializeField] Vector2 headCenter = new Vector2(3.3f, 2.0f);
        [Tooltip("Cabeza con el jefe tumbado (HURT): la fila lo dibuja caído hacia atrás.")]
        [SerializeField] Vector2 lyingHeadCenter = new Vector2(-1.6f, 1.0f);
        [Tooltip("Boca desde la que escupe ácido.")]
        [SerializeField] Vector2 mouth = new Vector2(3.6f, 2.4f);
        [Header("Arena")]
        [SerializeField] float arenaMinX;
        [SerializeField] float arenaMaxX;
        [SerializeField] float groundY;
        [Tooltip("Sprite de los escupitajos de ácido.")]
        [SerializeField] Sprite acidSprite;

        Rigidbody2D _rb;
        Health _health;
        PlayerMotor _target;
        float _stateTime;
        float _nextAttack;
        float _nextStagger;
        float _damageSinceStagger;
        float _flashUntil;
        bool _hitDone;
        int _comboLeft;
        Color _baseColor = Color.white;
        readonly Dictionary<string, float> _clipLength = new Dictionary<string, float>();
        readonly HashSet<Health> _struck = new HashSet<Health>();
        readonly Dictionary<Health, float> _contactReady = new Dictionary<Health, float>();
        // Un mismo golpe de katana puede tocar cuerpo y cabeza a la vez: cuenta una sola vez (el mayor).
        int _hitFrame = -1;
        Vector2 _hitSource;
        float _hitApplied;

        public WormFatherState State { get; private set; } = WormFatherState.Hidden;
        public int Facing { get; private set; } = -1;
        public Health Health => _health != null ? _health : _health = GetComponent<Health>();
        public WormFatherConfig Config => config;
        public bool IsVulnerable => State == WormFatherState.Vulnerable || State == WormFatherState.Stunned;
        public bool Defeated => State == WormFatherState.Retreating || State == WormFatherState.Gone;

        public event System.Action<WormFatherState> StateChanged;
        /// <summary>Termina de emerger: empieza el combate.</summary>
        public event System.Action FightBegan;
        /// <summary>Vida a cero: deja de combatir y empieza la retirada.</summary>
        public event System.Action DefeatStarted;
        /// <summary>Terminó la retirada y el objeto se desactiva.</summary>
        public event System.Action Left;

        WormFatherConfig.Phase Rhythm => config.combat;

        public void Configure(WormFatherConfig bossConfig, Animator anim, SpriteRenderer sprite, BoxCollider2D bodyBox,
            BoxCollider2D weakBox, SpriteRenderer marker, float minX, float maxX, float floorY, Sprite acid)
        {
            config = bossConfig;
            animator = anim;
            visual = sprite;
            body = bodyBox;
            weakPoint = weakBox;
            weakPointMarker = marker;
            arenaMinX = minX;
            arenaMaxX = maxX;
            groundY = floorY;
            acidSprite = acid;
        }

        public void SetArena(float minX, float maxX, float floorY)
        {
            arenaMinX = minX;
            arenaMaxX = maxX;
            groundY = floorY;
        }

        public void SetGeometry(Vector2 bodyCentre, Vector2 bodySize, Vector2 head, Vector2 headSize, Vector2 lyingHead, Vector2 mouthPoint)
        {
            bodyCenter = bodyCentre;
            headCenter = head;
            lyingHeadCenter = lyingHead;
            mouth = mouthPoint;
            if (body != null) body.size = bodySize;
            if (weakPoint != null) weakPoint.size = headSize;
        }

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _health = GetComponent<Health>();
            if (config != null) _health.Configure(Team.Enemies, config.maxHealth, 0f);
            if (visual != null) _baseColor = visual.color;
            if (animator != null && animator.runtimeAnimatorController != null)
                foreach (var clip in animator.runtimeAnimatorController.animationClips)
                    _clipLength[clip.name] = clip.length;
            SetHitboxes(false);
            if (weakPointMarker != null) weakPointMarker.enabled = false;
        }

        void OnEnable()
        {
            Health.Died += OnDied;
        }

        void OnDisable()
        {
            Health.Died -= OnDied;
        }

        float Length(string clip) => _clipLength.TryGetValue(clip, out var l) ? l : 0.8f;

        // ------------------------------------------------------------------ control externo

        /// <summary>Sale del suelo y empieza el combate (lo llama el encuentro al entrar los dos en la arena).</summary>
        public void Emerge()
        {
            if (State != WormFatherState.Hidden) return;
            gameObject.SetActive(true);
            SetState(WormFatherState.Emerging);
            LastDawn.Audio.AudioManager.Play("alpha_roar", transform.position);
        }

        // ------------------------------------------------------------------ bucle

        void FixedUpdate()
        {
            if (config == null) return;
            var dt = Time.fixedDeltaTime;
            _stateTime += dt;
            var vx = 0f;
            switch (State)
            {
                case WormFatherState.Emerging:
                    if (_stateTime >= Length("Boss_Emerge"))
                    {
                        SetHitboxes(true);
                        _nextAttack = Time.time + config.introDelay;
                        SetState(WormFatherState.Idle);
                        FightBegan?.Invoke();
                    }
                    break;

                case WormFatherState.Idle:
                    _target = Nearest();
                    FaceTarget();
                    if (_stateTime >= Rhythm.idleTime) Decide();
                    break;

                case WormFatherState.Crawl:
                    _target = Nearest();
                    if (_target == null) { SetState(WormFatherState.Idle); break; }
                    FaceTarget();
                    var gap = Mathf.Abs(_target.transform.position.x - HeadWorld().x);
                    if (gap > config.preferredDistance * 0.5f) vx = Facing * Rhythm.moveSpeed;
                    if (Time.time >= _nextAttack && (gap <= config.biteRange || _stateTime > 2.2f)) Decide();
                    else if (_stateTime > 3f) SetState(WormFatherState.Idle);
                    break;

                case WormFatherState.Bite:
                    if (!_hitDone && Progress("Boss_Attack") >= config.biteHitTime)
                    {
                        _hitDone = true;
                        LastDawn.Audio.AudioManager.Play("alpha_attack", transform.position);
                        var centre = HeadWorld() + new Vector2(Facing * config.biteBox.x * 0.3f, 0f);
                        HitBox(centre, config.biteBox, config.biteDamage);
                    }
                    if (Progress("Boss_Attack") >= 1f) EndAttack();
                    break;

                case WormFatherState.ChargeWindup:
                    if (_stateTime >= config.chargeWindup)
                    {
                        _struck.Clear();
                        LastDawn.Audio.AudioManager.Play("roach_charge", transform.position);
                        SetState(WormFatherState.Charge);
                    }
                    break;

                case WormFatherState.Charge:
                    vx = Facing * config.chargeSpeed;
                    HitBox(BodyWorld(), body != null ? body.size + new Vector2(1.2f, 0f) : Vector2.one * 3f, config.chargeDamage, true);
                    if (_stateTime >= config.chargeDuration || AtWall(vx)) EndAttack();
                    break;

                case WormFatherState.Slam:
                    if (!_hitDone && Progress("Boss_Attack") >= config.slamHitTime)
                    {
                        _hitDone = true;
                        Slam();
                    }
                    if (Progress("Boss_Attack") >= 1f)
                    {
                        if (config.slamRecovery > 0f) SetState(WormFatherState.Stunned);
                        else EndAttack();
                    }
                    break;

                case WormFatherState.Stunned:
                    if (_stateTime >= config.slamRecovery) EndAttack();
                    break;

                case WormFatherState.Spit:
                    if (!_hitDone && Progress("Boss_Attack") >= config.acidSpitTime)
                    {
                        _hitDone = true;
                        Spit();
                    }
                    if (Progress("Boss_Attack") >= 1f) EndAttack();
                    break;

                case WormFatherState.Hurt:
                    if (_stateTime >= Length("Boss_Hurt")) SetState(WormFatherState.Vulnerable);
                    break;

                case WormFatherState.Vulnerable:
                    if (_stateTime >= Rhythm.vulnerabilityDuration) SetState(WormFatherState.Recovering);
                    break;

                case WormFatherState.Recovering:
                    if (_stateTime >= Length("Boss_Recover"))
                    {
                        _nextAttack = Time.time + Rhythm.attackCooldown * 0.5f;
                        SetState(WormFatherState.Idle);
                    }
                    break;

                case WormFatherState.Retreating:
                    vx = config.retreatSpeed;
                    if (_stateTime >= Length("Boss_Retreat"))
                    {
                        SetState(WormFatherState.Gone);
                        Left?.Invoke();
                        gameObject.SetActive(false);
                        return;
                    }
                    break;
            }

            if (State != WormFatherState.Retreating && AtWall(vx)) vx = 0f;
            _rb.MovePosition(_rb.position + new Vector2(vx * dt, 0f));
            if (!Defeated && State != WormFatherState.Emerging) ContactDamage();
        }

        void LateUpdate()
        {
            if (visual != null)
            {
                // Los fotogramas originales miran a la derecha.
                visual.flipX = Facing < 0;
                var flash = Time.time < _flashUntil;
                visual.color = flash ? new Color(1f, 0.55f, 0.5f) : _baseColor;
            }
            PlaceHitboxes();
            if (weakPointMarker != null)
            {
                weakPointMarker.enabled = IsVulnerable;
                if (IsVulnerable)
                {
                    weakPointMarker.transform.localPosition = weakPoint.transform.localPosition;
                    var c = weakPointMarker.color;
                    c.a = 0.35f + 0.35f * Mathf.PingPong(Time.time * 4f, 1f);
                    weakPointMarker.color = c;
                }
            }
        }

        // ------------------------------------------------------------------ decisiones

        void Decide()
        {
            _target = Nearest();
            if (_target == null) { _stateTime = 0f; return; }
            FaceTarget();
            if (Time.time < _nextAttack) { SetState(WormFatherState.Crawl); return; }
            var gap = Mathf.Abs(_target.transform.position.x - HeadWorld().x);
            var w = Rhythm.attackWeights;
            // La mordida solo de cerca; de lejos, embestida o ácido; el golpe al suelo, a media distancia.
            var bite = gap <= config.biteRange ? w.x : 0f;
            var charge = gap > config.biteRange * 0.8f ? w.y : w.y * 0.3f;
            var slam = gap <= config.slamRadius ? w.z : 0f;
            var acid = gap > config.biteRange ? w.w : w.w * 0.3f;
            var total = bite + charge + slam + acid;
            if (total <= 0f) { SetState(WormFatherState.Crawl); return; }
            if (_comboLeft <= 0) _comboLeft = Mathf.Max(1, Rhythm.comboLength);
            var roll = Random.value * total;
            if ((roll -= bite) < 0f) SetState(WormFatherState.Bite);
            else if ((roll -= charge) < 0f) SetState(WormFatherState.ChargeWindup);
            else if ((roll -= slam) < 0f) SetState(WormFatherState.Slam);
            else SetState(WormFatherState.Spit);
        }

        void EndAttack()
        {
            _comboLeft--;
            if (_comboLeft > 0 && !Defeated)
            {
                // Combinación: encadena otro ataque tras una pausa mínima.
                _nextAttack = Time.time;
                _target = Nearest();
                FaceTarget();
                SetState(WormFatherState.Idle);
                _stateTime = Rhythm.idleTime * 0.7f;
                return;
            }
            _nextAttack = Time.time + Rhythm.attackCooldown;
            SetState(WormFatherState.Idle);
        }

        void SetState(WormFatherState s)
        {
            State = s;
            _stateTime = 0f;
            _hitDone = false;
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                var attacking = s == WormFatherState.Bite || s == WormFatherState.Slam || s == WormFatherState.Spit ||
                                s == WormFatherState.ChargeWindup;
                animator.SetBool(ParamEmerging, s == WormFatherState.Emerging);
                animator.SetBool(ParamAttacking, attacking);
                animator.SetBool(ParamMoving, s == WormFatherState.Crawl || s == WormFatherState.Charge);
                animator.SetBool(ParamHurt, s == WormFatherState.Hurt || s == WormFatherState.Vulnerable);
                animator.SetBool(ParamRetreating, s == WormFatherState.Retreating || s == WormFatherState.Gone);
                animator.SetFloat(ParamAttackSpeed, s == WormFatherState.ChargeWindup
                    ? Length("Boss_Attack") * 0.4f / Mathf.Max(0.05f, config.chargeWindup)
                    : Rhythm.attackAnimSpeed);
                animator.SetFloat(ParamMoveSpeed, s == WormFatherState.Charge ? 2.4f : Mathf.Max(0.6f, Rhythm.moveSpeed / 1.8f));
            }
            StateChanged?.Invoke(s);
        }

        /// <summary>Avance (0–1) de una animación de ataque, contando su velocidad.</summary>
        float Progress(string clip) => _stateTime * Rhythm.attackAnimSpeed / Mathf.Max(0.05f, Length(clip));

        // ------------------------------------------------------------------ ataques

        void Slam()
        {
            LastDawn.Audio.AudioManager.Play("alpha_impact", transform.position);
            var impulse = GetComponent<Unity.Cinemachine.CinemachineImpulseSource>();
            if (impulse != null) impulse.GenerateImpulse(0.8f);
            var centre = BodyWorld().x;
            foreach (var p in PlayerMotor.Active)
            {
                var h = p.GetComponent<Health>();
                if (h == null || h.IsDead) continue;
                var pos = p.transform.position;
                // La onda recorre el suelo: solo golpea a quien esté apoyado (saltar la esquiva).
                if (Mathf.Abs(pos.x - centre) <= config.slamRadius && pos.y - groundY <= config.slamHeight)
                    h.TakeDamage(new DamageInfo(config.slamDamage, Team.Enemies, transform.position));
            }
        }

        void Spit()
        {
            LastDawn.Audio.AudioManager.Play("slime_attack", transform.position);
            if (_target == null) _target = Nearest();
            if (_target == null) return;
            var from = (Vector2)transform.position + new Vector2(mouth.x * Facing, mouth.y);
            var n = Mathf.Max(1, config.acidGlobs);
            for (var i = 0; i < n; i++)
            {
                var offset = n == 1 ? 0f : Mathf.Lerp(-config.acidSpread, config.acidSpread, i / (float)(n - 1));
                var tx = Mathf.Clamp(_target.transform.position.x + offset, arenaMinX - 2f, arenaMaxX + 2f);
                var go = new GameObject("Acido_Escupitajo");
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = acidSprite;
                sr.sortingLayerName = "Effects";
                go.AddComponent<BossAcidGlob>().Launch(from, new Vector2(tx, groundY), config.acidFlightTime * (0.85f + 0.15f * i),
                    config.acidGravity, config.acidDamage);
            }
        }

        void HitBox(Vector2 centre, Vector2 size, float damage, bool oncePerAttack = false)
        {
            foreach (var p in PlayerMotor.Active)
            {
                var h = p.GetComponent<Health>();
                if (h == null || h.IsDead) continue;
                var c = (Vector2)p.transform.position + Vector2.up * 0.85f;
                if (Mathf.Abs(c.x - centre.x) > size.x * 0.5f + 0.35f || Mathf.Abs(c.y - centre.y) > size.y * 0.5f + 0.85f) continue;
                if (oncePerAttack && !_struck.Add(h)) continue;
                h.TakeDamage(new DamageInfo(damage, Team.Enemies, transform.position));
            }
        }

        void ContactDamage()
        {
            if (body == null || !body.enabled || config.contactDamage <= 0f) return;
            var centre = BodyWorld();
            foreach (var p in PlayerMotor.Active)
            {
                var h = p.GetComponent<Health>();
                if (h == null || h.IsDead) continue;
                if (_contactReady.TryGetValue(h, out var ready) && Time.time < ready) continue;
                var c = (Vector2)p.transform.position + Vector2.up * 0.85f;
                if (Mathf.Abs(c.x - centre.x) > body.size.x * 0.5f + 0.2f || Mathf.Abs(c.y - centre.y) > body.size.y * 0.5f + 0.7f) continue;
                _contactReady[h] = Time.time + config.contactInterval;
                h.TakeDamage(new DamageInfo(config.contactDamage, Team.Enemies, transform.position));
            }
        }

        // ------------------------------------------------------------------ daño recibido

        /// <summary>Golpe de un jugador sobre el cuerpo o el punto débil.</summary>
        public bool ReceiveHit(in DamageInfo info, bool weak)
        {
            if (config == null || Defeated || State == WormFatherState.Hidden || State == WormFatherState.Emerging) return false;
            if (info.SourceTeam == Team.Enemies) return false;
            var vulnerable = IsVulnerable;
            var mult = weak ? (vulnerable ? config.vulnerableWeakPointMultiplier : config.weakPointMultiplier)
                : (vulnerable ? config.vulnerableBodyMultiplier : 1f);
            if (Time.frameCount == _hitFrame && (info.SourcePosition - _hitSource).sqrMagnitude < 0.01f)
            {
                if (mult <= _hitApplied) return true;
                var extra = mult - _hitApplied;
                _hitApplied = mult;
                return Apply(info, extra);
            }
            _hitFrame = Time.frameCount;
            _hitSource = info.SourcePosition;
            _hitApplied = mult;
            return Apply(info, mult);
        }

        bool Apply(in DamageInfo info, float mult)
        {
            var amount = info.Amount * mult;
            if (!Health.TakeDamage(new DamageInfo(amount, info.SourceTeam, info.SourcePosition, info.IsLethal))) return false;
            _flashUntil = Time.time + 0.08f;
            if (Health.IsDead) return true;
            LastDawn.Audio.AudioManager.Play("enemy_hurt", transform.position, 0.8f);
            _damageSinceStagger += amount;
            var busy = State == WormFatherState.Hurt || State == WormFatherState.Vulnerable || State == WormFatherState.Recovering ||
                       State == WormFatherState.Charge;
            if (!busy && Time.time >= _nextStagger && _damageSinceStagger >= config.staggerDamage)
            {
                _damageSinceStagger = 0f;
                _nextStagger = Time.time + config.staggerCooldown;
                _comboLeft = 0;
                LastDawn.Audio.AudioManager.Play("alpha_roar", transform.position, 0.7f);
                SetState(WormFatherState.Hurt);
            }
            return true;
        }

        void OnDied(Health _)
        {
            // Derrota: sin IA ni golpes; RETREAT y se va.
            SetHitboxes(false);
            if (weakPointMarker != null) weakPointMarker.enabled = false;
            _comboLeft = 0;
            Facing = 1;
            LastDawn.Audio.AudioManager.Play("alpha_roar", transform.position);
            SetState(WormFatherState.Retreating);
            DefeatStarted?.Invoke();
        }

        // ------------------------------------------------------------------ utilidades

        void SetHitboxes(bool on)
        {
            if (body != null) body.enabled = on;
            if (weakPoint != null) weakPoint.enabled = on;
        }

        void PlaceHitboxes()
        {
            var lying = State == WormFatherState.Hurt || State == WormFatherState.Vulnerable || State == WormFatherState.Recovering;
            var head = lying ? lyingHeadCenter : headCenter;
            if (body != null) body.transform.localPosition = new Vector3(bodyCenter.x * Facing, bodyCenter.y);
            if (weakPoint != null) weakPoint.transform.localPosition = new Vector3(head.x * Facing, head.y);
        }

        Vector2 BodyWorld() => (Vector2)transform.position + new Vector2(bodyCenter.x * Facing, bodyCenter.y);
        Vector2 HeadWorld() => (Vector2)transform.position + new Vector2(headCenter.x * Facing, headCenter.y);

        bool AtWall(float vx)
        {
            // El cuerpo entero dentro de la arena: el borde que avanza es la cabeza.
            var front = transform.position.x + headCenter.x * Facing;
            return (vx < 0f && front <= arenaMinX) || (vx > 0f && front >= arenaMaxX);
        }

        void FaceTarget()
        {
            if (_target == null) return;
            var dx = _target.transform.position.x - BodyWorld().x;
            if (Mathf.Abs(dx) > 0.6f) Facing = dx > 0f ? 1 : -1;
        }

        PlayerMotor Nearest()
        {
            PlayerMotor best = null;
            var bestDist = float.PositiveInfinity;
            foreach (var p in PlayerMotor.Active)
            {
                var h = p.GetComponent<Health>();
                if (h != null && h.IsDead) continue;
                var d = Mathf.Abs(p.transform.position.x - BodyWorld().x);
                if (d < bestDist) { best = p; bestDist = d; }
            }
            return best;
        }
    }
}
