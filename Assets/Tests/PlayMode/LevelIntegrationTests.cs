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
    public class LevelIntegrationTests : LevelTestBase
    {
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

        [UnityTest]
        public IEnumerator Route_Section1ToSection4Gate_IsWalkableByBoth()
        {
            yield return LoadLevel();
            foreach (var e in Object.FindObjectsByType<Encounter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                e.gameObject.SetActive(false); // solo se prueba el recorrido
            var gateX = GameObject.Find("CompuertaBlindada_S4").transform.position.x;
            yield return WalkBothTo(61.5f, 20f);
            Assert.GreaterOrEqual(Alex.transform.position.x, 61f);
            Assert.GreaterOrEqual(Eva.transform.position.x, 61f);
            AlexIn.crouchHeld = EvaIn.crouchHeld = true;
            AlexIn.move = EvaIn.move = 1f;
            for (var t = 0f; t < 7f && (Alex.transform.position.x < 67f || Eva.transform.position.x < 67f);
                 t += Time.deltaTime) yield return null;
            AlexIn.crouchHeld = EvaIn.crouchHeld = false;
            Assert.GreaterOrEqual(Alex.transform.position.x, 67f, "Alex cruza el paso bajo");
            Assert.GreaterOrEqual(Eva.transform.position.x, 67f, "Eva cruza el paso bajo");
            yield return WalkBothTo(gateX - 3f, 40f);
            Assert.GreaterOrEqual(Alex.transform.position.x, gateX - 3.2f, "Alex llega a la compuerta");
            Assert.GreaterOrEqual(Eva.transform.position.x, gateX - 3.2f, "Eva llega a la compuerta");
            Assert.IsFalse(Alex.GetComponent<Health>().IsDead || Eva.GetComponent<Health>().IsDead);
        }

        [UnityTest]
        public IEnumerator Section2_LowOverhang_IsCrossedByCrouchingWithoutClipping()
        {
            yield return LoadLevel();
            Place(Alex, 62f);
            Place(Eva, 60.5f);
            yield return new WaitForFixedUpdate();
            AlexIn.crouchHeld = EvaIn.crouchHeld = true;
            AlexIn.move = EvaIn.move = 1f;
            for (var t = 0f; t < 7f && (Alex.transform.position.x < 67f || Eva.transform.position.x < 67f);
                 t += Time.deltaTime) yield return null;
            AlexIn.move = EvaIn.move = 0f;
            Assert.GreaterOrEqual(Alex.transform.position.x, 67f, "Alex cruza por debajo del bloque");
            Assert.GreaterOrEqual(Eva.transform.position.x, 67f, "Eva cruza por debajo del bloque");
            AlexIn.crouchHeld = EvaIn.crouchHeld = false;
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(Alex.IsCrouching || Eva.IsCrouching, "ambos se levantan fuera del bloque");
        }

        [UnityTest]
        public IEnumerator Section5_FallingBlocks_ActivateAndRemainSolid()
        {
            yield return LoadLevel();
            var s5Start = GameObject.Find("CompuertaBlindada_S4").transform.position.x + 3f;
            LastDawn.Core.LevelFlow.Instance.RestartAction = () => { };
            var deaths = new System.Text.StringBuilder();
            System.Action<PlayerDeath> onDeath = d => deaths.Append($"{d.name} muere en x={d.transform.position.x:F2} y={d.transform.position.y:F2}; ");
            PlayerDeath.AnyPlayerDied += onDeath;
            PlaceBoth(s5Start);
            var target = 207f; // antes del primer abismo; la ruta completa se prueba en FullPlaythroughTest
            yield return RunBothTo(target, 20f);
            var blocks = Object.FindObjectsByType<LastDawn.Hazards.FallingHazard>(FindObjectsSortMode.None);
            for (var t = 0f; t < 4f && !blocks.Any(b => b.State == LastDawn.Hazards.FallingHazardState.Landed);
                 t += Time.deltaTime) yield return null;
            PlayerDeath.AnyPlayerDied -= onDeath;
            Assert.AreEqual("", deaths.ToString());
            var ah = Alex.GetComponent<Health>();
            var eh = Eva.GetComponent<Health>();
            Assert.IsFalse(ah.IsDead || eh.IsDead, $"nadie muere (Alex {ah.Current}, Eva {eh.Current}; x {Alex.transform.position.x:F1}/{Eva.transform.position.x:F1})");
            Assert.GreaterOrEqual(Alex.transform.position.x, target - 0.5f);
            Assert.GreaterOrEqual(Eva.transform.position.x, target - 0.5f);
            Assert.IsTrue(Object.FindFirstObjectByType<LastDawn.Hazards.CollapseAlarm>().Triggered, "aviso de integridad estructural");
            Assert.IsTrue(blocks.Any(b => b.State == LastDawn.Hazards.FallingHazardState.Landed &&
                b.GetComponent<BoxCollider2D>().enabled), "al menos un fragmento cae y queda sólido");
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

            // Salen de la cabina caminando hacia la derecha, hasta la placa de presión.
            yield return WalkBothTo(S6Puzzle.Plate.position.x, 8f);
            Assert.Greater(Alex.transform.position.y, 13.5f);
            var door = GameObject.Find("PuertaBlindada_Superficie").GetComponent<LastDawn.Environment.BlastDoor>();
            yield return OpenBlastDoor();
            Assert.IsTrue(door.IsOpen, "la puerta blindada se abre");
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
