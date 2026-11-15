using System.Collections.Generic;
using System.Linq;
using LastDawn.Cinematics;
using LastDawn.Enemies;
using LastDawn.EditorTools.Level2;
using LastDawn.Hazards;
using LastDawn.Interaction;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.Tests.EditMode
{
    /// <summary>Nivel 2 en la escena guardada: seis sectores, enemigos por sector, Alfa, mecanismos y arte.</summary>
    public class CityLevelSceneTests
    {
        Scene _scene;

        [OneTimeSetUp] public void Open() => _scene = EditorSceneManager.OpenScene(Level2Builder.ScenePath, OpenSceneMode.Additive);
        [OneTimeTearDown] public void Close() => EditorSceneManager.CloseScene(_scene, true);

        IEnumerable<T> All<T>() where T : Component =>
            _scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true));

        Transform Sector(int i) =>
            _scene.GetRootGameObjects().First(g => g.name == "Level").transform.Find(CityLayout.SectorName(i));

        [Test]
        public void SixSectors_InOrder_WithTheirCategories()
        {
            for (var i = 0; i < 6; i++) Assert.IsNotNull(Sector(i), CityLayout.SectorName(i));
            Assert.IsNotNull(Sector(2).Find("Collapse Systems"));
            Assert.IsNotNull(Sector(3).Find("Ramp Interaction"));
            Assert.IsNotNull(Sector(5).Find("Boss Arena"));
            for (var i = 1; i < 6; i++)
                Assert.AreEqual(CityLayout.Sectors[i - 1].XEnd, CityLayout.Sectors[i].XStart, "sectores consecutivos");
        }

        /// <summary>§11.1: Slim / Bat por sector (encuentros previstos).</summary>
        [TestCase(0, 0, 0)]
        [TestCase(1, 3, 1)]
        [TestCase(2, 3, 1)]
        [TestCase(3, 3, 2)]
        [TestCase(4, 3, 3)]
        [TestCase(5, 0, 0)]
        public void EnemiesPerSector_MatchTheDocument(int sector, int slimes, int bats)
        {
            var root = Sector(sector);
            Assert.AreEqual(slimes, root.GetComponentsInChildren<EnemyBrain>(true).Length, "Slim");
            Assert.AreEqual(bats, root.GetComponentsInChildren<BatBrain>(true).Length, "Bat");
        }

        [Test]
        public void EveryEnemy_BelongsToAnEncounter_AndStartsHidden()
        {
            var grouped = All<EnemyGroup>().SelectMany(g => g.Members).ToList();
            foreach (var e in All<EnemyBrain>()) CollectionAssert.Contains(grouped, e.GetComponent<LastDawn.Combat.Health>(), e.name);
            foreach (var b in All<BatBrain>()) CollectionAssert.Contains(grouped, b.GetComponent<LastDawn.Combat.Health>(), b.name);
            Assert.AreEqual(0, All<EnemyBrain>().Count(e => e.transform.parent == Sector(0)), "sector 1 sin enemigos");
        }

        [Test]
        public void Alpha_IsInTheArena_WithTheTenOriginalAnimations()
        {
            var boss = All<AlphaBoss>().Single();
            Assert.That(boss.transform.position.x, Is.InRange(CityLayout.ArenaMinX, CityLayout.ArenaMaxX));
            Assert.IsNotNull(Sector(5).GetComponentInChildren<AlphaBoss>(true), "en el sector 6");
            var controller = (AnimatorController)boss.GetComponentInChildren<Animator>().runtimeAnimatorController;
            var states = controller.layers[0].stateMachine.states.Select(s => s.state.name).ToList();
            foreach (var s in new[] { "ATACK1", "ATTACK2", "DEATH", "HURT", "IDLE CLOSED", "IDLE OPEN", "IDLE TRANSFORMED", "OPENINIG", "TRANSFORM", "WALK" })
                Assert.Contains(s, states);
            Assert.AreEqual("IDLE CLOSED", controller.layers[0].stateMachine.defaultState.name, "empieza como cofre cerrado");
            Assert.AreEqual(1, All<BossEncounter>().Count());
        }

        [Test]
        public void CoopMechanisms_AreConfigured_AndHaveIndividualAlternatives()
        {
            var mechanisms = All<CoopDriveMechanism>().ToList();
            CollectionAssert.AreEquivalent(new[] { "Automovil_Cooperativo", "Rampa_Metalica" }, mechanisms.Select(m => m.name));
            foreach (var m in mechanisms) Assert.IsNotNull(m.GetComponentInChildren<Interactable>(true), m.name);
            Assert.AreEqual(1, All<BoostSupport>().Count(), "sector 1: ayudar a subir");
            var beam = All<BeamGate>().Single();
            Assert.AreEqual(2, beam.GetComponentsInChildren<Interactable>(true).Length, "un puesto a cada lado de la viga");
            foreach (var i in All<Interactable>())
            {
                var col = i.GetComponent<Collider2D>();
                Assert.IsTrue(col != null && col.isTrigger, i.name);
            }
        }

        [Test]
        public void Hazards_HaveWarnings()
        {
            Assert.GreaterOrEqual(All<ProximityCollapse>().Count(), 1);
            Assert.GreaterOrEqual(All<WeightCollapsePlatform>().Count(), 3);
            Assert.GreaterOrEqual(All<FallingDebris>().Count(), 3);
            Assert.AreEqual(1, All<CollapseChase>().Count());
            foreach (var p in All<ProximityCollapse>()) Assert.IsNotNull(p.GetComponent<StructureWarning>());
            foreach (var d in All<FallingDebris>()) Assert.IsNotNull(d.GetComponent<StructureWarning>(), d.name);
            Assert.IsTrue(All<FallingDebris>().Any(d => d.Dangerous) && All<FallingDebris>().Any(d => !d.Dangerous),
                "derrumbes que hacen daño y otros que solo bloquean");
        }

        [Test]
        public void Cinematics_CoverTheDocumentedMoments()
        {
            var names = All<CameraSequence>().Select(s => s.name).ToList();
            foreach (var n in new[] { "Panoramica_Avenida", "Panoramica_Autopista_Techo", "Revelacion_Autopista", "Gran_Derrumbe" })
                Assert.Contains(n, names);
            Assert.AreEqual(1, All<SurfaceArrival>().Count(), "llegada a la superficie");
        }

        [Test]
        public void Art_HasNoMissingSprites_AndUsesTheLevel2Pieces()
        {
            var level = _scene.GetRootGameObjects().First(g => g.name == "Level");
            var renderers = level.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var r in renderers) Assert.IsNotNull(r.sprite, r.name);
            Assert.Greater(renderers.Count(r => AssetDatabase.GetAssetPath(r.sprite).StartsWith(CityArt.Pieces)), 200);
        }

        [Test]
        public void ArtImport_ScaleAndSlicing()
        {
            var slime = (TextureImporter)AssetImporter.GetAtPath(CityArt.Enemies + "Slime/attack.png");
            Assert.AreEqual(CityArt.CharacterPPU, slime.spritePixelsPerUnit, 0.01f, "Slime con el tamaño de píxel de los protagonistas");
            var alpha = (TextureImporter)AssetImporter.GetAtPath(CityArt.Enemies + "Mimic/attack_1.png");
            Assert.AreEqual(CityArt.AlphaPPU, alpha.spritePixelsPerUnit, 0.01f, "Alfa al doble");
            Assert.AreEqual(14, CityArt.Frames("Mimic", "attack_1").Length);
            Assert.AreEqual(11, CityArt.Frames("Bat", "fly").Length);
            Assert.AreEqual(19, CityArt.Frames("Slime", "attack").Length);
            var piece = (TextureImporter)AssetImporter.GetAtPath(CityArt.Pieces + "S2_PG/S2_PG_39.png");
            Assert.AreEqual(FilterMode.Point, piece.filterMode);
            Assert.AreEqual(TextureImporterCompression.Uncompressed, piece.textureCompression);
        }

        [Test]
        public void Level2_IsInBuildSettings()
        {
            Assert.IsTrue(EditorBuildSettings.scenes.Any(s => s.path == Level2Builder.ScenePath && s.enabled));
        }
    }
}
