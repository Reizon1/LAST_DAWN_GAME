using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>Título «CAPÍTULO 2 — LA CIUDAD MUERTA» al final del nivel.</summary>
    public class ChapterTitle : MonoBehaviour
    {
        public const string Text = "CAPÍTULO 2 — LA CIUDAD MUERTA";

        [SerializeField] Text label;

        public bool IsShown { get; private set; }
        public string Shown => label != null ? label.text : "";

        public void Configure(Text text) => label = text;

        void Awake()
        {
            if (label != null) label.gameObject.SetActive(false);
        }

        public void Show(float fadeDuration) => Show(Text, fadeDuration);

        /// <summary>Muestra otro título (cierre del Nivel 2).</summary>
        public void Show(string title, float fadeDuration)
        {
            IsShown = true;
            label.text = title;
            label.gameObject.SetActive(true);
            StartCoroutine(FadeIn(Mathf.Max(0.01f, fadeDuration)));
        }

        /// <summary>Oculta el título con un fundido.</summary>
        public void Hide(float fadeDuration)
        {
            if (label == null || !label.gameObject.activeSelf) return;
            StopAllCoroutines();
            StartCoroutine(FadeOut(Mathf.Max(0.01f, fadeDuration)));
        }

        IEnumerator FadeOut(float duration)
        {
            var c = label.color;
            var from = c.a;
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                label.color = new Color(c.r, c.g, c.b, Mathf.Lerp(from, 0f, t / duration));
                yield return null;
            }
            label.gameObject.SetActive(false);
            IsShown = false;
        }

        IEnumerator FadeIn(float duration)
        {
            var c = label.color;
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                label.color = new Color(c.r, c.g, c.b, t / duration);
                yield return null;
            }
            label.color = new Color(c.r, c.g, c.b, 1f);
        }
    }
}
