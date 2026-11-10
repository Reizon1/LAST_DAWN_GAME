using UnityEngine;

namespace LastDawn.Animation
{
    /// <summary>Nombres de los parámetros de los Animator Controllers (Personajes_Animaciones.md §4, §5 y §7).</summary>
    public static class AnimParams
    {
        public const string Speed = "Speed";
        public const string VerticalSpeed = "VerticalSpeed";
        public const string Grounded = "Grounded";
        public const string IsRunning = "IsRunning";
        public const string Attack = "Attack";
        public const string Hurt = "Hurt";
        public const string Dead = "Dead";
        public const string Interacting = "Interacting";
        public const string Crouched = "Crouched";
        /// <summary>Alex con el arma en alto (PlasmaPistol.IsAiming).</summary>
        public const string Aiming = "Aiming";

        public static readonly int SpeedId = Animator.StringToHash(Speed);
        public static readonly int VerticalSpeedId = Animator.StringToHash(VerticalSpeed);
        public static readonly int GroundedId = Animator.StringToHash(Grounded);
        public static readonly int IsRunningId = Animator.StringToHash(IsRunning);
        public static readonly int AttackId = Animator.StringToHash(Attack);
        public static readonly int HurtId = Animator.StringToHash(Hurt);
        public static readonly int DeadId = Animator.StringToHash(Dead);
        public static readonly int InteractingId = Animator.StringToHash(Interacting);
        public static readonly int CrouchedId = Animator.StringToHash(Crouched);
        public static readonly int AimingId = Animator.StringToHash(Aiming);
    }
}
