using System.Collections;
using System.Linq;
using LastDawn.Combat;
using LastDawn.Enemies;
using LastDawn.Input;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>Pruebas sobre la escena real del nivel con entrada simulada.</summary>
    public class LevelIntegrationTests
    {
        protected PlayerMotor Alex, Eva;
        protected ScriptedPlayerInput AlexIn, EvaIn;

        protected IEnumerator LoadLevel()
        {
            SceneManager.LoadScene("Nivel1_Bunker");
            yield return null;
            yield return null;
            Alex = GameObject.Find("Alex").GetComponent<PlayerMotor>();
            Eva = GameObject.Find("Eva").GetComponent<PlayerMotor>();
            AlexIn = Scripted(Alex);
            EvaIn = Scripted(Eva);
            yield return new WaitForFixedUpdate();
        }

        static ScriptedPlayerInput Scripted(PlayerMotor m)
        {
            var s = m.gameObject.AddComponent<ScriptedPlayerInput>();
            m.SetInputSource(s);
            foreach (var u in m.GetComponents<MonoBehaviour>().OfType<IInputSourceUser>()) u.SetInputSource(s);
            return s;
        }

        protected void PlaceBoth(float x)
        {
            Place(Alex, x);
            Place(Eva, x + 1.5f);
        }

        protected static void Place(PlayerMotor m, float x, float y = 0.05f)
        {
            m.SetHorizontalLimits(float.NegativeInfinity, float.PositiveInfinity);
            m.Body.position = new Vector2(x, y);
            m.transform.position = new Vector3(x, y, 0f);
            m.Body.linearVelocity = Vector2.zero;
        }

        [UnityTearDown]
        public IEnumerator UnloadLevel()
        {
            var level = SceneManager.GetSceneByName("Nivel1_Bunker");
            if (!level.IsValid() || !level.isLoaded) yield break;
            var empty = SceneManager.CreateScene("TestEmpty_" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(level);
        }

        [UnityTest]
        public IEnumerator Section3_FirstEncounter_CanBeClearedByBothPlayers()
        {
            yield return LoadLevel();
            var encounter = Object.FindObjectsByType<Encounter>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .OrderBy(e => e.transform.position.x).First();
            Assert.IsFalse(encounter.Activated, "no aparecen hasta cruzar el disparador");

            PlaceBoth(encounter.transform.position.x - 4f);
            AlexIn.move = 1f;
            EvaIn.move = 1f;
            for (var t = 0f; t < 3f && !encounter.Activated; t += Time.deltaTime) yield return null;
            Assert.IsTrue(encounter.Activated);
            AlexIn.move = 0f;
            EvaIn.move = 0f;

            // Alex dispara desde atrás; Eva avanza cortando.
            var alexHealth = Alex.GetComponent<Health>();
            var evaHealth = Eva.GetComponent<Health>();
            for (var t = 0f; t < 15f && !encounter.Cleared; t += Time.deltaTime)
            {
                AlexIn.PressAttack();
                var nearest = encounter.Enemies.Where(e => e != null && !e.Health.IsDead)
                    .OrderBy(e => Mathf.Abs(e.transform.position.x - Eva.transform.position.x)).FirstOrDefault();
                var gap = nearest != null ? nearest.transform.position.x - Eva.transform.position.x : 0f;
                EvaIn.move = gap > 1.2f ? 1f : 0f;
                if (nearest != null && Mathf.Abs(gap) <= 1.6f) EvaIn.PressAttack();
                Assert.IsFalse(alexHealth.IsDead || evaHealth.IsDead, "nadie muere en el primer encuentro");
                yield return null;
            }
            var diag = string.Join(" | ", encounter.Enemies.Where(e => e != null)
                .Select(e => $"x={e.transform.position.x:F1} y={e.transform.position.y:F1} {e.State} hp={e.Health.Current}"));
            Assert.IsTrue(encounter.Cleared,
                $"las ratas mueren. Alex x={Alex.transform.position.x:F1} f={Alex.Facing} hp={alexHealth.Current}, Eva x={Eva.transform.position.x:F1} f={Eva.Facing} hp={evaHealth.Current}, cam={Camera.main.transform.position.x:F1}; {diag}");
        }
    }
}
