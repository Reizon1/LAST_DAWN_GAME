using LastDawn.Interaction;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.Environment
{
    /// <summary>
    /// Seguro del receptor (cabrestante): con el puente alineado, el jugador que ha cruzado lo acciona con su tecla de
    /// interactuar y el puente queda bloqueado. La luz del receptor indica el estado: apagada sin puente, ámbar cuando
    /// el puente está alineado y se puede asegurar, verde cuando está bloqueado.
    /// </summary>
    [RequireComponent(typeof(Interactable), typeof(SpriteRenderer))]
    public sealed class ForestBridgeLatch : MonoBehaviour
    {
        [SerializeField] ForestSlidingBridge bridge;
        [SerializeField] Sprite openSprite;
        [SerializeField] Sprite closedSprite;
        [Tooltip("Luz indicadora opcional del receptor.")]
        [SerializeField] Light2D indicator;
        [SerializeField] Color readyColor = new Color(1f, 0.68f, 0.25f);
        [SerializeField] Color lockedColor = new Color(0.45f, 1f, 0.5f);

        Interactable _interaction;
        SpriteRenderer _renderer;

        public bool IsLocked => bridge != null && bridge.IsLatched;

        public void Configure(ForestSlidingBridge targetBridge, Sprite open, Sprite closed)
        {
            bridge = targetBridge;
            openSprite = open;
            closedSprite = closed;
            GetComponent<SpriteRenderer>().sprite = open;
        }

        public void Configure(ForestSlidingBridge targetBridge, Sprite open, Sprite closed, Light2D light)
        {
            indicator = light;
            Configure(targetBridge, open, closed);
        }

        void Awake()
        {
            _interaction = GetComponent<Interactable>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        void OnEnable() => _interaction.Interacted += OnInteracted;
        void OnDisable() => _interaction.Interacted -= OnInteracted;

        void Update()
        {
            if (bridge == null) return;
            // Solo se ofrece la interacción cuando hay algo que asegurar.
            _interaction.InteractionEnabled = !bridge.IsLatched && bridge.IsExtended;
            if (indicator == null) return;
            indicator.enabled = bridge.IsLatched || bridge.IsExtended;
            indicator.color = bridge.IsLatched ? lockedColor : readyColor;
        }

        void OnInteracted(PlayerInteractor _) => TryLock();

        /// <summary>Acciona el seguro; devuelve false si el puente aún no está alineado.</summary>
        public bool TryLock()
        {
            if (bridge == null || !bridge.TryLatch()) return false;
            if (closedSprite != null) _renderer.sprite = closedSprite;
            _interaction.InteractionEnabled = false;
            return true;
        }
    }
}
