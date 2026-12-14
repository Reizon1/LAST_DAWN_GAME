using LastDawn.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>TEMPORAL: pone o quita en la escena del Nivel 3 un inicio de partida justo antes de la arena del jefe.</summary>
    public static class Level3DebugStart
    {
        const string ScenePath = "Assets/Scenes/Nivel3_BosqueMuerto.unity";
        const string ObjectName = "PRUEBA_Inicio_Jefe";

        [MenuItem("Last Dawn/Nivel 3/Prueba: empezar junto al jefe")]
        static void AddMenu() => Add();

        public static string Add()
        {
            // Remove reabre la escena: la referencia se toma después.
            Remove(false);
            var scene = SceneManager.GetActiveScene();
            var root = new GameObject(ObjectName);
            root.transform.position = new Vector3(294f, 0f);
            foreach (var (name, x) in new[] { ("Alex", 293f), ("Eva", 295f) })
            {
                var point = new GameObject(name).transform;
                point.SetParent(root.transform, false);
                point.position = new Vector3(x, 0.5f);
            }
            root.AddComponent<DebugStartPoint>();
            EditorSceneManager.MarkSceneDirty(scene);
            var saved = EditorSceneManager.SaveScene(scene);
            Debug.Log("Inicio de prueba junto al jefe añadido (x 293–295).");
            return $"guardado={saved} escena={scene.path} raiz={root.scene.path}";
        }

        [MenuItem("Last Dawn/Nivel 3/Prueba: quitar inicio junto al jefe")]
        public static void RemoveMenu() => Remove(true);

        static void Remove(bool save)
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var existing = GameObject.Find(ObjectName);
            if (existing != null) Object.DestroyImmediate(existing);
            if (!save) return;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Inicio de prueba junto al jefe quitado.");
        }
    }
}
