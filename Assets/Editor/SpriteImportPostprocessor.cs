using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>
    /// Ajustes de importación de pixel art para todo lo que entra en Assets/Art (Nivel1Bunker.md §12):
    /// Sprite, 32 PPU, filtro Point, sin compresión, sin mipmaps y pivote en los pies.
    /// Solo se aplica la primera vez, para que luego se puedan ajustar a mano (p. ej. spritesheets múltiples).
    /// </summary>
    public class SpriteImportPostprocessor : AssetPostprocessor
    {
        public const float PixelsPerUnit = 32f;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var importer = (TextureImporter)assetImporter;
            if (!importer.importSettingsMissing) return;
            if (assetPath.StartsWith(BunkerLayers.Root))
            {
                BunkerLayers.ApplyImportSettings(importer, assetPath);
                return;
            }
            // Nivel 2: alta resolución con PPU por hoja y enemigos con su propio corte.
            if (assetPath.StartsWith(Level2.CityArt.Root))
            {
                Level2.CityArt.ApplyImportSettings(importer, assetPath);
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = assetPath.Contains("/Sheets/") ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            importer.spritePixelsPerUnit = Art.SpriteSheetTools.PixelsPerUnitFor(assetPath);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            var centered = assetPath.ToLowerInvariant().Contains("block") || assetPath.Contains("/UI/") || assetPath.Contains("/Props/")
                           || assetPath.Contains("/Tiles/") || assetPath.Contains("/VFX/") || assetPath.Contains("/Backgrounds/");
            settings.spriteAlignment = (int)(centered ? SpriteAlignment.Center : SpriteAlignment.BottomCenter);
            importer.SetTextureSettings(settings);
        }
    }
}
