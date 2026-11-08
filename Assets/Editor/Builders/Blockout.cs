using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>Ayudas para crear bloques de blockout con marcadores de color y colisión.</summary>
    public static class Blockout
    {
        public static readonly Color Concrete = new Color32(70, 72, 78, 255);
        public static readonly Color Metal = new Color32(95, 100, 110, 255);
        public static readonly Color WallBack = new Color32(38, 40, 46, 255);
        public static readonly Color Debris = new Color32(110, 95, 80, 255);

        const string Tiles = "Assets/Art/Environment/Tiles/";
        const string Props = "Assets/Art/Environment/Props/";

        /// <summary>Material (color del blockout) → tile de 16×16 px del tileset del búnker.</summary>
        static readonly Dictionary<Color32, string> TileByColor = new Dictionary<Color32, string>
        {
            { new Color32(38, 40, 46, 255), "tile_wall_concrete" },
            { new Color32(70, 72, 78, 255), "tile_floor" },
            { new Color32(95, 100, 110, 255), "tile_metal" },
            { new Color32(110, 95, 80, 255), "tile_rubble" },
            { new Color32(105, 95, 85, 255), "tile_rubble" },
            { new Color32(120, 80, 55, 255), "tile_rust_pipe" },
            { new Color32(60, 65, 75, 255), "tile_door" },
            { new Color32(42, 40, 36, 255), "tile_wall_industrial" },
            { new Color32(40, 38, 34, 255), "tile_wall_industrial" },
            { new Color32(48, 40, 38, 255), "tile_collapse_wall" },
            { new Color32(45, 47, 52, 255), "tile_wall_panel" },
            { new Color32(40, 42, 46, 255), "tile_wall_panel" },
            { new Color32(42, 44, 48, 255), "tile_wall_panel" },
            { new Color32(30, 31, 35, 255), "tile_wall_panel" },
            { new Color32(85, 80, 70, 255), "tile_wall_industrial" },
            { new Color32(130, 110, 90, 255), "tile_metal" },
            { new Color32(70, 66, 60, 255), "tile_rubble" },
        };

        /// <summary>Nombre del objeto → sprite de decoración.</summary>
        static readonly (string prefix, string sprite)[] PropByName =
        {
            ("Capsula_Alex", "prop_capsule_alex"), ("Capsula_Eva", "prop_capsule_eva"),
            ("TerminalPrincipal", "prop_terminal"), ("TerminalAviso", "prop_terminal"),
            ("PanelElectrico", "prop_panel"), ("PalancaMecanica", "prop_lever"), ("PalancaApertura", "prop_lever"),
            ("Generador", "prop_generator"), ("Camilla", "prop_stretcher"), ("ArmarioMedico", "prop_cabinet"),
            ("CajasSuministros", "prop_crate"), ("CajasMetalicas", "prop_crate"), ("VehiculoAbandonado", "prop_car_wreck"),
        };

        static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

        /// <summary>Aplica el arte del tileset o de la decoración si existe; si no, deja el bloque de color.</summary>
        static void ApplyArt(SpriteRenderer sr, string name, Color color, float w, float h)
        {
            foreach (var (prefix, sprite) in PropByName)
            {
                if (!name.StartsWith(prefix)) continue;
                var s = LoadSprite(Props + sprite + ".png");
                if (s == null) break;
                sr.sprite = s;
                sr.drawMode = SpriteDrawMode.Simple;
                sr.color = Color.white;
                return;
            }
            var c32 = (Color32)color;
            var key = TileByColor.Keys.FirstOrDefault(k => k.r == c32.r && k.g == c32.g && k.b == c32.b);
            if (key.a == 0) return;
            var tileName = TileByColor[key];
            if (name.StartsWith("Ceiling") || name.StartsWith("Techo")) tileName = "tile_ceiling";
            var tile = LoadSprite(Tiles + tileName + ".png");
            if (tile == null) return;
            sr.sprite = tile;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(w, h);
            sr.color = Color.white;
        }

        /// <summary>Bloque sólido con la esquina inferior izquierda en (x, y).</summary>
        public static GameObject Solid(Transform parent, string name, float x, float y, float w, float h, Color color,
            int layer = -1, string sortingLayer = "Default", int order = 0)
        {
            var go = Visual(parent, name, x, y, w, h, color, sortingLayer, order);
            go.layer = layer < 0 ? Layer.Ground : layer;
            var box = go.AddComponent<BoxCollider2D>();
            // Unity ajusta el colisionador al sprite al añadirlo; se fija al bloque exacto.
            box.autoTiling = false;
            box.size = new Vector2(w, h);
            box.offset = Vector2.zero;
            return go;
        }

        /// <summary>Rectángulo solo visual (fondos, decoración marcador).</summary>
        public static GameObject Visual(Transform parent, string name, float x, float y, float w, float h, Color color,
            string sortingLayer = "BackgroundNear", int order = 0)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x + w * 0.5f, y + h * 0.5f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderArt.Load(PlaceholderArt.Block);
            // Modo Tiled: el tamaño se da con sr.size, sin escalar el sprite.
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(w, h);
            sr.color = color;
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = order;
            ApplyArt(sr, name, color, w, h);
            return go;
        }

        public static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }
    }
}
