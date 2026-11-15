using LastDawn.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>Barra de vida del jefe en la parte inferior de la pantalla (Alfa, Nivel 2).</summary>
    public class BossHealthBar : MonoBehaviour
    {
        [SerializeField] Health health;
        [SerializeField] Image fill;

        float _shown = 1f;

        public void Configure(Health target, Image fillImage)
        {
            health = target;
            fill = fillImage;
        }

        void LateUpdate()
        {
            if (health == null || fill == null) return;
            // La barra baja con un pequeño retardo para que se lea cada golpe.
            _shown = Mathf.MoveTowards(_shown, health.Normalized, Time.deltaTime * 0.8f);
            fill.fillAmount = _shown;
        }
    }
}
