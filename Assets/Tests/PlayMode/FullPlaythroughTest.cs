using System.Collections;
using LastDawn.Core;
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
