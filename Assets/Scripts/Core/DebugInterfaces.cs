using LastDawn.Input;

namespace LastDawn
{
    /// <summary>Componentes que pueden describir su estado en una línea (pruebas y depuración).</summary>
    public interface IHealthReport
    {
        string Report();
    }

    /// <summary>Componentes que leen la entrada del jugador y admiten cambiar su fuente.</summary>
    public interface IInputSourceUser
    {
        void SetInputSource(IPlayerInputSource source);
    }
}
