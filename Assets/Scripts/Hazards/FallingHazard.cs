using System.Collections;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.Hazards
{
    public enum FallingHazardState
    {
        Idle,
        Warning,
        Falling,
        Landed
    }

    /// <summary>
    /// Fragmento del techo o tubería que se desprende: cuando un protagonista cruza su disparador, avisa
    /// (marca en el suelo parpadeante), cae, daña a quien esté debajo y queda como obstáculo en el suelo.
    /// </summary>
    public class FallingHazard : MonoBehaviour
    {
        [SerializeField] CollapseConfig config;
        [SerializeField] bool isPipe;
        [SerializeField] float triggerX;
        [SerializeField] float floorY;
        [SerializeField] Vector2 size = new Vector2(1f, 0.75f);
        [SerializeField] SpriteRenderer warningMarker;
        [SerializeField] BoxCollider2D solid;
        [SerializeField] CinemachineImpulseSource impulse;

        readonly Collider2D[] _hits = new Collider2D[4];
        float _hitAt = float.NegativeInfinity;

        public FallingHazardState State { get; private set; } = FallingHazardState.Idle;
        public event System.Action<FallingHazard> Landed;
        public event System.Action<FallingHazard> WarningStarted;
        public float Damage => config == null ? 0f : isPipe ? config.pipeDamage : config.debrisDamage;

        public void Configure(CollapseConfig collapseConfig, bool pipe, float activationX, float groundY, Vector2 hazardSize,
            SpriteRenderer marker, BoxCollider2D solidCollider, CinemachineImpulseSource impulseSource)
        {
            config = collapseConfig;
            isPipe = pipe;
            triggerX = activationX;
            floorY = groundY;
            size = hazardSize;
            warningMarker = marker;
            solid = solidCollider;
            impulse = impulseSource;
        }

        void Awake()
        {
            if (solid != null) solid.enabled = false;
            if (warningMarker != null) warningMarker.enabled = false;
        }

        void Update()
        {
            if (State != FallingHazardState.Idle || config == null) return;
            foreach (var p in PlayerMotor.Active)
                if (p.transform.position.x >= triggerX) { Trigger(); break; }
        }

        public void Trigger()
        {
            if (State == FallingHazardState.Idle) StartCoroutine(Sequence());
        }

        IEnumerator Sequence()
        {
            State = FallingHazardState.Warning;
            WarningStarted?.Invoke(this);
            for (var t = 0f; t < config.fallWarningTime; t += Time.deltaTime)
            {
                if (warningMarker != null) warningMarker.enabled = Mathf.Repeat(t * 8f, 1f) < 0.6f;
                yield return null;
            }
            if (warningMarker != null) warningMarker.enabled = false;

            State = FallingHazardState.Falling;
            while (transform.position.y > floorY)
            {
                var y = Mathf.Max(floorY, transform.position.y - config.fallSpeed * Time.deltaTime);
                transform.position = new Vector3(transform.position.x, y, transform.position.z);
                HitPlayersBelow();
                yield return null;
            }
            HitPlayersBelow();
            State = FallingHazardState.Landed;
            if (solid != null) solid.enabled = true;
            if (impulse != null && config.impactShake > 0f) impulse.GenerateImpulse(config.impactShake);
            Landed?.Invoke(this);
        }

        void HitPlayersBelow()
        {
            if (Time.time - _hitAt < 0.05f) return;
            var center = (Vector2)transform.position + new Vector2(0f, size.y * 0.5f);
            var count = Physics2D.OverlapBox(center, size, 0f,
                new ContactFilter2D { useLayerMask = true, layerMask = Layer.Mask(Layer.Player), useTriggers = true }, _hits);
            for (var i = 0; i < count; i++)
            {
                var h = _hits[i].GetComponentInParent<Health>();
                if (h != null && h.TakeDamage(new DamageInfo(Damage, Team.Environment, (Vector2)transform.position + Vector2.up)))
                    _hitAt = Time.time;
            }
        }
    }
}
