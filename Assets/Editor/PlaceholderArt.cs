using System.IO;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>
    /// Genera marcadores visuales simples con el lienzo correcto (Nivel1Bunker.md §12). No es arte definitivo:
    /// se sustituyen por los sprites reales sin tocar la lógica.
    /// </summary>
    public static class PlaceholderArt
    {
        public const string Folder = "Assets/Art/Placeholders";
        public const string Block = Folder + "/block_white.png";
        public const string Alex = Folder + "/alex_placeholder.png";
        public const string Eva = Folder + "/eva_placeholder.png";
        public const string AlexCrouch = Folder + "/alex_crouch_placeholder.png";
        public const string EvaCrouch = Folder + "/eva_crouch_placeholder.png";
        public const string Rat = Folder + "/rat_placeholder.png";
        public const string Roach = Folder + "/roach_placeholder.png";
        public const string Projectile = Folder + "/projectile_placeholder.png";

        public static readonly Color AlexBlue = new Color32(58, 120, 230, 255);
        public static readonly Color EvaGreen = new Color32(60, 190, 90, 255);

        [MenuItem("Last Dawn/Generar marcadores visuales")]
        public static string Generate()
        {
            ProjectSetup.EnsureFolder(Folder);
            Write(Block, Solid(32, 32, Color.white));
            Write(Alex, Character(AlexBlue, new Color32(30, 60, 120, 255)));
            Write(Eva, Character(EvaGreen, new Color32(25, 95, 45, 255)));
            Write(AlexCrouch, Crouched(AlexBlue, new Color32(30, 60, 120, 255)));
            Write(EvaCrouch, Crouched(EvaGreen, new Color32(25, 95, 45, 255)));
            Write(Rat, Creature(48, 32, 20, new Color32(140, 95, 70, 255)));
            Write(Roach, Creature(64, 40, 26, new Color32(110, 60, 35, 255)));
            Write(Projectile, Solid(8, 4, new Color32(120, 230, 255, 255), centeredPivotName: true));
            AssetDatabase.Refresh();
            return "Marcadores generados";
        }

        public static Sprite Load(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

        static void Write(string path, Texture2D tex)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        static Texture2D New(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var clear = new Color32[w * h];
            t.SetPixels32(clear);
            return t;
        }

        static Texture2D Solid(int w, int h, Color c, bool centeredPivotName = false)
        {
            var t = New(w, h);
            Fill(t, 0, 0, w, h, c);
            t.Apply();
            return t;
        }

        /// <summary>Lienzo 64×64 con figura de 56 px de alto centrada en los pies y un «ojo» que indica hacia dónde mira.</summary>
        static Texture2D Character(Color body, Color dark)
        {
            var t = New(64, 64);
            Fill(t, 24, 0, 7, 22, dark);   // pierna izquierda
            Fill(t, 33, 0, 7, 22, dark);   // pierna derecha
            Fill(t, 22, 22, 20, 22, body); // torso
            Fill(t, 25, 44, 14, 12, body); // cabeza (hasta 56 px)
            Fill(t, 35, 48, 3, 3, Color.white); // ojo (mira a la derecha)
            Outline(t, dark);
            t.Apply();
            return t;
        }

        /// <summary>Misma figura agachada: unos 35 px de alto (≈ 1,1 u), mismo lienzo y pivote.</summary>
        static Texture2D Crouched(Color body, Color dark)
        {
            var t = New(64, 64);
            Fill(t, 21, 0, 10, 10, dark);  // piernas flexionadas
            Fill(t, 33, 0, 10, 10, dark);
            Fill(t, 22, 10, 20, 14, body); // torso
            Fill(t, 25, 24, 14, 11, body); // cabeza (hasta 35 px)
            Fill(t, 35, 28, 3, 3, Color.white);
            Outline(t, dark);
            t.Apply();
            return t;
        }

        static Texture2D Creature(int w, int h, int bodyH, Color c)
        {
            var t = New(w, h);
            Fill(t, 4, 2, w - 8, bodyH, c);
            Fill(t, w - 10, bodyH - 6, 3, 3, new Color32(230, 40, 40, 255)); // ojo
            Outline(t, new Color(c.r * 0.5f, c.g * 0.5f, c.b * 0.5f, 1f));
            t.Apply();
            return t;
        }

        static void Fill(Texture2D t, int x, int y, int w, int h, Color c)
        {
            for (var i = x; i < x + w; i++)
            for (var j = y; j < y + h; j++)
                if (i >= 0 && j >= 0 && i < t.width && j < t.height) t.SetPixel(i, j, c);
        }

        static void Outline(Texture2D t, Color c)
        {
            var src = t.GetPixels32();
            for (var x = 0; x < t.width; x++)
            for (var y = 0; y < t.height; y++)
            {
                if (src[y * t.width + x].a == 0) continue;
                var edge = x == 0 || y == 0 || x == t.width - 1 || y == t.height - 1
                           || src[y * t.width + x - 1].a == 0 || src[y * t.width + x + 1].a == 0
                           || src[(y - 1) * t.width + x].a == 0 || src[(y + 1) * t.width + x].a == 0;
                if (edge) t.SetPixel(x, y, c);
            }
        }
    }
}
