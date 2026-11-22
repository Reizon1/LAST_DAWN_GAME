using LastDawn.Combat;
using LastDawn.Interaction;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Animation
{
    /// <summary>
    /// Alimenta el Animator del protagonista con el estado de la lógica (movimiento, ataques, daño, muerte e
    /// interacción mantenida). La lógica no depende del Animator: sin arte definitivo, los clips están vacíos.
    /// </summary>
    public class PlayerAnimatorDriver : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] PlayerMotor motor;

        Health _health;
        PlasmaPistol _pistol;
        KatanaAttack _katana;
        PlayerInteractor _interactor;

        public Animator Animator => animator;

        public void Configure(Animator target, PlayerMotor playerMotor)
        {
            animator = target;
            motor = playerMotor;
        }

        void Awake()
        {
            _health = motor.GetComponent<Health>();
            _pistol = motor.GetComponent<PlasmaPistol>();
            _katana = motor.GetComponent<KatanaAttack>();
            _interactor = motor.GetComponent<PlayerInteractor>();
        }

        void OnEnable()
        {
            if (_health != null) { _health.Damaged += OnDamaged; _health.Died += OnDied; }
            if (_pistol != null) _pistol.Fired += OnAttack;
            if (_katana != null) _katana.SlashStarted += OnSlash;
        }

        void OnDisable()
        {
            if (_health != null) { _health.Damaged -= OnDamaged; _health.Died -= OnDied; }
            if (_pistol != null) _pistol.Fired -= OnAttack;
            if (_katana != null) _katana.SlashStarted -= OnSlash;
        }

        void LateUpdate()
        {
            if (animator == null || animator.runtimeAnimatorController == null || motor == null) return;
            animator.SetFloat(AnimParams.SpeedId, motor.HorizontalSpeed);
            animator.SetFloat(AnimParams.VerticalSpeedId, motor.AnimationVerticalSpeed);
            animator.SetBool(AnimParams.GroundedId, motor.IsGrounded);
            animator.SetBool(AnimParams.IsRunningId, motor.IsRunning);
            animator.SetBool(AnimParams.CrouchedId, motor.IsCrouching);
            animator.SetBool(AnimParams.InteractingId, _interactor != null && _interactor.InteractHeld && _interactor.CanInteract);
            // Solo Alex tiene el parámetro: el arma sigue en alto mientras dispara.
            if (_pistol != null) animator.SetBool(AnimParams.AimingId, _pistol.IsAiming);
        }

        void OnAttack() { if (animator != null) animator.SetTrigger(AnimParams.AttackId); }
        void OnSlash(bool airborne) => OnAttack();
        void OnDamaged(DamageInfo _) { if (animator != null && !_health.IsDead) animator.SetTrigger(AnimParams.HurtId); }
        void OnDied(Health _) { if (animator != null) animator.SetBool(AnimParams.DeadId, true); }
    }
}
