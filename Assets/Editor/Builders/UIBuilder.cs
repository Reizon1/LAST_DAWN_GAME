using LastDawn.UI;
using UnityEngine;
using UnityEngine.UI;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>Interfaz de la escena del nivel construida en código (Canvas de UI con texto heredado).</summary>
    public static class UIBuilder
    {
        public static Font DefaultFont() => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public static Canvas Canvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            canvas.pixelPerfect = true;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(640, 360);
            scaler.matchWidthOrHeight = 1f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        public static Image Panel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var rt = Rect(parent, name, anchorMin, anchorMax, offsetMin, offsetMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static Text Label(Transform parent, string name, string text, int size, TextAnchor anchor, Color color)
        {
            var rt = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(6, 4), new Vector2(-6, -4));
            var t = rt.gameObject.AddComponent<Text>();
            t.font = DefaultFont();
            t.text = text;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        public static ScreenMessage MessageBox(Transform canvas)
        {
            var panel = Panel(canvas, "MessageBox", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-200, 24), new Vector2(200, 112),
                new Color(0.02f, 0.05f, 0.08f, 0.88f));
            var label = Label(panel.transform, "Texto", "", 11, TextAnchor.MiddleLeft, new Color(0.5f, 0.9f, 1f));
            var msg = canvas.gameObject.AddComponent<ScreenMessage>();
            msg.Configure(panel.gameObject, label);
            return msg;
        }
    }
}
