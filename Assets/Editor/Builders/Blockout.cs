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

        /// <summary>Bloque sólido con la esquina inferior izquierda en (x, y).</summary>
        public static GameObject Solid(Transform parent, string name, float x, float y, float w, float h, Color color,
            int layer = -1, string sortingLayer = "Default", int order = 0)
        {
            var go = Visual(parent, name, x, y, w, h, color, sortingLayer, order);
            go.layer = layer < 0 ? Layer.Ground : layer;
            go.AddComponent<BoxCollider2D>().size = new Vector2(w, h);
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
