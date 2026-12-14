using System.Linq;
using LastDawn.Cinematics;
using LastDawn.Combat;
using LastDawn.EditorTools.Builders;
using LastDawn.Enemies;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>
    /// Arena del jefe final del Nivel 3 (El Padre de los Gusanos), a continuación del recorrido original (que acababa en
    /// x 300): suelo llano de 32 u, pared de roca al fondo, muro invisible que cierra la entrada durante el combate,
    /// cámara fija que encuadra la arena entera, barra de vida y la meta del nivel, que se activa cuando el jefe se va.
    /// </summary>
    public static partial class Level3Rework
    {
        const float ArenaLeft = 300f, ArenaRight = 332f, ArenaWallWidth = 3;
        const float GateX = 303f, BossTriggerX = 306f, BossSpawnX = 324f;
        const float ArenaCameraX = 318f, ArenaCameraY = 5f;
        const float LevelEndX = ArenaRight + ArenaWallWidth;

        static void BuildBossArena(Scene scene, Transform level, Transform arena)
        {
            var prefab = WormFatherBuilder.Build();

            // El nivel se alarga hasta la pared del fondo de la arena.
            var bounds = level.Find("CameraBounds")?.GetComponent<PolygonCollider2D>();
            if (bounds != null)
                bounds.SetPath(0, new[] { new Vector2(0, -7), new Vector2(LevelEndX, -7), new Vector2(LevelEndX, 13), new Vector2(0, 13) });
            var abyss = level.Find("Abismo");
            if (abyss != null)
            {
                abyss.position = new Vector3((LevelEndX - 5f) * 0.5f, abyss.position.y);
                var box = abyss.GetComponent<BoxCollider2D>();
                box.size = new Vector2(LevelEndX + 15f, box.size.y);
            }

            Segment(arena, "Arena_Suelo", ArenaLeft, 0f, Mathf.RoundToInt(ArenaRight - ArenaLeft), 5);
            Segment(arena, "Arena_Pared_Fondo", ArenaRight, 13f, Mathf.RoundToInt(ArenaWallWidth), 18);
            Art(arena, "Huesos_Arena_1", P("Huesos_Costillar"), new Vector3(309f, 0f), "Props", 1);
            Art(arena, "Huesos_Arena_2", P("Huesos_Craneo_Grande"), new Vector3(328.5f, 0f), "Props", 1);
            Art(arena, "Roca_Arena", P("Roca_M"), new Vector3(301.5f, 0f), "Props", 1);

            var gate = new GameObject("Muro_Entrada") { layer = Layer.Ground };
            gate.transform.SetParent(arena, false);
            gate.transform.position = new Vector3(GateX, 6f);
            gate.AddComponent<BoxCollider2D>().size = new Vector2(0.6f, 16f);

            var boss = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, arena)).GetComponent<WormFatherBoss>();
            boss.name = "Padre_de_los_Gusanos";
            boss.transform.position = new Vector3(BossSpawnX, 0f);
            boss.SetArena(GateX + 0.8f, ArenaRight - 0.4f, 0f);

            var finish = level.Find("Fin_300m");
            if (finish != null) finish.position = new Vector3(ArenaRight - 3f, 1f);

            var encounter = new GameObject("Combate_Jefe").AddComponent<WormFatherEncounter>();
            encounter.transform.SetParent(arena, false);
            encounter.Configure(boss, BossTriggerX, gate, ArenaCamera(scene), BossBar(scene, boss.GetComponent<Health>()),
                finish != null ? finish.gameObject : null);
        }

        static CinemachineCamera ArenaCamera(Scene scene)
        {
            var systems = scene.GetRootGameObjects().First(go => go.name == "--- Systems ---").transform;
            var old = systems.Find("CM_Jefe");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var coop = systems.Find("CM_Coop").GetComponent<CinemachineCamera>();
            var go = new GameObject("CM_Jefe");
            go.transform.SetParent(systems, false);
            go.transform.position = new Vector3(ArenaCameraX, ArenaCameraY, -10f);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Lens = coop.Lens;
            cam.Priority = 0;
            go.AddComponent<CinemachineImpulseListener>();
            return cam;
        }

        static GameObject BossBar(Scene scene, Health health)
        {
            // Lienzo propio: UI_Nivel3 está desactivado en la escena (HUD oculto) y no se toca la interfaz general.
            var legacy = scene.GetRootGameObjects().FirstOrDefault(go => go.name == "UI_Nivel3")?.transform.Find("HUD/BarraJefe");
            if (legacy != null) Object.DestroyImmediate(legacy.gameObject);
            foreach (var old in scene.GetRootGameObjects().Where(go => go.name == "UI_Jefe").ToArray()) Object.DestroyImmediate(old);
            var hud = UIBuilder.Canvas("UI_Jefe", 11).transform;
            SceneManager.MoveGameObjectToScene(hud.gameObject, scene);
            // Barra con arte propio (Tools/art/make_boss_bar.py) a escala x2: marco de hueso con púas en mosaico,
            // hueco rojo oscuro y relleno ácido. El nombre va encima.
            var frameSprite = BarSprite("BossBar_Frame", new Vector4(4, 4, 4, 9));
            var backSprite = BarSprite("BossBar_Back", Vector4.zero);
            var fillSprite = BarSprite("BossBar_Fill", Vector4.zero);
            const float Scale = 2f;
            var root = UIBuilder.Rect(hud, "BarraJefe", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-170, 10), new Vector2(170, 10 + 17 * Scale));
            Image Layer(string name, Sprite sprite, Vector2 insetMin, Vector2 insetMax, Image.Type type)
            {
                var rect = UIBuilder.Rect(root, name, Vector2.zero, Vector2.one, insetMin * Scale, -insetMax * Scale);
                var image = rect.gameObject.AddComponent<Image>();
                image.sprite = sprite;
                image.type = type;
                image.pixelsPerUnitMultiplier = 1f / Scale;
                image.raycastTarget = false;
                return image;
            }
            Layer("Fondo", backSprite, new Vector2(3, 3), new Vector2(3, 8), Image.Type.Simple);
            var fill = Layer("Relleno", fillSprite, new Vector2(3, 3), new Vector2(3, 8), Image.Type.Filled);
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            Layer("Marco", frameSprite, Vector2.zero, Vector2.zero, Image.Type.Tiled).fillCenter = false;
            var label = UIBuilder.Label(UIBuilder.Rect(root, "Nombre", new Vector2(0, 1), Vector2.one, new Vector2(0, 2), new Vector2(0, 18)),
                "Texto", WormFatherEncounter.BossName, 13, TextAnchor.LowerCenter, new Color(0.86f, 0.85f, 0.76f));
            label.raycastTarget = false;
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.08f, 0.06f, 0.07f);
            outline.effectDistance = new Vector2(1, -1);
            root.gameObject.AddComponent<BossHealthBar>().Configure(health, fill);
            return root.gameObject;
        }

        /// <summary>Importa un sprite de la barra del jefe: 100 PPU (1 px = 1 unidad del lienzo), Point, sin compresión.</summary>
        static Sprite BarSprite(string name, Vector4 border)
        {
            var path = $"Assets/Art/Nivel3_DeadForest/Jefe/UI/{name}.png";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.spriteBorder = border;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
