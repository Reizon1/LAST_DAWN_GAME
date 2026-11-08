using LastDawn.Config;
using LastDawn.Input;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Combat
{
    /// <summary>Pistola de plasma de Alex: munición infinita, sin recarga, solo en horizontal hacia donde mira.</summary>
    [RequireComponent(typeof(PlayerMotor))]
    public class PlasmaPistol : MonoBehaviour, IInputSourceUser
    {
        [SerializeField] PlasmaPistolConfig config;
        [SerializeField] PlasmaProjectile projectilePrefab;

        PlayerMotor _motor;
        IPlayerInputSource _input;
        float _nextShot;

        public System.Action Fired;
        public Vector3 LastMuzzlePosition { get; private set; }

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

        void Update()
        {
            if (_input == null || config == null) return;
            var pressed = _input.ConsumeAttack();
            if (!pressed || !_motor.ControlEnabled || Time.time < _nextShot) return;
            Fire();
        }

        /// <summary>Dispara un proyectil horizontal. Devuelve null si falta configuración.</summary>
        public PlasmaProjectile Fire()
        {
            if (config == null || projectilePrefab == null) return null;
            _nextShot = Time.time + 1f / config.shotsPerSecond;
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
