using System.Linq;
using LastDawn.Cinematics;
using LastDawn.EditorTools.Builders;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

namespace LastDawn.Tests.EditMode
{
    public class CinematicDataTests
    {
        static string[] Events(string path) =>
            AssetDatabase.LoadAssetAtPath<TimelineAsset>(path).markerTrack.GetMarkers()
                .OfType<CinematicEventMarker>().OrderBy(m => m.time).Select(m => m.EventName).ToArray();

        [Test]
        public void Intro_UsesCinemachine_AndWakesAlexBeforeEva()
        {
            var t = AssetDatabase.LoadAssetAtPath<TimelineAsset>(CinematicBuilder.IntroPath);
            Assert.IsNotNull(t);
            Assert.IsTrue(t.GetOutputTracks().OfType<CinemachineTrack>().Any(), "pista de Cinemachine");
            var e = Events(CinematicBuilder.IntroPath).ToList();
            Assert.Less(e.IndexOf("Black"), e.IndexOf("FadeFromBlack"), "empieza a oscuras");
            CollectionAssert.DoesNotContain(e, "TerminalInfo", "la introducción comienza sin texto superpuesto");
            Assert.Less(e.IndexOf("OpenCapsuleAlex"), e.IndexOf("OpenCapsuleEva"), "primero despierta Alex");
        }

        [Test]
        public void Ending_OpensDoor_PlayersExit_Saves_AndContinuesIntoLevel2()
        {
            var t = AssetDatabase.LoadAssetAtPath<TimelineAsset>(CinematicBuilder.EndingPath);
            Assert.GreaterOrEqual(t.GetOutputTracks().OfType<CinemachineTrack>().Single().GetClips().Count(), 2, "mecanismo y siluetas en la puerta");
            var e = Events(CinematicBuilder.EndingPath).ToList();
            Assert.Less(e.IndexOf("OpenFinalDoor"), e.IndexOf("Silhouettes"));
            // La ciudad y el título del capítulo se ven al empezar el Nivel 2 (partida continua).
            Assert.Less(e.IndexOf("Silhouettes"), e.IndexOf("CompleteLevel"));
            Assert.Less(e.IndexOf("CompleteLevel"), e.IndexOf(CinematicBuilder.NextLevelEvent));
            Assert.AreEqual("CAPÍTULO 2 — LA CIUDAD MUERTA", LastDawn.UI.ChapterTitle.Text);
        }

        [Test]
        public void Scene_IntroPlaysOnLoad_EndingWaitsForFinalCoop()
        {
            var scene = EditorSceneManager.OpenScene(LevelBuilder.ScenePath, OpenSceneMode.Additive);
            try
            {
                var directors = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<PlayableDirector>(true)).ToList();
                Assert.IsTrue(directors.Single(d => d.name == "Cinematica_Despertar").playOnAwake);
                Assert.IsFalse(directors.Single(d => d.name == "Cinematica_Salida").playOnAwake);
                var trigger = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<PlayDirectorOnCoopComplete>(true)).Single();
                Assert.AreEqual("PuzleContrapeso_S6", trigger.name);
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }
    }
}
