using System.IO;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>
    /// Importa las piezas recortadas del Nivel 3 (Tools/art/prepare_forest_art.py → Assets/Art/Nivel3_DeadForest/Piezas):
    /// sprite único, filtro Point, sin compresión ni mipmaps, malla rectangular (para dibujarlas en modo Tiled),
    /// PPU por grupo y pivote según cómo se colocan.
    /// </summary>
    public static class ForestArt
    {
        public const string Root = "Assets/Art/Nivel3_DeadForest/Piezas/";

        /// <summary>PPU por grupo: el terreno mide 4 u por baldosa; puente, props y foreground a escala de Alex y Eva.</summary>
        public const float TerrainPPU = 115f, BridgePPU = 144f, PropsPPU = 200f, BranchPPU = 160f, MoundPPU = 200f, AcidPPU = 32f;

        public static Sprite Piece(string group, string name)
        {
            var path = $"{Root}{group}/{name}.png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new System.InvalidOperationException($"Falta la pieza del Nivel 3: {path}");
            return sprite;
        }

        [MenuItem("Last Dawn/Nivel 3/Importar piezas de arte")]
        public static string ImportAll()
        {
            var count = 0;
            foreach (var dir in Directory.GetDirectories(Root))
            foreach (var file in Directory.GetFiles(dir, "*.png"))
            {
                var path = file.Replace('\\', '/');
                AssetDatabase.ImportAsset(path);
                if (Configure(path)) count++;
            }
            return $"Piezas del Nivel 3 importadas: {count}";
        }

        static bool Configure(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return false;
            var group = Path.GetFileName(Path.GetDirectoryName(path));
            var name = Path.GetFileNameWithoutExtension(path);
            var (ppu, pivot) = Settings(group, name);

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.spritePixelsPerUnit = ppu;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return true;
        }

        static (float ppu, Vector2 pivot) Settings(string group, string name)
        {
            var bottom = new Vector2(0.5f, 0f);
            var top = new Vector2(0.5f, 1f);
            var topLeft = new Vector2(0f, 1f);
            var topRight = new Vector2(1f, 1f);
            switch (group)
            {
                case "Terreno":
                    if (name.EndsWith("_Izq")) return (TerrainPPU, topLeft);
                    if (name.EndsWith("_Der")) return (TerrainPPU, topRight);
                    if (name.StartsWith("Saliente")) return (TerrainPPU, top);
                    return (TerrainPPU, new Vector2(0.5f, 0.5f));
                case "Puente":
                    if (name.StartsWith("Placa") || name.StartsWith("Cabrestante")) return (BridgePPU, bottom);
                    return (BridgePPU, topLeft);
                case "Props":
                    return (PropsPPU, bottom);
                case "Foreground":
                    return name.Contains("Rama") ? (BranchPPU, top) : (MoundPPU, bottom);
                case "Acido":
                    return (AcidPPU, new Vector2(0.5f, 1f));
            }
            return (100f, bottom);
        }
    }
}
