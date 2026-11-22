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
            // El final del Nivel 1 continúa en el Nivel 2: se descargan las dos escenas si quedaron abiertas.
            foreach (var name in new[] { SceneNames.MainMenu, SceneNames.Level2 })
            {
                var scene = SceneManager.GetSceneByName(name);
                if (!scene.IsValid() || !scene.isLoaded) continue;
                var empty = SceneManager.CreateScene("TestEmpty_c" + Time.frameCount + name);
                SceneManager.SetActiveScene(empty);
                yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        [UnityTest]
        public IEnumerator Intro_LocksControl_ThenWakesAlexThenEva_AndReturnsControl()
        {
            SceneManager.LoadScene(SceneNames.Level1);
            yield return null;
            yield return null;
            var intro = GameObject.Find("Cinematica_Despertar").GetComponent<CinematicEvents>();
            var alex = GameObject.Find("Alex").GetComponent<PlayerMotor>();
            var eva = GameObject.Find("Eva").GetComponent<PlayerMotor>();
            Assert.IsTrue(intro.IsPlaying, "empieza con la cinemática");
            Assert.IsFalse(alex.ControlEnabled, "sin control durante la cinemática");
            Assert.IsFalse(alex.transform.Find("Visual").gameObject.activeInHierarchy, "Alex inicia oculto en la cápsula");
            Assert.IsFalse(eva.transform.Find("Visual").gameObject.activeInHierarchy, "Eva inicia oculta en la cápsula");
            yield return new WaitForSeconds(2.7f);
            Assert.IsTrue(alex.transform.Find("Visual").gameObject.activeInHierarchy, "Alex sale primero");
            Assert.IsFalse(eva.transform.Find("Visual").gameObject.activeInHierarchy, "Eva espera su apertura");
            yield return new WaitForSeconds(5.2f);
            Assert.IsFalse(intro.IsPlaying);
            Assert.IsTrue(alex.ControlEnabled, "el control empieza al terminar");
            Assert.IsTrue(eva.ControlEnabled);
            var e = intro.FiredEvents;
            Assert.Less(e.IndexOf("OpenCapsuleAlex"), e.IndexOf("OpenCapsuleEva"));
            Assert.IsTrue(alex.GetComponentInChildren<SpriteRenderer>().enabled, "Alex visible tras despertar");
        }

        [UnityTest]
        public IEnumerator Ending_AfterFinalCoop_OpensTheDoor_Saves_AndContinuesIntoLevel2()
        {
            yield return LoadLevel();
            yield return OpenBlastDoor();
            yield return EscapeThroughBlastDoor();
            var ending = GameObject.Find("Cinematica_Salida").GetComponent<CinematicEvents>();
            Assert.IsTrue(ending.IsPlaying, "empieza la cinemática de apertura");
            Assert.IsFalse(Alex.ControlEnabled, "se interrumpe el control");
            // Se abre la puerta, salen los dos y, sin revelación propia en el Nivel 1, la partida sigue en la ciudad.
            yield return new WaitForSeconds(4.5f);
            Assert.IsTrue(GameObject.Find("PuertaBlindada_Superficie").GetComponent<LastDawn.Environment.BlastDoor>().IsOpen);
            Assert.IsFalse(Object.FindFirstObjectByType<ChapterTitle>().IsShown, "el título del capítulo se ve ya en el Nivel 2");
            var fader = Object.FindFirstObjectByType<ScreenFader>();
            var darkest = 0f;
            for (var t = 0f; t < 10f && SceneManager.GetActiveScene().name != SceneNames.Level2; t += Time.deltaTime)
            {
                if (fader != null) darkest = Mathf.Max(darkest, fader.Alpha);
                yield return null;
            }
            Assert.Greater(darkest, 0.9f, "fundido a negro antes de cambiar de nivel");
            Assert.AreEqual(SceneNames.Level2, SceneManager.GetActiveScene().name, "continúa en el Nivel 2 (no vuelve al menú)");
            Assert.IsTrue(SaveSystem.Load().IsUnlocked(2), "guardado y nivel 2 desbloqueado");
        }
    }
}
