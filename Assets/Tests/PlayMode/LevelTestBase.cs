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
    /// <summary>Utilidades para pruebas sobre la escena real del nivel con entrada simulada.</summary>
    public abstract class LevelTestBase
    {
        protected PlayerMotor Alex, Eva;
        protected ScriptedPlayerInput AlexIn, EvaIn;

        [SetUp]
        public void IsolateSave()
        {
            if (LastDawn.Core.SaveSystem.PathOverride == null)
                LastDawn.Core.SaveSystem.PathOverride = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "lastdawn_it.json");
        }

        /// <summary>Escena que cargan las pruebas (el Nivel 2 la sustituye).</summary>
        protected virtual string SceneName => "Nivel1_Bunker";

        /// <summary>Termina las cinemáticas propias de la escena (el Nivel 2 añade las suyas).</summary>
        protected virtual void SkipSceneCinematics() { }

        protected IEnumerator LoadLevel()
        {
            SceneManager.LoadScene(SceneName);
            yield return null;
            yield return null;
            Alex = GameObject.Find("Alex").GetComponent<PlayerMotor>();
            Eva = GameObject.Find("Eva").GetComponent<PlayerMotor>();
            AlexIn = Scripted(Alex);
            EvaIn = Scripted(Eva);
            // La cinemática del despertar bloquea el control; en las pruebas se termina al instante.
            foreach (var c in Object.FindObjectsByType<LastDawn.Cinematics.CinematicEvents>(FindObjectsSortMode.None))
                if (c.IsPlaying) c.FinishImmediatelyForTests();
            SkipSceneCinematics();
            yield return new WaitForFixedUpdate();
        }

        protected static ScriptedPlayerInput Scripted(PlayerMotor m)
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
            Time.timeScale = 1f;
            var level = SceneManager.GetSceneByName(SceneName);
            if (!level.IsValid() || !level.isLoaded) yield break;
            var empty = SceneManager.CreateScene("TestEmpty_" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(level);
        }

        /// <summary>Avanza a los dos hacia la derecha saltando cuando se atascan. Devuelve cuando ambos superan x.</summary>
        protected IEnumerator WalkBothTo(float targetX, float timeout)
        {
            var stuckA = 0f;
            var stuckE = 0f;
            for (var t = 0f; t < timeout; t += Time.deltaTime)
            {
                if (Alex.transform.position.x >= targetX && Eva.transform.position.x >= targetX) break;
                AlexIn.move = Alex.transform.position.x < targetX ? 1f : 0f;
                EvaIn.move = Eva.transform.position.x < targetX ? 1f : 0f;
                stuckA = AlexIn.move > 0f && Alex.HorizontalSpeed < 0.5f ? stuckA + Time.deltaTime : 0f;
                stuckE = EvaIn.move > 0f && Eva.HorizontalSpeed < 0.5f ? stuckE + Time.deltaTime : 0f;
                if (stuckA > 0.15f) { AlexIn.PressJump(); stuckA = 0f; }
                if (stuckE > 0.15f) { EvaIn.PressJump(); stuckE = 0f; }
                yield return null;
            }
            AlexIn.move = 0f;
            EvaIn.move = 0f;
        }

        protected static IEnumerator HoldCoop(ScriptedPlayerInput a, ScriptedPlayerInput b, float seconds)
        {
            a.interactHeld = b.interactHeld = true;
            yield return new WaitForSeconds(seconds);
            a.interactHeld = b.interactHeld = false;
        }

        /// <summary>Puzle del contrapeso de la sección 6.</summary>
        protected static LastDawn.Interaction.CounterweightPuzzle S6Puzzle =>
            Object.FindFirstObjectByType<LastDawn.Interaction.CounterweightPuzzle>();

        /// <summary>Eva a la placa, Alex mantiene la palanca hasta que la puerta blindada queda abierta.</summary>
        protected IEnumerator OpenBlastDoor(float timeout = 15f)
        {
            var p = S6Puzzle;
            var floor = p.Plate.position.y + 0.05f;
            Place(Eva, p.Plate.position.x, floor);
            Place(Alex, p.Lever.transform.position.x, floor);
            yield return new WaitForSeconds(0.2f);
            AlexIn.interactHeld = true;
            for (var t = 0f; t < timeout && p.State != LastDawn.Interaction.CounterweightState.DoorOpen; t += Time.deltaTime) yield return null;
            AlexIn.interactHeld = false;
        }

        /// <summary>Los dos caminan hacia la puerta abierta hasta atravesarla (puzle completado).</summary>
        protected IEnumerator EscapeThroughBlastDoor(float timeout = 10f)
        {
            var p = S6Puzzle;
            AlexIn.move = EvaIn.move = 1f;
            for (var t = 0f; t < timeout && !p.IsComplete; t += Time.deltaTime) yield return null;
            AlexIn.move = EvaIn.move = 0f;
        }

        protected static bool GapAhead(PlayerMotor m)
        {
            var origin = (Vector2)m.transform.position + new Vector2(0.9f * m.Facing, 0.5f);
            return Physics2D.Raycast(origin, Vector2.down, 1.5f, Layer.Mask(Layer.Ground)).collider == null;
        }

        /// <summary>Como WalkBothTo, pero también salta al llegar al borde de un hueco.</summary>
        protected IEnumerator RunBothTo(float targetX, float timeout)
        {
            var stuck = new float[2];
            var motors = new[] { Alex, Eva };
            var inputs = new[] { AlexIn, EvaIn };
            for (var t = 0f; t < timeout; t += Time.deltaTime)
            {
                if (Alex.transform.position.x >= targetX && Eva.transform.position.x >= targetX) break;
                if (Alex.GetComponent<Health>().IsDead || Eva.GetComponent<Health>().IsDead) break;
                for (var i = 0; i < 2; i++)
                {
                    var m = motors[i];
                    inputs[i].move = m.transform.position.x < targetX ? 1f : 0f;
                    stuck[i] = inputs[i].move > 0f && m.HorizontalSpeed < 0.5f ? stuck[i] + Time.deltaTime : 0f;
                    if (m.IsGrounded && (GapAhead(m) || stuck[i] > 0.15f)) { inputs[i].PressJump(); stuck[i] = 0f; }
                }
                yield return null;
            }
            AlexIn.move = EvaIn.move = 0f;
        }
    }
}
