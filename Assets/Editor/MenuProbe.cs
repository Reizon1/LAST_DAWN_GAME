using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace LastDawn.EditorTools
{
    /// <summary>Pruebas de menús desde el puente: abrir escena, pulsar teclas reales y leer el estado de la pausa.</summary>
    public static class MenuProbe
    {
        /// <summary>Abre una escena en el editor (fuera de Play Mode). Arg: ruta, p. ej. Assets/Scenes/Nivel2_Ciudad.unity.</summary>
        public static string Open(string path)
        {
            if (Application.isPlaying) return "PLAYING";
            EditorSceneManager.OpenScene(path);
            return "abierta " + path;
        }

        /// <summary>Activa un objeto raíz de la escena abierta y la guarda. Arg: nombre, p. ej. UI_Nivel2.</summary>
        public static string ActivateRoot(string name)
        {
            if (Application.isPlaying) return "PLAYING";
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var go = scene.GetRootGameObjects().FirstOrDefault(g => g.name == name);
            if (go == null) return "no existe " + name;
            go.SetActive(true);
            EditorSceneManager.MarkSceneDirty(scene);
            return $"activado {name}, guardado={EditorSceneManager.SaveScene(scene)}";
        }

        /// <summary>Pulsa y suelta una tecla del teclado por el Input System. Arg: nombre de Key, p. ej. Escape.</summary>
        public static string Press(string key)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var keyboard = Keyboard.current;
            if (keyboard == null) return "sin teclado";
            var k = (Key)System.Enum.Parse(typeof(Key), key, true);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(k));
            // Se suelta unos fotogramas después para que el juego vea la pulsación en su propio Update.
            var releaseAt = Time.realtimeSinceStartup + 0.15f;
            void Release()
            {
                if (Time.realtimeSinceStartup < releaseAt) return;
                UnityEditor.EditorApplication.update -= Release;
                if (Keyboard.current != null) InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            }
            UnityEditor.EditorApplication.update += Release;
            return "pulsada " + k;
        }

        /// <summary>Estado de pausa, reintento y opciones.</summary>
        public static string State()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var sb = new StringBuilder();
            var menus = Object.FindFirstObjectByType<LastDawn.UI.GameMenus>(FindObjectsInactive.Include);
            sb.AppendLine(menus == null ? "sin GameMenus" :
                $"pausado={menus.IsPaused} bloqueado={menus.PauseBlocked} reintento={menus.IsRetryShown} activo={menus.isActiveAndEnabled} timeScale={Time.timeScale}");
            var opts = GameObject.Find("PauseReferenceOptions");
            sb.AppendLine($"opciones={(opts != null && opts.activeInHierarchy)}");
            foreach (var g in Object.FindObjectsByType<LastDawn.UI.GameMenus>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                sb.AppendLine("GameMenus en " + string.Join("/", g.GetComponentsInParent<Transform>(true).Reverse().Select(t => t.name)));
            return sb.ToString();
        }
    }
}
