namespace LastDawn.Input
{
    /// <summary>Fuente de entrada de un jugador. Permite sustituir el teclado por entrada simulada en los tests.</summary>
    public interface IPlayerInputSource
    {
        /// <summary>Eje horizontal en [-1, 1].</summary>
        float Move { get; }

        /// <summary>Devuelve true una vez por cada pulsación de salto.</summary>
        bool ConsumeJump();

        /// <summary>Devuelve true una vez por cada pulsación de ataque.</summary>
        bool ConsumeAttack();

        /// <summary>True mientras se mantiene «atacar» (Alex mantiene el arma en alto y sigue disparando).</summary>
        bool AttackHeld { get; }

        /// <summary>True mientras se mantiene «interactuar».</summary>
        bool InteractHeld { get; }

        /// <summary>True mientras se mantiene «agacharse».</summary>
        bool CrouchHeld { get; }

        /// <summary>Devuelve true una vez por cada pulsación de «interactuar».</summary>
        bool ConsumeInteract();
    }
}
