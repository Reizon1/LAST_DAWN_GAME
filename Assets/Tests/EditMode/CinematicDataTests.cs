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
            Assert.Less(e.IndexOf("TerminalInfo"), e.IndexOf("OpenCapsuleAlex"));
            Assert.Less(e.IndexOf("OpenCapsuleAlex"), e.IndexOf("OpenCapsuleEva"), "primero despierta Alex");
        }

        [Test]
        public void Ending_OpensDoor_RevealsExterior_ShowsTitle_AndSaves()
        {
            var t = AssetDatabase.LoadAssetAtPath<TimelineAsset>(CinematicBuilder.EndingPath);
            Assert.GreaterOrEqual(t.GetOutputTracks().OfType<CinemachineTrack>().Single().GetClips().Count(), 4, "mecanismo, siluetas, exterior y panorámica");
            var e = Events(CinematicBuilder.EndingPath).ToList();
            Assert.Less(e.IndexOf("OpenFinalDoor"), e.IndexOf("Silhouettes"));
            Assert.Less(e.IndexOf("Silhouettes"), e.IndexOf("ChapterTitle"));
            Assert.Contains("CompleteLevel", e);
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
                Assert.AreEqual("PuzleCooperativo_S6", trigger.name);
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }
    }
}
