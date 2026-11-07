using LastDawn.Combat;
using UnityEngine;

namespace LastDawn.UI
{
    /// <summary>Barra de vida del HUD: ajusta el ancho del relleno según la vida actual.</summary>
    public class HealthBarUI : MonoBehaviour
    {
        [SerializeField] Health health;
        [SerializeField] RectTransform fill;
        [Tooltip("La barra de Eva se vacía hacia la derecha (está en la esquina derecha).")]
        [SerializeField] bool rightAligned;

        public float Shown { get; private set; } = 1f;

        public void Configure(Health target, RectTransform fillRect, bool alignRight)
        {
            health = target;
            fill = fillRect;
            rightAligned = alignRight;
        }

        void LateUpdate()
        {
            if (health == null || fill == null) return;
            Shown = Mathf.Clamp01(health.Normalized);
            if (rightAligned)
            {
                fill.anchorMin = new Vector2(1f - Shown, 0f);
                fill.anchorMax = Vector2.one;
            }
            else
            {
                fill.anchorMin = Vector2.zero;
                fill.anchorMax = new Vector2(Shown, 1f);
            }
        }
    }
}
