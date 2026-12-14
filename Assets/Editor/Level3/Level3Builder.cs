using System;
using System.Linq;
using LastDawn.CameraSystem;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Core;
using LastDawn.EditorTools.Builders;
using LastDawn.Environment;
using LastDawn.Hazards;
using LastDawn.Player;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>Builds the continuous 300-unit forest and its modular gameplay.</summary>
    public static class Level3Builder
    {
        public const string ScenePath = "Assets/Scenes/Nivel3_BosqueMuerto.unity";
        const string Art = "Assets/Art/Nivel3_DeadForest/Day/";
        public const int Length = 300;
        public const float ForestOrthoSize = 7f;
        static readonly int[] FragileStarts = { 41, 86, 134, 181, 229, 272 };

        [MenuItem("Last Dawn/Construir nivel 3")]
        public static string Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return "Construcción cancelada: hay escenas con cambios sin guardar.";

            ProjectSetup.Run();
            SliceArt();
            LastDawn.EditorTools.AudioTools.AudioBuilder.Build();

            // Keep only Level 3 loaded so its camera, lighting and players are isolated in Play Mode.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneManager.SetActiveScene(scene);
            var systems = new GameObject("--- Systems ---").transform;
            var level = new GameObject("Level").transform;
            var players = new GameObject("Players").transform;

            var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
            light.transform.SetParent(systems);
            light.lightType = Light2D.LightType.Global;
            light.color = new Color(1f, 0.86f, 0.78f);
            light.intensity = 0.95f;

            LastDawn.EditorTools.AudioTools.AudioBuilder.AddManager(systems);
            var hooks = new GameObject("GameAudioHooks").AddComponent<LastDawn.Audio.GameAudioHooks>();
            hooks.transform.SetParent(systems);
            var serialized = new SerializedObject(hooks);
            serialized.FindProperty("levelMusic").stringValue = "music_dead_forest_loop";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            new GameObject("ForestAmbience").AddComponent<ForestAmbience>().transform.SetParent(systems);

            var alex = Spawn("Assets/Prefabs/Players/Alex.prefab", players, 3f);
            var eva = Spawn("Assets/Prefabs/Players/Eva.prefab", players, 5f);
            var canvas = UIBuilder.Canvas("UI_Nivel3", 10);
            UIBuilder.MessageBox(canvas.transform);
            var hud = UIBuilder.Rect(canvas.transform, "HUD", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            MenuBuilder.HealthBar(hud, "Alex", alex.GetComponent<Health>(), false);
            MenuBuilder.HealthBar(hud, "Eva", eva.GetComponent<Health>(), true);
            MenuBuilder.GameMenus(canvas.transform);
            var endingUI = CinematicBuilder.BuildUI(canvas.transform);
            endingUI.Fader.Set(0f);

            var cameraConfig = ProjectSetup.EnsureAsset<CameraConfig>("ForestCameraConfig", c =>
            {
                var original = ProjectSetup.EnsureAsset<CameraConfig>("CameraConfig");
                c.visibleWidth = original.visibleWidth;
                c.visibleHeight = original.visibleHeight;
                c.screenEdgeMargin = original.screenEdgeMargin;
                c.leaderBias = original.leaderBias;
                c.damping = original.damping;
                c.verticalOffset = 3f;
            });
            // El bosque es un recorrido horizontal: la cámara no sigue los saltos.
            cameraConfig.lockVertical = true;
            cameraConfig.fixedY = 5f;
            EditorUtility.SetDirty(cameraConfig);
            var limiter = new GameObject("CoopSeparationLimiter").AddComponent<CoopSeparationLimiter>();
            limiter.transform.SetParent(systems);
            limiter.Configure(cameraConfig, alex, eva);
            var flow = new GameObject("LevelFlow").AddComponent<LevelFlow>();
            flow.transform.SetParent(systems);
            flow.Configure(ProjectSetup.EnsureAsset<LevelFlowConfig>("LevelFlowConfig"));
            var completion = new GameObject("LevelCompletion").AddComponent<LevelCompletion>();
            completion.transform.SetParent(systems);
            completion.Configure(3);

            var bounds = new GameObject("CameraBounds") { layer = Layer.Trigger };
            bounds.transform.SetParent(level);
            var polygon = bounds.AddComponent<PolygonCollider2D>();
            polygon.isTrigger = true;
            polygon.SetPath(0, new[] { new Vector2(0, -7), new Vector2(Length, -7), new Vector2(Length, 13), new Vector2(0, 13) });
            var brain = LevelBuilder.BuildCamera(systems, cameraConfig, alex.transform, eva.transform, polygon);
            var forestCamera = brain.GetComponent<Camera>();
            forestCamera.backgroundColor = new Color32(76, 14, 30, 255);
            forestCamera.orthographicSize = ForestOrthoSize;
            var pixelPerfect = forestCamera.GetComponent<PixelPerfectCamera>();
            pixelPerfect.refResolutionY = 400;
            // The pixel-perfect Cinemachine extension forces this scene back to a tighter
            // frame at common Game View sizes. Point-filtered sprites remain crisp.
            pixelPerfect.enabled = false;
            var virtualCamera = systems.Find("CM_Coop").GetComponent<CinemachineCamera>();
            var forestLens = virtualCamera.Lens;
            forestLens.OrthographicSize = ForestOrthoSize;
            virtualCamera.Lens = forestLens;
            virtualCamera.GetComponent<CinemachinePixelPerfect>().enabled = false;

            BuildBackdrop(level);
            BuildGround(level);
            BuildFragile(level);
            Level3Expansion.Apply(scene);
            BuildFinish(level, alex, eva, completion, endingUI);
            Level3Rework.Apply(scene);
            var fall = new GameObject("Abismo") { layer = Layer.Trigger };
            fall.transform.SetParent(level);
            fall.transform.position = new Vector3(Length * 0.5f, -6.5f);
            var fallBox = fall.AddComponent<BoxCollider2D>();
            fallBox.isTrigger = true;
            fallBox.size = new Vector2(Length + 10, 1);
            fall.AddComponent<KillZone>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            MenuBuilder.RegisterScenes();
            AssetDatabase.SaveAssets();
            return $"Nivel 3: {Length} unidades, rutas, puente, líquido y enemigos. {ScenePath}";
        }

        public static void BuildBatch() => Debug.Log(Build());

        static PlayerMotor Spawn(string prefabPath, Transform parent, float x)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) throw new InvalidOperationException($"Missing player prefab: {prefabPath}");
            var player = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, parent)).GetComponent<PlayerMotor>();
            player.transform.position = new Vector3(x, 0.3f);
            return player;
        }

        static void BuildBackdrop(Transform level)
        {
            var root = new GameObject("Parallax").transform;
            root.SetParent(level);
            var names = new[] { "DeadForest_BG_0", "Clouds_Back", "DeadForest_BG_1", "Clouds_Mid", "DeadForest_BG_2", "Clouds_Front", "DeadForest_BG_3", "DeadForest_BG_4" };
            var factors = new[] { 0.96f, 0.93f, 0.84f, 0.78f, 0.68f, 0.61f, 0.48f, 0.25f };
            for (var i = 0; i < names.Length; i++)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + names[i] + ".png");
                if (sprite == null) throw new InvalidOperationException($"Missing forest backdrop: {names[i]}");
                var go = new GameObject(names[i]);
                go.transform.SetParent(root);
                var baseY = names[i].StartsWith("Clouds_") ? 5f : i == 7 ? -0.8f : 0f;
                go.transform.position = new Vector3(10f, baseY - sprite.bounds.min.y, 0f);
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.drawMode = SpriteDrawMode.Tiled;
                renderer.size = new Vector2(Mathf.Max(52f, sprite.bounds.size.x), sprite.bounds.size.y);
                renderer.sortingLayerName = i < 4 ? "BackgroundFar" : i < 7 ? "Background_Mid" : "BackgroundNear";
                renderer.sortingOrder = i;
                go.AddComponent<ParallaxLayer>().Configure(factors[i], 0f, true, new Vector2(10f, 3f), true);
            }
        }

        static void BuildGround(Transform level)
        {
            var top = Sprite("DeadForest Tileset32x32", "ForestTop");
            var fill = Sprite("DeadForest Tileset32x32", "ForestFill");
            var root = new GameObject("Playground").transform;
            root.SetParent(level);
            var modular = new GameObject("Suelo_Modular").transform;
            modular.SetParent(root);
            var previous = 0;
            foreach (var start in FragileStarts.Concat(new[] { Length }))
            {
                for (var x = previous; x < start; x += 8)
                    CreateSegment(modular, $"Tramo_{x:000}_{Mathf.Min(x + 8, start):000}", x, 0f,
                        Mathf.Min(8, start - x), 5, top, fill);
                previous = start + 3;
            }

            var mounds = new GameObject("Monticulos_Modulares").transform;
            mounds.SetParent(root);
            foreach (var x in new[] { 19, 29, 63, 73, 110, 120, 157, 167, 203, 213, 251, 261, 288 })
                CreateSegment(mounds, $"Monticulo_{x}", x, 2f, 3, 2, top, fill);
        }

        static ForestGroundSegment CreateSegment(Transform parent, string name, float left, float topY,
            int width, int depth, Sprite top, Sprite fill)
        {
            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(left, topY, 0f);
            var segment = go.AddComponent<ForestGroundSegment>();
            segment.Configure(top, fill, width, depth);
            return segment;
        }

        [MenuItem("Last Dawn/Nivel 3/Convertir suelo en tramos editables")]
        public static string ModularizeOpenScene()
        {
            if (EditorApplication.isPlaying) return "Sal de Play Mode antes de convertir el suelo.";
            var scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.isLoaded) return "Abre Nivel3_BosqueMuerto antes de convertir el suelo.";
            var level = scene.GetRootGameObjects().First(x => x.name == "Level").transform;
            var root = level.Find("Playground");
            if (root.Find("Suelo_Modular") != null) return "El suelo ya está dividido en tramos.";
            var oldGround = root.Find("Colision_suelo");
            var oldMounds = root.Find("Monticulos_de_piedra");
            var oldTiles = root.Find("Suelo_300m");
            if (oldGround == null || oldMounds == null || oldTiles == null)
                throw new InvalidOperationException("Faltan piezas del suelo original del nivel 3.");

            var top = Sprite("DeadForest Tileset32x32", "ForestTop");
            var fill = Sprite("DeadForest Tileset32x32", "ForestFill");
            var modular = new GameObject("Suelo_Modular").transform;
            modular.SetParent(root, false);
            foreach (Transform old in oldGround)
            {
                var bounds = old.GetComponent<BoxCollider2D>().bounds;
                var end = Mathf.RoundToInt(bounds.max.x);
                for (var x = Mathf.RoundToInt(bounds.min.x); x < end; x += 8)
                    CreateSegment(modular, $"Tramo_{x:000}_{Mathf.Min(x + 8, end):000}", x,
                        bounds.max.y, Mathf.Min(8, end - x), Mathf.RoundToInt(bounds.size.y), top, fill);
            }
            var mounds = new GameObject("Monticulos_Modulares").transform;
            mounds.SetParent(root, false);
            foreach (Transform old in oldMounds)
            {
                var bounds = old.GetComponent<BoxCollider2D>().bounds;
                CreateSegment(mounds, old.name, bounds.min.x, bounds.max.y,
                    Mathf.RoundToInt(bounds.size.x), Mathf.RoundToInt(bounds.size.y), top, fill);
            }
            Undo.RegisterCreatedObjectUndo(modular.gameObject, "Crear tramos de suelo editables");
            Undo.RegisterCreatedObjectUndo(mounds.gameObject, "Crear montículos editables");
            Undo.DestroyObjectImmediate(oldTiles.gameObject);
            Undo.DestroyObjectImmediate(oldGround.gameObject);
            Undo.DestroyObjectImmediate(oldMounds.gameObject);
            var grid = root.GetComponent<Grid>();
            if (grid != null) Undo.DestroyObjectImmediate(grid);
            EditorSceneManager.SaveScene(scene);
            return $"Suelo dividido en {modular.childCount} tramos y {mounds.childCount} montículos editables.";
        }

        static void BuildFragile(Transform level)
        {
            var intact = Sprite("Suelo frágil", "FragileIntact");
            var cracked = Sprite("Suelo frágil", "FragileCracked");
            var broken = Sprite("Suelo frágil", "FragileBroken");
            var root = new GameObject("Bloques_fragiles").transform;
            root.SetParent(level);
            foreach (var start in FragileStarts)
            for (var i = 0; i < 3; i++)
            {
                var block = new GameObject($"Bloque_{start + i}") { layer = Layer.Ground };
                block.transform.SetParent(root);
                block.transform.position = new Vector3(start + i + 0.5f, -0.5f);
                var sr = block.AddComponent<SpriteRenderer>();
                sr.sprite = intact;
                sr.sortingLayerName = "Default";
                sr.sortingOrder = 1;
                block.AddComponent<BoxCollider2D>().size = Vector2.one;
                block.AddComponent<ForestFragileBlock>().Configure(intact, cracked, broken, 0.8f);
            }
        }

        static void BuildFinish(Transform level, PlayerMotor alex, PlayerMotor eva, LevelCompletion completion,
            CinematicBuilder.UIRefs ui)
        {
            var go = new GameObject("Fin_300m") { layer = Layer.Trigger };
            go.transform.SetParent(level);
            go.transform.position = new Vector3(299f, 1f);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(2f, 4f);
            go.AddComponent<ForestLevelFinish>().Configure(alex, eva, completion, ui.Title, ui.Fader);
        }

        static Sprite Sprite(string sheet, string name) =>
            AssetDatabase.LoadAllAssetsAtPath(Art + sheet + ".png").OfType<Sprite>().First(s => s.name == name);

        static void SliceArt()
        {
            Slice(Art + "DeadForest Tileset32x32.png", new[]
            {
                ("ForestTop", new Rect(128, 224, 32, 32)),
                ("ForestFill", new Rect(128, 192, 32, 32))
            });
            Slice(Art + "Suelo frágil.png", new[]
            {
                ("FragileIntact", new Rect(0, 33, 32, 32)),
                ("FragileCracked", new Rect(33, 33, 32, 32)),
                ("FragileBroken", new Rect(0, 0, 32, 32))
            });
        }

        static void Slice(string path, (string name, Rect rect)[] entries)
        {
            var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Select(s => s.name).ToArray();
            if (entries.All(entry => existing.Contains(entry.name))) return;
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 32;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var rects = entries.Select(entry => new SpriteRect
            {
                name = entry.name,
                rect = entry.rect,
                alignment = SpriteAlignment.Custom,
                pivot = new Vector2(0.5f, 0.5f),
                spriteID = GUID.Generate()
            }).ToArray();
            provider.SetSpriteRects(rects);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(
                rects.Select(rect => new SpriteNameFileIdPair(rect.name, rect.spriteID)));
            provider.Apply();
            importer.SaveAndReimport();
        }
    }
}
