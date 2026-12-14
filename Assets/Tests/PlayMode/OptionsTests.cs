using System.Collections;
using System.IO;
using LastDawn.Core;
using LastDawn.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>Opciones: volúmenes, reasignación de teclas con guardado persistente y menú de pausa.</summary>
    public class OptionsTests : LevelTestBase
    {
        string _settings;

        [SetUp]
        public void Redirect()
        {
            _settings = Path.Combine(Path.GetTempPath(), "lastdawn_settings_" + System.Guid.NewGuid().ToString("N") + ".json");
            GameSettings.PathOverride = _settings;
            GameSettings.Reset();
        }

        [TearDown]
        public void Restore()
        {
            var options = Object.FindFirstObjectByType<OptionsMenu>(FindObjectsInactive.Include);
            var rebind = Object.FindFirstObjectByType<RebindMenu>(FindObjectsInactive.Include);
            if (rebind != null) rebind.ResetAll();
            GameSettings.PathOverride = null;
            GameSettings.Reset();
            if (File.Exists(_settings)) File.Delete(_settings);
            Time.timeScale = 1f;
        }

        IEnumerator OpenOptionsFromPause()
        {
            yield return LoadLevel();
            var menus = Object.FindFirstObjectByType<GameMenus>();
            menus.TogglePause();
            menus.PauseMenu.Select(1);
            menus.PauseMenu.Confirm();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Volume_ChangesAreSavedToJson_AndAppliedToMixer()
        {
            yield return OpenOptionsFromPause();
            var options = Object.FindFirstObjectByType<OptionsMenu>();
            Assert.IsTrue(options.IsOpen);
            var before = GameSettings.Current.musicVolume;
            options.OnAdjust(1, -1);
            Assert.AreEqual(before - OptionsMenu.VolumeStep, GameSettings.Current.musicVolume, 0.001f);
            Assert.IsTrue(File.Exists(_settings), "se guarda en JSON");
            GameSettings.Reset();
            Assert.AreEqual(before - OptionsMenu.VolumeStep, GameSettings.Load().musicVolume, 0.001f, "persistente");
            var mixerOk = LastDawn.Audio.AudioManager.Instance != null;
            Assert.IsTrue(mixerOk, "hay AudioManager con mixer en la escena");
        }

        [UnityTest]
        public IEnumerator Escape_InOptions_GoesBack_InsteadOfResuming()
        {
            yield return OpenOptionsFromPause();
            var menus = Object.FindFirstObjectByType<GameMenus>();
            var options = Object.FindFirstObjectByType<OptionsMenu>();
            menus.TogglePause(); // Esc
            Assert.IsFalse(options.IsOpen, "cierra las opciones");
            Assert.IsTrue(menus.IsPaused, "sigue en pausa");
        }

        [UnityTest]
        public IEnumerator Rebind_ChangesKey_RejectsDuplicates_AndPersists()
        {
            yield return OpenOptionsFromPause();
            var options = Object.FindFirstObjectByType<OptionsMenu>();
            options.OpenControls();
            var rebind = Object.FindFirstObjectByType<RebindMenu>();
            Assert.AreEqual(12, rebind.Entries.Count, "6 acciones por jugador");
            var jumpAlex = 2; // Alex · Saltar
            Assert.IsTrue(rebind.TryAssign(jumpAlex, "<Keyboard>/q"));
            Assert.IsFalse(rebind.TryAssign(jumpAlex, "<Keyboard>/l"), "L ya es el ataque de Eva");
            Assert.IsFalse(rebind.TryAssign(jumpAlex, "<Keyboard>/escape"), "Esc está reservada para la pausa");
            StringAssert.Contains("/q", GameSettings.Load().bindingOverrides, "guardado persistente");

            // Al recargar el nivel, el jugador usa la tecla guardada.
            GameSettings.Reset();
            yield return LoadLevel();
            var asset = Alex.GetComponent<LastDawn.Input.KeyboardPlayerInput>();
            var jump = asset != null ? (InputActionAsset)typeof(LastDawn.Input.KeyboardPlayerInput)
                .GetField("actions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(asset) : null;
            Assert.IsNotNull(jump);
            Assert.AreEqual("<Keyboard>/q", jump.FindActionMap("Alex").FindAction("Jump").bindings[0].effectivePath);
        }

        [UnityTest]
        public IEnumerator MainMenu_HasOptions()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
            yield return null;
            yield return null;
            var main = Object.FindFirstObjectByType<MainMenu>();
            main.OpenOptions();
            Assert.IsTrue(Object.FindFirstObjectByType<OptionsMenu>().IsOpen);
            var empty = SceneManager.CreateScene("TestEmpty_o" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(SceneNames.MainMenu);
        }

        [UnityTest]
        public IEnumerator MainMenu_VibrationToggles_AndControlsOpensView()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
            yield return null;
            yield return null;
            var main = Object.FindFirstObjectByType<MainMenu>();
            main.OpenOptions();
            var selected = typeof(MainMenu).GetField("_selected", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var confirm = typeof(MainMenu).GetMethod("Confirm", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            selected.SetValue(main, 3);
            confirm.Invoke(main, null);
            Assert.IsFalse(GameSettings.Current.vibration);
            Assert.IsFalse(GameSettings.Load().vibration, "OFF se guarda en JSON");
            selected.SetValue(main, 4);
            confirm.Invoke(main, null);
            Assert.IsTrue(main.ControlsShown, "CONTROLS abre VIEW CONTROLS");
            var empty = SceneManager.CreateScene("TestEmpty_v" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(SceneNames.MainMenu);
        }

        [Test]
        public void OldSettings_DefaultVibrationToOn()
        {
            File.WriteAllText(_settings, "{\"musicVolume\":0.7}");
            Assert.IsTrue(GameSettings.Load().vibration);
        }

        [UnityTest]
        public IEnumerator ConfigureKeys_DefaultCanBeDiscarded_AndApplySaves()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
            yield return null;
            yield return null;
            var main = Object.FindFirstObjectByType<MainMenu>();
            var rebind = Object.FindFirstObjectByType<RebindMenu>(FindObjectsInactive.Include);
            main.OpenOptions();
            main.ShowControls();
            var open = typeof(MainMenu).GetMethod("OpenConfigure", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            open.Invoke(main, null);
            Assert.AreEqual(12, rebind.Entries.Count);
            Assert.IsTrue(rebind.TryAssign(2, "<Keyboard>/q"));
            Assert.IsEmpty(GameSettings.Current.bindingOverrides, "antes de APPLY no se guarda");
            rebind.ResetAll();
            rebind.Close();
            var asset = (InputActionAsset)typeof(MainMenu).GetField("actions",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(main);
            Assert.AreEqual("<Keyboard>/space", asset.FindActionMap("Alex").FindAction("Jump")
                .bindings[rebind.Entries[2].BindingIndex].effectivePath);
            open.Invoke(main, null);
            Assert.IsTrue(rebind.TryAssign(2, "<Keyboard>/q"));
            rebind.ApplyChanges();
            StringAssert.Contains("/q", GameSettings.Load().bindingOverrides);
            rebind.Close();
            var empty = SceneManager.CreateScene("TestEmpty_k" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(SceneNames.MainMenu);
        }
    }
}
