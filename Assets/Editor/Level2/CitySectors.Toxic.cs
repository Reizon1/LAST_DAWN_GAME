using System.IO;
using LastDawn.Hazards;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.EditorTools.Level2
{
    public static partial class CitySectors
    {
        const string BubblePath = "Assets/Art/Nivel2_Ciudad/FX/FX_Burbuja_Quimica.png";

        public static ToxicPool AddToxicPool(Transform parent, string name, float x0, float x1, float floorY, bool yellow = false)
        {
            var width = x1 - x0 - 0.25f;
            var center = (x0 + x1) * 0.5f;
            var surfaceY = floorY + 0.42f;
            var root = new GameObject(name) { layer = Layer.Trigger };
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(center, surfaceY, 0f);

            var rim = yellow ? new Color(0.70f, 0.78f, 0.19f) : new Color(0.25f, 0.77f, 0.20f);
            AddPoolVisual(root.transform, width, yellow);
            AddEdgeWarning(root.transform, x0, x1, yellow);
            if (width > 8f) AddWarningVapor(root.transform, width, rim);

            var glow = new GameObject("Resplandor_2D");
            glow.transform.SetParent(root.transform, false);
            var light = glow.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = rim;
            light.intensity = 0.28f;
            light.pointLightOuterRadius = Mathf.Max(2f, width * 0.65f);
            light.pointLightInnerRadius = 0.2f;

            var sprite = EnsureBubbleSprite();
            var bubbles = new SpriteRenderer[7];
            for (var i = 0; i < bubbles.Length; i++)
            {
                var bubble = new GameObject("Burbuja_" + (i + 1));
                bubble.transform.SetParent(root.transform, false);
                var sr = bubble.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.color = rim;
                sr.sortingLayerName = CityKit.LayerProps;
                sr.sortingOrder = 2;
                bubbles[i] = sr;
            }
            var hazard = root.AddComponent<ToxicPool>();
            hazard.Configure(width, 8f, 0.75f, bubbles);
            return hazard;
        }

        // The damage area stays a simple box; only the rendered shoreline is irregular.
        public static void PolishPoolVisual(ToxicPool pool)
        {
            var liquid = pool.transform.Find("Liquido");
            var surface = pool.transform.Find("Superficie");
            if (liquid != null) Object.DestroyImmediate(liquid.gameObject);
            if (surface != null) Object.DestroyImmediate(surface.gameObject);
            var yellow = pool.name.Contains("Distrito");
            AddPoolVisual(pool.transform, pool.Width, yellow);
            var center = pool.transform.position.x;
            var halfWidth = (pool.Width + 0.25f) * 0.5f;
            AddEdgeWarning(pool.transform, center - halfWidth, center + halfWidth, yellow);
            if (pool.Width > 8f) AddWarningVapor(pool.transform, pool.Width,
                yellow ? new Color(0.70f, 0.78f, 0.19f) : new Color(0.25f, 0.77f, 0.20f));
            var light = pool.GetComponentInChildren<Light2D>(true);
            if (light != null) light.intensity = 0.28f;
        }

        static void AddPoolVisual(Transform parent, float width, bool yellow)
        {
            var sprite = EnsurePoolSprite(width, yellow);
            var go = parent.Find("Liquido_Organico");
            if (go == null)
            {
                go = new GameObject("Liquido_Organico").transform;
                go.SetParent(parent, false);
            }
            go.localPosition = new Vector3(0f, -0.27f, 0f);
            go.localScale = new Vector3(1f, 0.72f, 1f);
            var renderer = go.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = go.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerName = CityKit.LayerProps;
            renderer.sortingOrder = 1;
            renderer.color = Color.white;
        }

        static void AddEdgeWarning(Transform parent, float x0, float x1, bool yellow)
        {
            var marker = EnsurePoolSprite(1f, yellow);
            for (var i = 0; i < 2; i++)
            {
                var name = i == 0 ? "Mancha_Borde_Izquierdo" : "Mancha_Borde_Derecho";
                var go = parent.Find(name);
                if (go == null)
                {
                    go = new GameObject(name).transform;
                    go.SetParent(parent, false);
                }
                go.position = new Vector3(i == 0 ? x0 - 0.45f : x1 + 0.45f, 0.04f, 0f);
                go.localScale = new Vector3(1.3f, 0.24f, 1f);
                var renderer = go.GetComponent<SpriteRenderer>();
                if (renderer == null) renderer = go.gameObject.AddComponent<SpriteRenderer>();
                renderer.sprite = marker;
                renderer.sortingLayerName = CityKit.LayerProps;
                renderer.sortingOrder = 2;
                renderer.color = new Color(0.90f, 0.95f, 0.78f, 0.9f);
            }
        }

        static Sprite EnsurePoolSprite(float width, bool yellow)
        {
            var pixelsWide = Mathf.Max(32, Mathf.RoundToInt(width * 32f));
            var path = $"Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_{pixelsWide}_{(yellow ? "Ambar" : "Verde")}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) return sprite;
            const int height = 32;
            var texture = new Texture2D(pixelsWide, height, TextureFormat.RGBA32, false);
            var colors = new Color32[pixelsWide * height];
            for (var x = 0; x < pixelsWide; x++)
            {
                var u = (float)x / pixelsWide;
                var wave = 23 + Mathf.RoundToInt(2f * Mathf.Sin(u * 13f) + Mathf.Sin(u * 31f + 1f));
                var end = Mathf.Min(x, pixelsWide - 1 - x);
                var edge = Mathf.Clamp01(end / 9f);
                for (var y = 0; y < height; y++)
                {
                    if (y > wave || y < 2) continue;
                    var fleck = Mathf.PerlinNoise(x * 0.13f, y * 0.17f);
                    var alpha = (byte)(255f * edge * (y < 5 ? (y - 1f) / 4f : 1f));
                    Color32 color;
                    if (y >= wave - 2)
                        color = yellow ? new Color32(173, 190, 57, alpha) : new Color32(62, 185, 52, alpha);
                    else if (y >= wave - 6)
                        color = yellow ? new Color32(95, 121, 31, alpha) : new Color32(22, 105, 39, alpha);
                    else
                        color = yellow ? new Color32(47, 63, 22, alpha) : new Color32(10, 58, 32, alpha);
                    if (fleck > 0.68f && y > 8 && y < wave - 3) color.a = (byte)(color.a * 0.72f);
                    colors[y * pixelsWide + x] = color;
                }
            }
            texture.SetPixels32(colors);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void AddWarningVapor(Transform parent, float width, Color color)
        {
            var child = parent.Find("Vapor_Visible_Desde_Borde");
            if (child == null)
            {
                child = new GameObject("Vapor_Visible_Desde_Borde").transform;
                child.SetParent(parent, false);
                child.localPosition = new Vector3(0f, 0.3f, 0f);
            }
            var particles = child.GetComponent<ParticleSystem>();
            if (particles == null) particles = child.gameObject.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 2.4f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.55f);
            main.startColor = new Color(color.r, color.g, color.b, 0.24f);
            main.maxParticles = 16;
            var emission = particles.emission;
            emission.rateOverTime = 2.5f;
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(width - 0.7f, 0.05f, 0f);
            var velocity = particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            velocity.y = new ParticleSystem.MinMaxCurve(1.2f, 1.2f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = EnsureVaporMaterial();
            renderer.sortingLayerName = CityKit.LayerProps;
            renderer.sortingOrder = 3;
            particles.Play();
        }

        static Material EnsureVaporMaterial()
        {
            const string texturePath = "Assets/Art/Nivel2_Ciudad/FX/FX_Residuo_Vapor.png";
            const string materialPath = "Assets/Art/Nivel2_Ciudad/FX/Mat_Residuo_Vapor.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material != null)
            {
                var existing = (TextureImporter)AssetImporter.GetAtPath(texturePath);
                if (existing != null && existing.filterMode != FilterMode.Point)
                {
                    existing.filterMode = FilterMode.Point;
                    existing.SaveAndReimport();
                }
                return material;
            }
            var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            var colors = new Color32[32 * 32];
            for (var y = 0; y < 32; y++)
            for (var x = 0; x < 32; x++)
            {
                var nx = (x - 15.5f) / 15.5f;
                var ny = (y - 15.5f) / 15.5f;
                var distance = nx * nx + ny * ny;
                var alpha = (byte)(Mathf.Clamp01(1f - distance) * 130f);
                colors[y * 32 + x] = new Color32(255, 255, 255, alpha);
            }
            texture.SetPixels32(colors);
            texture.Apply();
            File.WriteAllBytes(texturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(texturePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            material = new Material(Shader.Find("Sprites/Default"));
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            AssetDatabase.CreateAsset(material, materialPath);
            return material;
        }

        static Sprite EnsureBubbleSprite()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BubblePath);
            if (sprite != null) return sprite;
            var texture = new Texture2D(24, 24, TextureFormat.RGBA32, false);
            var pixels = new Color32[24 * 24];
            for (var y = 0; y < 24; y++)
            for (var x = 0; x < 24; x++)
            {
                var distance = Vector2.Distance(new Vector2(x, y), new Vector2(11.5f, 11.5f));
                var edge = distance >= 8.2f && distance <= 10.2f;
                var highlight = x >= 6 && x <= 8 && y >= 15 && y <= 17;
                pixels[y * 24 + x] = edge || highlight ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(BubblePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(BubblePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(BubblePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 24f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(BubblePath);
        }

        public static SpriteRenderer AddBuildingBackdrop(Transform parent)
        {
            var sprite = CityArt.Layer("BG_Edificio_Derrumbado");
            if (sprite == null) return null;
            var go = new GameObject("Fondo_Edificio_Derrumbado");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(284f, 7f, 0f);
            go.transform.localScale = new Vector3(56f / sprite.bounds.size.x, 14f / sprite.bounds.size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerName = CityKit.LayerNear;
            renderer.sortingOrder = 7;
            renderer.color = new Color(0.76f, 0.72f, 0.76f);
            return renderer;
        }
    }
}
