using System.Collections.Generic;
using System.Linq;
using LastDawn.Config;
using LastDawn.EditorTools;
using LastDawn.EditorTools.Builders;
using LastDawn.Environment;
using LastDawn.Interaction;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.Tests.EditMode
{
    /// <summary>Sección 6 en la escena guardada: arte del ascensor, puzle del contrapeso y puerta blindada.</summary>
    public class Section6PuzzleSceneTests
    {
        Scene _scene;

        [OneTimeSetUp] public void Open() => _scene = EditorSceneManager.OpenScene(LevelBuilder.ScenePath, OpenSceneMode.Additive);
        [OneTimeTearDown] public void Close() => EditorSceneManager.CloseScene(_scene, true);

        IEnumerable<T> All<T>() where T : Component =>
            _scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true));

        CounterweightPuzzle Puzzle => All<CounterweightPuzzle>().Single();

        [Test]
        public void ElevatorPieces_AreImportedWithTheirScaleAndPivot()
        {
            foreach (var (name, ppu, pivot) in BunkerLayers.ElevatorPieces)
            {
                var path = $"{BunkerLayers.Root}Ascensor/{name}.png";
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.IsNotNull(importer, "falta " + path);
                Assert.AreEqual(ppu, importer.spritePixelsPerUnit, 0.01f, name);
                Assert.AreEqual(FilterMode.Point, importer.filterMode, name);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, name);
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                Assert.AreEqual((int)pivot, settings.spriteAlignment, name);
                // Sin damero: las esquinas son transparentes (los originales JPG lo traían pintado).
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsTrue(importer.DoesSourceTextureHaveAlpha(), name + " sin canal alfa");
                Assert.Greater(tex.width, 0);
            }
        }

        [Test]
        public void StatePairs_ShareTheirBase_SoSwappingDoesNotJump()
        {
            Sprite S(string n) => BunkerLayers.Load("Ascensor", n);
            // Mismo PPU y pivote abajo-centro: el cambio de sprite no mueve la base.
            Assert.AreEqual(S("PG_Placa_Arriba").pixelsPerUnit, S("PG_Placa_Pulsada").pixelsPerUnit);
            Assert.AreEqual(S("PG_Palanca_Reposo").pixelsPerUnit, S("PG_Palanca_Activa").pixelsPerUnit);
            Assert.AreEqual(S("PG_Puerta_Cerrada").pixelsPerUnit, S("PG_Puerta_Abierta").pixelsPerUnit);
            // La puerta cerrada mide 3 u de ancho (como su colisionador) y deja paso de sobra a un personaje (1,75 u).
            Assert.AreEqual(SectionBuilders.S6DoorWidth, S("PG_Puerta_Cerrada").bounds.size.x, 0.05f);
            Assert.Greater(S("PG_Puerta_Cerrada").bounds.size.y, 1.75f * 1.8f);
            // La plataforma del ascensor mide lo que el hueco.
            Assert.AreEqual(SectionBuilders.S6ShaftWidth, S("PG_Ascensor_Plataforma").bounds.size.x, 0.05f);
        }

        [Test]
        public void Puzzle_HasDistinctRoles_PlateForEva_LeverForAlex()
        {
            var p = Puzzle;
            Assert.AreEqual(InteractorFilter.EvaOnly, p.PlateFilter);
            Assert.AreEqual(InteractorFilter.AlexOnly, p.Lever.Filter);
            Assert.IsNotNull(p.Config, "usa el ScriptableObject de configuración");
            Assert.AreEqual(AssetDatabase.LoadAssetAtPath<CounterweightPuzzleConfig>("Assets/ScriptableObjects/Config/CounterweightPuzzleConfig.asset"), p.Config);
            // La placa y la palanca están separadas: una sola persona no puede hacer las dos cosas.
            Assert.Greater(Mathf.Abs(p.Lever.transform.position.x - p.Plate.position.x), 4f);
            Assert.AreEqual(SectionBuilders.S6UpperFloorY, p.Plate.position.y, 0.01f);
        }

        [Test]
        public void Door_IsBlastDoor_WithThreeStates_AndBlocksWhenClosed()
        {
            var door = Puzzle.Door;
            Assert.IsNotNull(door);
            Assert.AreEqual("PuertaBlindada_Superficie", door.name);
            var so = new SerializedObject(door);
            Assert.IsNotNull(so.FindProperty("closedSprite").objectReferenceValue);
            Assert.IsNotNull(so.FindProperty("openingSprite").objectReferenceValue);
            Assert.IsNotNull(so.FindProperty("openSprite").objectReferenceValue);
            var blockers = so.FindProperty("blockers");
            Assert.Greater(blockers.arraySize, 0);
            var col = (BoxCollider2D)blockers.GetArrayElementAtIndex(0).objectReferenceValue;
            Assert.IsFalse(col.isTrigger);
            Assert.AreEqual(Puzzle.DoorLeftX, col.bounds.min.x, 0.01f);
            Assert.AreEqual(Puzzle.DoorRightX, col.bounds.max.x, 0.01f);
            Assert.Greater(Puzzle.EscapeLineX, Puzzle.DoorLeftX, "la línea de escape está dentro del hueco de la puerta");
        }

        [Test]
        public void Ending_StartsWhenThePuzzleCompletes()
        {
            var trigger = All<LastDawn.Cinematics.PlayDirectorOnCoopComplete>().Single();
            var source = new SerializedObject(trigger).FindProperty("source").objectReferenceValue;
            Assert.AreSame(Puzzle, source);
        }

        [Test]
        public void OldTwoButtonPuzzle_IsRetired_NotDeleted()
        {
            // Los mecanismos anteriores siguen en la escena, desactivados en Level/_OLD.
            var old = All<Interactable>().Where(i => i.name == "PanelElectrico_S6" || i.name == "PalancaApertura_S6").ToList();
            Assert.AreEqual(2, old.Count);
            Assert.IsTrue(old.All(i => !i.gameObject.activeInHierarchy));
            Assert.IsFalse(All<CoopHoldInteraction>().Any(c => c.name.Contains("S6") && c.gameObject.activeInHierarchy));
        }

        [Test]
        public void Elevator_UsesPlatformArt_AndKeepsItsColliders()
        {
            var cabin = All<ElevatorCabin>().Single();
            var art = cabin.transform.Find("Arte_Plataforma").GetComponent<SpriteRenderer>();
            Assert.AreEqual("PG_Ascensor_Plataforma", art.sprite.name);
            var floor = cabin.transform.Find("SueloCabina");
            Assert.IsTrue(floor.GetComponent<BoxCollider2D>().enabled, "el suelo de la cabina sigue colisionando");
            Assert.IsFalse(floor.GetComponent<SpriteRenderer>().enabled, "el rectángulo del blockout no se ve");
            // Se entra por la izquierda: la puerta de entrada empieza abierta (ElevatorCabin la cierra al arrancar).
            Assert.IsNotNull(cabin.transform.Find("PuertaEntrada"));
        }

        [Test]
        public void Section6_ReusesBunkerFloorAndBackground()
        {
            var map = All<UnityEngine.Tilemaps.Tilemap>().Single(m => m.name == "Tilemap_Suelo");
            var s6 = LevelLayout.Sectors[5];
            // Suelo de la planta baja, del hueco y de la planta superior (hasta el borde exterior de la puerta).
            Assert.IsTrue(map.HasTile(new Vector3Int(Mathf.RoundToInt(s6.XStart + 2f), -1, 0)));
            Assert.IsTrue(map.HasTile(new Vector3Int(Mathf.RoundToInt(s6.XStart + SectionBuilders.S6ShaftX + 2f), -1, 0)));
            var upperRow = Mathf.RoundToInt(SectionBuilders.S6UpperFloorY) - 1;
            for (var x = Mathf.RoundToInt(s6.XStart + 13f); x < Mathf.RoundToInt(s6.XStart + SectionBuilders.S6DoorX + SectionBuilders.S6DoorWidth); x++)
                Assert.IsTrue(map.HasTile(new Vector3Int(x, upperRow, 0)), $"falta suelo en x={x}");
            // Fondo lejano reutilizado también a la altura del hueco y de la planta superior.
            var far = All<SpriteRenderer>().Where(r => r.sortingLayerName == "BackgroundFar").ToList();
            Assert.IsTrue(far.Any(r => r.bounds.max.y >= SectionBuilders.S6UpperFloorY + SectionBuilders.S6UpperHeight));
        }

        [Test]
        public void Config_GivesBothPlayersTimeToReact()
        {
            var c = ScriptableObject.CreateInstance<CounterweightPuzzleConfig>();
            var movement = ScriptableObject.CreateInstance<PlayerMovementConfig>();
            // Eva sale de la placa cuando la puerta está abierta: debe llegar caminando (sin correr) con margen.
            var walk = (SectionBuilders.S6DoorX + SectionBuilders.S6DoorWidth - SectionBuilders.S6PlateX) / movement.walkSpeed;
            Assert.Greater(c.escapeWindow, walk + 1f);
            Assert.Less(c.closeWarningTime, c.escapeWindow);
            Assert.Greater(c.plateReleaseGrace, 0f, "un salto no rompe el mecanismo");
            Assert.Greater(c.doorOpenDuration, 1f);
            Object.DestroyImmediate(c);
            Object.DestroyImmediate(movement);
        }
    }
}
