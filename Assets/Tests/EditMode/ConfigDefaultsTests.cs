using LastDawn.Config;
using NUnit.Framework;
using UnityEngine;

namespace LastDawn.Tests.EditMode
{
    /// <summary>Los valores de partida coinciden con Nivel1Bunker.md §12 y §14.</summary>
    public class ConfigDefaultsTests
    {
        [Test]
        public void Movement_DefaultsMatchDesign()
        {
            var c = ScriptableObject.CreateInstance<PlayerMovementConfig>();
            Assert.AreEqual(3f, c.walkSpeed);
            Assert.AreEqual(5.5f, c.runSpeed);
            Assert.AreEqual(2.5f, c.jumpHeight);
            Object.DestroyImmediate(c);
        }

        [Test]
        public void Combat_DefaultsMatchDesign()
        {
            var h = ScriptableObject.CreateInstance<PlayerHealthConfig>();
            Assert.AreEqual(100f, h.maxHealth);
            Assert.AreEqual(1f, h.invulnerabilityTime);
            var p = ScriptableObject.CreateInstance<PlasmaPistolConfig>();
            Assert.AreEqual(3f, p.shotsPerSecond);
            Assert.AreEqual(14f, p.projectileSpeed);
            Assert.AreEqual(10f, p.damage);
            var k = ScriptableObject.CreateInstance<KatanaConfig>();
            Assert.AreEqual(25f, k.damage);
            Assert.AreEqual(1.5f, k.range);
            Object.DestroyImmediate(h);
            Object.DestroyImmediate(p);
            Object.DestroyImmediate(k);
        }

        [Test]
        public void JumpVelocity_ReachesConfiguredHeight()
        {
            var c = ScriptableObject.CreateInstance<PlayerMovementConfig>();
            const float g = 9.81f;
            var v = c.JumpVelocity(g);
            var height = v * v / (2f * g * c.gravityScale);
            Assert.AreEqual(c.jumpHeight, height, 0.001f);
            Object.DestroyImmediate(c);
        }

        [Test]
        public void Camera_VisibleAreaIs20By11_25()
        {
            var c = ScriptableObject.CreateInstance<CameraConfig>();
            Assert.AreEqual(20f, c.visibleWidth);
            Assert.AreEqual(11.25f, c.visibleHeight);
            Assert.LessOrEqual(c.MaxSeparation, c.visibleWidth);
            Object.DestroyImmediate(c);
        }

        [Test]
        public void ReferenceResolution_MatchesPixelsPerUnit()
        {
            Assert.AreEqual(640f / 32f, 20f);
            Assert.AreEqual(360f / 32f, 11.25f);
            Assert.AreEqual(5.625f, LastDawn.EditorTools.Builders.LevelBuilder.OrthoSize);
        }
    }
}
