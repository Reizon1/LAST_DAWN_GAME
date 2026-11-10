using System.Collections;
using LastDawn.Audio;
using LastDawn.VFX;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    /// <summary>El audio y los efectos responden a la jugabilidad en la escena real.</summary>
    public class AudioVfxTests : LevelTestBase
    {
        [UnityTest]
        public IEnumerator Shooting_PlaysSound_AndSpawnsMuzzleAndLight()
        {
            yield return LoadLevel();
            Assert.IsNotNull(AudioManager.Instance);
            Assert.IsNotNull(VfxSpawner.Instance);
            Assert.AreEqual("music_bunker", AudioManager.Instance.CurrentMusic, "música del búnker");
            var sounds = AudioManager.Instance.PlayedCount;
            var fx = VfxSpawner.Instance.SpawnedCount;
            AlexIn.PressAttack();
            // El disparo sale al terminar de levantar el arma (PlasmaPistolConfig.raiseTime).
            yield return new WaitForSeconds(0.25f);
            Assert.Greater(AudioManager.Instance.PlayedCount, sounds, "suena el disparo");
            Assert.Greater(VfxSpawner.Instance.SpawnedCount, fx, "fogonazo");
            Assert.IsNotNull(Object.FindFirstObjectByType<LastDawn.Combat.PlasmaProjectile>().GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>(),
                "el proyectil lleva luz dinámica");
        }

        [UnityTest]
        public IEnumerator EvaSlash_And_Jump_ProduceSoundAndEffects()
        {
            yield return LoadLevel();
            var fx = VfxSpawner.Instance.SpawnedCount;
            EvaIn.PressAttack();
            yield return new WaitForSeconds(0.2f);
            CollectionAssert.Contains(AudioManager.Instance.Recent, "katana_slash");
            Assert.Greater(VfxSpawner.Instance.SpawnedCount, fx, "filo de la katana");
            AlexIn.PressJump();
            yield return new WaitForSeconds(0.1f);
            CollectionAssert.Contains(AudioManager.Instance.Recent, "jump");
        }

        [UnityTest]
        public IEnumerator CollapseSection_StartsAlarmAndCollapseMusic()
        {
            yield return LoadLevel();
            var s5 = GameObject.Find("CompuertaBlindada_S4").transform.position.x + 8f;
            PlaceBoth(s5);
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(AudioManager.IsLooping("alarm"), "alarma del colapso");
            Assert.AreEqual("music_collapse", AudioManager.Instance.CurrentMusic);
        }
    }
}
