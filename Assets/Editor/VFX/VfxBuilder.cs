using System.Linq;
using LastDawn.EditorTools.Art;
using LastDawn.VFX;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace LastDawn.EditorTools.VFXTools
{
    /// <summary>Prefabs de partículas a partir de las hojas de Assets/Art/VFX y el VfxSpawner de la escena.</summary>
    public static class VfxBuilder
    {
        const string Folder = "Assets/Prefabs/VFX";
        const string Sheets = "Assets/Art/VFX/";
        const string UrpMaterials = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/";

        static readonly (string sheet, int w, int h)[] Cells =
        {
            ("vfx_spark", 8, 8), ("vfx_dust", 16, 16), ("vfx_steam", 16, 16), ("vfx_debris", 4, 4),
            ("vfx_muzzle", 12, 12), ("vfx_impact", 12, 12), ("vfx_slash", 32, 32),
        };

        static Sprite[] Sprites(string sheet) =>
            AssetDatabase.LoadAllAssetsAtPath(Sheets + sheet + ".png").OfType<Sprite>()
                .OrderBy(s => int.TryParse(s.name.Substring(s.name.LastIndexOf('_') + 1), out var n) ? n : 0).ToArray();

        static void Slice(string sheet, int w, int h)
        {
            var path = Sheets + sheet + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var count = tex.width / w;
            if (importer.spriteImportMode == SpriteImportMode.Multiple && Sprites(sheet).Length == count) return;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.SaveAndReimport();
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var rects = Enumerable.Range(0, count).Select(i => new SpriteRect
            {
                name = $"{sheet}_{i}", rect = new Rect(i * w, 0, w, h), alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f), spriteID = GUID.Generate()
            }).ToArray();
            provider.SetSpriteRects(rects);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>()?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
            provider.Apply();
            importer.SaveAndReimport();
        }

        static ParticleSystem Base(string name, string sheet, bool lit, float lifeMin, float lifeMax, float size, int burst,
            float speedMin, float speedMax, float gravity, bool randomFrame)
        {
            var go = new GameObject(name);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.2f;
            main.loop = false;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
            main.startSize = size;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Destroy;
            main.maxParticles = 64;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.05f;
            var tsa = ps.textureSheetAnimation;
            tsa.enabled = true;
            tsa.mode = ParticleSystemAnimationMode.Sprites;
            var sprites = Sprites(sheet);
            foreach (var s in sprites) tsa.AddSprite(s);
            if (randomFrame)
            {
                tsa.frameOverTime = new ParticleSystem.MinMaxCurve(0f);
                tsa.startFrame = new ParticleSystem.MinMaxCurve(0f, sprites.Length - 0.01f);
            }
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(UrpMaterials + (lit ? "Sprite-Lit-Default.mat" : "Sprite-Unlit-Default.mat"));
            r.sortingLayerName = "Effects";
            r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        static ParticleSystem Save(ParticleSystem ps)
        {
            ProjectSetup.EnsureFolder(Folder);
            var prefab = PrefabUtility.SaveAsPrefabAsset(ps.gameObject, $"{Folder}/{ps.name}.prefab");
            Object.DestroyImmediate(ps.gameObject);
            return prefab.GetComponent<ParticleSystem>();
        }

        [MenuItem("Last Dawn/VFX/Construir efectos")]
        public static ParticleSystem[] Build()
        {
            AssetDatabase.Refresh();
            foreach (var (sheet, w, h) in Cells) Slice(sheet, w, h);

            var muzzle = Base("VFX_Fogonazo", "vfx_muzzle", false, 0.1f, 0.1f, 0.375f, 1, 0f, 0f, 0f, false);
            var impact = Base("VFX_Impacto", "vfx_impact", false, 0.15f, 0.15f, 0.375f, 1, 0f, 0f, 0f, false);
            var sparks = Base("VFX_Chispas", "vfx_spark", false, 0.2f, 0.45f, 0.25f, 8, 2f, 5f, 1f, true);
            var dust = Base("VFX_Polvo", "vfx_dust", true, 0.35f, 0.6f, 0.5f, 4, 0.3f, 0.9f, -0.05f, false);
            var dustShape = dust.shape;
            dustShape.shapeType = ParticleSystemShapeType.Cone;
            dustShape.angle = 70f;
            dustShape.rotation = new Vector3(-90f, 0f, 0f);
            var slash = Base("VFX_Filo", "vfx_slash", false, 0.18f, 0.18f, 1f, 1, 0f, 0f, 0f, false);
            var debris = Base("VFX_Escombros", "vfx_debris", true, 0.6f, 1f, 0.125f, 12, 2f, 4.5f, 2f, true);
            var debrisMain = debris.main;
            debrisMain.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            var steam = Base("VFX_Vapor", "vfx_steam", true, 0.8f, 1.2f, 0.6f, 0, 1.5f, 2.6f, -0.1f, false);
            var steamEmission = steam.emission;
            steamEmission.rateOverTime = 22f;
            var steamMain = steam.main;
            steamMain.duration = 1.4f;
            var steamShape = steam.shape;
            steamShape.shapeType = ParticleSystemShapeType.Cone;
            steamShape.angle = 12f;
            steamShape.rotation = new Vector3(-90f, 0f, 0f);
            var sol = steam.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.6f));

            // Orden del enum VfxKind: Muzzle, Impact, Sparks, Dust, Slash, Debris, Steam.
            return new[] { Save(muzzle), Save(impact), Save(sparks), Save(dust), Save(slash), Save(debris), Save(steam) };
        }

        /// <summary>Añade el VfxSpawner y los ganchos a la escena abierta.</summary>
        public static void AddToScene(Transform parent)
        {
            var prefabs = Build();
            var go = new GameObject("VFX");
            go.transform.SetParent(parent, false);
            go.AddComponent<VfxSpawner>().Configure(prefabs);
            go.AddComponent<GameVfxHooks>();
        }
    }
}
