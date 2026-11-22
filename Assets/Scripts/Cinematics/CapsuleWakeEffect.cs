using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.Cinematics
{
    /// <summary>Abre visualmente una cápsula sin mover su colisión ni la posición jugable del personaje.</summary>
    public sealed class CapsuleWakeEffect : MonoBehaviour
    {
        [SerializeField] SpriteRenderer closedSprite;
        [SerializeField] SpriteRenderer openSprite;
        [SerializeField] SpriteRenderer vaporSprite;
        [SerializeField] Light2D releaseLight;

        Coroutine _opening;
        Color _closedColor;
        Color _openColor;
        Vector3 _openScale;
        Color _vaporColor;
        Vector3 _vaporPosition;
        Vector3 _vaporScale;

        public void Configure(SpriteRenderer closed, SpriteRenderer opened, SpriteRenderer vapor, Light2D light)
        {
            closedSprite = closed;
            openSprite = opened;
            vaporSprite = vapor;
            releaseLight = light;
        }

        void Awake()
        {
            if (closedSprite != null) _closedColor = closedSprite.color;
            if (openSprite != null)
            {
                _openColor = openSprite.color;
                _openScale = openSprite.transform.localScale;
                openSprite.enabled = false;
            }
            if (vaporSprite != null)
            {
                _vaporColor = vaporSprite.color;
                _vaporPosition = vaporSprite.transform.localPosition;
                _vaporScale = vaporSprite.transform.localScale;
                vaporSprite.enabled = false;
            }
            if (releaseLight != null) releaseLight.intensity = 0f;
        }

        public void Open()
        {
            if (_opening != null || openSprite == null || closedSprite == null) return;
            _opening = StartCoroutine(AnimateOpening());
        }

        public void CompleteOpen()
        {
            if (_opening != null) StopCoroutine(_opening);
            _opening = null;
            if (closedSprite != null) closedSprite.enabled = false;
            if (openSprite != null)
            {
                openSprite.enabled = true;
                openSprite.color = _openColor;
                openSprite.transform.localScale = _openScale;
            }
            if (releaseLight != null) releaseLight.intensity = 0.35f;
            if (vaporSprite != null)
            {
                vaporSprite.enabled = false;
                vaporSprite.transform.localPosition = _vaporPosition;
                vaporSprite.transform.localScale = _vaporScale;
            }
        }

        IEnumerator AnimateOpening()
        {
            openSprite.enabled = true;
            if (vaporSprite != null) vaporSprite.enabled = true;
            const float duration = 1.15f;
            for (var time = 0f; time < duration; time += Time.deltaTime)
            {
                var progress = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / 0.55f));
                closedSprite.color = new Color(_closedColor.r, _closedColor.g, _closedColor.b, _closedColor.a * (1f - progress));
                openSprite.color = new Color(_openColor.r, _openColor.g, _openColor.b, _openColor.a * progress);
                openSprite.transform.localScale = Vector3.Scale(_openScale, new Vector3(0.94f + 0.06f * progress, 1f, 1f));
                if (releaseLight != null) releaseLight.intensity = Mathf.Lerp(0.2f, 1.25f, Mathf.Sin(progress * Mathf.PI));
                if (vaporSprite != null)
                {
                    var vaporProgress = time / duration;
                    var opacity = Mathf.Sin(vaporProgress * Mathf.PI) * 0.55f;
                    vaporSprite.color = new Color(_vaporColor.r, _vaporColor.g, _vaporColor.b, _vaporColor.a * opacity);
                    vaporSprite.transform.localPosition = _vaporPosition + new Vector3(0.12f * vaporProgress, 0.22f * vaporProgress, 0f);
                    vaporSprite.transform.localScale = _vaporScale * (0.8f + 0.3f * vaporProgress);
                }
                yield return null;
            }
            _opening = null;
            CompleteOpen();
        }
    }
}
