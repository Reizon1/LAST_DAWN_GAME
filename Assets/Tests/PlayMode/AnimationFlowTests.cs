using System.Collections;
using LastDawn.Combat;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>
    /// Revisión de animaciones (nov. 2026) sobre la escena real: caminar agachado, aterrizar caminando, disparo con
    /// el arma levantada y mantenida, y tajo de Eva sincronizado con la lógica.
    /// </summary>
    public class AnimationFlowTests : LevelTestBase
    {
        static Animator Anim(Component player) => player.GetComponentInChildren<Animator>();

        static bool InState(Component player, string state) =>
            Anim(player).GetCurrentAnimatorStateInfo(0).IsName(state);

        static string StateName(Component player, params string[] candidates)
        {
            var info = Anim(player).GetCurrentAnimatorStateInfo(0);
            foreach (var c in candidates)
                if (info.IsName(c)) return c;
            return "otro";
        }

        IEnumerator FlatGround()
        {
            yield return LoadLevel();
            // Pasillo de la sección 2, sin obstáculos cerca de x = 20.
            Place(Alex, 20f);
            Place(Eva, 22f);
            yield return new WaitForSeconds(0.3f);
        }

        [UnityTest]
        public IEnumerator BothCanWalkCrouched_WithTheirCrouchWalkAnimation()
        {
            yield return FlatGround();
            AlexIn.crouchHeld = EvaIn.crouchHeld = true;
            yield return new WaitForSeconds(0.5f);
            var ax = Alex.transform.position.x;
            var ex = Eva.transform.position.x;
            AlexIn.move = EvaIn.move = 1f;
            yield return new WaitForSeconds(0.6f);
            Assert.IsTrue(Alex.IsCrouching && Eva.IsCrouching);
            Assert.Greater(Alex.transform.position.x, ax + 0.4f, "Alex avanza agachado");
            Assert.Greater(Eva.transform.position.x, ex + 0.4f, "Eva avanza agachada");
            Assert.IsTrue(InState(Alex, "Crouch_Walk"), "Alex: " + StateName(Alex, "Crouch", "Crouch_Start", "Crouch_End"));
            Assert.IsTrue(InState(Eva, "Crouch_Walk"), "Eva: " + StateName(Eva, "Crouch", "Crouch_Start", "Crouch_End"));
            AlexIn.move = EvaIn.move = 0f;
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(InState(Alex, "Crouch") && InState(Eva, "Crouch"), "quietos, vuelven al bucle agachado");
        }

        [UnityTest]
        public IEnumerator LandingWhileMoving_GoesStraightToWalkOrRun()
        {
            yield return FlatGround();
            foreach (var (m, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                input.move = 1f;
                yield return new WaitForSeconds(0.2f);
                input.PressJump();
                for (var t = 0f; t < 2f && (m.IsGrounded || m.Velocity.y > -0.1f); t += Time.deltaTime) yield return null;
                for (var t = 0f; t < 2f && !m.IsGrounded; t += Time.deltaTime) yield return null;
                Assert.IsTrue(m.IsGrounded, m.name + " aterriza");
                // Poco después de tocar el suelo (menos que el clip de aterrizaje, 0,25 s) ya camina o corre: no avanza
                // con la postura de aterrizaje. Se mide en tiempo: en el editor los fotogramas duran muy poco.
                yield return new WaitForSeconds(0.12f);
                var state = StateName(m, "Walk", "Run", "Land", "Idle");
                Assert.IsTrue(state == "Walk" || state == "Run", $"{m.name} tras aterrizar moviéndose está en {state}");
                input.move = 0f;
                yield return new WaitForSeconds(0.3f);
            }
        }

        [UnityTest]
        public IEnumerator Pistol_ShotLeavesOnceTheWeaponIsRaised()
        {
            yield return FlatGround();
            var pistol = Alex.GetComponent<PlasmaPistol>();
            var shots = 0;
            pistol.Fired += () => shots++;
            AlexIn.PressAttack();
            // A mitad de la subida (raiseTime = 0,1 s).
            yield return new WaitForSeconds(0.05f);
            Assert.IsTrue(pistol.IsAiming, "empieza a levantar el arma");
            Assert.AreEqual(0, shots, "todavía no ha salido el disparo");
            Assert.IsTrue(InState(Alex, "AimPistol"), "anima la subida: " + StateName(Alex, "Idle", "ShootPistol", "AimHold"));
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1, shots, "sale con el arma arriba");
        }

        [UnityTest]
        public IEnumerator Pistol_KeepsTheWeaponUpWhileFiring_AndLowersItAfterRelease()
        {
            yield return FlatGround();
            var pistol = Alex.GetComponent<PlasmaPistol>();
            var shots = 0;
            pistol.Fired += () => shots++;
            AlexIn.attackHeld = true;
            var lowered = false;
            for (var t = 0f; t < 1.5f; t += Time.deltaTime)
            {
                if (t > 0.3f && (InState(Alex, "ShootRecovery") || InState(Alex, "Idle"))) lowered = true;
                yield return null;
            }
            Assert.GreaterOrEqual(shots, 4, "mantener la tecla sigue disparando a la cadencia normal");
            Assert.IsFalse(lowered, "no baja el arma entre disparos");
            Assert.IsTrue(pistol.IsAiming);

            // Disparando a pulsaciones seguidas, tampoco baja el arma.
            AlexIn.attackHeld = false;
            for (var i = 0; i < 4; i++)
            {
                AlexIn.PressAttack();
                for (var t = 0f; t < 0.36f; t += Time.deltaTime)
                {
                    if (InState(Alex, "ShootRecovery") || InState(Alex, "Idle")) lowered = true;
                    yield return null;
                }
            }
            Assert.IsFalse(lowered, "pulsando seguido, el arma sigue arriba");

            // Al dejar de disparar, vuelve a su estado normal.
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(pistol.IsAiming);
            Assert.IsTrue(InState(Alex, "Idle"), "baja el arma: " + StateName(Alex, "AimHold", "ShootRecovery", "ShootPistol"));
        }

        [UnityTest]
        public IEnumerator Pistol_WhileWalking_AimsWithoutStopping()
        {
            yield return FlatGround();
            var pistol = Alex.GetComponent<PlasmaPistol>();
            AlexIn.move = 1f;
            yield return new WaitForSeconds(0.2f);
            AlexIn.attackHeld = true;
            yield return new WaitForSeconds(0.6f);
            Assert.Greater(Alex.HorizontalSpeed, 2f, "sigue caminando");
            var state = StateName(Alex, "AimWalk", "AimRun", "ShootWalk", "ShootRun");
            Assert.AreNotEqual("otro", state, "torso de apuntado sobre las piernas de la caminata");
            AlexIn.attackHeld = false;
            AlexIn.move = 0f;
            Assert.IsTrue(pistol.IsAiming);
        }

        [UnityTest]
        public IEnumerator EvaSlash_AnimationStartsWithTheAttack_NotAtTheImpact()
        {
            yield return FlatGround();
            var katana = Eva.GetComponent<KatanaAttack>();
            var impact = false;
            katana.Slashed += _ => impact = true;
            EvaIn.PressAttack();
            // Dentro de la anticipación (windup = 0,08 s).
            yield return new WaitForSeconds(0.04f);
            Assert.IsFalse(impact, "todavía en la anticipación");
            Assert.IsTrue(InState(Eva, "HorizontalSlash"), "la animación ya ha empezado");
            yield return new WaitForSeconds(0.2f);
            Assert.IsTrue(impact);
            yield return new WaitForSeconds(0.8f);
            Assert.IsTrue(InState(Eva, "Idle"), "vuelve a reposo");
        }
    }
}
