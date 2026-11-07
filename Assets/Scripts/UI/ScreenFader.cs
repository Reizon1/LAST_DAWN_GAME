using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>Fundido a negro de pantalla completa.</summary>
    public class ScreenFader : MonoBehaviour
    {
        [SerializeField] Image overlay;

        Coroutine _fade;

        public float Alpha => overlay != null ? overlay.color.a : 0f;

        public void Configure(Image image) => overlay = image;

        public void Set(float alpha)
        {
            if (_fade != null) StopCoroutine(_fade);
            Apply(alpha);
        }

        public void Fade(float from, float to, float duration)
        {
            if (_fade != null) StopCoroutine(_fade);
            _fade = StartCoroutine(FadeRoutine(from, to, Mathf.Max(0.01f, duration)));
        }

        IEnumerator FadeRoutine(float from, float to, float duration)
        {
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                Apply(Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            Apply(to);
            _fade = null;
        }

        void Apply(float alpha)
        {
            if (overlay == null) return;
            var c = overlay.color;
            c.a = alpha;
            overlay.color = c;
            overlay.raycastTarget = false;
            overlay.enabled = alpha > 0.001f;
        }
    }
}
