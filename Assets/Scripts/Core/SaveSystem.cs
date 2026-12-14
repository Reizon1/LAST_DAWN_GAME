using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace LastDawn.Core
{
    /// <summary>Datos de progreso guardados en JSON.</summary>
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public List<int> completedLevels = new List<int>();
        public List<int> unlockedLevels = new List<int> { 1 };
        public string lastSavedUtc;

        public bool IsUnlocked(int level) => unlockedLevels.Contains(level);
        public bool IsCompleted(int level) => completedLevels.Contains(level);
    }

    /// <summary>Guardado del progreso en JSON (Application.persistentDataPath/save.json).</summary>
    public static class SaveSystem
    {
        public const string FileName = "save.json";

        /// <summary>Ruta del archivo; los tests pueden redirigirla.</summary>
        public static string PathOverride;

        public static string FilePath => PathOverride ?? Path.Combine(Application.persistentDataPath, FileName);

        public static SaveData Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                    if (data != null) return data;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveSystem] No se pudo leer el guardado, se usa uno nuevo: {e.Message}");
            }
            return new SaveData();
        }

        public static void Save(SaveData data)
        {
            data.lastSavedUtc = DateTime.UtcNow.ToString("o");
            var dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
        }

        /// <summary>Marca un nivel como completado y desbloquea el siguiente. Devuelve los datos guardados.</summary>
        public static SaveData CompleteLevel(int level)
        {
            var data = Load();
            if (!data.completedLevels.Contains(level)) data.completedLevels.Add(level);
            if (!data.unlockedLevels.Contains(level)) data.unlockedLevels.Add(level);
            if (level < 3 && !data.unlockedLevels.Contains(level + 1)) data.unlockedLevels.Add(level + 1);
            Save(data);
            return data;
        }
    }
}
