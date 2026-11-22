using System.Collections;
using System.Collections.Generic;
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

        readonly RaycastHit2D[] _fallHits = new RaycastHit2D[8];
        readonly HashSet<Health> _damagedPlayers = new HashSet<Health>();
        Rigidbody2D _body;
        float _scheduledFallAt;
        float _scheduledLandingAt;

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
            _body = GetComponent<Rigidbody2D>();
            if (_body == null) _body = gameObject.AddComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.useFullKinematicContacts = true;
            _body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _body.freezeRotation = true;
            _body.gravityScale = 0f;
        }

        void Update()
        {
            if (State != FallingHazardState.Idle || config == null) return;
            foreach (var p in PlayerMotor.Active)
                if (p.transform.position.x >= triggerX && p.transform.position.x <= transform.position.x + config.fallActivationRange)
                { Trigger(); break; }
        }

        public void Trigger()
        {
            if (State == FallingHazardState.Idle) StartCoroutine(Sequence());
        }

        IEnumerator Sequence()
        {
            State = FallingHazardState.Warning;
            _scheduledFallAt = Time.time + config.fallWarningTime + Random.Range(0f, config.fallWarningJitter);
            // Reserve the whole fall, not only its start. A block triggered while another is
            // already falling must wait until that block has landed before its own drop.
            var latestLanding = Time.time;
            foreach (var other in FindObjectsByType<FallingHazard>(FindObjectsSortMode.None))
                if (other != this && other.config == config && other.State != FallingHazardState.Idle)
                    latestLanding = Mathf.Max(latestLanding, other._scheduledLandingAt);
            if (latestLanding > Time.time)
                _scheduledFallAt = Mathf.Max(_scheduledFallAt,
                    latestLanding + Random.Range(config.fallMinSpacing, Mathf.Max(config.fallMinSpacing, config.fallMaxSpacing)));
            _scheduledLandingAt = _scheduledFallAt + Mathf.Max(0f, transform.position.y - floorY) / Mathf.Max(0.1f, config.fallSpeed);
            WarningStarted?.Invoke(this);
            while (Time.time < _scheduledFallAt)
            {
                if (warningMarker != null) warningMarker.enabled = Mathf.Repeat(Time.time * 8f, 1f) < 0.6f;
                yield return null;
            }
            if (warningMarker != null) warningMarker.enabled = false;

            State = FallingHazardState.Falling;
            if (solid != null) solid.enabled = true;
            var fixedStep = new WaitForFixedUpdate();
            while (_body.position.y > floorY)
            {
                var step = Mathf.Min(_body.position.y - floorY, config.fallSpeed * Time.fixedDeltaTime);
                HitPlayersInPath(step);
                var y = _body.position.y - step;
                _body.MovePosition(new Vector2(_body.position.x, y));
                yield return fixedStep;
                if (y <= floorY) break;
            }
            HitPlayersInPath(0f);
            PushOutEmbeddedPlayers();
            State = FallingHazardState.Landed;
            if (impulse != null && config.impactShake > 0f) impulse.GenerateImpulse(config.impactShake);
            Landed?.Invoke(this);
        }

        void HitPlayersInPath(float distance)
        {
            if (solid == null) return;
            var filter = new ContactFilter2D();
            filter.SetLayerMask(Layer.Mask(Layer.Player));
            filter.useTriggers = false;
            var count = solid.Cast(Vector2.down, filter, _fallHits, distance + Physics2D.defaultContactOffset);
            for (var i = 0; i < count; i++)
                DamagePlayer(_fallHits[i].collider);
        }

        void OnCollisionEnter2D(Collision2D collision) => DamagePlayer(collision.collider);
        void OnCollisionStay2D(Collision2D collision) => DamagePlayer(collision.collider);

        void DamagePlayer(Collider2D hit)
        {
            if (State != FallingHazardState.Falling || hit == null) return;
            var health = hit.GetComponentInParent<Health>();
            if (health != null && !_damagedPlayers.Contains(health) &&
                health.TakeDamage(new DamageInfo(Damage, Team.Environment, (Vector2)transform.position + Vector2.up)))
                _damagedPlayers.Add(health);
        }

        void PushOutEmbeddedPlayers()
        {
            if (solid == null) return;
            var bounds = solid.bounds;
            foreach (var player in PlayerMotor.Active)
            {
                var playerCollider = player.GetComponent<Collider2D>();
                if (playerCollider == null || !bounds.Intersects(playerCollider.bounds)) continue;
                DamagePlayer(playerCollider);
                var margin = playerCollider.bounds.extents.x + Physics2D.defaultContactOffset;
                var left = bounds.min.x - margin;
                var right = bounds.max.x + margin;
                var x = player.Body.position.x < bounds.center.x ? left : right;
                player.Body.position = new Vector2(x, player.Body.position.y);
            }
        }
    }
}
