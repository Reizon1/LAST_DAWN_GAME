using LastDawn.Combat;
using LastDawn.Environment;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Level2
{
    /// <summary>
    /// Piezas de construcción del Nivel 2: suelo con su arte, bloques sólidos, plataformas de un solo sentido, decoración
    /// por capas, rellenos de color y zonas letales. Coordenadas en unidades de mundo: (x centro, y base) para las piezas.
    /// </summary>
    public static class CityKit
    {
        // Orden de pintado: fondo lejano < siluetas < calle < suelo/plataformas (Props) < personajes < efectos < primer plano.
        public const string LayerFar = "BackgroundFar";
        public const string LayerMid = "Background_Mid";
        public const string LayerNear = "BackgroundNear";
        public const string LayerGround = "Default";
        public const string LayerProps = "Props";
        public const string LayerFront = "Foreground";

        public static readonly Color EarthFill = new Color32(46, 30, 32, 255);
        public static readonly Color InteriorWall = new Color32(52, 36, 38, 255);
        public static readonly Color DeckUnderside = new Color32(58, 40, 42, 255);

        /// <summary>Bloques de subsuelo bajo la calzada (concreto roto) y vigas bajo el tablero de la autopista.</summary>
        static readonly string[] Subsoil = { "S2_PG_13", "S2_PG_14", "S2_PG_06", "S2_PG_07", "S2_PG_15", "S2_PG_04" };
        static readonly string[] Girders = { "S1_PG_10", "S1_PG_09", "S1_PG_10", "S1_PG_40" };
        static readonly Color SubsoilTint = new Color(0.62f, 0.5f, 0.5f);

        /// <summary>Tiras de calzada (5 u de largo) que se alternan para que el suelo no se repita.</summary>
        static readonly string[] RoadStrips = { "S2_PG_01", "S2_PG_02", "S2_PG_03", "S2_PG_10", "S2_PG_11" };

        public static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        /// <summary>Sprite de una pieza con la base en (x, y). Devuelve el objeto.</summary>
        public static SpriteRenderer Piece(Transform parent, string piece, float x, float y, string layer = LayerProps, int order = 0,
            bool flip = false, Color? tint = null, string name = null)
        {
            var go = new GameObject(name ?? piece);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(Snap(x), Snap(y), 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = CityArt.Piece(piece);
            sr.flipX = flip;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            if (tint.HasValue) sr.color = tint.Value;
            return sr;
        }

        public static Vector2 Size(string piece)
        {
            var s = CityArt.Piece(piece);
            return s != null ? (Vector2)s.bounds.size : Vector2.one;
        }

        /// <summary>Pieza colocada para que su borde superior quede en <paramref name="top"/> (menos un margen del dibujo).</summary>
        public static SpriteRenderer PieceTop(Transform parent, string piece, float x, float top, string layer = LayerProps, int order = 0,
            bool flip = false, float inset = 0.08f)
        {
            var h = Size(piece).y;
            return Piece(parent, piece, x, top - h + inset, layer, order, flip);
        }

        /// <summary>Caja sólida invisible (capa Ground) de (x0, y0) a (x1, y1).</summary>
        public static BoxCollider2D Solid(Transform parent, string name, float x0, float y0, float x1, float y1)
        {
            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            return box;
        }

        /// <summary>
        /// Rampa sólida (capa Ground) que sigue el borde superior de una pieza de escalera: tramo plano en el extremo
        /// alto y pendiente recta por las puntas de los peldaños hasta el extremo bajo. El perfil se lee del PNG, así
        /// que la colisión coincide con el arte (y con su volteo) sin los dientes del contorno automático.
        /// </summary>
        public static PolygonCollider2D StairRamp(Transform parent, string name, SpriteRenderer piece)
        {
            var sprite = piece.sprite;
            var tex = new Texture2D(2, 2);
            tex.LoadImage(System.IO.File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite)));
            var r = sprite.rect;
            int w = (int)r.width, h = (int)r.height;
            // Altura (en píxeles desde abajo) del primer píxel opaco de cada columna.
            var top = new int[w];
            for (var x = 0; x < w; x++)
            {
                top[x] = 0;
                for (var y = h - 1; y >= 0; y--)
                    if (tex.GetPixel((int)r.x + x, (int)r.y + y).a > 0.15f) { top[x] = y + 1; break; }
            }
            Object.DestroyImmediate(tex);

            var highRight = top[w - 1] + top[w - 2] > top[0] + top[1];
            int High(int i) => highRight ? w - 1 - i : i;
            var flat = 0;
            while (flat < w / 3 && top[High(flat)] >= h - 3) flat++;
            var lip = Mathf.Min(top[High(w - 1)], top[High(w - 2)]);

            // Puntos en píxeles (x desde el extremo alto hacia el bajo) → unidades locales de la pieza.
            var ppu = sprite.pixelsPerUnit;
            var pivot = sprite.pivot;
            Vector2 Local(float fromHigh, float py)
            {
                var px = highRight ? w - fromHigh : fromHigh;
                var lx = (px - pivot.x) / ppu;
                return new Vector2(piece.flipX ? -lx : lx, (py - pivot.y) / ppu);
            }

            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = piece.transform.position;
            var poly = go.AddComponent<PolygonCollider2D>();
            poly.SetPath(0, new[]
            {
                Local(0f, h), Local(flat, h), Local(w, lip), Local(w, 0f), Local(0f, 0f)
            });
            return poly;
        }

        /// <summary>Altura (u) del extremo bajo de la rampa respecto al borde superior de la pieza.</summary>
        public static float RampDrop(PolygonCollider2D ramp) => ramp.points[1].y - ramp.points[2].y;

        /// <summary>Plataforma de un solo sentido (se atraviesa desde abajo) con su borde superior en yTop.</summary>
        public static BoxCollider2D OneWay(Transform parent, string name, float x0, float x1, float yTop, float thickness = 0.3f)
        {
            var box = Solid(parent, name, x0, yTop - thickness, x1, yTop);
            box.usedByEffector = true;
            var eff = box.gameObject.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 160f;
            eff.useSideFriction = false;
            return box;
        }

        /// <summary>Rectángulo de color (relleno bajo el suelo, interiores).</summary>
        public static SpriteRenderer Fill(Transform parent, string name, float x0, float y0, float x1, float y1, Color color,
            string layer = LayerGround, int order = -5)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderArt.Load(PlaceholderArt.Block);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            sr.color = color;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            return sr;
        }

        /// <summary>
        /// Tramo de suelo: colisión de x0 a x1 con la superficie en yTop, tiras de calzada encima y relleno de tierra
        /// hasta yTop - depth. <paramref name="seed"/> varía el orden de las tiras.
        /// </summary>
        public static void Ground(Transform parent, string name, float x0, float x1, float yTop, float depth = 8f, int seed = 0,
            string[] strips = null)
        {
            var g = Group(parent, name);
            Solid(g, "Colision", x0, yTop - depth, x1, yTop);
            Fill(g, "Relleno", x0, yTop - depth, x1, yTop - 0.5f, EarthFill);
            strips ??= RoadStrips;
            var i = seed;
            for (var x = x0; x < x1 - 0.05f; i++)
            {
                var piece = strips[i % strips.Length];
                var w = Size(piece).x;
                var h = Size(piece).y;
                var sr = Piece(g, piece, x + w * 0.5f, yTop - h + 0.12f, LayerGround, 0, i % 3 == 1);
                // La última tira se recorta con una máscara de tamaño: en modo Tiled se ajusta al ancho restante.
                if (x + w > x1)
                {
                    sr.drawMode = SpriteDrawMode.Tiled;
                    sr.size = new Vector2(x1 - x, h);
                    sr.transform.position = new Vector3(Snap(x + (x1 - x) * 0.5f), sr.transform.position.y, 0f);
                }
                x += w - 0.02f;
            }
            // Debajo: subsuelo de concreto roto (calle) o vigas del tablero (autopista, poco profunda).
            var deck = depth < 3f;
            var row = deck ? Girders : Subsoil;
            i = seed;
            for (var x = x0; x < x1 - 0.4f; i++)
            {
                var piece = row[i % row.Length];
                var size = Size(piece);
                if (x + size.x > x1 + 0.2f) break;
                Piece(g, piece, x + size.x * 0.5f, yTop - 0.85f - size.y, LayerGround, -1, i % 2 == 1, deck ? new Color(0.5f, 0.4f, 0.42f) : SubsoilTint);
                x += size.x - 0.05f;
            }
        }

        /// <summary>Fila de piezas de pared (fondo de interiores): se repiten de x0 a x1 con la base en y.</summary>
        public static void WallRow(Transform parent, string name, float x0, float x1, float y, string[] pieces, Color tint,
            string layer = LayerNear, int order = 7, float gap = 0.3f)
        {
            var g = Group(parent, name);
            var i = 0;
            for (var x = x0; x < x1 - 0.5f; i++)
            {
                var piece = pieces[i % pieces.Length];
                var w = Size(piece).x;
                if (x + w > x1 + 0.3f) break;
                Piece(g, piece, x + w * 0.5f, y, layer, order, i % 3 == 2, tint);
                x += w + gap;
            }
        }

        /// <summary>Losas que dan aspecto a un bloque sólido (techos bajos, restos derrumbados) de x0 a x1 con el borde superior en top.</summary>
        public static void SlabRow(Transform parent, string name, float x0, float x1, float top, string[] pieces, int order = 1, Color? tint = null)
        {
            var g = Group(parent, name);
            var i = 0;
            for (var x = x0; x < x1 - 0.3f; i++)
            {
                var piece = pieces[i % pieces.Length];
                var size = Size(piece);
                Piece(g, piece, Mathf.Min(x + size.x * 0.5f, x1 - size.x * 0.5f), top - size.y + 0.05f, LayerProps, order, i % 2 == 1, tint);
                x += size.x - 0.1f;
            }
        }

        /// <summary>Obstáculo sólido con arte: la colisión es una caja centrada en x con su base en y.</summary>
        public static SpriteRenderer Obstacle(Transform parent, string piece, float x, float y, Vector2 collider, string layer = LayerProps,
            int order = 2, bool flip = false, string name = null)
        {
            var sr = Piece(parent, piece, x, y, layer, order, flip, null, name);
            sr.gameObject.layer = Layer.Ground;
            var box = sr.gameObject.AddComponent<BoxCollider2D>();
            box.size = collider;
            box.offset = new Vector2(0f, collider.y * 0.5f);
            return sr;
        }

        /// <summary>Plataforma con arte: pieza con su borde superior en yTop y colisión de un solo sentido de ese ancho.</summary>
        public static SpriteRenderer Platform(Transform parent, string piece, float x, float yTop, float width = -1f, bool oneWay = true,
            int order = 1, float inset = 0.1f)
        {
            var sr = PieceTop(parent, piece, x, yTop, LayerProps, order, false, inset);
            var w = width > 0f ? width : Size(piece).x * 0.92f;
            var col = oneWay ? OneWay(sr.transform, "Superficie", x - w * 0.5f, x + w * 0.5f, yTop)
                             : Solid(sr.transform, "Superficie", x - w * 0.5f, yTop - 0.5f, x + w * 0.5f, yTop);
            col.transform.position = new Vector3(x, yTop - (oneWay ? 0.15f : 0.25f), 0f);
            return sr;
        }

        /// <summary>Zona letal (abismo): quien entra muere y el nivel se reinicia.</summary>
        public static void KillZone(Transform parent, string name, float x0, float x1, float y)
        {
            var go = new GameObject(name) { layer = Layer.Trigger };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((x0 + x1) * 0.5f, y, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(x1 - x0, 1.5f);
            go.AddComponent<KillZone>();
        }

        /// <summary>Capa de fondo repetida en horizontal con parallax (factor en x e y).</summary>
        public static SpriteRenderer BackdropStrip(Transform parent, string name, Sprite sprite, float x, float y, float width, string layer,
            int order, float factorX, float factorY, Vector2 anchor, Color? tint = null, bool repeat = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(width, sprite.bounds.size.y);
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            if (tint.HasValue) sr.color = tint.Value;
            go.AddComponent<ParallaxLayer>().Configure(factorX, factorY, false, anchor, repeat);
            return sr;
        }

        public static float Snap(float v) => Mathf.Round(v * 32f) / 32f;

        public static T Ensure<T>(string name, System.Action<T> init) where T : ScriptableObject =>
            ProjectSetup.EnsureAsset(name, init);

        public static GameObject LoadPrefab(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }
}
