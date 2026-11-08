using UnityEngine;

namespace LastDawn.VFX
{
    /// <summary>Cable dañado que suelta chispas cada cierto tiempo, con destello de luz y sonido.</summary>
    public class AmbientSparks : MonoBehaviour
    {
        [SerializeField, Min(0.2f)] float minInterval = 1.5f;
        [SerializeField, Min(0.2f)] float maxInterval = 4f;

        float _next;

        void Start() => _next = Time.time + Random.Range(minInterval, maxInterval);

        void Update()
        {
            if (Time.time < _next) return;
            _next = Time.time + Random.Range(minInterval, maxInterval);
            VfxSpawner.Play(VfxKind.Sparks, transform.position);
            VfxSpawner.Flash(transform.position, new Color(1f, 0.8f, 0.4f), 1.3f, 2.5f, 0.15f);
            LastDawn.Audio.AudioManager.Play("spark", transform.position, 0.5f);
        }
    }
}
