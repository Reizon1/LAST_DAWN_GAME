using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Una pieza de suelo del bosque. Su posición marca el borde izquierdo de la
    /// superficie; el ancho y la profundidad ajustan juntos arte y colisión.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public class ForestGroundSegment : MonoBehaviour
    {
        [SerializeField, Min(1)] int width = 8;
        [SerializeField, Min(2)] int depth = 5;
        [SerializeField] SpriteRenderer surface;
        [SerializeField] SpriteRenderer interior;
        [SerializeField] BoxCollider2D solidCollider;

        public int Width => width;
        public int Depth => depth;
        public float Left => transform.position.x;
        public float Top => transform.position.y;

        public void Configure(Sprite surfaceSprite, Sprite interiorSprite, int newWidth, int newDepth)
        {
            surface = Renderer("Superficie", surfaceSprite, 1);
            interior = Renderer("Interior", interiorSprite, 0);
            solidCollider = GetComponent<BoxCollider2D>();
            SetDimensions(newWidth, newDepth);
        }

        SpriteRenderer Renderer(string childName, Sprite sprite, int order)
        {
            var child = transform.Find(childName);
            if (child == null)
            {
                child = new GameObject(childName).transform;
                child.SetParent(transform, false);
            }
            var result = child.GetComponent<SpriteRenderer>();
            if (result == null) result = child.gameObject.AddComponent<SpriteRenderer>();
            result.sprite = sprite;
            result.drawMode = SpriteDrawMode.Tiled;
            result.sortingLayerName = "Default";
            result.sortingOrder = order;
            return result;
        }

        public void SetDimensions(int newWidth, int newDepth)
        {
            width = Mathf.Max(1, newWidth);
            depth = Mathf.Max(2, newDepth);
            ApplyLayout();
        }

        public void ApplyLayout()
        {
            if (surface == null || interior == null) return;
            if (solidCollider == null) solidCollider = GetComponent<BoxCollider2D>();
            width = Mathf.Max(1, width);
            depth = Mathf.Max(2, depth);

            surface.transform.localPosition = new Vector3(width * 0.5f, -0.5f, 0f);
            surface.size = new Vector2(width, 1f);
            interior.transform.localPosition = new Vector3(width * 0.5f, -(depth + 1f) * 0.5f, 0f);
            interior.size = new Vector2(width, depth - 1f);
            solidCollider.offset = new Vector2(width * 0.5f, -depth * 0.5f);
            solidCollider.size = new Vector2(width, depth);
            solidCollider.isTrigger = false;
        }
    }
}
