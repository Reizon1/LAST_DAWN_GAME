using System.Collections;
using LastDawn.Config;
using LastDawn.Environment;
using LastDawn.Interaction;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>
    /// Puzle del contrapeso de la puerta blindada (sección 6) sobre la escena real, con entrada simulada.
    /// Cada prueba usa una copia de la configuración con tiempos cortos (el asset original no se toca).
    /// </summary>
    public class CounterweightPuzzleTests : LevelTestBase
    {
        CounterweightPuzzle _p;
        CounterweightPuzzleConfig _cfg;
        float Floor => _p.Plate.position.y + 0.05f;
        float PlateX => _p.Plate.position.x;
        float LeverX => _p.Lever.transform.position.x;

        IEnumerator Setup(float escapeWindow = 3f)
        {
            yield return LoadLevel();
            _p = S6Puzzle;
            _cfg = Object.Instantiate(_p.Config);
            _cfg.alignDuration = 0.3f;
            _cfg.leverPullDuration = 0.3f;
            _cfg.engageDelay = 0.2f;
            _cfg.doorOpenDuration = 0.6f;
            _cfg.escapeWindow = escapeWindow;
            _cfg.closeWarningTime = 1f;
            _cfg.doorCloseDuration = 0.4f;
            _cfg.resetDelay = 0.3f;
            _p.SetConfig(_cfg);
            // Los dos empiezan en el pasillo, lejos de la placa y de la palanca.
            Place(Alex, PlateX - 3f, Floor);
            Place(Eva, PlateX - 2f, Floor);
            yield return new WaitForSeconds(0.2f);
        }

        [TearDown]
        public void DestroyConfigCopy()
        {
            if (_cfg != null) Object.Destroy(_cfg);
        }

        IEnumerator WaitFor(System.Func<bool> condition, float timeout)
        {
            for (var t = 0f; t < timeout && !condition(); t += Time.deltaTime) yield return null;
        }

        IEnumerator OpenDoorFast()
        {
            Place(Eva, PlateX, Floor);
            Place(Alex, LeverX, Floor);
            yield return new WaitForSeconds(0.15f);
            AlexIn.interactHeld = true;
            yield return WaitFor(() => _p.State == CounterweightState.DoorOpen, 5f);
            AlexIn.interactHeld = false;
            Assert.AreEqual(CounterweightState.DoorOpen, _p.State, "la puerta se abre del todo");
        }

        // 1. Eva activa y mantiene la placa.
        [UnityTest]
        public IEnumerator Eva_ActivatesAndHoldsThePlate_CounterweightAligns()
        {
            yield return Setup();
            Assert.AreEqual(CounterweightState.Idle, _p.State);
            Place(Eva, PlateX, Floor);
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(_p.PlateHeld, "la placa detecta a Eva");
            Assert.AreEqual(CounterweightState.PlatePressed, _p.State);
            var art = _p.Plate.Find("Arte").GetComponent<SpriteRenderer>();
            Assert.AreEqual("LD_Placa_Presion_V2", art.sprite.name, "se ve la nueva placa");
            Assert.Less(art.transform.localPosition.y, -0.25f, "la placa desciende al presionarla");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(1f, _p.Alignment, 0.001f, "el contrapeso se alinea");
            Assert.IsTrue(_p.LeverReady);
            // Mantenerla: sigue activa mientras Eva esté encima.
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(CounterweightState.PlatePressed, _p.State);
        }

        [UnityTest]
        public IEnumerator Plate_IgnoresAlex()
        {
            yield return Setup();
            Place(Alex, PlateX, Floor);
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(_p.PlateHeld, "la placa es el papel de Eva");
            Assert.AreEqual(CounterweightState.Idle, _p.State);
        }

        // 2. Alex no puede accionar la palanca antes de tiempo.
        [UnityTest]
        public IEnumerator Alex_CannotPullTheLever_WithoutEvaOnThePlate()
        {
            yield return Setup();
            var denied = 0;
            _p.LeverDenied += () => denied++;
            Place(Alex, LeverX, Floor);
            yield return new WaitForSeconds(0.15f);
            AlexIn.PressInteract();
            AlexIn.interactHeld = true;
            yield return new WaitForSeconds(1f);
            AlexIn.interactHeld = false;
            Assert.AreEqual(1, denied, "aviso de palanca bloqueada");
            Assert.AreEqual(CounterweightState.Idle, _p.State);
            Assert.AreEqual(0f, _p.LeverProgress);
            Assert.IsTrue(_p.Door.IsClosed);

            // Tampoco cede mientras el contrapeso aún se está alineando.
            _cfg.alignDuration = 5f;
            Place(Eva, PlateX, Floor);
            yield return new WaitForSeconds(0.2f);
            AlexIn.PressInteract();
            AlexIn.interactHeld = true;
            yield return new WaitForSeconds(0.6f);
            AlexIn.interactHeld = false;
            Assert.AreEqual(2, denied);
            Assert.AreEqual(CounterweightState.PlatePressed, _p.State);
            Assert.AreEqual(0f, _p.LeverProgress);
        }

        // 3 y 4. Con Eva en la placa, Alex acciona la palanca y la puerta se abre.
        [UnityTest]
        public IEnumerator Alex_PullsTheLever_WhileEvaHoldsThePlate_DoorOpens()
        {
            yield return Setup();
            var states = new System.Collections.Generic.List<CounterweightState>();
            _p.StateChanged += s => states.Add(s);
            yield return OpenDoorFast();
            CollectionAssert.AreEqual(new[]
            {
                CounterweightState.PlatePressed, CounterweightState.LeverPulled, CounterweightState.DoorOpening, CounterweightState.DoorOpen
            }, states);
            var door = _p.Door;
            Assert.IsTrue(door.IsOpen);
            Assert.IsFalse(door.GetComponent<Collider2D>().enabled, "se puede pasar");
            var doorArt = door.transform.Find("Arte").GetComponent<SpriteRenderer>();
            Assert.AreEqual("LD_Puerta_Blindada_V2", doorArt.sprite.name);
            Assert.IsFalse(doorArt.enabled, "las dos hojas han subido fuera del hueco");
            Assert.IsFalse(doorArt.transform.Find("PanelDerecho").GetComponent<SpriteRenderer>().enabled);
            var leverArt = _p.Lever.transform.Find("Arte").GetComponent<SpriteRenderer>();
            Assert.AreEqual("LD_Palanca_V2", leverArt.sprite.name);
            Assert.Less(leverArt.transform.localEulerAngles.z > 180f ? leverArt.transform.localEulerAngles.z - 360f : leverArt.transform.localEulerAngles.z, -30f);
            // Abierta del todo, la puerta queda bloqueada: Eva ya puede soltar la placa.
            Place(Eva, PlateX - 3f, Floor);
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(CounterweightState.DoorOpen, _p.State);
        }

        [UnityTest]
        public IEnumerator Door_ShowsTheOpeningStateBetweenClosedAndOpen()
        {
            yield return Setup();
            _cfg.doorOpenDuration = 2f;
            Place(Eva, PlateX, Floor);
            Place(Alex, LeverX, Floor);
            yield return new WaitForSeconds(0.15f);
            AlexIn.interactHeld = true;
            yield return WaitFor(() => _p.DoorOpenness > 0.5f, 5f);
            AlexIn.interactHeld = false;
            var art = _p.Door.transform.Find("Arte").GetComponent<SpriteRenderer>();
            Assert.AreEqual(CounterweightState.DoorOpening, _p.State);
            Assert.AreEqual("LD_Puerta_Blindada_V2", art.sprite.name);
            Assert.Greater(art.transform.localPosition.y, 0f, "la hoja sube progresivamente");
            Assert.IsTrue(_p.Door.GetComponent<Collider2D>().enabled, "no se pasa hasta que está abierta del todo");
        }

        // Alex suelta la palanca antes de completar el recorrido.
        [UnityTest]
        public IEnumerator Alex_ReleasesTheLeverEarly_ItGoesBackUp()
        {
            yield return Setup();
            _cfg.leverPullDuration = 1f;
            Place(Eva, PlateX, Floor);
            Place(Alex, LeverX, Floor);
            yield return new WaitForSeconds(0.5f);
            AlexIn.interactHeld = true;
            yield return new WaitForSeconds(0.4f);
            AlexIn.interactHeld = false;
            Assert.Greater(_p.LeverProgress, 0f);
            yield return null;
            yield return null;
            Assert.AreEqual(0f, _p.LeverProgress, "la palanca vuelve arriba");
            Assert.AreEqual(CounterweightState.PlatePressed, _p.State);
            Assert.IsTrue(_p.Door.IsClosed);
        }

        // 5. La palanca enclava el mecanismo y Eva puede abandonar la placa durante la apertura.
        [UnityTest]
        public IEnumerator Eva_LeavesThePlate_AfterLeverLatches_DoorKeepsOpening()
        {
            yield return Setup();
            _cfg.doorOpenDuration = 2f;
            Place(Eva, PlateX, Floor);
            Place(Alex, LeverX, Floor);
            yield return new WaitForSeconds(0.15f);
            AlexIn.interactHeld = true;
            yield return WaitFor(() => _p.State == CounterweightState.DoorOpening && _p.DoorOpenness > 0.3f, 5f);
            AlexIn.interactHeld = false;
            Place(Eva, PlateX - 3f, Floor);
            yield return new WaitForSeconds(_cfg.plateReleaseGrace + 0.1f);
            Assert.IsFalse(_p.PlateHeld, "Eva ha dejado la placa");
            Assert.AreEqual(CounterweightState.DoorOpening, _p.State, "la palanca mantiene enclavado el mecanismo");
            yield return WaitFor(() => _p.State == CounterweightState.DoorOpen, 3f);
            Assert.AreEqual(CounterweightState.DoorOpen, _p.State);
            Assert.IsTrue(_p.Door.IsOpen);
        }

        [UnityTest]
        public IEnumerator Eva_LeavesImmediatelyAfterLeverLatches_EngagementContinues()
        {
            yield return Setup();
            _cfg.engageDelay = 0.6f;
            _cfg.plateReleaseGrace = 0.1f;
            Place(Eva, PlateX, Floor);
            Place(Alex, LeverX, Floor);
            yield return new WaitForSeconds(0.15f);
            AlexIn.interactHeld = true;
            yield return WaitFor(() => _p.State == CounterweightState.LeverPulled, 3f);
            Assert.AreEqual(CounterweightState.LeverPulled, _p.State);
            AlexIn.interactHeld = false;
            Place(Eva, PlateX - 3f, Floor);
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(_p.PlateHeld);
            Assert.AreEqual(CounterweightState.LeverPulled, _p.State);
            yield return WaitFor(() => _p.State == CounterweightState.DoorOpen, 3f);
            Assert.AreEqual(CounterweightState.DoorOpen, _p.State);
        }

        // Un salto corto sobre la placa no rompe el mecanismo (margen de la placa).
        [UnityTest]
        public IEnumerator Eva_ShortHop_DoesNotBreakTheMechanism()
        {
            yield return Setup();
            _cfg.plateReleaseGrace = 0.5f;
            Place(Eva, PlateX, Floor);
            yield return new WaitForSeconds(0.5f);
            Place(Eva, PlateX, Floor + 1.2f); // en el aire, fuera de la zona de la placa
            yield return new WaitForSeconds(0.15f);
            Assert.IsTrue(_p.PlateHeld);
            Assert.AreEqual(CounterweightState.PlatePressed, _p.State);
        }

        // 6. Los dos atraviesan la puerta: puzle completado y cinemática de salida.
        [UnityTest]
        public IEnumerator BothPlayers_GoThroughTheDoor_PuzzleCompletes_EndingStarts()
        {
            yield return Setup(escapeWindow: 8f);
            yield return OpenDoorFast();
            yield return EscapeThroughBlastDoor(8f);
            Assert.AreEqual(CounterweightState.Completed, _p.State);
            Assert.GreaterOrEqual(Alex.transform.position.x, _p.EscapeLineX - 2f, "Alex llega a la puerta");
            var ending = GameObject.Find("Cinematica_Salida").GetComponent<LastDawn.Cinematics.CinematicEvents>();
            Assert.IsTrue(ending.IsPlaying, "empieza la cinemática de salida");
            Assert.IsTrue(_p.Door.IsOpen, "la puerta queda abierta");
        }

        [UnityTest]
        public IEnumerator OnlyOnePlayerThrough_DoesNotComplete()
        {
            yield return Setup(escapeWindow: 2f);
            yield return OpenDoorFast();
            // Solo Alex cruza; Eva se queda lejos.
            Place(Eva, PlateX - 3f, Floor);
            AlexIn.move = 1f;
            yield return new WaitForSeconds(1.5f);
            AlexIn.move = 0f;
            Assert.AreNotEqual(CounterweightState.Completed, _p.State);
            Assert.Less(Alex.transform.position.x, _p.DoorRightX, "el límite invisible no deja seguir hacia el exterior");
        }

        // 7. Si no consiguen escapar, la puerta se cierra y el puzle se reinicia (nadie se queda fuera ni atrapado).
        [UnityTest]
        public IEnumerator NoEscapeInTime_DoorCloses_PlayersReturnedInside_PuzzleResets()
        {
            yield return Setup(escapeWindow: 1.5f);
            var warned = false;
            _p.CloseWarningStarted += () => warned = true;
            yield return OpenDoorFast();
            // Alex se queda bajo la puerta cuando se acaba el tiempo.
            Place(Alex, _p.EscapeLineX + 0.1f, Floor);
            Place(Eva, PlateX - 3f, Floor);
            yield return WaitFor(() => _p.State == CounterweightState.DoorClosing, 3f);
            Assert.IsTrue(warned, "aviso de cierre antes de cerrarse");
            Assert.AreEqual(CounterweightState.DoorClosing, _p.State);
            Assert.Less(Alex.transform.position.x, _p.DoorLeftX, "vuelve al interior");
            yield return WaitFor(() => _p.State == CounterweightState.Idle, 3f);
            Assert.AreEqual(CounterweightState.Idle, _p.State);
            Assert.IsTrue(_p.Door.IsClosed);
            Assert.IsTrue(_p.Door.GetComponent<Collider2D>().enabled, "la puerta vuelve a bloquear el paso");
            Assert.AreEqual("LD_Palanca_V2", _p.Lever.transform.Find("Arte").GetComponent<SpriteRenderer>().sprite.name);
        }

        // 8. El puzle se puede repetir varias veces sin errores.
        [UnityTest]
        public IEnumerator Puzzle_CanBeRepeated_ThenCompleted()
        {
            yield return Setup(escapeWindow: 1f);
            for (var round = 0; round < 2; round++)
            {
                yield return OpenDoorFast();
                Place(Eva, PlateX - 3f, Floor);
                yield return WaitFor(() => _p.State == CounterweightState.Idle, 4f);
                Assert.AreEqual(CounterweightState.Idle, _p.State, $"ronda {round}: reinicio limpio");
                Assert.IsTrue(_p.Door.IsClosed);
            }
            _cfg.escapeWindow = 8f;
            yield return OpenDoorFast();
            yield return EscapeThroughBlastDoor(8f);
            Assert.AreEqual(CounterweightState.Completed, _p.State, "tras repetirlo, se completa");
        }

        // Interrupción inesperada: desactivar el mecanismo a mitad lo devuelve al inicio.
        [UnityTest]
        public IEnumerator Interruption_ResetsTheMechanism()
        {
            yield return Setup();
            _cfg.doorOpenDuration = 3f;
            Place(Eva, PlateX, Floor);
            Place(Alex, LeverX, Floor);
            yield return new WaitForSeconds(0.15f);
            AlexIn.interactHeld = true;
            yield return WaitFor(() => _p.State == CounterweightState.DoorOpening, 3f);
            AlexIn.interactHeld = false;
            _p.enabled = false;
            Assert.AreEqual(CounterweightState.Idle, _p.State);
            Assert.IsTrue(_p.Door.IsClosed);
            _p.enabled = true;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(CounterweightState.PlatePressed, _p.State, "funciona de nuevo con Eva en la placa");
        }

        [UnityTest]
        public IEnumerator Counterweight_DropsAsTheDoorRises()
        {
            yield return Setup();
            var weight = _p.transform.Find("Contrapeso");
            var chain = _p.transform.Find("Cadena").GetComponent<SpriteRenderer>();
            var restY = weight.position.y;
            var restChain = chain.size.y;
            yield return OpenDoorFast();
            yield return null;
            Assert.Less(weight.position.y, restY - 1f, "el contrapeso baja");
            Assert.Greater(chain.size.y, restChain + 1f, "la cadena se alarga");
        }
    }
}
