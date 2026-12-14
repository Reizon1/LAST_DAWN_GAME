using System;
using LastDawn.Combat;
using UnityEngine;

namespace LastDawn.Player
{
    /// <summary>Three life hearts per player; only the last depleted bar causes death.</summary>
    [RequireComponent(typeof(Health), typeof(PlayerMotor))]
    public sealed class PlayerLives : MonoBehaviour
    {
        [SerializeField, Range(1, 3)] int maxHearts = 3;

        Health _health;
        PlayerMotor _motor;
        Vector2 _safePosition;
        float _safeAt;
        bool _subscribed;

        public int MaxHearts => maxHearts;
        public int HeartsRemaining { get; private set; }
        public event Action<int> HeartsChanged;

        void Awake() => Initialize();

        public void Initialize()
        {
            if (_subscribed) return;
            _health = GetComponent<Health>();
            _motor = GetComponent<PlayerMotor>();
            HeartsRemaining = maxHearts;
            _safePosition = transform.position;
            _health.Depleted += OnDepleted;
            _subscribed = true;
        }

        void OnEnable() => Initialize();
        void OnDisable()
        {
            if (!_subscribed) return;
            _health.Depleted -= OnDepleted;
            _subscribed = false;
        }

        void FixedUpdate()
        {
            if (_motor.IsGrounded && Time.time >= _safeAt + 0.3f && !_health.IsDead)
            {
                _safePosition = _motor.Body.position;
                _safeAt = Time.time;
            }
        }

        bool OnDepleted(DamageInfo info)
        {
            HeartsRemaining = Mathf.Max(0, HeartsRemaining - 1);
            HeartsChanged?.Invoke(HeartsRemaining);
            if (HeartsRemaining == 0) return false;
            if (info.IsLethal)
            {
                if (_motor.Body != null)
                {
                    _motor.Body.position = _safePosition;
                    _motor.Body.linearVelocity = Vector2.zero;
                    Physics2D.SyncTransforms();
                }
            }
            return true;
        }
    }
}
