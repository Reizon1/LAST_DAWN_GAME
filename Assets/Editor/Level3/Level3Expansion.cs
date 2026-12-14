using System;
using System.IO;
using System.Linq;
using LastDawn.Combat;
using LastDawn.Enemies;
using LastDawn.Environment;
using LastDawn.Hazards;
using LastDawn.Interaction;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>Adds modular challenges to the saved forest without rebuilding the scene.</summary>
    public static class Level3Expansion
    {
        const string Art = "Assets/Art/Nivel3_DeadForest/Day/";
        const string BridgeSheet = Art + "Puente deslizante 384x64.png";
        const string RefinedBridgeSheet = Art + "Puente deslizante 384x64 refinado.png";
        const string BridgePieces = Art + "Puente_Piezas/";
        const string EnemyArt = "Assets/Art/Enemies/Forest/";
        const string Prefabs = "Assets/Prefabs/Enemies/Forest/";

        [MenuItem("Last Dawn/Nivel 3/Implementar rutas, puente y enemigos")]
        public static void ApplyMenu()
        {
            if (EditorApplication.isPlaying) return;
            var scene = SceneManager.GetSceneByPath(Level3Builder.ScenePath);
            if (!scene.isLoaded || scene.GetRootGameObjects().Any(go => go.name == "Level" &&
                go.transform.Find("Rutas_Bifurcacion") != null && go.transform.Find("Enemigos_Bosque") == null))
                scene = EditorSceneManager.OpenScene(Level3Builder.ScenePath, OpenSceneMode.Single);
            Apply(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        public static void ApplyBatch()
        {
            var scene = EditorSceneManager.OpenScene(Level3Builder.ScenePath, OpenSceneMode.Single);
            Apply(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        public static void Apply(Scene scene)
        {
            var level = scene.GetRootGameObjects().First(go => go.name == "Level").transform;
            // Con la reconstrucción de Level3Rework aplicada, los tramos antiguos ya no existen: no se recrean.
            if (level.Find("Tramo2_Puente") != null)
            {
                Debug.Log("Nivel 3 reconstruido con Level3Rework; Level3Expansion no añade nada.");
                return;
            }
            EnsureBridgeSlices();
            if (level.Find("Rutas_Bifurcacion") != null)
            {
                RemoveMounds(level, 157, 213, 251);
                PolishEnemyPrefabs();
                PolishLiquid(level);
                EnsureLatchMarker(level.Find("Puente_Cooperativo/Seguro_Interactuar"));
                EditorSceneManager.MarkSceneDirty(scene);
                Debug.Log("Nivel 3 ya ampliado; no se duplicaron los objetos editables.");
                return;
            }

            BuildBranch(level);
            BuildBridge(level);
            BuildContaminatedCrossing(level);
            BuildEnemies(level);
            PolishEnemyPrefabs();
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Nivel 3 ampliado: bifurcación, puente cooperativo, paso radiactivo y 4 tipos de enemigos.");
        }

        static Transform Group(Transform parent, string name)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            return root;
        }

        static Sprite ForestSprite(string name) => AssetDatabase.LoadAllAssetsAtPath(Art + "DeadForest Tileset32x32.png")
            .OfType<Sprite>().First(sprite => sprite.name == name);

        static Sprite FragileSprite(string name) => AssetDatabase.LoadAllAssetsAtPath(Art + "Suelo frágil.png")
            .OfType<Sprite>().First(sprite => sprite.name == name);

        static Sprite BridgeSprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(BridgePieces + name + ".png");

        static ForestGroundSegment Solid(Transform parent, string name, int left, float top, int width, int depth)
        {
            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(left, top);
            var segment = go.AddComponent<ForestGroundSegment>();
            segment.Configure(ForestSprite("ForestTop"), ForestSprite("ForestFill"), width, depth);
            return segment;
        }

        static void CutGround(Transform level, int from, int to)
        {
            var modular = level.Find("Playground/Suelo_Modular");
            foreach (var segment in modular.GetComponentsInChildren<ForestGroundSegment>().ToArray())
            {
                var left = Mathf.RoundToInt(segment.Left);
                var right = left + segment.Width;
                if (right <= from || left >= to) continue;
                if (left < from) Solid(modular, segment.name + "_Izq", left, segment.Top, from - left, segment.Depth);
                if (right > to) Solid(modular, segment.name + "_Der", to, segment.Top, right - to, segment.Depth);
                UnityEngine.Object.DestroyImmediate(segment.gameObject);
            }
        }

        static void RemoveOriginalFragile(Transform level, int from, int to)
        {
            var blocks = level.Find("Bloques_fragiles");
            foreach (Transform child in blocks.Cast<Transform>().ToArray())
            {
                var x = Mathf.FloorToInt(child.position.x);
                if (x >= from && x < to) UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
        }

        static void BuildBranch(Transform level)
        {
            var root = Group(level, "Rutas_Bifurcacion");
            RemoveMounds(level, 63, 73, 110, 120);

            // The lower route remains on the continuous floor; its former brittle trio becomes solid.
            RemoveOriginalFragile(level, 86, 89);
            Solid(level.Find("Playground/Suelo_Modular"), "Ruta_Inferior_086_089", 86, 0f, 3, 5);

            var starts = new[] { 61, 69, 77, 85, 93, 101, 109 };
            var heights = new[] { 2f, 2.7f, 3.3f, 3.3f, 2.9f, 2.3f, 1.6f };
            for (var i = 0; i < starts.Length; i++)
            {
                var width = i == starts.Length - 1 ? 5f : 6f;
                var top = heights[i];
                var go = new GameObject($"Ruta_Superior_Plataforma_{i + 1:00}") { layer = Layer.Ground };
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3(starts[i] + width * 0.5f, top - 0.25f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ForestSprite("ForestTop");
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(width, 1f);
                sr.sortingOrder = 2;
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(width, 0.5f);
                box.usedByEffector = true;
                var effector = go.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.useOneWayGrouping = true;
            }
        }

        static void BuildBridge(Transform level)
        {
            const int gapLeft = 148;
            const int gapRight = 156;
            CutGround(level, gapLeft, gapRight);
            RemoveMounds(level, 157);
            var root = Group(level, "Puente_Cooperativo");

            var plate = new GameObject("Placa_Presion") { layer = Layer.Interactable };
            plate.transform.SetParent(root, false);
            plate.transform.position = new Vector3(144.8f, -0.5f);
            var plateRenderer = plate.AddComponent<SpriteRenderer>();
            plateRenderer.sortingOrder = 4;
            var pressure = plate.AddComponent<ForestPressurePlate>();
            pressure.Configure(BridgeSprite("PlateNormal"), BridgeSprite("PlateHalf"),
                BridgeSprite("PlatePressed"), 0f);

            for (var i = 0; i < 4; i++)
                Decoration(root, "Riel_" + i, BridgeSprite("Rail"), new Vector3(149f + i * 2f, -1.1f), 0);
            Decoration(root, "Alojamiento", BridgeSprite("Housing"), new Vector3(147f, -0.6f), 3);
            Decoration(root, "Receptor", BridgeSprite("Receiver"), new Vector3(157f, -0.6f), 3);

            var beam = new GameObject("Tablero_Deslizante") { layer = Layer.Ground };
            beam.transform.SetParent(root, false);
            beam.transform.position = new Vector3(140f, 0f);
            var body = beam.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.freezeRotation = true;
            var box = beam.AddComponent<BoxCollider2D>();
            box.size = new Vector2(8f, 0.44f);
            box.offset = new Vector2(4f, -0.22f);
            for (var i = 0; i < 8; i++)
            {
                var piece = i == 0 ? "BridgeLeft" : i == 7 ? "BridgeRight" :
                    i % 2 == 0 ? "BridgeCenterB" : "BridgeCenterA";
                Decoration(beam.transform, $"Tablon_{i:00}", BridgeSprite(piece),
                    new Vector3(i + 0.5f, -0.5f), 0, true);
            }
            var bridge = beam.AddComponent<ForestSlidingBridge>();
            bridge.Configure(pressure, 140f, 148f, 2.4f);

            var latch = new GameObject("Seguro_Interactuar") { layer = Layer.Interactable };
            latch.transform.SetParent(root, false);
            latch.transform.position = new Vector3(158f, 0.85f);
            var latchRenderer = latch.AddComponent<SpriteRenderer>();
            latchRenderer.sortingOrder = 5;
            var trigger = latch.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(2.2f, 2.2f);
            var interaction = latch.AddComponent<Interactable>();
            interaction.Configure(InteractorFilter.Any, "Asegurar puente", null);
            latch.AddComponent<ForestBridgeLatch>().Configure(bridge,
                BridgeSprite("LatchOpen"), BridgeSprite("LatchClosed"));
            EnsureLatchMarker(latch.transform);
        }

        static void EnsureLatchMarker(Transform latch)
        {
            if (latch == null || latch.Find("Aviso_Interaccion") != null) return;
            var marker = new GameObject("Aviso_Interaccion");
            marker.transform.SetParent(latch, false);
            marker.transform.localPosition = new Vector3(0f, 1.15f);
            marker.transform.localScale = Vector3.one * 0.42f;
            var renderer = marker.AddComponent<SpriteRenderer>();
            renderer.sprite = BridgeSprite("LatchOpen");
            renderer.color = new Color(0.85f, 0.79f, 0.52f);
            renderer.sortingLayerName = "Effects";
            renderer.sortingOrder = 5;
            latch.GetComponent<Interactable>().Configure(InteractorFilter.Any, "Asegurar puente", marker);
            marker.SetActive(false);
        }

        static SpriteRenderer Decoration(Transform parent, string name, Sprite sprite, Vector3 local,
            int order, bool localPosition = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            if (localPosition) go.transform.localPosition = local;
            else go.transform.position = local;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        static void BuildContaminatedCrossing(Transform level)
        {
            CutGround(level, 212, 252);
            RemoveMounds(level, 213, 251);
            RemoveOriginalFragile(level, 212, 252);
            var root = Group(level, "Paso_Contaminado");
            var normal = Group(root, "Islas_Solidas");
            var fragile = Group(root, "Islas_Agrietadas");
            for (var i = 0; i < 8; i++)
            {
                var start = 213 + i * 5;
                if (i % 2 == 0)
                {
                    Solid(normal, $"Isla_{start:000}_{start + 3:000}", start, 0f, 3, 2);
                    continue;
                }
                for (var x = start; x < start + 3; x++) Fragile(fragile, x);
            }

            var liquid = new GameObject("Residuo_Radiactivo") { layer = Layer.Hazard };
            liquid.transform.SetParent(root, false);
            liquid.transform.position = new Vector3(232f, -1.45f);
            var surface = new GameObject("Superficie_Ambar");
            surface.transform.SetParent(liquid.transform, false);
            var sr = surface.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_312_Ambar.png");
            sr.drawMode = SpriteDrawMode.Simple;
            surface.transform.localScale = new Vector3(40f / sr.sprite.bounds.size.x, 1f, 1f);
            sr.color = new Color(0.72f, 0.78f, 0.58f, 0.95f);
            sr.sortingOrder = 0;

            var bubbleSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png");
            var bubbles = new SpriteRenderer[11];
            for (var i = 0; i < bubbles.Length; i++)
            {
                var bubble = Decoration(liquid.transform, "Burbuja_" + i, bubbleSprite,
                    liquid.transform.position, 1);
                bubble.color = new Color(0.75f, 0.73f, 0.38f);
                bubbles[i] = bubble;
            }
            liquid.AddComponent<ToxicPool>().Configure(40f, 8f, 0.75f, bubbles);
            var glow = new GameObject("Resplandor_Residuo");
            glow.transform.SetParent(liquid.transform, false);
            var light = glow.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = new Color(0.62f, 0.63f, 0.25f);
            light.intensity = 0.2f;
            light.pointLightOuterRadius = 12f;
        }

        static void RemoveMounds(Transform level, params int[] starts)
        {
            var root = level.Find("Playground/Monticulos_Modulares");
            if (root == null) return;
            foreach (Transform child in root.Cast<Transform>().ToArray())
                if (starts.Contains(Mathf.RoundToInt(child.position.x)))
                    UnityEngine.Object.DestroyImmediate(child.gameObject);
        }

        static void PolishLiquid(Transform level)
        {
            var surface = level.Find("Paso_Contaminado/Residuo_Radiactivo/Superficie_Ambar");
            if (surface == null) return;
            var sr = surface.GetComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_312_Ambar.png");
            sr.drawMode = SpriteDrawMode.Simple;
            surface.localScale = new Vector3(40f / sr.sprite.bounds.size.x, 1f, 1f);
        }

        static void Fragile(Transform parent, int x)
        {
            var go = new GameObject($"Bloque_Agrietado_{x:000}") { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x + 0.5f, -0.5f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = FragileSprite("FragileIntact");
            renderer.sortingOrder = 2;
            go.AddComponent<BoxCollider2D>().size = Vector2.one;
            go.AddComponent<ForestFragileBlock>().Configure(FragileSprite("FragileIntact"),
                FragileSprite("FragileCracked"), FragileSprite("FragileBroken"), 0.8f);
        }

        static void EnsureBridgeSlices()
        {
            if (!AssetDatabase.IsValidFolder(BridgePieces.TrimEnd('/')))
                AssetDatabase.CreateFolder(Art.TrimEnd('/'), "Puente_Piezas");
            var entries = new[]
            {
                ("BridgeLeft", new Rect(2, 32, 32, 32)),
                ("BridgeCenterA", new Rect(34, 32, 32, 32)),
                ("BridgeCenterB", new Rect(66, 32, 32, 32)),
                ("BridgeRight", new Rect(98, 32, 31, 32)),
                ("Rail", new Rect(128, 32, 64, 32)),
                ("Housing", new Rect(192, 32, 64, 32)),
                ("Receiver", new Rect(256, 32, 64, 32)),
                ("LatchOpen", new Rect(320, 32, 32, 32)),
                ("LatchClosed", new Rect(352, 32, 32, 32)),
                ("PlateNormal", new Rect(0, 0, 64, 32)),
                ("PlateHalf", new Rect(64, 0, 64, 32)),
                ("PlatePressed", new Rect(128, 0, 64, 32))
            };
            var sheet = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            sheet.LoadImage(File.ReadAllBytes(BridgeSheet));
            var refined = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            refined.LoadImage(File.ReadAllBytes(RefinedBridgeSheet));
            foreach (var entry in entries)
            {
                var path = BridgePieces + entry.Item1 + ".png";
                var sourcePath = entry.Item1.StartsWith("Plate") ? RefinedBridgeSheet : BridgeSheet;
                if (File.Exists(path) && File.GetLastWriteTimeUtc(path) >= File.GetLastWriteTimeUtc(sourcePath)) continue;
                var rect = entry.Item2;
                var piece = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
                var source = entry.Item1.StartsWith("Plate") ? refined : sheet;
                piece.SetPixels(source.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height));
                piece.Apply();
                File.WriteAllBytes(path, piece.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(piece);
                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 32;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            UnityEngine.Object.DestroyImmediate(sheet);
            UnityEngine.Object.DestroyImmediate(refined);
        }

        static void BuildEnemies(Transform level)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Enemies/Forest"))
                AssetDatabase.CreateFolder("Assets/Prefabs/Enemies", "Forest");
            if (!AssetDatabase.IsValidFolder("Assets/Art/Enemies/Forest/Controllers"))
                AssetDatabase.CreateFolder("Assets/Art/Enemies/Forest", "Controllers");
            var root = Group(level, "Enemigos_Bosque");
            Spawn(root, 9, 75f, 0f);
            Spawn(root, 9, 104f, 0f);
            Spawn(root, 3, 89f, 5f);
            Spawn(root, 2, 189f, 3.2f);
            Spawn(root, 2, 204f, 3.2f);
            Spawn(root, 4, 241f, 3.1f);
        }

        static void Spawn(Transform parent, int type, float x, float y)
        {
            var prefab = EnemyPrefab(type);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.name = $"Monster_{type}_{Mathf.RoundToInt(x)}";
            instance.transform.position = new Vector3(x, y);
        }

        static GameObject EnemyPrefab(int type)
        {
            var path = Prefabs + $"Monster_{type}.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null) return prefab;

            var root = new GameObject($"Monster_{type}") { layer = Layer.Enemy };
            var body = root.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.gravityScale = type == 9 ? 3f : 0f;
            var box = root.AddComponent<BoxCollider2D>();
            box.size = type == 9 ? new Vector2(1.2f, 0.7f) : new Vector2(1.15f, 1.05f);
            box.offset = type == 9 ? new Vector2(0f, 0.35f) : Vector2.zero;
            root.AddComponent<Health>();
            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = type == 9 ? new Vector3(0f, 0.51f) : Vector3.zero;
            visual.transform.localScale = Vector3.one * VisualScale(type);
            var sprite = visual.AddComponent<SpriteRenderer>();
            sprite.sprite = Frame(type, "Idle", 0);
            sprite.sortingLayerName = "Characters";
            sprite.color = type switch
            {
                2 => new Color(0.82f, 0.77f, 0.70f),
                3 => new Color(0.75f, 0.73f, 0.78f),
                4 => new Color(0.82f, 0.75f, 0.76f),
                _ => new Color(0.78f, 0.78f, 0.73f)
            };
            var animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = Controller(type);
            root.AddComponent<ForestEnemy>().Configure(type != 9,
                type switch { 2 => 28f, 3 => 21f, 4 => 34f, _ => 27f },
                type switch { 2 => 3f, 3 => 3.4f, 4 => 2.7f, _ => 2f },
                type == 4 ? 12f : 8f, type == 4 ? 2.2f : 1.8f, animator, sprite);

            prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        static float VisualScale(int type) => type switch
        {
            2 => 0.27f,
            3 => 0.33f,
            4 => 0.34f,
            _ => 0.42f
        };

        static void PolishEnemyPrefabs()
        {
            foreach (var type in new[] { 2, 3, 4, 9 })
            {
                var path = Prefabs + $"Monster_{type}.prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) continue;
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var visual = root.transform.Find("Visual");
                    visual.localScale = Vector3.one * VisualScale(type);
                    if (type == 9) visual.localPosition = new Vector3(0f, 0.51f);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
        }

        static RuntimeAnimatorController Controller(int type)
        {
            var path = EnemyArt + $"Controllers/Monster_{type}.controller";
            var existing = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(path);
            if (existing != null) return existing;
            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            var machine = controller.layers[0].stateMachine;
            foreach (var stateName in new[] { "Idle", "Move", "Attack", "Die" })
            {
                var action = stateName switch
                {
                    "Move" => type == 9 ? "Walking" : "Fly",
                    "Die" => "Dying",
                    _ => stateName
                };
                var clip = Clip(type, action, stateName, stateName == "Idle" || stateName == "Move");
                var state = machine.AddState(stateName);
                state.motion = clip;
                if (stateName == "Idle") machine.defaultState = state;
            }
            EditorUtility.SetDirty(controller);
            return controller;
        }

        static AnimationClip Clip(int type, string action, string state, bool loop)
        {
            var path = EnemyArt + $"Controllers/Monster_{type}_{state}.anim";
            var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null) return existing;
            var clip = new AnimationClip { frameRate = 18, wrapMode = loop ? WrapMode.Loop : WrapMode.Once };
            var keys = Enumerable.Range(0, 18).Select(i => new ObjectReferenceKeyframe
            {
                time = i / 18f,
                value = Frame(type, action, i)
            }).ToArray();
            if (keys.Any(key => key.value == null)) throw new InvalidOperationException($"Faltan cuadros Monster_{type}/{action}");
            AnimationUtility.SetObjectReferenceCurve(clip, new EditorCurveBinding
            {
                path = "",
                type = typeof(SpriteRenderer),
                propertyName = "m_Sprite"
            }, keys);
            AssetDatabase.CreateAsset(clip, path);
            var serialized = new SerializedObject(clip);
            var loopProperty = serialized.FindProperty("m_AnimationClipSettings.m_LoopTime");
            if (loopProperty != null)
            {
                loopProperty.boolValue = loop;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            return clip;
        }

        static Sprite Frame(int type, string action, int index) => AssetDatabase.LoadAssetAtPath<Sprite>(
            EnemyArt + $"Monster_{type}/{action}/frame_{index:000}.png");
    }
}
