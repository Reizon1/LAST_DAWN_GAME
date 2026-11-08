using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Capa de parallax reutilizable.
    ///
    /// Factor (por eje): cuánto acompaña la capa a la cámara.
    ///   0   = plano de juego (se mueve con el mundo).
    ///   0,9 = fondo lejano (casi pegado a la cámara: se desplaza muy despacio en pantalla).
    ///   0,6 = midground.
    ///  -0,2 = primer plano (se mueve más rápido que el mundo, 1,2x en pantalla).
    /// Equivalencia con «velocidad en pantalla respecto al mundo»: velocidad = 1 - factor.
    ///
    /// El desplazamiento se mide desde un punto de anclaje: con la cámara centrada en él, la capa está en su
    /// posición de diseño. Por eso cada objeto de midground/foreground usa su propia x como anclaje y aparece
    /// donde se colocó cuando la cámara pasa por encima.
    ///
    /// El eje Y está bloqueado por defecto (los tramos verticales y el ascensor se resuelven aparte):
    /// para activarlo más adelante, desmarcar «Bloquear Y» y dar un factor Y (p. ej. igual al de X).
    ///
    /// Repetición infinita: si el SpriteRenderer está en modo Tiled, la tira se recoloca en múltiplos de su
    /// ancho real para cubrir siempre la vista (Far Background y niebla).
    /// Se calcula en LateUpdate (después de que Cinemachine mueva la cámara) y se ajusta a la rejilla de píxeles.
    /// </summary>
    public class ParallaxLayer : MonoBehaviour
    {
        [Tooltip("Cámara de referencia. Si se deja vacía se usa Camera.main.")]
        [SerializeField] Camera targetCamera;
        [Tooltip("0 = se mueve con el mundo; 1 = fija a la cámara; negativo = primer plano.")]
        [SerializeField, Range(-1f, 1f)] float factorX = 0.5f;
        [SerializeField, Range(-1f, 1f)] float factorY = 0.5f;
        [Tooltip("Ignora el movimiento vertical de la cámara (por defecto en el búnker).")]
        [SerializeField] bool lockY = true;
        [Tooltip("Posición de la cámara con la que la capa está en su sitio de diseño.")]
        [SerializeField] Vector2 anchor;
        [Tooltip("Repite el sprite en horizontal sin fin (requiere SpriteRenderer en modo Tiled).")]
        [SerializeField] bool repeatX;
        [Tooltip("Rejilla a la que se ajusta la posición (32 = píxel de la cámara Pixel Perfect). 0 = sin ajuste.")]
        [SerializeField, Min(0f)] float pixelsPerUnit = 32f;

        Transform _cam;
        Vector3 _origin;
        SpriteRenderer _tiled;
        float _tileWidth;

        /// <summary>Desplazamiento adicional (p. ej. la deriva lenta de la niebla). Se suma antes de la repetición.</summary>
        public Vector2 ExtraOffset { get; set; }

        public float FactorX => factorX;
        public float FactorY => factorY;
        public bool LockY => lockY;
        public bool RepeatX => repeatX;

        /// <summary>Configuración clásica: mismo factor en X e Y (la usa la revelación de la ciudad).</summary>
        public void Configure(float parallaxFactor, Vector2 anchorPoint)
        {
            factorX = factorY = parallaxFactor;
            anchor = anchorPoint;
            lockY = false;
            repeatX = false;
        }

        /// <summary>Configuración completa por eje.</summary>
        public void Configure(float xFactor, float yFactor, bool lockVertical, Vector2 anchorPoint, bool repeatHorizontal = false)
        {
            factorX = xFactor;
            factorY = yFactor;
            lockY = lockVertical;
            anchor = anchorPoint;
            repeatX = repeatHorizontal;
        }

        void Start()
        {
            var cam = targetCamera != null ? targetCamera : Camera.main;
            _cam = cam != null ? cam.transform : null;
            _origin = transform.position;
            if (repeatX)
            {
                _tiled = GetComponent<SpriteRenderer>();
                if (_tiled != null && _tiled.sprite != null && _tiled.drawMode != SpriteDrawMode.Simple)
                    _tileWidth = _tiled.sprite.rect.width / _tiled.sprite.pixelsPerUnit;
            }
        }

        void LateUpdate()
        {
            if (_cam == null) return;
            var delta = (Vector2)_cam.position - anchor;
            var p = _origin + new Vector3(delta.x * factorX + ExtraOffset.x, (lockY ? 0f : delta.y * factorY) + ExtraOffset.y, 0f);
            if (repeatX && _tileWidth > 0f)
            {
                // Se elige la copia de la tira más cercana a la cámara: el contenido no cambia, solo su repetición.
                var offset = Mathf.Repeat(p.x - _cam.position.x + _tileWidth * 0.5f, _tileWidth) - _tileWidth * 0.5f;
                p.x = _cam.position.x + offset;
            }
            if (pixelsPerUnit > 0f)
            {
                p.x = Mathf.Round(p.x * pixelsPerUnit) / pixelsPerUnit;
                p.y = Mathf.Round(p.y * pixelsPerUnit) / pixelsPerUnit;
            }
            transform.position = p;
        }
    }
}
