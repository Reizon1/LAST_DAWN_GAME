using System.Linq;
using LastDawn.Audio;
using LastDawn.Config;
using LastDawn.EditorTools.AudioTools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace LastDawn.Tests.EditMode
{
    /// <summary>Arte, animación, audio y VFX integrados.</summary>
    public class PolishAssetsTests
    {
        static AnimationClip Clip(string folder, string name) =>
            AssetDatabase.LoadAssetAtPath<AnimationClip>($"Assets/Art/{folder}/Animations/{name}.anim");

        static int SpriteKeys(AnimationClip c) =>
            AnimationUtility.GetObjectReferenceCurveBindings(c).Sum(b => AnimationUtility.GetObjectReferenceCurve(c, b).Length);

        [TestCase("Characters/Alex", "alex_idle")]
        [TestCase("Characters/Alex", "alex_walk")]
        [TestCase("Characters/Alex", "alex_crouch")]
        [TestCase("Characters/Alex", "alex_shoot_crouch")]
        [TestCase("Characters/Alex", "alex_death")]
        [TestCase("Characters/Eva", "eva_run")]
        [TestCase("Characters/Eva", "eva_horizontal_slash")]
        [TestCase("Characters/Eva", "eva_air_slash")]
        [TestCase("Enemies/MutatedRat", "rat_run")]
        [TestCase("Enemies/GiantCockroach", "roach_attack")]
        public void Clip_HasSpriteFrames(string folder, string clip) => Assert.Greater(SpriteKeys(Clip(folder, clip)), 1, clip);

        static float EventTime(AnimationClip c, string fn) => AnimationUtility.GetAnimationEvents(c).Single(e => e.functionName == fn).time;

        [Test]
        public void AttackEvents_AreSynchronizedWithGameLogic()
        {
            var katana = ScriptableObject.CreateInstance<KatanaConfig>();
            Assert.AreEqual(katana.windup, EventTime(Clip("Characters/Eva", "eva_horizontal_slash"), "OnSlashFrame"), 0.02f, "impacto del tajo");
            Object.DestroyImmediate(katana);
            Assert.AreEqual(0f, EventTime(Clip("Characters/Alex", "alex_shoot_pistol"), "OnShootFrame"), 0.01f, "el disparo sale al instante");
            var rat = AssetDatabase.LoadAssetAtPath<EnemyConfig>("Assets/ScriptableObjects/Config/RatConfig.asset");
            Assert.AreEqual(rat.attackWindup, EventTime(Clip("Enemies/MutatedRat", "rat_attack"), "OnAttackFrame"), 0.02f, "mordisco");
            var roach = AssetDatabase.LoadAssetAtPath<EnemyConfig>("Assets/ScriptableObjects/Config/RoachConfig.asset");
            Assert.AreEqual(roach.attackWindup, EventTime(Clip("Enemies/GiantCockroach", "roach_attack"), "OnAttackFrame"), 0.03f, "embestida");
            Assert.IsNotEmpty(AnimationUtility.GetAnimationEvents(Clip("Characters/Eva", "eva_run")).Where(e => e.functionName == "OnFootstep"));
        }

        [Test]
        public void Mixer_HasGroupsAndExposedVolumes()
        {
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(AudioBuilder.MixerPath);
            Assert.IsNotNull(mixer);
            var groups = mixer.FindMatchingGroups("Master").Select(g => g.name).ToList();
            CollectionAssert.IsSupersetOf(groups, new[] { "Master", "Music", "SFX", "Ambience" });
            foreach (var p in new[] { AudioManager.MasterParam, AudioManager.MusicParam, AudioManager.SfxParam })
                Assert.IsTrue(mixer.GetFloat(p, out _), p);
        }

        [Test]
        public void CueLibrary_HasEveryUsedSound()
        {
            var lib = AssetDatabase.LoadAssetAtPath<AudioCueLibrary>(AudioBuilder.LibraryPath);
            foreach (var name in new[] { "plasma_shot", "katana_slash", "rat_bite", "roach_charge", "enemy_hurt", "enemy_death", "player_hurt",
                         "player_death", "jump", "land", "footstep", "door_heavy", "elevator_hum", "alarm", "debris_crash", "platform_crack",
                         "steam_hiss", "spark", "ui_move", "ui_confirm", "music_bunker", "music_collapse", "music_reveal", "music_menu" })
            {
                var cue = lib.Get(name);
                Assert.IsNotNull(cue, name);
                Assert.IsNotNull(cue.clips[0], name);
            }
        }

        [Test]
        public void VfxPrefabs_ExistWithSpriteAnimation()
        {
            foreach (var n in new[] { "VFX_Fogonazo", "VFX_Impacto", "VFX_Chispas", "VFX_Polvo", "VFX_Filo", "VFX_Escombros", "VFX_Vapor" })
            {
                var ps = AssetDatabase.LoadAssetAtPath<ParticleSystem>($"Assets/Prefabs/VFX/{n}.prefab");
                Assert.IsNotNull(ps, n);
                Assert.Greater(ps.textureSheetAnimation.spriteCount, 0, n);
            }
        }

        [Test]
        public void Environment_UsesTilesetAndProps_NotFlatBlocks()
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(LastDawn.EditorTools.Builders.LevelBuilder.ScenePath,
                UnityEditor.SceneManagement.OpenSceneMode.Additive);
            try
            {
                var renderers = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<SpriteRenderer>(true)).ToList();
                var tiled = renderers.Count(r => r.sprite != null && r.sprite.name.StartsWith("tile_"));
                var props = renderers.Count(r => r.sprite != null && r.sprite.name.StartsWith("prop_"));
                Assert.Greater(tiled, 50, "suelos, paredes y techos con tileset");
                Assert.GreaterOrEqual(props, 10, "decoración con sprites");
            }
            finally { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true); }
        }
    }
}
