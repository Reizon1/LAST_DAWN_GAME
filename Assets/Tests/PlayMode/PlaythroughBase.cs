using System.Collections;
using System.IO;
using System.Linq;
using LastDawn.Cinematics;
using LastDawn.Combat;
using LastDawn.Core;
using LastDawn.Enemies;
using LastDawn.Environment;
using LastDawn.Input;
using LastDawn.Interaction;
using LastDawn.Player;
using LastDawn.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>
    /// Bot de las pasadas completas: los dos protagonistas con entrada simulada y sin teletransportes, combatiendo por el
    /// camino (Alex dispara a distancia, agachado si el enemigo es bajo; Eva se acerca y corta, saltando si es un Bat).
    /// Contiene el recorrido del Nivel 1 y el del Nivel 2, que se usan por separado y encadenados.
    /// </summary>
    public abstract class PlaythroughBase : LevelTestBase
    {
        string _save;
        protected string Failure;

        [SetUp]
        public void IsolatedSave()
        {
            Failure = null;
            _save = Path.Combine(Path.GetTempPath(), "lastdawn_full_" + System.Guid.NewGuid().ToString("N") + ".json");
            SaveSystem.PathOverride = _save;
        }

        [TearDown]
        public void RestoreSave()
        {
            SaveSystem.PathOverride = null;
            if (File.Exists(_save)) File.Delete(_save);
        }

        /// <summary>Descarga cualquier escena del juego que haya quedado abierta (menú, Nivel 1 o Nivel 2).</summary>
        [UnityTearDown]
        public IEnumerator UnloadGameScenes()
        {
            foreach (var name in new[] { SceneNames.MainMenu, SceneNames.Level1, SceneNames.Level2 })
            {
                var scene = SceneManager.GetSceneByName(name);
                if (!scene.IsValid() || !scene.isLoaded) continue;
                var empty = SceneManager.CreateScene("TestEmpty_p" + Time.frameCount + name);
                SceneManager.SetActiveScene(empty);
                yield return SceneManager.UnloadSceneAsync(scene);
            }
        }

        protected bool Dead => Alex == null || Eva == null || Alex.GetComponent<Health>().IsDead || Eva.GetComponent<Health>().IsDead;

        protected string Where() => Alex == null ? "escena recargada" :
            $"Alex x={Alex.transform.position.x:F1},y={Alex.transform.position.y:F1} hp={Alex.GetComponent<Health>().Current}; " +
            $"Eva x={Eva.transform.position.x:F1},y={Eva.transform.position.y:F1} hp={Eva.GetComponent<Health>().Current}";

        /// <summary>Toma los protagonistas de la escena activa y les pone entrada simulada.</summary>
        protected void TakeControl()
        {
            Alex = GameObject.Find("Alex").GetComponent<PlayerMotor>();
            Eva = GameObject.Find("Eva").GetComponent<PlayerMotor>();
            AlexIn = Scripted(Alex);
            EvaIn = Scripted(Eva);
        }

        /// <summary>Enemigo vivo más cercano: Slime/rata/cucaracha (EnemyBrain), Bat despierto o Alfa en combate.</summary>
        protected static Transform NearestEnemy(PlayerMotor p, float range, float maxDy)
        {
            var px = p.transform.position.x;
            var py = p.transform.position.y;
            bool Level(Transform t) => Mathf.Abs(t.position.y - py) < 1.5f;
            // Los enemigos de suelo y Alfa, a la misma altura (como en el Nivel 1); los Bat, también por encima (maxDy).
            var ground = Object.FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)
                .Where(e => !e.Health.IsDead).Select(e => e.transform).Where(Level);
            var bats = Object.FindObjectsByType<BatBrain>(FindObjectsSortMode.None)
                .Where(b => b.State != BatState.Dead && b.State != BatState.Hanging).Select(b => b.transform)
                .Where(t => t.position.y - py < maxDy && py - t.position.y < 1.5f);
            var alpha = Object.FindObjectsByType<AlphaBoss>(FindObjectsSortMode.None)
                .Where(a => a.FightStarted && a.State != AlphaState.Dead).Select(a => a.transform).Where(Level);
            return ground.Concat(bats).Concat(alpha)
                .Where(t => Mathf.Abs(t.position.x - px) <= range)
                .OrderBy(t => Mathf.Abs(t.position.x - px)).FirstOrDefault();
        }

        /// <summary>Lleva a cada jugador a su x objetivo, saltando huecos y obstáculos y combatiendo por el camino.</summary>
        protected IEnumerator Travel(float alexX, float evaX, float timeout, string stage, bool jumpGaps = true)
        {
            var started = Time.time;
            var motors = new[] { Alex, Eva };
            var inputs = new[] { AlexIn, EvaIn };
            var targets = new[] { alexX, evaX };
            var stuck = new float[2];
            for (var t = 0f; t < timeout; t += Time.deltaTime)
            {
                if (Dead) { Failure = $"{stage}: alguien murió ({Where()})"; yield break; }
                var done = true;
                for (var i = 0; i < 2; i++)
                {
                    var m = motors[i];
                    var dx = targets[i] - m.transform.position.x;
                    var move = Mathf.Abs(dx) > 0.25f ? Mathf.Sign(dx) : 0f;
                    if (move != 0f) done = false;

                    // Alex solo apunta a lo que está a su altura (los Bat, cuando bajan en picado); Eva también a lo que
                    // tiene encima (los Bat que planean: salta y corta).
                    var enemy = NearestEnemy(m, i == 0 ? 9f : 4f, i == 0 ? 1.5f : 3.6f);
                    if (enemy != null)
                    {
                        var gap = enemy.position.x - m.transform.position.x;
                        var above = enemy.position.y - m.transform.position.y;
                        if (i == 0)
                        {
                            // Alex: se detiene a distancia y dispara mirando al enemigo.
                            if (Mathf.Sign(gap) != m.Facing) move = Mathf.Sign(gap);
                            else if (Mathf.Abs(gap) < 7f) { move = 0f; inputs[i].crouchHeld = above < 0.5f; inputs[i].PressAttack(); }
                        }
                        else
                        {
                            move = Mathf.Abs(gap) > 1.1f ? Mathf.Sign(gap) : 0f;
                            if (Mathf.Abs(gap) <= 1.6f && Mathf.Sign(gap) == m.Facing)
                            {
                                if (above > 1.5f && m.IsGrounded) inputs[i].PressJump();
                                inputs[i].PressAttack();
                            }
                            else if (Mathf.Abs(gap) <= 1.6f) move = Mathf.Sign(gap) * 0.2f;
                        }
                        done = false;
                    }

                    // Persiguiendo a un enemigo no se camina hacia un hueco (un Bat puede volar sobre un abismo).
                    if (enemy != null && move != 0f && m.IsGrounded && GapToward(m, Mathf.Sign(move))) move = 0f;
                    if (enemy == null) inputs[i].crouchHeld = move != 0f && LowOverhangAhead(m, Mathf.Sign(move));
                    inputs[i].move = move;
                    stuck[i] = move != 0f && m.HorizontalSpeed < 0.5f && m.ControlEnabled ? stuck[i] + Time.deltaTime : 0f;
                    var gapAhead = jumpGaps && move > 0f && GapAhead(m);
                    var obstacleAhead = move != 0f && JumpableObstacleAhead(m, Mathf.Sign(move));
                    // Antes de saltar un hueco, si hay un Bat despierto cerca, se espera en el borde y se le hace frente.
                    if (gapAhead && BatNear(m, 4.5f)) { move = 0f; gapAhead = false; done = false; }
                    if (m.IsGrounded && (gapAhead || obstacleAhead || stuck[i] > 0.15f))
                    { inputs[i].PressJump(); stuck[i] = 0f; }
                }
                if (done)
                {
                    AlexIn.move = EvaIn.move = 0f;
                    Debug.Log($"[Pasada] {stage}: {Time.time - started:F1} s");
                    yield break;
                }
                yield return null;
            }
            AlexIn.move = EvaIn.move = 0f;
            Failure = $"{stage}: tiempo agotado ({Where()})";
        }

        static bool GapToward(PlayerMotor m, float dir)
        {
            var origin = (Vector2)m.transform.position + new Vector2(0.9f * dir, 0.5f);
            // Solo cuenta como hueco una caída de más de 3 u (abismos), no bajar de un coche o de un escalón.
            return Physics2D.Raycast(origin, Vector2.down, 3.5f, Layer.Mask(Layer.Ground)).collider == null;
        }

        static bool JumpableObstacleAhead(PlayerMotor m, float dir)
        {
            var feet = (Vector2)m.transform.position;
            var mask = Layer.Mask(Layer.Ground);
            var low = Physics2D.Raycast(feet + Vector2.up * 0.35f, Vector2.right * dir, 0.9f, mask);
            if (low.collider == null) return false;
            var high = Physics2D.Raycast(feet + Vector2.up * (m.Config.jumpHeight - 0.25f),
                Vector2.right * dir, 0.9f, mask);
            return high.collider == null;
        }

        static bool LowOverhangAhead(PlayerMotor m, float dir)
        {
            var feet = (Vector2)m.transform.position;
            var mask = Layer.Mask(Layer.Ground);
            var head = Physics2D.Raycast(feet + Vector2.up * (m.Config.standingHeight - 0.2f),
                Vector2.right * dir, 0.9f, mask);
            if (head.collider == null) return false;
            var passage = Physics2D.Raycast(feet + Vector2.up * (m.Config.crouchHeight - 0.1f),
                Vector2.right * dir, 0.9f, mask);
            return passage.collider == null;
        }

        static bool BatNear(PlayerMotor m, float distance) =>
            Object.FindObjectsByType<BatBrain>(FindObjectsSortMode.None).Any(b =>
                b.State != BatState.Dead && b.State != BatState.Hanging &&
                Vector2.Distance(b.transform.position, m.transform.position) <= distance);

        protected IEnumerator Hold(float seconds)
        {
            AlexIn.interactHeld = EvaIn.interactHeld = true;
            yield return new WaitForSeconds(seconds);
            AlexIn.interactHeld = EvaIn.interactHeld = false;
        }

        protected static IEnumerator WaitWhile(System.Func<bool> condition, float timeout)
        {
            for (var t = 0f; t < timeout && condition(); t += Time.deltaTime) yield return null;
        }

        /// <summary>
        /// Salto de plataforma a plataforma sin teletransporte: camina hasta el borde de despegue, salta hacia el destino y
        /// suelta la dirección al llegar encima (como haría un jugador).
        /// </summary>
        protected IEnumerator Leap(PlayerMotor m, ScriptedPlayerInput input, float takeoffX, float toX, float toTop,
            string label, bool runUp = false)
        {
            for (var t = 0f; t < 4f && Mathf.Abs(m.transform.position.x - takeoffX) > 0.15f; t += Time.unscaledDeltaTime)
            {
                if (Dead) { Failure = $"{label}: alguien murió antes del salto ({Where()})"; yield break; }
                input.move = Mathf.Sign(takeoffX - m.transform.position.x) * (runUp ? 1f : 0.6f);
                yield return null;
            }
            var dir = Mathf.Sign(toX - takeoffX);
            input.move = dir;
            for (var t = 0f; t < 1f && !m.IsGrounded; t += Time.unscaledDeltaTime)
            {
                if (Dead) { Failure = $"{label}: alguien murió al preparar el salto ({Where()})"; yield break; }
                yield return null;
            }
            if (!m.IsGrounded)
            {
                Failure = $"{label}: {m.name} no está apoyado para saltar ({Where()})";
                input.move = 0f;
                yield break;
            }
            input.PressJump();
            for (var t = 0f; t < 1.8f && (t < 0.15f || !m.IsGrounded); t += Time.unscaledDeltaTime)
            {
                if (Dead) { Failure = $"{label}: alguien murió durante el salto ({Where()})"; yield break; }
                if ((m.transform.position.x - toX) * dir >= 0f) input.move = 0f;
                yield return null;
            }
            input.move = 0f;
            yield return new WaitForSecondsRealtime(0.05f);
            if (!m.IsGrounded && Failure == null)
                Failure = $"{label}: {m.name} no aterrizó ({Where()})";
            if (Mathf.Abs(m.transform.position.y - toTop) > 0.3f && Failure == null)
                Failure = $"{label}: {m.name} no aterriza en y={toTop} ({Where()})";
        }

        // --------------------------------------------------------------------------------------------- Nivel 1

        /// <summary>Nivel 1 completo: despertar → terminal → pasillos → combates → puzle S4 → colapso → ascensor → puzle S6 → final.</summary>
        protected IEnumerator PlayLevel1()
        {
            TakeControl();
            // 1. Despertar: la cinemática se ve entera.
            var intro = GameObject.Find("Cinematica_Despertar").GetComponent<CinematicEvents>();
            for (var t = 0f; t < 20f && intro.IsPlaying; t += Time.deltaTime) yield return null;
            Assert.IsFalse(intro.IsPlaying, "termina la cinemática inicial");
            Assert.IsTrue(Alex.ControlEnabled && Eva.ControlEnabled);

            // 2. Terminal de práctica.
            var terminal = Object.FindFirstObjectByType<TerminalMessage>();
            yield return Travel(terminal.transform.position.x, terminal.transform.position.x + 2f, 15f, "terminal");
            Assert.IsNull(Failure, Failure);
            AlexIn.PressInteract();
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1, terminal.TimesRead, "interactuar con la terminal");

            // 3. Secciones 2 y 3: pasillos y los tres encuentros.
            var panelS4 = GameObject.Find("PanelElectrico_S4").transform.position.x;
            var leverS4 = GameObject.Find("PalancaMecanica_S4").transform.position.x;
            yield return Travel(panelS4, leverS4, 150f, "secciones 2-3");
            Assert.IsNull(Failure, Failure);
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
            yield return Travel(208.8f, 208.8f, 30f, "inicio del colapso", false);
            Assert.IsNull(Failure, Failure);
            // Tres huecos consecutivos; la plataforma rompible exige salir de ella antes de que pase el compañero.
            foreach (var (motor, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(motor, input, 209.3f, 214f, 0f, "primer abismo del búnker");
                Assert.IsNull(Failure, Failure);
                yield return Leap(motor, input, 216.3f, 220f, 0f, "plataforma rompible del búnker");
                Assert.IsNull(Failure, Failure);
                yield return Leap(motor, input, 220.3f, 224f, 0f, "salida de la plataforma rompible");
                Assert.IsNull(Failure, Failure);
            }
            foreach (var (motor, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(motor, input, 224.3f, 228f, 0f, "abismo corto del búnker");
                Assert.IsNull(Failure, Failure);
            }
            yield return Travel(241.5f, 241.5f, 30f, "colapso avanzado", false);
            Assert.IsNull(Failure, Failure);
            foreach (var (motor, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(motor, input, 243.5f, 248f, 0f, "último abismo del búnker", true);
                Assert.IsNull(Failure, Failure);
                Assert.Greater(motor.transform.position.x, 247f, "el salto llega al otro lado del último abismo");
            }
            yield return Travel(cx + 1.5f, cx + 4f, 30f, "sección 5 final", false);
            Assert.IsNull(Failure, Failure);

            // 6. Ascensor.
            for (var t = 0f; t < 15f && cabin.State != ElevatorState.Arrived; t += Time.deltaTime)
            {
                Assert.IsFalse(Dead, "sin daño en el ascensor");
                yield return null;
            }
            Assert.AreEqual(ElevatorState.Arrived, cabin.State, "el ascensor llega arriba");

            // 7. Puerta blindada: puzle del contrapeso (Eva en la placa, Alex en la palanca) y escape.
            var puzzle = S6Puzzle;
            yield return Travel(puzzle.Lever.transform.position.x, puzzle.Plate.position.x, 20f, "planta superior");
            Assert.IsNull(Failure, Failure);
            AlexIn.interactHeld = true;
            for (var t = 0f; t < 12f && puzzle.State != CounterweightState.DoorOpen; t += Time.deltaTime) yield return null;
            AlexIn.interactHeld = false;
            Assert.AreEqual(CounterweightState.DoorOpen, puzzle.State, "la puerta blindada se abre");
            yield return EscapeThroughBlastDoor();
            Assert.IsTrue(puzzle.IsComplete, "los dos atraviesan la puerta");
            var ending = GameObject.Find("Cinematica_Salida").GetComponent<CinematicEvents>();
            Assert.IsTrue(ending.IsPlaying, "cinemática de apertura");

            // 8. Salida por la puerta y guardado (la ciudad y el título se ven ya en el Nivel 2).
            for (var t = 0f; t < 10f && !SaveSystem.Load().IsCompleted(1); t += Time.deltaTime) yield return null;
            Assert.IsTrue(SaveSystem.Load().IsCompleted(1), "progreso guardado");
            Assert.IsTrue(SaveSystem.Load().IsUnlocked(2), "nivel 2 desbloqueado");
        }

        /// <summary>Tras el final del Nivel 1: fundido, el Nivel 2 carga y los dos empiezan en la salida del ascensor.</summary>
        protected IEnumerator ExpectLevel2Start(float timeout)
        {
            for (var t = 0f; t < timeout && SceneManager.GetActiveScene().name != SceneNames.Level2; t += Time.deltaTime) yield return null;
            Assert.AreEqual(SceneNames.Level2, SceneManager.GetActiveScene().name, "el final del Nivel 1 continúa en el Nivel 2");
            yield return null;
            yield return null;
            TakeControl();
            Assert.AreEqual(1, Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None).Count(m => m.name.StartsWith("Alex")), "un solo Alex");
            Assert.AreEqual(1, Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None).Count(m => m.name.StartsWith("Eva")), "una sola Eva");
            Assert.AreEqual(1, Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length, "una sola cámara");
            Assert.AreEqual(1, Object.FindObjectsByType<LevelFlow>(FindObjectsSortMode.None).Length, "un solo flujo de nivel");
            Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length, "un solo AudioListener");
            var arrival = Object.FindFirstObjectByType<SurfaceArrival>();
            var title = Object.FindFirstObjectByType<ChapterTitle>();
            var shownTitle = "";
            for (var t = 0f; t < 20f && !arrival.Done; t += Time.deltaTime)
            {
                if (title.IsShown) shownTitle = title.Shown;
                yield return null;
            }
            Assert.IsTrue(arrival.Done, "salida del búnker y panorámica de la ciudad");
            Assert.AreEqual("CAPÍTULO 2 — LA CIUDAD MUERTA", shownTitle, "título del capítulo sobre la ciudad");
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(Alex.ControlEnabled && Eva.ControlEnabled, "control devuelto en el sector 1");
            Assert.IsTrue(Alex.IsGrounded && Eva.IsGrounded, "los dos de pie en el suelo");
            Assert.That(Alex.transform.position.x, Is.InRange(1f, 6f), "Alex junto a la puerta del búnker");
            Assert.That(Eva.transform.position.x, Is.InRange(1f, 6f), "Eva junto a la puerta del búnker");
            Assert.AreEqual(Alex.GetComponent<Health>().Max, Alex.GetComponent<Health>().Current, "cada nivel empieza con la vida completa");
            var fader = Object.FindFirstObjectByType<ScreenFader>();
            Assert.Less(fader.Alpha, 0.05f, "sin pantalla negra");
        }

        // --------------------------------------------------------------------------------------------- Nivel 2

        /// <summary>
        /// Nivel 2 completo: superficie → calles (empujar el automóvil) → distrito (viga intercambiándose, ascenso, techo,
        /// rampa rota) → acceso (derrumbe y rampa metálica) → autopista (gran derrumbe) → Alfa → cierre y menú.
        /// Los protagonistas tienen mucha vida: se comprueba el recorrido y el combate, no el equilibrio.
        /// </summary>
        protected IEnumerator PlayLevel2()
        {
            foreach (var m in new[] { Alex, Eva })
                m.GetComponent<Health>().Configure(Team.Players, 100000f, 1f);

            // Sector 1: a pie por la ruta individual.
            yield return Travel(82f, 83f, 60f, "sector 1");
            Assert.IsNull(Failure, Failure);

            // Sector 2: encuentros y plataformas hasta el automóvil; lo empujan los dos.
            var car = Object.FindObjectsByType<CoopDriveMechanism>(FindObjectsSortMode.None).First(c => c.name == "Automovil_Cooperativo");
            var carStation = car.GetComponentInChildren<Interactable>().transform.position.x;
            yield return Travel(146.5f, 147f, 90f, "sector 2 hasta el socavón");
            Assert.IsNull(Failure, Failure);
            // Por la calle (bajo las plataformas) hasta detrás del automóvil: sin saltar huecos, para no subir al edificio.
            yield return Travel(carStation - 0.5f, carStation + 0.5f, 30f, "hasta el automóvil", false);
            Assert.IsNull(Failure, Failure);
            AlexIn.interactHeld = EvaIn.interactHeld = true;
            yield return WaitWhile(() => !car.IsComplete, 8f);
            AlexIn.interactHeld = EvaIn.interactHeld = false;
            Assert.IsTrue(car.IsComplete, $"el automóvil cae al socavón (progreso={car.Normalized:F2}, empujan={car.BothHolding}, " +
                $"control A={Alex.ControlEnabled} E={Eva.ControlEnabled}, puesto x={carStation:F2}; {Where()}; " +
                $"enemigos={string.Join(",", Object.FindObjectsByType<BatBrain>(FindObjectsSortMode.None).Select(b => b.name + ":" + b.State))})");
            yield return Travel(179f, 180f, 30f, "salida a la avenida");
            Assert.IsNull(Failure, Failure);
            var avenue = Object.FindObjectsByType<CameraSequence>(FindObjectsSortMode.None).First(s => s.name == "Panoramica_Avenida");
            Assert.IsTrue(avenue.Played, "panorámica de la avenida");
            yield return WaitWhile(() => avenue.IsPlaying, 12f);

            // Sector 3: distrito y derrumbes hasta el edificio.
            yield return Travel(262.5f, 263.5f, 120f, "distrito destruido");
            Assert.IsNull(Failure, Failure);
            // Viga: Alex la sujeta y pasa Eva; Eva la sujeta desde el otro lado y pasa Alex.
            var left = Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None).First(i => i.name == "Viga_Puesto_Izquierdo").transform.position.x;
            var right = Object.FindObjectsByType<Interactable>(FindObjectsSortMode.None).First(i => i.name == "Viga_Puesto_Derecho").transform.position.x;
            var beam = Object.FindFirstObjectByType<BeamGate>();
            yield return Travel(left, left + 0.9f, 15f, "hasta la viga");
            AlexIn.interactHeld = true;
            yield return WaitWhile(() => beam.State != BeamState.Up, 3f);
            yield return Travel(left, right, 10f, "Eva pasa bajo la viga");
            EvaIn.interactHeld = true;
            yield return new WaitForSeconds(0.3f);
            AlexIn.interactHeld = false;
            yield return Travel(right - 0.3f, right, 10f, "Alex pasa bajo la viga");
            EvaIn.interactHeld = false;
            Assert.IsNull(Failure, Failure);
            yield return Travel(283.3f, 283.8f, 30f, "pasillo hasta el hueco");
            Assert.IsNull(Failure, Failure);

            // Ascenso vertical: cada uno salta de plataforma en plataforma (centro, borde superior, ancho).
            var steps = new[]
            {
                (283.5f, 0f, 1f), (285f, 2f, 2.6f), (289.2f, 3.8f, 2.4f), (293.6f, 5.4f, 2.6f), (297.2f, 7f, 2.6f),
                (293.4f, 8.8f, 2.4f), (289.6f, 10.6f, 2.6f), (292.9f, 12.4f, 2.4f), (298f, 14f, 3f),
            };
            foreach (var (m, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
                for (var i = 0; i < steps.Length - 1; i++)
                {
                    var (fx, _, fw) = steps[i];
                    var (tx, ty, _) = steps[i + 1];
                    var dir = Mathf.Sign(tx - fx);
                    yield return Leap(m, input, fx + dir * Mathf.Max(0f, fw * 0.5f - 0.45f), tx, ty, $"ascenso {i + 1}");
                    Assert.IsNull(Failure, Failure);
                }
            yield return Travel(303f, 304f, 15f, "azotea");
            var roof = Object.FindObjectsByType<CameraSequence>(FindObjectsSortMode.None).First(s => s.name == "Panoramica_Autopista_Techo");
            Assert.IsTrue(roof.Played, "salida cinematográfica por el techo");
            yield return WaitWhile(() => roof.IsPlaying, 15f);
            yield return Travel(357f, 358f, 60f, "rampa rota y pasaje final");
            Assert.IsNull(Failure, Failure);

            // Sector 4: encuentros y huecos; el derrumbe ambiental obliga a ir por las plataformas.
            yield return Travel(419.6f, 419.8f, 90f, "acceso a la autopista");
            Assert.IsNull(Failure, Failure);
            var blocker = Object.FindObjectsByType<LastDawn.Hazards.FallingDebris>(FindObjectsSortMode.None).First(d => d.name == "Derrumbe_Bloquea_Paso");
            yield return WaitWhile(() => blocker.State != LastDawn.Hazards.FallingHazardState.Landed, 5f);
            foreach (var (m, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(m, input, 419.8f, 421.2f, 2.2f, "plataforma sobre el derrumbe");
                yield return Leap(m, input, 422.6f, 425.8f, 4f, "segunda plataforma");
                Assert.IsNull(Failure, Failure);
            }
            // Rampa metálica: la despliegan los dos y suben por ella.
            var ramp = Object.FindObjectsByType<CoopDriveMechanism>(FindObjectsSortMode.None).First(c => c.name == "Rampa_Metalica");
            var rampStation = ramp.GetComponentInChildren<Interactable>().transform.position.x;
            yield return Travel(rampStation - 0.5f, rampStation + 0.5f, 20f, "puesto de la rampa");
            AlexIn.interactHeld = EvaIn.interactHeld = true;
            yield return WaitWhile(() => !ramp.IsComplete, 6f);
            AlexIn.interactHeld = EvaIn.interactHeld = false;
            Assert.IsTrue(ramp.IsComplete, "rampa desplegada");
            yield return Travel(446f, 447f, 15f, "subir por la rampa");
            Assert.IsNull(Failure, Failure);
            Assert.Greater(Alex.transform.position.y, 3.4f, "sobre el desnivel");
            yield return Travel(449.2f, 449.5f, 8f, "borde superior del desnivel", false);
            Assert.IsNull(Failure, Failure);
            foreach (var (motor, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(motor, input, 452.15f, 457f, 3.6f, "hueco antes de la revelación", true);
                Assert.IsNull(Failure, Failure);
            }
            yield return Travel(464f, 465f, 20f, "revelación de la autopista");
            Assert.IsNull(Failure, Failure);
            var reveal = Object.FindObjectsByType<CameraSequence>(FindObjectsSortMode.None).First(s => s.name == "Revelacion_Autopista");
            Assert.IsTrue(reveal.Played, "revelación de la autopista");
            yield return WaitWhile(() => reveal.IsPlaying, 15f);
            yield return Travel(480f, 481f, 20f, "rampa de concreto");
            Assert.IsNull(Failure, Failure);

            // Sector 5: autopista y gran derrumbe.
            yield return Travel(583.5f, 584.5f, 150f, "autopista destruida");
            Assert.IsNull(Failure, Failure);
            var chase = Object.FindFirstObjectByType<LastDawn.Hazards.CollapseChase>();
            yield return WaitWhile(() => !chase.Started, 15f);
            Assert.IsTrue(chase.Started, "empieza el gran derrumbe");
            yield return Travel(603f, 604f, 20f, "escapar del derrumbe");
            Assert.IsNull(Failure, Failure);

            // Sector 6: Alfa. El combate termina cuando muere (Travel no acaba mientras quede un enemigo).
            var alpha = Object.FindFirstObjectByType<AlphaBoss>();
            var states = new System.Collections.Generic.HashSet<AlphaState>();
            alpha.StateChanged += s => states.Add(s);
            yield return Travel(613f, 614f, 180f, "combate contra Alfa");
            Assert.IsNull(Failure, Failure);
            Assert.AreEqual(AlphaState.Dead, alpha.State, "Alfa derrotado");
            CollectionAssert.IsSubsetOf(new[] { AlphaState.Opening, AlphaState.Revealed, AlphaState.Transforming, AlphaState.Dead }, states.ToList(),
                "apertura, transformación y muerte");
            Assert.IsTrue(alpha.Transformed);
            var completion = Object.FindFirstObjectByType<LevelCompletion>();
            yield return WaitWhile(() => !completion.IsCompleted, 6f);
            Assert.IsTrue(SaveSystem.Load().IsCompleted(2), "Nivel 2 guardado como completado");
            for (var t = 0f; t < 10f && SceneManager.GetActiveScene().name != SceneNames.MainMenu; t += Time.deltaTime) yield return null;
            Assert.AreEqual(SceneNames.MainMenu, SceneManager.GetActiveScene().name, "vuelta al menú al terminar");
        }
    }
}
