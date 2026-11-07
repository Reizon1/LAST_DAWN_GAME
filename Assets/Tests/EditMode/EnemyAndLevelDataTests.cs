using System.Linq;
using LastDawn.Config;
using LastDawn.EditorTools.Builders;
using LastDawn.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.Tests.EditMode
{
    public class EnemyAndLevelDataTests
    {
        const string ConfigFolder = "Assets/ScriptableObjects/Config/";

        [Test]
        public void RatConfig_MatchesProvisionalValues()
        {
            var c = AssetDatabase.LoadAssetAtPath<EnemyConfig>(ConfigFolder + "RatConfig.asset");
            Assert.IsNotNull(c);
            Assert.AreEqual(30f, c.maxHealth);
            Assert.AreEqual(4.5f, c.moveSpeed);
            Assert.AreEqual(10f, c.attackDamage);
            Assert.AreEqual(1f, c.attackInterval);
        }

        [Test]
        public void RoachConfig_MatchesProvisionalValues_AndIsSlowerAndTougher()
        {
            var c = AssetDatabase.LoadAssetAtPath<EnemyConfig>(ConfigFolder + "RoachConfig.asset");
            var rat = AssetDatabase.LoadAssetAtPath<EnemyConfig>(ConfigFolder + "RatConfig.asset");
            Assert.AreEqual(80f, c.maxHealth);
            Assert.AreEqual(2f, c.moveSpeed);
            Assert.AreEqual(15f, c.attackDamage);
            Assert.AreEqual(1.5f, c.attackInterval);
            Assert.Less(c.moveSpeed, rat.moveSpeed);
            Assert.Greater(c.maxHealth, rat.maxHealth);
        }

        static Scene OpenLevel() => EditorSceneManager.OpenScene(LevelBuilder.ScenePath, OpenSceneMode.Additive);

        [Test]
        public void Enemies_OnlyInSection3_NeverAtItsEntrance()
        {
            var scene = OpenLevel();
            try
            {
                var s3 = LevelLayout.Sectors[2];
                var enemies = scene.GetRootGameObjects()
                    .SelectMany(r => r.GetComponentsInChildren<EnemyBrain>(true)).ToList();
                Assert.IsNotEmpty(enemies);
                foreach (var e in enemies)
                {
                    var x = e.transform.position.x;
                    Assert.GreaterOrEqual(x, s3.XStart + Section3Builder.SafeEntranceLength, $"{e.name} en la entrada");
                    Assert.Less(x, s3.XEnd, $"{e.name} fuera de la sección 3");
                }
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }

        [Test]
        public void Encounters_AreProgressive_RatsThenRoachesThenMixed()
        {
            var scene = OpenLevel();
            try
            {
                var encounters = scene.GetRootGameObjects()
                    .SelectMany(r => r.GetComponentsInChildren<Encounter>(true))
                    .OrderBy(e => e.transform.position.x).ToList();
                Assert.AreEqual(3, encounters.Count);
                string Kinds(Encounter e) => string.Join(",", e.Enemies.Select(b => b.Config.displayName).Distinct().OrderBy(n => n));
                Assert.AreEqual("Rata mutada", Kinds(encounters[0]));
                Assert.AreEqual("Cucaracha gigante", Kinds(encounters[1]));
                Assert.AreEqual("Cucaracha gigante,Rata mutada", Kinds(encounters[2]));
                foreach (var enc in encounters)
                foreach (var b in enc.Enemies)
                    Assert.IsFalse(b.gameObject.activeSelf, "los enemigos esperan a que se cruce el disparador");
            }
            finally { EditorSceneManager.CloseScene(scene, true); }
        }
    }
}
