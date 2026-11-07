using System;
using System.Collections;
using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>Compuerta que se desliza hacia arriba de forma lenta y mecánica al abrirse.</summary>
    public class SlidingDoor : MonoBehaviour
    {
        [SerializeField] float openHeight = 8f;
        [SerializeField, Min(0.1f)] float openDuration = 3f;

        Vector3 _closed;

        public event Action Opened;
        public event Action OpeningStarted;
        public bool IsOpen { get; private set; }
        public bool IsOpening { get; private set; }

        public void Configure(float height, float duration)
        {
            openHeight = height;
            openDuration = duration;
        }

        void Awake() => _closed = transform.position;

        public void Open()
        {
            if (IsOpen || IsOpening) return;
            StartCoroutine(OpenRoutine());
        }

        IEnumerator OpenRoutine()
        {
            IsOpening = true;
            OpeningStarted?.Invoke();
            for (var t = 0f; t < openDuration; t += Time.deltaTime)
            {
                var k = Mathf.SmoothStep(0f, 1f, t / openDuration);
                var y = Mathf.Round(openHeight * k * 32f) / 32f;
                transform.position = _closed + Vector3.up * y;
                yield return null;
            }
            transform.position = _closed + Vector3.up * openHeight;
            foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
            IsOpening = false;
            IsOpen = true;
            Opened?.Invoke();
        }
    }
}
