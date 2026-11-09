using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>
    /// Barra de progreso en el mundo (sprites en modo Tiled, sin escalar). Sirve para cualquier
    /// <see cref="IProgressSource"/>: la interacción cooperativa mantenida (sección 4) o el contrapeso (sección 6).
    /// </summary>
    public class CoopProgressBar : MonoBehaviour
    {
        [Tooltip("Componente que implementa IProgressSource.")]
        [SerializeField] MonoBehaviour source;
        [SerializeField] SpriteRenderer background;
        [SerializeField] SpriteRenderer fill;
        [SerializeField] float width = 3f;

        IProgressSource _source;

        public void Configure(MonoBehaviour progressSource, SpriteRenderer bg, SpriteRenderer fillRenderer, float barWidth)
        {
            source = progressSource;
            _source = progressSource as IProgressSource;
            background = bg;
            fill = fillRenderer;
            width = barWidth;
        }

        void Awake() => _source = source as IProgressSource;

        void LateUpdate()
        {
            if (_source == null) return;
            var k = Mathf.Clamp01(_source.Normalized);
            var visible = _source.ShowProgress;
            background.enabled = visible;
            fill.enabled = visible && k > 0f;
            fill.color = _source.ProgressColor;
            // Ancho redondeado a píxeles (32 PPU).
            var w = Mathf.Round(width * k * 32f) / 32f;
            fill.size = new Vector2(Mathf.Max(w, 1f / 32f), fill.size.y);
            fill.transform.localPosition = new Vector3(-width * 0.5f + w * 0.5f, 0f, 0f);
        }
    }
}
