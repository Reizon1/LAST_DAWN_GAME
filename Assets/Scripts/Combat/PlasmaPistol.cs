using LastDawn.Config;
using LastDawn.Input;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Combat
{
    /// <summary>
    /// Pistola de plasma de Alex: munición infinita, sin recarga, solo en horizontal hacia donde mira.
    /// Al pulsar, Alex levanta el arma (raiseTime) y el disparo sale cuando está arriba. Mientras siga disparando
    /// (pulsaciones seguidas o tecla mantenida) el arma se queda en alto; al dejar de disparar, tras aimHoldTime,
    /// vuelve a su postura normal. <see cref="IsAiming"/> alimenta el Animator.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor))]
    public class PlasmaPistol : MonoBehaviour, IInputSourceUser
    {
        [SerializeField] PlasmaPistolConfig config;
        [SerializeField] PlasmaProjectile projectilePrefab;

        PlayerMotor _motor;
        IPlayerInputSource _input;
        float _nextShot;
        float _raisedAt;
        float _lastShot = float.NegativeInfinity;
        bool _pending;

        public System.Action Fired;
        public Vector3 LastMuzzlePosition { get; private set; }
        /// <summary>Arma en alto (levantándose, disparando o justo después de disparar).</summary>
        public bool IsAiming { get; private set; }
        /// <summary>El arma ya está arriba: el siguiente disparo sale al instante.</summary>
        public bool IsRaised => IsAiming && Time.time >= _raisedAt;
        /// <summary>Hay un disparo esperando a que el arma termine de subir.</summary>
        public bool ShotPending => _pending;

        public void Configure(PlasmaPistolConfig pistolConfig, PlasmaProjectile prefab)
        {
            config = pistolConfig;
            projectilePrefab = prefab;
        }

        public void SetInputSource(IPlayerInputSource source) => _input = source;

        void Awake()
        {
            _motor = GetComponent<PlayerMotor>();
            _input ??= GetComponent<IPlayerInputSource>();
        }

        void OnDisable() => LowerWeapon();

        void Update()
        {
            if (_input == null || config == null) return;
            var pressed = _input.ConsumeAttack();
            var held = _input.AttackHeld;
            if (!_motor.ControlEnabled)
            {
                LowerWeapon();
                return;
            }
            var now = Time.time;
            var wasAiming = IsAiming;
            var wants = pressed || (config.autoFireWhileHeld && held);
            if (wants && !_pending && now >= _nextShot) _pending = true;
            IsAiming = _pending || held || now < _lastShot + config.aimHoldTime;
            // Al empezar a apuntar se levanta el arma; el disparo pendiente sale cuando está arriba.
            if (IsAiming && !wasAiming)
                _raisedAt = now + (_motor.IsCrouching || !_motor.IsGrounded ? 0f : config.raiseTime);
            if (_pending && now >= _raisedAt)
            {
                _pending = false;
                Fire();
            }
        }

        void LowerWeapon()
        {
            _pending = false;
            IsAiming = false;
        }

        /// <summary>Dispara un proyectil horizontal. Devuelve null si falta configuración.</summary>
        public PlasmaProjectile Fire()
        {
            if (config == null || projectilePrefab == null) return null;
            _nextShot = Time.time + 1f / config.shotsPerSecond;
            _lastShot = Time.time;
            var dir = _motor.Facing;
            var offset = _motor.IsCrouching ? config.crouchMuzzleOffset : config.muzzleOffset;
            var origin = (Vector2)transform.position + new Vector2(offset.x * dir, offset.y);
            LastMuzzlePosition = origin;
            var p = Instantiate(projectilePrefab, origin, Quaternion.identity);
            p.Launch(dir, config.projectileSpeed, config.damage, config.maxLifetime, Team.Players);
            Fired?.Invoke();
            return p;
        }
    }
}
