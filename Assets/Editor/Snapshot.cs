using System.Globalization;
using System.IO;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>Renderiza la cámara principal a un PNG de 640×360 (revisión visual desde el puente).</summary>
    public static class Snapshot
    {
        /// <summary>Arg: "x,y[,nombre]". Sin x/y (arg "here") usa la posición actual de la cámara.</summary>
        public static string Render(string arg)
        {
            var cam = Camera.main;
            if (cam == null) return "sin Main Camera";
            var parts = arg.Split(',');
            var original = cam.transform.position;
            var name = parts.Length > 2 ? parts[2] : "snap";
            if (parts[0] != "here")
            {
                var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
                var y = float.Parse(parts[1], CultureInfo.InvariantCulture);
                cam.transform.position = new Vector3(x, y, -10f);
            }

            var rt = new RenderTexture(640, 360, 24) { filterMode = FilterMode.Point };
            var prevTarget = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prevTarget;
            if (!Application.isPlaying) cam.transform.position = original;

            var prevActive = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(640, 360, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 640, 360), 0, 0);
            tex.Apply();
            RenderTexture.active = prevActive;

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
