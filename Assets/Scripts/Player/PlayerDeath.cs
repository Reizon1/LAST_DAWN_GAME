using System;
using LastDawn.Combat;
using UnityEngine;

namespace LastDawn.Player
{
    /// <summary>Al morir, el protagonista deja de responder y avisa al flujo del nivel.</summary>
    [RequireComponent(typeof(Health), typeof(PlayerMotor))]
    public class PlayerDeath : MonoBehaviour
    {
        Health _health;
        PlayerMotor _motor;

        /// <summary>Se lanza cuando cualquier protagonista muere.</summary>
        public static event Action<PlayerDeath> AnyPlayerDied;

        public bool IsDead => _health != null && _health.IsDead;

        void Awake()
        {
            _health = GetComponent<Health>();
            _motor = GetComponent<PlayerMotor>();
            if (GetComponent<PlayerLives>() == null) gameObject.AddComponent<PlayerLives>();
        }

        void OnEnable() => _health.Died += OnDied;
        void OnDisable() => _health.Died -= OnDied;

        void OnDied(Health _)
        {
            _motor.SetControlLocked(true);
            AnyPlayerDied?.Invoke(this);
        }
    }
}
