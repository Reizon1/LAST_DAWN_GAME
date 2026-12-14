using LastDawn.Environment;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Level2
{
    /// <summary>
    /// Capas de profundidad del Nivel 2 (§2.2): Far Background (cielo de atardecer y ciudad lejana, el mismo en los seis
    /// sectores), Midground (siluetas de edificios y, más cerca, la calle de edificios del sector 2 o la autopista
    /// elevada al fondo de los sectores 4-6) y polvo ambiental. Playground y Foreground los colocan los sectores.
    /// Factor de parallax: 0 = se mueve con el mundo, cerca de 1 = casi fijo a la cámara.
    /// </summary>
    public static class CityBackdrop
    {
        public const float FarFactor = 0.92f;
        public const float SkylineFactor = 0.78f;
        public const float StreetFactor = 0.45f;
        public const float HighwayFactor = 0.3f;

        public static void Build(Transform level)
        {
            var root = CityKit.Group(level, "Backdrop");
            var anchorY = 4f;

            // Far Background: tira repetida que siempre cubre la vista.
            var far = CityArt.Layer("BG_Ciudad_Atardecer_SinHumo");
            var farW = far.bounds.size.x;
            var farRenderer = CityKit.BackdropStrip(root, "FarBackground_Atardecer", far, 10f, 5.6f, Mathf.Ceil(24f / farW + 2f) * farW,
                CityKit.LayerFar, 0, FarFactor, 0.85f, new Vector2(10f, anchorY), null, true);
            AddAnimatedSmoke(farRenderer);

            // Siluetas lejanas de edificios (todo el nivel).
            var sky = CityArt.Layer("MG_Siluetas_S1");
            var skyW = sky.bounds.size.x;
            CityKit.BackdropStrip(root, "Midground_Siluetas", sky, 10f, 4.6f, Mathf.Ceil(24f / skyW + 2f) * skyW,
                CityKit.LayerMid, 0, SkylineFactor, 0.7f, new Vector2(10f, anchorY), new Color(0.88f, 0.74f, 0.74f), true);

            // Calle de edificios (desde el final del sector 1 hasta el distrito destruido).
            Street(root, 60f, CityLayout.Sectors[2].XEnd);

            // Autopista elevada al fondo (sectores 4 a 6): tramos de puente y pilares en silueta.
            Highway(root, CityLayout.Sectors[3].XStart - 10f, CityLayout.WorldEnd + 10f);

            // Polvo y humo: dos bandas de niebla anaranjada (la textura de niebla del búnker, teñida).
            var fog = BunkerLayers.Load("FX", "FX_Niebla");
            if (fog != null)
            {
                Fog(root, fog, "Polvo_Fondo", "Fog_Back", 2.2f, 5f, 0.8f, new Color(0.95f, 0.55f, 0.35f), 0.16f, 0.1f);
                Fog(root, fog, "Polvo_Frente", "Fog_Front", -0.4f, 2.4f, -0.1f, new Color(0.9f, 0.6f, 0.45f), 0.06f, -0.25f);
            }
        }

        static void Street(Transform root, float x0, float x1)
        {
            var street = CityArt.Layer("MG_Calles_S2");
            var w = street.bounds.size.x;
            var c = (x0 + x1) * 0.5f;
            var half = (x1 - x0) * 0.5f * (1f - StreetFactor) + 14f;
            var width = Mathf.Ceil(half * 2f / w) * w;
            CityKit.BackdropStrip(root, "Midground_Calles", street, c, street.bounds.size.y * 0.5f - 0.8f, width,
                CityKit.LayerNear, -10, StreetFactor, 0.4f, new Vector2(c, 4f), new Color(0.8f, 0.68f, 0.68f));
        }

        static void Highway(Transform root, float x0, float x1)
        {
            var c = (x0 + x1) * 0.5f;
            var go = new GameObject("Midground_Autopista");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(c, 0f, 0f);
            var tint = new Color(0.55f, 0.4f, 0.42f);
            // Cubre el recorrido de la cámara por estos sectores con el factor de parallax.
            var half = (x1 - x0) * 0.5f * (1f - HighwayFactor) + 16f;
            string[] decks = { "S1_PG_06", "S1_PG_07", "S1_PG_12", "S1_PG_15", "S1_PG_13", "S1_PG_10" };
            var i = 0;
            for (var x = -half; x < half; i++)
            {
                var piece = decks[i % decks.Length];
                var sr = CityKit.Piece(go.transform, piece, 0f, 0f, CityKit.LayerNear, -6, i % 2 == 1, tint);
                var w = sr.sprite.bounds.size.x;
                sr.transform.localPosition = new Vector3(CityKit.Snap(x + w * 0.5f), 8.6f - sr.sprite.bounds.size.y, 0f);
                // Tramo derrumbado cada cierto número de piezas.
                if (i % 7 == 4) sr.transform.localPosition += new Vector3(0f, -1.6f, 0f);
                x += w + (i % 5 == 2 ? 2.5f : -0.1f);
                if (i % 3 == 0)
                {
                    var pillar = CityKit.Piece(go.transform, "S3_PG_21", 0f, 0f, CityKit.LayerNear, -7, false, tint);
                    pillar.transform.localPosition = new Vector3(CityKit.Snap(x - w * 0.5f), 7.7f - pillar.sprite.bounds.size.y, 0f);
                }
            }
            go.AddComponent<ParallaxLayer>().Configure(HighwayFactor, 0.3f, false, new Vector2(c, 4f));
        }

        static void Fog(Transform root, Sprite sprite, string name, string layer, float y, float height, float factor, Color color, float opacity, float speed)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(0f, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            var w = sprite.rect.width / sprite.pixelsPerUnit;
            sr.size = new Vector2(Mathf.Ceil(24f / w + 2f) * w, height);
            sr.sortingLayerName = layer;
            go.AddComponent<ParallaxLayer>().Configure(factor, factor, false, new Vector2(0f, 4f), true);
            go.AddComponent<FogLayer>().Configure(color, opacity, speed, 0.25f);
        }

        const string SmokeMaterialPath = "Assets/Art/Nivel2_Ciudad/FX/Mat_Humo_Ciudad.mat";
        const string SmokeTexturePath = "Assets/Art/Nivel2_Ciudad/FX/FX_Humo_Ciudad.png";

        /// <summary>Emisores anclados al panorama repetido: cada columna nace del mismo techo al mover la cámara.</summary>
        public static int AddAnimatedSmoke(SpriteRenderer farRenderer)
        {
            var source = AssetDatabase.LoadAssetAtPath<Texture2D>(SmokeTexturePath);
            if (farRenderer == null || farRenderer.sprite == null || source == null) return 0;
            var material = AssetDatabase.LoadAssetAtPath<Material>(SmokeMaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default")) { mainTexture = source };
                AssetDatabase.CreateAsset(material, SmokeMaterialPath);
            }
            else if (material.mainTexture != source)
            {
                material.mainTexture = source;
                EditorUtility.SetDirty(material);
            }

            var tileWidth = farRenderer.sprite.bounds.size.x;
            var tileCount = Mathf.CeilToInt(farRenderer.size.x / tileWidth);
            var count = 0;
            for (var tile = 0; tile < tileCount; tile++)
            {
                var left = -farRenderer.size.x * 0.5f + tile * tileWidth;
                var sources = new[] { (0.20f, 1.05f), (0.44f, 1.1f), (0.80f, 0.05f) };
                for (var i = 0; i < sources.Length; i++)
                {
                    var (relativeX, localY) = sources[i];
                    var go = new GameObject($"Humo_{tile + 1}_{i + 1}");
                    go.transform.SetParent(farRenderer.transform, false);
                    go.transform.localPosition = new Vector3(left + relativeX * tileWidth, localY, 0f);
                    var particles = go.AddComponent<ParticleSystem>();
                    var main = particles.main;
                    main.loop = true;
                    main.prewarm = true;
                    main.duration = 10f;
                    main.startLifetime = new ParticleSystem.MinMaxCurve(8f, 11f);
                    main.startSpeed = 0f;
                    main.startSize3D = true;
                    main.startSizeX = new ParticleSystem.MinMaxCurve(2.2f, 2.8f);
                    main.startSizeY = new ParticleSystem.MinMaxCurve(2.5f, 3.2f);
                    main.startSizeZ = 0.1f;
                    main.startColor = new Color(0.7f, 0.62f, 0.68f, 0.65f);
                    main.startRotation = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);
                    main.maxParticles = 8;
                    main.simulationSpace = ParticleSystemSimulationSpace.Local;

                    var emission = particles.emission;
                    emission.rateOverTime = 0.42f;
                    var shape = particles.shape;
                    shape.shapeType = ParticleSystemShapeType.Circle;
                    shape.radius = 0.06f;
                    var velocity = particles.velocityOverLifetime;
                    velocity.enabled = true;
                    velocity.space = ParticleSystemSimulationSpace.Local;
                    velocity.x = new ParticleSystem.MinMaxCurve(0.04f, 0.1f);
                    velocity.y = new ParticleSystem.MinMaxCurve(0.17f, 0.27f);
                    velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

                    var size = particles.sizeOverLifetime;
                    size.enabled = true;
                    size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                        new Keyframe(0f, 0.7f), new Keyframe(0.55f, 0.9f), new Keyframe(1f, 1.15f)));
                    var color = particles.colorOverLifetime;
                    color.enabled = true;
                    var gradient = new Gradient();
                    gradient.SetKeys(
                        new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                        new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.85f, 0.18f),
                            new GradientAlphaKey(0.65f, 0.65f), new GradientAlphaKey(0f, 1f) });
                    color.color = gradient;

                    var renderer = go.GetComponent<ParticleSystemRenderer>();
                    renderer.sharedMaterial = material;
                    renderer.sortingLayerName = CityKit.LayerMid;
                    renderer.sortingOrder = 1;
                    count++;
                }
            }
            return count;
        }
    }
}
