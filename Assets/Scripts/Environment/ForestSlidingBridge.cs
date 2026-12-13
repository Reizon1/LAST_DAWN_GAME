using UnityEngine;

namespace LastDawn.Environment
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class ForestSlidingBridge : MonoBehaviour
    {
        [SerializeField] ForestPressurePlate plate;
        [SerializeField] float retractedX;
        [SerializeField] float extendedX;
        [SerializeField, Min(0.1f)] float speed = 2.4f;

        Rigidbody2D _body;
        bool _latched;

        public bool IsExtended => Mathf.Abs(transform.position.x - extendedX) < 0.06f;
        public bool IsLatched => _latched;

        public void Configure(ForestPressurePlate pressurePlate, float storedX, float deployedX, float unitsPerSecond)
        {
            plate = pressurePlate;
            retractedX = storedX;
            extendedX = deployedX;
            speed = Mathf.Max(0.1f, unitsPerSecond);
        }

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.freezeRotation = true;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        void FixedUpdate()
        {
            var target = _latched || plate != null && plate.IsPressed ? extendedX : retractedX;
            _body.MovePosition(new Vector2(Mathf.MoveTowards(_body.position.x, target, speed * Time.fixedDeltaTime),
                _body.position.y));
        }

        public bool TryLatch()
        {
            if (!IsExtended) return false;
            _latched = true;
            return true;
        }
    }
}
