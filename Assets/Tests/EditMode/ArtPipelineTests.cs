using System.IO;
using System.Linq;
using LastDawn.Animation;
using LastDawn.EditorTools.Art;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace LastDawn.Tests.EditMode
{
    /// <summary>Preparación de la integración de arte (fase 9).</summary>
    public class ArtPipelineTests
    {
        static AnimatorController Load(string folder, string name) =>
            AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorBuilder.ControllerPath(folder, name));

        [TestCase("Alex")]
        [TestCase("Eva")]
        public void PlayerController_HasDocumentedParametersAndStates(string name)
        {
            var c = Load($"{AnimatorBuilder.CharactersRoot}/{name}", name);
            Assert.IsNotNull(c);
            var p = c.parameters.Select(x => x.name).ToList();
            foreach (var required in new[] { AnimParams.Speed, AnimParams.VerticalSpeed, AnimParams.Grounded, AnimParams.IsRunning,
                         AnimParams.Attack, AnimParams.Hurt, AnimParams.Dead, AnimParams.Interacting, AnimParams.Crouched })
                Assert.Contains(required, p);
            var states = AnimatorBuilder.StateNames(c).ToList();
            foreach (var s in new[] { "Idle", "Walk", "Run", "Jump", "Fall", "Land", "TakeDamage", "Death", "Interact_Start", "Interact_Loop", "Interact_End", "Crouch", "Crouch_Start", "Crouch_End", "Crouch_Walk" })
                Assert.Contains(s, states);
            if (name == "Alex")
            {
                foreach (var s in new[] { "ShootPistol", "ShootWalk", "ShootRun", "ShootJump", "ShootRecovery", "ShootCrouch", "AimPistol", "AimHold", "AimWalk", "AimRun" })
                    Assert.Contains(s, states);
                Assert.Contains(AnimParams.Aiming, p);
            }
            else
            {
                foreach (var s in new[] { "HorizontalSlash", "AirSlash", "AttackRecovery" }) Assert.Contains(s, states);
                Assert.IsFalse(states.Any(s => s.Contains("Upward") || s.Contains("Heavy")), "ataques PENDIENTES no incluidos");
            }
        }

        [TestCase("MutatedRat", "Run")]
        [TestCase("GiantCockroach", "Walk")]
        public void EnemyController_HasDocumentedStates(string name, string move)
        {
            var c = Load($"{AnimatorBuilder.EnemiesRoot}/{name}", name);
            var states = AnimatorBuilder.StateNames(c).ToList();
            foreach (var s in new[] { "Idle", move, "Attack", "TakeDamage", "Death" }) Assert.Contains(s, states);
        }

        [Test]
        public void Prefabs_HaveAnimatorAndDriver()
        {
            foreach (var path in new[] { "Assets/Prefabs/Players/Alex.prefab", "Assets/Prefabs/Players/Eva.prefab" })
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.IsNotNull(go.GetComponentInChildren<Animator>().runtimeAnimatorController, path);
                Assert.IsNotNull(go.GetComponent<PlayerAnimatorDriver>(), path);
            }
            foreach (var path in new[] { "Assets/Prefabs/Enemies/MutatedRat.prefab", "Assets/Prefabs/Enemies/GiantCockroach.prefab" })
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<EnemyAnimatorDriver>(), path);
        }

        [Test]
        public void SpriteSheet_IsImportedAsPixelArt_SlicedWithFeetPivot_AndFillsClip()
        {
            const string folder = "Assets/Art/Characters/Alex/Sheets";
            var path = folder + "/test_sheet_tmp.png";
            Directory.CreateDirectory(folder);
            var tex = new Texture2D(288, 64);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            try
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.AreEqual(SpriteSheetTools.CharacterPixelsPerUnit, importer.spritePixelsPerUnit, 1e-4f);
                Assert.AreEqual(FilterMode.Point, importer.filterMode);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression);
                Assert.AreEqual(3, SpriteSheetTools.Slice(path), "3 fotogramas de 96×64");
                var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToList();
                Assert.AreEqual(3, sprites.Count);
                foreach (var s in sprites) Assert.AreEqual(new Vector2(48f, 0f), s.pivot, "pivote en los pies");
                var clip = new AnimationClip();
                Assert.AreEqual(3, SpriteSheetTools.FillClip(clip, path));
                Object.DestroyImmediate(clip);
            }
            finally
            {
                AssetDatabase.DeleteAsset(path);
            }
        }
    }
}
