using System.Collections;
using LastDawn.Combat;
using LastDawn.Config;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>Agacharse y disparo agachado de Alex contra enemigos bajos.</summary>
    public class CrouchTests
    {
        TestWorld _world;
        PlasmaPistolConfig _pistol;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _world.Ground(-20f, 40f);
            _pistol = ScriptableObject.CreateInstance<PlasmaPistolConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
            Object.Destroy(_pistol);
        }

        [UnityTest]
        public IEnumerator Crouch_WalksSlowly_DoesNotJump_AndLowersBody()
        {
            var (motor, input) = _world.Player("Eva", 0f, 0.05f);
            var capsule = motor.GetComponent<CapsuleCollider2D>();
            yield return new WaitForSeconds(0.3f);
            input.crouchHeld = true;
            input.move = 1f;
            var x0 = motor.transform.position.x;
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(motor.IsCrouching);
            Assert.AreEqual(_world.Movement.crouchWalkSpeed, motor.HorizontalSpeed, 0.05f, "agachado camina despacio");
            Assert.Greater(motor.transform.position.x, x0 + 0.3f, "avanza agachado");
            Assert.IsFalse(motor.IsRunning, "agachado no corre");
            Assert.AreEqual(_world.Movement.crouchHeight, capsule.size.y, 0.001f);
            input.PressJump();
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(motor.IsGrounded, "agachado no salta");
            input.move = -1f;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(-1, motor.Facing, "agachado puede girarse para apuntar");
            input.crouchHeld = false;
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(motor.IsCrouching);
            Assert.AreEqual(_world.Movement.standingHeight, capsule.size.y, 0.001f);
            Assert.Greater(motor.HorizontalSpeed, 0.5f, "de pie vuelve a caminar");
        }

        [UnityTest]
        [TestCase("Alex", ExpectedResult = null)]
        [TestCase("Eva", ExpectedResult = null)]
        public IEnumerator ReleasingCrouchUnderLowCeiling_KeepsColliderShortUntilClear(string playerName)
        {
            var ceiling = new GameObject("LowCeiling") { layer = Layer.Ground };
            ceiling.transform.SetParent(_world.Root.transform);
            ceiling.transform.position = new Vector3(1.5f, 1.5f, 0f);
            var ceilingCollider = ceiling.AddComponent<BoxCollider2D>();
            ceilingCollider.size = new Vector2(2.5f, 0.4f);
            var (motor, input) = _world.Player(playerName, -1f, 0.05f);
            var capsule = motor.GetComponent<CapsuleCollider2D>();
            yield return new WaitForSeconds(0.2f);
            input.crouchHeld = true;
            input.move = 1f;
            yield return new WaitForSeconds(1.6f);
            Assert.IsTrue(motor.IsCrouching, "entra agachado bajo el bloque");
            Assert.Greater(motor.transform.position.x, 0.6f);
            input.crouchHeld = false;
            yield return new WaitForSeconds(0.15f);
            Assert.IsTrue(motor.IsCrouching, "no se pone de pie dentro del bloque");
            Assert.Less(capsule.bounds.max.y, ceilingCollider.bounds.min.y);
            yield return new WaitForSeconds(2.1f);
            Assert.IsFalse(motor.IsCrouching, "se levanta al salir del bloque");
            Assert.AreEqual(_world.Movement.standingHeight, capsule.size.y, 0.001f);
        }

        Health LowEnemy(float x, float height)
        {
            var go = new GameObject("EnemigoBajo") { layer = Layer.Enemy };
            go.transform.SetParent(_world.Root.transform);
            go.transform.position = new Vector3(x, 0f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.3f, height);
            col.offset = new Vector2(0f, height / 2f);
            var h = go.AddComponent<Health>();
            h.Configure(Team.Enemies, 1000f, 0f);
            return h;
        }

        PlasmaPistol Pistol(LastDawn.Player.PlayerMotor motor)
        {
            var prefabGo = new GameObject("ProjectilePrefab") { layer = Layer.Projectile };
            prefabGo.transform.SetParent(_world.Root.transform);
            prefabGo.transform.position = new Vector3(1000f, 1000f, 0f);
            prefabGo.AddComponent<Rigidbody2D>();
            prefabGo.AddComponent<BoxCollider2D>().size = new Vector2(0.25f, 0.125f);
            var pistol = motor.gameObject.AddComponent<PlasmaPistol>();
            pistol.Configure(_pistol, prefabGo.AddComponent<PlasmaProjectile>());
            return pistol;
        }

        [UnityTest]
        [TestCase(0.7f, ExpectedResult = null)]   // rata mutada
        [TestCase(0.85f, ExpectedResult = null)]  // cucaracha gigante
        public IEnumerator Alex_StandingShotPassesOver_CrouchedShotHitsLowEnemy(float enemyHeight)
        {
            var (motor, input) = _world.Player("Alex", 0f, 0.05f);
            var pistol = Pistol(motor);
            var enemy = LowEnemy(5f, enemyHeight);
            yield return new WaitForSeconds(0.3f);

            input.PressAttack();
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(enemy.Max, enemy.Current, "de pie, la bala pasa por encima");

            input.crouchHeld = true;
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(motor.IsCrouching);
            input.PressAttack();
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(enemy.Max - _pistol.damage, enemy.Current, 0.01f, "agachado, la bala alcanza");
        }
    }
}
