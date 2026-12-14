using System;
using System.Collections.Generic;
using LastDawn.Combat;
using LastDawn.Environment;
using LastDawn.Hazards;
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
        readonly List<Vector2> _safeHistory = new List<Vector2>();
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
            _safeHistory.Clear();
            _safeHistory.Add(_safePosition);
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
            if (_motor.IsGrounded && Time.time >= _safeAt + 0.3f && !_health.IsDead &&
                IsStableGround(_motor.Body.position))
            {
                _safePosition = _motor.Body.position;
                _safeAt = Time.time;
                if (Vector2.Distance(_safeHistory[_safeHistory.Count - 1], _safePosition) >= 1f)
                {
                    _safeHistory.Add(_safePosition);
                    if (_safeHistory.Count > 16) _safeHistory.RemoveAt(0);
                }
            }
        }

        bool IsStableGround(Vector2 position)
        {
            if (_motor.Config == null) return false;
            RaycastHit2D left = Physics2D.Raycast(position + new Vector2(-0.55f, 0.7f),
                Vector2.down, 1.6f, _motor.Config.groundMask);
            RaycastHit2D right = Physics2D.Raycast(position + new Vector2(0.55f, 0.7f),
                Vector2.down, 1.6f, _motor.Config.groundMask);
            if (left.collider == null || right.collider == null ||
                Mathf.Abs(left.point.y - right.point.y) > 0.35f) return false;
            return Stable(left.collider) && Stable(right.collider);
        }

        static bool Stable(Collider2D collider) =>
            collider.GetComponentInParent<BreakingPlatform>() == null &&
            collider.GetComponentInParent<ForestFragileBlock>() == null &&
            collider.GetComponentInParent<ForestSlidingBridge>() == null;

        bool OnDepleted(DamageInfo info)
        {
            HeartsRemaining = Mathf.Max(0, HeartsRemaining - 1);
            HeartsChanged?.Invoke(HeartsRemaining);
            if (HeartsRemaining == 0) return false;
            if (info.IsLethal)
            {
                if (_motor.Body != null)
                {
                    for (var i = _safeHistory.Count - 1; i >= 0; i--)
                        if (IsStableGround(_safeHistory[i]))
                        {
                            _safePosition = _safeHistory[i];
                            break;
                        }
                    _motor.Body.position = _safePosition;
                    _motor.Body.linearVelocity = Vector2.zero;
                    Physics2D.SyncTransforms();
                }
            }
            return true;
        }
    }
}
