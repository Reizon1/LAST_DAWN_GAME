using System.Collections;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Hazards;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class HazardTests
    {
        TestWorld _world;
        CollapseConfig _config;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _config = ScriptableObject.CreateInstance<CollapseConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
            Object.Destroy(_config);
        }

        (PlayerMotor motor, Health health) Player(float x)
        {
            var (m, _) = _world.Player("Alex", x, 0.05f);
            var h = m.gameObject.AddComponent<Health>();
            h.Configure(Team.Players, 100f, 1f);
            return (m, h);
        }

        FallingHazard Debris(float x, out BoxCollider2D solid)
        {
            var go = new GameObject("Debris") { layer = Layer.Ground };
            go.transform.SetParent(_world.Root.transform);
            go.transform.position = new Vector3(x, 7f, 0f);
            solid = go.AddComponent<BoxCollider2D>();
            solid.size = new Vector2(1f, 0.75f);
            solid.offset = new Vector2(0f, 0.375f);
            var hz = go.AddComponent<FallingHazard>();
            hz.Configure(_config, false, x - 4f, 0f, new Vector2(1f, 0.75f), null, solid, null);
            solid.enabled = false;
            return hz;
        }

        [UnityTest]
        public IEnumerator FallingDebris_WarnsFirst_ThenHitsPlayerBelow_AndStaysAsObstacle()
        {
            _world.Ground(-10f, 30f);
            var (_, health) = Player(5f);
            var debris = Debris(5f, out var solid);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(FallingHazardState.Warning, debris.State, "se activa al acercarse y avisa antes de caer");
            Assert.AreEqual(100f, health.Current, "el aviso no hace daño");
            for (var t = 0f; t < 3f && debris.State != FallingHazardState.Landed; t += Time.deltaTime) yield return null;
            Assert.AreEqual(FallingHazardState.Landed, debris.State);
            Assert.AreEqual(100f - _config.debrisDamage, health.Current, 0.01f, "daña a quien está debajo");
            Assert.IsTrue(solid.enabled, "queda como obstáculo");
        }

        [UnityTest]
        public IEnumerator FallingDebris_DoesNotHurtPlayersOutside()
        {
            _world.Ground(-10f, 30f);
            var (_, health) = Player(3f);
            var debris = Debris(5f, out _);
            for (var t = 0f; t < 3f && debris.State != FallingHazardState.Landed; t += Time.deltaTime) yield return null;
            Assert.AreEqual(100f, health.Current);
        }

        [UnityTest]
        public IEnumerator BreakingPlatform_BreaksAfterStanding_ThenRespawns()
        {
            _config.platformRespawnTime = 1f;
            var go = new GameObject("Plataforma") { layer = Layer.Ground };
            go.transform.SetParent(_world.Root.transform);
            go.transform.position = new Vector3(0f, -0.25f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(2f, 0.5f);
            var platform = go.AddComponent<BreakingPlatform>();
            platform.Configure(_config, null);
            var (motor, _) = Player(0f);
            yield return new WaitForSeconds(_config.platformBreakDelay * 0.5f);
            Assert.IsFalse(platform.IsBroken, "aguanta un momento");
            yield return new WaitForSeconds(_config.platformBreakDelay + 0.2f);
            Assert.IsTrue(platform.IsBroken);
            yield return new WaitForSeconds(0.3f);
            Assert.Less(motor.transform.position.y, -0.5f, "el jugador cae");
            yield return new WaitForSeconds(_config.platformRespawnTime + 0.2f);
            Assert.IsFalse(platform.IsBroken, "reaparece para el compañero");
            Assert.IsTrue(go.GetComponent<BoxCollider2D>().enabled);
        }

        [UnityTest]
        public IEnumerator Steam_IsIntermittent_AndOnlyHurtsWhileOn()
        {
            _world.Ground(-10f, 30f);
            var (_, health) = Player(0f);
            var go = new GameObject("Vapor");
            go.transform.SetParent(_world.Root.transform);
            var vent = go.AddComponent<SteamVent>();
            vent.Configure(_config, true, new Vector2(1.2f, 3.4f), null, 0f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(SteamState.Off, vent.State);
            Assert.AreEqual(100f, health.Current, "apagado no daña");
            yield return new WaitForSeconds(_config.steamOffTime + 0.1f);
            Assert.AreEqual(SteamState.On, vent.State);
            Assert.AreEqual(100f - _config.steamDamage, health.Current, 0.01f);
            yield return new WaitForSeconds(_config.steamOnTime);
            Assert.AreNotEqual(SteamState.On, vent.State, "se apaga de nuevo");
        }

        [UnityTest]
        public IEnumerator Steam_Harmless_WhenNotDamaging()
        {
            _world.Ground(-10f, 30f);
            var (_, health) = Player(0f);
            var go = new GameObject("VaporAmbiental");
            go.transform.SetParent(_world.Root.transform);
            go.AddComponent<SteamVent>().Configure(_config, false, new Vector2(1.2f, 3.4f), null, _config.steamOffTime);
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(100f, health.Current);
        }
    }
}
