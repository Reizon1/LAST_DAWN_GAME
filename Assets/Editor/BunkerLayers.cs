using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>
    /// Importación de las 4 capas de arte del búnker (Assets/Art/Nivel1_Bunker/Capas). Arte en alta resolución:
    /// cada familia tiene su propio PPU para encajar con la cuadrícula del nivel (1 u) y con Alex y Eva (32 PPU, ~1,75 u).
    /// </summary>
    public static class BunkerLayers
    {
        public const string Root = "Assets/Art/Nivel1_Bunker/Capas/";

        /// <summary>Far Background: 768 px de alto = 8 u (la altura interior de las salas).</summary>
        public const float FarPPU = 96f;
        /// <summary>Midground: la cápsula de 328 px mide 3 u, como en el diseño de la sala de criostasis.</summary>
        public const float MidPPU = 110f;
        /// <summary>Playground: un tile de 170 px = 1 u (una celda del Tilemap).</summary>
        public const float PlaygroundPPU = 170f;
        /// <summary>Foreground: un poco más grande que el midground porque está más cerca de la cámara.</summary>
        public const float ForegroundPPU = 100f;
        /// <summary>Niebla: banda de 128 px = 4 u de alto.</summary>
        public const float FogPPU = 32f;

        public static float PpuFor(string path)
        {
            if (path.Contains("/FarBackground/")) return FarPPU;
            if (path.Contains("/Midground/")) return MidPPU;
            if (path.Contains("/Playground/")) return PlaygroundPPU;
            if (path.Contains("/Foreground/")) return ForegroundPPU;
            return FogPPU;
        }

        /// <summary>Pivote según lo que representa la pieza: apoyada en el suelo, colgada del techo o centrada.</summary>
        public static SpriteAlignment PivotFor(string path)
        {
            var name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (path.Contains("/Playground/") || path.Contains("/FarBackground/") || path.Contains("/FX/")) return SpriteAlignment.Center;
            string[] standing = { "Capsula", "Maquina", "Consola", "Escritorio", "Casillero", "Columna", "Tuberias_Valvulas", "TuberiaRota" };
            foreach (var s in standing)
                if (name.Contains(s)) return SpriteAlignment.BottomCenter;
            string[] hanging = { "Colgante", "Cadena", "Cable", "Viga", "Soporte", "TuberiaLarga" };
            foreach (var h in hanging)
                if (name.Contains(h)) return SpriteAlignment.TopCenter;
            return SpriteAlignment.Center;
        }

        public static void ApplyImportSettings(TextureImporter importer, string path)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PpuFor(path);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 2048;
            // La tira lejana y la niebla se repiten en horizontal (SpriteRenderer en modo Tiled).
            importer.wrapMode = path.Contains("/FarBackground/") || path.Contains("/FX/") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)PivotFor(path);
            settings.spriteExtrude = 0;
            importer.SetTextureSettings(settings);
        }

        /// <summary>Reaplica los ajustes a todas las piezas (si se cambia un PPU o un pivote).</summary>
        [MenuItem("Last Dawn/Arte/Reimportar capas del búnker")]
        public static string Reimport()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Root.TrimEnd('/') });
            foreach (var g in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(g);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                ApplyImportSettings(importer, path);
                importer.SaveAndReimport();
            }
            return $"Capas del búnker reimportadas: {guids.Length}";
        }

        public static Sprite Load(string layer, string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}{layer}/{name}.png");
    }
}
