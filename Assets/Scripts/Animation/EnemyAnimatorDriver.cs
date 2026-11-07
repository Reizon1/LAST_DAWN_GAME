using LastDawn.Combat;
using LastDawn.Enemies;
using UnityEngine;

namespace LastDawn.Animation
{
    /// <summary>Alimenta el Animator de la rata o la cucaracha desde su IA.</summary>
    public class EnemyAnimatorDriver : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] EnemyBrain brain;

        Rigidbody2D _body;
        Health _health;

        public void Configure(Animator target, EnemyBrain enemyBrain)
        {
            animator = target;
            brain = enemyBrain;
        }

        void Awake()
        {
            _body = brain.GetComponent<Rigidbody2D>();
            _health = brain.GetComponent<Health>();
        }

        void OnEnable()
        {
            brain.StateChanged += OnState;
            _health.Damaged += OnDamaged;
        }

        void OnDisable()
        {
            brain.StateChanged -= OnState;
            _health.Damaged -= OnDamaged;
        }

        void LateUpdate()
        {
            if (animator == null || animator.runtimeAnimatorController == null) return;
            animator.SetFloat(AnimParams.SpeedId, Mathf.Abs(_body.linearVelocity.x));
        }

        void OnState(EnemyState s)
        {
            if (animator == null || animator.runtimeAnimatorController == null) return;
            if (s == EnemyState.Attack) animator.SetTrigger(AnimParams.AttackId);
            if (s == EnemyState.Dead) animator.SetBool(AnimParams.DeadId, true);
        }

        void OnDamaged(DamageInfo _)
        {
            if (animator != null && animator.runtimeAnimatorController != null && !_health.IsDead) animator.SetTrigger(AnimParams.HurtId);
        }
    }
}
