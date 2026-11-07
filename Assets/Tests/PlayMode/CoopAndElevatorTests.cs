using System.Collections;
using LastDawn.Config;
using LastDawn.Core;
using LastDawn.Environment;
using LastDawn.Input;
using LastDawn.Interaction;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class CoopAndElevatorTests
    {
        TestWorld _world;
        CoopInteractionConfig _coopConfig;
        ElevatorConfig _elevatorConfig;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _coopConfig = ScriptableObject.CreateInstance<CoopInteractionConfig>();
            _elevatorConfig = ScriptableObject.CreateInstance<ElevatorConfig>();
            _elevatorConfig.startDelay = 0.2f;
            _elevatorConfig.riseSpeed = 4f;
            _elevatorConfig.doorOpenDelay = 0.1f;
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
            Object.Destroy(_coopConfig);
            Object.Destroy(_elevatorConfig);
        }

        (PlayerMotor motor, ScriptedPlayerInput input) Player(PlayerId id, float x, float y = 0.05f)
        {
            var (m, i) = _world.Player(id.ToString(), x, y);
            m.gameObject.AddComponent<PlayerInteractor>().Configure(id);
            return (m, i);
        }

        Interactable Station(string name, float x, InteractorFilter filter)
        {
            var go = new GameObject(name) { layer = Layer.Interactable };
            go.transform.SetParent(_world.Root.transform);
            go.transform.position = new Vector3(x, 1f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(2f, 2f);
            var i = go.AddComponent<Interactable>();
            i.Configure(filter, name, null);
            return i;
        }

        CoopHoldInteraction Puzzle(out Interactable panel, out Interactable lever)
        {
            _world.Ground(-10f, 40f);
            panel = Station("Panel", 0f, InteractorFilter.AlexOnly);
            lever = Station("Palanca", 8f, InteractorFilter.EvaOnly);
            var go = new GameObject("Coop");
            go.transform.SetParent(_world.Root.transform);
            var coop = go.AddComponent<CoopHoldInteraction>();
            coop.Configure(_coopConfig, panel, lever);
            return coop;
        }

        [UnityTest]
        public IEnumerator Coop_CompletesAfterThreeSeconds_WhenBothHold()
        {
            var coop = Puzzle(out _, out _);
            var (_, alex) = Player(PlayerId.Alex, 0f);
            var (_, eva) = Player(PlayerId.Eva, 8f);
            var completed = 0;
            coop.Completed += () => completed++;
            yield return new WaitForSeconds(0.3f);
            alex.interactHeld = true;
            eva.interactHeld = true;
            yield return new WaitForSeconds(_coopConfig.holdDuration - 0.4f);
            Assert.IsFalse(coop.IsComplete, "no antes de 3 s");
            Assert.Greater(coop.Normalized, 0.7f);
            yield return new WaitForSeconds(0.6f);
            Assert.IsTrue(coop.IsComplete);
            Assert.AreEqual(1, completed);
        }

        [UnityTest]
        public IEnumerator Coop_ResetsToZero_WhenOneReleases()
        {
            var coop = Puzzle(out _, out _);
            var (_, alex) = Player(PlayerId.Alex, 0f);
            var (_, eva) = Player(PlayerId.Eva, 8f);
            yield return new WaitForSeconds(0.3f);
            alex.interactHeld = eva.interactHeld = true;
            yield return new WaitForSeconds(2f);
            eva.interactHeld = false;
            yield return null;
            yield return null;
            Assert.AreEqual(0f, coop.Progress, "vuelve a cero al soltar");
            eva.interactHeld = true;
            yield return new WaitForSeconds(2f);
            Assert.IsFalse(coop.IsComplete, "empieza de nuevo desde cero");
        }

        [UnityTest]
        public IEnumerator Coop_ResetsToZero_WhenOneWalksAway()
        {
            var coop = Puzzle(out _, out _);
            var (_, alex) = Player(PlayerId.Alex, 0f);
            var (_, eva) = Player(PlayerId.Eva, 8f);
            yield return new WaitForSeconds(0.3f);
            alex.interactHeld = eva.interactHeld = true;
            yield return new WaitForSeconds(1.5f);
            Assert.Greater(coop.Progress, 1f);
            alex.move = -1f; // se aleja manteniendo el botón
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(0f, coop.Progress);
            Assert.IsFalse(coop.IsComplete);
        }

        [UnityTest]
        public IEnumerator Coop_NeverOpensWithOnlyOnePlayer()
        {
            var coop = Puzzle(out _, out _);
            var (alexMotor, alex) = Player(PlayerId.Alex, 0f);
            Player(PlayerId.Eva, 20f); // Eva lejos, sin interactuar
            yield return new WaitForSeconds(0.3f);
            alex.interactHeld = true;
            yield return new WaitForSeconds(4f);
            Assert.IsFalse(coop.IsComplete, "Alex solo en el panel");
            // Alex en la palanca: no la acepta.
            alexMotor.Body.position = new Vector2(8f, 0.05f);
            yield return new WaitForSeconds(4f);
            Assert.IsFalse(coop.IsComplete, "Alex no puede usar la palanca de Eva");
        }

        [UnityTest]
        public IEnumerator Coop_OpensDoorOnComplete()
        {
            var coop = Puzzle(out _, out _);
            var doorGo = new GameObject("Door") { layer = Layer.Ground };
            doorGo.transform.SetParent(_world.Root.transform);
            doorGo.AddComponent<BoxCollider2D>();
            var door = doorGo.AddComponent<SlidingDoor>();
            door.Configure(8f, 0.5f);
            coop.gameObject.AddComponent<OpenDoorOnCoopComplete>().Configure(coop, door);
            coop.gameObject.SetActive(false);
            coop.gameObject.SetActive(true); // reenganchar la suscripción tras Configure
            var (_, alex) = Player(PlayerId.Alex, 0f);
            var (_, eva) = Player(PlayerId.Eva, 8f);
            yield return new WaitForSeconds(0.3f);
            alex.interactHeld = eva.interactHeld = true;
            yield return new WaitForSeconds(_coopConfig.holdDuration + 0.8f);
            Assert.IsTrue(door.IsOpen);
            Assert.IsFalse(doorGo.GetComponent<Collider2D>().enabled, "ya no bloquea el paso");
        }

        ElevatorCabin Cabin(out Transform root)
        {
            var go = new GameObject("Cabin") { layer = Layer.Ground };
            go.transform.SetParent(_world.Root.transform);
            go.transform.position = new Vector3(0f, 0f, 0f);
            go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var floor = new GameObject("Floor") { layer = Layer.Ground };
            floor.transform.SetParent(go.transform, false);
            floor.transform.localPosition = new Vector3(3f, -0.25f, 0f);
            floor.AddComponent<BoxCollider2D>().size = new Vector2(6f, 0.5f);
            var interior = new GameObject("Interior") { layer = Layer.Trigger };
            interior.transform.SetParent(go.transform, false);
            interior.transform.localPosition = new Vector3(3f, 1.5f, 0f);
            var box = interior.AddComponent<BoxCollider2D>();
            box.size = new Vector2(5.5f, 3f);
            var entry = new GameObject("Entry") { layer = Layer.Ground };
            entry.transform.SetParent(go.transform, false);
            entry.transform.localPosition = new Vector3(0.1f, 1.75f, 0f);
            var entryCol = entry.AddComponent<BoxCollider2D>();
            entryCol.size = new Vector2(0.2f, 3.5f);
            var exit = new GameObject("Exit") { layer = Layer.Ground };
            exit.transform.SetParent(go.transform, false);
            exit.transform.localPosition = new Vector3(5.9f, 1.75f, 0f);
            var exitCol = exit.AddComponent<BoxCollider2D>();
            exitCol.size = new Vector2(0.2f, 3.5f);
            go.SetActive(false);
            var cabin = go.AddComponent<ElevatorCabin>();
            cabin.Configure(_elevatorConfig, box, entryCol, exitCol, 6f, null);
            go.SetActive(true);
            root = go.transform;
            return cabin;
        }

        [UnityTest]
        public IEnumerator Elevator_DoesNotStartWithOnlyOnePlayerInside()
        {
            _world.Ground(-20f, 15f);
            var cabin = Cabin(out _);
            Player(PlayerId.Alex, 3f, 0.1f);
            Player(PlayerId.Eva, -8f);
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(ElevatorState.WaitingAtBottom, cabin.State);
        }

        [UnityTest]
        public IEnumerator Elevator_StartsWithBothInside_CarriesThemUp_AndOpens()
        {
            _world.Ground(-20f, 15f);
            var cabin = Cabin(out var root);
            var (alex, _) = Player(PlayerId.Alex, 2f, 0.1f);
            var (eva, _) = Player(PlayerId.Eva, 4f, 0.1f);
            yield return new WaitForSeconds(0.5f);
            Assert.AreNotEqual(ElevatorState.WaitingAtBottom, cabin.State, "arranca solo con los dos dentro");
            var timeout = _elevatorConfig.startDelay + cabin.RiseHeight / _elevatorConfig.riseSpeed + 2f;
            for (var t = 0f; t < timeout && cabin.State != ElevatorState.Arrived; t += Time.deltaTime) yield return null;
            Assert.AreEqual(ElevatorState.Arrived, cabin.State);
            Assert.That(root.position.y, Is.EqualTo(cabin.RiseHeight).Within(0.05f));
            Assert.Greater(alex.transform.position.y, cabin.RiseHeight - 0.3f, "Alex sube con la cabina");
            Assert.Greater(eva.transform.position.y, cabin.RiseHeight - 0.3f, "Eva sube con la cabina");
        }
    }
}
