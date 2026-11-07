using System.Collections.Generic;
using System.Linq;
using LastDawn.Combat;
using LastDawn.EditorTools.Builders;
using LastDawn.Interaction;
using NUnit.Framework;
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
            return All<BoxCollider2D>()
                .Where(c => c.gameObject.layer == Layer.Ground && !c.isTrigger)
                .Select(c => (center: (Vector2)c.transform.position + c.offset, size: c.size))
                .Where(b => Mathf.Abs(b.center.y + b.size.y / 2f - surfaceY) < 0.01f && b.size.y <= 1.01f)
                .Select(b => (b.center.x - b.size.x / 2f, b.center.x + b.size.x / 2f))
                .OrderBy(s => s.Item1).ToList();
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
            Assert.AreEqual(InteractorFilter.AlexOnly, interactables.Single(i => i.name == "PanelElectrico_S6").Filter);
            Assert.AreEqual(InteractorFilter.EvaOnly, interactables.Single(i => i.name == "PalancaApertura_S6").Filter);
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
