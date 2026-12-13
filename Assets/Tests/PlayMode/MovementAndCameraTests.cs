using System.Collections;
using LastDawn.CameraSystem;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class MovementAndCameraTests
    {
        TestWorld _world;

        [SetUp] public void SetUp() => _world = new TestWorld();
        [TearDown] public void TearDown() => _world.Destroy();

        [UnityTest]
        public IEnumerator Player_WalksThenRunsToRunSpeed()
        {
            _world.Ground(-50f, 200f);
            var (motor, input) = _world.Player("Alex", 0f, 0.05f);
            yield return new WaitForSeconds(0.3f);
            input.move = 1f;
            yield return new WaitForSeconds(0.15f);
            Assert.That(motor.HorizontalSpeed, Is.EqualTo(_world.Movement.walkSpeed).Within(0.3f), "camina primero");
            yield return new WaitForSeconds(0.8f);
            Assert.That(motor.HorizontalSpeed, Is.EqualTo(_world.Movement.runSpeed).Within(0.2f), "luego corre");
            Assert.AreEqual(1, motor.Facing);
        }

        [UnityTest]
        public IEnumerator Player_JumpReachesConfiguredHeight()
        {
            _world.Ground(-10f, 20f);
            var (motor, input) = _world.Player("Eva", 0f, 0.05f);
            yield return new WaitForSeconds(0.4f);
            Assert.IsTrue(motor.IsGrounded);
            var startY = motor.transform.position.y;
            input.PressJump();
            var peak = startY;
            for (var t = 0f; t < 1.5f; t += Time.fixedDeltaTime)
            {
                yield return new WaitForFixedUpdate();
                peak = Mathf.Max(peak, motor.Body.position.y);
            }
            Assert.That(peak - startY, Is.EqualTo(_world.Movement.jumpHeight).Within(0.15f));
            Assert.IsTrue(motor.IsGrounded, "vuelve al suelo");
        }

        [UnityTest]
        [TestCase("Alex", ExpectedResult = null)]
        [TestCase("Eva", ExpectedResult = null)]
        public IEnumerator WallContact_DoesNotAllowRepeatedAirJumps(string playerName)
        {
            var wall = new GameObject("Wall") { layer = Layer.Ground };
            wall.transform.SetParent(_world.Root.transform);
            wall.transform.position = new Vector3(1f, 0f, 0f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1f, 20f);
            var (motor, input) = _world.Player(playerName, 0f, 3f);
            input.move = 1f;
            var jumps = 0;
            motor.Jumped += () => jumps++;
            yield return new WaitForSeconds(0.25f);
            Assert.IsFalse(motor.IsGrounded, "el contacto lateral no es suelo");
            for (var i = 0; i < 8; i++)
            {
                input.PressJump();
                yield return new WaitForFixedUpdate();
            }
            Assert.AreEqual(0, jumps, "ninguno de los dos jugadores puede saltar en una pared");
        }

        [UnityTest]
        public IEnumerator Separation_NeverExceedsMax_LeaderStops()
        {
            _world.Ground(-50f, 200f);
            var (alex, alexIn) = _world.Player("Alex", 0f, 0.05f);
            var (eva, _) = _world.Player("Eva", 2f, 0.05f);
            var limiter = _world.Limiter(alex, eva);
            yield return new WaitForSeconds(0.3f);
            alexIn.move = -1f; // se aleja hacia la izquierda
            for (var t = 0f; t < 5f; t += Time.deltaTime)
            {
                yield return null;
                Assert.LessOrEqual(limiter.CurrentSeparation, _world.Camera.MaxSeparation + 0.05f);
            }
            Assert.That(limiter.CurrentSeparation, Is.EqualTo(_world.Camera.MaxSeparation).Within(0.1f));
            Assert.That(eva.transform.position.x, Is.EqualTo(2f).Within(0.01f), "el otro no se mueve ni se teletransporta");
        }

        [UnityTest]
        public IEnumerator Separation_LaggingPlayerCannotGoBackPastEdge()
        {
            _world.Ground(-50f, 200f);
            var (alex, alexIn) = _world.Player("Alex", 0f, 0.05f);
            var (eva, evaIn) = _world.Player("Eva", 0f, 0.05f);
            var limiter = _world.Limiter(alex, eva);
            yield return new WaitForSeconds(0.3f);
            evaIn.move = 1f;
            alexIn.move = -1f;
            yield return new WaitForSeconds(5f);
            Assert.LessOrEqual(limiter.CurrentSeparation, _world.Camera.MaxSeparation + 0.05f);
            Assert.IsTrue(alex.gameObject.activeSelf && eva.gameObject.activeSelf, "quedarse atrás nunca mata");
        }

        [UnityTest]
        public IEnumerator CameraTarget_KeepsBothPlayersInsideVisibleArea()
        {
            _world.Ground(-50f, 200f);
            var (alex, alexIn) = _world.Player("Alex", 0f, 0.05f);
            var (eva, _) = _world.Player("Eva", 1f, 0.05f);
            _world.Limiter(alex, eva);
            var target = new GameObject("Target").AddComponent<CoopCameraTarget>();
            target.transform.SetParent(_world.Root.transform);
            target.Configure(_world.Camera, alex.transform, eva.transform);
            yield return new WaitForSeconds(0.3f);
            alexIn.move = 1f;
            var half = _world.Camera.visibleWidth / 2f;
            for (var t = 0f; t < 6f; t += Time.deltaTime)
            {
                yield return null;
                var cx = target.transform.position.x;
                Assert.LessOrEqual(Mathf.Abs(alex.transform.position.x - cx), half, "Alex dentro de pantalla");
                Assert.LessOrEqual(Mathf.Abs(eva.transform.position.x - cx), half, "Eva dentro de pantalla");
            }
        }

        [UnityTest]
        public IEnumerator CameraTarget_LockVertical_IgnoresJumps()
        {
            _world.Ground(-50f, 200f);
            var (alex, alexIn) = _world.Player("Alex", 0f, 0.05f);
            var (eva, _) = _world.Player("Eva", 1f, 0.05f);
            _world.Camera.lockVertical = true;
            _world.Camera.fixedY = 3f;
            var target = new GameObject("Target").AddComponent<CoopCameraTarget>();
            target.transform.SetParent(_world.Root.transform);
            target.Configure(_world.Camera, alex.transform, eva.transform);
            yield return new WaitForSeconds(0.3f);
            alexIn.PressJump();
            var maxAlexY = alex.transform.position.y;
            for (var t = 0f; t < 1f; t += Time.deltaTime)
            {
                yield return null;
                maxAlexY = Mathf.Max(maxAlexY, alex.transform.position.y);
                Assert.AreEqual(3f, target.transform.position.y, 0.0001f, "la cámara no sube con el salto");
            }
            Assert.Greater(maxAlexY, 0.5f, "Alex llegó a saltar");
        }
    }
}
