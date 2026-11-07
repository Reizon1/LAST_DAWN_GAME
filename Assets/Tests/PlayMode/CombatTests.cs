using System.Collections;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Core;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class CombatTests
    {
        TestWorld _world;
        PlayerHealthConfig _healthConfig;
        PlasmaPistolConfig _pistolConfig;
        KatanaConfig _katanaConfig;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _healthConfig = ScriptableObject.CreateInstance<PlayerHealthConfig>();
            _pistolConfig = ScriptableObject.CreateInstance<PlasmaPistolConfig>();
            _katanaConfig = ScriptableObject.CreateInstance<KatanaConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
            Object.Destroy(_healthConfig);
            Object.Destroy(_pistolConfig);
            Object.Destroy(_katanaConfig);
        }

        (PlayerMotor motor, Health health) CombatPlayer(string name, float x)
        {
            var (motor, _) = _world.Player(name, x, 0.05f);
            motor.gameObject.AddComponent<Health>();
            motor.gameObject.AddComponent<PlayerDamageReaction>().Configure(_healthConfig, null);
            motor.gameObject.AddComponent<PlayerDeath>();
            var health = motor.GetComponent<Health>();
            health.Configure(Team.Players, _healthConfig.maxHealth, _healthConfig.invulnerabilityTime);
            return (motor, health);
        }

        Health Dummy(float x, float hp = 1000f)
        {
            var go = new GameObject("Dummy") { layer = Layer.Enemy };
            go.transform.SetParent(_world.Root.transform);
            go.transform.position = new Vector3(x, 0f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 1f);
            col.offset = new Vector2(0f, 0.5f);
            col.isTrigger = true;
            var h = go.AddComponent<Health>();
            h.Configure(Team.Enemies, hp, 0f);
            return h;
        }

        [UnityTest]
        public IEnumerator Damage_ReducesHealth_ThenInvulnerabilityForOneSecond()
        {
            _world.Ground(-10f, 20f);
            var (_, health) = CombatPlayer("Alex", 0f);
            yield return null;
            Assert.AreEqual(100f, health.Current);
            Assert.IsTrue(health.TakeDamage(new DamageInfo(10f, Team.Enemies, Vector2.left)));
            Assert.AreEqual(90f, health.Current);
            Assert.IsFalse(health.TakeDamage(new DamageInfo(10f, Team.Enemies, Vector2.left)), "invulnerable");
            yield return new WaitForSeconds(_healthConfig.invulnerabilityTime + 0.05f);
            Assert.IsTrue(health.TakeDamage(new DamageInfo(10f, Team.Enemies, Vector2.left)));
            Assert.AreEqual(80f, health.Current);
        }

        [UnityTest]
        public IEnumerator Damage_PushesPlayerAwayFromSource()
        {
            _world.Ground(-10f, 20f);
            var (motor, health) = CombatPlayer("Eva", 0f);
            yield return new WaitForSeconds(0.2f);
            health.TakeDamage(new DamageInfo(10f, Team.Enemies, new Vector2(-1f, 0f)));
            yield return new WaitForFixedUpdate();
            Assert.Greater(motor.Velocity.x, 0f, "retrocede alejándose del golpe");
            Assert.IsFalse(motor.ControlEnabled, "pierde el control un instante");
            yield return new WaitForSeconds(_healthConfig.hurtStunTime + 0.05f);
            Assert.IsTrue(motor.ControlEnabled);
        }

        [UnityTest]
        public IEnumerator Players_CannotDamageEachOther()
        {
            var (_, health) = CombatPlayer("Alex", 0f);
            yield return null;
            Assert.IsFalse(health.TakeDamage(new DamageInfo(50f, Team.Players, Vector2.zero)));
            Assert.AreEqual(100f, health.Current);
        }

        [UnityTest]
        public IEnumerator Death_AtZeroHealth_LocksControl()
        {
            _world.Ground(-10f, 20f);
            var (motor, health) = CombatPlayer("Alex", 0f);
            yield return null;
            health.TakeDamage(new DamageInfo(150f, Team.Enemies, Vector2.zero));
            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(0f, health.Current);
            Assert.IsFalse(motor.ControlEnabled);
        }

        [UnityTest]
        public IEnumerator Pistol_FiresHorizontallyAtFacing_RespectsFireRate_DamagesEnemy()
        {
            _world.Ground(-20f, 40f);
            var (motor, _) = CombatPlayer("Alex", 0f);
            var prefabGo = new GameObject("ProjectilePrefab") { layer = Layer.Projectile };
            prefabGo.transform.SetParent(_world.Root.transform);
            prefabGo.AddComponent<Rigidbody2D>();
            prefabGo.AddComponent<BoxCollider2D>().size = new Vector2(0.25f, 0.125f);
            var prefab = prefabGo.AddComponent<PlasmaProjectile>();
            prefabGo.transform.position = new Vector3(1000f, 1000f, 0f);
            var pistol = motor.gameObject.AddComponent<PlasmaPistol>();
            pistol.Configure(_pistolConfig, prefab);
            var enemy = Dummy(5f);
            yield return new WaitForSeconds(0.2f);

            var input = motor.GetComponent<LastDawn.Input.ScriptedPlayerInput>();
            var shots = 0;
            pistol.Fired += () => shots++;
            for (var t = 0f; t < 1f; t += Time.deltaTime)
            {
                input.PressAttack();
                yield return null;
            }
            Assert.That(shots, Is.InRange(3, 4), "3 disparos por segundo");
            yield return new WaitForSeconds(0.6f);
            Assert.That(enemy.Max - enemy.Current, Is.EqualTo(shots * _pistolConfig.damage).Within(0.01f), "cada proyectil hace 10");
        }

        [UnityTest]
        public IEnumerator Projectile_TravelsStraightAtConfiguredSpeed()
        {
            var (motor, _) = CombatPlayer("Alex", 0f);
            var prefabGo = new GameObject("ProjectilePrefab") { layer = Layer.Projectile };
            prefabGo.transform.SetParent(_world.Root.transform);
            prefabGo.AddComponent<Rigidbody2D>();
            prefabGo.AddComponent<BoxCollider2D>();
            var prefab = prefabGo.AddComponent<PlasmaProjectile>();
            prefabGo.transform.position = new Vector3(1000f, 1000f, 0f);
            var pistol = motor.gameObject.AddComponent<PlasmaPistol>();
            pistol.Configure(_pistolConfig, prefab);
            yield return null;
            var p = pistol.Fire();
            var start = p.transform.position;
            yield return new WaitForSeconds(0.2f);
            var delta = p.transform.position - start;
            Assert.That(delta.y, Is.EqualTo(0f).Within(0.001f), "solo horizontal");
            Assert.That(delta.x / 0.2f, Is.EqualTo(_pistolConfig.projectileSpeed).Within(2f));
            Object.Destroy(p.gameObject);
        }

        [UnityTest]
        public IEnumerator Katana_HitsInFront_NotBehind_OnGroundAndInAir()
        {
            _world.Ground(-20f, 40f);
            var (motor, _) = CombatPlayer("Eva", 0f);
            var katana = motor.gameObject.AddComponent<KatanaAttack>();
            katana.Configure(_katanaConfig, Layer.Mask(Layer.Enemy));
            var front = Dummy(1.2f);
            var behind = Dummy(-1.2f);
            yield return new WaitForSeconds(0.3f);

            Assert.IsTrue(katana.TrySlash());
            Assert.IsTrue(motor.MovementLocked, "breve pausa al cortar en el suelo");
            yield return new WaitForSeconds(_katanaConfig.windup + 0.05f);
            Assert.AreEqual(_katanaConfig.damage, front.Max - front.Current, 0.01f);
            Assert.AreEqual(0f, behind.Max - behind.Current, 0.01f);
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(motor.MovementLocked);

            // En el aire
            motor.GetComponent<LastDawn.Input.ScriptedPlayerInput>().PressJump();
            yield return new WaitForSeconds(0.1f);
            Assert.IsFalse(motor.IsGrounded);
            Assert.IsTrue(katana.TrySlash());
            Assert.IsFalse(motor.MovementLocked, "en el aire no se detiene");
            yield return new WaitForSeconds(_katanaConfig.windup + 0.05f);
            Assert.IsTrue(katana.LastAttackWasAirborne);
        }

        [UnityTest]
        public IEnumerator KillZone_KillsPlayer_AndLevelRestarts()
        {
            var (motor, health) = CombatPlayer("Alex", 0f);
            var flowConfig = ScriptableObject.CreateInstance<LevelFlowConfig>();
            flowConfig.defeatDelay = 0.2f;
            var flowGo = new GameObject("Flow");
            flowGo.transform.SetParent(_world.Root.transform);
            var flow = flowGo.AddComponent<LevelFlow>();
            flow.Configure(flowConfig);
            var restarts = 0;
            flow.RestartAction = () => restarts++;

            var zone = new GameObject("Abismo") { layer = Layer.Trigger };
            zone.transform.SetParent(_world.Root.transform);
            zone.transform.position = new Vector3(0f, -5f, 0f);
            var col = zone.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(10f, 2f);
            zone.AddComponent<KillZone>();

            yield return new WaitForSeconds(1.5f); // cae sin suelo
            Assert.IsTrue(health.IsDead, "caer al abismo mata");
            Assert.IsTrue(flow.IsDefeated);
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(1, restarts, "se reinicia el nivel");
            Object.Destroy(flowConfig);
        }

        [UnityTest]
        public IEnumerator Level_RestartReloadsSceneWithFullHealth()
        {
            SceneManager.LoadScene("Nivel1_Bunker");
            yield return null;
            yield return null;
            var alex = GameObject.Find("Alex").GetComponent<Health>();
            alex.TakeDamage(new DamageInfo(1000f, Team.Enemies, Vector2.zero));
            Assert.IsTrue(alex.IsDead);
            var oldId = alex.GetInstanceID();
            // Tras la muerte aparece la pantalla de reintento (con el juego en pausa).
            yield return new WaitForSecondsRealtime(2.5f);
            var menus = Object.FindFirstObjectByType<LastDawn.UI.GameMenus>();
            Assert.IsTrue(menus.IsRetryShown);
            menus.RetryMenu.Select(0);
            menus.RetryMenu.Confirm();
            yield return null;
            yield return null;
            var newAlex = GameObject.Find("Alex").GetComponent<Health>();
            Assert.AreNotEqual(oldId, newAlex.GetInstanceID(), "escena recargada");
            Assert.AreEqual(100f, newAlex.Current);
            Assert.IsFalse(newAlex.IsDead);
        }

        [UnityTearDown]
        public IEnumerator UnloadLevelScene()
        {
            var level = SceneManager.GetSceneByName("Nivel1_Bunker");
            if (!level.IsValid() || !level.isLoaded) yield break;
            var empty = SceneManager.CreateScene("TestEmpty_" + Time.frameCount);
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(level);
        }
    }
}
