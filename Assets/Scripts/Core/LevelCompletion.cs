using System;
using UnityEngine;

namespace LastDawn.Core
{
    /// <summary>Fin del nivel: guarda automáticamente el progreso y desbloquea el siguiente nivel.</summary>
    public class LevelCompletion : MonoBehaviour
    {
        [SerializeField] int levelNumber = 1;

        public static event Action<int> LevelCompleted;
        public bool IsCompleted { get; private set; }
        public int LevelNumber => levelNumber;

        public void Configure(int level) => levelNumber = level;

        public void Complete()
        {
            if (IsCompleted) return;
            IsCompleted = true;
            var data = SaveSystem.CompleteLevel(levelNumber);
            Debug.Log($"[LevelCompletion] Nivel {levelNumber} completado. Desbloqueados: {string.Join(",", data.unlockedLevels)}");
            LevelCompleted?.Invoke(levelNumber);
        }
    }
}
