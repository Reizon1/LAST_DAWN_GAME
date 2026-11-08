using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace LastDawn.EditorTools.Art
{
    /// <summary>
    /// Integración del arte definitivo (cuando exista):
    /// 1) Copiar el PNG en Assets/Art/Characters/&lt;Nombre&gt;/Sheets/ (o Enemies/...). El importador aplica 32 PPU,
    ///    Point, sin compresión y modo Multiple.
    /// 2) «Last Dawn/Arte/Cortar spritesheet seleccionado»: corta en fotogramas del lienzo correcto (64×64, 48×32 o 64×40)
    ///    con pivote en los pies.
    /// 3) «Last Dawn/Arte/Rellenar clip con spritesheet»: selecciona el .anim y el spritesheet; crea los fotogramas.
    /// </summary>
    public static class SpriteSheetTools
    {
        /// <summary>
        /// Escala de Alex y Eva: su arte definitivo mide 40 px de alto y se muestra a 56 px (1,75 u, §8.5) para no
        /// cambiar el colisionador ni la jugabilidad (decisión del usuario, nov. 2026). 32 / 1,4 ≈ 22,86 PPU.
        /// </summary>
        public const float CharacterPixelsPerUnit = 32f / 1.4f;

        /// <summary>Tamaño de lienzo por fotograma según la carpeta (Personajes_Animaciones.md §8.4).
        /// Alex y Eva: 96×64, ancho de sobra para la katana extendida (Tools/art/import_characters.py).</summary>
        public static Vector2Int CanvasFor(string assetPath)
        {
            if (assetPath.Contains("/MutatedRat/")) return new Vector2Int(48, 32);
            if (assetPath.Contains("/GiantCockroach/")) return new Vector2Int(64, 40);
            if (IsCharacter(assetPath)) return new Vector2Int(96, 64);
            return new Vector2Int(64, 64);
        }

        /// <summary>Pixels Per Unit de una hoja: 32 en general y <see cref="CharacterPixelsPerUnit"/> para Alex y Eva.</summary>
        public static float PixelsPerUnitFor(string assetPath) =>
            IsCharacter(assetPath) ? CharacterPixelsPerUnit : SpriteImportPostprocessor.PixelsPerUnit;

        static bool IsCharacter(string assetPath) => assetPath.Contains("/Characters/") && assetPath.Contains("/Sheets/");

        /// <summary>Corta un spritesheet horizontal/en rejilla en fotogramas del lienzo de su personaje. Devuelve el número de fotogramas.</summary>
        public static int Slice(string assetPath)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = PixelsPerUnitFor(assetPath);
            // Las hojas largas (p. ej. 35 fotogramas de 96 px) superan los 2048 px por defecto: sin esto Unity las
            // reduciría y los fotogramas dejarían de coincidir con el lienzo.
            importer.maxTextureSize = 8192;
            importer.SaveAndReimport();
            importer.GetSourceTextureWidthAndHeight(out var width, out var height);
            var cell = CanvasFor(assetPath);
            var cols = width / cell.x;
            var rows = height / cell.y;
            var baseName = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            var rects = new List<SpriteRect>();
            var i = 0;
            for (var r = rows - 1; r >= 0; r--)
            for (var c = 0; c < cols; c++)
                rects.Add(new SpriteRect
                {
                    name = $"{baseName}_{i++}",
                    rect = new Rect(c * cell.x, r * cell.y, cell.x, cell.y),
                    alignment = SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, 0f),
                    spriteID = GUID.Generate()
                });

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            provider.SetSpriteRects(rects.ToArray());
            var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            names?.SetNameFileIdPairs(rects.Select(x => new SpriteNameFileIdPair(x.name, x.spriteID)));
            provider.Apply();
            importer.SaveAndReimport();
            return rects.Count;
        }

        /// <summary>Rellena un clip con los sprites del spritesheet en orden (fps por defecto 12).</summary>
        public static int FillClip(AnimationClip clip, string sheetPath, float fps = 12f)
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(sheetPath).OfType<Sprite>()
                .OrderBy(s => int.TryParse(s.name.Substring(s.name.LastIndexOf('_') + 1), out var n) ? n : 0).ToArray();
            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            // Un fotograma extra al final para que el último dure lo mismo que los demás.
            var keys = new ObjectReferenceKeyframe[sprites.Length + 1];
            for (var i = 0; i < sprites.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[i] };
            if (sprites.Length > 0) keys[sprites.Length] = new ObjectReferenceKeyframe { time = sprites.Length / fps, value = sprites[sprites.Length - 1] };
            clip.frameRate = fps;
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            EditorUtility.SetDirty(clip);
            AssetDatabase.SaveAssets();
            return sprites.Length;
        }

        [MenuItem("Last Dawn/Arte/Cortar spritesheet seleccionado")]
        static void SliceSelected()
        {
            foreach (var o in Selection.objects)
            {
                var path = AssetDatabase.GetAssetPath(o);
                if (path.EndsWith(".png")) Debug.Log($"[Arte] {path}: {Slice(path)} fotogramas");
            }
        }

        [MenuItem("Last Dawn/Arte/Rellenar clip con spritesheet")]
        static void FillSelected()
        {
            var clip = Selection.objects.OfType<AnimationClip>().FirstOrDefault();
            var sheet = Selection.objects.Select(AssetDatabase.GetAssetPath).FirstOrDefault(p => p.EndsWith(".png"));
            if (clip == null || sheet == null)
            {
                Debug.LogWarning("[Arte] Selecciona un clip .anim y un spritesheet .png");
                return;
            }
            Debug.Log($"[Arte] {clip.name}: {FillClip(clip, sheet)} fotogramas");
        }
    }
}
