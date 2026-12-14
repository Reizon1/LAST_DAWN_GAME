using System;
using System.IO;
using UnityEngine;

namespace LastDawn.Core
{
    /// <summary>Opciones del jugador guardadas en JSON (persistentDataPath/settings.json).</summary>
    [Serializable]
    public class GameSettings
    {
        [Range(0f, 1f)] public float masterVolume = 0.8f;
        [Range(0f, 1f)] public float musicVolume = 0.7f;
        [Range(0f, 1f)] public float sfxVolume = 0.8f;
        public bool vibration = true;
        /// <summary>Teclas reasignadas (InputActionAsset.SaveBindingOverridesAsJson).</summary>
        public string bindingOverrides = "";

        public const string FileName = "settings.json";
        public static string PathOverride;
        public static string FilePath => PathOverride ?? Path.Combine(Application.persistentDataPath, FileName);

        static GameSettings _current;
        public static event Action<GameSettings> Changed;

        public static GameSettings Current => _current ??= Load();

        public static GameSettings Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    var s = JsonUtility.FromJson<GameSettings>(json);
                    if (s != null)
                    {
                        if (!json.Contains("\"vibration\"")) s.vibration = true;
                        return s;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GameSettings] No se pudieron leer las opciones: " + e.Message);
            }
            return new GameSettings();
        }

        public void Save()
        {
            var dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(FilePath, JsonUtility.ToJson(this, true));
            Changed?.Invoke(this);
        }

        /// <summary>Descarta la copia en memoria (tests o cambio de ruta).</summary>
        public static void Reset() => _current = null;
    }
}
