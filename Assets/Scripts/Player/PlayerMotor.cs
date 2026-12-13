using System.Collections.Generic;
using LastDawn.Config;
using LastDawn.Input;
using UnityEngine;

namespace LastDawn.Player
{
    /// <summary>Movimiento lateral, salto y gravedad de un protagonista sobre Rigidbody2D.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] PlayerMovementConfig config;

        Rigidbody2D _body;
        CapsuleCollider2D _capsule;
        readonly ContactPoint2D[] _groundContacts = new ContactPoint2D[8];
        readonly RaycastHit2D[] _headClearanceHits = new RaycastHit2D[8];
        IPlayerInputSource _input;
        float _holdTime;
        float _minX = float.NegativeInfinity, _maxX = float.PositiveInfinity;
        int _lockCount;
        int _controlLocks;
        Rigidbody2D _rideSupport;
        float _jumpRequestedAt = float.NegativeInfinity;
        float? _cinematicMove;

        public PlayerMovementConfig Config => config;
        public bool IsGrounded { get; private set; }
        /// <summary>Agachado: en el suelo manteniendo «agacharse». Camina despacio (crouchWalkSpeed), no salta y su cuerpo es más bajo.</summary>
        public bool IsCrouching { get; private set; }
        /// <summary>1 = derecha, -1 = izquierda.</summary>
        public int Facing { get; private set; } = 1;
        public float HorizontalSpeed => _body != null ? Mathf.Abs(_body.linearVelocity.x) : 0f;
        public Vector2 Velocity => _body != null ? _body.linearVelocity : Vector2.zero;
        public float AnimationVerticalSpeed => _rideSupport != null ? 0f : Velocity.y;
        public bool IsRunning => IsGrounded && config != null && HorizontalSpeed >= config.runSpeed * 0.95f;
        public bool MovementLocked => _lockCount > 0 || _controlLocks > 0;
        /// <summary>False durante cinemáticas, muerte o reacción al daño: sin mover ni atacar.</summary>
        public bool ControlEnabled => _controlLocks == 0;
        public Rigidbody2D Body => _body;

        /// <summary>Protagonistas activos en escena (para la IA de los enemigos).</summary>
        public static readonly List<PlayerMotor> Active = new List<PlayerMotor>();

        /// <summary>Se lanza al iniciar un salto.</summary>
        public event System.Action Jumped;

        public void Configure(PlayerMovementConfig movementConfig) => config = movementConfig;

