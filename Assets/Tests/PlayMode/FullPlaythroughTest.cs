using System.Collections;
using System.IO;
using System.Linq;
using LastDawn.Cinematics;
using LastDawn.Combat;
using LastDawn.Core;
using LastDawn.Enemies;
using LastDawn.Environment;
using LastDawn.Input;
using LastDawn.Player;
using LastDawn.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>
    /// Pasada completa del nivel 1 con los dos jugadores controlados por un bot (entrada simulada, sin teletransportes):
    /// despertar → terminal → pasillos → combates → puzle S4 → colapso → ascensor → puzle S6 → cinemática final → guardado.
    /// </summary>
    public class FullPlaythroughTest : LevelTestBase
    {
        string _save;
        string _failure;

        [SetUp]
        public void Save()
        {
            _save = Path.Combine(Path.GetTempPath(), "lastdawn_full_" + System.Guid.NewGuid().ToString("N") + ".json");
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
            var empty = SceneManager.CreateScene("TestEmpty_f" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(menu);
        }

        bool Dead => Alex == null || Eva == null || Alex.GetComponent<Health>().IsDead || Eva.GetComponent<Health>().IsDead;

        string Where() => Alex == null ? "escena recargada" :
            $"Alex x={Alex.transform.position.x:F1},y={Alex.transform.position.y:F1} hp={Alex.GetComponent<Health>().Current}; " +
            $"Eva x={Eva.transform.position.x:F1},y={Eva.transform.position.y:F1} hp={Eva.GetComponent<Health>().Current}";

        static EnemyBrain NearestEnemy(PlayerMotor p, float range) =>
            Object.FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)
                .Where(e => !e.Health.IsDead && Mathf.Abs(e.transform.position.y - p.transform.position.y) < 1.5f)
                .Where(e => Mathf.Abs(e.transform.position.x - p.transform.position.x) <= range)
                .OrderBy(e => Mathf.Abs(e.transform.position.x - p.transform.position.x)).FirstOrDefault();

        /// <summary>Lleva a cada jugador a su x objetivo, saltando huecos y obstáculos y combatiendo por el camino.</summary>
        IEnumerator Travel(float alexX, float evaX, float timeout, string stage)
        {
            var motors = new[] { Alex, Eva };
            var inputs = new[] { AlexIn, EvaIn };
            var targets = new[] { alexX, evaX };
            var stuck = new float[2];
            for (var t = 0f; t < timeout; t += Time.deltaTime)
            {
                if (Dead) { _failure = $"{stage}: alguien murió ({Where()})"; yield break; }
                var done = true;
                for (var i = 0; i < 2; i++)
                {
                    var m = motors[i];
                    var dx = targets[i] - m.transform.position.x;
                    var move = Mathf.Abs(dx) > 0.25f ? Mathf.Sign(dx) : 0f;
                    if (move != 0f) done = false;

                    var enemy = NearestEnemy(m, i == 0 ? 9f : 4f);
                    if (enemy != null)
                    {
                        var gap = enemy.transform.position.x - m.transform.position.x;
                        if (i == 0)
                        {
                            // Alex: se detiene a distancia y dispara mirando al enemigo.
                            if (Mathf.Sign(gap) != m.Facing) move = Mathf.Sign(gap);
                            else if (Mathf.Abs(gap) < 7f) { move = 0f; inputs[i].crouchHeld = true; inputs[i].PressAttack(); }
                        }
                        else
                        {
                            move = Mathf.Abs(gap) > 1.1f ? Mathf.Sign(gap) : 0f;
                            if (Mathf.Abs(gap) <= 1.6f && Mathf.Sign(gap) == m.Facing) inputs[i].PressAttack();
                            else if (Mathf.Abs(gap) <= 1.6f) move = Mathf.Sign(gap) * 0.2f;
                        }
                        done = false;
                    }

                    if (i == 0 && enemy == null) inputs[i].crouchHeld = false;
                    inputs[i].move = move;
                    stuck[i] = move != 0f && m.HorizontalSpeed < 0.5f && m.ControlEnabled ? stuck[i] + Time.deltaTime : 0f;
                    var gapAhead = move > 0f && GapAhead(m);
                    if (m.IsGrounded && (gapAhead || stuck[i] > 0.15f)) { inputs[i].PressJump(); stuck[i] = 0f; }
                }
                if (done) { AlexIn.move = EvaIn.move = 0f; yield break; }
                yield return null;
            }
            AlexIn.move = EvaIn.move = 0f;
            _failure = $"{stage}: tiempo agotado ({Where()})";
        }

        IEnumerator Hold(float seconds)
        {
            AlexIn.interactHeld = EvaIn.interactHeld = true;
            yield return new WaitForSeconds(seconds);
            AlexIn.interactHeld = EvaIn.interactHeld = false;
        }

        [UnityTest]
        [Timeout(400000)]
        public IEnumerator Level1_CanBeCompletedFromStartToFinish_ByTwoPlayers()
        {
            SceneManager.LoadScene(SceneNames.Level1);
            yield return null;
            yield return null;
            Alex = GameObject.Find("Alex").GetComponent<PlayerMotor>();
            Eva = GameObject.Find("Eva").GetComponent<PlayerMotor>();
            AlexIn = Scripted(Alex);
            EvaIn = Scripted(Eva);

            // 1. Despertar: la cinemática se ve entera.
            var intro = GameObject.Find("Cinematica_Despertar").GetComponent<CinematicEvents>();
            for (var t = 0f; t < 20f && intro.IsPlaying; t += Time.deltaTime) yield return null;
            Assert.IsFalse(intro.IsPlaying, "termina la cinemática inicial");
            Assert.IsTrue(Alex.ControlEnabled && Eva.ControlEnabled);

            // 2. Terminal de práctica.
            var terminal = Object.FindFirstObjectByType<LastDawn.Interaction.TerminalMessage>();
            yield return Travel(terminal.transform.position.x, terminal.transform.position.x + 2f, 15f, "terminal");
            Assert.IsNull(_failure, _failure);
            AlexIn.PressInteract();
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1, terminal.TimesRead, "interactuar con la terminal");

            // 3. Secciones 2 y 3: pasillos y los tres encuentros.
            var panelS4 = GameObject.Find("PanelElectrico_S4").transform.position.x;
            var leverS4 = GameObject.Find("PalancaMecanica_S4").transform.position.x;
            yield return Travel(panelS4, leverS4, 150f, "secciones 2-3");
            Assert.IsNull(_failure, _failure);
            Assert.IsTrue(Object.FindObjectsByType<Encounter>(FindObjectsInactive.Include, FindObjectsSortMode.None).All(e => e.Activated),
                "se han atravesado los tres encuentros");

            // 4. Puzle cooperativo de la sección 4.
            var gate = GameObject.Find("CompuertaBlindada_S4").GetComponent<SlidingDoor>();
            yield return Hold(3.4f);
            for (var t = 0f; t < 6f && !gate.IsOpen; t += Time.deltaTime) yield return null;
            Assert.IsTrue(gate.IsOpen, "la compuerta se abre");

            // 5. Colapso del búnker hasta el ascensor.
            var cabin = Object.FindFirstObjectByType<ElevatorCabin>();
            var cx = cabin.transform.position.x;
            yield return Travel(cx + 1.5f, cx + 4f, 90f, "sección 5");
            Assert.IsNull(_failure, _failure);

            // 6. Ascensor.
            for (var t = 0f; t < 15f && cabin.State != ElevatorState.Arrived; t += Time.deltaTime)
            {
                Assert.IsFalse(Dead, "sin daño en el ascensor");
                yield return null;
            }
            Assert.AreEqual(ElevatorState.Arrived, cabin.State, "el ascensor llega arriba");

            // 7. Puerta blindada: puzle del contrapeso (Eva en la placa, Alex en la palanca) y escape.
            var puzzle = S6Puzzle;
            var plateS6 = puzzle.Plate.position.x;
            var leverS6 = puzzle.Lever.transform.position.x;
            yield return Travel(leverS6, plateS6, 20f, "planta superior");
            Assert.IsNull(_failure, _failure);
            AlexIn.interactHeld = true;
            for (var t = 0f; t < 12f && puzzle.State != LastDawn.Interaction.CounterweightState.DoorOpen; t += Time.deltaTime) yield return null;
            AlexIn.interactHeld = false;
            Assert.AreEqual(LastDawn.Interaction.CounterweightState.DoorOpen, puzzle.State, "la puerta blindada se abre");
            yield return EscapeThroughBlastDoor();
            Assert.IsTrue(puzzle.IsComplete, "los dos atraviesan la puerta");
            var ending = GameObject.Find("Cinematica_Salida").GetComponent<CinematicEvents>();
            Assert.IsTrue(ending.IsPlaying, "cinemática de apertura");

            // 8. Revelación, título, guardado y vuelta al menú.
            var title = Object.FindFirstObjectByType<ChapterTitle>();
            for (var t = 0f; t < 25f && !title.IsShown; t += Time.deltaTime) yield return null;
            Assert.AreEqual("CAPÍTULO 2 — LA CIUDAD MUERTA", title.Shown);
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(SaveSystem.Load().IsCompleted(1), "progreso guardado");
            Assert.IsTrue(SaveSystem.Load().IsUnlocked(2), "nivel 2 desbloqueado");
            for (var t = 0f; t < 10f && SceneManager.GetActiveScene().name != SceneNames.MainMenu; t += Time.deltaTime) yield return null;
            Assert.AreEqual(SceneNames.MainMenu, SceneManager.GetActiveScene().name);
        }
    }
}
