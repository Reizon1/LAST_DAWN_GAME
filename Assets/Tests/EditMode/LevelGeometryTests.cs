using System.Collections.Generic;
using System.Linq;
using LastDawn.Combat;
using LastDawn.EditorTools.Builders;
using LastDawn.Interaction;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.Tests.EditMode
{
    /// <summary>Comprobaciones de la geometría del blockout sobre la escena guardada.</summary>
    public class LevelGeometryTests
    {
        Scene _scene;

        [OneTimeSetUp] public void Open() => _scene = EditorSceneManager.OpenScene(LevelBuilder.ScenePath, OpenSceneMode.Additive);
        [OneTimeTearDown] public void Close() => EditorSceneManager.CloseScene(_scene, true);

        IEnumerable<T> All<T>() where T : Component =>
            _scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true));

        /// <summary>Tramos [xMin, xMax] de suelo sólido cuya superficie está en y = 0.</summary>
        List<(float min, float max)> FloorSpans(float surfaceY = 0f)
        {
            // Bloques activos (los sustituidos están desactivados en _OLD) y celdas del Tilemap del suelo con colisión.
            var spans = All<BoxCollider2D>()
                .Where(c => c.gameObject.activeInHierarchy && c.gameObject.layer == Layer.Ground && !c.isTrigger)
                .Select(c => (center: (Vector2)c.transform.position + c.offset, size: c.size))
                .Where(b => Mathf.Abs(b.center.y + b.size.y / 2f - surfaceY) < 0.01f && b.size.y <= 1.01f)
                .Select(b => (b.center.x - b.size.x / 2f, b.center.x + b.size.x / 2f))
                .ToList();
            foreach (var map in All<UnityEngine.Tilemaps.Tilemap>().Where(m => m.gameObject.activeInHierarchy
                         && m.gameObject.layer == Layer.Ground && m.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>() != null))
            {
                var row = Mathf.RoundToInt(surfaceY) - 1;
                foreach (var cell in map.cellBounds.allPositionsWithin)
                    if (cell.y == row && map.HasTile(cell)) spans.Add((cell.x, cell.x + 1f));
            }
            return spans.OrderBy(s => s.Item1).ToList();
        }

        static bool Covers(List<(float min, float max)> spans, float from, float to, out float gapAt)
        {
            var cursor = from;
            foreach (var (min, max) in spans)
            {
                if (min > cursor + 0.001f) break;
                cursor = Mathf.Max(cursor, max);
                if (cursor >= to) { gapAt = float.NaN; return true; }
            }
            gapAt = cursor;
            return cursor >= to;
        }

        [Test]
        public void Section2_HasContinuousFloor_NoGapsOrAbysses()
        {
            var s2 = LevelLayout.Sectors[1];
            Assert.IsTrue(Covers(FloorSpans(), s2.XStart, s2.XEnd, out var gap), $"hueco en el suelo de la sección 2 en x={gap}");
            var killZones = All<KillZone>().Select(k => k.GetComponent<Collider2D>()).ToList();
            foreach (var k in killZones)
            {
                var b = k is BoxCollider2D box ? new Rect((Vector2)box.transform.position + box.offset - box.size / 2f, box.size) : default;
                var overlapsX = b.xMax > s2.XStart && b.xMin < s2.XEnd;
                Assert.IsFalse(overlapsX && b.yMax > -2f, $"zona letal {k.name} dentro de la sección 2");
            }
        }

        [Test]
        public void Section2_ObstaclesAreAtMostOneAndAHalfUnits()
        {
            foreach (var (name, _, _, h) in SectionBuilders.Section2Obstacles)
                Assert.LessOrEqual(h, 1.5f, name);
            var config = ScriptableObject.CreateInstance<LastDawn.Config.PlayerMovementConfig>();
            Assert.Greater(config.jumpHeight, 1.5f);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void Route_FloorIsContinuousFromSection1ToSection4Gate()
        {
            var end = LevelLayout.Sectors[3].XStart + SectionBuilders.S4GateX;
            Assert.IsTrue(Covers(FloorSpans(), 0f, end, out var gap), $"hueco en x={gap}");
        }

        [Test]
        public void Section1_HasPracticeTerminal_WithProjectInfo()
        {
            var terminals = All<TerminalMessage>().ToList();
            Assert.AreEqual(1, terminals.Count);
            var t = terminals[0];
            Assert.Less(t.transform.position.x, LevelLayout.Sectors[0].XEnd, "está en la sala de criostasis");
            StringAssert.Contains("10 años", t.Message);
            Assert.AreEqual(InteractorFilter.Any, t.GetComponent<Interactable>().Filter);
        }

        [Test]
        public void CoopMechanisms_PanelIsForAlex_LeverIsForEva()
        {
            var interactables = All<Interactable>().ToList();
            Assert.AreEqual(InteractorFilter.AlexOnly, interactables.Single(i => i.name == "PanelElectrico_S4").Filter);
            Assert.AreEqual(InteractorFilter.EvaOnly, interactables.Single(i => i.name == "PalancaMecanica_S4").Filter);
            // Sección 6 (puzle del contrapeso): la palanca es de Alex; la placa de presión, de Eva.
            Assert.AreEqual(InteractorFilter.AlexOnly, interactables.Single(i => i.name == "PalancaContrapeso_S6").Filter);
            Assert.AreEqual(InteractorFilter.EvaOnly, All<CounterweightPuzzle>().Single().PlateFilter);
        }

        [Test]
        public void Section5_EveryAbyssHasKillZone_AndIsJumpable()
        {
            var s5 = LevelLayout.Sectors[4];
            var movement = ScriptableObject.CreateInstance<LastDawn.Config.PlayerMovementConfig>();
            var g = Mathf.Abs(Physics2D.gravity.y) * movement.gravityScale;
            var airTime = 2f * movement.JumpVelocity(Mathf.Abs(Physics2D.gravity.y)) / g;
            var reach = movement.runSpeed * airTime;
            Object.DestroyImmediate(movement);

            var kills = All<KillZone>().Select(k => k.GetComponent<BoxCollider2D>()).ToList();
            var segs = Section5Builder.FloorSegments;
            Assert.Greater(segs.Length, 1, "la sección 5 tiene huecos");
            for (var i = 0; i < segs.Length - 1; i++)
            {
                var from = s5.XStart + segs[i].to;
                var to = s5.XStart + segs[i + 1].from;
                var mid = (from + to) / 2f;
                Assert.IsTrue(kills.Any(k => Mathf.Abs(k.transform.position.x - mid) < 0.01f && k.size.x >= to - from - 0.01f),
                    $"abismo en x={mid} sin zona letal");
                // El mayor salto necesario: hasta la siguiente superficie (suelo o plataforma frágil).
                var stops = new List<float> { from, to };
                foreach (var (px, pw) in Section5Builder.BreakingPlatforms)
                    if (s5.XStart + px > from && s5.XStart + px < to) { stops.Add(s5.XStart + px); stops.Add(s5.XStart + px + pw); }
                stops.Sort();
                for (var j = 0; j + 1 < stops.Count; j += 2)
                    Assert.Less(stops[j + 1] - stops[j], reach * 0.8f, $"hueco demasiado ancho en x={stops[j]}");
            }
        }

        [Test]
        public void Section5_HazardsLeaveRunwayBeforeEachAbyss()
        {
            var segs = Section5Builder.FloorSegments;
            for (var i = 0; i < segs.Length - 1; i++)
            {
                var edge = segs[i].to;
                foreach (var (x, w, _, _) in Section5Builder.Falling)
                    Assert.IsFalse(x + w > edge - Section5Builder.RunwayBeforePit && x < edge, $"derrumbe en x={x} junto al abismo de x={edge}");
                foreach (var (x, _) in Section5Builder.Steam)
                    Assert.IsFalse(x + 0.6f > edge - Section5Builder.RunwayBeforePit && x - 0.6f < edge, $"vapor en x={x} junto al abismo de x={edge}");
            }
        }

        [Test]
        public void Section5_HasAllCollapseHazards()
        {
            Assert.IsTrue(All<LastDawn.Hazards.FallingHazard>().Any());
            Assert.IsTrue(All<LastDawn.Hazards.BreakingPlatform>().Any());
            Assert.IsTrue(All<LastDawn.Hazards.SteamVent>().Any(v => v.DealsDamage));
            Assert.AreEqual(1, All<LastDawn.Hazards.CollapseAlarm>().Count());
            var s5 = LevelLayout.Sectors[4];
            foreach (var h in All<LastDawn.Hazards.FallingHazard>())
                Assert.That(h.transform.position.x, Is.InRange(s5.XStart, s5.XEnd));
        }

        [Test]
        public void Section5_FallingBlocksHaveSolidColliderAndLocalTriggers()
        {
            var hazards = All<LastDawn.Hazards.FallingHazard>().ToList();
            Assert.IsNotEmpty(hazards);
            var triggerPositions = new HashSet<float>();
            foreach (var hazard in hazards)
            {
                var serialized = new SerializedObject(hazard);
                var solid = serialized.FindProperty("solid").objectReferenceValue as BoxCollider2D;
                var config = serialized.FindProperty("config").objectReferenceValue as LastDawn.Config.CollapseConfig;
                var trigger = serialized.FindProperty("triggerX").floatValue;
                Assert.IsNotNull(solid, hazard.name + " necesita un colisionador sólido");
                Assert.IsFalse(solid.isTrigger, hazard.name);
                Assert.AreEqual(Layer.Ground, solid.gameObject.layer, hazard.name);
                var visual = hazard.GetComponentsInChildren<SpriteRenderer>();
                Assert.AreEqual(1, visual.Length, hazard.name + " debe mover exactamente su sprite al caer");
                Assert.AreEqual(visual[0].bounds.center.x, solid.bounds.center.x, 0.03f, hazard.name + " collider desalineado en X");
                Assert.AreEqual(visual[0].bounds.center.y, solid.bounds.center.y, 0.03f, hazard.name + " collider desalineado en Y");
                Assert.AreEqual(visual[0].bounds.size.x, solid.bounds.size.x, 0.03f, hazard.name + " collider demasiado estrecho");
                Assert.AreEqual(visual[0].bounds.size.y, solid.bounds.size.y, 0.03f, hazard.name + " collider demasiado bajo");
                Assert.IsNotNull(config, hazard.name + " necesita configuración de caída");
                Assert.Less(trigger, hazard.transform.position.x, hazard.name);
                Assert.GreaterOrEqual(trigger, hazard.transform.position.x - 8f, hazard.name);
                Assert.IsTrue(triggerPositions.Add(trigger), "cada bloque debe activarse en un punto distinto");
            }
        }

        [Test]
        public void Sectors_AreContiguousAndOrdered()
        {
            for (var i = 1; i < LevelLayout.Sectors.Length; i++)
                Assert.AreEqual(LevelLayout.Sectors[i - 1].XEnd, LevelLayout.Sectors[i].XStart, 0.001f);
            foreach (var s in LevelLayout.Sectors)
                Assert.IsTrue(_scene.GetRootGameObjects().Any(r => r.transform.Find(s.ObjectName) != null), s.ObjectName);
        }
    }
}
