using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Capa de parallax: se desplaza una fracción del movimiento de la cámara.
    /// factor 0 = se mueve con el mundo (plano principal); 1 = fija a la cámara (fondo infinitamente lejano).
    /// El desplazamiento se mide respecto a un punto de anclaje: con la cámara centrada en él, la capa está
    /// en su posición de diseño. La posición se redondea a la rejilla de píxeles para mantener el pixel art nítido.
    /// </summary>
    public class ParallaxLayer : MonoBehaviour
    {
        [SerializeField, Range(-1f, 1f)] float factor = 0.5f;
        [SerializeField] float pixelsPerUnit = 32f;
        [SerializeField] Vector2 anchor;

        Transform _cam;
        Vector3 _origin;

        public void Configure(float parallaxFactor, Vector2 anchorPoint)
        {
            factor = parallaxFactor;
            anchor = anchorPoint;
        }

        void Start()
        {
            _cam = Camera.main != null ? Camera.main.transform : null;
            _origin = transform.position;
        }

        void LateUpdate()
        {
            if (_cam == null) return;
            var delta = (Vector2)_cam.position - anchor;
            var p = _origin + new Vector3(delta.x * factor, delta.y * factor, 0f);
            p.x = Mathf.Round(p.x * pixelsPerUnit) / pixelsPerUnit;
            p.y = Mathf.Round(p.y * pixelsPerUnit) / pixelsPerUnit;
            transform.position = p;
        }
    }
}
