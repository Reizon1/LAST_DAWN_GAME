using System.Collections.Generic;
using System.Linq;
using LastDawn.Audio;
using LastDawn.CameraSystem;
using LastDawn.Cinematics;
using LastDawn.Core;
using LastDawn.EditorTools.Builders;
using LastDawn.EditorTools.Level2;
using LastDawn.Player;
using LastDawn.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

namespace LastDawn.Tests.EditMode
{
    /// <summary>
    /// Partida continua (menú → Nivel 1 → Nivel 2 → menú): orden de las escenas del build, el final del Nivel 1 que carga
    /// el Nivel 2 y la integridad de cada escena (un solo juego de sistemas, interfaz activa, una luz global).
    /// </summary>
    public class GameFlowTests
    {
        [Test]
        public void Build_StartsAtTheMainMenu_ThenLevel1_ThenLevel2()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)).ToList();
            CollectionAssert.AreEqual(new[] { SceneNames.MainMenu, SceneNames.Level1, SceneNames.Level2 }, scenes);
        }

        [Test]
        public void MainMenu_HasOneActiveAudioListener()
        {
            var scene = EditorSceneManager.OpenScene(MenuBuilder.MainMenuScenePath, OpenSceneMode.Additive);
            try
            {
                var listeners = scene.GetRootGameObjects()
                    .SelectMany(root => root.GetComponentsInChildren<AudioListener>(true)).ToList();
                Assert.AreEqual(1, listeners.Count, "el menú debe tener un solo AudioListener");
                Assert.IsTrue(listeners[0].isActiveAndEnabled, "el AudioListener debe poder reproducir música y efectos");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void Level1Ending_FadesToBlack_ThenLoadsLevel2()
        {
            var timeline = AssetDatabase.LoadAssetAtPath<TimelineAsset>(CinematicBuilder.EndingPath);
            var markers = timeline.markerTrack.GetMarkers().OfType<CinematicEventMarker>().OrderBy(m => m.time).ToList();
            var load = markers.Last();
            Assert.AreEqual("LoadScene:" + SceneNames.Level2, load.EventName, "el último evento del final carga el Nivel 2");
            Assert.IsFalse(markers.Any(m => m.EventName == "ReturnToMenu"), "ya no vuelve al menú");
            var fade = markers.LastOrDefault(m => m.EventName == "FadeToBlack");
            Assert.IsNotNull(fade, "fundido a negro");
            Assert.LessOrEqual(fade.time + fade.Value, load.time + 0.01, "el fundido termina antes de cargar");
            Assert.Less(markers.First(m => m.EventName == "CompleteLevel").time, load.time, "se guarda antes de cambiar de nivel");
            Assert.Less(load.time, timeline.duration + 0.01, "dentro de la cinemática");
            Assert.LessOrEqual(load.time, 7.0, "tras cruzar la puerta se pasa enseguida a la ciudad del Nivel 2");
            Assert.IsFalse(markers.Any(m => m.EventName == "ChapterTitle"), "el título del capítulo se muestra en el Nivel 2");
            Assert.Less(markers.First(m => m.EventName == "PlayersAtExit").time, load.time, "los dos salen por la puerta antes");
        }

        static IEnumerable<string> LevelScenes() => new[] { LevelBuilder.ScenePath, Level2Builder.ScenePath };

        [TestCaseSource(nameof(LevelScenes))]
        public void LevelScene_HasOneSetOfSystems_AndActiveInterface(string path)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                List<T> All<T>() where T : Component =>
                    scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToList();
                Assert.AreEqual(2, All<PlayerMotor>().Count, "Alex y Eva");
                Assert.AreEqual(1, All<Camera>().Count, "una cámara");
                Assert.AreEqual(1, All<AudioListener>().Count, "un AudioListener");
                Assert.AreEqual(1, All<LevelFlow>().Count, "un flujo de nivel (muerte y reinicio)");
                Assert.AreEqual(1, All<LevelCompletion>().Count, "un final de nivel");
                Assert.AreEqual(1, All<AudioManager>().Count, "un AudioManager");
                Assert.AreEqual(1, All<CoopSeparationLimiter>().Count, "un límite de separación");
                Assert.AreEqual(1, All<GameMenus>().Count, "una pausa y un reintento");
                Assert.AreEqual(1, All<Light2D>().Count(l => l.lightType == Light2D.LightType.Global), "una sola luz global");
                foreach (var canvas in All<Canvas>().Where(c => c.isRootCanvas))
                    Assert.IsTrue(canvas.gameObject.activeSelf, $"{canvas.name} activo (fundidos, vidas y menús)");
                foreach (var m in All<PlayerMotor>())
                    Assert.IsTrue(m.gameObject.activeSelf, m.name + " activo");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void Levels_UseTheSamePlayerPrefabs()
        {
            foreach (var path in LevelScenes())
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try
                {
                    foreach (var m in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<PlayerMotor>(true)))
                    {
                        var source = PrefabUtility.GetCorrespondingObjectFromSource(m.gameObject);
                        Assert.IsNotNull(source, $"{m.name} en {path} es una instancia del prefab");
                        Assert.AreEqual($"Assets/Prefabs/Players/{m.name}.prefab", AssetDatabase.GetAssetPath(source));
                    }
                }
                finally
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }
    }
}
