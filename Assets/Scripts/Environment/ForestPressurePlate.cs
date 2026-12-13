using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Environment
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class ForestPressurePlate : MonoBehaviour
    {
        [SerializeField] Sprite normal;
        [SerializeField] Sprite halfway;
        [SerializeField] Sprite pressed;
        [SerializeField] float surfaceY;

        SpriteRenderer _renderer;
        float _travel;

        public bool IsPressed { get; private set; }

        public void Configure(Sprite normalSprite, Sprite halfwaySprite, Sprite pressedSprite, float groundY)
        {
            normal = normalSprite;
            halfway = halfwaySprite;
            pressed = pressedSprite;
            surfaceY = groundY;
            GetComponent<SpriteRenderer>().sprite = normal;
        }

        void Awake() => _renderer = GetComponent<SpriteRenderer>();

        void FixedUpdate()
        {
            IsPressed = false;
            foreach (var player in PlayerMotor.Active)
            {
                if (player == null || !player.isActiveAndEnabled) continue;
                var collider = player.GetComponent<Collider2D>();
                if (collider == null || !collider.enabled) continue;
                var bounds = collider.bounds;
                if (bounds.max.x <= transform.position.x - 0.75f ||
                    bounds.min.x >= transform.position.x + 0.75f ||
                    Mathf.Abs(bounds.min.y - surfaceY) > 0.22f) continue;
                IsPressed = true;
                break;
            }

            _travel = Mathf.MoveTowards(_travel, IsPressed ? 4f : 0f, Time.fixedDeltaTime * 28f);
            _renderer.sprite = _travel < 1f ? normal : _travel < 3f ? halfway : pressed;
        }
    }
}
