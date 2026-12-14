using System.IO;
using System.Linq;
using LastDawn.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>Temporary Play Mode entry points for the two existing boss arenas.</summary>
    [InitializeOnLoad]
    public static class BossTestPoints
    {
        const string PendingKey = "LastDawn.BossTest.PendingLevel";

        static BossTestPoints() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        [MenuItem("Last Dawn/Pruebas/Jefe final nivel 2 - Alfa")]
        public static void TestAlpha() => Start(2, "Assets/Scenes/Nivel2_Ciudad.unity");

        [MenuItem("Last Dawn/Pruebas/Jefe final nivel 3 - Padre de los Gusanos")]
        public static void TestWormFather() => Start(3, "Assets/Scenes/Nivel3_BosqueMuerto.unity");

        static void Start(int level, string scenePath)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!File.Exists(scenePath))
            {
                Debug.LogError("Boss test scene is missing: " + scenePath);
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            EditorPrefs.SetInt(PendingKey, level);
            EditorApplication.isPlaying = true;
        }

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !EditorPrefs.HasKey(PendingKey)) return;
            var level = EditorPrefs.GetInt(PendingKey);
            EditorPrefs.DeleteKey(PendingKey);
            EditorApplication.delayCall += () => MovePlayers(level);
        }

        static void MovePlayers(int level)
        {
            if (!EditorApplication.isPlaying) return;
            var players = Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None)
                .OrderBy(player => player.name).Take(2).ToArray();
            if (players.Length != 2)
            {
                Debug.LogError("Boss test needs Alex and Eva in the loaded scene.");
                return;
            }
            var left = level == 2 ? 612f : 308f;
            for (var i = 0; i < players.Length; i++)
            {
                players[i].Body.position = new Vector2(left + i * 2f, 2f);
                players[i].Body.linearVelocity = Vector2.zero;
            }
            Physics2D.SyncTransforms();
            Debug.Log($"Boss test level {level}: Alex and Eva placed in the arena.");
        }
    }
}
