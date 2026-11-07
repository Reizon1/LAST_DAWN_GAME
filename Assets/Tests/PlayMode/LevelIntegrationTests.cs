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
        public IEnumerator Section1_PracticeTerminal_ShowsMessageOnInteract()
        {
            yield return LoadLevel();
            var terminal = Object.FindFirstObjectByType<LastDawn.Interaction.TerminalMessage>();
            Place(Alex, terminal.transform.position.x);
            yield return new WaitForSeconds(0.2f);
            AlexIn.PressInteract();
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(1, terminal.TimesRead);
            Assert.IsTrue(LastDawn.UI.ScreenMessage.IsVisible);
            StringAssert.Contains("10 años", LastDawn.UI.ScreenMessage.LastMessage);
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

        [UnityTest]
        public IEnumerator Route_Section1ToSection4Gate_IsWalkableByBoth()
        {
            yield return LoadLevel();
            foreach (var e in Object.FindObjectsByType<Encounter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                e.gameObject.SetActive(false); // solo se prueba el recorrido
            var gateX = GameObject.Find("CompuertaBlindada_S4").transform.position.x;
            yield return WalkBothTo(gateX - 3f, 60f);
            Assert.GreaterOrEqual(Alex.transform.position.x, gateX - 3.2f, "Alex llega a la compuerta");
            Assert.GreaterOrEqual(Eva.transform.position.x, gateX - 3.2f, "Eva llega a la compuerta");
            Assert.IsFalse(Alex.GetComponent<Health>().IsDead || Eva.GetComponent<Health>().IsDead);
        }

        static IEnumerator HoldCoop(ScriptedPlayerInput a, ScriptedPlayerInput b, float seconds)
        {
            a.interactHeld = b.interactHeld = true;
            yield return new WaitForSeconds(seconds);
            a.interactHeld = b.interactHeld = false;
        }

        static bool GapAhead(PlayerMotor m)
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

        [UnityTest]
        public IEnumerator Section5_Collapse_CanBeCrossedByBoth()
        {
            yield return LoadLevel();
            var s5Start = GameObject.Find("CompuertaBlindada_S4").transform.position.x + 3f;
            LastDawn.Core.LevelFlow.Instance.RestartAction = () => { };
            var deaths = new System.Text.StringBuilder();
            System.Action<PlayerDeath> onDeath = d => deaths.Append($"{d.name} muere en x={d.transform.position.x:F2} y={d.transform.position.y:F2}; ");
            PlayerDeath.AnyPlayerDied += onDeath;
            PlaceBoth(s5Start);
            var target = s5Start + 72f;
            yield return RunBothTo(target, 60f);
            PlayerDeath.AnyPlayerDied -= onDeath;
            Assert.AreEqual("", deaths.ToString());
            var ah = Alex.GetComponent<Health>();
            var eh = Eva.GetComponent<Health>();
            Assert.IsFalse(ah.IsDead || eh.IsDead, $"nadie muere (Alex {ah.Current}, Eva {eh.Current}; x {Alex.transform.position.x:F1}/{Eva.transform.position.x:F1})");
            Assert.GreaterOrEqual(Alex.transform.position.x, target - 0.5f);
            Assert.GreaterOrEqual(Eva.transform.position.x, target - 0.5f);
            Assert.IsTrue(Object.FindFirstObjectByType<LastDawn.Hazards.CollapseAlarm>().Triggered, "aviso de integridad estructural");
        }

        [UnityTest]
        public IEnumerator Section4_CoopPuzzle_OpensGate_AndFixedCameraFrames()
        {
            yield return LoadLevel();
            var panel = GameObject.Find("PanelElectrico_S4").transform.position.x;
            var lever = GameObject.Find("PalancaMecanica_S4").transform.position.x;
            var gate = GameObject.Find("CompuertaBlindada_S4").GetComponent<LastDawn.Environment.SlidingDoor>();
            var zone = GameObject.Find("ZonaCamara_S4").GetComponent<LastDawn.CameraSystem.CameraZone>();
            Place(Alex, panel);
            Place(Eva, lever);
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(zone.IsActive, "encuadre fijo con los dos en el puzle");
            yield return HoldCoop(AlexIn, EvaIn, 1.5f);
            Assert.IsFalse(gate.IsOpen || gate.IsOpening, "soltar antes de 3 s no abre");
            yield return HoldCoop(AlexIn, EvaIn, 3.3f);
            for (var t = 0f; t < 5f && !gate.IsOpen; t += Time.deltaTime) yield return null;
            Assert.IsTrue(gate.IsOpen);
            yield return WalkBothTo(gate.transform.position.x + 3f, 10f);
            Assert.Greater(Alex.transform.position.x, gate.transform.position.x, "se puede cruzar la compuerta");
        }

        [UnityTest]
        public IEnumerator Section6_ElevatorCarriesBoth_ThenCoopOpensBlastDoor()
        {
            yield return LoadLevel();
            var cabin = Object.FindFirstObjectByType<LastDawn.Environment.ElevatorCabin>();
            var cx = cabin.transform.position.x;
            Place(Alex, cx + 1.5f, 0.1f);
            Place(Eva, cx + 3.5f, 0.1f);
            for (var t = 0f; t < 15f && cabin.State != LastDawn.Environment.ElevatorState.Arrived; t += Time.deltaTime) yield return null;
            Assert.AreEqual(LastDawn.Environment.ElevatorState.Arrived, cabin.State);
            Assert.Greater(Alex.transform.position.y, 13.5f);
            Assert.Greater(Eva.transform.position.y, 13.5f);

            var panel = GameObject.Find("PanelElectrico_S6").transform.position.x;
            var lever = GameObject.Find("PalancaApertura_S6").transform.position.x;
            yield return WalkBothTo(panel, 8f);
            Place(Alex, panel, 14.05f);
            Place(Eva, lever, 14.05f);
            yield return new WaitForSeconds(0.3f);
            var door = GameObject.Find("PuertaBlindada_Superficie").GetComponent<LastDawn.Environment.SlidingDoor>();
            yield return HoldCoop(AlexIn, EvaIn, 3.3f);
            for (var t = 0f; t < 5f && !(door.IsOpen || door.IsOpening); t += Time.deltaTime) yield return null;
            Assert.IsTrue(door.IsOpen || door.IsOpening, "la puerta blindada se abre");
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
