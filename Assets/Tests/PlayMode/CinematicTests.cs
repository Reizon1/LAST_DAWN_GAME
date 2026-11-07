using System.Collections;
using System.IO;
using System.Linq;
using LastDawn.Cinematics;
using LastDawn.Core;
using LastDawn.Player;
using LastDawn.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class CinematicTests : LevelTestBase
    {
        string _save;

        [SetUp]
        public void Save()
        {
            _save = Path.Combine(Path.GetTempPath(), "lastdawn_cin_" + System.Guid.NewGuid().ToString("N") + ".json");
            SaveSystem.PathOverride = _save;
        }

        [TearDown]
        public void Restore()
        {
            SaveSystem.PathOverride = null;
            if (File.Exists(_save)) File.Delete(_save);
        }

        [UnityTearDown]
        public IEnumerator UnloadMenu()
        {
            var menu = SceneManager.GetSceneByName(SceneNames.MainMenu);
            if (!menu.IsValid() || !menu.isLoaded) yield break;
            var empty = SceneManager.CreateScene("TestEmpty_c" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(menu);
        }

        [UnityTest]
        public IEnumerator Intro_LocksControl_ThenWakesAlexThenEva_AndReturnsControl()
        {
            SceneManager.LoadScene(SceneNames.Level1);
            yield return null;
            yield return null;
            var intro = GameObject.Find("Cinematica_Despertar").GetComponent<CinematicEvents>();
            var alex = GameObject.Find("Alex").GetComponent<PlayerMotor>();
            Assert.IsTrue(intro.IsPlaying, "empieza con la cinemática");
            Assert.IsFalse(alex.ControlEnabled, "sin control durante la cinemática");
            yield return new WaitForSeconds(13f);
            Assert.IsFalse(intro.IsPlaying);
            Assert.IsTrue(alex.ControlEnabled, "el control empieza al terminar");
            var e = intro.FiredEvents;
            Assert.Less(e.IndexOf("OpenCapsuleAlex"), e.IndexOf("OpenCapsuleEva"));
            Assert.IsTrue(alex.GetComponentInChildren<SpriteRenderer>().enabled, "Alex visible tras despertar");
        }

        [UnityTest]
        public IEnumerator Ending_AfterFinalCoop_RevealsCity_ShowsChapter2_Saves_AndReturnsToMenu()
        {
            yield return LoadLevel();
            Place(Alex, GameObject.Find("PanelElectrico_S6").transform.position.x, 14.05f);
            Place(Eva, GameObject.Find("PalancaApertura_S6").transform.position.x, 14.05f);
            yield return new WaitForSeconds(0.3f);
            AlexIn.interactHeld = EvaIn.interactHeld = true;
            yield return new WaitForSeconds(3.3f);
            AlexIn.interactHeld = EvaIn.interactHeld = false;
            var ending = GameObject.Find("Cinematica_Salida").GetComponent<CinematicEvents>();
            Assert.IsTrue(ending.IsPlaying, "empieza la cinemática de apertura");
            Assert.IsFalse(Alex.ControlEnabled, "se interrumpe el control");
            var title = Object.FindFirstObjectByType<ChapterTitle>();
            yield return new WaitForSeconds(16f);
            Assert.IsTrue(GameObject.Find("PuertaBlindada_Superficie").GetComponent<LastDawn.Environment.SlidingDoor>().IsOpen);
            Assert.IsTrue(title.IsShown);
            Assert.AreEqual("CAPÍTULO 2 — LA CIUDAD MUERTA", title.Shown);
            Assert.IsTrue(SaveSystem.Load().IsUnlocked(2), "guardado y nivel 2 desbloqueado");
            yield return new WaitForSeconds(7f);
            Assert.AreEqual(SceneNames.MainMenu, SceneManager.GetActiveScene().name);
        }
    }
}
