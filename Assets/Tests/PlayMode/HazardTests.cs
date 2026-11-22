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
        public IEnumerator FallingDebris_IsSolidWhileFalling_AndDoesNotTrapPlayer()
        {
            _world.Ground(-10f, 30f);
            var (motor, health) = Player(5f);
            var debris = Debris(5f, out var solid);
            for (var t = 0f; t < 2f && debris.State != FallingHazardState.Falling; t += Time.deltaTime)
                yield return null;
            Assert.AreEqual(FallingHazardState.Falling, debris.State);
            Assert.IsTrue(solid.enabled, "el bloque debe colisionar mientras cae");
            for (var t = 0f; t < 3f && debris.State != FallingHazardState.Landed; t += Time.deltaTime)
                yield return null;
            Assert.AreEqual(FallingHazardState.Landed, debris.State);
            Assert.Less(health.Current, health.Max, "el impacto hace daño");
            Assert.IsFalse(solid.bounds.Intersects(motor.GetComponent<CapsuleCollider2D>().bounds),
                "el jugador no queda dentro del bloque caído");
        }

        [UnityTest]
        public IEnumerator FallingDebris_TriggeredTogether_FallAtSeparateRandomizedTimes()
        {
            _config.fallWarningTime = 0.2f;
            _config.fallWarningJitter = 0.2f;
            _config.fallMinSpacing = 0.4f;
            _config.fallMaxSpacing = 0.6f;
            _world.Ground(-10f, 30f);
            Player(5f);
            var hazards = new[] { Debris(5f, out _), Debris(6f, out _), Debris(7f, out _) };
            var startedAt = new float[hazards.Length];
            var recorded = new bool[hazards.Length];
            for (var t = 0f; t < 6f; t += Time.deltaTime)
            {
                yield return null;
                var fallingNow = 0;
                for (var i = 0; i < hazards.Length; i++)
                {
                    if (hazards[i].State == FallingHazardState.Falling) fallingNow++;
                    if (!recorded[i] && hazards[i].State >= FallingHazardState.Falling)
                    {
                        for (var previous = 0; previous < hazards.Length; previous++)
                            if (previous != i && recorded[previous])
                                Assert.AreEqual(FallingHazardState.Landed, hazards[previous].State,
                                    "el siguiente bloque espera a que aterrice el anterior");
                        recorded[i] = true;
                        startedAt[i] = Time.time;
                    }
                }
                Assert.LessOrEqual(fallingNow, 1, "solo un bloque puede estar cayendo a la vez");
            }
            Assert.IsTrue(recorded[0] && recorded[1] && recorded[2], "los tres bloques caen");
            System.Array.Sort(startedAt);
            for (var i = 1; i < startedAt.Length; i++)
                Assert.GreaterOrEqual(startedAt[i] - startedAt[i - 1], _config.fallMinSpacing - 0.05f,
                    "las caídas se escalonan aunque se activen a la vez");
        }

        [UnityTest]
        public IEnumerator FallingDebris_LandedBlockStopsPlayerWalkingThrough()
        {
            _world.Ground(-10f, 30f);
            var (motor, input) = _world.Player("Eva", 3f, 0.05f);
            var debris = Debris(5f, out var solid);
            for (var t = 0f; t < 3f && debris.State != FallingHazardState.Landed; t += Time.deltaTime)
                yield return null;
            Assert.AreEqual(FallingHazardState.Landed, debris.State);
            input.move = 1f;
            yield return new WaitForSeconds(1.2f);
            Assert.LessOrEqual(motor.GetComponent<CapsuleCollider2D>().bounds.max.x,
                solid.bounds.min.x + Physics2D.defaultContactOffset,
                "Eva no atraviesa el bloque que quedó en el suelo");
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
