using System.Collections;
using System.Collections.Generic;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>
    /// Plataforma debilitada (Nivel 2, sectores 3 y 5): si un protagonista permanece encima, aparecen grietas, tiembla,
    /// cruje y cede. Sus restos caen y hacen daño a quien esté debajo. Al cabo de un tiempo vuelve a estar en su sitio
    /// para que nunca quede el camino cortado (el compañero también tiene que poder pasar).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class WeightCollapsePlatform : MonoBehaviour
    {
        [SerializeField] CityHazardConfig config;
        [SerializeField] Transform visual;
        [SerializeField] StructureWarning warning;

        BoxCollider2D _collider;
        Vector3 _visualOrigin;
        float _standTime;
        float _floorY;
        readonly Collider2D[] _hits = new Collider2D[4];
        readonly HashSet<Health> _hit = new HashSet<Health>();

        public bool IsBroken { get; private set; }
        public bool IsWarning { get; private set; }
        public int TimesBroken { get; private set; }
        public event System.Action<WeightCollapsePlatform> Broke;

        public void Configure(CityHazardConfig hazardConfig, Transform visualRoot, StructureWarning structureWarning)
        {
            config = hazardConfig;
            visual = visualRoot;
            warning = structureWarning;
        }

        void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            if (visual != null) _visualOrigin = visual.localPosition;
            var b = _collider.bounds;
            var hit = Physics2D.Raycast(new Vector2(b.center.x, b.min.y - 0.05f), Vector2.down, 40f, Layer.Mask(Layer.Ground));
            _floorY = hit.collider != null ? hit.point.y : b.min.y - 20f;
        }

        bool PlayerOnTop()
        {
            var b = _collider.bounds;
            var center = new Vector2(b.center.x, b.max.y + 0.1f);
            var size = new Vector2(b.size.x - 0.05f, 0.2f);
            return Physics2D.OverlapBox(center, size, 0f,
                new ContactFilter2D { useLayerMask = true, layerMask = Layer.Mask(Layer.Player), useTriggers = false }, _hits) > 0;
        }

        void FixedUpdate()
        {
            if (IsBroken || IsWarning || config == null) return;
            if (PlayerOnTop()) _standTime += Time.fixedDeltaTime;
            else _standTime = Mathf.Max(0f, _standTime - Time.fixedDeltaTime);
            if (_standTime >= config.weightDelay) StartCoroutine(Collapse());
        }

        IEnumerator Collapse()
        {
            IsWarning = true;
            warning?.SetActive(true);
            yield return new WaitForSeconds(config.weightWarning);
            warning?.SetActive(false);
            IsWarning = false;
            IsBroken = true;
            TimesBroken++;
            _standTime = 0f;
            _collider.enabled = false;
            Broke?.Invoke(this);
            LastDawn.Audio.AudioManager.Play("platform_crack", transform.position);

            // Los restos caen hasta el suelo y golpean a quien esté debajo.
            _hit.Clear();
            var b = _collider.bounds;
            if (visual != null)
            {
                var start = visual.position;
                var drop = Mathf.Max(0.5f, start.y - _floorY);
                for (var t = 0f; ; t += Time.deltaTime)
                {
                    var fall = Mathf.Min(drop, 0.5f * 30f * t * t);
                    visual.position = new Vector3(start.x, start.y - fall, start.z);
                    HitBelow(new Rect(b.min.x, visual.position.y - b.size.y - 0.2f, b.size.x, b.size.y + 0.4f));
                    if (fall >= drop) break;
                    yield return null;
                }
                LastDawn.Audio.AudioManager.Play("debris_crash", visual.position);
                LastDawn.VFX.VfxSpawner.Play(LastDawn.VFX.VfxKind.Dust, visual.position);
                visual.gameObject.SetActive(false);
            }
            yield return new WaitForSeconds(config.weightRespawnTime);
            if (visual != null)
            {
                visual.localPosition = _visualOrigin;
                visual.gameObject.SetActive(true);
            }
            warning?.KeepCracks(false);
            _collider.enabled = true;
            IsBroken = false;
        }

        void HitBelow(Rect area)
        {
            foreach (var p in PlayerMotor.Active)
            {
                var pos = (Vector2)p.transform.position + Vector2.up * 0.8f;
                if (!area.Contains(pos)) continue;
                var h = p.GetComponent<Health>();
                if (h == null || _hit.Contains(h)) continue;
                _hit.Add(h);
                h.TakeDamage(new DamageInfo(config.weightDebrisDamage, Team.Environment, new Vector2(area.center.x, area.yMax)));
            }
        }
    }
}
