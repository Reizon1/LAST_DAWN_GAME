using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Art
{
    /// <summary>
    /// Integra las hojas de Assets/Art (generadas por Tools/art/generate_art.py o dibujadas a mano con el mismo nombre):
    /// corta cada hoja, rellena el clip con el mismo nombre y añade los eventos de animación del manifiesto.
    /// </summary>
    public static class ArtImporter
    {
        const string ManifestPath = "Assets/Art/art_manifest.json";

        [System.Serializable] class EventSpec { public int frame; public string function; }

        /// <summary>Fotogramas por segundo según la animación (los de ataque están sincronizados con la lógica).</summary>
        public static float FpsFor(string clip)
        {
            if (clip == "rat_attack") return 10f;      // golpe en el fotograma 2 = 0,2 s (anticipación de la rata)
            if (clip == "roach_attack") return 6f;     // golpe en el fotograma 2 ≈ 0,35 s (anticipación de la cucaracha)
            if (clip.EndsWith("_idle") || clip.EndsWith("_interact_loop")) return 6f;
            if (clip.EndsWith("_walk") || clip.EndsWith("_crouch")) return 10f;
            if (clip.EndsWith("_death")) return 8f;
            return 12f;
        }

        static string SheetPath(string clip)
        {
            var prefix = clip.Substring(0, clip.IndexOf('_'));
            var folder = prefix switch
            {
                "alex" => "Characters/Alex",
                "eva" => "Characters/Eva",
                "rat" => "Enemies/MutatedRat",
                _ => "Enemies/GiantCockroach"
            };
            return $"Assets/Art/{folder}/Sheets/{clip}.png";
        }

        static string ClipPath(string clip) => SheetPath(clip).Replace("/Sheets/", "/Animations/").Replace(".png", ".anim");

        [MenuItem("Last Dawn/Arte/Importar todas las hojas")]
        public static string ImportAll()
        {
            if (!File.Exists(ManifestPath)) return "Sin manifiesto de arte";
            var json = File.ReadAllText(ManifestPath);
            var frames = ParseFrames(json).Select(x => (x.Item1, Mathf.RoundToInt(x.Item2))).ToList();
            var fpsTable = ParseFrames(json, "\"fps\"").ToDictionary(x => x.Item1, x => x.Item2);
            var events = ParseEvents(json);
            var done = 0;
            AssetDatabase.Refresh();
            foreach (var (clipName, count) in frames)
            {
                var sheet = SheetPath(clipName);
                if (!File.Exists(sheet)) continue;
                var sprites = AssetDatabase.LoadAllAssetsAtPath(sheet).OfType<Sprite>().ToList();
                // Se vuelve a cortar si cambia el número de fotogramas, el lienzo o los PPU, o si el pivote no está en los pies.
                var cell = SpriteSheetTools.CanvasFor(sheet);
                if (sprites.Count != count || sprites.Any(s => s.pivot.y > 0.5f || (int)s.rect.width != cell.x || (int)s.rect.height != cell.y
                                                               || !Mathf.Approximately(s.pixelsPerUnit, SpriteSheetTools.PixelsPerUnitFor(sheet))))
                    SpriteSheetTools.Slice(sheet);
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath(clipName));
                if (clip == null) continue;
                var fps = fpsTable.TryGetValue(clipName, out var f) ? f : FpsFor(clipName);
                SpriteSheetTools.FillClip(clip, sheet, fps);
                var list = events.TryGetValue(clipName, out var e) ? e : new List<EventSpec>();
                AnimationUtility.SetAnimationEvents(clip, list.Select(x => new AnimationEvent
                {
                    time = x.frame / fps + 0.0001f,
                    functionName = x.function
                }).ToArray());
                done++;
            }
            AssetDatabase.SaveAssets();
            return $"Arte importado: {done} clips";
        }

        /// <summary>Primer sprite de una hoja (para el sprite por defecto de los prefabs).</summary>
        public static Sprite FirstSprite(string clipName) =>
            AssetDatabase.LoadAllAssetsAtPath(SheetPath(clipName)).OfType<Sprite>().FirstOrDefault(s => s.name.EndsWith("_0"));

        // JsonUtility no lee diccionarios: análisis mínimo del manifiesto (valores con decimales, p. ej. 37,5 fps).
        static List<(string, float)> ParseFrames(string json, string key = "\"frames\"")
        {
            var list = new List<(string, float)>();
            if (!json.Contains(key)) return list;
            var block = Section(json, key);
            foreach (var line in block.Split('\n'))
            {
                var t = line.Trim().TrimEnd(',');
                if (!t.StartsWith("\"")) continue;
                var parts = t.Split(':');
                list.Add((parts[0].Trim().Trim('"'), float.Parse(parts[1].Trim(), System.Globalization.CultureInfo.InvariantCulture)));
            }
            return list;
        }

        static Dictionary<string, List<EventSpec>> ParseEvents(string json)
        {
            var dict = new Dictionary<string, List<EventSpec>>();
            var block = Section(json, "\"events\"");
            string current = null;
            foreach (var raw in block.Split('\n'))
            {
                var t = raw.Trim();
                if (t.StartsWith("\"") && t.EndsWith("["))
                {
                    current = t.Substring(1, t.IndexOf('"', 1) - 1);
                    dict[current] = new List<EventSpec>();
                }
                else if (t.StartsWith("\"frame\"") && current != null)
                {
                    dict[current].Add(new EventSpec { frame = int.Parse(t.Split(':')[1].Trim().TrimEnd(',')) });
                }
                else if (t.StartsWith("\"function\"") && current != null)
                {
                    dict[current][dict[current].Count - 1].function = t.Split(':')[1].Trim().Trim('"', ',');
                }
            }
            return dict;
        }

        static string Section(string json, string key)
        {
            var start = json.IndexOf(key);
            var open = json.IndexOf('{', start);
            var depth = 0;
            for (var i = open; i < json.Length; i++)
            {
                if (json[i] == '{') depth++;
                else if (json[i] == '}' && --depth == 0) return json.Substring(open + 1, i - open - 1);
            }
            return "";
        }
    }
}
