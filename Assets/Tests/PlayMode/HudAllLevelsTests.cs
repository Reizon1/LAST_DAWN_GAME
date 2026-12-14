using System.Collections;
using System.Linq;
using LastDawn.Player;
using LastDawn.Combat;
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

        [UnityTest]
        public IEnumerator Level2_FallReturnsToSafeGround() => CheckFall("Nivel2_Ciudad");

        [UnityTest]
        public IEnumerator Level3_FallReturnsToSafeGround() => CheckFall("Nivel3_BosqueMuerto");

        static IEnumerator CheckFall(string scene)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
            var alex = GameObject.Find("Alex").GetComponent<PlayerMotor>();
            var start = alex.Body.position;
            alex.Body.position = start + new Vector2(20f, -12f);
            Physics2D.SyncTransforms();
            alex.GetComponent<Health>().Kill();
            yield return null;
            Assert.AreEqual(2, alex.GetComponent<PlayerLives>().HeartsRemaining, scene);
            Assert.Less(Vector2.Distance(start, alex.Body.position), 2f, scene);
        }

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