        void OnEnable() { if (!Active.Contains(this)) Active.Add(this); }
        void OnDisable() => Active.Remove(this);

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.freezeRotation = true;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _input = GetComponent<IPlayerInputSource>();
            _capsule = GetComponent<CapsuleCollider2D>();
        }

        void Start()
        {
            if (_input == null) _input = GetComponent<IPlayerInputSource>();
        }

        /// <summary>Sustituye la fuente de entrada (tests, cinemáticas).</summary>
        public void SetInputSource(IPlayerInputSource source) => _input = source;

        /// <summary>Límites horizontales impuestos por la cámara cooperativa.</summary>
        public void SetHorizontalLimits(float minX, float maxX)
        {
            _minX = minX;
            _maxX = maxX;
        }

        public void SetHorizontalLimits((float min, float max) limits) => SetHorizontalLimits(limits.min, limits.max);

        /// <summary>Bloquea o libera el control. Admite bloqueos anidados (ataque, cinemática, muerte).</summary>
        public void SetMovementLocked(bool value) => _lockCount = Mathf.Max(0, _lockCount + (value ? 1 : -1));

        /// <summary>Bloquea o libera todo el control (movimiento y acciones). Admite bloqueos anidados.</summary>
        public void SetControlLocked(bool value) => _controlLocks = Mathf.Max(0, _controlLocks + (value ? 1 : -1));

        /// <summary>Scripted walking while player input is locked, used by short entrance scenes.</summary>
        public void SetCinematicMove(float? direction) => _cinematicMove = direction;

        /// <summary>La cabina transporta al jugador; su subida no cuenta como salto.</summary>
        public void SetRideSupport(Rigidbody2D support) => _rideSupport = support;

        /// <summary>Libera todos los bloqueos.</summary>
        public void ClearLocks() { _lockCount = 0; _controlLocks = 0; }

        /// <summary>Aplica una velocidad externa, por ejemplo el retroceso al recibir daño.</summary>
        public void ApplyKnockback(Vector2 velocity) => _body.linearVelocity = velocity;

        void FixedUpdate()
        {
            if (config == null) return;
            _body.gravityScale = config.gravityScale;
            IsGrounded = _rideSupport != null || CheckGround();

            UpdateCrouch();
            var move = _cinematicMove ?? (MovementLocked || _input == null ? 0f : _input.Move);
            // La pulsación se conserva un instante (jumpBuffer): si el contacto con el suelo aún se está asentando, no se pierde.
            if (_input != null && _input.ConsumeJump()) _jumpRequestedAt = Time.time;
            var jump = Time.time - _jumpRequestedAt <= config.jumpBuffer && !MovementLocked && !IsCrouching;
            // Agachado se puede girar para apuntar hacia el otro lado aunque su velocidad sea 0.
            if (IsCrouching && !MovementLocked && Mathf.Abs(move) > 0.01f) Facing = move > 0f ? 1 : -1;

            var v = _body.linearVelocity;
            v.x = ComputeHorizontal(v.x, move, Time.fixedDeltaTime);

            if (jump && IsGrounded)
            {
                _jumpRequestedAt = float.NegativeInfinity;
                v.y = config.JumpVelocity(Mathf.Abs(Physics2D.gravity.y));
                IsGrounded = false;
                Jumped?.Invoke();
            }
            v.y = Mathf.Max(v.y, -config.maxFallSpeed);

            // Límite de separación cooperativa: no avanzar más allá del borde permitido.
            var x = _body.position.x;
            var dt = Time.fixedDeltaTime;
            if (x < _minX || x > _maxX)
            {
                x = Mathf.Clamp(x, _minX, _maxX);
                _body.position = new Vector2(x, _body.position.y);
            }
            // Ajusta la velocidad para que el siguiente paso no cruce el límite.
            if (v.x > 0f && x + v.x * dt > _maxX) v.x = Mathf.Max(0f, (_maxX - x) / dt);
            if (v.x < 0f && x + v.x * dt < _minX) v.x = Mathf.Min(0f, (_minX - x) / dt);

            _body.linearVelocity = v;
        }

        void UpdateCrouch()
        {
            var wants = IsGrounded && _input != null && _input.CrouchHeld && ControlEnabled;
            if (IsCrouching && !wants && !CanStand()) wants = true;
            if (wants == IsCrouching) return;
            IsCrouching = wants;
            if (_capsule == null) return;
            var h = IsCrouching ? config.crouchHeight : config.standingHeight;
            _capsule.size = new Vector2(_capsule.size.x, h);
            _capsule.offset = new Vector2(_capsule.offset.x, h * 0.5f);
        }

        bool CanStand()
        {
            if (_capsule == null) return true;
            var rise = config.standingHeight - _capsule.size.y;
            if (rise <= 0f) return true;
            var filter = new ContactFilter2D();
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
            filter.useTriggers = false;
            var count = _capsule.Cast(Vector2.up, filter, _headClearanceHits, rise);
            for (var i = 0; i < count; i++)
            {
                var hit = _headClearanceHits[i];
                if (hit.collider != null && hit.collider.bounds.max.y > _capsule.bounds.min.y + Physics2D.defaultContactOffset)
                    return false;
            }
            return true;
        }

        float ComputeHorizontal(float current, float move, float dt)
        {
            if (Mathf.Abs(move) > 0.01f)
            {
                var dir = move > 0f ? 1 : -1;
                if (dir != Facing) _holdTime = 0f;
                Facing = dir;
                _holdTime += dt;
                // Agachado no corre: camina despacio.
                var top = IsCrouching ? config.crouchWalkSpeed : _holdTime >= config.timeToRun ? config.runSpeed : config.walkSpeed;
                var target = top * dir * Mathf.Abs(move);
                var accel = config.acceleration * (IsGrounded ? 1f : config.airControl);
                return Mathf.MoveTowards(current, target, accel * dt);
            }

            _holdTime = 0f;
            var decel = config.deceleration * (IsGrounded ? 1f : config.airControl);
            return Mathf.MoveTowards(current, 0f, decel * dt);
        }

        bool CheckGround()
        {
            if (_capsule == null) return false;
            var filter = new ContactFilter2D();
            filter.SetLayerMask(config.groundMask);
            filter.useTriggers = false;
            var count = _capsule.GetContacts(filter, _groundContacts);
            var v = _body.linearVelocity;
            // Suelo = contacto por debajo sin separarse de él: al subir una rampa la velocidad es tangente a la
            // superficie (sigue en el suelo); al saltar se aleja de ella (ya no).
            for (var i = 0; i < count; i++)
            {
                var n = _groundContacts[i].normal;
                if (n.y > 0.5f && Vector2.Dot(v, n) <= 0.05f) return true;
            }
            return false;
        }

        void OnDrawGizmosSelected()
        {
            if (config == null) return;
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            var origin = transform.position + Vector3.down * (config.groundCheckSize.y * 0.5f);
            Gizmos.DrawWireCube(origin, config.groundCheckSize);
        }
    }
}
