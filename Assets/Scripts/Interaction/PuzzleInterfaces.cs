using System;
using UnityEngine;

namespace LastDawn.Interaction
{
    /// <summary>Algo que muestra una barra de progreso en el mundo (<see cref="CoopProgressBar"/>).</summary>
    public interface IProgressSource
    {
        /// <summary>Progreso de 0 a 1.</summary>
        float Normalized { get; }
        /// <summary>True si la barra debe verse ahora.</summary>
        bool ShowProgress { get; }
        /// <summary>Color del relleno (permite avisar, p. ej. en rojo cuando se acaba el tiempo).</summary>
        Color ProgressColor { get; }
    }

    /// <summary>Mecanismo que se completa una vez (puzles cooperativos). Lo usan las cinemáticas y el audio.</summary>
    public interface ICompletionSource
    {
        event Action Completed;
        bool IsComplete { get; }
    }
}
