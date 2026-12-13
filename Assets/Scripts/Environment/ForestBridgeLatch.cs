using LastDawn.Interaction;
using UnityEngine;

namespace LastDawn.Environment
{
    [RequireComponent(typeof(Interactable), typeof(SpriteRenderer))]
    public sealed class ForestBridgeLatch : MonoBehaviour
    {
        [SerializeField] ForestSlidingBridge bridge;
        [SerializeField] Sprite openSprite;
        [SerializeField] Sprite closedSprite;

        Interactable _interaction;
        SpriteRenderer _renderer;

        public void Configure(ForestSlidingBridge targetBridge, Sprite open, Sprite closed)
        {
            bridge = targetBridge;
            openSprite = open;
            closedSprite = closed;
            GetComponent<SpriteRenderer>().sprite = open;
        }

        void Awake()
        {
            _interaction = GetComponent<Interactable>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        void OnEnable() => _interaction.Interacted += OnInteracted;
        void OnDisable() => _interaction.Interacted -= OnInteracted;

        void OnInteracted(PlayerInteractor _)
        {
            if (bridge == null || !bridge.TryLatch()) return;
            _renderer.sprite = closedSprite;
            _interaction.InteractionEnabled = false;
        }
    }
}
