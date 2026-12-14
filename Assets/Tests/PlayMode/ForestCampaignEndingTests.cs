using System;
using System.Collections;
using System.IO;
using LastDawn.Cinematics;
using LastDawn.Core;
using LastDawn.Enemies;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class ForestCampaignEndingTests
    {
        [UnityTest]
        public IEnumerator DefeatingForestBossCompletesThirdLevelAndReturnsToMenu()
        {
            string previous = SaveSystem.PathOverride;
            string temporary = Path.Combine(Application.temporaryCachePath, Guid.NewGuid() + ".json");
            SaveSystem.PathOverride = temporary;
            try
            {
                yield return SceneManager.LoadSceneAsync(SceneNames.Level3);
                yield return null;
                UnityEngine.Object.FindFirstObjectByType<WormFatherEncounter>().Begin();
                UnityEngine.Object.FindFirstObjectByType<WormFatherBoss>().Health.Kill();
                float deadline = Time.realtimeSinceStartup + 20f;
                while (SceneManager.GetActiveScene().name != SceneNames.MainMenu && Time.realtimeSinceStartup < deadline)
                    yield return null;
                Assert.AreEqual(SceneNames.MainMenu, SceneManager.GetActiveScene().name);
                Assert.IsTrue(SaveSystem.Load().IsCompleted(3));
                Assert.IsFalse(SaveSystem.Load().IsUnlocked(4));
            }
            finally
            {
                SaveSystem.PathOverride = previous;
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }
    }
}
