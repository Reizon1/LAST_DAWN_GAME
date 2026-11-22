using System.Collections;
using LastDawn.Core;
using LastDawn.Cinematics;
using LastDawn.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>
    /// Pasadas completas con los dos jugadores controlados por un bot (entrada simulada, sin teletransportes):
    /// el Nivel 1 hasta su final y la transición al Nivel 2; el Nivel 2 entero; y la partida completa desde el menú.
    /// </summary>
    public class FullPlaythroughTest : PlaythroughBase
    {
        [UnityTest]
        [Timeout(60000)]
        public IEnumerator Level2_LedgeGap_IsCrossedByGroundedJumps()
        {
            SceneManager.LoadScene(SceneNames.Level2);
            yield return null;
            yield return null;
            TakeControl();
            var arrival = Object.FindFirstObjectByType<SurfaceArrival>();
            for (var t = 0f; t < 20f && !arrival.Done; t += Time.deltaTime) yield return null;
            Assert.IsTrue(arrival.Done);
            Place(Alex, 449.2f, 3.65f);
            Place(Eva, 449.5f, 3.65f);
            yield return new WaitForFixedUpdate();
            foreach (var (motor, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(motor, input, 452.15f, 457f, 3.6f, "hueco del desnivel", true);
                Assert.IsNull(Failure, Failure);
                Assert.Greater(motor.transform.position.x, 456.5f);
            }
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator Level2_AutopistaReveal_TriggersWhenBothEnter()
        {
            SceneManager.LoadScene(SceneNames.Level2);
            yield return null;
            yield return null;
            TakeControl();
            var arrival = Object.FindFirstObjectByType<SurfaceArrival>();
            for (var t = 0f; t < 20f && !arrival.Done; t += Time.deltaTime) yield return null;
            Assert.IsTrue(arrival.Done);
            var ground = Physics2D.Raycast(new Vector2(458f, 15f), Vector2.down, 20f, Layer.Mask(Layer.Ground));
            Assert.IsNotNull(ground.collider);
            Place(Alex, 458f, ground.point.y + 0.05f);
            Place(Eva, 459.5f, ground.point.y + 0.05f);
            yield return Travel(464f, 465f, 15f, "revelación local de la autopista");
            Assert.IsNull(Failure, Failure);
            var reveal = GameObject.Find("Revelacion_Autopista").GetComponent<CameraSequence>();
            Assert.IsTrue(reveal.Played, "los dos jugadores activan la secuencia dentro del área");
        }

        [UnityTest]
        public IEnumerator Level1_BotCrouchesThroughLowOverhang()
        {
            yield return LoadLevel();
            Place(Alex, 62f);
            Place(Eva, 60.5f);
            yield return Travel(68f, 68f, 15f, "paso bajo de la sección 2");
            Assert.IsNull(Failure, Failure);
            Assert.Greater(Alex.transform.position.x, 67.5f);
            Assert.Greater(Eva.transform.position.x, 67.5f);
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator Level1_Section5ShortGap_IsCrossedWithGroundedJumps()
        {
            yield return LoadLevel();
            Place(Alex, 224f);
            Place(Eva, 224.2f);
            yield return new WaitForFixedUpdate();
            foreach (var (motor, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(motor, input, 224.3f, 228f, 0f, "abismo corto del búnker");
                Assert.IsNull(Failure, Failure);
            }
            Assert.Greater(Alex.transform.position.x, 227f);
            Assert.Greater(Eva.transform.position.x, 227f);
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator Level1_Section5LastGap_RequiresRunUpAndGroundedJump()
        {
            yield return LoadLevel();
            Place(Alex, 241.5f);
            Place(Eva, 241.3f);
            yield return new WaitForFixedUpdate();
            foreach (var (motor, input) in new[] { (Alex, AlexIn), (Eva, EvaIn) })
            {
                yield return Leap(motor, input, 243.5f, 248f, 0f, "último abismo del búnker", true);
                Assert.IsNull(Failure, Failure);
                Assert.Greater(motor.transform.position.x, 247f);
            }
        }

        [UnityTest]
        [Timeout(400000)]
        public IEnumerator Level1_CanBeCompletedFromStartToFinish_AndContinuesIntoLevel2()
        {
            SceneManager.LoadScene(SceneNames.Level1);
            yield return null;
            yield return null;
            yield return PlayLevel1();
            yield return ExpectLevel2Start(15f);
        }

        [UnityTest]
        [Timeout(1200000)]
        public IEnumerator Level2_CanBeCompletedFromStartToFinish_ByTwoPlayers()
        {
            SceneManager.LoadScene(SceneNames.Level2);
            yield return null;
            yield return null;
            TakeControl();
            var arrival = Object.FindFirstObjectByType<LastDawn.Cinematics.SurfaceArrival>();
            for (var t = 0f; t < 20f && !arrival.Done; t += Time.deltaTime) yield return null;
            yield return PlayLevel2();
        }

        /// <summary>Menú principal → Jugar → Nivel 1 → transición → Nivel 2 (seis sectores) → Alfa → menú.</summary>
        [UnityTest]
        [Timeout(1800000)]
        public IEnumerator Game_FromMainMenu_Level1ThenLevel2_WithoutManualSteps()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
            yield return null;
            yield return null;
            Object.FindFirstObjectByType<MainMenu>().Play();
            for (var t = 0f; t < 5f && SceneManager.GetActiveScene().name != SceneNames.Level1; t += Time.deltaTime) yield return null;
            Assert.AreEqual(SceneNames.Level1, SceneManager.GetActiveScene().name, "«Jugar» empieza en el Nivel 1");
            yield return null;
            yield return PlayLevel1();
            yield return ExpectLevel2Start(15f);
            yield return PlayLevel2();
        }
    }
}
