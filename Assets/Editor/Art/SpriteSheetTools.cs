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
        /// <summary>Tamaño de lienzo por fotograma según la carpeta (Personajes_Animaciones.md §8.4).</summary>
        public static Vector2Int CanvasFor(string assetPath)
        {
            if (assetPath.Contains("/MutatedRat/")) return new Vector2Int(48, 32);
            if (assetPath.Contains("/GiantCockroach/")) return new Vector2Int(64, 40);
            return new Vector2Int(64, 64);
        }

        /// <summary>Corta un spritesheet horizontal/en rejilla en fotogramas del lienzo de su personaje. Devuelve el número de fotogramas.</summary>
        public static int Slice(string assetPath)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.SaveAndReimport();
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            var cell = CanvasFor(assetPath);
            var cols = tex.width / cell.x;
            var rows = tex.height / cell.y;
            var baseName = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            var rects = new List<SpriteRect>();
            var i = 0;
            for (var r = rows - 1; r >= 0; r--)
            for (var c = 0; c < cols; c++)
                rects.Add(new SpriteRect
                {
                    name = $"{baseName}_{i++}",
                    rect = new Rect(c * cell.x, r * cell.y, cell.x, cell.y),
                    alignment = SpriteAlignment.BottomCenter,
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
