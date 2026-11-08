using LastDawn.Combat;
using LastDawn.Config;
using UnityEngine;

namespace LastDawn.Hazards
{
    public enum SteamState
    {
        Off,
        Warning,
        On
    }

    /// <summary>
    /// Vapor intermitente de una tubería averiada. En la sección 5 hace daño mientras está activo;
    /// en la sección 2 es solo ambiental (dealsDamage = false).
    /// </summary>
    public class SteamVent : MonoBehaviour
    {
        [SerializeField] CollapseConfig config;
        [SerializeField] bool dealsDamage = true;
        [SerializeField] Vector2 area = new Vector2(1f, 3f);
        [SerializeField] SpriteRenderer steam;
        [SerializeField] float phaseOffset;

        readonly Collider2D[] _hits = new Collider2D[4];
        float _clock;

        public SteamState State { get; private set; }
        public event System.Action<SteamVent> Burst;
        public bool DealsDamage => dealsDamage;

        public void Configure(CollapseConfig collapseConfig, bool damaging, Vector2 steamArea, SpriteRenderer steamVisual, float offset)
        {
            config = collapseConfig;
            dealsDamage = damaging;
            area = steamArea;
            steam = steamVisual;
            phaseOffset = offset;
        }

        void Start() => _clock = phaseOffset;

        void Update()
        {
            if (config == null) return;
            var cycle = config.steamOffTime + config.steamOnTime;
            _clock = Mathf.Repeat(_clock + Time.deltaTime, cycle);
            var previous = State;
            State = _clock < config.steamOffTime - config.steamWarningTime ? SteamState.Off
                : _clock < config.steamOffTime ? SteamState.Warning
                : SteamState.On;
            if (State == SteamState.On && previous != SteamState.On) Burst?.Invoke(this);

            if (steam != null)
            {
                steam.enabled = State != SteamState.Off;
                var c = steam.color;
                c.a = State == SteamState.On ? 0.75f : 0.25f;
                steam.color = c;
            }
            if (State == SteamState.On && dealsDamage) Hurt();
        }

        void Hurt()
        {
            var center = (Vector2)transform.position + new Vector2(0f, area.y * 0.5f);
            var count = Physics2D.OverlapBox(center, area, 0f,
                new ContactFilter2D { useLayerMask = true, layerMask = Layer.Mask(Layer.Player), useTriggers = false }, _hits);
            for (var i = 0; i < count; i++)
                _hits[i].GetComponentInParent<Health>()?.TakeDamage(new DamageInfo(config.steamDamage, Team.Environment, transform.position));
        }
    }
}
