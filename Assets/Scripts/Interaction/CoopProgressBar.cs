using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>Barra de progreso compartida en el mundo (sprites en modo Tiled, sin escalar).</summary>
    public class CoopProgressBar : MonoBehaviour
    {
        [SerializeField] CoopHoldInteraction interaction;
        [SerializeField] SpriteRenderer background;
        [SerializeField] SpriteRenderer fill;
        [SerializeField] float width = 3f;

        public void Configure(CoopHoldInteraction coop, SpriteRenderer bg, SpriteRenderer fillRenderer, float barWidth)
        {
            interaction = coop;
            background = bg;
            fill = fillRenderer;
            width = barWidth;
        }

        void LateUpdate()
        {
            if (interaction == null) return;
            var visible = !interaction.IsComplete &&
                          (interaction.Normalized > 0f || interaction.StationA.HasAcceptedInRange() || interaction.StationB.HasAcceptedInRange());
            background.enabled = visible;
            fill.enabled = visible && interaction.Normalized > 0f;
            // Ancho redondeado a píxeles (32 PPU).
            var w = Mathf.Round(width * interaction.Normalized * 32f) / 32f;
            fill.size = new Vector2(Mathf.Max(w, 1f / 32f), fill.size.y);
            fill.transform.localPosition = new Vector3(-width * 0.5f + w * 0.5f, 0f, 0f);
        }
    }
}
