using System.Collections;
using System.Reflection;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Enemies;
using LastDawn.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LastDawn.Tests.PlayMode
{
    public class EnemyCoopDamageTests
    {
        TestWorld world;
        Health alex, eva;
        EnemyConfig enemyConfig;
        BatConfig batConfig;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            world = new TestWorld();
            alex = Player("Alex");
            eva = Player("Eva");
            enemyConfig = ScriptableObject.CreateInstance<EnemyConfig>();
            batConfig = ScriptableObject.CreateInstance<BatConfig>();
        }

        Health Player(string name)
        {
            var p = world.Player(name, .5f, 0).motor;

            var h = p.gameObject.AddComponent<Health>();
            h.Configure(Team.Players, 100, 1);


            p.Body.bodyType = RigidbodyType2D.Kinematic;
            return h;
        }

        [TearDown]
        public void Cleanup()
        {
            world.Destroy();
            Object.Destroy(enemyConfig);
            Object.Destroy(batConfig);
        }

        static void Field(object obj, string name, object value) =>
            obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);

        static void Call(object obj, string method) =>
            obj.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, null);

        GameObject Enemy()
        {
            var go = new GameObject("Coop damage test");
            go.transform.SetParent(world.Root.transform);
            go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var box = go.AddComponent<BoxCollider2D>();
            box.offset = new Vector2(0,.8f);
            go.AddComponent<Health>();
            return go;
        }

        void BothHurt()
        {
            Assert.Less(alex.Current, 100, "Alex must be hit");
            Assert.Less(eva.Current, 100, "Eva must be hit");
            Assert.AreEqual(alex.Current, eva.Current);
        }

        [Test]
        public void BasicAttackHitsBothAndRespectsInvulnerability()
        {
            var brain = Enemy().AddComponent<EnemyBrain>();
            brain.Configure(enemyConfig);
            alex.transform.position = eva.transform.position = new Vector3(-.5f,0);
            Physics2D.SyncTransforms();
            Call(brain, "TryStrike");
            BothHurt();
            float current = alex.Current;
            Call(brain, "TryStrike");
            Assert.AreEqual(current, alex.Current);
            Assert.AreEqual(current, eva.Current);
        }

        [Test]
        public void BasicAttackDoesNotHurtDistantPartner()
        {
            var brain = Enemy().AddComponent<EnemyBrain>();
            brain.Configure(enemyConfig);
            alex.transform.position = new Vector3(-.5f,0);
            eva.transform.position = new Vector3(-10,0);
            Call(brain, "TryStrike");
            Assert.Less(alex.Current,100);
            Assert.AreEqual(100,eva.Current);
        }

        [Test]
        public void ForestAttackHitsBothPlayers()
        {
            var enemy = Enemy().AddComponent<ForestEnemy>();
            enemy.Configure(false,50,2,9,1,null,null);
            Field(enemy,"_stateTime",.4f);
            Physics2D.SyncTransforms();
            Call(enemy,"AttackStep");
            BothHurt();
        }

        [Test]
        public void BatDiveHitsBothPlayers()
        {
            var bat = Enemy().AddComponent<BatBrain>();
            bat.Configure(batConfig,null,null);
            bat.transform.position = new Vector3(.5f,.85f);
            Field(bat,"_target",alex.GetComponent<PlayerMotor>());
            bat.GetType().GetMethod("SetState",BindingFlags.Instance|BindingFlags.NonPublic)
                .Invoke(bat,new object[]{BatState.Diving});
            Call(bat,"FixedUpdate");
            BothHurt();
        }

        [Test]
        public void AcidImpactHitsBothBeforeDisappearing()
        {
            var acid = Enemy().AddComponent<BossAcidGlob>();
            acid.Launch(new Vector2(.5f,.85f),new Vector2(.5f,0),1,0,15);
            Call(acid,"Update");
            BothHurt();
        }
    }
}
