using System.Collections;
using System.IO;
using System.Linq;
using LastDawn.Audio;
using LastDawn.Combat;
using LastDawn.Core;
using LastDawn.UI;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>HUD, pausa, reintento, menú principal y guardado al completar.</summary>
    public class UIFlowTests : LevelTestBase
    {
        string _savePath;

        [SetUp]
        public void RedirectSave()
        {
            _savePath = Path.Combine(Path.GetTempPath(), "lastdawn_ui_" + System.Guid.NewGuid().ToString("N") + ".json");
            SaveSystem.PathOverride = _savePath;
        }

        [TearDown]
        public void RestoreSave()
        {
            SaveSystem.PathOverride = null;
            Time.timeScale = 1f;
            if (File.Exists(_savePath)) File.Delete(_savePath);
        }

        [UnityTearDown]
        public IEnumerator UnloadMenuScene()
        {
            var menu = SceneManager.GetSceneByName(SceneNames.MainMenu);
            if (!menu.IsValid() || !menu.isLoaded) yield break;
            var empty = SceneManager.CreateScene("TestEmpty_m" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(menu);
        }

        [UnityTest]
        public IEnumerator MainMenu_PlaysMusicAndUiSound_WithOneListener()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
            yield return null;
            yield return null;
            Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length);
            Assert.IsNotNull(AudioManager.Instance);
            Assert.AreEqual("music_menu", AudioManager.Instance.CurrentMusic);
            var played = AudioManager.Instance.PlayedCount;
            AudioManager.Play("ui_move");
            yield return null;
            Assert.Greater(AudioManager.Instance.PlayedCount, played, "el efecto de interfaz se reproduce");
        }

        [UnityTest]
        public IEnumerator HealthAndHearts_AreVisibleAndUpdate()
        {
            yield return LoadLevel();
            var bars = Object.FindObjectsByType<HealthBarUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(2, bars.Length);
            foreach (var bar in bars)
            {
                Assert.IsTrue(bar.gameObject.activeInHierarchy, "la barra debe verse en el juego");
                Assert.AreEqual(3, bar.GetComponentsInChildren<UnityEngine.UI.RawImage>()
                    .Count(image => image.name.StartsWith("Heart_")), "tres corazones encima de cada barra");
            }
            Alex.GetComponent<Health>().TakeDamage(new DamageInfo(40f, Team.Enemies, Vector2.zero));
            yield return null;
            Assert.That(Alex.GetComponent<Health>().Normalized, Is.EqualTo(0.6f).Within(0.001f));
            Assert.That(bars.First(bar => bar.name == "HUD_Alex").Shown, Is.EqualTo(0.6f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator Pause_FreezesGame_AndResumeRestores()
        {
            yield return LoadLevel();
            var menus = Object.FindFirstObjectByType<GameMenus>();
            menus.TogglePause();
            Assert.IsTrue(menus.IsPaused);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.AreEqual(4, menus.PauseMenu.Count, "Continuar, Opciones, Reiniciar nivel, Menú principal");
            menus.PauseMenu.Select(0);
            menus.PauseMenu.Confirm();
            Assert.IsFalse(menus.IsPaused);
            Assert.AreEqual(1f, Time.timeScale);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Pause_RestartLevel_ReloadsScene()
        {
            yield return LoadLevel();
            var id = Alex.GetInstanceID();
            var menus = Object.FindFirstObjectByType<GameMenus>();
            menus.TogglePause();
            menus.PauseMenu.Select(2);
            menus.PauseMenu.Confirm();
            yield return null;
            yield return null;
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreNotEqual(id, GameObject.Find("Alex").GetComponent<Health>().GetInstanceID());
        }

        [UnityTest]
        public IEnumerator Death_ShowsRetryScreen_InsteadOfAutoRestart()
        {
            yield return LoadLevel();
            var menus = Object.FindFirstObjectByType<GameMenus>();
            var health = Eva.GetComponent<Health>();
            var lives = Eva.GetComponent<PlayerLives>();
            health.Kill();
            Assert.AreEqual(2, lives.HeartsRemaining);
            Assert.IsFalse(menus.IsRetryShown);
            health.Kill();
            Assert.AreEqual(1, lives.HeartsRemaining);
            health.Kill();
            yield return new WaitForSecondsRealtime(2.5f);
            Assert.IsTrue(menus.IsRetryShown, "aparece la pantalla de reintento");
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(Eva != null, "no se reinicia sola");
            Assert.AreEqual(2, menus.RetryMenu.Count, "Reintentar y Menú principal");
            menus.RetryMenu.Select(0);
            menus.RetryMenu.Confirm();
            yield return null;
            yield return null;
            Assert.AreEqual(100f, GameObject.Find("Eva").GetComponent<Health>().Current, "reinicio completo");
        }

        [UnityTest]
        public IEnumerator Falling_ConsumesOneHeartAndReturnsToStableGround()
        {
            yield return LoadLevel();
            yield return new WaitForSecondsRealtime(0.5f);
            var start = Alex.Body.position;
            Alex.Body.position = start + new Vector2(20f, -12f);
            Physics2D.SyncTransforms();
            Alex.GetComponent<Health>().Kill();
            yield return null;
            Assert.AreEqual(2, Alex.GetComponent<PlayerLives>().HeartsRemaining);
            Assert.IsFalse(Alex.GetComponent<Health>().IsDead);
            Assert.Less(Vector2.Distance(start, Alex.Body.position), 2f,
                "debe volver al último suelo firme, lejos del hueco");
        }

        [UnityTest]
        public IEnumerator Retry_MainMenuOption_LoadsMenu_AndPlayReturnsToLevel()
        {
            yield return LoadLevel();
            var menus = Object.FindFirstObjectByType<GameMenus>();
            var health = Alex.GetComponent<Health>();
            health.Kill();
            health.Kill();
            health.Kill();
            yield return new WaitForSecondsRealtime(2.5f);
            menus.RetryMenu.Select(1);
            menus.RetryMenu.Confirm();
            yield return null;
            yield return null;
            Assert.AreEqual(SceneNames.MainMenu, SceneManager.GetActiveScene().name);
            var main = Object.FindFirstObjectByType<MainMenu>();
            main.ShowControls();
            Assert.IsTrue(main.ControlsShown);
            main.HideControls();
            main.Play();
            yield return null;
            yield return null;
            Assert.AreEqual(SceneNames.Level1, SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator LevelCompletion_SavesJson_AndUnlocksLevel2()
        {
            yield return LoadLevel();
            Object.FindFirstObjectByType<LevelCompletion>().Complete();
            Assert.IsTrue(File.Exists(_savePath));
            Assert.IsTrue(SaveSystem.Load().IsUnlocked(2));
        }
    }
}
