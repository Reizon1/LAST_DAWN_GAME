using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Capa de parallax: se desplaza una fracción del movimiento de la cámara.
    /// factor 0 = se mueve con el mundo (plano principal); 1 = fija a la cámara (fondo infinitamente lejano).
    /// La posición se redondea a la rejilla de píxeles para mantener el pixel art nítido.
    /// </summary>
    public class ParallaxLayer : MonoBehaviour
    {
        [SerializeField, Range(-1f, 1f)] float factor = 0.5f;
        [SerializeField] float pixelsPerUnit = 32f;

        Transform _cam;
        Vector3 _origin;
        Vector3 _camOrigin;

        public void Configure(float parallaxFactor) => factor = parallaxFactor;

        void Start()
        {
            _cam = Camera.main != null ? Camera.main.transform : null;
            _origin = transform.position;
            if (_cam != null) _camOrigin = _cam.position;
        }

        void LateUpdate()
        {
            if (_cam == null) return;
            var delta = _cam.position - _camOrigin;
            var p = _origin + new Vector3(delta.x * factor, delta.y * factor, 0f);
            p.x = Mathf.Round(p.x * pixelsPerUnit) / pixelsPerUnit;
            p.y = Mathf.Round(p.y * pixelsPerUnit) / pixelsPerUnit;
            transform.position = p;
        }
    }
}
