using System.Collections;
using System.Linq;
using LastDawn.Player;
using LastDawn.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class HudAllLevelsTests
    {
        [UnityTest]
        public IEnumerator Level2_ShowsBothBarsAndThreeHearts() => Check("Nivel2_Ciudad");

        [UnityTest]
        public IEnumerator Level3_ShowsBothBarsAndThreeHearts() => Check("Nivel3_BosqueMuerto");

        static IEnumerator Check(string scene)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
            var bars = Object.FindObjectsByType<HealthBarUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(2, bars.Length, scene);
            foreach (var bar in bars)
            {
                Assert.IsTrue(bar.gameObject.activeInHierarchy, bar.name);
                Assert.AreEqual(3, bar.GetComponentsInChildren<UnityEngine.UI.RawImage>()
                    .Count(image => image.name.StartsWith("Heart_")), bar.name);
            }
            Assert.AreEqual(2, Object.FindObjectsByType<PlayerLives>(FindObjectsSortMode.None).Length, scene);
        }
    }
}
