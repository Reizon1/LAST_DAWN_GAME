using System.Collections;
using System.Linq;
using LastDawn.Cinematics;
using LastDawn.Combat;
using LastDawn.Core;
using LastDawn.Enemies;
using LastDawn.Hazards;
using LastDawn.Interaction;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>Base de las pruebas sobre la escena real del Nivel 2 (La Ciudad Muerta).</summary>
    public abstract class CityTestBase : LevelTestBase
    {
        protected override string SceneName => "Nivel2_Ciudad";

        protected override void SkipSceneCinematics()
        {
            foreach (var a in Object.FindObjectsByType<SurfaceArrival>(FindObjectsSortMode.None)) a.FinishImmediatelyForTests();
            foreach (var s in Object.FindObjectsByType<CameraSequence>(FindObjectsSortMode.None))
                if (s.IsPlaying) s.FinishImmediatelyForTests();
        }

        protected static T Named<T>(string name) where T : Component =>
            Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(c => c.name == name);

        protected static void PlaceAt(PlayerMotor m, float x, float y) => Place(m, x, y + 0.05f);

        protected static IEnumerator Until(System.Func<bool> condition, float timeout)
        {
            for (var t = 0f; t < timeout && !condition(); t += Time.deltaTime) yield return null;
        }
    }

    /// <summary>
    /// Nivel 2: jefe Alfa, Bat y Slime, mecanismos cooperativos y sus rutas alternativas, derrumbes y reinicio completo.
    /// </summary>
    public class CityLevelTests : CityTestBase
    {
        // ------------------------------------------------------------------------------------------------- Alfa

        [UnityTest]
        public IEnumerator Alpha_OpensFromTheChest_TransformsAtHalf_AndDiesForGood()
        {
            yield return LoadLevel();
            var boss = Object.FindFirstObjectByType<AlphaBoss>();
            Assert.AreEqual(AlphaState.Dormant, boss.State, "empieza como un cofre cerrado (IDLE CLOSED)");
            Assert.AreEqual("IDLE CLOSED", boss.CurrentAnimation);
            var states = new System.Collections.Generic.List<AlphaState>();
            boss.StateChanged += s => states.Add(s);

            PlaceAt(Alex, boss.transform.position.x - 5f, 0f);
            PlaceAt(Eva, boss.transform.position.x - 9f, 0f);
            yield return Until(() => boss.FightStarted, 5f);
            Assert.IsTrue(boss.FightStarted, "tras la apertura empieza el combate");
            CollectionAssert.IsSubsetOf(new[] { AlphaState.Opening, AlphaState.Revealed }, states, "OPENINIG y después IDLE OPEN");
            Assert.IsTrue(Alex.ControlEnabled, "devuelve el control al empezar el combate");

            // Los protagonistas se apartan para que no les ataque durante la prueba.
            PlaceAt(Alex, 600f, 0f);
            PlaceAt(Eva, 600.5f, 0f);
            var h = boss.Health;
            h.TakeDamage(new DamageInfo(h.Max * 0.55f, Team.Players, boss.transform.position));
            Assert.AreEqual(AlphaState.Transforming, boss.State, "se transforma al bajar de la mitad de vida");
            Assert.AreEqual("TRANSFORM", boss.CurrentAnimation);
            yield return Until(() => boss.Transformed, 3f);
            Assert.IsTrue(boss.Transformed, "termina la transformación");
            Assert.Contains(boss.CurrentAnimation, new[] { "IDLE TRANSFORMED", "WALK", "ATACK1", "ATTACK2" });

            h.TakeDamage(new DamageInfo(h.Max, Team.Players, boss.transform.position));
            Assert.AreEqual(AlphaState.Dead, boss.State);
            Assert.AreEqual("DEATH", boss.CurrentAnimation);
            var alexHp = Alex.GetComponent<Health>().Current;
            PlaceAt(Alex, boss.transform.position.x - 1.5f, 0f);
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(alexHp, Alex.GetComponent<Health>().Current, "muerto no ataca");
            Assert.AreEqual(AlphaState.Dead, boss.State);
            var completion = Object.FindFirstObjectByType<LevelCompletion>();
            yield return Until(() => completion.IsCompleted, 4f);
            Assert.IsTrue(completion.IsCompleted, "la derrota de Alfa cierra el nivel");
            Assert.AreEqual(2, completion.LevelNumber);
        }

        [UnityTest]
        public IEnumerator Alpha_AttacksAndHurtsAPlayerInReach()
        {
            yield return LoadLevel();
            var boss = Object.FindFirstObjectByType<AlphaBoss>();
            PlaceAt(Alex, boss.transform.position.x - 4f, 0f);
            PlaceAt(Eva, boss.transform.position.x - 4.5f, 0f);
            yield return Until(() => boss.FightStarted, 5f);
            var hp = Alex.GetComponent<Health>();
            var eva = Eva.GetComponent<Health>();
            yield return Until(() => hp.Current < hp.Max || eva.Current < eva.Max, 8f);
            Assert.IsTrue(hp.Current < hp.Max || eva.Current < eva.Max, "ATACK1 o ATTACK2 alcanzan a un protagonista cercano");
        }

        // ---------------------------------------------------------------------------------------- Bat y Slime

        [UnityTest]
        public IEnumerator HiddenEnemies_ExposeTheirHealth_BeforeTheirEncounter()
        {
            yield return LoadLevel();
            // Los Bat y Slime esperan desactivados a su encuentro: su vida debe estar disponible igualmente
            // (los ganchos de audio se suscriben al empezar el nivel).
            foreach (var bat in Object.FindObjectsByType<BatBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                Assert.IsNotNull(bat.Health, bat.name);
            foreach (var slime in Object.FindObjectsByType<EnemyBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                Assert.IsNotNull(slime.Health, slime.name);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Bat_WakesDivesAndHurts_ThenDiesAndFalls()
        {
            yield return LoadLevel();
            var group = Named<EnemyGroup>("S2_Encuentro_Bat");
            group.Activate();
            var bat = group.Members[0].GetComponent<BatBrain>();
            Assert.AreEqual(BatState.Hanging, bat.State, "cuelga de la estructura");
            PlaceAt(Alex, bat.transform.position.x - 2f, 0f);
            PlaceAt(Eva, bat.transform.position.x - 12f, 0f);
            yield return Until(() => bat.State == BatState.Flying, 3f);
            Assert.AreEqual(BatState.Flying, bat.State, "despierta al acercarse");
            var hp = Alex.GetComponent<Health>();
            yield return Until(() => hp.Current < hp.Max, 8f);
            Assert.Less(hp.Current, hp.Max, "el picado alcanza al protagonista");

            bat.Health.TakeDamage(new DamageInfo(999f, Team.Players, bat.transform.position));
            Assert.AreEqual(BatState.Dead, bat.State);
            var y0 = bat.transform.position.y;
            yield return new WaitForSeconds(1f);
            if (bat != null) Assert.Less(bat.transform.position.y, y0 - 0.5f, "el cuerpo cae al suelo");
        }

        [UnityTest]
        public IEnumerator Slime_AppearsWhenReached_ChasesAndAttacks()
        {
            yield return LoadLevel();
            var group = Named<EnemyGroup>("S2_Encuentro_Slim1");
            Assert.IsFalse(group.Members[0].gameObject.activeSelf, "oculto hasta llegar");
            PlaceAt(Alex, 91f, 0f);
            PlaceAt(Eva, 88f, 0f);
            yield return Until(() => group.Activated, 1f);
            Assert.IsTrue(group.Activated);
            var hp = Alex.GetComponent<Health>();
            yield return Until(() => hp.Current < hp.Max, 10f);
            Assert.Less(hp.Current, hp.Max, "el Slime se acerca y ataca");
        }

        // ------------------------------------------------------------------------------- cooperación y rutas

        [UnityTest]
        public IEnumerator Car_MovesOnlyWhenBothPush_AndOpensTheStreet()
        {
            yield return LoadLevel();
            var mech = Named<CoopDriveMechanism>("Automovil_Cooperativo");
            var station = mech.GetComponentInChildren<Interactable>();
            var x = station.transform.position.x;
            PlaceAt(Alex, x - 0.6f, 0f);
            PlaceAt(Eva, x + 0.4f, 0f);
            yield return new WaitForSeconds(0.2f);
            AlexIn.interactHeld = true;
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(0f, mech.Normalized, 0.001f, "uno solo no lo mueve");
            EvaIn.interactHeld = true;
            yield return Until(() => mech.IsComplete, 8f);
            AlexIn.interactHeld = EvaIn.interactHeld = false;
            Assert.IsTrue(mech.IsComplete, "los dos juntos lo desplazan");
            var car = mech.GetComponentInChildren<DrivenMotion>().GetComponent<Collider2D>();
            Assert.LessOrEqual(car.bounds.max.y, 0.15f, "queda en el socavón, a ras de la calle");
            yield return WalkBothTo(172f, 8f);
            Assert.GreaterOrEqual(Alex.transform.position.x, 172f, "la calle queda libre");
        }

        [UnityTest]
        public IEnumerator Car_AlternativeRoute_OverTheCollapsedBuilding()
        {
            yield return LoadLevel();
            var mech = Named<CoopDriveMechanism>("Automovil_Cooperativo");
            PlaceAt(Alex, 153.2f, 2.4f);
            PlaceAt(Eva, 151.5f, 0f);
            yield return new WaitForSeconds(0.3f);
            AlexIn.move = 1f;
            EvaIn.move = 1f;
            AlexIn.PressJump();
            yield return Until(() => Alex.transform.position.x > 173f, 8f);
            AlexIn.move = EvaIn.move = 0f;
            Assert.Greater(Alex.transform.position.x, 173f, "se rodea por encima del edificio derrumbado");
            Assert.IsFalse(mech.IsComplete);
        }

        [UnityTest]
        public IEnumerator MetalRamp_DeploysWithBoth_AndCanBeWalkedUp()
        {
            yield return LoadLevel();
            var mech = Named<CoopDriveMechanism>("Rampa_Metalica");
            var x = mech.GetComponentInChildren<Interactable>().transform.position.x;
            PlaceAt(Alex, x - 0.5f, 0f);
            PlaceAt(Eva, x + 0.5f, 0f);
            yield return new WaitForSeconds(0.2f);
            yield return HoldCoop(AlexIn, EvaIn, 0.8f);
            Assert.IsFalse(mech.IsComplete);
            Assert.Greater(mech.Normalized, 0.1f, "avanza mientras empujan los dos");
            yield return HoldCoop(AlexIn, EvaIn, 3f);
            Assert.IsTrue(mech.IsComplete, "queda desplegada");
            PlaceAt(Alex, x, 0f);
            yield return new WaitForSeconds(0.2f);
            AlexIn.move = 1f;
            yield return Until(() => Alex.transform.position.x > 440f, 6f);
            AlexIn.move = 0f;
            Assert.Greater(Alex.transform.position.x, 440f, "sube por la rampa");
            Assert.Greater(Alex.transform.position.y, 3.4f, "hasta lo alto del desnivel");
        }

        [UnityTest]
        public IEnumerator MetalRamp_AlternativeRoute_TunnelAndRubbleSteps()
        {
            yield return LoadLevel();
            PlaceAt(Alex, 441f, 0f);
            PlaceAt(Eva, 442f, 0f);
            yield return WalkBothTo(458f, 10f);
            Assert.GreaterOrEqual(Alex.transform.position.x, 458f);
            Assert.Greater(Alex.transform.position.y, 3.4f, "sube por los escalones de escombros sin la rampa");
        }

        [UnityTest]
        public IEnumerator Beam_HeldByOne_LetsThePartnerPass_AndFallsAfterAWarning()
        {
            yield return LoadLevel();
            var gate = Named<BeamGate>("Viga_Cooperativa");
            var left = Named<Interactable>("Viga_Puesto_Izquierdo");
            PlaceAt(Alex, left.transform.position.x, 0f);
            PlaceAt(Eva, left.transform.position.x + 1.2f, 0f);
            yield return new WaitForSeconds(0.2f);
            AlexIn.interactHeld = true;
            yield return Until(() => gate.State == BeamState.Up, 2f);
            Assert.AreEqual(BeamState.Up, gate.State, "sujeta, la viga sube");
            EvaIn.move = 1f;
            yield return Until(() => Eva.transform.position.x > 271.5f, 4f);
            EvaIn.move = 0f;
            Assert.Greater(Eva.transform.position.x, 271.5f, "el compañero pasa por debajo");
            AlexIn.interactHeld = false;
            yield return Until(() => gate.State == BeamState.Warning, 1f);
            Assert.AreEqual(BeamState.Warning, gate.State, "avisa antes de caer");
            yield return Until(() => gate.State == BeamState.Down, 3f);
            Assert.AreEqual(BeamState.Down, gate.State, "vuelve a bloquear el pasillo");
        }

        [UnityTest]
        public IEnumerator Beam_QuickPass_HurtsWhoeverIsUnderneath()
        {
            yield return LoadLevel();
            var gate = Named<BeamGate>("Viga_Cooperativa");
            var left = Named<Interactable>("Viga_Puesto_Izquierdo");
            PlaceAt(Alex, left.transform.position.x, 0f);
            PlaceAt(Eva, 262.5f, 0f);
            yield return new WaitForSeconds(0.2f);
            AlexIn.PressInteract();
            yield return Until(() => gate.State == BeamState.Up, 2f);
            Assert.AreEqual(BeamState.Up, gate.State, "paso rápido: sube unos segundos");
            PlaceAt(Eva, 268f, 0f);
            var hp = Eva.GetComponent<Health>();
            yield return Until(() => gate.State == BeamState.Down, 6f);
            Assert.Less(hp.Current, hp.Max, "al caer, hace daño a quien está debajo");
            Assert.That(Mathf.Abs(Eva.transform.position.x - 268f), Is.GreaterThan(1.4f), "y lo aparta");
        }

        [UnityTest]
        public IEnumerator Beam_AlternativeRoute_ThroughTheBasement()
        {
            yield return LoadLevel();
            PlaceAt(Alex, 263f, -2.6f);
            PlaceAt(Eva, 264f, -2.6f);
            yield return WalkBothTo(276f, 10f);
            Assert.GreaterOrEqual(Alex.transform.position.x, 276f, "el sótano rodea la viga");
            Assert.Greater(Alex.transform.position.y, -0.2f, "y se sale al pasillo");
        }

        [UnityTest]
        public IEnumerator Boost_OneHelps_ThePartnerReachesTheHighPlatform()
        {
            yield return LoadLevel();
            var boost = Object.FindFirstObjectByType<BoostSupport>();
            var x = boost.transform.position.x;
            // Sin ayuda no se llega.
            PlaceAt(Alex, x, 0f);
            PlaceAt(Eva, x - 3f, 0f);
            yield return new WaitForSeconds(0.2f);
            AlexIn.move = 1f;
            AlexIn.PressJump();
            yield return new WaitForSeconds(1.2f);
            AlexIn.move = 0f;
            Assert.Less(Alex.transform.position.y, 3f, "un salto normal no alcanza la plataforma elevada (3,4 u)");

            PlaceAt(Eva, x, 0f);
            PlaceAt(Alex, x - 2f, 0f);
            yield return Until(() => Eva.IsGrounded && Mathf.Abs(Eva.Velocity.y) < 0.01f, 1f);
            EvaIn.interactHeld = true;
            yield return new WaitForSeconds(0.2f);
            Assert.IsTrue(boost.Active, "Eva hace de apoyo");
            PlaceAt(Alex, x, 1.8f);
            yield return Until(() => Alex.IsGrounded, 1f);
            var support = boost.GetComponentsInChildren<Collider2D>(true).First(col => col.name == "Apoyo");
            Assert.IsTrue(Alex.IsGrounded, $"Alex se sostiene sobre el apoyo (y={Alex.transform.position.y:F2}, vel={Alex.Velocity}, apoyo={boost.Helper?.name}, " +
                $"soporte={support.transform.position} activo={support.gameObject.activeInHierarchy} cuerpo={Alex.Body.bodyType} simulado={Alex.Body.simulated} eva={Eva.transform.position})");
            var boosted = 0;
            boost.Boosted += _ => boosted++;
            var jumps = 0;
            Alex.Jumped += () => jumps++;
            AlexIn.PressJump();
            AlexIn.move = 1f;
            var peak = 0f;
            var peakX = 0f;
            for (var t = 0f; t < 2f && !(Alex.transform.position.y > 3.3f && Alex.IsGrounded); t += Time.deltaTime)
            {
                if (Alex.transform.position.y > peak) { peak = Alex.transform.position.y; peakX = Alex.transform.position.x; }
                yield return null;
            }
            AlexIn.move = 0f;
            EvaIn.interactHeld = false;
            Assert.Greater(Alex.transform.position.y, 3.3f, $"con el apoyo alcanza la plataforma (saltos={jumps} impulsos={boosted} pico={peak:F2} en x={peakX:F2} final x={Alex.transform.position.x:F2})");
        }

        // ------------------------------------------------------------------------------------------- derrumbes

        [UnityTest]
        public IEnumerator ProximityCollapse_ChangesThePath_WithoutDamage()
        {
            yield return LoadLevel();
            var collapse = Object.FindFirstObjectByType<ProximityCollapse>();
            PlaceAt(Alex, collapse.transform.position.x - 2.5f, 0f);
            PlaceAt(Eva, collapse.transform.position.x - 4f, 0f);
            yield return Until(() => collapse.State == CollapseState.Warning, 1f);
            Assert.AreEqual(CollapseState.Warning, collapse.State, "avisa al acercarse");
            Assert.IsTrue(collapse.GetComponent<StructureWarning>().Active);
            yield return Until(() => collapse.State == CollapseState.Collapsed, 4f);
            Assert.AreEqual(CollapseState.Collapsed, collapse.State);
            Assert.AreEqual(100f, Alex.GetComponent<Health>().Current, "no hace daño");
            yield return WalkBothTo(collapse.transform.position.x + 6f, 6f);
            Assert.Greater(Alex.transform.position.x, collapse.transform.position.x + 5f, "se puede seguir por encima de los restos");
        }

        [UnityTest]
        public IEnumerator WeightPlatform_GivesWay_AndComesBack()
        {
            yield return LoadLevel();
            var platform = Named<WeightCollapsePlatform>("Plataforma_Debil_1");
            var top = platform.GetComponent<Collider2D>().bounds.max.y;
            PlaceAt(Alex, platform.transform.position.x, top);
            PlaceAt(Eva, 240f, 0f);
            yield return Until(() => platform.IsWarning, 2f);
            Assert.IsTrue(platform.IsWarning, "con el peso empieza a ceder (grietas, temblor, crujidos)");
            yield return Until(() => platform.IsBroken, 3f);
            Assert.IsTrue(platform.IsBroken, "cede");
            yield return Until(() => !platform.IsBroken, 10f);
            Assert.IsFalse(platform.IsBroken, "vuelve a su sitio: el camino nunca queda cortado");
        }

        [UnityTest]
        public IEnumerator HighwayCollapse_SegmentsFallBehind_AndBothReachTheArena()
        {
            yield return LoadLevel();
            var chase = Object.FindFirstObjectByType<CollapseChase>();
            PlaceAt(Alex, 583f, 7f);
            PlaceAt(Eva, 584f, 7f);
            yield return Until(() => chase.Started, 12f);
            Assert.IsTrue(chase.Started, "tras la secuencia de cámara empieza el derrumbe");
            yield return WalkBothTo(603f, 8f);
            yield return Until(() => chase.FallenSegments > 0, 6f);
            Assert.Greater(chase.FallenSegments, 0, "los tramos caen");
            Assert.IsFalse(Alex.GetComponent<Health>().IsDead || Eva.GetComponent<Health>().IsDead, "se escapa corriendo");
            Assert.Less(Alex.transform.position.y, 1f, "caen a la arena de Alfa");
        }

        // --------------------------------------------------------------------------------------------- reinicio

        [UnityTest]
        public IEnumerator Death_RestartsTheWholeLevel_EnemiesMechanismsAndBoss()
        {
            yield return LoadLevel();
            // Cambios de estado: automóvil empujado, encuentro activado, Alfa despierto.
            var mech = Named<CoopDriveMechanism>("Automovil_Cooperativo");
            var x = mech.GetComponentInChildren<Interactable>().transform.position.x;
            PlaceAt(Alex, x - 0.5f, 0f);
            PlaceAt(Eva, x + 0.5f, 0f);
            yield return new WaitForSeconds(0.2f);
            yield return HoldCoop(AlexIn, EvaIn, 1.2f);
            Assert.Greater(mech.Normalized, 0f);
            Named<EnemyGroup>("S2_Encuentro_Slim1").Activate();

            Alex.GetComponent<Health>().Kill();
            var flow = LevelFlow.Instance;
            yield return Until(() => flow.IsDefeated, 1f);
            Assert.IsTrue(flow.IsDefeated, "cualquiera que muera derrota a los dos");
            flow.Restart();
            yield return null;
            yield return null;
            Assert.AreEqual("Nivel2_Ciudad", SceneManager.GetActiveScene().name);
            Assert.AreEqual(0f, Named<CoopDriveMechanism>("Automovil_Cooperativo").Normalized, "el automóvil vuelve a su sitio");
            Assert.IsFalse(Named<EnemyGroup>("S2_Encuentro_Slim1").Activated, "los enemigos vuelven a estar sin aparecer");
            Assert.AreEqual(AlphaState.Dormant, Object.FindFirstObjectByType<AlphaBoss>().State, "Alfa vuelve a ser un cofre");
            var alex = GameObject.Find("Alex").GetComponent<Health>();
            Assert.AreEqual(alex.Max, alex.Current, "vida completa");
        }
    }
}
