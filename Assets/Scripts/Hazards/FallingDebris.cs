using System.Collections;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>
    /// Fragmento de concreto que se desprende de una estructura (Nivel 2, sectores 4 y 5). Cuando un protagonista cruza
    /// su disparador avisa (grietas, piedrecitas, crujidos y una marca en el suelo), cae y:
    /// - peligroso: hace daño a quien esté debajo;
    /// - ambiental: no hace daño y se queda bloqueando el paso (hay que ir por otro lado).
    /// En los dos casos queda en el suelo como obstáculo sólido.
    /// </summary>
    public class FallingDebris : MonoBehaviour
    {
        [SerializeField] CityHazardConfig config;
        [SerializeField] bool dangerous = true;
        [SerializeField] float triggerX;
        [SerializeField] float floorY;
        [SerializeField] Vector2 size = new Vector2(1.5f, 1f);
        [SerializeField] SpriteRenderer groundMarker;
        [SerializeField] Collider2D solid;
        [SerializeField] StructureWarning warning;
        [SerializeField] CinemachineImpulseSource impulse;

        bool _hitDone;
        Color _markerColor;

        public FallingHazardState State { get; private set; } = FallingHazardState.Idle;
        public bool Dangerous => dangerous;
        public event System.Action<FallingDebris> Landed;

        public void Configure(CityHazardConfig hazardConfig, bool isDangerous, float activationX, float groundY, Vector2 debrisSize,
            SpriteRenderer marker, Collider2D solidCollider, StructureWarning structureWarning, CinemachineImpulseSource impulseSource)
        {
            config = hazardConfig;
            dangerous = isDangerous;
            triggerX = activationX;
            floorY = groundY;
            size = debrisSize;
            groundMarker = marker;
            solid = solidCollider;
            warning = structureWarning;
            impulse = impulseSource;
        }

        void Awake()
        {
            if (solid != null) solid.enabled = false;
            if (groundMarker != null)
            {
                _markerColor = dangerous ? new Color(0.95f, 0.29f, 0.20f) : new Color(0.80f, 0.68f, 0.38f);
                groundMarker.color = new Color(_markerColor.r, _markerColor.g, _markerColor.b, dangerous ? 0.65f : 0.45f);
                groundMarker.enabled = true;
            }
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
            warning?.SetActive(true);
            for (var t = 0f; t < config.debrisWarning; t += Time.deltaTime)
            {
                if (groundMarker != null)
                {
                    var bright = Mathf.Repeat(t * 6f, 1f) < 0.6f;
                    groundMarker.color = new Color(_markerColor.r, _markerColor.g, _markerColor.b, bright ? 0.9f : 0.42f);
                }
                yield return null;
            }
            warning?.SetActive(false);
            if (groundMarker != null) groundMarker.color = new Color(_markerColor.r, _markerColor.g, _markerColor.b, 0.9f);

            State = FallingHazardState.Falling;
            while (transform.position.y > floorY)
            {
                var y = Mathf.Max(floorY, transform.position.y - config.debrisFallSpeed * Time.deltaTime);
                transform.position = new Vector3(transform.position.x, y, transform.position.z);
                if (dangerous) HitBelow();
                yield return null;
            }
            if (dangerous) HitBelow();
            State = FallingHazardState.Landed;
            if (groundMarker != null) groundMarker.enabled = false;
            if (solid != null) solid.enabled = true;
            PushOut();
            if (impulse != null) impulse.GenerateImpulse(0.3f);
            LastDawn.Audio.AudioManager.Play("debris_crash", transform.position);
            LastDawn.VFX.VfxSpawner.Play(LastDawn.VFX.VfxKind.Dust, transform.position);
            Landed?.Invoke(this);
        }

        void HitBelow()
        {
            if (_hitDone) return;
            var area = new Rect(transform.position.x - size.x * 0.5f, transform.position.y - 1.6f, size.x, size.y + 1.6f);
            foreach (var p in PlayerMotor.Active)
            {
                var pos = (Vector2)p.transform.position + Vector2.up * 0.5f;
                if (!area.Contains(pos)) continue;
                var h = p.GetComponent<Health>();
                if (h != null && h.TakeDamage(new DamageInfo(config.debrisDamage, Team.Environment, (Vector2)transform.position + Vector2.up)))
                    _hitDone = true;
            }
        }

        /// <summary>Nadie queda atrapado dentro del bloque caído: se le aparta hacia el lado más cercano.</summary>
        void PushOut()
        {
            if (solid == null) return;
            var b = solid.bounds;
            foreach (var p in PlayerMotor.Active)
            {
                var pos = p.transform.position;
                if (pos.x < b.min.x || pos.x > b.max.x || pos.y > b.max.y || pos.y < b.min.y - 0.5f) continue;
                var x = pos.x < b.center.x ? b.min.x - 0.5f : b.max.x + 0.5f;
                p.Body.position = new Vector2(x, p.Body.position.y);
            }
        }
    }
}
