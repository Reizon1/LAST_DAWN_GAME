using System.Globalization;
using System.IO;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>Renderiza la cámara principal a un PNG de 640×360 (revisión visual desde el puente).</summary>
    public static class Snapshot
    {
        /// <summary>Arg: "x,y[,nombre[,escala]]". Sin x/y (arg "here,0") usa la posición actual de la cámara; escala 2 = 1280×720.</summary>
        public static string Render(string arg)
        {
            var cam = Camera.main;
            if (cam == null) return "sin Main Camera";
            var parts = arg.Split(',');
            var original = cam.transform.position;
            var name = parts.Length > 2 ? parts[2] : "snap";
            var scale = parts.Length > 3 ? int.Parse(parts[3], CultureInfo.InvariantCulture) : 1;
            int w = 640 * scale, h = 360 * scale;
            if (parts[0] != "here")
            {
                var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
                var y = float.Parse(parts[1], CultureInfo.InvariantCulture);
                cam.transform.position = new Vector3(x, y, -10f);
            }

            var rt = new RenderTexture(w, h, 24) { filterMode = FilterMode.Point };
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prevTarget;
            if (!Application.isPlaying) cam.transform.position = original;

            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prevActive == rt ? null : prevActive;

            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeBridge"));
            var path = Path.Combine(dir, name + ".png");
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            return path;
        }
    }
}
