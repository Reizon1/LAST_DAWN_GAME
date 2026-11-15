using LastDawn.Environment;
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
            var far = CityArt.Layer("BG_Ciudad_Atardecer");
            var farW = far.bounds.size.x;
            CityKit.BackdropStrip(root, "FarBackground_Atardecer", far, 10f, 5.6f, Mathf.Ceil(24f / farW + 2f) * farW,
                CityKit.LayerFar, 0, FarFactor, 0.85f, new Vector2(10f, anchorY), null, true);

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
    }
}
