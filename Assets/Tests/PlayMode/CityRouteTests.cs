using System.Collections;
using LastDawn.Combat;
using LastDawn.Hazards;
using LastDawn.Input;
using LastDawn.Interaction;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>
    /// Recorrido del Nivel 2 con los dos protagonistas simulados: tramos a pie (saltando huecos y obstáculos), los
    /// saltos uno a uno del ascenso vertical del edificio y los pasos que requieren cooperación o una ruta concreta.
    /// Los protagonistas son invulnerables y no hay enemigos en estas pruebas: lo que se comprueba es que el camino existe.
    /// </summary>
    public class CityRouteTests : CityTestBase
    {
        IEnumerator Setup(float x, float y = 0f)
        {
            yield return LoadLevel();
            foreach (var m in new[] { Alex, Eva })
                m.GetComponent<Health>().Configure(Team.Players, 100000f, 1f);
            // Solo el camino: el combate tiene sus propias pruebas (los golpes bloquean el control un instante).
            foreach (var g in Object.FindObjectsByType<LastDawn.Enemies.EnemyGroup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                foreach (var e in g.Members)
                    if (e != null) Object.Destroy(e.gameObject);
            PlaceAt(Alex, x, y);
            PlaceAt(Eva, x + 1.2f, y);
            yield return new WaitForSeconds(0.2f);
        }

        void AssertReached(float x, string where)
        {
            Assert.GreaterOrEqual(Alex.transform.position.x, x, "Alex: " + where);
            Assert.GreaterOrEqual(Eva.transform.position.x, x, "Eva: " + where);
            Assert.IsFalse(Alex.GetComponent<Health>().IsDead || Eva.GetComponent<Health>().IsDead, "nadie cae a un abismo: " + where);
        }

        /// <summary>Salta desde el borde de una plataforma hacia otra y comprueba que aterriza encima.</summary>
        IEnumerator Hop(PlayerMotor m, ScriptedPlayerInput input, float fromX, float fromTop, float toX, float toTop, string label)
        {
            PlaceAt(m, fromX, fromTop);
            yield return Until(() => m.IsGrounded, 0.5f);
            var dir = Mathf.Sign(toX - fromX);
            input.move = dir;
            input.PressJump();
            for (var t = 0f; t < 1.6f && (t < 0.15f || !m.IsGrounded); t += Time.deltaTime)
            {
                // Suelta la dirección al llegar sobre el centro del destino (no sigue de largo).
                if ((m.transform.position.x - toX) * dir >= 0f) input.move = 0f;
                yield return null;
            }
            input.move = 0f;
            yield return new WaitForSeconds(0.05f);
            Assert.AreEqual(toTop, m.transform.position.y, 0.25f, $"{label}: aterriza a la altura de destino (x={m.transform.position.x:F2})");
        }

        [UnityTest]
        public IEnumerator Sector1_OnFoot_ByTheIndividualRoute()
        {
            yield return Setup(6f);
            yield return RunBothTo(82f, 40f);
            AssertReached(82f, "sector 1 hasta las calles");
        }

        [UnityTest]
        public IEnumerator Sector2_StreetsUpToTheCar_ThenPushIt()
        {
            yield return Setup(84f);
            yield return RunBothTo(144f, 40f);
            AssertReached(144f, "calles y encuentros");
            // Plataformas sobre el socavón y hasta el automóvil.
            yield return RunBothTo(158f, 15f);
            AssertReached(155f, "hasta el automóvil");
            var mech = Named<CoopDriveMechanism>("Automovil_Cooperativo");
            var x = mech.GetComponentInChildren<Interactable>().transform.position.x;
            PlaceAt(Alex, x - 0.5f, 0f);
            PlaceAt(Eva, x + 0.5f, 0f);
            yield return HoldCoop(AlexIn, EvaIn, 3.6f);
            Assert.IsTrue(mech.IsComplete);
            yield return RunBothTo(176f, 15f);
            AssertReached(176f, "calle libre tras el automóvil");
        }

        [UnityTest]
        public IEnumerator Sector3_DistrictCollapsesAndCorridor()
        {
            yield return Setup(184f);
            yield return RunBothTo(256f, 60f);
            AssertReached(256f, "distrito, columna derrumbada y socavón");
            yield return RunBothTo(264.5f, 10f);
            // Viga: Alex la sujeta y pasa Eva; después Eva la sujeta desde el otro lado y pasa Alex.
            var left = Named<Interactable>("Viga_Puesto_Izquierdo");
            var right = Named<Interactable>("Viga_Puesto_Derecho");
            var gate = Named<BeamGate>("Viga_Cooperativa");
            PlaceAt(Alex, left.transform.position.x, 0f);
            PlaceAt(Eva, left.transform.position.x + 1f, 0f);
            yield return new WaitForSeconds(0.2f);
            AlexIn.interactHeld = true;
            yield return Until(() => gate.State == BeamState.Up, 2f);
            EvaIn.move = 1f;
            yield return Until(() => Eva.transform.position.x >= right.transform.position.x, 4f);
            EvaIn.move = 0f;
            EvaIn.interactHeld = true;
            yield return new WaitForSeconds(0.3f);
            AlexIn.interactHeld = false;
            AlexIn.move = 1f;
            yield return Until(() => Alex.transform.position.x >= right.transform.position.x + 0.5f, 4f);
            AlexIn.move = 0f;
            EvaIn.interactHeld = false;
            Assert.GreaterOrEqual(Alex.transform.position.x, right.transform.position.x, "se intercambian y pasan los dos");
            yield return RunBothTo(283f, 10f);
            AssertReached(282f, "pasillo hasta el hueco del edificio");
        }

        [UnityTest]
        public IEnumerator Sector3_VerticalClimb_EveryJumpLands()
        {
            yield return Setup(283f);
            // Plataformas (centro, borde superior, ancho) en el orden del ascenso.
            var steps = new[]
            {
                (283.5f, 0f, 1f), (285f, 2f, 2.6f), (289.2f, 3.8f, 2.4f), (293.6f, 5.4f, 2.6f), (297.2f, 7f, 2.6f),
                (293.4f, 8.8f, 2.4f), (289.6f, 10.6f, 2.6f), (292.9f, 12.4f, 2.4f), (298f, 14f, 3f),
            };
            for (var i = 0; i < steps.Length - 1; i++)
            {
                var (fx, fy, fw) = steps[i];
                var (tx, ty, _) = steps[i + 1];
                var dir = Mathf.Sign(tx - fx);
                var from = fx + dir * Mathf.Max(0f, fw * 0.5f - 0.45f);
                yield return Hop(Alex, AlexIn, from, fy, tx, ty, $"salto {i + 1}");
            }
            Assert.Greater(Alex.transform.position.y, 13.5f, "llega a la azotea");
        }

        [UnityTest]
        public IEnumerator Sector3_DescentRampAndFinalAccess()
        {
            yield return Setup(305f, 14f);
            yield return RunBothTo(357f, 40f);
            AssertReached(357f, "rampa rota y pasaje final hasta la autopista");
        }

        [UnityTest]
        public IEnumerator Sector4_GapsDebrisAndTheRampOrTunnel()
        {
            yield return Setup(357f);
            yield return RunBothTo(416f, 40f);
            AssertReached(415f, "encuentros y huecos de la carretera");
            // El derrumbe ambiental bloquea el suelo: se sigue por las plataformas.
            var blocker = Named<FallingDebris>("Derrumbe_Bloquea_Paso");
            blocker.Trigger();
            yield return Until(() => blocker.State == FallingHazardState.Landed, 4f);
            yield return Hop(Alex, AlexIn, 419.5f, 0f, 421.2f, 2.2f, "a la primera plataforma");
            yield return Hop(Alex, AlexIn, 422.2f, 2.2f, 425.8f, 4f, "a la segunda plataforma");
            AlexIn.move = 1f;
            yield return Until(() => Alex.transform.position.x > 430f && Alex.IsGrounded, 4f);
            AlexIn.move = 0f;
            Assert.Greater(Alex.transform.position.x, 430f, "pasa el derrumbe por arriba");
            PlaceAt(Eva, 430f, 0f);
            yield return RunBothTo(458f, 20f);
            Assert.Greater(Alex.transform.position.y, 3.4f, "sube al desnivel por el túnel y los escalones");
            yield return RunBothTo(479f, 20f);
            AssertReached(478f, "revelación y rampa de concreto hasta la autopista");
            Assert.Greater(Alex.transform.position.y, 6.5f, "en la autopista elevada");
        }

        [UnityTest]
        public IEnumerator Sector5_HighwayToTheArena()
        {
            yield return Setup(479f, 7f);
            yield return RunBothTo(578f, 70f);
            AssertReached(577f, "autopista: huecos, fragmentos, vehículos y barreras");
            yield return RunBothTo(586f, 20f);
            var chase = Object.FindFirstObjectByType<CollapseChase>();
            yield return Until(() => chase.Started, 12f);
            yield return RunBothTo(604f, 15f);
            AssertReached(603f, "escapan del gran derrumbe");
            // Pueden seguir cayendo desde la calzada rota: se espera a que toquen el suelo de la arena.
            yield return Until(() => Alex.IsGrounded && Eva.IsGrounded, 3f);
            Assert.Less(Alex.transform.position.y, 1f, "llegan a la arena de Alfa");
        }
    }
}
