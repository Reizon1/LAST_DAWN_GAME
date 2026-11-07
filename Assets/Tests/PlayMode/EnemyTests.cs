using System.Collections;
using System.Collections.Generic;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Enemies;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class EnemyTests
    {
        TestWorld _world;
        EnemyConfig _rat;
        EnemyConfig _roach;
        PlayerHealthConfig _healthConfig;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _world.Ground(-30f, 60f);
            _healthConfig = ScriptableObject.CreateInstance<PlayerHealthConfig>();
            _rat = ScriptableObject.CreateInstance<EnemyConfig>();
            _rat.maxHealth = 30f; _rat.moveSpeed = 4.5f; _rat.attackDamage = 10f; _rat.attackInterval = 1f;
            _roach = ScriptableObject.CreateInstance<EnemyConfig>();
            _roach.maxHealth = 80f; _roach.moveSpeed = 2f; _roach.attackDamage = 15f; _roach.attackInterval = 1.5f;
            _roach.attackRange = 1.3f; _roach.attackWindup = 0.35f; _roach.lungeSpeed = 5f; _roach.lungeDuration = 0.15f;
            _roach.colliderSize = new Vector2(1.8f, 0.85f);
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
            Object.Destroy(_rat);
            Object.Destroy(_roach);
            Object.Destroy(_healthConfig);
        }

        Health Player(float x)
        {
            var (motor, _) = _world.Player("Alex", x, 0.05f);
            var h = motor.gameObject.AddComponent<Health>();
            motor.gameObject.AddComponent<PlayerDamageReaction>().Configure(_healthConfig, null);
            motor.gameObject.AddComponent<PlayerDeath>();
            h.Configure(Team.Players, 100f, 1f);
            return h;
        }

        EnemyBrain Enemy(EnemyConfig config, float x)
        {
            var go = new GameObject("Enemy") { layer = Layer.Enemy };
            go.transform.SetParent(_world.Root.transform);
            go.transform.position = new Vector3(x, 0.05f, 0f);
            var body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = 3f;
            body.sharedMaterial = new PhysicsMaterial2D { friction = 0f };
            var col = go.AddComponent<BoxCollider2D>();
            col.size = config.colliderSize;
            col.offset = new Vector2(0f, config.colliderSize.y / 2f);
            go.AddComponent<Health>();
            var brain = go.AddComponent<EnemyBrain>();
            brain.Configure(config);
            brain.GetComponent<Health>().Configure(Team.Enemies, config.maxHealth, 0f);
            return brain;
        }

        [UnityTest]
        public IEnumerator Rat_ChasesAndBitesForTenDamage()
        {
            var player = Player(0f);
            var rat = Enemy(_rat, 6f);
            var bites = 0;
            rat.Struck += () => bites++;
            for (var t = 0f; t < 3f && bites == 0; t += Time.deltaTime) yield return null;
            Assert.AreEqual(1, bites, "muerde");
            Assert.AreEqual(90f, player.Current, 0.01f, "mordida de 10");
        }

        [UnityTest]
        public IEnumerator Rat_BitesAboutOncePerSecond()
        {
            Player(0f);
            var rat = Enemy(_rat, 1.5f);
            var times = new List<float>();
            rat.Struck += () => times.Add(Time.time);
            yield return new WaitForSeconds(3.6f);
            Assert.GreaterOrEqual(times.Count, 3);
            for (var i = 1; i < times.Count; i++)
                Assert.That(times[i] - times[i - 1], Is.EqualTo(_rat.attackInterval).Within(0.1f));
        }

        [UnityTest]
        public IEnumerator Roach_MovesAtTwoUnitsPerSecond_AndRamsForFifteen()
        {
            var player = Player(0f);
            var roach = Enemy(_roach, 8f);
            yield return new WaitForSeconds(1.5f);
            var x0 = roach.transform.position.x;
            yield return new WaitForSeconds(1f);
            Assert.That(x0 - roach.transform.position.x, Is.EqualTo(_roach.moveSpeed).Within(0.25f));
            var hit = false;
            roach.Struck += () => hit = true;
            for (var t = 0f; t < 5f && !hit; t += Time.deltaTime) yield return null;
            Assert.IsTrue(hit);
            Assert.AreEqual(85f, player.Current, 0.01f, "embestida de 15");
        }

        [UnityTest]
        public IEnumerator Rat_DiesAfterThirtyDamage_AndDisappears()
        {
            var rat = Enemy(_rat, 20f);
            yield return null;
            var h = rat.GetComponent<Health>();
            h.TakeDamage(new DamageInfo(10f, Team.Players, Vector2.zero));
            h.TakeDamage(new DamageInfo(10f, Team.Players, Vector2.zero));
            Assert.IsFalse(h.IsDead);
            h.TakeDamage(new DamageInfo(10f, Team.Players, Vector2.zero));
            Assert.IsTrue(h.IsDead);
            Assert.AreEqual(EnemyState.Dead, rat.State);
            yield return new WaitForSeconds(_rat.corpseTime + 0.1f);
            Assert.IsTrue(rat == null, "desaparece");
        }

        [UnityTest]
        public IEnumerator Roach_SurvivesWhatKillsARat()
        {
            var roach = Enemy(_roach, 20f);
            yield return null;
            var h = roach.GetComponent<Health>();
            for (var i = 0; i < 3; i++) h.TakeDamage(new DamageInfo(10f, Team.Players, Vector2.zero));
            Assert.IsFalse(h.IsDead);
            Assert.AreEqual(50f, h.Current, 0.01f);
        }

        [UnityTest]
        public IEnumerator Encounter_EnemiesAppearOnlyWhenPlayerCrossesTrigger()
        {
            var rat = Enemy(_rat, 10f);
            var trigger = new GameObject("Encounter") { layer = Layer.Trigger };
            trigger.transform.SetParent(_world.Root.transform);
            trigger.transform.position = new Vector3(4f, 2f, 0f);
            trigger.AddComponent<BoxCollider2D>().size = new Vector2(1f, 6f);
            var encounter = trigger.AddComponent<Encounter>();
            encounter.Configure(new List<EnemyBrain> { rat });
            rat.gameObject.SetActive(false);

            var (motor, input) = _world.Player("Eva", 0f, 0.05f);
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(rat.gameObject.activeSelf);
            input.move = 1f;
            for (var t = 0f; t < 3f && !encounter.Activated; t += Time.deltaTime) yield return null;
            Assert.IsTrue(encounter.Activated);
            Assert.IsTrue(rat.gameObject.activeSelf);
        }
    }
}
