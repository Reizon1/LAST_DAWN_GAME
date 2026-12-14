using LastDawn.Config;
using LastDawn.VFX;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>
    /// Avisos de una estructura a punto de ceder (Nivel 2, §13.4): grietas que aparecen, piedrecitas que se desprenden,
    /// temblor y crujidos. Reutilizable por todos los derrumbes y por la viga.
    /// </summary>
    public class StructureWarning : MonoBehaviour
    {
        [SerializeField] CityHazardConfig config;
        [Tooltip("Lo que tiembla (el visual de la estructura).")]
        [SerializeField] Transform shakeTarget;
        [Tooltip("Grietas superpuestas (aparecen poco a poco).")]
        [SerializeField] SpriteRenderer cracks;
        [Tooltip("Zona de la que caen las piedrecitas (ancho en u, desde el centro de la estructura).")]
        [SerializeField] float pebbleWidth = 2f;
        [SerializeField] float pebbleHeight = 1f;
        [SerializeField] string creakCue = "creak";
        [SerializeField, Range(0f, 0.5f)] float idleCrackAlpha;

        Vector3 _origin;
        float _activeTime;
        float _nextPebble;
        float _nextCreak;

        public bool Active { get; private set; }

        public void Configure(CityHazardConfig hazardConfig, Transform target, SpriteRenderer crackOverlay, float width, float height)
        {
            config = hazardConfig;
            shakeTarget = target;
            cracks = crackOverlay;
            pebbleWidth = width;
            pebbleHeight = height;
        }

        public void SetIdleCrackAlpha(float alpha)
        {
            idleCrackAlpha = Mathf.Clamp(alpha, 0f, 0.5f);
            if (cracks != null && !Active)
                cracks.color = new Color(1f, 1f, 1f, idleCrackAlpha);
        }

        void Awake()
        {
            if (shakeTarget != null) _origin = shakeTarget.localPosition;
            if (cracks != null) cracks.color = new Color(1f, 1f, 1f, idleCrackAlpha);
        }

        public void SetActive(bool on)
        {
            if (Active == on) return;
            Active = on;
            _activeTime = 0f;
            _nextCreak = 0f;
            if (!on && shakeTarget != null) shakeTarget.localPosition = _origin;
            if (!on && cracks != null) cracks.color = new Color(1f, 1f, 1f, idleCrackAlpha);
        }

        /// <summary>Deja las grietas visibles aunque se apague el aviso (la estructura ya está dañada).</summary>
        public void KeepCracks(bool keep)
        {
            if (cracks != null) cracks.color = new Color(1f, 1f, 1f, keep ? 1f : idleCrackAlpha);
        }

        void Update()
        {
            if (!Active) return;
            _activeTime += Time.deltaTime;
            if (cracks != null) cracks.color = new Color(1f, 1f, 1f, Mathf.Lerp(idleCrackAlpha, 1f, Mathf.Clamp01(_activeTime / 0.5f)));
            if (shakeTarget != null && config != null)
            {
                var a = config.shakeAmplitude * Mathf.Clamp01(0.4f + _activeTime);
                var off = new Vector3(Random.Range(-a, a), Random.Range(-a, a) * 0.5f, 0f);
                off.x = Mathf.Round(off.x * 32f) / 32f;
                off.y = Mathf.Round(off.y * 32f) / 32f;
                shakeTarget.localPosition = _origin + off;
            }
            if (config != null && config.pebblesPerSecond > 0f && Time.time >= _nextPebble)
            {
                _nextPebble = Time.time + 1f / config.pebblesPerSecond;
                var p = transform.position + new Vector3(Random.Range(-pebbleWidth, pebbleWidth) * 0.5f, pebbleHeight, 0f);
                VfxSpawner.Play(VfxKind.Debris, p);
            }
            if (Time.time >= _nextCreak)
            {
                _nextCreak = Time.time + 0.7f;
                LastDawn.Audio.AudioManager.Play(creakCue, transform.position, 0.9f);
            }
        }
    }
}
