using LastDawn.Combat;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;

public class PlayerLivesTests
{
    [Test]
    public void ThreeDepletedBarsConsumeThreeHeartsAndOnlyThenCauseDeath()
    {
        var player = new GameObject("Player");
        try
        {
            var health = player.AddComponent<Health>();
            player.AddComponent<PlayerMotor>();
            var lives = player.AddComponent<PlayerLives>();
            lives.Initialize();
            health.Configure(Team.Players, 100f, 0f);

            health.Kill();
            Assert.AreEqual(2, lives.HeartsRemaining);
            Assert.AreEqual(100f, health.Current);
            Assert.IsFalse(health.IsDead);

            health.Kill();
            Assert.AreEqual(1, lives.HeartsRemaining);
            Assert.IsFalse(health.IsDead);

            health.Kill();
            Assert.AreEqual(0, lives.HeartsRemaining);
            Assert.IsTrue(health.IsDead);
        }
        finally { Object.DestroyImmediate(player); }
    }
}
